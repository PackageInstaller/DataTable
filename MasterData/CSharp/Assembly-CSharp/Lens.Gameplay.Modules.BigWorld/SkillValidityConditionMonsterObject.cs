namespace Lens.Gameplay.Modules.BigWorld;

public class SkillValidityConditionMonsterObject : SkillValidityConditionBaseObject
{
	protected override bool CheckIsInGoonstage()
	{
		if (m_aliveEntity.IsValid())
		{
			return m_aliveEntity.GetEntity<AliveEntity>().data.aliveState == EEntityAliveState.Alive;
		}
		return false;
	}
}
