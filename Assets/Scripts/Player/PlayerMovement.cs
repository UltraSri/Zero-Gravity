
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 7f;
    [SerializeField] private float ceilingMoveSpeed = 12f;
    [SerializeField] private float acceleration = 25f;

    [Header("Zero Gravity Settings")]
    [SerializeField] private float zeroGravitySpeed = 7f;
    [SerializeField] private float zeroGravityAcceleration = 12f;
    [SerializeField] private float zeroGravityDrag = 4f;

    private Rigidbody rb;
    private PlayerGravity playerGravity;
    private PlayerMagneticBoots magneticBoots;
    private float horizontalInput;
    private float verticalInput;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        playerGravity = GetComponent<PlayerGravity>();
        magneticBoots = GetComponent<PlayerMagneticBoots>();
    }

    private void Update()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");
    }

    private void FixedUpdate()
    {
        Vector3 velocity = rb.linearVelocity;

        if (magneticBoots != null && magneticBoots.BootsActive)
        {
            Vector3 normal = magneticBoots.SurfaceNormal;

            Vector3 targetVelocity;

            if (Mathf.Abs(normal.x) > Mathf.Abs(normal.y))
            {
                targetVelocity = new Vector3(
                    0f,
                    verticalInput * moveSpeed,
                    0f
                );
            }

            else
            {
                float surfaceSpeed = normal.y < 0f
                ? ceilingMoveSpeed: moveSpeed;

                targetVelocity = new Vector3(
                    horizontalInput * surfaceSpeed, 0f, 0f);
                
            }
            
            Vector3 currentVelocity = new Vector3(
                velocity.x, velocity.y, 0f
            );

            currentVelocity = Vector3.MoveTowards(currentVelocity, targetVelocity, acceleration * Time.fixedDeltaTime);

            velocity.x = currentVelocity.x;
            velocity.y = currentVelocity.y;
        }
        else if (playerGravity != null && playerGravity.IsZeroGravity && 
        (magneticBoots == null || !magneticBoots.BootsActive))
        {
            Vector2 input = new Vector2(horizontalInput, verticalInput);
            input = Vector2.ClampMagnitude(input, 1f);

            Vector2 currentVelocity = new Vector2(velocity.x, velocity.y);

            if (input.sqrMagnitude > 0.01f)
            {
                currentVelocity = Vector2.MoveTowards(
                    currentVelocity,
                    input * zeroGravitySpeed,
                    zeroGravityAcceleration * Time.fixedDeltaTime
                );
            }
            else
            {
                currentVelocity = Vector2.MoveTowards(
                    currentVelocity,
                    Vector2.zero,
                    zeroGravityDrag * Time.fixedDeltaTime
                );
            }

            velocity.x = currentVelocity.x;
            velocity.y = currentVelocity.y;
        }
        else
        {
            velocity.x = Mathf.MoveTowards(
                velocity.x,
                horizontalInput * moveSpeed,
                acceleration * Time.fixedDeltaTime
            );
        }

        velocity.z = 0f;
        rb.linearVelocity = velocity;
    }
}

