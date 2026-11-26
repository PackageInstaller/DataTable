using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class PetCatchStateHit : PetCatchPerformanceStateBase
{
	private float m_timer;

	private float m_shrinkTimer;

	private bool m_durationEffectPlayed;

	private bool m_burstEffectPlayed;

	private bool m_cardEffectPlayed;

	protected override EPetCatchPerformState StateType => EPetCatchPerformState.Hit;

	public bool IsPerformComplete { get; private set; }

	public EServerCatchResult ServerResult => context.serverResult;

	public override void OnEnter(PetCatchStateContext ctx)
	{
		base.OnEnter(ctx);
		ctx.state = EPetCatchPerformState.Hit;
		m_shrinkTimer = ctx.m_Args.ScaleDownCurve.keys[^1].time;
		IsPerformComplete = false;
		m_durationEffectPlayed = false;
		m_burstEffectPlayed = false;
		m_cardEffectPlayed = false;
		PlayHitPerformance();
	}

	public override void Update(float deltaTime)
	{
		if (!IsPerformComplete)
		{
			UpdateShrinkAnimation(deltaTime);
		}
	}

	private void PlayHitPerformance()
	{
		PlayHitEffect();
		PlayMonsterCaptureShrink();
		ApplyIceEffect(isOn: true);
	}

	private void PlayMonsterCaptureShrink()
	{
		if (!(context.monsterEntity?.entity is AliveEntity))
		{
			IsPerformComplete = true;
			return;
		}
		context.startPosition = context.monsterTransform.position;
		context.startScale = context.monsterTransform.localScale;
		m_timer = 0f;
	}

	public override void OnExit(out PetCatchStateContext ctx)
	{
		UnloadEffects();
		m_durationEffectPlayed = false;
		m_burstEffectPlayed = false;
		m_cardEffectPlayed = false;
		IsPerformComplete = false;
		if (ServerResult != EServerCatchResult.Success && ServerResult != EServerCatchResult.Fail)
		{
			RestoreMonsterTransform();
		}
		ApplyIceEffect(isOn: false);
		context.hitStateDuration = m_timer;
		base.OnExit(out ctx);
	}

	private void RestoreMonsterTransform()
	{
		Transform monsterTransform = context.monsterTransform;
		if ((bool)monsterTransform)
		{
			monsterTransform.gameObject.SetActive(value: true);
			monsterTransform.localScale = context.startScale;
		}
	}

	private void UpdateShrinkAnimation(float deltaTime)
	{
		Transform monsterTransform = context.monsterTransform;
		if (!monsterTransform)
		{
			IsPerformComplete = true;
			return;
		}
		m_timer += deltaTime;
		if (!m_durationEffectPlayed && m_timer >= context.m_Args.HitToEffectDelay)
		{
			m_durationEffectPlayed = true;
			PlayDurationEffect();
		}
		if (!m_burstEffectPlayed && m_timer >= context.m_Args.HitToBurstDelay)
		{
			m_burstEffectPlayed = true;
			PlayBurstEffect();
		}
		if (!m_cardEffectPlayed && m_timer >= context.m_Args.HitToCardDelay)
		{
			m_cardEffectPlayed = true;
			PlayCardEffect();
		}
		if (m_timer >= context.m_Args.HitDuration)
		{
			IsPerformComplete = true;
			return;
		}
		float num = m_timer / m_shrinkTimer;
		if (num < 1f)
		{
			float t = context.m_Args.ScaleDownCurve.Evaluate(num);
			monsterTransform.position = Vector3.LerpUnclamped(context.hitPoint + new Vector3(0f, context.m_Args.ShrinkOffsetY, 0f), context.startPosition, t);
			monsterTransform.localScale = Vector3.LerpUnclamped(Vector3.zero, context.startScale, t);
		}
		else
		{
			monsterTransform.gameObject.SetActive(value: false);
		}
	}

	private void PlayHitEffect()
	{
		string text = LoadEffect(context.ballType, EPetCatchEffect.Hit);
		if (text != null)
		{
			context.PlayEffect(text, EPetCatchEffect.Hit, GetSoundEvent(context.ballType, EPetCatchEffect.Hit));
		}
	}

	private void PlayDurationEffect()
	{
		string text = LoadEffect(context.ballType, EPetCatchEffect.Duration);
		if (text != null)
		{
			context.PlayEffect(text, EPetCatchEffect.Duration, GetSoundEvent(context.ballType, EPetCatchEffect.Duration));
		}
	}

	private void UnloadEffects()
	{
		UnloadEffect(context.effectHit);
		context.effectHit = EffectPool.EffectHandleRef.s_null;
	}
}
