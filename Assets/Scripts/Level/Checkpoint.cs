using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    private static Vector3 savedPosition;
    private static Quaternion savedRotation;
    public static bool HasSavedCheckpoint { get; private set; }

    [SerializeField] private Renderer checkpointRenderer;
    [SerializeField] private Color activatedColor = Color.cyan;
    [SerializeField] private string checkpointId = "Checkpoint1";

    private string SaveKey => "Checkpoint_" + checkpointId;
    private bool isActivated;

    private void Start()
    {
        if (checkpointRenderer == null)
            checkpointRenderer = GetComponent<Renderer>();

        isActivated = PlayerPrefs.GetInt(SaveKey, 0) == 1;
        if (isActivated && checkpointRenderer != null)
            checkpointRenderer.material.color = activatedColor;
    }

    private void OnTriggerEnter(Collider other)
    {
        PlayerRespawn playerRespawn = other.GetComponentInParent<PlayerRespawn>();
        if (playerRespawn == null && !other.CompareTag("Player"))
            return;

        if (playerRespawn != null)
            playerRespawn.SetCheckPoint(transform);

        SavePosition();

        if (isActivated)
            return;

        isActivated = true;
        if (checkpointRenderer != null)
            checkpointRenderer.material.color = activatedColor;

        PlayerPrefs.SetInt(SaveKey, 1);
        PlayerPrefs.Save();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Player") ||
            collision.collider.GetComponentInParent<PlayerMovement>() != null)
            SavePosition();
    }

    private void SavePosition()
    {
        savedPosition = transform.position;
        savedRotation = transform.rotation;
        HasSavedCheckpoint = true;
        Debug.Log("Checkpoint saved.");
    }

    public static bool RespawnPlayer(GameObject player)
    {
        if (player == null || !HasSavedCheckpoint)
            return false;

        CharacterController controller = player.GetComponent<CharacterController>();
        if (controller != null)
            controller.enabled = false;

        Rigidbody body = player.GetComponent<Rigidbody>();
        if (body != null)
        {
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
        }

        player.transform.SetPositionAndRotation(savedPosition, savedRotation);

        if (controller != null)
            controller.enabled = true;

        return true;
    }
}
