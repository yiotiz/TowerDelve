using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
[RequireComponent(typeof(AudioSource))]
public class MenuButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    private Button btn;
    private Vector3 originalScale;
    private bool interactableDelay;

    [Header("Hover/Click Scaling")]
    [Range(1f, 1.5f)] public float hoverScale = 1.1f;
    [Range(1f, 1.5f)] public float pressedScale = 1.05f;
    public float scaleSpeed = 8f;

    private Vector3 targetScale;

    [Header("Sound Settings")]
    public AudioClip hoverSound;
    public AudioClip clickSound;
    private AudioSource audioSource;

    void Start()
    {
        btn = GetComponent<Button>();
        audioSource = GetComponent<AudioSource>();
        originalScale = transform.localScale;
        targetScale = originalScale;
        interactableDelay = btn.interactable;

        // optional: make sure audio source isn’t playing by default
        audioSource.playOnAwake = false;
    }

    void Update()
    {
        // Smooth scaling animation
        transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.deltaTime * scaleSpeed);

        // Watch for interactable state changes (optional visual feedback)
        interactableDelay = btn.interactable;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (btn.interactable)
        {
            targetScale = originalScale * hoverScale;
            PlaySound(hoverSound);
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (btn.interactable)
        {
            targetScale = originalScale * pressedScale;
            PlaySound(clickSound);
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (btn.interactable)
        {
            targetScale = originalScale * hoverScale;
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        targetScale = originalScale;
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip != null && audioSource != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }
}
