using NativeTrees;

namespace Lens.Gameplay.Modules.Azur;

public class AOIItemCreateCondOtherItem : AOIItemCreateCondBase
{
	public override bool CanCreate(AOIItemBase itemBase, AABB2D checkBounds, out EAOIOutOfRangeReason reason)
	{
		return base.CanCreate(itemBase, checkBounds, out reason);
	}

	public override bool IsBelongs(AOIItemBase itemBase)
	{
		AOIItemEntityItem aOIItemEntityItem = itemBase as AOIItemEntityItem;
		AOIItemGoItem aOIItemGoItem = itemBase as AOIItemGoItem;
		if (aOIItemEntityItem == null)
		{
			return aOIItemGoItem != null;
		}
		return true;
	}
}
