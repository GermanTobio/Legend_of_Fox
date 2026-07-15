using UnityEngine;

public class Cherry : MonoBehaviour {

    private AudioSource sonidoAgarrarCherry;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

       sonidoAgarrarCherry = GetComponent<AudioSource>();

    }

    private void OnTriggerEnter2D(Collider2D collision){
        if(collision.gameObject.CompareTag("Player")){

            if(FXManager.instance != null) {
                FXManager.instance.SonidoAgarrarCherry();    
            }
            
            Destroy(gameObject);

        }
    }
}
