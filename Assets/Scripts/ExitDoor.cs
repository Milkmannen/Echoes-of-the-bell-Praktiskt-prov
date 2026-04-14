using UnityEngine;

public class ExitDoor : MonoBehaviour
{
    public GameObject end;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("RealPlayer")) // < this just activates the ending cutscene thingy (if you can even call it that)
        {
            FindAnyObjectByType<PlayerMovement>().enabled = false;
            FindAnyObjectByType<PlayerMovement>().GetComponent<Animator>().enabled = false;
            GetComponent<Animator>().enabled = true;
            Invoke("End", 2.5f);

        }
    }

    public void End()
    {
        FindAnyObjectByType<PlayerMovement>().enabled = false;
        end.SetActive(true);
    }


}
