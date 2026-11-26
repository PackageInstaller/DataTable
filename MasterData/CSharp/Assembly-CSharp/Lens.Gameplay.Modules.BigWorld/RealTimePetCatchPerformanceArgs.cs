using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class RealTimePetCatchPerformanceArgs
{
	public AnimationCurve ScaleUpCurve { get; }

	public AnimationCurve ScaleDownCurve { get; }

	public float ShrinkOffsetY { get; }

	public float HudOffsetY { get; }

	public float HitEffectOffsetY { get; }

	public float DurationEffectOffsetY { get; }

	public float CardEffectOffsetY { get; }

	public float SuccessEffectOffsetY { get; }

	public float SuccessFadeEffectOffsetY { get; }

	public float FailEffectOffsetY { get; }

	public float HitDuration { get; }

	public float SuccessDuration { get; }

	public float FailDuration { get; }

	public float HitToEffectDelay { get; }

	public float HitToBurstDelay { get; }

	public float HitToCardDelay { get; }

	public float SuccessFadeDelay { get; }

	public float SuccessNotifyDelay { get; }

	public float ClientDefaultFailDelay { get; }

	public CloverAnimFixedConfig CloverAnimConfig { get; }

	public RealTimePetCatchPerformanceArgs(PetCatchConfig rawConfig)
	{
		ScaleUpCurve = rawConfig.ScaleUpCurve;
		ScaleDownCurve = rawConfig.ScaleDownCurve;
		HudOffsetY = rawConfig.HudOffsetY;
		ShrinkOffsetY = rawConfig.ShrinkOffsetY;
		HitEffectOffsetY = rawConfig.HitEffectOffsetY;
		DurationEffectOffsetY = rawConfig.DurationEffectOffsetY;
		CardEffectOffsetY = rawConfig.CardEffectOffsetY;
		SuccessEffectOffsetY = rawConfig.SuccessEffectOffsetY;
		SuccessFadeEffectOffsetY = rawConfig.SuccessFadeEffectOffsetY;
		FailEffectOffsetY = rawConfig.FailEffectOffsetY;
		HitDuration = rawConfig.hitDuration;
		SuccessDuration = rawConfig.successDuration;
		FailDuration = rawConfig.failDuration;
		HitToEffectDelay = rawConfig.hitToEffectDelay;
		HitToBurstDelay = rawConfig.hitToBurstDelay;
		HitToCardDelay = rawConfig.hitToCardDelay;
		SuccessFadeDelay = rawConfig.successFadeDelay;
		SuccessNotifyDelay = rawConfig.successNotifyDelay;
		ClientDefaultFailDelay = rawConfig.clientDefaultFailDelay;
		CloverAnimConfig = new CloverAnimFixedConfig
		{
			initDelay = rawConfig.initDelay,
			rotationDelay = rawConfig.rotationDelay,
			leavesAnimDelay = rawConfig.leavesAnimDelay,
			parDelay = rawConfig.parDelay,
			hudSuccessDuration = rawConfig.hudSuccessDuration,
			hudFailedDuration = rawConfig.hudFailedDuration,
			feedbackSuccessDuration = rawConfig.feedbackSuccessDuration,
			feedbackFailedDuration = rawConfig.feedbackFailedDuration,
			animEndDelaySuccess = rawConfig.animEndDelaySuccess,
			animEndDelayFail = rawConfig.animEndDelayFail,
			firstCatchDelay = rawConfig.firstCatchDelay
		};
	}
}
