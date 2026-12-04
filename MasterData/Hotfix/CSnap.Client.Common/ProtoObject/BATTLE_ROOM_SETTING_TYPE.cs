using Google.Protobuf.Reflection;

namespace ProtoObject;

public enum BATTLE_ROOM_SETTING_TYPE
{
	[OriginalName("ROOM_ID_HIDDEN")]
	RoomIdHidden,
	[OriginalName("ROOM_VISIBLE")]
	RoomVisible,
	[OriginalName("ROOM_CUT_IN")]
	RoomCutIn,
	[OriginalName("ROOM_BATTLING_VISIBLE")]
	RoomBattlingVisible,
	[OriginalName("ROOM_FRIEND_VISIBLE")]
	RoomFriendVisible,
	[OriginalName("ROOM_WATCH_FIGHT")]
	RoomWatchFight
}
