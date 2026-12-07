using UnityEngine;
using UnityEngine.UI;

public class SelecionarMago : MonoBehaviour
{
    public GameObject menuMago;
    public Button botaoRetirar;

    void OnMouseDown()
    {
        if (menuMago != null)
        {
            menuMago.SetActive(true);

            Vector3 posicao = Camera.main.WorldToScreenPoint(transform.position);
            menuMago.transform.position = posicao;

            botaoRetirar.onClick.RemoveAllListeners();
            botaoRetirar.onClick.AddListener(RetirarMago);
        }
    }

    public void RetirarMago()
    {
        menuMago.SetActive(false);
        Destroy(gameObject);
    }
}