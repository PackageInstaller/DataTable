namespace Lens.Gameplay.Modules.BigWorld;

public class WeakBreakForceModifier
{
	private EntityHandle m_entityHandle;

	private int m_forceId = -1;

	private AliveEntity m_entity => m_entityHandle?.GetEntity<AliveEntity>();

	public void Initialize(EntityHandle entity)
	{
		m_entityHandle = entity;
		m_forceId = -1;
	}

	public void Apply()
	{
		if (m_forceId <= 0)
		{
			float value = 0f;
			if (m_entity is MonsterEntity monsterEntity)
			{
				value = ((monsterEntity.data.monsterType == EMonsterType.BOSS) ? BattleConfigManager.Data.breakBossInterruptionLevel : BattleConfigManager.Data.breakEliteInterruptionLevel);
			}
			else if (m_entity is KiBoBossEntity kiBoBossEntity)
			{
				value = ((kiBoBossEntity.data.config.enemyType == 1) ? BattleConfigManager.Data.breakBossInterruptionLevel : BattleConfigManager.Data.breakEliteInterruptionLevel);
			}
			if (m_forceId == -1)
			{
				m_forceId = m_entity.data.aliveProperty.AddBattlePropertyForceValue(113, value);
			}
		}
	}

	public void Remove()
	{
		if (m_forceId > 0)
		{
			m_entity.data.aliveProperty.RemoveBattlePropertyForceValue(113, m_forceId);
			m_forceId = -1;
		}
	}

	public void Reset()
	{
		Remove();
		m_entityHandle = null;
	}
}
