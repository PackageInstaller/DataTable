namespace Lens.Gameplay.Modules.BigWorld;

public class SkillValidityConditionHeroObject : SkillValidityConditionBaseObject
{
	protected override bool CheckIsInGoonstage()
	{
		if (!m_aliveEntity.IsValid())
		{
			return false;
		}
		return EntityManager.ControllingHeroEntity == m_aliveEntity;
	}

	protected override bool CheckIsInMount()
	{
		if (!m_aliveEntity.IsValid())
		{
			return false;
		}
		if (!CheckIsInGoonstage())
		{
			return false;
		}
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity == null || !controllingEntity.IsValid())
		{
			return false;
		}
		return controllingEntity.entity.data.entityType == EEntityType.Mount;
	}
}
