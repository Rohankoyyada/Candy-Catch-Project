using UnityEngine;

public class Cloud : MonoBehaviour
{
    public int speed;
    
    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.left*speed*Time.deltaTime);
    }
}
