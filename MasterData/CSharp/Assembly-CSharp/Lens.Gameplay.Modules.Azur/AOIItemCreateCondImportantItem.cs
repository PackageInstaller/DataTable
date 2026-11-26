using NativeTrees;

namespace Lens.Gameplay.Modules.Azur;

public class AOIItemCreateCondImportantItem : AOIItemCreateCondBase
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
		if (objectType != EWorldObjectType.CommonAirWall && objectType != EWorldObjectType.CollisionAirWall && objectType != EWorldObjectType.LocalWeatherTrigger && objectType != EWorldObjectType.AreaBuffTrigger && objectType != EWorldObjectType.DungeonBgmPlayer)
		{
			return objectType == EWorldObjectType.AreaTrigger;
		}
		return true;
	}
}
