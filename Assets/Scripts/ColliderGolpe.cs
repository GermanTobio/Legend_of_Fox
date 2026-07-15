    using UnityEngine;

public class ColliderGolpe : MonoBehaviour {

    private PigCrtl enemigoCerdo;
    private FrogCtrl enemigoRana;
    private BatCtrl enemigoBat;
    private PossumCtrl enemigoPossum;
    private EagleCtrl enemigoEagle;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        enemigoCerdo = GetComponentInParent<PigCrtl>();
        enemigoRana = GetComponentInParent<FrogCtrl>();
        enemigoBat = GetComponentInParent<BatCtrl>();
        enemigoPossum = GetComponentInParent<PossumCtrl>();
        enemigoEagle = GetComponentInParent<EagleCtrl>();
    }

    private void OnTriggerEnter2D(Collider2D collision){

        if(!collision.CompareTag("Player")) return;

        Rigidbody2D rb = collision.GetComponent<Rigidbody2D>();

        if(rb.linearVelocity.y < 0){

            if(enemigoCerdo != null){
                enemigoCerdo.Morir();
            }

            if(enemigoRana != null){
                enemigoRana.Morir();
            }

            if(enemigoBat != null){
                enemigoBat.Morir();
            }

            if(enemigoPossum != null){
                enemigoPossum.Morir();
            }

            if(enemigoEagle != null){
                enemigoEagle.Morir();
            }


            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 5f);
        }

    }

    
}
