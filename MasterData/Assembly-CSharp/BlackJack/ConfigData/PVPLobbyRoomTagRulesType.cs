using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum PVPLobbyRoomTagRulesType
{
	[OriginalName("PVPLobbyRoomTagRulesType_Unknow")]
	PVPLobbyRoomTagRulesType_Unknow,
	[OriginalName("PVPLobbyRoomTagRulesType_RoundNumMax")]
	PVPLobbyRoomTagRulesType_RoundNumMax,
	[OriginalName("PVPLobbyRoomTagRulesType_RoundTime")]
	PVPLobbyRoomTagRulesType_RoundTime,
	[OriginalName("PVPLobbyRoomTagRulesType_BackupTime")]
	PVPLobbyRoomTagRulesType_BackupTime,
	[OriginalName("PVPLobbyRoomTagRulesType_FormationCharNum")]
	PVPLobbyRoomTagRulesType_FormationCharNum,
	[OriginalName("PVPLobbyRoomTagRulesType_BattleMode")]
	PVPLobbyRoomTagRulesType_BattleMode,
	[OriginalName("PVPLobbyRoomTagRulesType_BanPoolOpen")]
	PVPLobbyRoomTagRulesType_BanPoolOpen
}
