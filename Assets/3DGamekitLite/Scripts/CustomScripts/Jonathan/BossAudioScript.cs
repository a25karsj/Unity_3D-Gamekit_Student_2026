using UnityEngine;
using FMODUnity;

namespace _3DGamekitLite.Scripts.CustomScripts.Jonathan
{
    public class BossAudioScript : MonoBehaviour
    {
        [SerializeField] private CharacterAudio bossAudioData;

        public void MeleeAttackPlay()
        {
            RuntimeManager.PlayOneShot(
                bossAudioData.grenadierPunchEvent,
                transform.position
            );
        }

        public void GrenadeAttackPlay()
        {
            RuntimeManager.PlayOneShot(
                bossAudioData.grenadierGrenadeEvent,
                transform.position
            );
        }

        public void WalkAudioPlay()
        {
            RuntimeManager.PlayOneShot(
                bossAudioData.grenadierWalkEvent,
                transform.position
            );
        }

        public void DamageAudioPlay()
        {
            RuntimeManager.PlayOneShot(
                bossAudioData.grenadierDamageEvent,
                transform.position
            );
        }

        public void DeathAudioPlay()
        {
            RuntimeManager.PlayOneShot(
                bossAudioData.grenadierDeathEvent,
                transform.position
            );
        }

        public void ShieldAudioPlay()
        {
            RuntimeManager.PlayOneShot(
                bossAudioData.grenadierShieldEvent,
                transform.position
            );
        }
    }
}