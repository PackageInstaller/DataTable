using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum CharacterSocketType
{
	[OriginalName("CharacterSocketType_None")]
	CharacterSocketType_None,
	[OriginalName("CharacterSocketType_Head")]
	CharacterSocketType_Head,
	[OriginalName("CharacterSocketType_Chest")]
	CharacterSocketType_Chest,
	[OriginalName("CharacterSocketType_Foot")]
	CharacterSocketType_Foot,
	[OriginalName("CharacterSocketType_LeftHand")]
	CharacterSocketType_LeftHand,
	[OriginalName("CharacterSocketType_RightHand")]
	CharacterSocketType_RightHand,
	[OriginalName("CharacterSocketType_Special01")]
	CharacterSocketType_Special01,
	[OriginalName("CharacterSocketType_Special02")]
	CharacterSocketType_Special02,
	[OriginalName("CharacterSocketType_Special03")]
	CharacterSocketType_Special03,
	[OriginalName("CharacterSocketType_PrimaryWeapon01")]
	CharacterSocketType_PrimaryWeapon01,
	[OriginalName("CharacterSocketType_PrimaryWeapon02")]
	CharacterSocketType_PrimaryWeapon02,
	[OriginalName("CharacterSocketType_SecondaryWeapon01")]
	CharacterSocketType_SecondaryWeapon01,
	[OriginalName("CharacterSocketType_SecondaryWeapon02")]
	CharacterSocketType_SecondaryWeapon02,
	[OriginalName("CharacterSocketType_HudRoot")]
	CharacterSocketType_HudRoot,
	[OriginalName("CharacterSocketType_Special04")]
	CharacterSocketType_Special04
}
