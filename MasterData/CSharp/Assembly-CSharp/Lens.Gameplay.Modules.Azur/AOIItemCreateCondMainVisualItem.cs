using NativeTrees;

namespace Lens.Gameplay.Modules.Azur;

public class AOIItemCreateCondMainVisualItem : AOIItemCreateCondBase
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
		if (itemBase.IsAlwaysShow())
		{
			return true;
		}
		EWorldObjectType objectType = itemBase.GetObjectType();
		if (objectType != EWorldObjectType.TransferPointSmall)
		{
			return objectType == EWorldObjectType.TransferPointSecondary;
		}
		return true;
	}
}
