using System;
using Azur.Gameplay;
using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class PetCatchStateContext : IClass, IDisposable
{
	public EntityHandle monsterEntity;

	public int monsterEntityId;

	public Transform monsterTransform;

	private Transform m_HitPointTrans;

	public Vector3 startPosition;

	public Vector3 startScale;

	public float hudDuration;

	public float hitStateDuration;

	private Vector3 m_cachedHitPoint;

	public RealTimePetCatchPerformanceArgs m_Args;

	public EPetCatchPerformState state;

	public EServerCatchResult serverResult;

	public int ballType;

	public EffectPool.EffectHandleRef effectHit;

	public EffectPool.EffectHandleRef effectDuration;

	public EffectPool.EffectHandleRef effectBurst;

	public EffectPool.EffectHandleRef effectCard;

	public EffectPool.EffectHandleRef effectSuccess;

	public EffectPool.EffectHandleRef effectSuccessFade;

	public EffectPool.EffectHandleRef effectFail;

	private readonly int[] m_effectRequestIds = new int[7];

	private Action<IEffect, EffectPool.EffectHandleRef> m_onEffectComplete;

	private string m_hitSoundEvent;

	private string m_durationSoundEvent;

	public Vector3 hitPoint => m_cachedHitPoint;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void Init(EntityHandle hitMonster, int ball, RealTimePetCatchPerformanceArgs args)
	{
		monsterEntity = hitMonster;
		monsterEntityId = hitMonster?.entity?.data?.entityId ?? (-1);
		monsterTransform = hitMonster?.entity?.transform?.GetRawTransform();
		m_HitPointTrans = GetHitPoint(hitMonster);
		ballType = ball;
		CacheHitPointPosition();
		m_Args = args;
		state = EPetCatchPerformState.Idle;
		serverResult = EServerCatchResult.None;
	}

	private void CacheHitPointPosition()
	{
		if ((bool)m_HitPointTrans)
		{
			m_cachedHitPoint = m_HitPointTrans.position;
		}
		else if ((bool)monsterTransform)
		{
			m_cachedHitPoint = monsterTransform.position;
		}
		else
		{
			m_cachedHitPoint = Vector3.zero;
		}
	}

	private Transform GetHitPoint(EntityHandle monster)
	{
		if (monster.entity is AliveEntity aliveEntity)
		{
			Transform transform = aliveEntity.model.GetTransform("HitPoint");
			if ((bool)transform)
			{
				return transform;
			}
		}
		return null;
	}

	public void PlayEffect(string path, EPetCatchEffect effectType, string soundEvent = null)
	{
		UnloadEffect(GetEffect(effectType));
		int effectHandleIndex = EffectManager.GetEffectHandleIndex();
		m_effectRequestIds[(int)effectType] = effectHandleIndex;
		if (effectType == EPetCatchEffect.Hit)
		{
			m_hitSoundEvent = soundEvent;
		}
		if (effectType == EPetCatchEffect.Duration)
		{
			m_durationSoundEvent = soundEvent;
		}
		EffectPool.EffectHandleRef effectHandleRef = EffectManager.GetEffectHandleRef(path, effectHandleIndex, Macro.EFFECT_ASYNC_INSTANTIATE, m_onEffectComplete ?? (m_onEffectComplete = OnEffectComplete), Macro.EffectIgnoreFlag.IgnoreEffectBlockBullet);
		if (m_effectRequestIds[(int)effectType] == effectHandleIndex)
		{
			SetEffect(effectType, effectHandleRef);
		}
	}

	public void UnloadEffect(EffectPool.EffectHandleRef handleRef)
	{
		if (!handleRef.IsValid())
		{
			return;
		}
		for (int i = 0; i < m_effectRequestIds.Length; i++)
		{
			if (m_effectRequestIds[i] == handleRef.handleIndex)
			{
				m_effectRequestIds[i] = 0;
				SetEffect((EPetCatchEffect)i, EffectPool.EffectHandleRef.s_null);
				break;
			}
		}
		if (!handleRef.effectHandle.IsDone)
		{
			EffectManager.CancelEffectHandleRef(handleRef);
			return;
		}
		if ((bool)handleRef.effect?.gameObject)
		{
			handleRef.effect.gameObject.SetActive(value: false);
		}
		EffectManager.FreeEffectHandleRefImmediately(handleRef);
	}

	private EffectPool.EffectHandleRef GetEffect(EPetCatchEffect effectType)
	{
		return effectType switch
		{
			EPetCatchEffect.Hit => effectHit, 
			EPetCatchEffect.Duration => effectDuration, 
			EPetCatchEffect.Burst => effectBurst, 
			EPetCatchEffect.Card => effectCard, 
			EPetCatchEffect.Success => effectSuccess, 
			EPetCatchEffect.SuccessFade => effectSuccessFade, 
			EPetCatchEffect.Fail => effectFail, 
			_ => EffectPool.EffectHandleRef.s_null, 
		};
	}

	private void SetEffect(EPetCatchEffect effectType, EffectPool.EffectHandleRef handleRef)
	{
		switch (effectType)
		{
		case EPetCatchEffect.Hit:
			effectHit = handleRef;
			break;
		case EPetCatchEffect.Duration:
			effectDuration = handleRef;
			break;
		case EPetCatchEffect.Burst:
			effectBurst = handleRef;
			break;
		case EPetCatchEffect.Card:
			effectCard = handleRef;
			break;
		case EPetCatchEffect.Success:
			effectSuccess = handleRef;
			break;
		case EPetCatchEffect.SuccessFade:
			effectSuccessFade = handleRef;
			break;
		case EPetCatchEffect.Fail:
			effectFail = handleRef;
			break;
		}
	}

	private void OnEffectComplete(IEffect effect, EffectPool.EffectHandleRef handleRef)
	{
		if (!handleRef.IsValid())
		{
			return;
		}
		int num = Array.IndexOf(m_effectRequestIds, handleRef.handleIndex);
		if (num < 0 || m_Args == null || !monsterTransform || !(effect?.gameObject))
		{
			UnloadEffect(handleRef);
			return;
		}
		EPetCatchEffect ePetCatchEffect = (EPetCatchEffect)num;
		SetEffect(ePetCatchEffect, handleRef);
		_ = 5;
		_ = 6;
		if (ePetCatchEffect == EPetCatchEffect.Burst)
		{
			UnloadEffect(effectDuration);
			effectDuration = EffectPool.EffectHandleRef.s_null;
		}
		float num2 = ePetCatchEffect switch
		{
			EPetCatchEffect.Hit => m_Args.HitEffectOffsetY, 
			EPetCatchEffect.Duration => m_Args.DurationEffectOffsetY, 
			EPetCatchEffect.Burst => m_Args.DurationEffectOffsetY, 
			EPetCatchEffect.Card => m_Args.CardEffectOffsetY, 
			EPetCatchEffect.Success => m_Args.SuccessEffectOffsetY, 
			EPetCatchEffect.SuccessFade => m_Args.SuccessFadeEffectOffsetY, 
			EPetCatchEffect.Fail => m_Args.FailEffectOffsetY, 
			_ => 0f, 
		};
		effect.transform.SetParent(monsterTransform.parent);
		Vector3 position = hitPoint;
		position.y += num2;
		effect.transform.SetPositionAndRotation(position, monsterTransform.rotation);
		if (ePetCatchEffect == EPetCatchEffect.Duration || ePetCatchEffect == EPetCatchEffect.Burst || ePetCatchEffect == EPetCatchEffect.Fail)
		{
			float num3 = 1f;
			if (monsterEntity?.entity is AliveEntity { data: { unitConfig: { starlinkEffectScale: var starlinkEffectScale } } } && starlinkEffectScale > 0)
			{
				num3 = (float)starlinkEffectScale * 0.0001f;
			}
			if (!Mathf.Approximately(num3, 1f))
			{
				effect.transform.localScale = Vector3.one * num3;
			}
		}
		effect.gameObject.SetActive(value: true);
		string text = ePetCatchEffect switch
		{
			EPetCatchEffect.Hit => m_hitSoundEvent, 
			EPetCatchEffect.Duration => m_durationSoundEvent, 
			_ => null, 
		};
		if (text != null)
		{
			GameAudioManager.PlaySound(text);
		}
	}

	public void OnReset()
	{
		m_Args = null;
		UnloadEffect(effectHit);
		UnloadEffect(effectDuration);
		UnloadEffect(effectBurst);
		UnloadEffect(effectCard);
		UnloadEffect(effectSuccess);
		UnloadEffect(effectSuccessFade);
		UnloadEffect(effectFail);
		Array.Clear(m_effectRequestIds, 0, m_effectRequestIds.Length);
		m_hitSoundEvent = null;
		m_durationSoundEvent = null;
		monsterEntity = null;
		monsterEntityId = -1;
		monsterTransform = null;
		m_HitPointTrans = null;
		m_cachedHitPoint = Vector3.zero;
		startPosition = Vector3.zero;
		startScale = Vector3.one;
		hudDuration = 0f;
		hitStateDuration = 0f;
		state = EPetCatchPerformState.Idle;
		serverResult = EServerCatchResult.None;
		effectHit = EffectPool.EffectHandleRef.s_null;
		effectDuration = EffectPool.EffectHandleRef.s_null;
		effectBurst = EffectPool.EffectHandleRef.s_null;
		effectCard = EffectPool.EffectHandleRef.s_null;
		effectSuccess = EffectPool.EffectHandleRef.s_null;
		effectSuccessFade = EffectPool.EffectHandleRef.s_null;
		effectFail = EffectPool.EffectHandleRef.s_null;
	}

	public void Dispose()
	{
		OnReset();
	}
}
