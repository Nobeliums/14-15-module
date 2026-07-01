using UnityEngine;

namespace DefaultNamespace
{
	public class Health : MonoBehaviour
	{
		public int Value { get; private set; }

		public void AddHeal(int heal)
		{
			if (heal < 0)
			{
				Debug.LogError($"{nameof(heal)} должен быть больше в {nameof(AddHeal)}");
				return;
			}

			Value += heal;
		}
	}
}