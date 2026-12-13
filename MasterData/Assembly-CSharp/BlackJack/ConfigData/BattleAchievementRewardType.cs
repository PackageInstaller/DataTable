using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum BattleAchievementRewardType
{
	[OriginalName("BattleAchievementRewardType_None")]
	BattleAchievementRewardType_None,
	[OriginalName("BattleAchievementRewardType_AddRelicBuf")]
	BattleAchievementRewardType_AddRelicBuf,
	[OriginalName("BattleAchievementRewardType_AddBattleAssist")]
	BattleAchievementRewardType_AddBattleAssist
}
