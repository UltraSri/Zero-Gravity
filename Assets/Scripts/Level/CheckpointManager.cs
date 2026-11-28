using UnityEngine;

public class CheckpointManager : MonoBehaviour
{
    public static CheckpointManager Instance;

    public Vector3 CurrentCheckpoint { get; private set; }

    private void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        CurrentCheckpoint = GameObject.FindGameObjectWithTag("Player").transform.position;
    }

    public void SetCheckPoint(Vector3 position)
    {
        CurrentCheckpoint = position;
        Debug.Log("New respawn point saved!");
    }
}    
