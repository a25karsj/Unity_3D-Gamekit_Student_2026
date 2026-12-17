using UnityEngine;
using FMODUnity;

public class ChomperAudio : MonoBehaviour
{
    [SerializeField] private CharacterAudio chomperAudioData;

    public void BiteAudioPlay()
    {
        //This is where I play my oneshot for the bite attack
        RuntimeManager.PlayOneShot(
            chomperAudioData.chomperBite,
            transform.position
        );
    }
    public void DeathAudioPlay()
    {
        //This is where I play my oneshot for the death sound
        RuntimeManager.PlayOneShot(
            chomperAudioData.deathEvent,
            transform.position
        );
    }
}