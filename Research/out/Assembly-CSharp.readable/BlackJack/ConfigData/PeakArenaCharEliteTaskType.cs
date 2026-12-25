using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum PeakArenaCharEliteTaskType
{
	[OriginalName("PeakArenaCharEliteTaskType_Unknow")]
	PeakArenaCharEliteTaskType_Unknow,
	[OriginalName("PeakArenaCharEliteTaskType_BattleNum")]
	PeakArenaCharEliteTaskType_BattleNum,
	[OriginalName("PeakArenaCharEliteTaskType_BattleWinNum")]
	PeakArenaCharEliteTaskType_BattleWinNum,
	[OriginalName("PeakArenaCharEliteTaskType_TotalKillNum")]
	PeakArenaCharEliteTaskType_TotalKillNum,
	[OriginalName("PeakArenaCharEliteTaskType_TotalDefendNum")]
	PeakArenaCharEliteTaskType_TotalDefendNum,
	[OriginalName("PeakArenaCharEliteTaskType_TotalHealNum")]
	PeakArenaCharEliteTaskType_TotalHealNum
}
