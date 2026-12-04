#define LOG_WARNING
using CSnap.Core;

namespace CustomGamePlay;

public class MultiPhaseAbilityInputHandler : AbilityInputHandler
{
	public override EAbilityInputAction HandleInput(FRawAbilityInput inputInfo, FAbilityInputContext fAbilityInputContext)
	{
		EAbilityInputAction result = EAbilityInputAction.None;
		IAbilityCore ability = fAbilityInputContext.Ability;
		if (ability == null)
		{
			Log.Warning("[Input] HandleInput | ability is null");
			return result;
		}
		switch (ability.GetAbilityInputType())
		{
		case EAbilityPhaseInputType.Ready:
			if (inputInfo.SkillBtnDown)
			{
				result = EAbilityInputAction.ReleaseSkill;
			}
			break;
		case EAbilityPhaseInputType.Prepare:
			if (inputInfo.SkillCancelBtnDown)
			{
				result = EAbilityInputAction.Cancel;
			}
			else if (inputInfo.SkillBtnUp)
			{
				result = EAbilityInputAction.ExitPrepare;
			}
			break;
		case EAbilityPhaseInputType.Charge:
			if (inputInfo.SkillCancelBtnDown)
			{
				result = EAbilityInputAction.Cancel;
			}
			else if (inputInfo.SkillBtnUp)
			{
				result = EAbilityInputAction.ExitPrepare;
			}
			break;
		case EAbilityPhaseInputType.ClickCancel:
			if (inputInfo.SkillBtnDown)
			{
				result = EAbilityInputAction.Cancel;
			}
			break;
		default:
			_ = 1000;
			break;
		}
		return result;
	}
}
