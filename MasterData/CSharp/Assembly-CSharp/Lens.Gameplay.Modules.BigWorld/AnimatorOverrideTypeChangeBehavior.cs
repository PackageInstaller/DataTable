using Azur.Core.MMap;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(20)]
public class AnimatorOverrideTypeChangeBehavior : SkillBehaviorBase
{
	public int m_overrideTypeId;

	public EntityHandle m_entity;

	public override string behaviorName { get; set; } = "AnimatorOverrideTypeChangeBehavior";

	public override void OnReset()
	{
		base.OnReset();
		m_overrideTypeId = 0;
	}

	public override void Start()
	{
		base.Start();
		m_entity.entity.data.animator.SetOverrideTypeId(m_overrideTypeId);
	}

	public override void Initialize(EntityHandle entity, ConfigObject data)
	{
		base.Initialize(entity, data);
		m_overrideTypeId = data.ReadAs<ConfigAnimatorOverrideTypeChangeData>().overrideTypeId;
		m_entity = entity;
		StateModeTypeMask stateModeTypeMask = StateModeTypeMask.None;
		EEntityType entityType = m_entity.GetEntity<AliveEntity>().data.entityType;
		if (entityType == EEntityType.Monster || entityType == EEntityType.Pet)
		{
			if (m_entity.GetEntity<AliveEntity>().data.controlProperty.CanAir)
			{
				stateModeTypeMask |= StateModeTypeMask.Kibo3CAir | StateModeTypeMask.KiboBattle3CAir;
			}
			if (m_entity.GetEntity<AliveEntity>().data.controlProperty.CanGround)
			{
				stateModeTypeMask |= StateModeTypeMask.Kibo3CGround | StateModeTypeMask.KiboBattle3CGround;
			}
			if (m_entity.GetEntity<AliveEntity>().data.controlProperty.CanWaterSurface)
			{
				stateModeTypeMask |= StateModeTypeMask.Kibo3CWaterSurface | StateModeTypeMask.KiboBattle3CWaterSurface;
			}
			BaseData data2 = m_entity.entity.data;
			AnimatorControllerManager.SetPriority(data2.controllerHash, data2.entityId, stateModeTypeMask, m_overrideTypeId);
			if (!string.IsNullOrEmpty(data2.animatorTimelinePreloadPath) && AzurAssets.CheckLocationValid(data2.animatorTimelinePreloadPath) && !string.IsNullOrEmpty(data2.animatorTimelinePreloadPath) && AzurAssets.CheckLocationValid(data2.animatorTimelinePreloadPath))
			{
				AnimatorTimelineManager.AddStateMode(data2.animatorTimelinePreloadPath, data2.entityId, stateModeTypeMask);
			}
		}
	}
}
