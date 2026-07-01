using UnityEngine;

namespace Collectables
{
	public class HealthPotion : Collectable
	{
		[SerializeField] private int _healCount;

		protected override void Use(GameObject entity)
		{
			PlayerController player = GetPlayerEntity(entity);

			player.Health.AddHeal(_healCount);
		}
	}
}