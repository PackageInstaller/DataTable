using Azur.Core.MMap;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(50)]
public class SetMoveTypeBehavior : SkillBehaviorBase
{
	private EntityHandle m_AliveEntity;

	private ConfigSetMoveTypeBehaviorData m_Data;

	public override string behaviorName { get; set; } = "SetMoveTypeBehavior";

	public override void Initialize(EntityHandle entity, ConfigObject data)
	{
		base.Initialize(entity, data);
		m_AliveEntity = entity;
		m_Data = data.ReadAs<ConfigSetMoveTypeBehaviorData>();
	}

	public override void OnReset()
	{
		base.OnReset();
		m_AliveEntity = null;
		m_Data = default;
	}

	public override void Start()
	{
		base.Start();
		m_AliveEntity.GetEntity<AliveEntity>().SetCurrentMoveType(m_Data.TargetMoveType);
	}
}
