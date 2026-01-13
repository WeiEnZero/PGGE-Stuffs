using UnityEngine;
using PGGE;

public class TPCTopDown : TPCBase
{
    public TPCTopDown(Transform cameraTransform, Transform
    playerTransform)
    : base(cameraTransform, playerTransform)
    {
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    public override void Update()
    {
        // For the topdown camera we do not use the x and z offsets.
        Vector3 targetPos = mPlayerTransform.position;
        targetPos.y += CameraConstants.CameraPositionOffset.y;
        Vector3 position = Vector3.Lerp(mCameraTransform.position,
        targetPos, Time.deltaTime * CameraConstants.Damping);
        mCameraTransform.position = position;
        mCameraTransform.rotation = Quaternion.Euler(90.0f, 0.0f, 0.0f);
    }

}
