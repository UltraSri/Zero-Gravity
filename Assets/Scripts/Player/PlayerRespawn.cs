using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    private Vector3 respawnPosition;
    private Quaternion respawnRotation;

    private CharacterController characterController;
    private Rigidbody body;

    private void Awake()
    {
        respawnPosition = transform.position;
        respawnRotation = transform.rotation;

        characterController = GetComponent<CharacterController>();
        body = GetComponent<Rigidbody>();
    }

    public void SetCheckPoint(Transform checkpoint)
    {
        respawnPosition = checkpoint.position;
        respawnRotation = checkpoint.rotation;
    }

    public void Respawn()
    {
        if (characterController != null)
            characterController.enabled = false;

        transform.SetPositionAndRotation(respawnPosition, respawnRotation);

        if(body != null)
        {
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
        }
        if (characterController != null)
            characterController.enabled = true;
    }
}
