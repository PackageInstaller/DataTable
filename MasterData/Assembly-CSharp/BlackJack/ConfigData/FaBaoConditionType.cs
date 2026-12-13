using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum FaBaoConditionType
{
	[OriginalName("FaBaoConditionType_Unknow")]
	FaBaoConditionType_Unknow,
	[OriginalName("FaBaoConditionType_FaBaoLevel")]
	FaBaoConditionType_FaBaoLevel,
	[OriginalName("FaBaoConditionType_SoulPointSlotReachLevel")]
	FaBaoConditionType_SoulPointSlotReachLevel,
	[OriginalName("FaBaoConditionType_SoulSlotUnlock")]
	FaBaoConditionType_SoulSlotUnlock,
	[OriginalName("FaBaoConditionType_CliqueChallengeLevel")]
	FaBaoConditionType_CliqueChallengeLevel,
	[OriginalName("FaBaoConditionType_PlayerLevel")]
	FaBaoConditionType_PlayerLevel
}
