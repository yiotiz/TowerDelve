using UnityEngine;
using UnityEngine.AI;
using Unity.AI.Navigation;
using System.Collections;
using System.Collections.Generic;

[RequireComponent(typeof(Rigidbody))]
public class ElevatorLogic : MonoBehaviour
{
    [Tooltip("Upward speed in meters per second")]
    public float speed = 1.0f;              // ↓ set this lower to slow it down
    public GameObject Tower;
    private GameObject Controller;
    private Bounds Bound;
    Vector3 startPosition, targetPosition;
    float towerHeight;
    Rigidbody rb;
    public GameObject Mon1;
    public GameObject Mon2;
    public GameObject Mon3;
    private int monCount = 1;
    private int level = 0;

    Vector3 lastPos;
    public Vector3 PlatformDelta { get; private set; }

    public bool Advance = false;
    public bool Moving = false;
    private NavMeshSurface surface;

    // --- ADDED: win effects config ---
    [Header("Win Effects")]
    public GameObject winVFX;           // VFX prefab to spawn at PLAYER
    public float winVFXLifetime = 3f;   // seconds to keep spawned VFX
    public AudioClip winSfx;            // SFX to play at PLAYER
    private GameObject player;          // cached Player
    private bool winPlayed = false;     // ensure fire once
    // ---------------------------------

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        surface = GetComponent<NavMeshSurface>();
        Controller = GameObject.FindWithTag("GameController");
        Bound = GetComponent<Renderer>().bounds;
        towerHeight = Tower.GetComponent<Renderer>().bounds.size.y;
        startPosition = transform.position;
        targetPosition = startPosition;

        lastPos = transform.position;
        Moving = true;

        // ADDED: cache player (optional fallback used below)
        player = GameObject.FindWithTag("Player");
    }

    void Update()
    {
        if (Moving)
        {
            // Move at constant speed (m/s) toward target
            Vector3 newPos = Vector3.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);
            transform.position = newPos;

            // Track per-frame delta for carrying passengers
            PlatformDelta = transform.position - lastPos;
            lastPos = transform.position;
            if (Vector3.Distance(transform.position, targetPosition) < 0.01f)
            {
                Moving = false;
                Controller.SendMessage("startWave", monCount);
                StartCoroutine(spawnMonsters());
            }
        }

        // Advance to next floor
        if (Advance && level < 3)
        {
            Advance = false;
            Moving = true;
            level += 1;
            if (level > 1)
            {
                monCount += 5;
            }
            else
            {
                monCount += 4;
            }
            startPosition = transform.position;
            targetPosition = startPosition + new Vector3(0f, towerHeight, 0f);
        }

        // *** ADDED: final level reached → play win SFX/VFX at player ***
        if (Advance && level >= 3)
        {
            Advance = false; // consume the press so it doesn't spam
            if (!winPlayed)
            {
                winPlayed = true;

                Vector3 fxPos = (player != null) ? player.transform.position : transform.position;

                if (winVFX)
                {
                    var v = Instantiate(winVFX, fxPos, Quaternion.identity);
                    Destroy(v, winVFXLifetime);
                }

                if (winSfx)
                {
                    AudioSource.PlayClipAtPoint(winSfx, fxPos);
                }

                // (Optional) you can also notify UI/Controller here:
                // Controller.SendMessage("OnPlayerWon", SendMessageOptions.DontRequireReceiver);
            }
        }
    }

    private IEnumerator spawnMonsters()
    {
        surface.BuildNavMesh(); // Navmesh is static so this'll re-bake at each layer.
        yield return new WaitForSeconds(0.5f);

        for (int i = 0; i < monCount; i++)
        {
            float margin = 0.5f;
            float Ranx = Random.Range(Bound.min.x + margin, Bound.max.x - margin);
            float Ranz = Random.Range(Bound.min.z + margin, Bound.max.z - margin);
            float Y = transform.position.y + 0.5f;
            Vector3 ranPosition = new Vector3(Ranx, Y, Ranz);

            NavMeshHit hit;
            if (NavMesh.SamplePosition(ranPosition, out hit, 10.0f, NavMesh.AllAreas))
            {
                ranPosition = hit.position;
            }

            float ran = Random.value;
            if (ran < 0.33)
            {
                GameObject Monster = Instantiate(Mon2, ranPosition, Quaternion.identity);
            }
            else if (ran < 0.66)
            {
                GameObject Monster = Instantiate(Mon1, ranPosition, Quaternion.identity);
            }
            else
            {
                GameObject Monster = Instantiate(Mon3, ranPosition, Quaternion.identity);
            }

            yield return new WaitForSeconds(3.0f);
        }
    }
}
