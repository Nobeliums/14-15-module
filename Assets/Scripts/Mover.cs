using System;
using UnityEngine;

namespace DefaultNamespace
{
	public class Mover : MonoBehaviour
	{
		[SerializeField] private float _moveSpeed;
		[SerializeField] private float _rotateSpeed;
		
		private PlayerMovement _movement;
		private CharacterController _controller;

		private void Start()
		{
			_controller = GetComponent<CharacterController>();
			_movement = new PlayerMovement(_controller, _rotateSpeed, transform);
		}

		public void Move(Vector3 moveDirection)
		{
			_movement.Move(moveDirection, _moveSpeed);
		}

		public void AddSpeedBonus(float speedBonus)
		{
			if (speedBonus <= 0)
			{
				Debug.LogError($"Speed Bonus <= 0 in {nameof(AddSpeedBonus)}");
			}

			_moveSpeed += speedBonus;
			Debug.Log($"Текущая скорость: {_moveSpeed}");
		}
	}
}