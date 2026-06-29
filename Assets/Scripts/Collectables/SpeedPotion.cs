using UnityEngine;

namespace Collectables
{
	public class SpeedPotion : Collectable
	{
		[SerializeField] private float _speedBonus;
		public override void UseTo(PlayerController player)
		{
			player.AddSpeedBonus(_speedBonus);
			base.UseTo(player);
		}
	}
}