using NativeTrees;

namespace Lens.Gameplay.Modules.Azur;

public class AOIItemCreateCondCollectItem : AOIItemCreateCondBase
{
	protected override void OnInit()
	{
		base.OnInit();
	}

	public override int GetCreateRange(AOIItemBase itemBase)
	{
		if (AOIHelper.IsFlying() && itemBase is AOIItemEntityItem aOIItemEntityItem && aOIItemEntityItem.IsFlyingShow())
		{
			return aOIItemEntityItem.GetFlyShowRange();
		}
		return base.GetCreateRange(itemBase);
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
			return !aOIItemEntityItem.IsLACollectiItem();
		}
		return false;
	}
}
