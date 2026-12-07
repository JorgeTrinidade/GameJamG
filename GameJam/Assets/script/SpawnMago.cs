using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class SpawnMago : MonoBehaviour
{
    private SelecionarMago magoSelecionado;
    [Header("Prefab e Materiais do Mago")]
    public GameObject prefabMago;
    [SerializeField] private MaterialDoElemento[] materiais;

    [Header("Referencias")]
    public Camera camara;
    public GameObject menuMago;
    public GameObject rodaElementos;
    public Button botaoRetirar;
    public Button botaoCancelar;

    private Vector3 posicaoMago;
    private bool aguardaElemento = false;
    public void DefinirMagoSelecionado(SelecionarMago mago)
{
    magoSelecionado = mago;
    Debug.Log("[SpawnMago] Mago selecionado para girar: " + (mago != null ? mago.name : "NULO"));
}

// Sentido horário (+90 graus): Frente -> Direita -> Trás -> Esquerda
public void GirarDireita()
{
    GirarMago(90f);
}

// Sentido anti-horário (-90 graus): Frente -> Esquerda -> Trás -> Direita
public void GirarEsquerda()
{
    GirarMago(-90f);
}

private void GirarMago(float anguloY)
{
    if (magoSelecionado == null)
    {
        Debug.LogWarning("[SpawnMago] Nenhum mago selecionado para girar!");
        return;
    }

    magoSelecionado.transform.Rotate(0f, anguloY, 0f, Space.World);

    // Opcional: atualiza o enum Direcoes se o mago tiver ModificarRaio
    ModificarRaio mod = magoSelecionado.GetComponentInParent<ModificarRaio>();
    if (mod != null)
    {
        mod.direcao = RotacionarDirecao(mod.direcao, anguloY > 0f);
        Debug.Log("[SpawnMago] Nova direcao do raio: " + mod.direcao);
    }

    Debug.Log($"[SpawnMago] Girou '{magoSelecionado.name}' em {anguloY} graus. Rotacao atual: {magoSelecionado.transform.eulerAngles}");
}

private Direcoes RotacionarDirecao(Direcoes atual, bool horario)
{
    // Sentido horário em XZ: Forward (+Z) -> Right (+X) -> Back (-Z) -> Left (-X)
    if (horario)
    {
        return atual switch
        {
            Direcoes.Forward => Direcoes.Right,
            Direcoes.Right   => Direcoes.Back,
            Direcoes.Back    => Direcoes.Left,
            Direcoes.Left    => Direcoes.Forward,
            _                => Direcoes.Right
        };
    }
    else
    {
        return atual switch
        {
            Direcoes.Forward => Direcoes.Left,
            Direcoes.Left    => Direcoes.Back,
            Direcoes.Back    => Direcoes.Right,
            Direcoes.Right   => Direcoes.Forward,
            _                => Direcoes.Right
        };
    }
}

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Debug.Log("[SpawnMago] Clique esquerdo detectado em: " + Input.mousePosition);

            if (EventSystem.current == null)
            {
                Debug.LogWarning("[SpawnMago] EventSystem.current e NULO!");
            }
            else if (EventSystem.current.IsPointerOverGameObject())
            {
                Debug.Log("[SpawnMago] Clique bloqueado porque o cursor esta sobre UI (IsPointerOverGameObject = true).");
                return;
            }

            if (camara == null)
            {
                Debug.LogError("[SpawnMago] 'camara' nao esta atribuida no Inspector!");
                return;
            }

            Ray ray = camara.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                Debug.Log($"[SpawnMago] Raycast acertou em '{hit.collider.name}' (GameObject: '{hit.collider.gameObject.name}', tag: '{hit.collider.tag}', ponto: {hit.point})");

                SelecionarMago magoClicado = hit.collider.GetComponentInParent<SelecionarMago>();

                if (magoClicado != null)
                {
                    Debug.Log($"[SpawnMago] Encontrou SelecionarMago em '{magoClicado.gameObject.name}'. Nao vai abrir roda de criar mago.");
                    return;
                }
                else
                {
                    Debug.Log($"[SpawnMago] Nao encontrou SelecionarMago em '{hit.collider.name}' nem nos pais dele. Abrindo roda de elementos...");
                }

                posicaoMago = hit.point;
                aguardaElemento = true;

                if (menuMago != null)
                {
                    Debug.Log("[SpawnMago] Escondendo menuMago.");
                    menuMago.SetActive(false);
                }
                else
                {
                    Debug.LogWarning("[SpawnMago] 'menuMago' esta nulo ao tentar esconder.");
                }

                if (rodaElementos != null)
                {
                    Debug.Log("[SpawnMago] Ativando rodaElementos.");
                    rodaElementos.SetActive(true);
                }
                else
                {
                    Debug.LogError("[SpawnMago] 'rodaElementos' esta NULO!");
                }
            }
            else
            {
                Debug.LogWarning("[SpawnMago] Physics.Raycast NAO acertou nada.");
            }
        }
    }

    public void SelecionarElemento(string elemento)
    {
        Debug.Log($"[SpawnMago] SelecionarElemento('{elemento}') chamado. aguardaElemento = {aguardaElemento}");

        if (!aguardaElemento)
        {
            Debug.LogWarning("[SpawnMago] Ignorado porque aguardaElemento e FALSE.");
            return;
        }

        if (prefabMago == null)
        {
            Debug.LogError("[SpawnMago] 'prefabMago' esta NULO!");
            return;
        }

        ElementoRaio el;
        try
        {
            el = elemento == "Vento"
                ? ElementoRaio.Ar
                : System.Enum.Parse<ElementoRaio>(elemento, true);
            Debug.Log($"[SpawnMago] Elemento convertido para: {el}");
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"[SpawnMago] Erro ao converter elemento '{elemento}': {ex.Message}");
            return;
        }

        GameObject novoMago = Instantiate(prefabMago, posicaoMago, Quaternion.identity);
        Debug.Log($"[SpawnMago] Instanciou '{novoMago.name}' em {posicaoMago}");

        SelecionarMago script = novoMago.GetComponentInChildren<SelecionarMago>();
        if (script == null)
        {
            Debug.LogError($"[SpawnMago] O mago instanciado '{novoMago.name}' NAO tem componente SelecionarMago!");
        }
        else
        {
            Debug.Log($"[SpawnMago] Configurando SelecionarMago em '{script.gameObject.name}'");
            script.elemento = el;
            script.menuMago = menuMago;
            script.botaoRetirar = botaoRetirar != null ? botaoRetirar : menuMago?.GetComponentInChildren<Button>(true);
            script.botaoCancelar = botaoCancelar;

            Debug.Log($"[SpawnMago] Referencias passadas -> menuMago: {(script.menuMago != null ? script.menuMago.name : "NULL")}, botaoRetirar: {(script.botaoRetirar != null ? script.botaoRetirar.name : "NULL")}, botaoCancelar: {(script.botaoCancelar != null ? script.botaoCancelar.name : "NULL")}");
        }

        Renderer rend = novoMago.GetComponentInChildren<Renderer>();
        if (rend == null)
        {
            Debug.LogWarning($"[SpawnMago] Nenhum Renderer encontrado em '{novoMago.name}' ou nos filhos.");
        }
        else if (materiais == null || materiais.Length == 0)
        {
            Debug.LogWarning("[SpawnMago] Array 'materiais' esta vazio ou nulo!");
        }
        else
        {
            bool aplicou = false;
            foreach (var item in materiais)
            {
                if (item.elemento == el)
                {
                    if (item.material != null)
                    {
                        rend.sharedMaterial = item.material;
                        aplicou = true;
                        Debug.Log($"[SpawnMago] Material '{item.material.name}' aplicado ao Renderer '{rend.name}' para o elemento {el}.");
                        break;
                    }
                    else
                    {
                        Debug.LogWarning($"[SpawnMago] Elemento {el} encontrado na lista, mas 'material' esta NULO!");
                    }
                }
            }
            if (!aplicou)
            {
                Debug.LogWarning($"[SpawnMago] Nao encontrou material configurado para o elemento {el}.");
            }
        }

        if (rodaElementos != null)
        {
            rodaElementos.SetActive(false);
        }
        aguardaElemento = false;
        Debug.Log("[SpawnMago] Finalizou SelecionarElemento e resetou aguardaElemento = false.");
    }
}