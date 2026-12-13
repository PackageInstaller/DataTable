using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum FinishTaskType
{
	[OriginalName("FinishTaskType_Unknow")]
	FinishTaskType_Unknow,
	[OriginalName("FinishTaskType_Delegate")]
	FinishTaskType_Delegate,
	[OriginalName("FinishTaskType_BigMapRandomEvent")]
	FinishTaskType_BigMapRandomEvent,
	[OriginalName("FinishTaskType_Daily")]
	FinishTaskType_Daily,
	[OriginalName("FinishTaskType_Secret")]
	FinishTaskType_Secret,
	[OriginalName("FinishTaskType_GuildMission")]
	FinishTaskType_GuildMission,
	[OriginalName("FinishTaskType_GuildExpedition")]
	FinishTaskType_GuildExpedition,
	[OriginalName("FinishTaskType_TearlessGate")]
	FinishTaskType_TearlessGate,
	[OriginalName("FinishTaskType_TearlessGateWeekly")]
	FinishTaskType_TearlessGateWeekly,
	[OriginalName("FinishTaskType_SBSectReputationSeason")]
	FinishTaskType_SBSectReputationSeason,
	[OriginalName("FinishTaskType_SBSectReputationWeekly")]
	FinishTaskType_SBSectReputationWeekly,
	[OriginalName("FinishTaskType_SouShen")]
	FinishTaskType_SouShen,
	[OriginalName("FinishTaskType_Xiyou")]
	FinishTaskType_Xiyou,
	[OriginalName("FinishTaskType_Fengshen")]
	FinishTaskType_Fengshen,
	[OriginalName("FinishTaskType_HotSpring")]
	FinishTaskType_HotSpring,
	[OriginalName("FinishTaskType_RelicBattle")]
	FinishTaskType_RelicBattle
}
