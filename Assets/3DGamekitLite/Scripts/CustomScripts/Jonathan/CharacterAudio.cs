using UnityEngine;
using FMOD.Studio;
using FMODUnity;

[CreateAssetMenu(fileName = "CharacterAudio", menuName = "Scriptable Objects/CharacterAudio")]
public class CharacterAudio : ScriptableObject
{
    //Event References to Ellen and her sounds
    [Header("Foley Sounds")]
    [SerializeField] public EventReference footstepEvent;
    [SerializeField] public EventReference jumpEvent;
    [SerializeField] public EventReference landEvent;
    [SerializeField] public EventReference damageEvent;

    //Attack sounds for the spitter and chomper
    [Header("Attack Sounds")] 
    [SerializeField]
    public EventReference meleeAttack;
    public EventReference spitterAttack;
    public EventReference chomperBite;

    //Event Reference for both the chomper and spitter death
    [Header("Death Sounds")] [SerializeField]
    public EventReference deathEvent;
    
    //All the Event References to the grenadier
    [Header("Grenadier Sounds")] [SerializeField]
    public EventReference grenadierDeathEvent;
    public EventReference grenadierDamageEvent;
    public EventReference grenadierShieldEvent;
    public EventReference grenadierGrenadeEvent;
    public EventReference grenadierPunchEvent;
    public EventReference grenadierWalkEvent;

}
