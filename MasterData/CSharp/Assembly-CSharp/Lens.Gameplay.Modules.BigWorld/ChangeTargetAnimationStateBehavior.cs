using Azur.Core.MMap;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(50)]
public class ChangeTargetAnimationStateBehavior : SkillBehaviorBase
{
	private AliveEntity m_entity;

	private ConfigChangeTargetAnimationStateBehaviorData m_data;

	private string m_currentStateName;

	public override string behaviorName { get; set; } = "ChangeTargetAnimationStateBehavior";

	public override void Initialize(EntityHandle entity, ConfigObject data)
	{
		base.Initialize(entity, data);
		m_entity = entity.entity as AliveEntity;
		m_data = data.ReadAs<ConfigChangeTargetAnimationStateBehaviorData>();
	}

	public override void Start()
	{
		base.Start();
		if (m_data.changeTargetType == ChangeTargetAnimationStateBehaviorData.EChangeTarget.Rider && m_entity is MountEntity mountEntity && mountEntity.data.entityType == EEntityType.Mount)
		{
			m_currentStateName = mountEntity.data.rider.GetEntity<AliveEntity>().data.animator.GetCurrentAnimatorStateInfo(0).name;
			mountEntity.data.rider.GetEntity<AliveEntity>().data.animator.CrossFade(m_data.stateName, 0.25f);
		}
	}

	public override void End()
	{
		base.End();
		OnEnd();
	}

	private void OnEnd()
	{
		if (m_data.changeTargetType == ChangeTargetAnimationStateBehaviorData.EChangeTarget.Rider && m_entity is MountEntity mountEntity && mountEntity.data.entityType == EEntityType.Mount && mountEntity.data?.rider != null && mountEntity.data.rider.IsValid() && mountEntity.data.entityType == EEntityType.Mount)
		{
			mountEntity.data.rider.GetEntity<AliveEntity>().data.animator.CrossFade(m_currentStateName, 0.25f);
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		m_entity = null;
		m_data = default;
	}
}
