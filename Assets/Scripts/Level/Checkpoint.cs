using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    private Renderer checkpointRenderer;

    private void Start()
    {
        checkpointRenderer = GetComponent<Renderer>();
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Something entered checkpoint: " + other.name);
        
        if(other.CompareTag("Player"))
        {
            Debug.Log("Checkpoint activated!");
        }
    }
}
