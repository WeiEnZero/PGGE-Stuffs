using UnityEngine;
using PGGE;

public class TPCTrack : TPCBase
{
    public TPCTrack(Transform cameraTransform, Transform playerTransform) 
        : base(cameraTransform, playerTransform)
    { 
    }


    // This method replaces or extends a method with the same name that was defined in a parent (base) class.
    public override void Update()
    {
        //const float playerHeight = 2.0f;
        // We add the camera offset on the Y-axis.
        Vector3 targetPos = mPlayerTransform.position;
        //targetPos.y += playerHeight;
        targetPos.y += CameraConstants.CameraPositionOffset.y;
        mCameraTransform.LookAt(targetPos);
    }
}
