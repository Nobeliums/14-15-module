using System;
using UnityEngine;

public class ItemCollector : MonoBehaviour
{
	public Inventory Inventory { get; set; }

	private void OnTriggerEnter(Collider other)
	{
		Collectable triggeredItem = other.GetComponent<Collectable>();

		if (triggeredItem != null)
		{
			Debug.Log(triggeredItem.Name);
			if (Inventory.IsEmpty)
			{
				Inventory.AddItem(triggeredItem);
				triggeredItem.IsCollect = true;
			}
		}
	}
}
