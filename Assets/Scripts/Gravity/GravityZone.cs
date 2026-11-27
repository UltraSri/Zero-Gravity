
using UnityEngine;

public class GravityZone : MonoBehaviour
{
    [Header("Gravity Settings")]
    [SerializeField] private bool zeroGravity = true;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerGravity playerGravity =
                other.GetComponent<PlayerGravity>();

            if (playerGravity != null)
            {
                playerGravity.SetZeroGravity(zeroGravity);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerGravity playerGravity =
                other.GetComponent<PlayerGravity>();

            if (playerGravity != null)
            {
                playerGravity.SetZeroGravity(false);
            }
        }
    }
}
