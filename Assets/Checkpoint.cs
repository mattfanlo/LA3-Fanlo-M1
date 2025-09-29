using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    private Renderer rend;
    private Color defaultColor = Color.gray;
    private Color activeColor = Color.green;
    private bool activated = false;

    void Start()
    {
        rend = GetComponent<Renderer>();
        if (rend != null)
        {
            rend.material.color = defaultColor; // starting color
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !activated)
        {
            PlayerController player = other.GetComponent<PlayerController>();
            if (player != null)
            {
                player.SetCheckpoint(transform.position + Vector3.up * 2f);

                activated = true;
                if (rend != null)
                {
                    rend.material.color = activeColor; // turn green
                }

                Debug.Log("Checkpoint activated: " + gameObject.name);
            }
        }
    }
}
