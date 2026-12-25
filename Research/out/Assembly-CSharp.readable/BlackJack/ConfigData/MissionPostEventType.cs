using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum MissionPostEventType
{
	[OriginalName("MissionPostEventType_None")]
	MissionPostEventType_None = 0,
	[OriginalName("MissionPostEventType_PushMission")]
	MissionPostEventType_PushMission = 1,
	[OriginalName("MissionPostEventType_NoviceAddScore")]
	MissionPostEventType_NoviceAddScore = 2,
	[OriginalName("MissionPostEventType_MoziAddScore")]
	MissionPostEventType_MoziAddScore = 3,
	[OriginalName("MissionPostEventType_BackFlowAddScore")]
	MissionPostEventType_BackFlowAddScore = 4,
	[OriginalName("MissionPostEventType_BattlePassAddExp")]
	MissionPostEventType_BattlePassAddExp = 5,
	[OriginalName("MissionPostEventType_FestiveValueAddValue")]
	MissionPostEventType_FestiveValueAddValue = 6,
	[OriginalName("MissionPostEventType_AddActivityActiveValue")]
	MissionPostEventType_AddActivityActiveValue = 8,
	[OriginalName("MissionPostEventType_NoviceLevelAddScore")]
	MissionPostEventType_NoviceLevelAddScore = 7,
	[OriginalName("MissionPostEventType_DailyMissionAddScore")]
	MissionPostEventType_DailyMissionAddScore = 9
}
