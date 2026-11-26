using NativeTrees;

namespace Lens.Gameplay.Modules.Azur;

public class AOIItemCreateCondOtherFillItem : AOIItemCreateCondBase
{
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
		if (!(itemBase is AOIItemEntityItem aOIItemEntityItem))
		{
			return false;
		}
		if (aOIItemEntityItem.GetUserData().objectType == EWorldObjectType.BreakableItem)
		{
			return aOIItemEntityItem.IsLACollectiItem();
		}
		return false;
	}
}
