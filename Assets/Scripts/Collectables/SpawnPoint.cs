using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class SpawnPoint : MonoBehaviour
{
	public bool IsEmpty => _collectable == null || _collectable.gameObject == null;

	private Collectable _collectable;

	public void Occupy(Collectable collectable)
	{
		_collectable = collectable;
	}
}
