using System;
using UnityEngine;
using FMOD.Studio;
using FMODUnity;

public enum AmbianceType
{
 None, Jungle, Cave
}

public class AmbianceManager : MonoBehaviour
{
    public static AmbianceManager Instance { get; private set; }
    
        [SerializeField]  private AmbianceType currentAmbiance = AmbianceType.None;
    
   [SerializeField]  private StudioEventEmitter jungleEmitter, caveEmitter;
   private StudioEventEmitter currentEmitter;
    
    

    private void Awake()
    {
        //Singleton pattern setup, make sure there are only one instance of this class
        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
        }
        DontDestroyOnLoad(this);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    
    {
        
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
// Compares the incoming AmbianceType and sets currentEmitter to the corresponding AmbianceEmitter
    public void GetEmitter(AmbianceType ambianceType)
    {
        switch (ambianceType)
        {
            case AmbianceType.None:
                break;
            case AmbianceType.Jungle:
                currentEmitter = jungleEmitter;
                break;
            case AmbianceType.Cave:
                currentEmitter = caveEmitter;
                break;
        }
    }
    
    public void PlayAmbiance(AmbianceType ambType)
    {
        // Stop the currently playing ambiance
        switch (currentAmbiance)
        {
            case AmbianceType.Jungle:
                jungleEmitter.Stop();
                break;

            case AmbianceType.Cave:
                caveEmitter.Stop();
                break;
        }

        // Play the new ambiance
        GetEmitter(ambType);

        if (currentEmitter != null)
        {
            currentEmitter.Play();
        }

        // Remember which ambiance is now playing
        currentAmbiance = ambType;
    }
}
