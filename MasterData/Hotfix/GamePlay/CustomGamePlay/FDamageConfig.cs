using cfg.common;

namespace CustomGamePlay;

public struct FDamageConfig
{
	public float BreakArmorValue;

	public float DamageCorrectCoeHighValue;

	public float LargeDistanceAttenuationValue;

	public float LowFinalDamageMultiplierValue;

	public FDamageConfig()
	{
		BreakArmorValue = 1.5f;
		DamageCorrectCoeHighValue = 2f;
		LargeDistanceAttenuationValue = 0.5f;
		LowFinalDamageMultiplierValue = 0.5f;
		BreakArmorValue = 1.5f;
		DamageCorrectCoeHighValue = 2f;
		LargeDistanceAttenuationValue = 0.5f;
		LowFinalDamageMultiplierValue = 0.5f;
	}

	public void InitFromDamageConst(DamageConst damageConst)
	{
		DamageCorrectCoeHighValue = damageConst.DamageCorrectCoeHighValue;
		BreakArmorValue = damageConst.BreakArmorValue;
		LargeDistanceAttenuationValue = damageConst.LargeDistanceAttenuationValue;
		LowFinalDamageMultiplierValue = damageConst.LowFinalDamageMultiplierValue;
	}
}
