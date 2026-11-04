using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playerManager : MonoBehaviour
{
    // this script is attached to the gamemanager object.
    //tutorial used
    //https://youtu.be/xppompv1DBg?si=Fwt6G4p4G2xZdC3k
    #region Singleton
    
    public static playerManager instance;

    void Awake()
    {
        instance = this;
    }

    #endregion

    public GameObject player;
}