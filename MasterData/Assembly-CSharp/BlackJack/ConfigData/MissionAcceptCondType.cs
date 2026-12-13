using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum MissionAcceptCondType
{
	[OriginalName("MissionAcceptCondType_None")]
	MissionAcceptCondType_None,
	[OriginalName("MissionAcceptCondType_PlayerLevel")]
	MissionAcceptCondType_PlayerLevel,
	[OriginalName("MissionAcceptCondType_PreMission")]
	MissionAcceptCondType_PreMission,
	[OriginalName("MissionAcceptCondType_TimePeriod")]
	MissionAcceptCondType_TimePeriod,
	[OriginalName("MissionAcceptCondType_GameFunctionOpen")]
	MissionAcceptCondType_GameFunctionOpen,
	[OriginalName("MissionAcceptCondType_MonthCardValid")]
	MissionAcceptCondType_MonthCardValid,
	[OriginalName("MissionAcceptCondType_ArenaSeason")]
	MissionAcceptCondType_ArenaSeason,
	[OriginalName("MissionAcceptCondType_BackFlowEnabled")]
	MissionAcceptCondType_BackFlowEnabled,
	[OriginalName("MissionAcceptCondType_HasSkin")]
	MissionAcceptCondType_HasSkin,
	[OriginalName("MissionAcceptCondType_ActivityInTime")]
	MissionAcceptCondType_ActivityInTime
}
