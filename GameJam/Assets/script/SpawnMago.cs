using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class SpawnMago : MonoBehaviour
{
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
    private SelecionarMago magoSelecionado;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }

            if (camara == null)
            {
                return;
            }

            if (aguardaElemento)
            {
                CancelarRodaElementos();
                return;
            }

            Ray ray = camara.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                SelecionarMago magoClicado = hit.collider.GetComponentInParent<SelecionarMago>();

                if (magoClicado != null)
                {
                    return;
                }

                if (menuMago != null && menuMago.activeSelf)
                {
                    menuMago.SetActive(false);
                    magoSelecionado = null;
                    return;
                }

                posicaoMago = hit.point;
                aguardaElemento = true;

                if (menuMago != null)
                {
                    menuMago.SetActive(false);
                }

                if (rodaElementos != null)
                {
                    rodaElementos.SetActive(true);
                }
            }
            else if (menuMago != null && menuMago.activeSelf)
            {
                menuMago.SetActive(false);
                magoSelecionado = null;
            }
        }
    }

    public void SelecionarElemento(string elemento)
    {
        if (!aguardaElemento || prefabMago == null)
        {
            return;
        }

        ElementoRaio el;
        try
        {
            el = elemento == "Vento"
                ? ElementoRaio.Ar
                : System.Enum.Parse<ElementoRaio>(elemento, true);
        }
        catch
        {
            return;
        }

        GameObject novoMago = Instantiate(prefabMago, posicaoMago, Quaternion.identity);

        SelecionarMago script = novoMago.GetComponentInChildren<SelecionarMago>();
        if (script != null)
        {
            script.elemento = el;
            script.menuMago = menuMago;
            script.botaoRetirar = botaoRetirar != null
                ? botaoRetirar
                : menuMago?.GetComponentInChildren<Button>(true);
            script.botaoCancelar = botaoCancelar;
        }
        ModificarRaio modRaio = novoMago.GetComponentInChildren<ModificarRaio>();
        if (modRaio == null)
        {
            modRaio = novoMago.GetComponentInParent<ModificarRaio>();
        }

        if (modRaio != null)
        {
            modRaio.elemento = el;
        }
        Renderer rend = novoMago.GetComponentInChildren<Renderer>();
        if (rend != null && materiais != null)
        {
            foreach (var item in materiais)
            {
                if (item.elemento == el && item.material != null)
                {
                    rend.sharedMaterial = item.material;
                    break;
                }
            }
        }

        if (rodaElementos != null)
        {
            rodaElementos.SetActive(false);
        }
        aguardaElemento = false;
    }

    public void DefinirMagoSelecionado(SelecionarMago mago)
    {
        magoSelecionado = mago;
    }

    public void GirarDireita()
    {
        GirarMago(90f);
    }

    public void GirarEsquerda()
    {
        GirarMago(-90f);
    }

    private void GirarMago(float anguloY)
    {
        if (magoSelecionado == null)
        {
            return;
        }

        magoSelecionado.transform.Rotate(0f, anguloY, 0f, Space.World);

        ModificarRaio mod = magoSelecionado.GetComponentInParent<ModificarRaio>();
        if (mod != null)
        {
            mod.direcao = RotacionarDirecao(mod.direcao, anguloY > 0f);
        }
    }

    private Direcoes RotacionarDirecao(Direcoes atual, bool horario)
    {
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

        return atual switch
        {
            Direcoes.Forward => Direcoes.Left,
            Direcoes.Left    => Direcoes.Back,
            Direcoes.Back    => Direcoes.Right,
            Direcoes.Right   => Direcoes.Forward,
            _                => Direcoes.Right
        };
    }

    public void CancelarRodaElementos()
    {
        aguardaElemento = false;
        if (rodaElementos != null)
        {
            rodaElementos.SetActive(false);
        }
    }
}