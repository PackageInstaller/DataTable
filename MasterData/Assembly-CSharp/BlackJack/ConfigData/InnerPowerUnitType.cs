using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum InnerPowerUnitType
{
	[OriginalName("InnerPowerUnitType_None")]
	InnerPowerUnitType_None,
	[OriginalName("InnerPowerUnitType_PropertyExt")]
	InnerPowerUnitType_PropertyExt,
	[OriginalName("InnerPowerUnitType_WeaponLevel")]
	InnerPowerUnitType_WeaponLevel,
	[OriginalName("InnerPowerUnitType_Buff")]
	InnerPowerUnitType_Buff,
	[OriginalName("InnerPowerUnitType_BattleAssist")]
	InnerPowerUnitType_BattleAssist
}
