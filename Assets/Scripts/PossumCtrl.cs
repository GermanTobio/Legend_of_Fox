using UnityEngine;

public class PossumCtrl : MonoBehaviour{
    [SerializeField] private Transform player;
    [SerializeField] private float distanciaDeteccion;

    [SerializeField] private float speed = 2f;

    [SerializeField] private Transform[] waypoint;

    private int currentWaypointIndex = 0;
    private bool isMoveLeft = false;
    private bool muerto = false;
    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;
    private AudioSource sonidoPisarEnemigo;

    private bool activo = false;

    private Animator animator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start(){

        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        sonidoPisarEnemigo = GetComponent<AudioSource>();
        
    }

    // Update is called once per frame
    private void FixedUpdate(){

        animator.SetBool("isMuerto", muerto);

        if (!activo){

            float distancia = Vector2.Distance(transform.position, player.position);

            if(distancia <= distanciaDeteccion)
            {
                Detectado();
            }
            
        } else {
            
            if(waypoint.Length > 0){
                Transform currentWaypointTransform = waypoint[currentWaypointIndex];
                transform.position = Vector2.MoveTowards(transform.position, currentWaypointTransform.position, speed * Time.deltaTime);

                spriteRenderer.flipX = currentWaypointTransform.position.x > transform.position.x;
            }

        }
        
    }

    public void Detectado()
    {
        activo = true;

        //animator.SetBool("Despertar", true);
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

        rb.bodyType = RigidbodyType2D.Kinematic;

        Destroy(gameObject, 1f);

    }

    private void OnTriggerEnter2D(Collider2D collision){
        if(collision.gameObject.CompareTag("waypoint")){
            currentWaypointIndex = (currentWaypointIndex + 1) % waypoint.Length;

        }
    }
}
