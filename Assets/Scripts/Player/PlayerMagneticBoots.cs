using System.Net.Mail;
using System.Runtime.CompilerServices;
using NUnit.Framework;
using Unity.Hierarchy.Editor;
using Unity.Tutorials.Editor;
using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMagneticBoots : MonoBehaviour
{
    [Header("Magnetic Boots")]
    [SerializeField] private KeyCode activationKey = KeyCode.E;

    [Header("Surface Detection")]
    [SerializeField] private float attractionRange = 2.5f;

    private PlayerGravity playerGravity;
    private bool isOnMagneticSurface;
    private bool previousZeroGravity;

    [Header("Magnetic Attraction")]
    [SerializeField] private float attractionForce = 15f;
    [SerializeField] private float maximumAttractionSpeed = 12f;

    private Rigidbody rb;
    private Vector3 attractionTarget;
    private Collider nearestMagneticCollider;
    private bool isAttached;
    [SerializeField] private float attachmentDistance = 1.25f;
    [SerializeField] private float detachDistance = 2f;
    private Collider attachedMagneticCollider;
    [SerializeField] private float surfaceSwitchMargin = 0.25f;
    private float surfaceSwitchLockUntil;
    [SerializeField] private float surfaceSwitchLockDuration = 0.75f;
    public bool IsAttached => isAttached;
    public Vector3 SurfaceNormal { get; private set; }

    public bool BootsActive { get; private set; }
    [Header("Visual Effects")]
    [SerializeField] private ParticleSystem magneticBootsEffect;
    [SerializeField] private ParticleSystem magneticAttachEffect;
    [SerializeField] private ParticleSystem  magneticDetachEffect;
    [Header("Magnetic Glow")]
    [SerializeField] private MeshRenderer playerMeshRenderer;
    [SerializeField] private Material originalMaterial;
    [SerializeField] private Material magneticGlowMaterial;
    [Header("Magnetic Audio")]
    [SerializeField] private AudioSource magneticAudioSource;
    [SerializeField] private AudioClip activationSound;
    [SerializeField] private AudioClip attachmentSound;
    [SerializeField] private AudioClip detachmentSound;
    [SerializeField] private AudioSource bootAudio;
    [SerializeField] private AudioSource attachmentAudio;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        playerGravity = GetComponent<PlayerGravity>();
    }

    private void Update()
    {
        if (!BootsActive)
            FindNearestMagneticSurface();

        if(Input.GetKeyDown(activationKey))
        {
            ToggleBoots();
        }
    }

    private void FixedUpdate()
{
    if (!BootsActive)
        return;

    FindNearestMagneticSurface();

    if (nearestMagneticCollider == null && !isAttached)
        return;

    Vector3 direction = -SurfaceNormal;

    float distance = Vector3.Distance(
        transform.position,
        attractionTarget
    );

    if (isAttached)
    {
        if (attachedMagneticCollider == null || Vector3.Distance(transform.position, attachedMagneticCollider.ClosestPoint(transform.position)) > detachDistance)
        {
            Debug.Log("Magnetic Detach Effect Triggered");
        
            if(magneticDetachEffect != null)
                {
                    magneticDetachEffect.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                    magneticDetachEffect.Play();
                    Debug.Log("Detach Particles Played");
                }
                else
                {
                    Debug.LogWarning("Detach Particles Not Played");
                }
            isAttached = false;
            attachedMagneticCollider = null;
            BootsActive = false;

            if (magneticAudioSource != null && detachmentSound != null)
                {
                    magneticAudioSource.PlayOneShot(detachmentSound);
                }


            if (playerGravity != null)
            {
                playerGravity.SetZeroGravity(previousZeroGravity);
            }

            Debug.Log("Magnetic boots automatically detached!");
        }

        return;
    }

    if (distance <= attachmentDistance)
    {
        rb.linearVelocity = Vector3.zero;

        if(!isAttached && magneticAttachEffect != null)
            {
                magneticAttachEffect.Play();
            }
        
        isAttached = true;

        if (attachmentSound != null)
        {
            AudioSource attachSource = attachmentAudio != null
                ? attachmentAudio
                : magneticAudioSource;

            if (attachSource != null)
                attachSource.PlayOneShot(attachmentSound);
            else
                AudioSource.PlayClipAtPoint(attachmentSound, transform.position);
        }

        attachedMagneticCollider = nearestMagneticCollider;
        return;

    }

    rb.AddForce(
        direction * attractionForce,
        ForceMode.Acceleration
    );

    rb.linearVelocity = Vector3.ClampMagnitude(
        rb.linearVelocity,
        maximumAttractionSpeed
    );
}

    private void FindNearestMagneticSurface()
    {
        isOnMagneticSurface = false;

        Collider previousSurface = attachedMagneticCollider;

        Collider bestAlternative = null;
        Vector3 bestAlternativePoint = Vector3.zero;
        float bestAlternativeDistance = Mathf.Infinity;

        Collider[] nearbyColliders = Physics.OverlapSphere(transform.position, attractionRange, ~0, QueryTriggerInteraction.Ignore);

        foreach(Collider nearbyCollider in nearbyColliders)
        {
            MagneticSurface surface = 
            nearbyCollider.GetComponentInParent<MagneticSurface>();

            if(surface == null)
            continue;

            if(BootsActive && isAttached && nearbyCollider == previousSurface)
            continue;

            Vector3 point = 
            nearbyCollider.ClosestPoint(transform.position);

            float distance = 
            Vector3.Distance(transform.position, point);

            if(distance < bestAlternativeDistance)
            {
                bestAlternativeDistance = distance;
                bestAlternative = nearbyCollider;
                bestAlternativePoint = point;

            }
        }
        if(BootsActive && isAttached && previousSurface != null)
        {
            Vector3 currentPoint =
            previousSurface.ClosestPoint(transform.position);

            float currentDistance = 
            Vector3.Distance(transform.position, currentPoint);

            if(bestAlternative != null && bestAlternativeDistance + surfaceSwitchMargin < currentDistance && Time.time >= surfaceSwitchLockUntil)
            {
                attachedMagneticCollider = bestAlternative;
                nearestMagneticCollider = bestAlternative;
                attractionTarget = bestAlternativePoint;
                surfaceSwitchLockUntil =
                Time.time + surfaceSwitchLockDuration;
            }
            else
            {
                nearestMagneticCollider = previousSurface;
                attractionTarget = currentPoint;
            }
        }
        else
        {
            nearestMagneticCollider = bestAlternative;
            attractionTarget = bestAlternativePoint;
        }

        isOnMagneticSurface = nearestMagneticCollider != null;

        if (nearestMagneticCollider != null)
        {
            Vector3 rawNormal = transform.position - attractionTarget;
            SurfaceNormal = GetSurfaceNormal(rawNormal);
        }
        else
        {
            SurfaceNormal = Vector3.zero;
        }
    }

    private Vector3 GetSurfaceNormal(Vector3 rawNormal)
    {
        if (rawNormal.sqrMagnitude <= 0.0001f)
            return SurfaceNormal;

        rawNormal.Normalize();

        return Mathf.Abs(rawNormal.x) > Mathf.Abs(rawNormal.y)
            ? new Vector3(Mathf.Sign(rawNormal.x), 0f, 0f)
            : new Vector3(0f, Mathf.Sign(rawNormal.y), 0f);
    }

    private void DetachFromSurface()
    {
        isAttached = false;
    }

    private void SetMagneticGlow(bool enabled)
    {
        if(playerMeshRenderer == null)
        return;

        playerMeshRenderer.material = enabled
        ? magneticGlowMaterial: originalMaterial;
    }
    private void DeactivateBoots()
    {
        if (!BootsActive)
            return;
            if(magneticDetachEffect != null)
        {
            magneticDetachEffect.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            magneticDetachEffect.Play();
            Debug.Log("Detach Effect Played From Deactivate Boots");
        }

        BootsActive = false;

        if(magneticAudioSource != null && detachmentSound != null)
        {
            magneticAudioSource.PlayOneShot(detachmentSound);
        }

        SetMagneticGlow(false);
        DetachFromSurface();
        nearestMagneticCollider = null;
        isOnMagneticSurface = false;
        SurfaceNormal = Vector3.zero;

        if (playerGravity != null)
            playerGravity.SetZeroGravity(previousZeroGravity);
    }

    private void ToggleBoots()
    {
        if (!BootsActive)
        {
            if (!isOnMagneticSurface)
            {
                Debug.Log("No magnetic surface detected!");
                return;
            }

            BootsActive = true;
            SetMagneticGlow(true);

            if (activationSound != null)
            {
                AudioSource activationSource = bootAudio != null
                    ? bootAudio
                    : magneticAudioSource;

                if (activationSource != null)
                    activationSource.PlayOneShot(activationSound);
                else
                    AudioSource.PlayClipAtPoint(activationSound, transform.position);
            }
            if(magneticBootsEffect != null)
            {
                magneticBootsEffect.Play();
            }

            if (playerGravity != null)
            {
                previousZeroGravity = playerGravity.IsZeroGravity;
                playerGravity.SetZeroGravity(true);
            }

            Debug.Log("Magnetic boots activated!");
        }
        else
        {
            DeactivateBoots();

            Debug.Log("Magnetic boots deactivated!");
        }

    }

    private void OnDisable()
    {
        if (BootsActive && playerGravity != null)
            playerGravity.SetZeroGravity(previousZeroGravity);

        BootsActive = false;
        DetachFromSurface();
        nearestMagneticCollider = null;
        isOnMagneticSurface = false;
        SurfaceNormal = Vector3.zero;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, attractionRange);
    }
}
