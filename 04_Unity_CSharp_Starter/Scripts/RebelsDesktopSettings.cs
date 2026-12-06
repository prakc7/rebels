using UnityEngine;

public class RebelsDesktopSettings : MonoBehaviour
{
    const string MasterKey = "REBELS_AUDIO_MASTER";
    const string MusicKey = "REBELS_AUDIO_MUSIC";
    const string SfxKey = "REBELS_AUDIO_SFX";
    const string MouseKey = "REBELS_MOUSE_SENS";
    const string FovKey = "REBELS_CAMERA_FOV";

    public AudioSource musicSource;
    public AudioSource sfxSource;
    public Camera gameplayCamera;

    public float MasterVolume { get; private set; }
    public float MusicVolume { get; private set; }
    public float SfxVolume { get; private set; }
    public float MouseSensitivity { get; private set; }
    public float CameraFov { get; private set; }

    void Awake() { Load(); }

    public void SetMasterVolume(float value)
    {
        MasterVolume = Mathf.Clamp01(value);
        AudioListener.volume = MasterVolume;
        PlayerPrefs.SetFloat(MasterKey, MasterVolume);
    }

    public void SetMusicVolume(float value)
    {
        MusicVolume = Mathf.Clamp01(value);
        if (musicSource) musicSource.volume = MusicVolume;
        PlayerPrefs.SetFloat(MusicKey, MusicVolume);
    }

    public void SetSfxVolume(float value)
    {
        SfxVolume = Mathf.Clamp01(value);
        if (sfxSource) sfxSource.volume = SfxVolume;
        PlayerPrefs.SetFloat(SfxKey, SfxVolume);
    }

    public void SetMouseSensitivity(float value)
    {
        MouseSensitivity = Mathf.Clamp(value, 0.1f, 10f);
        PlayerPrefs.SetFloat(MouseKey, MouseSensitivity);
    }

    public void SetCameraFov(float value)
    {
        CameraFov = Mathf.Clamp(value, 55f, 100f);
        if (gameplayCamera) gameplayCamera.fieldOfView = CameraFov;
        PlayerPrefs.SetFloat(FovKey, CameraFov);
    }

    public void Save() { PlayerPrefs.Save(); }

    public void Load()
    {
        MasterVolume = PlayerPrefs.GetFloat(MasterKey, 1f);
        MusicVolume = PlayerPrefs.GetFloat(MusicKey, 0.7f);
        SfxVolume = PlayerPrefs.GetFloat(SfxKey, 1f);
        MouseSensitivity = PlayerPrefs.GetFloat(MouseKey, 2f);
        CameraFov = PlayerPrefs.GetFloat(FovKey, 75f);
        AudioListener.volume = MasterVolume;
        if (musicSource) musicSource.volume = MusicVolume;
        if (sfxSource) sfxSource.volume = SfxVolume;
        if (gameplayCamera) gameplayCamera.fieldOfView = CameraFov;
    }

    public void RestoreDefaults()
    {
        SetMasterVolume(1f);
        SetMusicVolume(0.7f);
        SetSfxVolume(1f);
        SetMouseSensitivity(2f);
        SetCameraFov(75f);
        Save();
    }
}
