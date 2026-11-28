using UnityEngine;

public class DeathZone : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        PlayerMovement player = other.GetComponentInParent<PlayerMovement>();

        if(player == null)
        return;

        GameObject playerObject = player.gameObject;

        bool respawned = Checkpoint.RespawnPlayer(playerObject);

        if(respawned)
        {
            Debug.Log("Player respawned at checkpoint!");
        }
        else
        {
            Debug.Log("No checkpoint saved yet!");
        }

    }
}
