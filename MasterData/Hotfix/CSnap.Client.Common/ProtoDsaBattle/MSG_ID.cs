using Google.Protobuf.Reflection;

namespace ProtoDsaBattle;

public enum MSG_ID
{
	[OriginalName("MSG_BattleNone")]
	MsgBattleNone = 0,
	[OriginalName("MSG_BattleStbJoinRoom")]
	MsgBattleStbJoinRoom = 100,
	[OriginalName("MSG_BattleBtsSettlementData")]
	MsgBattleBtsSettlementData = 101,
	[OriginalName("MSG_BattleBtsThinkingDataAnalysis")]
	MsgBattleBtsThinkingDataAnalysis = 102,
	[OriginalName("MSG_BattleBtsPlayerTerminateSettlement")]
	MsgBattleBtsPlayerTerminateSettlement = 103,
	[OriginalName("MSG_BattleBtsRoomEntryForbidden")]
	MsgBattleBtsRoomEntryForbidden = 104,
	[OriginalName("MSG_BattleStbLeaveRoom")]
	MsgBattleStbLeaveRoom = 105
}
