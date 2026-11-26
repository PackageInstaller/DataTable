using Azur.Core.MMap;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(20)]
public class IndicatorStateBehavior : SkillBehaviorBase
{
	private EntityHandle m_entity;

	private AliveData m_entityData;

	private ConfigIndicatorStateData m_data;

	public override string behaviorName { get; set; } = "IndicatorStateBehavior";

	public override void Initialize(EntityHandle entity, ConfigObject data)
	{
		base.Initialize(entity, data);
		m_entity = entity;
		m_entityData = m_entity.GetEntity<AliveEntity>().data;
		m_data = data.ReadAs<ConfigIndicatorStateData>();
	}

	public override void OnReset()
	{
		base.OnReset();
		m_entity = null;
		m_entityData = null;
		m_data = default;
	}

	public override void Start()
	{
		base.Start();
		m_entity.GetEntity<AliveEntity>().data.skillSyncInfo.curIndicatorState = m_data.indicatorState;
	}

	public override void End()
	{
		base.End();
		m_entity.GetEntity<AliveEntity>().data.skillSyncInfo.curIndicatorState = IndicatorStateData.IndicatorState.None;
	}
}
