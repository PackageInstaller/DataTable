using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public abstract class SkillValidityConditionBaseObject : IClass
{
	protected EntityHandle m_aliveEntity;

	protected ESkillValidityConditionType m_skillValidityConditionType;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void SetAliveEntity(EntityHandle aliveEntity)
	{
		m_aliveEntity = aliveEntity;
	}

	public void SetSkillValidityConditionType(ESkillValidityConditionType skillValidityConditionType)
	{
		m_skillValidityConditionType = skillValidityConditionType;
	}

	public virtual bool ChecklValidityCondition()
	{
		AliveEntity entity = m_aliveEntity.GetEntity<AliveEntity>();
		if (!entity.IsValid() || entity.data.aliveState == EEntityAliveState.Dead || entity.data.aliveState == EEntityAliveState.Dying || entity.data.aliveState == EEntityAliveState.Reborn || entity.data.aliveState == EEntityAliveState.OverHurt || entity.data.aliveProperty.hp == 0f)
		{
			return false;
		}
		return m_skillValidityConditionType switch
		{
			ESkillValidityConditionType.None => false, 
			ESkillValidityConditionType.BigWorld => CheckIsInBigWorld(), 
			ESkillValidityConditionType.InBattle => CheckIsInbattle(), 
			ESkillValidityConditionType.Awary => CheckIsAwary(), 
			ESkillValidityConditionType.Goonstage => CheckIsInGoonstage(), 
			ESkillValidityConditionType.InMount => CheckIsInMount(), 
			_ => false, 
		};
	}

	protected virtual bool CheckIsAwary()
	{
		return true;
	}

	protected virtual bool CheckIsInbattle()
	{
		return BattleManager.IsInBattle(m_aliveEntity);
	}

	protected virtual bool CheckIsInMount()
	{
		return false;
	}

	protected virtual bool CheckIsInGoonstage()
	{
		return false;
	}

	protected virtual bool CheckIsInBigWorld()
	{
		return !BattleManager.IsInBattle(m_aliveEntity);
	}

	public void OnReset()
	{
	}
}
