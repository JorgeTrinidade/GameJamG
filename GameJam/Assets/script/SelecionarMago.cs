using UnityEngine;
using UnityEngine.UI;

public class SelecionarMago : MonoBehaviour
{
    public GameObject menuMago;
    public Button botaoRetirar;
    public Button botaoCancelar;
    public ElementoRaio elemento;

    void Awake()
    {
        Debug.Log($"[SelecionarMago] Awake em '{gameObject.name}' (elemento inicial: {elemento})");
    }

    void OnMouseDown()
    {
        SpawnMago spawner = FindFirstObjectByType<SpawnMago>();
        if (spawner != null)
        {
            spawner.DefinirMagoSelecionado(this);
        }
        Debug.Log($"[SelecionarMago] OnMouseDown disparou em '{gameObject.name}' (elemento: {elemento})");

        if (menuMago == null)
        {
            Debug.LogError($"[SelecionarMago] 'menuMago' esta NULO em '{gameObject.name}'!");
            return;
        }

        menuMago.SetActive(true);
        Vector3 posTela = Camera.main != null ? Camera.main.WorldToScreenPoint(transform.position) : Vector3.zero;
        Debug.Log($"[SelecionarMago] Ativou '{menuMago.name}' na posicao de tela {posTela} (Camera.main e {(Camera.main != null ? Camera.main.name : "NULA")})");
        menuMago.transform.position = posTela;

        if (botaoRetirar != null)
        {
            botaoRetirar.onClick.RemoveAllListeners();
            botaoRetirar.onClick.AddListener(RetirarMago);
            Debug.Log($"[SelecionarMago] Ligou 'botaoRetirar' ({botaoRetirar.name}) ao RetirarMago.");
        }
        else
        {
            Debug.LogWarning($"[SelecionarMago] 'botaoRetirar' esta NULO em '{gameObject.name}'!");
        }

        if (botaoCancelar != null)
        {
            botaoCancelar.onClick.RemoveAllListeners();
            botaoCancelar.onClick.AddListener(CancelarAcao);
            Debug.Log($"[SelecionarMago] Ligou 'botaoCancelar' ({botaoCancelar.name}) ao CancelarAcao.");
        }
        else
        {
            Debug.LogWarning($"[SelecionarMago] 'botaoCancelar' esta NULO em '{gameObject.name}'.");
        }
    }

    public void RetirarMago()
    {
        Debug.Log($"[SelecionarMago] RetirarMago chamado! Destruindo '{gameObject.name}'.");
        if (menuMago != null)
        {
            menuMago.SetActive(false);
        }
        Destroy(gameObject);
    }

    public void CancelarAcao()
    {
        Debug.Log($"[SelecionarMago] CancelarAcao chamado! Fechando menu sem destruir '{gameObject.name}'.");
        if (menuMago != null)
        {
            menuMago.SetActive(false);
        }
    }
}