using System;
using System.Collections;
using TreeEditor;
using UnityEngine;
using static UnityEditor.Experimental.GraphView.GraphView;
using PGGE;


//public static class GameConstants
//{
  //  public static Vector3 CameraAngleOffset { get; set; }
   // public static Vector3 cameraPositionOffset { get; set; }
  //  public static float Damping { get; set; }
//}

public class ThirdPersonCamera : MonoBehaviour
{
    public Transform mPlayer;
    // Get from Unity Editor.
    public Vector3 mPositionOffset = new Vector3(0.0f, 2.0f, -2.5f);

    TPCBase mThirdPersonCamera;

    public Vector3 mAngleOffset = new Vector3(0.0f, 0.0f, 0.0f);
    //[Tooltip("The damping factor to smooth the changes in position and
    //rotation of the camera.")]
    public float mDamping = 1.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CameraConstants.CameraPositionOffset = mPositionOffset;
        //mThirdPersonCamera = new TPCTrack(transform, mPlayer);
        CameraConstants.Damping = mDamping;
        CameraConstants.CameraAngleOffset = mAngleOffset;
        //mThirdPersonCamera = new TPCTrack(transform, mPlayer);
        //mThirdPersonCamera = new TPCFollowTrackPosition(transform, mPlayer);
        mThirdPersonCamera = new TPCFollowTrackPositionAndRotation(transform, mPlayer);
        //mThirdPersonCamera = new TPCTopDown(transform, mPlayer);
    }

    // Update is called once per frame
    void LateUpdate()
    {
        mThirdPersonCamera.Update();
    }
}

