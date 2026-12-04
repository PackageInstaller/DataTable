namespace CustomGamePlay;

public class DefaultAbilityInputHandler : AbilityInputHandler
{
	public override EAbilityInputAction HandleInput(FRawAbilityInput inputInfo, FAbilityInputContext fAbilityInputContext)
	{
		if (inputInfo.SkillBtnDown)
		{
			return EAbilityInputAction.ReleaseSkill;
		}
		return EAbilityInputAction.None;
	}
}
