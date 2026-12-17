using UnityEngine;
using FMOD.Studio;
using FMODUnity;

public class EllenAudio : MonoBehaviour
{
    //We declare a variable of the type CharacterAudio which holds references to our FMOD events
    [SerializeField] private CharacterAudio ellenAudioData;
    private EventInstance meleeInstance;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    public void MeleeAudioPlay(int comboValue, GameObject meleeObj)
    {
        // Initializes the meleeInstance with reference to the MeleeAttack EventReference that is held by ellenAudioData
        meleeInstance = RuntimeManager.CreateInstance(ellenAudioData.meleeAttack);
       
        //Attaches the newly created EventInstance to a unique GameObject that is recieved to the Method
        RuntimeManager.AttachInstanceToGameObject(meleeInstance, meleeObj);
        
        //Sets the FMOD Parameter by reference to its name, and sets it with the unique value from each animation
        meleeInstance.setParameterByName("ComboValue", comboValue);
        
        // Starts/plays the EventInstance
        meleeInstance.start();
        
        // Releases all the resources connected to this EventInstance
        meleeInstance.release();
        meleeInstance.clearHandle();
        
        //Debug.Log("Combo is " + comboValue);
    }

    public void FootStepAudioPlay(string tag, GameObject footObj)
    {
        EventInstance eventInstance = RuntimeManager.CreateInstance(ellenAudioData.footstepEvent);
        RuntimeManager.AttachInstanceToGameObject(eventInstance, footObj);
        eventInstance.setParameterByNameWithLabel("SurfaceType", tag);
        eventInstance.start();
        eventInstance.release();
        eventInstance.clearHandle();
    }
    public void JumpAudioPlay()
    {
        //This is where the jump audio plays
        RuntimeManager.PlayOneShot(ellenAudioData.jumpEvent, transform.position);
    }

    public void LandAudioPlay()
    {
        //This is where the landing audio plays
        RuntimeManager.PlayOneShot(ellenAudioData.landEvent, transform.position);
    }
    
    public void DamageAudioPlay()
    {
        //This is where the Ellen taking damage audio plays
        RuntimeManager.PlayOneShot(ellenAudioData.damageEvent, transform.position);
    }
}
