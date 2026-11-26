using System;
using System.Collections.Generic;
using Azur.Core.MMap;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(50)]
public class HideTargetBehavior : SkillBehaviorBase
{
	private EntityHandle m_unit;

	private List<int> m_hiddenUnits = new List<int>(64);

	public Action<EntityHandle> OnUnitCreateHandle;

	private bool m_start;

	private HideTargetBehaviorData.HideTargetType m_hideTargetType;

	private List<int> m_skillTargets = new List<int>(1);

	private ISkillBehavior _skillBehaviorImplementation;

	public override string behaviorName { get; set; } = "HideTargetBehavior";

	public override void Initialize(EntityHandle unit, ConfigObject data)
	{
		base.Initialize(unit, data);
		m_hiddenUnits.Clear();
		m_unit = unit;
		m_hideTargetType = data.ReadAs<ConfigHideTargetBehaviorData>().hideTargets;
		OnUnitCreateHandle = OnUnitCreate;
	}

	public override void Start()
	{
		base.Start();
		m_start = false;
		if (EntityManager.ControllingEntity == null)
		{
			return;
		}
		int entityId = EntityManager.ControllingEntity.entity.data.entityId;
		if (m_unit.entity.data.entityId != entityId)
		{
			return;
		}
		m_hiddenUnits.Clear();
		m_skillTargets.Clear();
		m_start = true;
		m_unit.GetEntity<AliveEntity>().data.controlProperty.SetTimelineTarget(b: true);
		m_unit.GetEntity<AliveEntity>().Transmit(ETransmitType.ChangeModelToTimeline, null);
		if (m_hideTargetType.HasFlag(HideTargetBehaviorData.HideTargetType.Terrain))
		{
			AzurWorld.visbleMgr.SetArtSceneVisible(visible: false, VisibleConst.EArtSceneHideReason.SkillBehaviour1);
		}
		foreach (EntityHandle allEntity in EntityManager.GetAllEntities())
		{
			if (allEntity?.entity is AliveEntity aliveEntity && aliveEntity.IsValid() && IsTargetUnit(allEntity))
			{
				aliveEntity.SetObjActive(active: false, EntityVisibleData.EEntityVisibleSourceType.HideTargetBehavior, EEffectHiddenType.ModelHidden);
				m_hiddenUnits.Add(aliveEntity.data.entityId);
			}
		}
		EntityManager.entityBirthHandler.Add(OnUnitCreateHandle);
	}

	private void OnUnitCreate(EntityHandle unit)
	{
		if (unit != null && unit.entity is AliveEntity && IsTargetUnit(unit))
		{
			(unit.entity as AliveEntity).SetObjActive(active: false, EntityVisibleData.EEntityVisibleSourceType.HideTargetBehavior, EEffectHiddenType.ModelHidden);
			m_hiddenUnits.Add(unit.entity.data.entityId);
		}
	}

	private bool IsTargetUnit(EntityHandle unit)
	{
		if (m_hideTargetType == HideTargetBehaviorData.HideTargetType.None)
		{
			return false;
		}
		if (m_hideTargetType.HasFlag(HideTargetBehaviorData.HideTargetType.SkillTarget) && m_skillTargets.Contains(unit.entity.data.entityId))
		{
			return false;
		}
		if (EntityManager.ControllingEntity == null)
		{
			return false;
		}
		int entityId = EntityManager.ControllingEntity.entity.data.entityId;
		if (unit.entity.data.campType == ECampType.Monster)
		{
			return m_hideTargetType.HasFlag(HideTargetBehaviorData.HideTargetType.Enemy);
		}
		if (unit.entity.data.campType == ECampType.Player)
		{
			if (unit.entity.data.entityType != EEntityType.Hero)
			{
				if (!(unit.entity.data is AliveData))
				{
					return false;
				}
				return m_hideTargetType.HasFlag(HideTargetBehaviorData.HideTargetType.Formation);
			}
			if (entityId == unit.entity.data.entityId)
			{
				return m_hideTargetType.HasFlag(HideTargetBehaviorData.HideTargetType.MainHero);
			}
			return m_hideTargetType.HasFlag(HideTargetBehaviorData.HideTargetType.Hero);
		}
		return false;
	}

	public override void Update(int frame)
	{
		base.Update(frame);
	}

	public void UpdateTime(float deltaTime)
	{
	}

	public override void LateUpdate(int frame)
	{
		base.LateUpdate(frame);
	}

	public override void End()
	{
		base.End();
		if (!m_start)
		{
			return;
		}
		m_unit.GetEntity<AliveEntity>().data.controlProperty.SetTimelineTarget(b: false);
		m_unit.entity.Transmit(ETransmitType.ChangeModelToTimeline, null);
		if (m_hideTargetType.HasFlag(HideTargetBehaviorData.HideTargetType.Terrain))
		{
			AzurWorld.visbleMgr.SetArtSceneVisible(visible: true, VisibleConst.EArtSceneHideReason.SkillBehaviour1);
		}
		for (int i = 0; i < m_hiddenUnits.Count; i++)
		{
			EntityHandle entity = EntityManager.GetEntity(m_hiddenUnits.get_Item(i));
			if (entity != null && entity?.entity is AliveEntity aliveEntity)
			{
				aliveEntity.SetObjActive(active: true, EntityVisibleData.EEntityVisibleSourceType.HideTargetBehavior, EEffectHiddenType.ModelHidden);
			}
		}
		m_hiddenUnits.Clear();
		EntityManager.entityBirthHandler.Remove(OnUnitCreateHandle);
	}

	public override void OnReset()
	{
		base.OnReset();
		OnUnitCreateHandle = null;
		m_hiddenUnits.Clear();
		((ISkillBehavior)this).isStart = false;
	}
}
