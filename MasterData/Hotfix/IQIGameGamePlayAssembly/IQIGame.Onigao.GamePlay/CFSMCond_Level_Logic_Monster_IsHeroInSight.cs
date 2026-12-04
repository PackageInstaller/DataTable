using System;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

public class CFSMCond_Level_Logic_Monster_IsHeroInSight : CFSMConditionFunc<LevelEntity, CFSMLevel_Logic_MonsterData>
{
	protected override void OnInit()
	{
	}

	public bool GetValue()
	{
		LevelHeroEntity heroInSight = LgLevelEntityUtil.GetHeroInSight(entity, excludeOccupied: true);
		if (heroInSight == null)
		{
			return false;
		}
		if (Math.Abs(entity.position.y - heroInSight.position.y) > 150f)
		{
			return false;
		}
		if (heroInSight.isOccupied)
		{
			return false;
		}
		return entity.region.terrain.CanReach(entity.position, heroInSight.position);
	}

	public override bool Check()
	{
		return Compare(GetValue());
	}

	public override void OnReset()
	{
		base.OnReset();
	}
}
