using UnityEngine;
using UnityEngine.Rendering.Universal;


public class BellScript : MonoBehaviour
{
    public GameObject particles;
    public GameObject[] lanterns;
    private Sprite baseSprite;

    private void Start()
    {
        baseSprite = GetComponent<SpriteRenderer>().sprite;
    }

    // When a player or Echo touches the bell it will ring.
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") || collision.CompareTag("RealPlayer"))
        {
            GetComponent<Animator>().enabled = true;
            GetComponent<AudioSource>().Play();
            GetComponent<Collider2D>().enabled = false;
            particles.SetActive(true);
            if (collision.CompareTag("Player"))
            {
                
                Destroy(collision.gameObject);
                FindAnyObjectByType<PlayerMovement>().DeletedCheck();  // <--- Updates the checklist of what echoes are active
            }
            Invoke("EnableLanterns", 0.4f); // This enables specific lanterns chosen in the inspector after a delay
            Invoke("StopAnimation", 3); // this stops the bell ringing animation
        }
    }

    public void EnableLanterns()
    {

        // When a lantern is "enabled" it gets animated, a light turns on and a sound is played.
        foreach (var i in lanterns)
        {
            i.GetComponent<Animator>().enabled = true;
            i.GetComponent<Light2D>().enabled = true;
            i.GetComponent<AudioSource>().Play();
        }
    }

    public void StopAnimation()
    {
        GetComponent<Animator>().Play("Idle");
        GetComponent<SpriteRenderer>().sprite = baseSprite;
        GetComponent<Animator>().enabled = false;

    }


}
