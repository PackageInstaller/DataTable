using System.Collections.Generic;

namespace Lens.Gameplay.Modules.Azur;

public readonly struct DynamicEnemyGroupSlotSelection
{
	public int GroupIndex { get; }

	public float Radius { get; }

	public IReadOnlyList<EnemyDisplaySlot> Slots { get; }

	public DynamicEnemyGroupSlotSelection(int groupIndex, float radius, IReadOnlyList<EnemyDisplaySlot> slots)
	{
		GroupIndex = groupIndex;
		Radius = radius;
		Slots = slots;
	}
}
