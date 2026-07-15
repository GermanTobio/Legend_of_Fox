using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour {

    public static GameManager instance;

    [SerializeField] private AudioSource musicaMenu;
    [SerializeField] private AudioSource musicaNivel1;
    [SerializeField] private AudioSource musicaNivelGanado;


    private bool juegoConMusica = true;
    private bool fxActivados = true;

    private void Awake(){


        if(instance == null) {
            instance = this;
            DontDestroyOnLoad(gameObject);
        } else {
            Destroy(gameObject);
        }
    }

    public void LoadNivel() {

        musicaMenu.Stop();

        if(juegoConMusica) {

            musicaNivel1.Play();
            
        } else {
            musicaNivel1.Stop();
        }
        
        SceneManager.LoadScene("Nivel_1");
  
    }

    public void SalirJuego() {
        
        Application.Quit();

    }

    public void Opciones() {
        SceneManager.LoadScene("Opciones");
    }

    public void Menu() {

        if(juegoConMusica) {

            musicaMenu.Play();
            
        } else {
            musicaMenu.Stop();
        }

        SceneManager.LoadScene("menu");
    }

    public void MusicaOn() {

        musicaMenu.mute = false;
        juegoConMusica = true;
        
    }

    public void MusicaOff() {

        musicaMenu.mute = true;
        juegoConMusica = false;
        
    }

    public void DetenerMusica() {

        musicaNivel1.Stop();
        
    }

    public void MusicaNivelGanado() {

        DetenerMusica();
        
        if (juegoConMusica) {
            musicaNivelGanado.Play();    
        }
        

        
    }

}
