using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UIElements;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed;
    public Transform moveTile;
    public List<Transform>  echoMoveTiles;
    public List<Transform> echoPlayers;
  
    public Animator playerAnimator;
    public LayerMask walls;

 

    public void DeletedCheck() // Checks and removes destroyed echoes from the list. If this isn't here the player will freeze when an echo is missing
    {
        for (int i = 0; i < echoPlayers.Count; i++)
        {
            print(i);
            print("try delete");
            if (echoPlayers[i] == null)
            {
                print("deletede");
                echoPlayers.Remove(echoPlayers[i]);
                echoMoveTiles.Remove(echoMoveTiles[i]);
            }
        }
        
    }

    private void FixedUpdate()
    {
        DeletedCheck(); // <-- This is not very efficent but it works and this game isn't demanding anyway -\(o.o)/-
    }

    void Start() // I have the movetiles for the characters stored in them by default so it is easier to view in scene view.
    {
        foreach( var echoTile in echoMoveTiles)
        {
            echoTile.parent = null;
        }
        
        moveTile.parent = null;
    }


    // This bool functon checks if all the echoes have finished moving yet.
    public bool EchoesDone()
    {
        var temp = 0;

        for (int i = 0; i < echoPlayers.Count; i++)
        {
            if (echoPlayers[i] != null)
            {
                if (Vector3.Distance(echoPlayers[i].position, echoMoveTiles[i].position) <= 0.05f)
                {
                    temp += 1;

                }
            }
            
        }
        if(temp == echoPlayers.Count)
        {
            return true;
        }
        else
        {
            return false;
        }
        

    }

    
    void Update()
    {
        //Basically the same function as for the player but for ALL of the active echoes.
        for(int i = 0; i < echoPlayers.Count; i++)
        {
            if(echoPlayers[i] != null )
            {
                echoPlayers[i].position = Vector3.MoveTowards(echoPlayers[i].position, echoMoveTiles[i].position, moveSpeed * Time.deltaTime);
                if (Vector3.Distance(echoPlayers[i].position, echoMoveTiles[i].position) >= 0.05f)
                {
                    echoPlayers[i].GetComponent<Animator>().Play("EchoMove");
                }
                else
                {
                    echoPlayers[i].GetComponent<Animator>().Play("Idle");
                }
            }
           
        }
      
        //Moves the player towards where the moveTile (destination) is.
        transform.position =Vector3.MoveTowards(transform.position, moveTile.position, moveSpeed * Time.deltaTime);


        if (Vector3.Distance(transform.position, moveTile.position) <= 0.05f && EchoesDone() == true) //checks to see if the player and all echoes have stopped moving before allowing input
        {
            playerAnimator.Play("Idle");
            
            if (Mathf.Abs(Input.GetAxisRaw("Horizontal")) == 1) //Checks if You either hold A/left or D/Right and moves you appropriatly
            {
                foreach (var echoTile in echoMoveTiles)
                {
                    if(!Physics2D.OverlapCircle(echoTile.position + new Vector3(Input.GetAxisRaw("Horizontal"),0 ,0), 0.2f, walls))
                    {
                        echoTile.position += new Vector3(Input.GetAxisRaw("Horizontal"), 0, 0);
                    }
                    
                }
                
                if(!Physics2D.OverlapCircle(moveTile.position + new Vector3(Input.GetAxisRaw("Horizontal"), 0, 0), 0.2f, walls))
                {
                    moveTile.position += new Vector3(Input.GetAxisRaw("Horizontal"), 0, 0);
                }
              

            }

            else if (Mathf.Abs(Input.GetAxisRaw("Vertical")) == 1) // same as above but for up and down.
            {

                foreach (var echoTile in echoMoveTiles)
                {
                    if(!Physics2D.OverlapCircle(echoTile.position + new Vector3(0, Input.GetAxisRaw("Vertical"), 0), 0.2f, walls))
                    {
                        echoTile.position += new Vector3(0, Input.GetAxisRaw("Vertical"), 0);
                    }
                   
                }

                if (!Physics2D.OverlapCircle(moveTile.position + new Vector3(0, Input.GetAxisRaw("Vertical"), 0), 0.2f, walls))
                {
                    moveTile.position += new Vector3(0, Input.GetAxisRaw("Vertical"), 0);
                }


                
            }
        }
        else //If the player is not near the center of a tile they will play the moving animation
        {
            playerAnimator.Play("PlayerMove");
        }

      

    }
}
