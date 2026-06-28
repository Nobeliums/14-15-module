using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private const string HorizontalAxesName = "Horizontal";
    private const string VerticalAxesName = "Vertical";
    private const string IsRunTriggerName = "IsRun";

    [SerializeField] private float _moveSpeed;
    [SerializeField] private float _rotateSpeed;
    [SerializeField] private Animator _animator;

    private CharacterController _moveController;
    private bool _isRunning;

    private void Start()
    {
        _moveController = GetComponent<CharacterController>();
    }

    public void Update()
    {
        Vector3 moveDirection = GetMovementInput();

        Move(moveDirection);
    }

    private void Move(Vector3 direction)
    {
        _isRunning = direction != Vector3.zero;

        if (_isRunning)
        {
            _moveController.Move(direction * _moveSpeed * Time.deltaTime);
			
            Rotate(direction);
        }

        ProcessAnimator();
    }
    
    private Vector3 GetMovementInput()
    {
        Vector3 input = new Vector3(Input.GetAxisRaw(HorizontalAxesName), 0, Input.GetAxisRaw(VerticalAxesName));

        return input;
    }

    private void Rotate(Vector3 direction)
    {
        var speed = _rotateSpeed * Time.deltaTime;

        Quaternion rotate = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, rotate, speed);
    }

    private void ProcessAnimator()
    {
        _animator?.SetBool(IsRunTriggerName, _isRunning);
    }
}
