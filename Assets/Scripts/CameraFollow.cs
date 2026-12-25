using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;
    public float forwardSpeed = 2f;
    public float speedIncrease = 50f;
    public float maxSpeed = 12f;
    private bool hasStarted = false;
    private float lastPlayerX;
    private Vector3 startingPosition;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startingPosition = transform.position;
    }

    // Update is called once per frame
    void LateUpdate()
    {
        // Debug.Log("Camera forward: " + transform.forward);
        // Debug.Log("Camera Z: " + transform.position.z + " | Player Z: " + player.position.z);
        if(!hasStarted) return;
        float currentSpeed = Mathf.Min(forwardSpeed + player.position.z * speedIncrease, maxSpeed);
        transform.position += Vector3.forward * currentSpeed * Time.deltaTime;
        float horizontalMovement = player.position.x - lastPlayerX;
        transform.position += Vector3.right * horizontalMovement;
        lastPlayerX = player.position.x;
    }

    public void StartFollowing()
    {
        lastPlayerX = player.position.x;
        hasStarted=true;
    }

    public void StopFollowing()
    {
        hasStarted = false;
    }

    public void ResetCamera()
    {
        transform.position = startingPosition;
        lastPlayerX = player.position.x;
        hasStarted=false;
    }
}
