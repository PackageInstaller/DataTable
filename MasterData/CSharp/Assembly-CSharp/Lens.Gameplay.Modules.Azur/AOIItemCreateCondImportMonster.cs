using NativeTrees;

namespace Lens.Gameplay.Modules.Azur;

public class AOIItemCreateCondImportMonster : AOIItemCreateCondBase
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
		if (checkData.specialKiboType > 0)
		{
			return true;
		}
		if (checkData.battleFsmType == 10)
		{
			return true;
		}
		if (checkData.spawnerId == 99015)
		{
			return true;
		}
		return false;
	}
}
