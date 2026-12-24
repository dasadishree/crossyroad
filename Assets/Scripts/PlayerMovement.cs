using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveDistance = 1f;
    public float moveSpeed = 8f;
    private bool isMoving = false;
    public float jumpHeight = 0.5f;
    public int minX = 0;
    public int maxX = 7;
    public int minZ = 0;
    private Vector3 startingPosition;
    private Quaternion startingRotation;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startingPosition = transform.position;
        startingRotation = transform.rotation;
    }

    // Update is called once per frame
    void Update()
    {
        if(FindFirstObjectByType<CameraFollow>().GetComponent<Camera>().WorldToViewportPoint(transform.position).y < -0.05f)
        {
            GetComponent<PlayerCollision>().Die();
        }
        if(isMoving) return; 
        Vector3 direction = Vector3.zero;

        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
        {
            // Debug.Log("forward");
            direction = Vector3.forward;
        }
        else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
        {
            direction = Vector3.back;
            // Debug.Log("backward");
        }
        else if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
        {
            direction = Vector3.left;
            // Debug.Log("left");
        }
        else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
        {
            direction = Vector3.right;
            // Debug.Log("right");
        }

        if(direction != Vector3.zero)
        {
            Vector3 targetPosition = transform.position + direction * moveDistance;
            if(targetPosition.z<minZ)
            {
                return;
            }

            FindFirstObjectByType<CameraFollow>().StartFollowing();
            isMoving = true;
            StartCoroutine(Move(direction));
        }
    }

    // cororoutine for player moving animation
    System.Collections.IEnumerator Move(Vector3 direction)
    {
        Vector3 startPosition = transform.position;
        Vector3 targetPosition = startPosition + direction * moveDistance;
        Quaternion targetRotation = Quaternion.LookRotation(direction);
        float elapsed = 0f;
        float duration = 1f / moveSpeed;
        while(elapsed < duration)
        {
            float t = elapsed / duration;
            Vector3 currentPosition = Vector3.Lerp(
                startPosition,
                targetPosition,
                t
            );
            currentPosition.y += Mathf.Sin(t*Mathf.PI) *jumpHeight;
            transform.position=currentPosition;

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                t
            );

            elapsed += Time.deltaTime;
            yield return null;
        }
        transform.position = targetPosition;
        transform.rotation = targetRotation;
        isMoving = false;
    }

    public void ResetPlayer()
    {
        StopAllCoroutines();
        isMoving=false;
        transform.position = startingPosition;
        transform.rotation = startingRotation;
    }
}
