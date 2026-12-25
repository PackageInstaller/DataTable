using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum SouShenBattlePlayerCardActionType
{
	[OriginalName("SouShenBattlePlayerCardActionType_None")]
	SouShenBattlePlayerCardActionType_None,
	[OriginalName("SouShenBattlePlayerCardActionType_BattleWin")]
	SouShenBattlePlayerCardActionType_BattleWin,
	[OriginalName("SouShenBattlePlayerCardActionType_PlayCard")]
	SouShenBattlePlayerCardActionType_PlayCard,
	[OriginalName("SouShenBattlePlayerCardActionType_CastMonsterRefinerSpell")]
	SouShenBattlePlayerCardActionType_CastMonsterRefinerSpell,
	[OriginalName("SouShenBattlePlayerCardActionType_EndTurn")]
	SouShenBattlePlayerCardActionType_EndTurn,
	[OriginalName("SouShenBattlePlayerCardActionType_PlayCardEnd")]
	SouShenBattlePlayerCardActionType_PlayCardEnd
}
