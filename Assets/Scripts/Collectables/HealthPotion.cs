using UnityEngine;

namespace Collectables
{
	public class HealthPotion : Collectable
	{
		[SerializeField] private int _healCount;

		public override void UseTo(PlayerController player)
		{
			player.AddHealth(_healCount);

			base.UseTo(player);
		}
	}
}