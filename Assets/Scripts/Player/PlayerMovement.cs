using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement
{
    private float _rotateSpeed;
    private Transform _playerTransform;

    private CharacterController _moveController;
    private bool _isRunning;

    public PlayerMovement(CharacterController controller, float rotateSpeed, Transform playerTransform)
    {
        _moveController = controller;
        _rotateSpeed = rotateSpeed;
        _playerTransform = playerTransform;
    }

    public void Move(Vector3 direction, float speed)
    {
        _isRunning = direction != Vector3.zero;

        if (_isRunning)
        {
            _moveController.Move(direction * speed * Time.deltaTime);
			
            Rotate(direction);
        }
    }

    private void Rotate(Vector3 direction)
    {
        float speed = _rotateSpeed * Time.deltaTime;

        Quaternion rotate = Quaternion.LookRotation(direction);
        _playerTransform.rotation = Quaternion.RotateTowards(_playerTransform.rotation, rotate, speed);
    }
}
