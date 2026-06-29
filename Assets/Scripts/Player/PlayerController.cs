using System;
using UnityEngine;

[RequireComponent(typeof(CharacterController), typeof(ItemCollector))]
public class PlayerController : MonoBehaviour
{
	private const string HorizontalAxesName = "Horizontal";
	private const string VerticalAxesName = "Vertical";
	public const KeyCode UseItemKeyCode = KeyCode.F;
	
	[SerializeField] private Transform _inventoryParent;

	[SerializeField] private float _moveSpeed;
	[SerializeField] private float _rotateSpeed;

	private int _health;
	
	private Inventory _inventory;
	private PlayerMovement _movement;
	private CharacterController _controller;
	private ItemCollector _itemCollector;

	private void Start()
	{
		_itemCollector = GetComponent<ItemCollector>();
		_controller = GetComponent<CharacterController>();
		
		_inventory = new Inventory(_inventoryParent);
		_movement = new PlayerMovement(_controller, _rotateSpeed, transform);

		_itemCollector.Inventory = _inventory;
	}

	private void Update()
	{
		Vector3 moveDirection = GetMovementInput();
		_movement.Move(moveDirection, _moveSpeed);

		if (Input.GetKeyDown(UseItemKeyCode))
			UseItemInInventory();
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

	public void AddHealth(int health)
	{
		if (health <= 0)
		{
			Debug.LogError($"Health <= 0 in {nameof(AddHealth)}");
		}

		_health += health;
		Debug.Log($"Текущее здоровье: {_health}");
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

		_inventory.Item.UseTo(this);
		_inventory.RemoveItem();
	}
}