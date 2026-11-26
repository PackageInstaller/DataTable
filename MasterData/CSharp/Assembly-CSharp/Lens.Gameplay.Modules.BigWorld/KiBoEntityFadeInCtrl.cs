using System;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class KiBoEntityFadeInCtrl : IClass
{
	public enum EFadeInState
	{
		None,
		Start,
		BornShow,
		IdleState,
		BattleShow
	}

	private const int TO_IDLE_TIME = 250;

	private EntityHandle m_entityHandle;

	private int m_callId = -1;

	private Action<int> m_endCb;

	private int m_entityId;

	private float m_fadeInTime;

	private EffectPool.EffectHandleRef m_Effect;

	private EKiboSummonSrcType m_SummonSrcType;

	private Action<IEffect, EffectPool.EffectHandleRef, float> m_OnEffectCreate;

	private EFadeInState m_State;

	private bool m_fadeInPlaying;

	private bool m_canCastEntrySkill;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		Stop();
		m_entityHandle = null;
		TimerMgr.instance.Stop(m_callId);
		m_callId = 0;
		m_endCb = null;
		m_entityId = 0;
		m_fadeInTime = 0f;
		m_SummonSrcType = EKiboSummonSrcType.None;
		m_fadeInPlaying = false;
		m_canCastEntrySkill = false;
	}

	public void Start(EntityHandle entityHandle, float fadeInTime, EKiboSummonSrcType summonSrcType, Action<int> endCb, Action<IEffect, EffectPool.EffectHandleRef, float> onEffectCreate)
	{
		m_entityHandle = entityHandle;
		AliveEntity entity = entityHandle.GetEntity<AliveEntity>();
		m_fadeInTime = fadeInTime;
		m_SummonSrcType = summonSrcType;
		if (entity != null && entity.IsValid() && IsLocalSummon())
		{
			m_entityId = entity.data.entityId;
			if (null != entity.ai)
			{
				entity.ai.StopGraph();
			}
		}
		m_endCb = endCb;
		m_OnEffectCreate = onEffectCreate;
		m_canCastEntrySkill = Macro.IsKiboRingSimulator && IsLocalSummon() && CheckEntrySkillCastable();
		if (!BornDelay() && IsLocalSummon())
		{
			ToBattleShow();
		}
	}

	private bool IsLocalSummon()
	{
		return KiboDuelHelper.IsLocalSummon(m_SummonSrcType);
	}

	public void Stop()
	{
		TimerMgr.instance.Stop(m_callId);
		m_callId = 0;
	}

	public void Update()
	{
		if (m_Effect.IsValid())
		{
			IEffect effectGo = m_Effect.effectHandle.effectGo;
			if (effectGo != null && m_entityHandle != null && m_entityHandle.IsValid())
			{
				effectGo.transform.position = m_entityHandle.entity.data.GetPosition();
			}
		}
		if (m_fadeInPlaying && m_entityHandle != null && m_entityHandle.IsValid())
		{
			AliveEntity entity = m_entityHandle.GetEntity<AliveEntity>();
			if (entity != null && entity.IsValid() && entity.data.controlProperty.underFrozen)
			{
				m_fadeInPlaying = false;
				entity.ForceGraduallyFadeEnd();
			}
		}
	}

	private bool BornDelay()
	{
		if (m_entityHandle == null || !m_entityHandle.IsValid())
		{
			return false;
		}
		AliveEntity m_entity = m_entityHandle.GetEntity<AliveEntity>();
		if (m_entity == null || !m_entity.IsValid() || m_entity.data.moveProperty == null)
		{
			return false;
		}
		m_entity.data.moveProperty.SetIgnoreEntityBlock(_ignoreEntityBlock: true);
		TDMediaPack td = TDMediaPackTable.GetMediaPack(TDGameTable.QueryString(ConstType.KIBO_DUEL_KIBO_SUMMON_EFFECT, "pre_kibo_summon"));
		if (m_fadeInTime > 0f && null != td)
		{
			m_Effect = EffectManager.GetEffectHandleRef(td.GetVfxPrefab(0), Macro.EFFECT_ASYNC_INSTANTIATE, (IEffect e, EffectPool.EffectHandleRef effectRef) =>
			{
				if (e != null && !(null == e.transform))
				{
					effectRef.effectHandle.RegisterFree(OnDestroy);
					m_OnEffectCreate?.Invoke(e, effectRef, Time.time + (float)td.vfxTime / 1000f);
					e.transform.SetParent(null);
					e.transform.position = m_entity.data.GetPosition();
					if (null != m_entity.data.unitConfig)
					{
						int effectScale = m_entity.data.unitConfig.effectScale;
						effectScale /= 1000;
						if ((double)effectScale < 0.01)
						{
							e.transform.localScale = Vector3.one;
						}
						else
						{
							e.transform.localScale = new Vector3(effectScale, effectScale, effectScale);
						}
					}
					e.Play();
				}
			});
			if (IsLocalSummon())
			{
				MediaPackUtility.CustomMediaPackPlay(m_entityHandle, EMediaPackBattleEvent.KiboDuelSummonKibo);
			}
		}
		GraduallyFade(visible: true, m_fadeInTime);
		m_fadeInPlaying = true;
		TimerMgr.instance.Stop(m_callId);
		m_callId = TimerMgr.instance.Once(IdleToShow, 0.01f);
		return true;
	}

	private void OnDestroy(int handleIndex)
	{
		if (m_Effect.handleIndex == handleIndex)
		{
			EffectManager.FreeEffectHandleRef(m_Effect);
			m_Effect = default;
		}
	}

	private void IdleToShow(float d)
	{
		AliveEntity entity = m_entityHandle.GetEntity<AliveEntity>();
		if (entity != null && entity.data != null && !(null == entity.data.animator))
		{
			if (entity is KiBoEntity && KiboDuelAPI.IsInKiBoDuel())
			{
				entity.data.animator.CrossFadeInFixedTime("Engage_Idle", 0.25f);
			}
			else
			{
				entity.data.animator.CrossFadeInFixedTime("Idle", 0.25f);
			}
			float interval = m_fadeInTime - 0.25f;
			TimerMgr.instance.Stop(m_callId);
			m_callId = TimerMgr.instance.Once((float num) =>
			{
				ToBattleShow();
			}, interval);
		}
	}

	public void GraduallyFade(bool visible, float duration)
	{
		if (m_entityHandle == null)
		{
			return;
		}
		using GraduallyFadeArgs graduallyFadeArgs = ClassManager.Get<GraduallyFadeArgs>();
		graduallyFadeArgs.visible = visible;
		graduallyFadeArgs.duration = duration;
		m_entityHandle.entity.Transmit(ETransmitType.GraduallyFade, graduallyFadeArgs);
	}

	private bool CheckEntrySkillCastable()
	{
		KiBoEntity entity = m_entityHandle.GetEntity<KiBoEntity>();
		if (entity == null || !entity.IsValid())
		{
			return false;
		}
		SkillProperty.Skill skillBySlot = entity.data.skillProperty.GetSkillBySlot(206);
		if (skillBySlot == null)
		{
			return false;
		}
		if (entity.data.aliveProperty.sp < (float)skillBySlot.config.kiBoSpMax)
		{
			return false;
		}
		return entity.data.config.kiboAutoCastSkill;
	}

	private void ToBattleShow()
	{
		TimerMgr.instance.Stop(m_callId);
		m_callId = 0;
		if (!IsLocalSummon())
		{
			m_endCb?.Invoke(m_entityId);
			m_entityId = 0;
		}
		else
		{
			if (m_entityId <= 0)
			{
				return;
			}
			KiBoEntity entity = m_entityHandle.GetEntity<KiBoEntity>();
			if (entity != null && entity.IsValid())
			{
				if (!KiboDuelAPI.IsInKiBoArena() || Macro.IsKiboRingSimulator)
				{
					bool flag = false;
					if (Macro.IsKiboRingSimulator ? m_canCastEntrySkill : entity.data.config.kiboAutoCastSkill)
					{
						SkillProperty.Skill skillBySlot = entity.data.skillProperty.GetSkillBySlot(206);
						if (skillBySlot != null)
						{
							using SkillTransmitArgs skillTransmitArgs = ClassManager.Get<SkillTransmitArgs>();
							skillTransmitArgs.skillId = skillBySlot.id;
							skillTransmitArgs.direction = new Vector2(entity.transform.forward.x, entity.transform.forward.z);
							entity.data.SetLockTarget(null);
							skillTransmitArgs.ignoreSkillCd = true;
							skillTransmitArgs.setCD = false;
							skillTransmitArgs.castKiboUltraSkill = true;
							entity.Transmit(ETransmitType.SkillStart, skillTransmitArgs);
							flag = !skillTransmitArgs.castKiboUltraSkill;
						}
					}
					if (!flag)
					{
						KiboDuelHelper.SendKiboCastUltraSkill(entity.data, castUltraSkill: false);
					}
				}
				entity.data.moveProperty.SetIgnoreEntityBlock(_ignoreEntityBlock: false);
				if (null != entity.ai)
				{
					entity.ai.StartGraph();
				}
			}
			m_endCb?.Invoke(m_entityId);
			m_entityId = 0;
		}
	}
}
