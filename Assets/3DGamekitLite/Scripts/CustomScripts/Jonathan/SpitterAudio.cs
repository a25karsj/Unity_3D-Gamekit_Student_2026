using UnityEngine;
using FMODUnity;

public class SpitterAudio : MonoBehaviour
{
    [SerializeField] private CharacterAudio spitterAudioData;

    public void AttackAudioPlay()
    {
        RuntimeManager.PlayOneShot(
            spitterAudioData.spitterAttack,
            transform.position
        );
    }
}