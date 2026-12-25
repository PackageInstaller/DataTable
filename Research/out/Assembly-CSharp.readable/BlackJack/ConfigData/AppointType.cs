using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum AppointType
{
	[OriginalName("AppointType_Unknow")]
	AppointType_Unknow,
	[OriginalName("AppointType_InnerPowerPoint")]
	AppointType_InnerPowerPoint,
	[OriginalName("AppointType_Weapon")]
	AppointType_Weapon,
	[OriginalName("AppointType_CharacterEquip1")]
	AppointType_CharacterEquip1,
	[OriginalName("AppointType_CharacterEquip2")]
	AppointType_CharacterEquip2,
	[OriginalName("AppointType_Soul")]
	AppointType_Soul,
	[OriginalName("AppointType_Astrolabe")]
	AppointType_Astrolabe,
	[OriginalName("AppointType_Exp")]
	AppointType_Exp
}
