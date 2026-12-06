using UnityEngine;

/// <summary>
/// Call PlayFootstep from animation events at actual left/right foot contact.
/// Surface selection is intentionally exposed as an enum for project integration.
/// </summary>
public class RebelsFootstepEmitter : MonoBehaviour
{
    public enum Surface { Concrete, Metal, Wood, Gravel, Office, Ramp }
    public AudioSource source;
    public AudioClip concrete;
    public AudioClip metal;
    public AudioClip wood;
    public AudioClip gravel;
    public AudioClip office;
    public AudioClip ramp;
    [Range(0f, 1.5f)] public float baseVolume = 1f;

    public void PlayFootstep(string surfaceName)
    {
        if (!source) return;
        Surface s;
        if (!System.Enum.TryParse(surfaceName, true, out s)) s = Surface.Concrete;
        AudioClip clip = concrete;
        switch (s)
        {
            case Surface.Metal: clip = metal; break;
            case Surface.Wood: clip = wood; break;
            case Surface.Gravel: clip = gravel; break;
            case Surface.Office: clip = office; break;
            case Surface.Ramp: clip = ramp; break;
        }
        if (clip) source.PlayOneShot(clip, baseVolume);
    }
}
