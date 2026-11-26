using NativeTrees;

namespace Lens.Gameplay.Modules.Azur;

public class AOIItemCreateCondFlyMonster : AOIItemCreateCondBase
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
		if (!(itemBase is AOIItemEnemy aOIItemEnemy))
		{
			return false;
		}
		AOIEnemyCheckData checkData = aOIItemEnemy.GetCheckData();
		if (checkData.defMoveTypeList != null && checkData.defMoveTypeList.Count > 0)
		{
			foreach (int defMoveType in checkData.defMoveTypeList)
			{
				if (defMoveType != 2)
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}
}
