// kinda a more nitpicky detail but later mkae it so the cars dont run into each other
using UnityEngine;

public class CarMovement : MonoBehaviour
{
    public float speed = 3f;
    public float speedIncrease = 0.2f;
    public bool movingRight = true;
    public Transform player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        speed = UnityEngine.Random.Range(2f, 5f);
    }

    // Update is called once per frame
    void Update()
    {
        float direction = movingRight ? 1f : -1f;
        float leftLimit = player.position.x-20f;
        float rightLimit = player.position.x+20f;
        float currentSpeed = Mathf.Min(speed + player.position.z * speedIncrease, 10f);
        transform.Translate(Vector3.right * direction * currentSpeed * Time.deltaTime);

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
