using cfg.common;

namespace CustomGamePlay;

public struct AbilityPhaseCfg
{
	public EAbilityDeActiveType SkillDeActiveType;

	public float SkillLogicTime;

	public float AcceptPreInputTimeReverse;

	public float OverrideCdTime;

	public EAbilityPhaseInputType InputType;

	public float MaxDurationTime;

	public int ConsumeUsage;

	public EAbilityCdFreezeMode CdFreezeMode;

	public float FixedFreezeCdTime;

	public void Init(AbilityPhaseConfig config)
	{
		SkillLogicTime = (float)config.SkillLogicTime * 0.001f;
		AcceptPreInputTimeReverse = SkillLogicTime - (float)config.AcceptPreInputTime * 0.001f;
		OverrideCdTime = (float)config.OverrideCdTime * 0.001f;
		InputType = (EAbilityPhaseInputType)config.InputType;
		ConsumeUsage = config.ConsumeUsageCount;
		EAbilityPhaseInputType inputType = InputType;
		if (((uint)(inputType - 1) <= 1u || (uint)(inputType - 4) <= 1u) ? true : false)
		{
			MaxDurationTime = ((config.InputTypeParamA.Count > 0) ? ((float)config.InputTypeParamA[0] * 0.001f) : 10f);
		}
		CdFreezeMode = (EAbilityCdFreezeMode)config.CdFreezeMode.GetByIndex(0);
		FixedFreezeCdTime = (float)config.CdFreezeMode.GetByIndex(1) * 0.001f;
	}
}
