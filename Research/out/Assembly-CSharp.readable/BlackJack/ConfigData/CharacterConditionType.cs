using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum CharacterConditionType
{
	[OriginalName("CharacterConditionType_None")]
	CharacterConditionType_None,
	[OriginalName("CharacterConditionType_Level")]
	CharacterConditionType_Level,
	[OriginalName("CharacterConditionType_BattlePower")]
	CharacterConditionType_BattlePower,
	[OriginalName("CharacterConditionType_InnerPower")]
	CharacterConditionType_InnerPower,
	[OriginalName("CharacterConditionType_Weapon")]
	CharacterConditionType_Weapon,
	[OriginalName("CharacterConditionType_HaveArcaneSkill")]
	CharacterConditionType_HaveArcaneSkill,
	[OriginalName("CharacterConditionType_NonArcaneSkillLevelMax")]
	CharacterConditionType_NonArcaneSkillLevelMax,
	[OriginalName("CharacterConditionType_InnerForcePoint")]
	CharacterConditionType_InnerForcePoint,
	[OriginalName("CharacterConditionType_HaveDivineWeapon")]
	CharacterConditionType_HaveDivineWeapon,
	[OriginalName("CharacterConditionType_DivineWeaponSkillLevel")]
	CharacterConditionType_DivineWeaponSkillLevel,
	[OriginalName("CharacterConditionType_BigStarStepTotalLevel")]
	CharacterConditionType_BigStarStepTotalLevel,
	[OriginalName("CharacterConditionType_LevelMax")]
	CharacterConditionType_LevelMax
}
