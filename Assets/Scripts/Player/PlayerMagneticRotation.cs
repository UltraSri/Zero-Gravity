using UnityEngine;

public class PlayerMagneticRotation : MonoBehaviour
{
    [Header("Rotation Settings")]
    [SerializeField] private float rotationSpeed = 8f;

    private PlayerMagneticBoots magneticBoots;
    private Quaternion uprightRotation;
    private void Awake()
    {
        magneticBoots = 
        GetComponentInParent<PlayerMagneticBoots>();

        uprightRotation = transform.rotation;
    }

    private void Update()
    {
        Quaternion targetRotation = uprightRotation;

        if(magneticBoots != null && magneticBoots.BootsActive)
        {
            Vector3 surfaceNormal = magneticBoots.SurfaceNormal;

            if(surfaceNormal.sqrMagnitude > 0.01f)
            {
                targetRotation = Quaternion.FromToRotation(Vector3.up, surfaceNormal) * uprightRotation;
            }
        }

        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);

       
    }
}
