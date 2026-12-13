using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum BattleAssistTargetType
{
	[OriginalName("BattleAssistTargetType_Unknow")]
	BattleAssistTargetType_Unknow,
	[OriginalName("BattleAssistTargetType_Side")]
	BattleAssistTargetType_Side,
	[OriginalName("BattleAssistTargetType_Enemy")]
	BattleAssistTargetType_Enemy,
	[OriginalName("BattleAssistTargetType_Both")]
	BattleAssistTargetType_Both
}
