using UnityEngine;
using UnityEngine.SceneManagement;

public class FXManager : MonoBehaviour{
    
    public static FXManager instance;

    [SerializeField] private AudioSource audioSourceCherry;
    [SerializeField] private AudioClip sonidoCherry;
    [SerializeField] private AudioSource audioSourceSaltoPlayer;
    [SerializeField] private AudioClip sonidoSaltoPlayer;
    [SerializeField] private AudioSource audioSourceSonidoMuerte;
    [SerializeField] private AudioClip sonidoMuerteEnemigo;
    [SerializeField] private AudioSource audioSourceGolpeAlJugador;
    [SerializeField] private AudioClip sonidoGolpeAlJugador;
    [SerializeField] private AudioSource audioSourcePulsarBoton;
    [SerializeField] private AudioClip sonidoPulsarBoton;
    [SerializeField] private AudioSource audioSourceGameOver;
    [SerializeField] private AudioClip sonidoGameOver;
    [SerializeField] private AudioSource audioSourceFinalNivel;
    [SerializeField] private AudioClip sonidoFinalNivel;
    
    private bool FxActivados = true;

    private void Awake() {
        
        if(instance == null) {
            instance = this;

            DontDestroyOnLoad(gameObject);
        } else {
            
            Destroy(gameObject);

        }

    }

    public void SonidoAgarrarCherry() {

        if(!FxActivados) return;

        audioSourceCherry.PlayOneShot(sonidoCherry);
        
    }

    public void SonidoSalto() {

        if(!FxActivados) return;

        audioSourceSaltoPlayer.PlayOneShot(sonidoSaltoPlayer);
        
    }

    public void SonidoMuerteEnemigo() {

        if(!FxActivados) return;

        audioSourceSonidoMuerte.PlayOneShot(sonidoMuerteEnemigo);
        
    }

    public void SonidoGolpeAlJugador() {

        if(!FxActivados) return;

        audioSourceGolpeAlJugador.PlayOneShot(sonidoGolpeAlJugador);
        
    }

    public void SonidoPulsarBotones() {

        if(!FxActivados) return;

        audioSourcePulsarBoton.PlayOneShot(sonidoPulsarBoton);
        
    }

    public void SonidoGameOver() {

        if(!FxActivados) return;

        audioSourceGameOver.PlayOneShot(sonidoGameOver);

        if(GameManager.instance != null) {

            GameManager.instance.DetenerMusica();
            
        }
        
    }

    public void SonidoFinalNivel() {

        if(!FxActivados) return;

        audioSourceFinalNivel.PlayOneShot(sonidoFinalNivel);

        if(GameManager.instance != null) {

            GameManager.instance.DetenerMusica();
            
        }
        
    }

    public void FxOn() {

        FxActivados = true;
        
    }

    public void FxOff() {

        FxActivados = false;
        
    }

    public bool GetFxActivados()
    {
        return FxActivados;
    }

}
