using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum DelegateCondType
{
	[OriginalName("DelegateCondType_None")]
	DelegateCondType_None,
	[OriginalName("DelegateCondType_CharacterLevel")]
	DelegateCondType_CharacterLevel,
	[OriginalName("DelegateCondType_CharacterGender")]
	DelegateCondType_CharacterGender,
	[OriginalName("DelegateCondType_CharacterCareer")]
	DelegateCondType_CharacterCareer,
	[OriginalName("DelegateCondType_CharacterActorSign")]
	DelegateCondType_CharacterActorSign,
	[OriginalName("DelegateCondType_CharacterRarity")]
	DelegateCondType_CharacterRarity,
	[OriginalName("DelegateCondType_CharacterFight")]
	DelegateCondType_CharacterFight,
	[OriginalName("DelegateCondType_CharacterClique")]
	DelegateCondType_CharacterClique,
	[OriginalName("DelegateCondType_ParticularCharacter")]
	DelegateCondType_ParticularCharacter,
	[OriginalName("DelegateCondType_CharacterStar")]
	DelegateCondType_CharacterStar,
	[OriginalName("DelegateCondType_AssignCharacterLevel")]
	DelegateCondType_AssignCharacterLevel,
	[OriginalName("DelegateCondType_AssignCharacterFight")]
	DelegateCondType_AssignCharacterFight,
	[OriginalName("DelegateCondType_AssignCharacterStar")]
	DelegateCondType_AssignCharacterStar,
	[OriginalName("DelegateCondType_CharacterTotalFight")]
	DelegateCondType_CharacterTotalFight,
	[OriginalName("DelegateCondType_CharacterUseCount")]
	DelegateCondType_CharacterUseCount,
	[OriginalName("DelegateCondType_CharacterWeaponLevel")]
	DelegateCondType_CharacterWeaponLevel
}
