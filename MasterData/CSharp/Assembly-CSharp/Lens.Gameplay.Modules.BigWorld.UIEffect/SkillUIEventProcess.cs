using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.GameEvent;
using Lens.Framework;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Lens.Gameplay.Modules.BigWorld.UIEffect;

public class SkillUIEventProcess : CombatEffectBaseProcess
{
	public enum ESkillUIEventType
	{
		None,
		ShowSkillProcessBar,
		UIChargingSkill,
		OnCastSkill,
		OnStopSkill,
		OnCastSwitchSkill,
		MultiSkillNotice,
		MultiSkillNoticeUpdate,
		SkillRebound,
		ComboAttack,
		BreakCombineAttackRefresh
	}

	public class SkillUIEventInfo : IClass
	{
		public int entityId;

		public ESkillUIEventType eventType;

		public int curSkillId;

		public float process;

		public int skillId;

		public int chargeCount;

		public int curIndex;

		public float chargeProcess;

		public EChargingSkillStatus chargeStatus;

		public int configId;

		public EEntityType entityType;

		public int intArg;

		public int castConfigId;

		public int slotType;

		public int skillIdForCast;

		public int subSkillIndex;

		public EMultiSkillNoticeOperateType oprateType;

		public float skillFill;

		public int playerEntityId;

		public List<int> skillTag;

		public int targetId;

		public int attackerEntityId;

		public int receiverEntityId;

		public float comboDamage;

		public uint objIndex { get; set; }

		public int version { get; set; }

		public void OnReset()
		{
			entityId = 0;
			eventType = ESkillUIEventType.None;
			curSkillId = 0;
			process = 0f;
			skillId = 0;
			chargeCount = 0;
			curIndex = 0;
			chargeProcess = 0f;
			chargeStatus = EChargingSkillStatus.Start;
			configId = 0;
			entityType = EEntityType.None;
			intArg = 0;
			castConfigId = 0;
			slotType = 0;
			skillIdForCast = 0;
			subSkillIndex = 0;
			oprateType = EMultiSkillNoticeOperateType.None;
			skillFill = 0f;
			playerEntityId = 0;
			skillTag = null;
			attackerEntityId = 0;
			receiverEntityId = 0;
			comboDamage = 0f;
			targetId = 0;
		}
	}

	private Dictionary<(int, ESkillUIEventType), SkillUIEventInfo> m_pendingEvents = new Dictionary<(int, ESkillUIEventType), SkillUIEventInfo>();

	private Queue<SkillUIEventInfo> m_fireOnceQueue = new Queue<SkillUIEventInfo>(16);

	public override void Initialize()
	{
	}

	private void OnSkillUIRefreshEvent(EBattleEvents id, VarList args)
	{
		if (!(args.GetObject(0) is SkillUIEventInfo skillUIEventInfo))
		{
			return;
		}
		if (skillUIEventInfo.eventType == ESkillUIEventType.ShowSkillProcessBar || skillUIEventInfo.eventType == ESkillUIEventType.UIChargingSkill || skillUIEventInfo.eventType == ESkillUIEventType.MultiSkillNoticeUpdate)
		{
			(int, ESkillUIEventType) key = (skillUIEventInfo.entityId, skillUIEventInfo.eventType);
			if (m_pendingEvents.TryGetValue(key, out var value))
			{
				ClassManager.Free(value);
			}
			m_pendingEvents.set_Item(key, skillUIEventInfo);
		}
		else
		{
			m_fireOnceQueue.Enqueue(skillUIEventInfo);
		}
	}

	public override void Start()
	{
		EventAdapter<EBattleEvents>.instance.RegisterEvent(EBattleEvents.SkillUIRefreshEvent, OnSkillUIRefreshEvent);
	}

	public override void Update()
	{
	}

	public override void LateUpdate()
	{
		if (m_pendingEvents.Count > 0)
		{
			foreach (KeyValuePair<(int, ESkillUIEventType), SkillUIEventInfo> pendingEvent in m_pendingEvents)
			{
				SkillUIEventInfo value = pendingEvent.Value;
				switch (value.eventType)
				{
				case ESkillUIEventType.ShowSkillProcessBar:
					DispatchShowSkillProcessBar(value);
					break;
				case ESkillUIEventType.UIChargingSkill:
					DispatchUIChargingSkill(value);
					break;
				case ESkillUIEventType.MultiSkillNoticeUpdate:
					DispatchMultiSkillNotice(value);
					break;
				}
				ClassManager.Free(value);
			}
			m_pendingEvents.Clear();
		}
		while (m_fireOnceQueue.Count > 0)
		{
			SkillUIEventInfo skillUIEventInfo = m_fireOnceQueue.Dequeue();
			switch (skillUIEventInfo.eventType)
			{
			case ESkillUIEventType.OnCastSkill:
				DispatchOnCastSkill(skillUIEventInfo);
				break;
			case ESkillUIEventType.OnStopSkill:
				DispatchOnStopSkill(skillUIEventInfo);
				break;
			case ESkillUIEventType.OnCastSwitchSkill:
				DispatchOnCastSwitchSkill(skillUIEventInfo);
				break;
			case ESkillUIEventType.MultiSkillNotice:
				DispatchMultiSkillNotice(skillUIEventInfo);
				break;
			case ESkillUIEventType.SkillRebound:
				DispatchSkillRebound(skillUIEventInfo);
				break;
			case ESkillUIEventType.ComboAttack:
				DispatchComboAttack(skillUIEventInfo);
				break;
			}
			ClassManager.Free(skillUIEventInfo);
		}
	}

	public override void Clear()
	{
		EventAdapter<EBattleEvents>.instance.UnregisterEvent(EBattleEvents.SkillUIRefreshEvent, OnSkillUIRefreshEvent);
		foreach (KeyValuePair<(int, ESkillUIEventType), SkillUIEventInfo> pendingEvent in m_pendingEvents)
		{
			ClassManager.Free(pendingEvent.Value);
		}
		m_pendingEvents.Clear();
		while (m_fireOnceQueue.Count > 0)
		{
			ClassManager.Free(m_fireOnceQueue.Dequeue());
		}
	}

	public override void Dispose()
	{
	}

	private void DispatchMultiSkillNotice(SkillUIEventInfo info)
	{
		EntityHandle entity = EntityManager.GetEntity(info.playerEntityId);
		if (entity != null && entity.IsValid())
		{
			MultiSkillNoticeArgs multiSkillNoticeArgs = ClassManager.Get<MultiSkillNoticeArgs>();
			multiSkillNoticeArgs.skillId = info.skillId;
			multiSkillNoticeArgs.oprateType = info.oprateType;
			multiSkillNoticeArgs.skillFill = info.skillFill;
			entity.entity.DispatchUIEvent(EUIEventType.MultiSkillNotice, multiSkillNoticeArgs);
		}
	}

	private void DispatchShowSkillProcessBar(SkillUIEventInfo info)
	{
		SkillProcessEventArgs e = ClassManager.Get<SkillProcessEventArgs>();
		e.entityId = info.entityId;
		e.curSkillId = info.curSkillId;
		e.process = info.process;
		ExternalManager.DispatchEvent(EExternalEventType.ShowSkillProcessBar, e);
		ClassManager.Free(e);
	}

	private void DispatchUIChargingSkill(SkillUIEventInfo info)
	{
		UIChargingSkillEventArgs e = ClassManager.Get<UIChargingSkillEventArgs>();
		e.entityId = info.entityId;
		e.skillId = info.skillId;
		e.count = info.chargeCount;
		e.curIndex = info.curIndex;
		e.chargeProcess = info.chargeProcess;
		e.status = info.chargeStatus;
		e.configId = info.configId;
		e.entityType = info.entityType;
		ExternalManager.DispatchEvent(EExternalEventType.UIChargingSkill, e);
		ClassManager.Free(e);
	}

	private void DispatchOnCastSkill(SkillUIEventInfo info)
	{
		CommonIntEventArgs e = ClassManager.Get<CommonIntEventArgs>();
		e.entityId = info.entityId;
		e.intArg = info.intArg;
		ExternalManager.DispatchEvent(EExternalEventType.OnCastSkill, e);
		ClassManager.Free(e);
	}

	private void DispatchOnStopSkill(SkillUIEventInfo info)
	{
		CommonTwoIntEventArgs e = ClassManager.Get<CommonTwoIntEventArgs>();
		e.entityId = info.entityId;
		e.int1Arg = info.intArg;
		e.int2Arg = info.subSkillIndex;
		ExternalManager.DispatchEvent(EExternalEventType.OnStopSkill, e);
		ClassManager.Free(e);
	}

	private void DispatchComboAttack(SkillUIEventInfo info)
	{
		EntityHandle aliveEntity = EntityManager.GetAliveEntity(info.attackerEntityId);
		EntityHandle aliveEntity2 = EntityManager.GetAliveEntity(info.receiverEntityId);
		if (aliveEntity != null && aliveEntity.IsValid() && aliveEntity2 != null && aliveEntity2.IsValid())
		{
			AliveData data = aliveEntity.GetEntity<AliveEntity>().data;
			AliveData data2 = aliveEntity2.GetEntity<AliveEntity>().data;
			EntityHandle controllingEntity = EntityManager.ControllingEntity;
			if (controllingEntity != null && controllingEntity.IsValid() && data.isMainControl && data.campType == ECampType.Player && data.entityId != data2.entityId && (data.entityType == EEntityType.Hero || data.entityType == EEntityType.Pet) && !data.summonProperty.isCombot && EntityManager.MainPlayer != null && EntityManager.MainPlayer.IsValid())
			{
				DamageRecordTransmitArgs damageRecordTransmitArgs = ClassManager.Get<DamageRecordTransmitArgs>();
				damageRecordTransmitArgs.damagedCamp = data2.campType;
				damageRecordTransmitArgs.damage = info.comboDamage;
				EntityManager.MainPlayer.entity.Transmit(ETransmitType.ComboAttack, damageRecordTransmitArgs);
				damageRecordTransmitArgs.Free();
			}
		}
	}

	private void DispatchSkillRebound(SkillUIEventInfo info)
	{
		if (info.skillTag == null)
		{
			return;
		}
		if (info.skillTag.Contains(18) || info.skillTag.Contains(19))
		{
			EntityHandle entity = EntityManager.GetEntity(info.targetId);
			EntityHandle entity2 = EntityManager.GetEntity(info.entityId);
			if (entity == null || entity2 == null)
			{
				return;
			}
			CSPerfectDefense cSPerfectDefense = ProtoFactory.Get<CSPerfectDefense>();
			cSPerfectDefense.uuid = entity2.GetData<AliveData>().UUID;
			cSPerfectDefense.targetUuid = entity.GetData<AliveData>().UUID;
			NetManager.SendMessage(CSProtoIDType.CSProtoPerfectDefense, cSPerfectDefense);
		}
		SkillReboundEventArgs e = ClassManager.Get<SkillReboundEventArgs>();
		e.entityId = info.entityId;
		e.entityType = info.entityType;
		e.skillTag = info.skillTag;
		ExternalManager.DispatchEvent(EExternalEventType.SkillRebound, e);
		ClassManager.Free(e);
	}

	private void DispatchOnCastSwitchSkill(SkillUIEventInfo info)
	{
		CastSkillArgs castSkillArgs = ClassManager.Get<CastSkillArgs>();
		castSkillArgs.entityId = info.entityId;
		castSkillArgs.castConfigId = info.castConfigId;
		castSkillArgs.type = info.slotType;
		castSkillArgs.skillId = info.skillIdForCast;
		ExternalManager.DispatchEvent(EExternalEventType.OnCastSwitchSkill, castSkillArgs);
		ClassManager.Free(castSkillArgs);
	}
}
