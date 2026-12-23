using UnityEngine;

public class CarMovement : MonoBehaviour
{
    public float speed = 3f;
    public bool movingRight = true;
    public float leftLimit = -4f;
    public float rightLimit = 4f;
    public Transform player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float direction = movingRight ? 1f : -1f;
        float leftLimit = player.position.x-20f;
        float rightLimit = player.position.x+20f;
        transform.Translate(Vector3.right * direction * speed * Time.deltaTime);

        if(movingRight && transform.position.x > rightLimit)
        {
            transform.position = new Vector3(leftLimit, transform.position.y, transform.position.z);
        }
        else if(!movingRight && transform.position.x < leftLimit)
        {
            transform.position = new Vector3(rightLimit, transform.position.y, transform.position.z);
        }
    }
}
