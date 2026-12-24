namespace Cfg.Dialogue
{
	public enum ChoiceCondition
	{
		[OriginalName("ChoiceCondition_None")]
		None,
		[OriginalName("ChoiceCondition_BTN_STORY_GLOBAL")]
		BtnStoryGlobal,
		[OriginalName("ChoiceCondition_BTN_STATUS")]
		BtnStatus,
		[OriginalName("ChoiceCondition_BTN_RELATION_TEAM")]
		BtnRelationTeam,
		[OriginalName("ChoiceCondition_BTN_RELATION_CHARACTER")]
		BtnRelationCharacter,
		[OriginalName("ChoiceCondition_BTN_CHARACTER_IN_TEAM")]
		BtnCharacterInTeam
	}
}
