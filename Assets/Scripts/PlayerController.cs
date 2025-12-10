using UnityEditor.PackageManager.UI;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
   public bool canMove = true;

    [SerializeField]
    float maxPos;
    
    [SerializeField]
    float moveSpeed;// By writing [SerializeField] on top of a variable we can edit the moveSpeed from editor even though we not declared in public.
    
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(canMove)
        {
            Move();
        }
    }
    private void Move()
    {

        float inputX= Input.GetAxis("Horizontal");

        transform.position += Vector3.right * inputX * moveSpeed * Time.deltaTime;


        float xPos=Mathf.Clamp(transform.position.x,-maxPos,maxPos);
        //Mathf.Clamp variable will always clamp our x position to the given minimum and maximum value
        transform.position=new Vector3(xPos,transform.position.y,transform.position.z);
    }
}
