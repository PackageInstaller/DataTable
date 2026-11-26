namespace Lens.Gameplay.Modules.BigWorld;

public sealed class KiboCatchAimAssistRuntimeConfig
{
	public int adsorbMode;

	public readonly KiboCatchAimAssistMode1Config mode1 = new KiboCatchAimAssistMode1Config();

	public readonly KiboCatchAimAssistMode2Config mode2 = new KiboCatchAimAssistMode2Config();

	public void ApplyPreset(KiboCatchAimAssistPreset preset)
	{
		if (preset != null)
		{
			CopyMode1(preset.mode1, mode1);
			CopyMode2(preset.mode2, mode2);
			adsorbMode = (int)preset.adsorbMode;
		}
	}

	public void Disable()
	{
		adsorbMode = 0;
	}

	private static void CopyMode1(KiboCatchAimAssistMode1Config source, KiboCatchAimAssistMode1Config target)
	{
		if (source != null)
		{
			target.captureRadiusPx = source.captureRadiusPx;
			target.enterClosingPx = source.enterClosingPx;
			target.enterDecay = source.enterDecay;
			target.enterDuration = source.enterDuration;
			target.minInput = source.minInput;
			target.exitBudget = source.exitBudget;
			target.exitArmDelay = source.exitArmDelay;
			target.exitDecay = source.exitDecay;
			target.releaseHysteresis = source.releaseHysteresis;
			target.reentryCooldown = source.reentryCooldown;
			target.switchDirectionDot = source.switchDirectionDot;
			target.switchMinDistanceWeight = source.switchMinDistanceWeight;
			target.switchThresholdRatio = source.switchThresholdRatio;
			target.followDamp = source.followDamp;
		}
	}

	private static void CopyMode2(KiboCatchAimAssistMode2Config source, KiboCatchAimAssistMode2Config target)
	{
		if (source != null)
		{
			target.outerRadiusPx = source.outerRadiusPx;
			target.strongRadiusPx = source.strongRadiusPx;
			target.hitRadiusPx = source.hitRadiusPx;
			target.weakStrength = source.weakStrength;
			target.strongStrength = source.strongStrength;
			target.hitFalloffPower = source.hitFalloffPower;
		}
	}
}
