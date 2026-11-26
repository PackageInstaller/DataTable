using System.Collections.Generic;
using NativeTrees;

namespace Lens.Gameplay.Modules.Azur;

public class AOIItemCreateCondExploreItem : AOIItemCreateCondBase
{
	private List<EWorldObjectType> m_ObjTypes = new List<EWorldObjectType>
	{
		EWorldObjectType.RepairItem,
		EWorldObjectType.Chest,
		EWorldObjectType.ChestWooden,
		EWorldObjectType.ChestSilver,
		EWorldObjectType.ChestIron,
		EWorldObjectType.ChestGold,
		EWorldObjectType.KiboEgg,
		EWorldObjectType.RepairVehicleItem
	};

	protected override void OnInit()
	{
		base.OnInit();
	}

	public override bool CanCreate(AOIItemBase itemBase, AABB2D checkBounds, out EAOIOutOfRangeReason reason)
	{
		return base.CanCreate(itemBase, checkBounds, out reason);
	}

	public override bool IsBelongs(AOIItemBase itemBase)
	{
		EWorldObjectType objectType = itemBase.GetObjectType();
		return m_ObjTypes.Contains(objectType);
	}
}
