using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class scriptMenu : MonoBehaviour
{

    public AudioSource audioSource;
    public AudioClip selectSound;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void MudarVolume(float volume)
    {
        AudioListener.volume = volume;
    }

    public void SelectSound()
    {   
            audioSource.PlayOneShot(selectSound);
    }

    public void NewGame()
    {
        SelectSound();
        //SceneManager.LoadScene(nomeDaCenaDoJogo);     trocar dps
    }

    public void Sair()
    {
        SelectSound();
        Debug.Log("A Sair...");
        Application.Quit();
    }
}
