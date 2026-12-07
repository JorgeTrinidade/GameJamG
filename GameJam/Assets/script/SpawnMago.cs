using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class SpawnMago : MonoBehaviour
{
    [Header("Prefabs dos Magos")]
    public GameObject magoFogo;
    public GameObject magoAgua;
    public GameObject magoVento;
    public GameObject magoTerra;

    [Header("Referencias")]
    public Camera camara;
    public GameObject menuMago;
    public GameObject rodaElementos;

    private Vector3 posicaoMago;
    private bool aguardaElemento = false;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (EventSystem.current != null &&
                EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }

            Ray ray = camara.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                SelecionarMago selecionado =
                    hit.collider.GetComponentInParent<SelecionarMago>();

                if (selecionado != null)
                {
                    return;
                }

                posicaoMago = hit.point;
                aguardaElemento = true;

                if (menuMago != null)
                {
                    menuMago.SetActive(false);
                }

                rodaElementos.SetActive(true);

                Debug.Log("Escolhe um elemento!");
            }
        }
    }

    public void SelecionarElemento(string elemento)
    {
        if (!aguardaElemento)
        {
            return;
        }

        GameObject prefabEscolhido = null;

        switch (elemento)
        {
            case "Fogo":
                prefabEscolhido = magoFogo;
                break;

            case "Agua":
                prefabEscolhido = magoAgua;
                break;

            case "Vento":
                prefabEscolhido = magoVento;
                break;

            case "Terra":
                prefabEscolhido = magoTerra;
                break;
        }

        if (prefabEscolhido == null)
        {
            Debug.LogError("O prefab do elemento " + elemento + " nao foi atribuido!");
            return;
        }

        GameObject novoMago = Instantiate(
            prefabEscolhido,
            posicaoMago,
            Quaternion.identity
        );

        SelecionarMago script =
            novoMago.GetComponent<SelecionarMago>();

        if (script != null && menuMago != null)
        {
            script.menuMago = menuMago;
            script.botaoRetirar =
                menuMago.GetComponentInChildren<Button>(true);
        }

        rodaElementos.SetActive(false);
        aguardaElemento = false;

        Debug.Log("Mago criado: " + elemento);
    }
}