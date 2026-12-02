using UnityEngine;
using FMODUnity;

public class ChomperAudio : MonoBehaviour
{
    [SerializeField] private CharacterAudio chomperAudioData;

    public void BiteAudioPlay()
    {
        RuntimeManager.PlayOneShot(
            chomperAudioData.chomperBite,
            transform.position
        );
    }
    public void DeathAudioPlay()
    {
        RuntimeManager.PlayOneShot(
            chomperAudioData.deathEvent,
            transform.position
        );
    }
}