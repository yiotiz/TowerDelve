using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlatformPassenger : MonoBehaviour
{
    CharacterController cc;
    ElevatorLogic currentPlatform;

    [Tooltip("How far below feet to probe for the platform")]
    [SerializeField] float groundProbeDistance = 0.25f;

    [Tooltip("Layers considered as ground/platform. Leave as Everything if unsure.")]
    [SerializeField] LayerMask groundMask = ~0;

    void Awake()
    {
        cc = GetComponent<CharacterController>();
        // This helps prevent micro-stutters on moving platforms
        cc.minMoveDistance = 0f;
    }

    void Update()
    {
        // Detect what we're standing on this frame (small ray just under feet)
        Vector3 feet = new Vector3(cc.bounds.center.x, cc.bounds.min.y + 0.02f, cc.bounds.center.z);

        if (Physics.Raycast(feet, Vector3.down, out RaycastHit hit, groundProbeDistance, groundMask, QueryTriggerInteraction.Ignore))
        {
            currentPlatform = hit.collider.GetComponentInParent<ElevatorLogic>();
        }
        else
        {
            currentPlatform = null;
        }
    }

    void LateUpdate()
    {
        // After normal movement, ride the platform exactly by its motion this frame
        if (currentPlatform != null && cc.isGrounded)
        {
            cc.Move(currentPlatform.PlatformDelta);
        }
    }
}
