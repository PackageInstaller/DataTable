namespace Lens.Gameplay.Modules.BigWorld;

public class SkillValidityConditionPetMountObject : SkillValidityConditionBaseObject
{
	protected override bool CheckIsInBigWorld()
	{
		return base.CheckIsInBigWorld();
	}

	protected override bool CheckIsInMount()
	{
		if (m_aliveEntity.entity.data.entityType == EEntityType.Mount)
		{
			return EntityManager.IsControlEntity(m_aliveEntity.entity.data.entityId);
		}
		_ = m_aliveEntity.entity.data.entityType;
		_ = 11;
		return false;
	}

	protected override bool CheckIsAwary()
	{
		if (!m_aliveEntity.IsValid())
		{
			return false;
		}
		if (m_aliveEntity.entity.data.entityType == EEntityType.Mount)
		{
			return false;
		}
		return true;
	}

	protected override bool CheckIsInGoonstage()
	{
		if (!m_aliveEntity.IsValid())
		{
			return false;
		}
		if (m_aliveEntity.entity.data.entityType == EEntityType.Mount)
		{
			return EntityManager.IsControlEntity(m_aliveEntity.entity.data.entityId);
		}
		if (m_aliveEntity.entity.data.entityType == EEntityType.Pet)
		{
			return (m_aliveEntity.entity.data as PetData).IsPresent();
		}
		return false;
	}
}
