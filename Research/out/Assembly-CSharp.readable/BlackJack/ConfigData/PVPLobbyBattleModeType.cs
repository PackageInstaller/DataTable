using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum PVPLobbyBattleModeType
{
	[OriginalName("PVPLobbyBattleModeType_Unknow")]
	PVPLobbyBattleModeType_Unknow,
	[OriginalName("PVPLobbyBattleModeType_PVPNormal")]
	PVPLobbyBattleModeType_PVPNormal,
	[OriginalName("PVPLobbyBattleModeType_PVPBanPic")]
	PVPLobbyBattleModeType_PVPBanPic,
	[OriginalName("PVPLobbyBattleModeType_PVPPlus")]
	PVPLobbyBattleModeType_PVPPlus
}
