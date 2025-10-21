using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class SwordLogic : MonoBehaviour
{
    public Transform player;

    [HideInInspector]
    public bool canDamage = false; // Controlled by ComboAttack animation events

    [HideInInspector]
    public float damage; // Set by ComboAttack for each attack

    private BoxCollider triggerBox;

    void Start()
    {
        triggerBox = GetComponent<BoxCollider>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (!canDamage) return;

        if (other.CompareTag("Enemy"))
        {
            Debug.Log($"Hit enemy: {other.name}");

            EnemyLogic enemy = other.GetComponent<EnemyLogic>();
            if (enemy != null)
            {
                // Apply damage
                enemy.onHit();
            }

            Rigidbody body = other.attachedRigidbody;
            NavMeshAgent agent = other.GetComponent<NavMeshAgent>();

            if (body != null && agent != null)
            {
                // Calculate knockback direction based on player facing
                float yAngle = player.eulerAngles.y;
                Vector3 pushDir = Quaternion.Euler(0, yAngle, 0) * Vector3.forward;
                pushDir.Normalize();

                StartCoroutine(Knockback(body, agent, pushDir));
            }
        }
    }

    private IEnumerator Knockback(Rigidbody body, NavMeshAgent agent, Vector3 pushDir)
    {
        // Disable agent movement temporarily
        agent.isStopped = true;
        agent.updatePosition = false;
        agent.updateRotation = false;
        agent.enabled = false;

        // Make Rigidbody respond to physics
        body.isKinematic = false;
        body.useGravity = true;

        // Apply an initial knockback force
        Vector3 force = (pushDir + Vector3.up * 0.5f) * 4f;
        body.AddForce(force, ForceMode.VelocityChange);

        float timer = 0f;
        bool grounded = false;

        // Small wait to let physics act
        yield return new WaitForSeconds(0.2f);

        // Wait until the enemy is grounded or max 2 seconds
        while (!grounded && timer < 2.0f)
        {
            if (Physics.Raycast(body.position, Vector3.down, out RaycastHit hitInfo, 0.5f))
            {
                if (hitInfo.collider.CompareTag("Lava"))
                {
                    // Ignore lava, keep falling or skip warp
                    yield return null;
                    continue;
                }
                
                grounded = true;

                // Warp agent if it's above NavMesh
                float verticalDistance = body.position.y - hitInfo.point.y;
                if (verticalDistance > 0f && verticalDistance < 2f)
                {
                    NavMeshHit navHit;
                    if (NavMesh.SamplePosition(hitInfo.point, out navHit, 1f, NavMesh.AllAreas))
                        agent.Warp(navHit.position);
                }
            }

            if (agent == null || body == null) yield break;
            timer += Time.deltaTime;
            yield return null;
        }

        // Re-enable NavMeshAgent movement
        if (agent != null)
        {
            agent.updatePosition = true;
            agent.updateRotation = true;
            agent.isStopped = false;
            agent.enabled = true;
        }

        // Reset Rigidbody
        body.isKinematic = true;
        body.useGravity = false;
    }

    // Animation events to enable/disable sword hitbox
    public void EnableTriggerBox()
    {
        canDamage = true;
        if (triggerBox != null) triggerBox.enabled = true;
    }

    public void DisableTriggerBox()
    {
        canDamage = false;
        if (triggerBox != null) triggerBox.enabled = false;
    }
}
