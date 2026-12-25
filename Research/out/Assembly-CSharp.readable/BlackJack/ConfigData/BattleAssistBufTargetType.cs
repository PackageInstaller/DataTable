using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum BattleAssistBufTargetType
{
	[OriginalName("BattleAssistBufTargetType_PlayerAndNPC")]
	BattleAssistBufTargetType_PlayerAndNPC,
	[OriginalName("BattleAssistBufTargetType_OnlyPlayer")]
	BattleAssistBufTargetType_OnlyPlayer,
	[OriginalName("BattleAssistBufTargetType_OnlyFaBao")]
	BattleAssistBufTargetType_OnlyFaBao
}
