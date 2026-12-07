using TMPro;
using UnityEngine;

public class LevelTimer : MonoBehaviour
{

    public TextMeshProUGUI textoTimer;
    public float tempo = 180f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        tempo -= Time.deltaTime;
        if (tempo < 0f) tempo = 0f;

        int seg = Mathf.CeilToInt(tempo);
        textoTimer.text = seg.ToString();
    }


}
