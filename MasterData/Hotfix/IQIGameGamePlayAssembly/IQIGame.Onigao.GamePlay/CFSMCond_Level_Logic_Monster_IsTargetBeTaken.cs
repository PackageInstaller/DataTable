using IQIGame.Onigao.Game;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

public class CFSMCond_Level_Logic_Monster_IsTargetBeTaken : CFSMConditionFunc<LevelEntity, CFSMLevel_Logic_MonsterData>
{
	protected override void OnInit()
	{
	}

	public bool GetValue()
	{
		LevelHeroEntity levelHeroEntity = data.lockingEntity ?? data.lockingEntityBeforeAttack;
		if (levelHeroEntity == null)
		{
			LogicLog.LogError("未锁定任何实体。");
			return true;
		}
		BaseEntity interactingEntity = levelHeroEntity.GetInteractingEntity(EntityOccupationStatus.Battle);
		if (interactingEntity != null)
		{
			return entity != interactingEntity;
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
