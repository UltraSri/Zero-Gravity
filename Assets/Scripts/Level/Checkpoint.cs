using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    private static Vector3 savedPosition;
    private static Quaternion savedRotation;
    public static bool HasSavedCheckpoint { get; private set; }

    private void OnTriggerEnter(Collider other)
    {
        SaveIfPlayer(other);
    }

    private void OnCollisionEnter(Collision collision)
    {
        SaveIfPlayer(collision.collider);
    }

    private void SaveIfPlayer(Collider playerCollider)
    {
        PlayerMovement playerMovement = playerCollider.GetComponentInParent<PlayerMovement>();
        if (playerMovement == null && !playerCollider.CompareTag("Player"))
            return;

        savedPosition = transform.position;
        savedRotation = transform.rotation;
        HasSavedCheckpoint = true;
        Debug.Log("Checkpoint saved.");
    }

    // Call this from the player's existing death or fall-reset logic.
    public static bool RespawnPlayer(GameObject player)
    {
        if (player == null || !HasSavedCheckpoint)
            return false;

        Rigidbody body = player.GetComponent<Rigidbody>();
        if (body != null)
        {
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
        }

        player.transform.SetPositionAndRotation(savedPosition, savedRotation);
        return true;
    }
}