using UnityEngine;

public class CandyScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerEnter2D(Collider2D collider)
    {
        if(collider.gameObject.tag=="Player")
        {
           //Increment Score

           
            Destroy(gameObject);
            GameManager.instance.IncrementScore();
        }

        else if(collider.gameObject.tag=="Boundary")
        {
            //Decrement Lives
            Destroy(gameObject);
            GameManager.instance.DecrementLife();
        }
    }
}
