using System;

namespace CustomGamePlay;

[Serializable]
public struct FAIGaugeConfig
{
	public bool ShouldInvestigationWhenIdle = true;

	public float EnterCombatIncreaseGauge = 10f;

	public bool EnableGauge = true;

	public float ReadyGauge = 10f;

	public float CombatGauge = 20f;

	public float MinGauge = 0f;

	public float MaxGauge = 100f;

	public float IncreaseGaugeRate = 50f;

	public float FastIncreaseGaugeRate = 50f;

	public float DecreaseGaugeRate = 0f;

	public float LoseSenseMaintainGaugeDuration = 3f;

	public float EnterCombatGuardDistance = 999999f;

	public FAIGaugeConfig()
	{
	}
}
