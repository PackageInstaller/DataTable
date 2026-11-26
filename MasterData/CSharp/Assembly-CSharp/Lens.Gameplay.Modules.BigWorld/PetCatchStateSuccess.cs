namespace Lens.Gameplay.Modules.BigWorld;

public class PetCatchStateSuccess : PetCatchPerformanceStateBase
{
	private float m_Elapsed;

	private bool m_hudEnd;

	private bool m_notifyEnd;

	private bool m_fade;

	private float m_cardTimer;

	private float m_burstTimer;

	protected override EPetCatchPerformState StateType => EPetCatchPerformState.Success;

	private bool IsPerformComplete { get; set; }

	public override void OnEnter(PetCatchStateContext ctx)
	{
		base.OnEnter(ctx);
		IsPerformComplete = false;
		ctx.state = EPetCatchPerformState.Success;
		if (ctx.hitStateDuration < ctx.m_Args.HitToCardDelay)
		{
			m_cardTimer = ctx.m_Args.HitToCardDelay - ctx.hitStateDuration;
		}
		if (ctx.hitStateDuration < ctx.m_Args.HitToBurstDelay)
		{
			m_burstTimer = ctx.m_Args.HitToBurstDelay - ctx.hitStateDuration;
		}
		m_hudEnd = false;
		m_notifyEnd = false;
		m_fade = false;
		m_Elapsed = 0f;
		ApplyIceEffect(isOn: false);
	}

	public override void OnExit(out PetCatchStateContext ctx)
	{
		UnloadEffects();
		m_hudEnd = false;
		m_notifyEnd = false;
		m_fade = false;
		m_cardTimer = 0f;
		m_Elapsed = 0f;
		IsPerformComplete = false;
		ApplyIceEffect(isOn: false);
		base.OnExit(out ctx);
	}

	public override void Update(float deltaTime)
	{
		if (!IsPerformComplete)
		{
			UpdateAnimation(deltaTime);
		}
	}

	private void UpdateAnimation(float deltaTime)
	{
		if (!context.monsterTransform)
		{
			IsPerformComplete = true;
			context.state = EPetCatchPerformState.End;
			return;
		}
		m_Elapsed += deltaTime;
		float num = m_Elapsed - context.hudDuration;
		if (!m_hudEnd && num > 0f)
		{
			m_hudEnd = true;
			PlaySuccessEffect();
			UnloadEffect(context.effectCard);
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
		float num2 = num - context.m_Args.SuccessNotifyDelay;
		if (!m_notifyEnd && num2 > 0f)
		{
			m_notifyEnd = true;
			context.state = EPetCatchPerformState.SuccessNotify;
		}
		float num3 = num - context.m_Args.SuccessFadeDelay;
		if (!m_fade && num3 > 0f)
		{
			m_fade = true;
			PlayFadeEffect();
		}
		if (m_hudEnd && num >= context.m_Args.SuccessDuration)
		{
			IsPerformComplete = true;
			context.state = EPetCatchPerformState.End;
		}
	}

	private void PlaySuccessEffect()
	{
		string text = LoadEffect(context.ballType, EPetCatchEffect.Success);
		if (text != null)
		{
			context.PlayEffect(text, EPetCatchEffect.Success);
		}
	}

	private void PlayFadeEffect()
	{
		string text = LoadEffect(context.ballType, EPetCatchEffect.SuccessFade);
		if (text != null)
		{
			context.PlayEffect(text, EPetCatchEffect.SuccessFade);
		}
	}

	private void UnloadEffects()
	{
		UnloadEffect(context.effectDuration);
		UnloadEffect(context.effectCard);
		UnloadEffect(context.effectSuccess);
		UnloadEffect(context.effectSuccessFade);
		UnloadEffect(context.effectBurst);
		context.effectDuration = EffectPool.EffectHandleRef.s_null;
		context.effectCard = EffectPool.EffectHandleRef.s_null;
		context.effectSuccess = EffectPool.EffectHandleRef.s_null;
		context.effectSuccessFade = EffectPool.EffectHandleRef.s_null;
		context.effectBurst = EffectPool.EffectHandleRef.s_null;
	}
}
