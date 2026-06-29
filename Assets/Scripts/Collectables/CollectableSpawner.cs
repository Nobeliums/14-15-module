using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Collectables
{
	public class CollectableSpawner : MonoBehaviour
	{
		[SerializeField] private List<SpawnPoint> _spawnPoints;
		[SerializeField] private List<Collectable> _collectablePrafabs;

		[SerializeField] private float _timeToSpawn;
		[SerializeField] private float _spawnedLifeTime;

		private Timer _spawnTimer;

		private void Start()
		{
			_spawnTimer = new Timer(_timeToSpawn);
		}

		private void Update()
		{
			_spawnTimer.TimePassed(Time.deltaTime);

			if (_spawnTimer.TimeLeft <= 0.0f)
			{
				SpawnCollectable();
				_spawnTimer.RestartTimer();
			}
		}

		private void SpawnCollectable()
		{
			Collectable prefab = _collectablePrafabs[Random.Range(0, _collectablePrafabs.Count)];
			List<SpawnPoint> availabledPoints = _spawnPoints.Where(x => x.IsEmpty).ToList();

			if (availabledPoints.Count == 0)
				return;

			SpawnPoint spawnPoint = availabledPoints[Random.Range(0, availabledPoints.Count)];

			Collectable spawnedCollectable = Instantiate(prefab, spawnPoint.transform.position, Quaternion.identity);
			spawnedCollectable.LifeTime = _spawnedLifeTime;
			spawnPoint.Occupy(spawnedCollectable);
		}
	}
}