using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class AbilitySlotComponent : BaseComponent
{
	public List<AbilitySlot> RoleAbilitySlots;

	public void Initialize()
	{
		RoleAbilitySlots = CollectionPool<List<AbilitySlot>, AbilitySlot>.Get();
		RoleAbilitySlots.Capacity = 16;
		for (int i = 0; i < 16; i++)
		{
			RoleAbilitySlots.Add(null);
		}
	}

	public override void OnReset()
	{
		if (RoleAbilitySlots == null)
		{
			return;
		}
		for (int i = 0; i < RoleAbilitySlots.Count; i++)
		{
			AbilitySlot obj = RoleAbilitySlots[i];
			if (obj != null)
			{
				CommonObjectPool.Instance().RecycleToPool(ref obj);
			}
		}
		CollectionPool<List<AbilitySlot>, AbilitySlot>.Release(RoleAbilitySlots);
		RoleAbilitySlots.Clear();
	}
}
