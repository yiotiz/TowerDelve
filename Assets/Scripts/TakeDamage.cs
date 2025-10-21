using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public class TakeDamageScript : MonoBehaviour
{
    [Range(0f, 1f)]
    public float intensity = 0.4f;

    private PostProcessVolume _volume;
    private Vignette _vignette;

    void Start()
    {
        _volume = GetComponent<PostProcessVolume>();
        if (_volume == null)
        {
            Debug.LogError("No PostProcessVolume found on this object!");
            return;
        }

        _volume.profile.TryGetSettings(out _vignette);
        if (_vignette == null)
        {
            Debug.LogError("No Vignette effect found in PostProcess profile!");
        }
        else
        {
            _vignette.enabled.Override(false);
        }
    }

    public IEnumerator TakeDamageEffect()
    {
        if (_vignette == null)
            yield break;

        _vignette.enabled.Override(true);
        _vignette.intensity.Override(intensity);

        yield return new WaitForSeconds(0.2f);

        // Fade out the red vignette smoothly
        float fadeSpeed = 0.02f;
        while (_vignette.intensity.value > 0f)
        {
            _vignette.intensity.Override(_vignette.intensity.value - fadeSpeed);
            yield return new WaitForSeconds(0.02f);
        }

        _vignette.enabled.Override(false);
    }
}
