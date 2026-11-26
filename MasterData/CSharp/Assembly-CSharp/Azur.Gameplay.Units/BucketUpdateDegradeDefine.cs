using System;
using System.Collections.Generic;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Units;

internal static class BucketUpdateDegradeDefine
{
	internal static readonly IReadOnlyDictionary<Type, Macro.EWorldDegradeSlot> UnitSpecificSlotMap = new Dictionary<Type, Macro.EWorldDegradeSlot>();

	internal static readonly IReadOnlyDictionary<Type, Macro.EWorldDegradeSlot> ComponentSpecificSlotMap = new Dictionary<Type, Macro.EWorldDegradeSlot>();

	internal static bool TryGetSlot(EUnitUpdateType updateType, Type updateTargetType, out Macro.EWorldDegradeSlot slot)
	{
		switch (updateType)
		{
		case EUnitUpdateType.UnitUpdate:
		case EUnitUpdateType.UnitWorldUpdate:
			if (UnitSpecificSlotMap.TryGetValue(updateTargetType, out slot))
			{
				return true;
			}
			slot = Macro.EWorldDegradeSlot.WorldUnitBucketCommon;
			return true;
		case EUnitUpdateType.UnitComponentUpdate:
		case EUnitUpdateType.UnitComponentWorldUpdate:
			if (ComponentSpecificSlotMap.TryGetValue(updateTargetType, out slot))
			{
				return true;
			}
			slot = Macro.EWorldDegradeSlot.ComponentBucketCommon;
			return true;
		default:
			slot = Macro.EWorldDegradeSlot.Count;
			return false;
		}
	}
}
