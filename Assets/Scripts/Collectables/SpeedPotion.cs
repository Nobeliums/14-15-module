using UnityEngine;

namespace Collectables
{
	public class SpeedPotion : Collectable
	{
		[SerializeField] private float _speedBonus;
		protected override void Use(GameObject entity)
		{
			PlayerController player = GetPlayerEntity(entity);
			
			player.Mover.AddSpeedBonus(_speedBonus);
		}
	}
}