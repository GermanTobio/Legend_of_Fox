using UnityEngine;

public class BotonesMenu : MonoBehaviour {

    public void BotonComenzarJuego() {

        GameManager.instance.LoadNivel();
        FXManager.instance.SonidoPulsarBotones();
        
    }

    public void BotonOpciones() {

        GameManager.instance.Opciones();
        FXManager.instance.SonidoPulsarBotones();

    }

    public void BotonCerrarJuego() {

        GameManager.instance.SalirJuego();
        FXManager.instance.SonidoPulsarBotones();
        
    }

    public void BotonVolverAlMenu() {

        bool FX = FXManager.instance.GetFxActivados();

        if(FX == false){
            GameManager.instance.DetenerMusica();
        }

        GameManager.instance.Menu();
        FXManager.instance.SonidoPulsarBotones();


        
    }

    public void BotonMusicaOn() {

        GameManager.instance.MusicaOn();
        FXManager.instance.SonidoPulsarBotones();
        
    }

    public void BotonMusicaOff() {

        GameManager.instance.MusicaOff();
        FXManager.instance.SonidoPulsarBotones();
        
    }

    public void BotonFxOn() {

        FXManager.instance.FxOn();
        FXManager.instance.SonidoPulsarBotones();
        
    }

    public void BotonFxOff() {

        FXManager.instance.FxOff();
        FXManager.instance.SonidoPulsarBotones();
        
    }

}
