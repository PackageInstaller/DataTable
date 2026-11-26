using NativeTrees;

namespace Lens.Gameplay.Modules.Azur;

public class AOIItemCreateCondOtherNpc : AOIItemCreateCondBase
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
		EAOILogicType logicType = itemBase.GetLogicType();
		if (logicType != EAOILogicType.Npc && logicType != EAOILogicType.SimplifiedNpc)
		{
			return false;
		}
		return !AzurWorld.worldNpcMgr.IsNpcImportant(itemBase.GetSID());
	}
}
