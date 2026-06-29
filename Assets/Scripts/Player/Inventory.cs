using UnityEngine;

public class Inventory
{
	private Transform _inventoryParent;
	private Collectable _item;

	public bool IsEmpty => _item == null || _item.gameObject == null;
	public Collectable Item => _item;

	public Inventory(Transform inventoryParent)
	{
		_inventoryParent = inventoryParent;
	}

	public void AddItem(Collectable item)
	{
		_item = item;
		item.transform.SetParent(_inventoryParent);
		_item.transform.localPosition = Vector3.zero;
		
		Debug.Log($"Подобран предмет: {_item.Name}");
	}

	public void RemoveItem()
	{
		if (_item != null)
		{
			_item.transform.SetParent(null);
		}

		_item = null;
		Debug.Log("Инвентарь пустой");
	}
}