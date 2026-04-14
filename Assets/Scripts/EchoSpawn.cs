using UnityEngine;

public class EchoSpawn : MonoBehaviour
{
    public PlayerMovement playerScript;
    public GameObject[] echoesToSpawn;
    public GameObject[] echoMoves;

    private void Start()
    { //find Player script
        playerScript = FindAnyObjectByType<PlayerMovement>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        
        //When you walk inside of the spawnbox a echo of the player spawns at a predetermined location.
        if (collision.CompareTag("RealPlayer"))
        {
            GetComponent<Collider2D>().enabled = false;
            foreach (var echo in echoesToSpawn)
            {
                echo.SetActive(true);
                playerScript.echoPlayers.Add(echo.transform); // <-- Adds Character echoes to the checklist
          
            }
            foreach (var echo in echoMoves)
            {
                echo.SetActive(true);
                echo.transform.parent = null;
                playerScript.echoMoveTiles.Add(echo.transform); // <-- Adds Echo movepoints to checklist.



            }

        }
    }




}
