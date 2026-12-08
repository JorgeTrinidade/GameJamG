using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelTimer : MonoBehaviour
{
    public TextMeshProUGUI textoTimer;
    public float tempo = 180f;
    public string nomeCenaMenu = "Menu";

    private bool tempoAcabou = false;

    void Update()
    {
        if (tempoAcabou) return;

        tempo -= Time.deltaTime;

        if (tempo <= 0f)
        {
            tempo = 0f;
            tempoAcabou = true;

            int segFinal = Mathf.CeilToInt(tempo);
            if (textoTimer != null)
            {
                textoTimer.text = segFinal.ToString();
            }

            SceneManager.LoadScene(nomeCenaMenu);
            return;
        }

        int seg = Mathf.CeilToInt(tempo);
        if (textoTimer != null)
        {
            textoTimer.text = seg.ToString();
        }
    }
}
