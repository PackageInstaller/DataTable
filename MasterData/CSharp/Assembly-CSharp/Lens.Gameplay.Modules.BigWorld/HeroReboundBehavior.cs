using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.Skill;
using Lens.Gameplay.Modules.BigWorld.UIEffect;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(50)]
public class HeroReboundBehavior : SkillBehaviorBase, ISkillEvent
{
	private EntityHandle m_entity;

	private ConfigHeroReboundBehaviorData m_data;

	public override string behaviorName { get; set; } = "HeroReboundBehavior";

	private bool m_ignoreReboundMark
	{
		get
		{
			if (!(m_data != null))
			{
				return false;
			}
			return m_data.IgnoreReboundMark;
		}
	}

	public override void Initialize(EntityHandle entity, ConfigObject data)
	{
		base.Initialize(entity, data);
		m_entity = entity;
		m_data = data.ReadAs<ConfigHeroReboundBehaviorData>();
	}

	public override void Start()
	{
		base.Start();
		m_entity.GetEntity<AliveEntity>().data.skillSyncInfo.EnterReboundTime();
	}

	public override void End()
	{
		base.End();
		m_entity.GetEntity<AliveEntity>().data.skillSyncInfo.ExitReboundTime();
	}

	public override void OnReset()
	{
		base.OnReset();
		m_entity = null;
		m_data = default;
	}

	private bool ExecuteRebound(EntityHandle attacker, HeroReboundBehaviorData.ReboundType reboundType, CollisionInfo collisionInfo)
	{
		if (!m_data.IsReboundTypeSupported(reboundType))
		{
			return false;
		}
		bool flag = false;
		EntityHandle entityHandle = attacker;
		ECampType eCampType = ECampType.None;
		BulletEntity entity = attacker.GetEntity<BulletEntity>();
		AliveEntity entity2 = m_entity.GetEntity<AliveEntity>();
		Vector3 vector = entity2.data.transform.worldPosition + entity2.data.transform.forward;
		if (entity != null && entity.data != null)
		{
			if (entity.data == null)
			{
				return false;
			}
			entityHandle = entity.data.owner;
			eCampType = entity.data.campType;
			flag = true;
			vector = entity.data.GetPosition();
		}
		else
		{
			AliveEntity entity3 = entityHandle.GetEntity<AliveEntity>();
			if (entity3 != null && entity3.IsValid())
			{
				eCampType = entity3.data.campType;
				vector = entity3.data.transform.worldPosition;
			}
		}
		if (entity2.data.campType == eCampType)
		{
			return false;
		}
		ConfigReboundConfig reboundConfig = m_data.GetReboundConfig(reboundType);
		if (reboundConfig == null)
		{
			return false;
		}
		if (reboundConfig.injectToSelfElements != null && reboundConfig.injectToSelfElements.Count > 0)
		{
			foreach (UObjectId injectToSelfElement in reboundConfig.injectToSelfElements)
			{
				ConfigObject configObject = ConfigUObjectTable.GetConfigObject(injectToSelfElement);
				if (configObject == null)
				{
					MJLog.LogError("HeroReboundBehavior: 存在空元素 技能Id:{0}", skillId, ELogModule.BattleLogic);
				}
				else if (ClassManager.Get(ElementRuntimeTypeMap.GetElementRuntimeType(configObject.type)) is IElement element)
				{
					int originalSkillId = m_entity.GetEntity<AliveEntity>().data.skillProperty.GetOriginalSkillId(skillId);
					element.SetExecutor(m_entity, m_entity, m_entity);
					element.Parse(configObject, new SkillSourceStruct(originalSkillId, skillIndex, BuffService.BuildSourceParam(ElemSourceBehaviorType.ElemSourceBehaviorTypeSkillIndex, behaviorIndex)), CreateRelatedVerifyInfo(refreshBattleIndex: false));
					m_entity.entity.Execute(element);
				}
			}
		}
		if (entityHandle != null && entityHandle.IsValid() && reboundConfig.injectToTargetElements != null && reboundConfig.injectToTargetElements.Count > 0)
		{
			foreach (UObjectId injectToTargetElement in reboundConfig.injectToTargetElements)
			{
				ConfigObject configObject2 = ConfigUObjectTable.GetConfigObject(injectToTargetElement);
				if (configObject2 == null)
				{
					MJLog.LogError("HeroReboundBehavior: 存在空元素 技能Id:{0}", skillId, ELogModule.BattleLogic);
				}
				else if (ClassManager.Get(ElementRuntimeTypeMap.GetElementRuntimeType(configObject2.type)) is IElement element2)
				{
					int originalSkillId2 = m_entity.GetEntity<AliveEntity>().data.skillProperty.GetOriginalSkillId(skillId);
					element2.SetExecutor(m_entity, entityHandle, m_entity);
					element2.Parse(configObject2, new SkillSourceStruct(originalSkillId2, skillIndex, BuffService.BuildSourceParam(ElemSourceBehaviorType.ElemSourceBehaviorTypeSkillIndex, behaviorIndex)), CreateRelatedVerifyInfo(refreshBattleIndex: false));
					entityHandle.entity.Execute(element2);
				}
			}
		}
		if (reboundConfig.skillId > 0)
		{
			m_entity.entity.data.SetLockTarget(entityHandle);
			if (reboundConfig.enableTrackGroupWhitelist)
			{
				entity2.data.skillSyncInfo.SetTrackGroupSelectData(reboundConfig.skillId, reboundConfig.subSkillIndex, reboundConfig.whitelistTrackGroups, reboundConfig.priority);
			}
			if (flag && !m_ignoreReboundMark && entity.IsValid() && entity.data.canBeRebound)
			{
				ServiceProxy.Instance.Get<BulletService>().SendReboundBulletSkill(new BulletService.ReboundSkillInfo
				{
					reboundBulletPosition = collisionInfo.point,
					bulletId = (int)entity.data.bulletConfig.bulletId,
					bulletEntityId = entity.data.entityId,
					bulletUid = entity.data.UUID,
					bulletOwnerEntityId = entity.data.ownerEntityId,
					bulletOwnerUid = entity.data.ownerUid,
					reboundBulletSkillId = entity.data.reboundSkillId,
					reboundBulletSubSkillId = entity.data.reboundSubSkillId,
					reboundSkillId = reboundConfig.skillId,
					reboundSubSkillId = reboundConfig.subSkillIndex,
					castEntityId = entity2.data.entityId,
					castUid = entity2.data.UUID
				});
			}
			AliveEntity entity4 = m_entity.GetEntity<AliveEntity>();
			if (entity4 != null && entity4.IsValid())
			{
				using SkillStopTransmitArgs skillStopTransmitArgs = ClassManager.Get<SkillStopTransmitArgs>();
				skillStopTransmitArgs.nextSkillId = reboundConfig.skillId;
				skillStopTransmitArgs.nextSkillIndex = reboundConfig.subSkillIndex;
				skillStopTransmitArgs.lockSkillCast = true;
				skillStopTransmitArgs.nextSkillDirection = (vector - entity2.data.transform.worldPosition).ToVector2XZ().normalized;
				m_entity.entity.Transmit(ETransmitType.SkillStop, skillStopTransmitArgs);
				m_entity.entity.Transmit(ETransmitType.TriggerNextReboundSkill, null);
			}
		}
		m_entity.entity.InjectClear();
		if (!m_ignoreReboundMark)
		{
			TDSkillsubLogic data = TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetData(skillId);
			if (data != null)
			{
				EnqueueSkillRebound(entity2.data.entityId, entityHandle, entity2.data.entityType, data.skillTag);
			}
		}
		return true;
	}

	public void OnEvent(ESkillEventType type, BaseSkillEventArgs args)
	{
		if (type != ESkillEventType.TriggerRebound)
		{
			return;
		}
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity.data.skillSyncInfo.isReboundTime)
		{
			ReboundSkillEventArgs obj = args as ReboundSkillEventArgs;
			ulong customReboundId = obj.customReboundId;
			EntityHandle attacker = obj.attacker;
			HeroReboundBehaviorData.ReboundType reboundType = obj.reboundType;
			CollisionInfo collisionInfo = obj.collisionInfo;
			if (ExecuteRebound(attacker, reboundType, collisionInfo))
			{
				entity.data.skillSyncInfo.SetCustomReboundId(customReboundId);
			}
		}
	}

	private static void EnqueueSkillRebound(int entityId, EntityHandle target, EEntityType entityType, List<int> skillTag)
	{
		SkillUIEventProcess.SkillUIEventInfo skillUIEventInfo = ClassManager.Get<SkillUIEventProcess.SkillUIEventInfo>();
		skillUIEventInfo.entityId = entityId;
		skillUIEventInfo.eventType = SkillUIEventProcess.ESkillUIEventType.SkillRebound;
		skillUIEventInfo.entityType = entityType;
		skillUIEventInfo.targetId = target.GetData<AliveData>().entityId;
		skillUIEventInfo.skillTag = skillTag;
		VarList varList = VarList.Get();
		varList.AddObject(skillUIEventInfo);
		EventAdapter<EBattleEvents>.instance.Dispatch(EBattleEvents.SkillUIRefreshEvent, varList);
	}
}
