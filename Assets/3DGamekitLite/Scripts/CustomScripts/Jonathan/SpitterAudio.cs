using UnityEngine;
using FMODUnity;

public class SpitterAudio : MonoBehaviour
{
    [SerializeField] private CharacterAudio spitterAudioData;

    public void AttackAudioPlay()
    {
        //This is where the spitter attack plays
        RuntimeManager.PlayOneShot(
            spitterAudioData.spitterAttack,
            transform.position
        );
    }
    
    public void DeathAudioPlay()
    {
        //This is where the shared death sound with the chomper plays
        RuntimeManager.PlayOneShot(
            spitterAudioData.deathEvent,
            transform.position
        );
    }
}