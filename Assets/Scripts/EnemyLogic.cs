using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class EnemyLogic : MonoBehaviour
{
    private GameObject player;
    public GameObject Controller;
    private UIController UI;
    private NavMeshAgent agent;
    private AudioSource sfx;

    [Header("Health")]
    public float maxhealth = 5f;
    public float health;
    public Slider healthSlider;

    [Header("VFX & Audio")]
    [Tooltip("ParticleSystem or VFX Graph prefab to spawn on death")]
    public GameObject deathVFX;
    [Tooltip("How long to keep the spawned VFX before destroying it")]
    public float vfxLifetime = 3f;
    [Tooltip("Optional override for death sound (uses attached AudioSource clip if null)")]
    public AudioClip deathSfx;
    [Tooltip("Delay before destroying enemy object (gives time for other scripts to react)")]
    public float destroyDelay = 0f;

    private bool isDead = false;

    void Start()
    {
        player = GameObject.FindWithTag("Player");
        agent = GetComponent<NavMeshAgent>();
        sfx = GetComponent<AudioSource>();

        if (!Controller) Controller = GameObject.FindWithTag("GameController");
        if (Controller) UI = Controller.GetComponent<UIController>();

        health = maxhealth;
        if (healthSlider)
        {
            healthSlider.minValue = 0f;
            healthSlider.maxValue = maxhealth;
            healthSlider.value = maxhealth;
        }
    }

    void Update()
    {
        if (isDead) return;

        if (agent && agent.enabled && player)
            agent.destination = player.transform.position;

        // Failsafe kill if it falls off map or gets buried
        if (player && ((transform.position.y + 5.0f < player.transform.position.y) || transform.position.y <= 0.0f))
            Death();
    }

    public void onHit()
    {
        if (isDead) return;

        health -= 0.50f;
        if (healthSlider) healthSlider.value = Mathf.Max(0f, health);

        if (health <= 0.0f)
            Death();
    }

    void OnTriggerStay(Collider other)
    {
        if (isDead) return;

        if (other.CompareTag("Player") && Controller)
        {
            // You may want cooldowns here to avoid spamming
            Controller.SendMessage("onHit", SendMessageOptions.DontRequireReceiver);
        }
    }

    private void Death()
    {
        if (isDead) return;
        isDead = true;

        // Stop movement & interactions immediately
        if (agent) agent.enabled = false;
        foreach (var c in GetComponents<Collider>()) c.enabled = false;

        // Play SFX at world position
        var clip = deathSfx ? deathSfx : (sfx ? sfx.clip : null);
        if (clip) AudioSource.PlayClipAtPoint(clip, transform.position);

        // Spawn & clean up VFX
        if (deathVFX)
        {
            var vfx = Instantiate(deathVFX, transform.position, Quaternion.identity);
            Destroy(vfx, vfxLifetime);
        }

        // Optional: hide health UI instantly
        if (healthSlider) healthSlider.gameObject.SetActive(false);

        // Notify game UI/manager
        if (UI) UI.Kill();

        // Finally remove the enemy
        Destroy(gameObject, destroyDelay);
    }
}
