using UnityEngine;
using FMODUnity;

namespace _3DGamekitLite.Scripts.CustomScripts.Jonathan
{
    public class BossAudioScript : MonoBehaviour
    {
        [SerializeField] private CharacterAudio bossAudioData;

        public void MeleeAttackPlay()
        {
            // This is where the oneshot for melee attack plays
            RuntimeManager.PlayOneShot(
                bossAudioData.grenadierPunchEvent,
                transform.position
            );
        }

        public void GrenadeAttackPlay()
        {
            // This is where the oneshot for grenade launch attack plays
            RuntimeManager.PlayOneShot(
                bossAudioData.grenadierGrenadeEvent,
                transform.position
            );
        }

        public void WalkAudioPlay()
        {
            //This is where the oneshot for the walking audio plays
            RuntimeManager.PlayOneShot(
                bossAudioData.grenadierWalkEvent,
                transform.position
            );
        }

        public void DamageAudioPlay()
        {
            //This is where the oneshot for the boss taking damage plays
            RuntimeManager.PlayOneShot(
                bossAudioData.grenadierDamageEvent,
                transform.position
            );
        }

        public void DeathAudioPlay()
        {
            //This is the one-shot for when the boss dies plays
            RuntimeManager.PlayOneShot(
                bossAudioData.grenadierDeathEvent,
                transform.position
            );
        }

        public void ShieldAudioPlay()
        {
            //This is where the one-shot for when the boss uses his energy shield plays
            RuntimeManager.PlayOneShot(
                bossAudioData.grenadierShieldEvent,
                transform.position
            );
        }
    }
}