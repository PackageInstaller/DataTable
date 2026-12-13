using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum CharacterEquipType
{
	[OriginalName("CharacterEquipType_Cuirass")]
	CharacterEquipType_Cuirass,
	[OriginalName("CharacterEquipType_Helmet")]
	CharacterEquipType_Helmet,
	[OriginalName("CharacterEquipType_Hangings")]
	CharacterEquipType_Hangings,
	[OriginalName("CharacterEquipType_Utensil")]
	CharacterEquipType_Utensil
}
