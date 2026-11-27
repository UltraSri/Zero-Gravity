using UnityEngine;

public class PlayerGroundCheck : MonoBehaviour
{
    [Header("Ground Detection")]
    [SerializeField] private Transform groundCheckPoint;
    [SerializeField] private float checkRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;

    public bool IsGrounded{get; private set;}

    private void FixedUpdate()
    {
        if(groundCheckPoint == null) return;

        IsGrounded = Physics.CheckSphere(groundCheckPoint.position, checkRadius, groundLayer, QueryTriggerInteraction.Ignore);
    }
}
