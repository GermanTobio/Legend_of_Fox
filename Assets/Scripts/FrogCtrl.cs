using UnityEngine;

public class FrogCtrl : MonoBehaviour {

    [SerializeField] private Animator animator;

    private Rigidbody2D rb;
    private AudioSource sonidoPisarEnemigo;

    private bool muerto = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sonidoPisarEnemigo = GetComponent<AudioSource>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    private void FixedUpdate()
    {
        animator.SetBool("isMuerto", muerto);
        
    }

    public void Morir(){

        if(FXManager.instance != null){
            FXManager.instance.SonidoMuerteEnemigo();    
        }
        

        muerto = true;

        //speed = 0;

        Collider2D[] colliders = GetComponentsInChildren<Collider2D>();
        foreach(Collider2D col in colliders){
            col.enabled = false;
        }

        //le cambioo el BodyType porque al no tener collider atraviesa el suelo
        //con esto se queda flotando y se ve la animación de muerte
        rb.bodyType = RigidbodyType2D.Kinematic;

        Destroy(gameObject, 1f);

    }
}
