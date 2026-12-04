using Google.Protobuf.Reflection;

namespace ProtoObject;

public enum UserOnlineState
{
	[OriginalName("OFFLINE")]
	Offline,
	[OriginalName("ONLINE")]
	Online,
	[OriginalName("MATCHING")]
	Matching,
	[OriginalName("In_Battle")]
	InBattle,
	[OriginalName("IN_TEAM")]
	InTeam,
	[OriginalName("IN_ROOM")]
	InRoom,
	[OriginalName("BATTLE_BAN_PICK")]
	BattleBanPick
}
