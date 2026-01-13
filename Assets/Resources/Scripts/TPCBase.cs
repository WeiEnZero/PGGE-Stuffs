using UnityEngine;
using System;
using System.Collections;


//abstract class holds the camera and player positions and requires subclasses to define how the camera updates its position.
public abstract class TPCBase
{
    protected Transform mCameraTransform;
    protected Transform mPlayerTransform;

    public Transform CameraTransform
    { 
        get {
            return mCameraTransform;
            }
    }

    public Transform PlayerTransform
    {
        get {  
            
            return mPlayerTransform; 
        }
    }

    public TPCBase (Transform mCameraTransform, Transform mPlayerTransform)
    {
        this.mCameraTransform = mCameraTransform;
        this.mPlayerTransform = mPlayerTransform;
    }

    public abstract void Update();
}
