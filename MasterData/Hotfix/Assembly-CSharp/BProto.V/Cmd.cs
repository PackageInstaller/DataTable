using Google.Protobuf.Reflection;

namespace BProto.V;

public enum Cmd
{
	[OriginalName("GATE_CS_LOGIN")]
	GateCsLogin = 0,
	[OriginalName("GATE_SC_LOGIN")]
	GateScLogin = 1,
	[OriginalName("GATE_SC_KICK")]
	GateScKick = 2,
	[OriginalName("GATE_CS_RELINK_PLAYER")]
	GateCsRelinkPlayer = 4,
	[OriginalName("GATE_SC_RELINK_PLAYER")]
	GateScRelinkPlayer = 5,
	[OriginalName("GATE_SC_TASK_COND_UPDATE")]
	GateScTaskCondUpdate = 10,
	[OriginalName("GATE_SC_NOTIFICATION")]
	GateScNotification = 22,
	[OriginalName("GATE_CS_MODIFY_ANTIADDI")]
	GateCsModifyAntiaddi = 85,
	[OriginalName("GATE_SC_NOTIFY_ANTIADDI")]
	GateScNotifyAntiaddi = 86,
	[OriginalName("BATTLE_CS_LOGIN")]
	BattleCsLogin = 220,
	[OriginalName("BATTLE_SC_LOGIN")]
	BattleScLogin = 221,
	[OriginalName("BATTLE_CS_READYTOSTART")]
	BattleCsReadytostart = 223,
	[OriginalName("BATTLE_SC_SYNCSTART")]
	BattleScSyncstart = 224,
	[OriginalName("BATTLE_CS_ACTIONS")]
	BattleCsActions = 225,
	[OriginalName("BATTLE_SC_PACKEDFRAME")]
	BattleScPackedframe = 226,
	[OriginalName("MAX")]
	Max = 1000
}
