using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerGravity : MonoBehaviour
{
    private Rigidbody rb;

    public bool IsZeroGravity { get; private set;}

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void SetZeroGravity(bool enabled)
    {
        IsZeroGravity = enabled;
        rb.useGravity = !enabled;
    }
}
