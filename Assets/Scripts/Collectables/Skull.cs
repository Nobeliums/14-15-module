using System;
using UnityEngine;

namespace Collectables
{
	public class Skull : Collectable
	{
		[SerializeField] private float _speed;
		[SerializeField] private float _lauchLifeTime;

		private bool _isLauched = false;
		private Vector3 _fireDirection;
		private Timer _timer;

		protected override void Use(GameObject entity)
		{
			PlayerController player = GetPlayerEntity(entity);

			_timer = new Timer(_lauchLifeTime);
			_fireDirection = player.transform.forward.normalized;
			_isLauched = true;
		}

		private void Update()
		{
			if (_isLauched)
			{
				Fire();
				_timer.TimePassed(Time.deltaTime);

				if (_timer.TimeLeft <= 0.0f)
					Destroy(gameObject);
			}
		}

		private void Fire()
		{
			transform.position += _fireDirection * _speed * Time.deltaTime;
		}
	}
}