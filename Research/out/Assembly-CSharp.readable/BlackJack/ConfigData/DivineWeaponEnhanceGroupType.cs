using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum DivineWeaponEnhanceGroupType
{
	[OriginalName("DivineWeaponEnhanceGroupType_Unknow")]
	DivineWeaponEnhanceGroupType_Unknow,
	[OriginalName("DivineWeaponEnhanceGroupType_Attack")]
	DivineWeaponEnhanceGroupType_Attack,
	[OriginalName("DivineWeaponEnhanceGroupType_Magic")]
	DivineWeaponEnhanceGroupType_Magic,
	[OriginalName("DivineWeaponEnhanceGroupType_Defense")]
	DivineWeaponEnhanceGroupType_Defense,
	[OriginalName("DivineWeaponEnhanceGroupType_HP")]
	DivineWeaponEnhanceGroupType_HP,
	[OriginalName("DivineWeaponEnhanceGroupType_Skill")]
	DivineWeaponEnhanceGroupType_Skill
}
