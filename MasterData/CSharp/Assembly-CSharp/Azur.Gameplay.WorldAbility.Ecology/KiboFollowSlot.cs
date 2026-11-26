using System.Collections.Generic;
using UnityEngine;

namespace Azur.Gameplay.WorldAbility.Ecology;

[CreateAssetMenu(fileName = "KiboFollowSlot", menuName = "KiboSpecialReatcion/KiboFollowSlot")]
public class KiboFollowSlot : ScriptableObject
{
	private const int MinSlotCount = 1;

	private const int MaxSlotCount = 4;

	public List<Vector2> slots = new List<Vector2> { Vector2.zero };

	private void OnValidate()
	{
		if (slots == null)
		{
			slots = new List<Vector2>();
		}
		while (slots.Count < 1)
		{
			slots.Add(Vector2.zero);
		}
		while (slots.Count > 4)
		{
			slots.RemoveAt(slots.Count - 1);
		}
	}
}
