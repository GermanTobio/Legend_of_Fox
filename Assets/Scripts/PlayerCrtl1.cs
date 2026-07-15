using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerCrtl1 : MonoBehaviour {

    [SerializeField] private Transform groundCheck;
    [SerializeField] private Vector2 groundCheckSize = new Vector2(0.6f, 0.1f);
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private Transform wallCheck;
    [SerializeField] private float wallCheckDistance = 0.2f;
    [SerializeField] private LayerMask wallLayer;
    [SerializeField] private float speed = 3f;
    [SerializeField] private float saltoFuerza = 5f;
    [SerializeField] private float empujePorGolpe = 5f;
    [SerializeField] private float tiempoInvulnerable = 1f;    
    [SerializeField] private TextMeshProUGUI cherrysAgarradasTexto;
    [SerializeField] private TextMeshProUGUI contadorVidasTexto;    
    [SerializeField] private Joystick joystick;
    [SerializeField] private Button boton;

    [SerializeField] private GameObject panelGameOver;
    [SerializeField] private GameObject panelNivelGanado;
    [SerializeField] private TMP_Text textoVictoriaCherry;
    [SerializeField] private TMP_Text textoVictoriaVidas;

    private float movePersonaje = 0f;
    private bool puedeMoverse = true;
    private bool isGrounded;
    private bool tocandoPared;
    private bool isInvulnerable = false;
    private bool golpeRecibido = false;

    private bool enEscalera = false;

    private bool pulsarBotonSalto = false;

    private int totalCherrys;
    private int cherrysAgarradas = 0;
    private int contadorVidas = 3;
    private int totalVidas = 3;

    private bool paredIzquierda;
    private bool paredDerecha;
    

    private PigCrtl enemigo;

    private AudioSource sonidoSalto;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Animator Animator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        Animator = GetComponent<Animator>();
        sonidoSalto = GetComponent<AudioSource>();
        enemigo = GetComponent<PigCrtl>();
        
        totalCherrys = GameObject.FindGameObjectsWithTag("cherry").Length;      

        cherrysAgarradasTexto.text = cherrysAgarradas.ToString();
        contadorVidasTexto.text = contadorVidas.ToString();

        
        
    }

    // Update is called once per frame
    void Update() {

        if(!puedeMoverse) return;

        

        Animator.SetBool("isCorriendo", Math.Abs(rb.linearVelocityX) > 0.5);
        Animator.SetBool("isSaltando", !isGrounded && Mathf.Abs(rb.linearVelocity.y) > 0.1f);
        Animator.SetFloat("velocidadY", rb.linearVelocity.y);
        Animator.SetBool("isAgachado", isGrounded && (Input.GetKey(KeyCode.S) || joystick.Vertical < -0.5f) && Mathf.Abs(rb.linearVelocity.x) < 3f);
        Animator.SetBool("enEscalera", enEscalera);
        Animator.SetBool("enEscaleraQuieto", enEscalera && Mathf.Abs(rb.linearVelocity.y) < 0.1f);
        Animator.SetBool("isGround", isGrounded);
        Animator.SetBool("isGolpeado", golpeRecibido == true);
        
        isGrounded = Physics2D.OverlapBox(groundCheck.position, groundCheckSize, 0f, groundLayer);

        paredDerecha = Physics2D.Raycast(wallCheck.position, Vector2.right, wallCheckDistance, wallLayer);

        paredIzquierda = Physics2D.Raycast(wallCheck.position, Vector2.left, wallCheckDistance, wallLayer);        
        
        
        //si golpe recibido es true no se ejecuta lo de abajo asi permito que el personaje ejecute el movimiento
        //de el metodo recibirGolpe
        if(golpeRecibido)return;

        //Move();

        float moveVertical = Mathf.Abs(joystick.Vertical) > 0.1f ? joystick.Vertical : Input.GetAxisRaw("Vertical"); 
        movePersonaje =  Mathf.Abs(joystick.Horizontal) > 0.1f ? joystick.Horizontal : Input.GetAxisRaw("Horizontal");
        MoveTeclado(movePersonaje);


        if(enEscalera){

            float vertical = Mathf.Abs(joystick.Vertical) > 0.1f ? joystick.Vertical : Input.GetAxisRaw("Vertical");

            rb.linearVelocity = new Vector2(rb.linearVelocity.x, vertical * speed);

            rb.gravityScale = 0;

        } else {
            rb.gravityScale = 1;
        }


        if(isGrounded && Input.GetKeyDown(KeyCode.W)){

            Salto();
        } 

    }

    private void OnCollisionEnter2D(Collision2D collision){
        if(collision.gameObject.CompareTag("ground")){
            isGrounded = true;
        }

        if(collision.gameObject.CompareTag("enemy")){
        
        ContactPoint2D contact = collision.GetContact(0);

        if (collision.gameObject.CompareTag("enemy") && !isInvulnerable) {

            if(contadorVidas > 0){
                contadorVidas--;

                contadorVidasTexto.text = contadorVidas.ToString(); 

                recibirGolpe(collision.transform);            

            } else if(contadorVidas == 0) {

                    RecibirGolpeFinal(collision.transform);

                }
            }
        }
    }

    private void OnCollisionExit2D(Collision2D collision){
        if(collision.gameObject.CompareTag("ground")){
            isGrounded = false;
        }

    }


    public void PulsarBotonSalto() {

        if(isGrounded && !golpeRecibido){

            Salto();

        }

    }

    private void Salto(){
        rb.linearVelocity = new Vector2(rb.linearVelocityX, 0f);
        rb.linearVelocity = new Vector2(rb.linearVelocityX, saltoFuerza);
        
        if(FXManager.instance != null)
        {
            FXManager.instance.SonidoSalto();            
        }

        
    }


    private void MoveTeclado(float movePersonaje) {
        
        bool agachado = Input.GetKey(KeyCode.S) || joystick.Vertical < -0.5f;

        //Con estos if hago que el personaje cuando choque contra una pared deje de caminar
        if (paredDerecha && movePersonaje > 0) {
            movePersonaje = 0;
        }

        if (paredIzquierda && movePersonaje < 0) {
            movePersonaje = 0;
        }

        if(movePersonaje > 0 && !agachado) {
            rb.linearVelocity = new Vector2(speed, rb.linearVelocityY);
            spriteRenderer.flipX = false;

        } else if(movePersonaje < 0 && !agachado){
            rb.linearVelocity = new Vector2(-speed, rb.linearVelocityY);
            spriteRenderer.flipX = true;

        } else if(isGrounded && agachado) {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);

        } else {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        }
    }



    public void recibirGolpe(Transform enemigo){

        if(FXManager.instance != null)
        {
            FXManager.instance.SonidoGolpeAlJugador();            
        }


        isInvulnerable = true;

        golpeRecibido = true;

        float direccion = transform.position.x < enemigo.position.x ? -1f : 1f;

        rb.linearVelocity = new Vector2(direccion * empujePorGolpe, 3f);

        Invoke(nameof(QuitarInvulnerabilidad), tiempoInvulnerable);
    }

    private void QuitarInvulnerabilidad(){
        isInvulnerable = false;
        golpeRecibido = false;
    }

    public void RecibirGolpeFinal(Transform enemigo) {
        
        

         if(FXManager.instance != null)
        {
            FXManager.instance.SonidoGolpeAlJugador();
            FXManager.instance.SonidoGameOver();
        }

        golpeRecibido = true;

        rb.linearVelocity = new Vector2(0f, 8f);

        Invoke(nameof(MostrarGameOver), 2f);

    }

    public void MostrarGameOver() {

        panelGameOver.SetActive(true);
        
    }

    private void OnTriggerEnter2D(Collider2D collision){
        if(collision.gameObject.CompareTag("cherry")){
            Destroy(collision.gameObject);
            cherrysAgarradas++;
            cherrysAgarradasTexto.text = cherrysAgarradas.ToString();
        }

        if(collision.gameObject.CompareTag("escalera")){
            enEscalera = true;
        }

        if (collision.gameObject.CompareTag("FinalNivel")) {

            puedeMoverse = false;

            rb.linearVelocity = Vector2.zero;

            rb.bodyType = RigidbodyType2D.Kinematic;

            if(FXManager.instance != null){
                FXManager.instance.SonidoFinalNivel();            
            }

            Animator.SetBool("finalNivel", true);

            Invoke(nameof(Desaparecer), 1f);

            Invoke(nameof(MusicaFinal), 1f);

            Invoke(nameof(MostrarPanelNivelGanado), 1.5f);
            
        }
    }

    public void MostrarPanelNivelGanado() {

        panelNivelGanado.SetActive(true);

        textoVictoriaCherry.text = $"Cerezas agarradas: {cherrysAgarradas}/{totalCherrys}";

        textoVictoriaVidas.text = $"Vidas restantes: {contadorVidas}/{totalVidas}";        
        
    }

    public void MusicaFinal() {

        if(GameManager.instance != null){
                GameManager.instance.MusicaNivelGanado();            
            }
        
    }

    public void Desaparecer() {

        gameObject.SetActive(false);
        
    }

    private void OnTriggerExit2D(Collider2D collision){
        if(collision.gameObject.CompareTag("escalera")){
            enEscalera = false;
        }
    }

 

private void OnDrawGizmosSelected() {
    if (wallCheck == null) return;

    Gizmos.color = Color.blue;

    Vector2 dir = spriteRenderer != null && spriteRenderer.flipX ? Vector2.left : Vector2.right;

    Gizmos.DrawLine(
        wallCheck.position,
        wallCheck.position + (Vector3)(dir * wallCheckDistance)
    );
}

}
