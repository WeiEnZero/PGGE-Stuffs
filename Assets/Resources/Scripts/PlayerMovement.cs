using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    [HideInInspector]
    public CharacterController mCharacterController;
    public Animator mAnimator;
    public float mWalkSpeed = 1.0f;
    public float mRotationSpeed = 50.0f;
    public float mJumpBoost = 2.0f;
    private float hInput;
    private float vInput;
    private float speed;


    private void Start()
    {
        //Look at Unity Manual
        mCharacterController = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    private void Update()
    {
        HandleInputs();
        Move();
    }

    private void HandleInputs()
    {
      #if UNITY_STANDALONE
        hInput = Input.GetAxis("Horizontal");
        vInput = Input.GetAxis("Vertical");
        speed = mWalkSpeed;
        #endif

        #if UNITY_ANDROID
        hInput = 2.0f * mJoystick.Horizontal;
        vInput = 2.0f * mJoystick.Vertical;
        #endif

        if (Input.GetKey(KeyCode.LeftShift))
        {
            speed = mWalkSpeed * 2.0f;
        }
    }

    private void Move()
    {
        if (mAnimator == null) return;

        transform.Rotate(0.0f, hInput * mRotationSpeed * Time.deltaTime, 0.0f);

        Vector3 forward = transform.TransformDirection(Vector3.forward).normalized;

        mCharacterController.Move(forward * vInput * speed * Time.deltaTime);

        mAnimator.SetFloat("PosX", 0);
        mAnimator.SetFloat("PosZ", vInput * speed / (2.0f * mWalkSpeed));
    }
}
