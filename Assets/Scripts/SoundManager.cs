using UnityEngine;

public class SoundManager : Singleton<SoundManager>
{


    public AudioSource placeSound;
    public AudioSource win;
    public AudioSource loss;
    public Transform soundEffectsMusic;

    protected override void Awake()
    {
        base.Awake();
    }
    public void PlayerPlaceMark()
    {
        if (!CheckActiveSoundEffectsMusic()) return;
        placeSound.Play(); 
    }
    public void PlayWinMusic()
    {
        if (!CheckActiveSoundEffectsMusic()) return;
        win.Play();
    }
    public void PlayLoseMusic()
    {
        if (!CheckActiveSoundEffectsMusic()) return;
        loss.Play();
    }

    private bool CheckActiveSoundEffectsMusic()
    {
        if(soundEffectsMusic.gameObject.activeSelf)
        {
            return true;
        }
        return false;
    }
}
