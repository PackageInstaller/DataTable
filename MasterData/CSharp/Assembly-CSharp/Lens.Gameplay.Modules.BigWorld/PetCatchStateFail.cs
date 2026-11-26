using Azur.Gameplay;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class PetCatchStateFail : PetCatchPerformanceStateBase
{
	private float m_timer;

	private float m_shrinkTimer;

	private float m_cardTimer;

	private float m_burstTimer;

	private bool m_failEffectPlayed;

	private bool m_failNotify;

	protected override EPetCatchPerformState StateType => EPetCatchPerformState.Fail;

	private bool IsPerformComplete { get; set; }

	public override void OnEnter(PetCatchStateContext ctx)
	{
		base.OnEnter(ctx);
		ctx.state = EPetCatchPerformState.Fail;
		m_shrinkTimer = ctx.m_Args.ScaleUpCurve.keys[^1].time;
		IsPerformComplete = false;
		m_failEffectPlayed = false;
		m_failNotify = false;
		m_timer = 0f;
		if (ctx.hitStateDuration < ctx.m_Args.HitToCardDelay)
		{
			m_cardTimer = ctx.m_Args.HitToCardDelay - ctx.hitStateDuration;
		}
		if (ctx.hitStateDuration < ctx.m_Args.HitToBurstDelay)
		{
			m_burstTimer = ctx.m_Args.HitToBurstDelay - ctx.hitStateDuration;
		}
		ApplyIceEffect(isOn: true);
	}

	public override void Update(float deltaTime)
	{
		if (!IsPerformComplete)
		{
			UpdateAnimation(deltaTime);
		}
	}

	public override void OnExit(out PetCatchStateContext ctx)
	{
		UnloadEffects();
		StopMonsterCaptureShrink();
		ApplyIceEffect(isOn: false);
		IsPerformComplete = false;
		m_failEffectPlayed = false;
		m_failNotify = false;
		m_timer = 0f;
		m_cardTimer = 0f;
		m_shrinkTimer = 0f;
		base.OnExit(out ctx);
	}

	private void UpdateAnimation(float deltaTime)
	{
		Transform monsterTransform = context.monsterTransform;
		if (!monsterTransform)
		{
			IsPerformComplete = true;
			return;
		}
		m_timer += deltaTime;
		float hudDuration = context.hudDuration;
		if (!m_failEffectPlayed && m_timer > hudDuration)
		{
			m_failEffectPlayed = true;
			PlayFailEffect();
			UnloadEffect(context.effectCard);
			monsterTransform.gameObject.SetActive(value: true);
			context.effectCard = EffectPool.EffectHandleRef.s_null;
		}
		if (m_cardTimer > 0f)
		{
			m_cardTimer -= deltaTime;
			if (m_cardTimer <= 0f)
			{
				PlayCardEffect();
			}
		}
		if (m_burstTimer > 0f)
		{
			m_burstTimer -= deltaTime;
			if (m_burstTimer <= 0f)
			{
				PlayBurstEffect();
			}
		}
		if (m_timer > hudDuration)
		{
			float num = m_timer - hudDuration;
			if (num >= context.m_Args.FailDuration)
			{
				IsPerformComplete = true;
				context.state = EPetCatchPerformState.End;
			}
			if (!m_failNotify && num > m_shrinkTimer)
			{
				m_failNotify = true;
				StopMonsterCaptureShrink();
				ApplyIceEffect(isOn: false);
				context.state = EPetCatchPerformState.FailNotify;
			}
			if (num < m_shrinkTimer)
			{
				float time = num / m_shrinkTimer;
				float t = context.m_Args.ScaleUpCurve.Evaluate(time);
				monsterTransform.position = Vector3.LerpUnclamped(context.hitPoint + new Vector3(0f, context.m_Args.ShrinkOffsetY, 0f), context.startPosition, t);
				monsterTransform.localScale = Vector3.LerpUnclamped(Vector3.zero, context.startScale, t);
			}
		}
	}

	private void StopMonsterCaptureShrink()
	{
		Transform monsterTransform = context.monsterTransform;
		if ((bool)monsterTransform)
		{
			monsterTransform.gameObject.SetActive(value: true);
			monsterTransform.localScale = context.startScale;
		}
	}

	private void PlayFailEffect()
	{
		string text = LoadEffect(context.ballType, EPetCatchEffect.Fail);
		if (text != null)
		{
			context.PlayEffect(text, EPetCatchEffect.Fail);
			GameAudioManager.PlaySound(AzurWorld.PetCatchManagerMgr.FinishCatchFailSound);
		}
	}

	private void UnloadEffects()
	{
		UnloadEffect(context.effectDuration);
		UnloadEffect(context.effectCard);
		UnloadEffect(context.effectFail);
		UnloadEffect(context.effectBurst);
		context.effectDuration = EffectPool.EffectHandleRef.s_null;
		context.effectCard = EffectPool.EffectHandleRef.s_null;
		context.effectFail = EffectPool.EffectHandleRef.s_null;
		context.effectBurst = EffectPool.EffectHandleRef.s_null;
	}
}
