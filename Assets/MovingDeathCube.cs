using UnityEngine;

public class MovingDeathCube : MonoBehaviour
{
    public float moveDistance = 5f;   // how far to move
    public float moveSpeed = 2f;      // how fast it moves
    public bool reverse = false;      // should this one move opposite?

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        // Normal ping-pong movement
        float offset = Mathf.PingPong(Time.time * moveSpeed, moveDistance);

        // If reverse is true, flip the movement phase
        if (reverse)
            offset = moveDistance - offset;

        // Move along Z axis
        transform.position = startPos + new Vector3(0, 0, offset - moveDistance / 2f);
    }
}
