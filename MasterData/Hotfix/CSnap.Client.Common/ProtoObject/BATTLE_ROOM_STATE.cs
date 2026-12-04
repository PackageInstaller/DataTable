using Google.Protobuf.Reflection;

namespace ProtoObject;

public enum BATTLE_ROOM_STATE
{
	[OriginalName("CREATED")]
	Created,
	[OriginalName("WAITING_START")]
	WaitingStart,
	[OriginalName("FIGHTING")]
	Fighting,
	[OriginalName("SETTLEMENT")]
	Settlement,
	[OriginalName("BAN_PICK")]
	BanPick,
	[OriginalName("WAITING_ENTER_GAME")]
	WaitingEnterGame
}
