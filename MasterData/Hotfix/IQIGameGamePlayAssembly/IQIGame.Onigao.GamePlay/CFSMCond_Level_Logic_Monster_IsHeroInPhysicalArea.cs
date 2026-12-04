using IQIGame.Onigao.Game;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

public class CFSMCond_Level_Logic_Monster_IsHeroInPhysicalArea : CFSMConditionFunc<LevelEntity, CFSMLevel_Logic_MonsterData>
{
	protected override void OnInit()
	{
	}

	public bool GetValue()
	{
		LevelHeroEntity lockingEntity = data.lockingEntity;
		if (lockingEntity == null)
		{
			return true;
		}
		if (lockingEntity.navigator.isPhysical)
		{
			return true;
		}
		if (lockingEntity.isOccupied)
		{
			return true;
		}
		if (lockingEntity.isUndetectable)
		{
			return true;
		}
		return !entity.region.terrain.CanReach(entity.position, lockingEntity.position);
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
