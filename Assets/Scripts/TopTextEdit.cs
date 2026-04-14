using System.Collections;
using TMPro;
using UnityEngine;

public class TopTextEdit : MonoBehaviour
{
    public bool opacity, text, echo;
    public float alpha;
    public string textInput;
    public TextMeshProUGUI topText;


    public IEnumerator changeOpacity()
    {
        bool increase = false;
        bool done = false;

        if(alpha > topText.color.a) // < decides if it should increase or decrease the opacity of the text
        {
            increase = true;
        }

        // changes color (opacity) over time
        while (true)
        {
            Color temp = topText.color;

            if (increase)
            {
                temp.a += Time.deltaTime;
                if(temp.a >= alpha)
                {
                    temp.a = alpha;
                    done = true;
                }
            }
            else
            {
                temp.a -= Time.deltaTime;
                if(temp.a <= alpha)
                {
                    temp.a = alpha;
                    done = true;
                }
            }
          
            topText.color = temp;
            if (done)
            {
                break;
            }
            
            


            yield return null;
        }
       




        yield return null;

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("RealPlayer") || collision.CompareTag("Player") && echo == true) // The "echo" bool decides if echoes can activate this
        {
            // If opacity is true the opacity will change and if text is true the text will change, simple right?
            if(opacity == true) 
            {
                StartCoroutine(changeOpacity());
            }
            if(text == true)
            {
                topText.text = textInput;
            }
            GetComponent<Collider2D>().enabled = false;  


        }


    }


}
