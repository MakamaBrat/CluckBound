using UnityEngine;

public class PlayerProg : MonoBehaviour
{
    public MenuTravel menuTravel;
    public HealthController HealthController;
    public AudioSource goodSound;
    public AudioSource badSound;

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.tag=="Bad")
        {
        
            menuTravel.makeMenu(2);
            Destroy(collision.gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        HealthController.MinusHealth();
            if (collision.gameObject.tag == "Bad")
            {
                badSound.Play();
              
                
                Destroy(collision.gameObject);
            }

        if (collision.gameObject.tag == "Good")
        {
            goodSound.Play();
   
            Destroy(collision.gameObject);
        }

    }
}
