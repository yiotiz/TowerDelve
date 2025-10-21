using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class HitEffectURP : MonoBehaviour
{
    [Header("References")]
    public Volume volume; // assign your Global Volume here

    [Header("Pulse Shape")]
    public AnimationCurve pulseCurve = AnimationCurve.EaseInOut(0, 0, 0.25f, 1f);
    public float holdTime = 0.05f;       // time to keep the peak
    public float fadeTime = 0.35f;       // fade back to 0
    public Color edgeColor = Color.red;

    [Header("Max Intensities at Peak")]
    [Range(0f, 1f)] public float vignetteMax = 0.55f;
    [Range(0f, 1f)] public float chromaMax = 0.6f;
    [Range(-1f, 1f)] public float lensDistortMax = -0.08f; // negative = pinch

    Vignette vignette;
    ChromaticAberration chroma;
    LensDistortion lens;

    Coroutine pulseCo;

    void Awake()
    {
        if (!volume) volume = GetComponent<Volume>();

        if (!volume || !volume.profile)
        {
            Debug.LogError("HitEffectURP: Assign a Volume with a Profile.");
            enabled = false; return;
        }

        // Grab overrides (must exist in the profile)
        volume.profile.TryGet(out vignette);
        volume.profile.TryGet(out chroma);
        volume.profile.TryGet(out lens);

        if (!vignette) Debug.LogError("Add a Vignette override to the profile.");
        if (!chroma) Debug.LogError("Add a Chromatic Aberration override to the profile.");
        if (!lens) Debug.LogError("Add a Lens Distortion override to the profile.");

        // Set idle state
        if (vignette != null)
        {
            vignette.color.value = edgeColor;
            vignette.intensity.value = 0f;
            vignette.smoothness.value = 0.95f;
            vignette.rounded.value = true;
        }
        if (chroma != null) chroma.intensity.value = 0f;
        if (lens != null)
        {
            lens.intensity.value = 0f;
            lens.scale.value = 1f;
        }
    }

    public void Pulse()
    {
        if (!enabled) return;
        if (pulseCo != null) StopCoroutine(pulseCo);
        pulseCo = StartCoroutine(PulseRoutine());
    }

    IEnumerator PulseRoutine()
    {
        // Rise to peak (curve defines how fast)
        float t = 0f;
        float rise = pulseCurve.keys[pulseCurve.length - 1].time;
        while (t < rise)
        {
            float k = pulseCurve.Evaluate(t);
            Apply(k);
            t += Time.unscaledDeltaTime;
            yield return null;
        }
        Apply(1f);

        // Brief hold
        yield return new WaitForSecondsRealtime(holdTime);

        // Fade out
        float f = 0f;
        while (f < fadeTime)
        {
            float k = 1f - (f / fadeTime);
            Apply(k);
            f += Time.unscaledDeltaTime;
            yield return null;
        }
        Apply(0f);
        pulseCo = null;
    }

    void Apply(float k) // k: 0..1
    {
        if (vignette != null)
        {
            vignette.color.value = edgeColor;
            vignette.intensity.value = Mathf.Lerp(0f, vignetteMax, k);
        }
        if (chroma != null)
            chroma.intensity.value = Mathf.Lerp(0f, chromaMax, k);

        if (lens != null)
        {
            lens.intensity.value = Mathf.Lerp(0f, lensDistortMax, k);
            lens.scale.value = Mathf.Lerp(1f, 0.98f, k); // tiny squeeze at peak
        }
    }
}
