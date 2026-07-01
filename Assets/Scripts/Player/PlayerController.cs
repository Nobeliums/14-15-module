using System;
using DefaultNamespace;
using UnityEngine;

[RequireComponent(typeof(CharacterController), typeof(ItemCollector))]
public class PlayerController : MonoBehaviour
{
	private const string HorizontalAxesName = "Horizontal";
	private const string VerticalAxesName = "Vertical";
	public const KeyCode UseItemKeyCode = KeyCode.F;
	
	public Health Health { get; private set; }
	public Mover Mover { get; private set; }
	
	[SerializeField] private Transform _inventoryParent;

	private Inventory _inventory;
	private ItemCollector _itemCollector;

	private void Start()
	{
		Health = GetComponent<Health>();
		Mover = GetComponent<Mover>();
		_inventory = new Inventory(_inventoryParent);

		_itemCollector = GetComponent<ItemCollector>();
		_itemCollector.Inventory = _inventory;
	}

	private void Update()
	{
		Vector3 moveDirection = GetMovementInput();
		Mover.Move(moveDirection);

		if (Input.GetKeyDown(UseItemKeyCode))
			UseItemInInventory();
	}

	private Vector3 GetMovementInput()
	{
		Vector3 input = new Vector3(Input.GetAxisRaw(HorizontalAxesName), 0, Input.GetAxisRaw(VerticalAxesName));

		return input.normalized;
	}

	private void UseItemInInventory()
	{
		if (_inventory.IsEmpty)
			return;

		_inventory.Item.UseTo(gameObject);
		_inventory.RemoveItem();
	}
}