using UnityEngine;

public class PigCrtl : MonoBehaviour {

    [SerializeField] private float speed = 1f;
    [SerializeField] private Animator animator;
    [SerializeField] private Transform[] waypoint;

    private int currentWaypointIndex = 0;

    private bool isMoveLeft = true;
    private bool muerto = false;    

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private AudioSource sonidoPisarEnemigo;

    private PlayerCrtl1 player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        sonidoPisarEnemigo = GetComponent<AudioSource>();


    }


    private void FixedUpdate() {

        animator.SetBool("isMuerto", muerto);

        if(waypoint.Length > 0){
            Transform currentWaypointTransform = waypoint[currentWaypointIndex];
            transform.position = Vector2.MoveTowards(transform.position, currentWaypointTransform.position, speed);
        }

    }



    public void Morir(){

        if(FXManager.instance != null){
            FXManager.instance.SonidoMuerteEnemigo();    
        }
        

        muerto = true;

        speed = 0;

        Collider2D[] colliders = GetComponentsInChildren<Collider2D>();
        foreach(Collider2D col in colliders){
            col.enabled = false;
        }

        //le cambioo el BodyType porque al no tener collider atraviesa el suelo
        //con esto se queda flotando y se ve la animación de muerte
        rb.bodyType = RigidbodyType2D.Kinematic;

        Destroy(gameObject, 1f);

    }

    private void OnTriggerEnter2D(Collider2D collision){
        if(collision.gameObject.CompareTag("waypoint")){
            currentWaypointIndex = (currentWaypointIndex + 1) % waypoint.Length;
            isMoveLeft = !isMoveLeft;
            spriteRenderer.flipX = isMoveLeft;
        }
    }
}
