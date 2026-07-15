using UnityEngine;

public class EagleCtrl : MonoBehaviour{

    [SerializeField] private Transform player;
    [SerializeField] private float distanciaDeteccion;

    [SerializeField] private float speed = 2f;
    [SerializeField] private float tiempoEntreAtaques = 2f;
    private bool puedeAtacar = true;

    [SerializeField] private Transform[] waypoint;

    private int currentWaypointIndex = 0;
    private bool muerto = false;
    private SpriteRenderer spriteRenderer;
    private AudioSource sonidoPisarEnemigo;

    private Vector2 posicionAtaque;

    private bool atacando = false;

    private Animator animator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start(){

        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        sonidoPisarEnemigo = GetComponent<AudioSource>();
        
    }

    // Update is called once per frame
    private void FixedUpdate(){

        animator.SetBool("isMuerto", muerto);

        if (atacando) {
            Ataque();
        } else {
            Movimiento();

            float distancia = Vector2.Distance(transform.position, player.position);

            if(distancia <= distanciaDeteccion){

                Detectado();

            }            
        }
  
        
    }

    public void Detectado()
    {
        if(atacando || !puedeAtacar) return;

        atacando = true;
        puedeAtacar = false;

        posicionAtaque = player.position;

        animator.SetBool("Atacar", true);
    }

    public void Ataque()
    {
        transform.position = Vector2.MoveTowards(
        transform.position,
        posicionAtaque,
        speed * 2 * Time.deltaTime
    );

            spriteRenderer.flipX = posicionAtaque.x > transform.position.x;    

    if(Vector2.Distance(transform.position, posicionAtaque) < 0.2f)
        {
            atacando = false;

            animator.SetBool("Atacar", false);

            Invoke(nameof(ResetearAtaque), tiempoEntreAtaques);
        }


    }

    public void ResetearAtaque()
    {
        puedeAtacar = true;
    }

    public void Movimiento(){
            if(waypoint.Length > 0){
                Transform currentWaypointTransform = waypoint[currentWaypointIndex];
                transform.position = Vector2.MoveTowards(transform.position, currentWaypointTransform.position, speed * Time.deltaTime);

                spriteRenderer.flipX = currentWaypointTransform.position.x > transform.position.x;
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


        Destroy(gameObject, 1f);

    }

    private void OnTriggerEnter2D(Collider2D collision){
        if(collision.gameObject.CompareTag("waypoint")){
            currentWaypointIndex = (currentWaypointIndex + 1) % waypoint.Length;

        }
    }

}
