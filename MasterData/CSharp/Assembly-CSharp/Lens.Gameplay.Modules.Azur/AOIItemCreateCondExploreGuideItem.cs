using NativeTrees;

namespace Lens.Gameplay.Modules.Azur;

public class AOIItemCreateCondExploreGuideItem : AOIItemCreateCondBase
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
		EWorldObjectType objectType = itemBase.GetObjectType();
		if (objectType != EWorldObjectType.WorkingPoint && objectType != EWorldObjectType.WildBuffPoint)
		{
			return objectType == EWorldObjectType.NestCoopPoint;
		}
		return true;
	}
}
