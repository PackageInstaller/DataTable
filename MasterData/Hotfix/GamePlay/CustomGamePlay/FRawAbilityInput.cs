namespace CustomGamePlay;

public struct FRawAbilityInput(bool inSkillBtnDown, bool inSkillBtnUp, bool inSkillBtnPress, bool inSkillCancelBtnDown)
{
	public bool SkillBtnDown = inSkillBtnDown;

	public bool SkillBtnUp = inSkillBtnUp;

	public bool SkillBtnPress = inSkillBtnPress;

	public bool SkillCancelBtnDown = inSkillCancelBtnDown;
}
