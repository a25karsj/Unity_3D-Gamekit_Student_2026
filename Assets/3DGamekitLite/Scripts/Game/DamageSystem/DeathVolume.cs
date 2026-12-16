using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using FMODUnity;

namespace Gamekit3D
{
    [RequireComponent(typeof(Collider))]
    public class DeathVolume : MonoBehaviour
    {
        [SerializeField] private EventReference acidSplashEvent;

        void OnTriggerEnter(Collider other)
        {
            var pc = other.GetComponent<PlayerController>();

            if (pc != null)
            {
                RuntimeManager.PlayOneShot(acidSplashEvent, other.transform.position);
              // This calls the player death method
                pc.Die(new Damageable.DamageMessage());
            }

            // Checks if the GameObject is an enemy and kills it!
            if (other.gameObject.layer == LayerMask.NameToLayer("Enemy"))
            {
                Debug.Log("Entered deathvolume: " + other.name);

                var dam = other.GetComponent<Damageable>();
                dam.OnDeath.Invoke();
            }
        }

        void Reset()
        {
            if (LayerMask.LayerToName(gameObject.layer) == "Default")
                gameObject.layer = LayerMask.NameToLayer("Environment");

            var c = GetComponent<Collider>();

            if (c != null)
                c.isTrigger = true;
        }
    }
}