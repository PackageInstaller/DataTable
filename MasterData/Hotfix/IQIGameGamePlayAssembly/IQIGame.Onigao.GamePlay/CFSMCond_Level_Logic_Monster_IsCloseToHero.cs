using IQIGame.Onigao.Game;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

public class CFSMCond_Level_Logic_Monster_IsCloseToHero : CFSMConditionFunc<LevelEntity, CFSMLevel_Logic_MonsterData>
{
	protected override void OnInit()
	{
	}

	public bool GetValue()
	{
		LevelHeroEntity lockingEntity = data.lockingEntity;
		if (lockingEntity == null)
		{
			return false;
		}
		if (lockingEntity.navigator.isPhysical)
		{
			return false;
		}
		if (lockingEntity.isOccupied)
		{
			return false;
		}
		if (lockingEntity != null && !lockingEntity.isUndetectable)
		{
			float num = 100f;
			ObstacleInfo obstacle = entity.entityConfig.obstacle;
			if (obstacle != null && !obstacle.invalid)
			{
				num = obstacle.maxDisToCenter + 30 + 10;
			}
			return (lockingEntity.position - entity.position).sqrMagnitude <= num * num;
		}
		return false;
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
