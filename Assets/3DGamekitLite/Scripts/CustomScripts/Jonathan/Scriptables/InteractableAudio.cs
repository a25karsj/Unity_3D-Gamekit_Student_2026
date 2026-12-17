using UnityEngine;
using FMOD.Studio;
using FMODUnity;

[CreateAssetMenu(fileName = "InteractableAudio", menuName = "Scriptable Objects/InteractableAudio")]
public class InteractableAudio : ScriptableObject
{
   // Declares a EventReference that holds a reference to our specific event
   [SerializeField] private EventReference pickupHealthAudio, boxDestroyAudio, switchAudio, doorEvent;

   //Declares a method that should play the pickupHealth sound without any 3D positioning
   public void PickUpHealthPlay()
   {
      //Plays a oneshot when the health is picked up
      RuntimeManager.PlayOneShot(pickupHealthAudio);
   }
   
   //Declared a method that should play the boxDestroyAudio with 3D-positioning by referencing a transform position
   public void BoxDestroyPlay(Transform objectTransform)
   {
      //Plays a oneshot when the box is destroyed
      RuntimeManager.PlayOneShot(boxDestroyAudio, objectTransform.position);
   }

   public void SwitchPlay(Transform objectTransform)
   {
      //Plays a oneshot when the switch is triggered
      RuntimeManager.PlayOneShot(switchAudio, objectTransform.position);
   }
   
   public EventInstance DoorOpen(EventInstance eventInstance, GameObject obj)
   {
      //This code controls a FMOD sound that starts when a door opens and continues until the door closes.
      eventInstance = RuntimeManager.CreateInstance(doorEvent);
      RuntimeManager.AttachInstanceToGameObject(eventInstance, obj, obj.GetComponent<Rigidbody>());
      eventInstance.start();
      return eventInstance;
   }

   public void DoorClose(EventInstance eventInstance)
   {
      eventInstance.keyOff();
      eventInstance.release();
   }
}
