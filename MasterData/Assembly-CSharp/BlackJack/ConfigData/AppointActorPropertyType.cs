using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum AppointActorPropertyType
{
	[OriginalName("AppointActorPropertyType_Unknow")]
	AppointActorPropertyType_Unknow,
	[OriginalName("AppointActorPropertyType_Career")]
	AppointActorPropertyType_Career,
	[OriginalName("AppointActorPropertyType_Sign")]
	AppointActorPropertyType_Sign,
	[OriginalName("AppointActorPropertyType_Gender")]
	AppointActorPropertyType_Gender,
	[OriginalName("AppointActorPropertyType_InnerPowerType")]
	AppointActorPropertyType_InnerPowerType
}
