using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum CharacterAchievementType
{
	[OriginalName("CharacterAchievementType_None")]
	CharacterAchievementType_None,
	[OriginalName("CharacterAchievementType_Footprint")]
	CharacterAchievementType_Footprint,
	[OriginalName("CharacterAchievementType_DivineWeapon")]
	CharacterAchievementType_DivineWeapon,
	[OriginalName("CharacterAchievementType_Home")]
	CharacterAchievementType_Home
}
