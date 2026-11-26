using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.HitEffect;

public class CombatEffectHitProcess : CombatEffectBaseProcess
{
	public class HitProcessInfo : IClass
	{
		public int sourceEntityId;

		public int targetEntityId;

		public EffectSourceInfo effectSourceInfo;

		public EEffectBindType effectBindType;

		public string path;

		public string bindPoint;

		public Vector3 offset;

		public Vector3 euler;

		public int duration;

		public int delayFrame;

		public bool freezeRotX;

		public bool freezeRotY;

		public bool freezeRotZ;

		public Vector3 scale;

		public bool isHitEffect;

		public string mediaPackName;

		public string audioPackName;

		public int skillId;

		public int curSkillFrame;

		public EEffectRotateType rotateType;

		public float timeStamp;

		public EffectOwnerType overrideOwnerType;

		public float playSpeedRatio;

		public uint objIndex { get; set; }

		public int version { get; set; }

		public void OnReset()
		{
			sourceEntityId = 0;
			targetEntityId = 0;
			effectSourceInfo = default;
			effectBindType = EEffectBindType.World;
			path = null;
			bindPoint = null;
			offset = default;
			euler = default;
			duration = 0;
			delayFrame = 0;
			freezeRotX = false;
			freezeRotY = false;
			freezeRotZ = false;
			scale = default;
			isHitEffect = false;
			mediaPackName = null;
			audioPackName = null;
			skillId = 0;
			curSkillFrame = 0;
			rotateType = EEffectRotateType.BindPoint;
			timeStamp = 0f;
			overrideOwnerType = EffectOwnerType.None;
			playSpeedRatio = 0f;
		}
	}

	private Queue<HitProcessInfo> m_hitProcessQueue = new Queue<HitProcessInfo>(32);

	private int m_frameCount = 1;

	private int m_curFrameCount;

	private int m_hitCount = 1;

	public override void Initialize()
	{
		m_curFrameCount = 0;
		BattleConfigData data = BattleConfigManager.Data;
		switch (DeviceGradingManager.deviceGrade)
		{
		case DeviceGradingManager.EDeviceGrade.Low:
			m_frameCount = data.hitFrameCountForLow;
			m_hitCount = data.combatHitEffectCountForLow;
			break;
		case DeviceGradingManager.EDeviceGrade.Medium:
			m_frameCount = data.hitFrameCountForMedium;
			m_hitCount = data.combatHitEffectCountForMedium;
			break;
		case DeviceGradingManager.EDeviceGrade.High:
			m_frameCount = data.hitFrameCountForHigh;
			m_hitCount = data.combatHitEffectCountForHigh;
			break;
		case DeviceGradingManager.EDeviceGrade.Ultra:
			m_frameCount = data.hitFrameCountForPerfect;
			m_hitCount = data.combatHitEffectCountForPerfect;
			break;
		}
	}

	public override void Start()
	{
		EventAdapter<EBattleEvents>.instance.Listen(EBattleEvents.HitEffect, OnHitEffect);
	}

	private void OnHitEffect(EBattleEvents id, VarList args)
	{
		if (args.GetObject(0) is HitProcessInfo hitProcessInfo)
		{
			m_hitProcessQueue.Enqueue(hitProcessInfo);
		}
	}

	public override void Update()
	{
	}

	public override void LateUpdate()
	{
		m_curFrameCount++;
		if (m_curFrameCount < m_frameCount)
		{
			return;
		}
		m_curFrameCount = 0;
		if (m_hitProcessQueue.Count <= 0)
		{
			return;
		}
		int num = Mathf.Min(m_hitCount, m_hitProcessQueue.Count);
		for (int i = 0; i < num; i++)
		{
			if (m_hitProcessQueue.Count <= 0)
			{
				continue;
			}
			HitProcessInfo hitProcessInfo = m_hitProcessQueue.Dequeue();
			try
			{
				using EffectTransmitArgs effectTransmitArgs = ClassManager.Get<EffectTransmitArgs>();
				if (BattleManager.IsInKiBoBattle() && Time.time - hitProcessInfo.timeStamp > 1.5f)
				{
					continue;
				}
				EntityHandle entity = EntityManager.GetEntity(hitProcessInfo.targetEntityId);
				EntityHandle entity2 = EntityManager.GetEntity(hitProcessInfo.sourceEntityId);
				AliveData data;
				if (entity != null && entity.IsValid() && entity2 != null && entity2.IsValid())
				{
					if (!AzurWorld.Instance.IsMulitPlayerOnlineMode || !Macro.MULIT_BATTLE_DISIBLE_OTHER_PLAYER_EFFECT)
					{
						goto IL_0179;
					}
					data = entity2.GetEntity<AliveEntity>().data;
					if (data.isMainControl)
					{
						goto IL_0179;
					}
					if (!data.summonProperty.IsSummon())
					{
						goto IL_0154;
					}
					AliveData aliveData = data.owner?.GetEntity<AliveEntity>()?.data;
					if (aliveData == null || (aliveData.entityType != EEntityType.Hero && aliveData.entityType != EEntityType.Independent && aliveData.entityType != EEntityType.Pet))
					{
						goto IL_0154;
					}
				}
				goto end_IL_0074;
				IL_0154:
				if (data.entityType != EEntityType.Hero && data.entityType != EEntityType.Independent && data.entityType != EEntityType.Pet)
				{
					goto IL_0179;
				}
				goto end_IL_0074;
				IL_0179:
				int effectId = EffectManager.GetEffectId();
				effectTransmitArgs.source = entity2;
				effectTransmitArgs.id = effectId;
				effectTransmitArgs.effectSourceInfo = hitProcessInfo.effectSourceInfo;
				effectTransmitArgs.bindType = hitProcessInfo.effectBindType;
				effectTransmitArgs.path = hitProcessInfo.path;
				effectTransmitArgs.resourceId = hitProcessInfo.path.GetHashCode();
				effectTransmitArgs.bindPoint = hitProcessInfo.bindPoint;
				effectTransmitArgs.offset = hitProcessInfo.offset;
				effectTransmitArgs.euler = hitProcessInfo.euler;
				effectTransmitArgs.duration = hitProcessInfo.duration;
				effectTransmitArgs.delayFrame = hitProcessInfo.delayFrame;
				effectTransmitArgs.freezeRotX = hitProcessInfo.freezeRotX;
				effectTransmitArgs.freezeRotY = hitProcessInfo.freezeRotY;
				effectTransmitArgs.freezeRotZ = hitProcessInfo.freezeRotZ;
				effectTransmitArgs.scale = hitProcessInfo.scale;
				effectTransmitArgs.isHitEffect = hitProcessInfo.isHitEffect;
				effectTransmitArgs.mediaPackName = hitProcessInfo.mediaPackName;
				if (!string.IsNullOrEmpty(hitProcessInfo.audioPackName))
				{
					effectTransmitArgs.overrideAudio = true;
					effectTransmitArgs.audioPackName = hitProcessInfo.audioPackName;
				}
				effectTransmitArgs.skillId = hitProcessInfo.skillId;
				effectTransmitArgs.curSkillFrame = hitProcessInfo.curSkillFrame;
				effectTransmitArgs.rotateType = hitProcessInfo.rotateType;
				effectTransmitArgs.overrideOwnerType = hitProcessInfo.overrideOwnerType;
				effectTransmitArgs.playSpeedRatio = hitProcessInfo.playSpeedRatio;
				entity.entity.Transmit(ETransmitType.CreateEffect, effectTransmitArgs);
				end_IL_0074:;
			}
			finally
			{
				ClassManager.Free(hitProcessInfo);
			}
		}
		num = m_hitProcessQueue.Count;
		if (num <= 0)
		{
			return;
		}
		for (int j = 0; j < num; j++)
		{
			if (m_hitProcessQueue.Count > 0)
			{
				ClassManager.Free(m_hitProcessQueue.Dequeue());
			}
		}
	}

	public override void Clear()
	{
		EventAdapter<EBattleEvents>.instance.Cancel(EBattleEvents.HitEffect, OnHitEffect);
		while (m_hitProcessQueue.Count > 0)
		{
			HitProcessInfo hitProcessInfo = m_hitProcessQueue.Dequeue();
			hitProcessInfo.OnReset();
			ClassManager.Free(hitProcessInfo);
		}
		m_curFrameCount = 0;
	}

	public override void Dispose()
	{
	}
}
