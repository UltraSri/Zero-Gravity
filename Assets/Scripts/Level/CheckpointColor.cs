using UnityEngine;

public class CheckpointColor : MonoBehaviour
{
    [SerializeField] private Renderer checkpointRenderer;
    [SerializeField] private Color activatedColor = Color.cyan;
    [SerializeField] private string checkpointId = "Checkpoint1";

    private string SaveKey => "Checkpoint_" + checkpointId;
    private bool isActivated;

    private void Start()
    {
        isActivated = PlayerPrefs.GetInt(SaveKey, 0) ==1;


        if(isActivated)
        checkpointRenderer.material.color = activatedColor;
    }

    private void OnTriggerEnter(Collider other)
    {
        if(isActivated || !other.CompareTag("Player")) return;

        isActivated = true;
        checkpointRenderer.material.color = activatedColor;

        PlayerPrefs.SetInt(SaveKey, 1);
        PlayerPrefs.Save();
    }
}