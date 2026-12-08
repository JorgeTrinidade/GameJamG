using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(LineRenderer))]
public class RaioDeLuzControlador : MonoBehaviour
{
    [Header("Raio")]
    [SerializeField] private GameObject emissor;
    [SerializeField] private LayerMask camadasAlvo;   // o emissor também precisa estar nestas camadas
    [SerializeField] private float velocidade = 5f;
    [SerializeField] private int maxPontos = 32;

    [Header("Circuito")]
    [Tooltip("Quantos resistores têm de estar ligados ao mesmo tempo.")]
    [SerializeField, Min(0)] private int resistoresNecessarios = 1;

    [SerializeField] private bool mostrarDebug = true;

    [Header("Conclusão")]
    [SerializeField] private string proximaCena = "level2";
    [SerializeField] private float atrasoTrocaCena = 0.5f;
    [SerializeField] private AudioClip somNivelConcluido;
    [SerializeField] private AudioSource audioSource;
    [SerializeField, Range(0f, 1f)] private float volumeSom = 1f;

    [Header("Visual")]
    [Tooltip("Material de cada elemento. Os que faltarem usam o material do LineRenderer.")]
    [SerializeField] private MaterialDoElemento[] materiais;

    private LineRenderer modelo;                                         // só serve de molde
    private readonly List<LineRenderer> linhas = new();                  // um por trecho
    private readonly List<Vector3> caminho = new();
    private readonly HashSet<ModificarRaio> visitados = new();
    private readonly RaycastHit[] hits = new RaycastHit[16];
    private List<(ModificarRaio mod, Direcoes dir)> segmentos = new();   // quem gera cada trecho
    private List<(ModificarRaio mod, Direcoes dir)> anteriores = new();  // o mesmo, no frame anterior
    private float comprimento;   // tamanho total do caminho calculado
    private float revelado;      // quanto do caminho já está visível
    private HashSet<ModificarRaio> resistoresLigados = new();       // resistores por onde o raio passa agora
    private HashSet<ModificarRaio> resistoresAnteriores = new();    // o mesmo, no frame anterior
    private bool voltouAoEmissor;
    private bool circuitoProntoParaConcluir;
    private bool circuitoConcluido;

    private enum Estado { Aberto, FechadoIncompleto, Completo }
    private Estado estado = Estado.Aberto;

    private void Awake()
    {
        modelo = GetComponent<LineRenderer>();
        modelo.enabled = false;

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
    }

    private void FixedUpdate()
    {
        if (emissor == null) return;
        CalcularCaminho();
        AjustarAnimacao();
        VerificarCircuito();
    }

    private void Update()
    {
        revelado = Mathf.Min(revelado + velocidade * Time.deltaTime, comprimento);
        Desenhar();

        if (circuitoProntoParaConcluir && !circuitoConcluido && revelado >= comprimento - 0.01f)
        {
            CircuitoCompleto();
        }
    }

    private void CalcularCaminho()
    {
        (anteriores, segmentos) = (segmentos, anteriores);   // troca as listas
        segmentos.Clear();
        caminho.Clear();
        visitados.Clear();
        comprimento = 0f;
        (resistoresAnteriores, resistoresLigados) = (resistoresLigados, resistoresAnteriores);
        resistoresLigados.Clear();
        voltouAoEmissor = false;
        Collider colEmissor = emissor.GetComponentInChildren<Collider>();
        Vector3 pos = colEmissor != null ? colEmissor.bounds.center : emissor.transform.position;
        caminho.Add(pos);

        ModificarRaio modEmissor = emissor.GetComponentInParent<ModificarRaio>();
        ModificarRaio mod = modEmissor;
        if (mod == null) return;
        ElementoRaio elemento = mod.elemento;

        while (mod != null && caminho.Count < maxPontos)
        {
            visitados.Add(mod);
            segmentos.Add((mod, mod.direcao));
            Vector3 dir = mod.direcao.vector3();
            float dist = Mathf.Max(0f, mod.distancia);

            // no primeiro trecho o emissor é ignorado; nos seguintes pode ser atingido
            Collider alvo = BuscarMaisProximo(pos, dir, dist, caminho.Count > 1 ? modEmissor : null);
            if (alvo == null)
            {
                Adicionar(pos + dir * dist);   // nada no caminho: ponta livre
                return;
            }

            pos = alvo.bounds.center;
            Adicionar(pos);

            mod = alvo.GetComponentInParent<ModificarRaio>();
            if (mod == modEmissor) { voltouAoEmissor = true; return; }
            if (mod != null && mod.elemento != elemento && !mod.modificarElemento) return;

            if (mod != null)
            {
                elemento = mod.elemento;
                if (mod.resistor) resistoresLigados.Add(mod);
            }
        }
    }

    private Collider BuscarMaisProximo(Vector3 origem, Vector3 dir, float dist, ModificarRaio permitido)
    {
        int n = Physics.RaycastNonAlloc(origem, dir, hits, dist, camadasAlvo, QueryTriggerInteraction.Ignore);
        Collider melhor = null;
        float menor = dist;

        for (int i = 0; i < n; i++)
        {
            Collider c = hits[i].collider;
            ModificarRaio m = c.GetComponentInParent<ModificarRaio>();
            if (m != null && m != permitido && visitados.Contains(m)) continue;

            float avanco = Vector3.Dot(c.bounds.center - origem, dir);
            if (avanco <= menor)
            {
                menor = avanco;
                melhor = c;
            }
        }
        return melhor;
    }

    private void Adicionar(Vector3 ponto)
    {
        comprimento += Vector3.Distance(caminho[^1], ponto);
        caminho.Add(ponto);
    }

    private void AjustarAnimacao()
    {
        int n = Mathf.Min(segmentos.Count, anteriores.Count);
        int i = 0;
        while (i < n && segmentos[i] == anteriores[i]) i++;

        // nada mudou (ou o raio só ficou mais curto): a animação segue normal
        if (i == n && segmentos.Count <= anteriores.Count) return;

        // mudou o trecho i: mede o caminho até ao início dele (o ponto do objeto)
        float ate = 0f;
        for (int k = 0; k < i; k++)
            ate += Vector3.Distance(caminho[k], caminho[k + 1]);

        revelado = Mathf.Min(revelado, ate);
    }

    private void VerificarCircuito()
    {
        resistoresLigados.RemoveWhere(r => r == null);
        resistoresAnteriores.RemoveWhere(r => r == null);

        // 1) resistores que ligaram ou desligaram neste frame
        bool mudou = false;
        foreach (var r in resistoresLigados)
        {
            if (r == null) continue;
            if (!resistoresAnteriores.Contains(r)) { Log(r.name + " ligou"); mudou = true; }
        }
        foreach (var r in resistoresAnteriores)
        {
            if (r == null) continue;
            if (!resistoresLigados.Contains(r)) { Log(r.name + " desligou"); mudou = true; }
        }
        if (mudou) Log($"Resistores ligados: {resistoresLigados.Count}/{resistoresNecessarios}");

        // 2) estado do circuito (só age quando muda)
        int n = resistoresLigados.Count;
        Estado novo = !voltouAoEmissor ? Estado.Aberto
                    : n >= resistoresNecessarios ? Estado.Completo
                    : Estado.FechadoIncompleto;
        if (novo == estado) return;
        estado = novo;

        if (novo == Estado.Aberto)
        {
            circuitoProntoParaConcluir = false;
            Log("Circuito aberto");
        }
        else if (novo == Estado.FechadoIncompleto)
        {
            circuitoProntoParaConcluir = false;
            Log($"Circuito fechado, mas faltam {resistoresNecessarios - n} resistor(es) ({n}/{resistoresNecessarios})", true);
        }
        else
        {
            circuitoProntoParaConcluir = true;
            Log("Circuito completo — a aguardar chegada do raio...");
        }
    }

    private void Log(string msg, bool aviso = false)
    {
        if (!mostrarDebug) return;
        if (aviso) Debug.LogWarning("[Raio] " + msg);
        else Debug.Log("[Raio] " + msg);
    }

    private void CircuitoCompleto()
    {
        if (circuitoConcluido) return;
        circuitoConcluido = true;

        TocarSomConclusao();

        if (string.IsNullOrWhiteSpace(proximaCena)) return;

        if (atrasoTrocaCena <= 0f)
        {
            CarregarProximaCena();
        }
        else
        {
            Invoke(nameof(CarregarProximaCena), atrasoTrocaCena);
        }
    }

    private void TocarSomConclusao()
    {
        if (somNivelConcluido == null) return;

        if (audioSource != null)
        {
            audioSource.PlayOneShot(somNivelConcluido, volumeSom);
        }
        else
        {
            Vector3 origemSom = Camera.main != null ? Camera.main.transform.position : transform.position;
            AudioSource.PlayClipAtPoint(somNivelConcluido, origemSom, volumeSom);
        }
    }

    private void CarregarProximaCena()
    {
        if (string.IsNullOrWhiteSpace(proximaCena)) return;
        SceneManager.LoadScene(proximaCena);
    }

    private void Desenhar()
    {
        float restante = revelado;
        int usados = 0;

        while (usados < caminho.Count - 1 && restante > 0f)
        {
            Vector3 a = caminho[usados];
            Vector3 b = caminho[usados + 1];
            float tam = Vector3.Distance(a, b);

            LineRenderer lr = ObterLinha(usados);
            Material mat = ObterMaterial(segmentos[usados].mod.elemento);
            if (lr.sharedMaterial != mat) lr.sharedMaterial = mat;

            lr.SetPosition(0, a);
            lr.SetPosition(1, restante >= tam ? b : Vector3.Lerp(a, b, restante / tam));
            lr.enabled = true;

            restante -= tam;
            usados++;
        }

        for (int i = usados; i < linhas.Count; i++) linhas[i].enabled = false;
    }

    private LineRenderer ObterLinha(int i)
    {
        while (linhas.Count <= i)
        {
            var go = new GameObject("Trecho " + linhas.Count);
            go.transform.SetParent(transform, false);

            var lr = go.AddComponent<LineRenderer>();
            lr.useWorldSpace = true;
            lr.positionCount = 2;
            lr.widthCurve = modelo.widthCurve;
            lr.widthMultiplier = modelo.widthMultiplier;
            lr.colorGradient = modelo.colorGradient;
            lr.numCapVertices = modelo.numCapVertices;
            lr.alignment = modelo.alignment;
            lr.textureMode = modelo.textureMode;
            linhas.Add(lr);
        }
        return linhas[i];
    }

    private Material ObterMaterial(ElementoRaio e)
    {
        foreach (var m in materiais)
            if (m.elemento == e && m.material != null) return m.material;
        return modelo.sharedMaterial;
    }
}