using Google.Protobuf.Reflection;

namespace ProtoDsamsg;

public enum MSG_ID
{
	[OriginalName("MSG_None")]
	MsgNone,
	[OriginalName("MSG_BtsLogin")]
	MsgBtsLogin,
	[OriginalName("MSG_BtsHeart")]
	MsgBtsHeart,
	[OriginalName("MSG_BtsForbidCreateRoom")]
	MsgBtsForbidCreateRoom,
	[OriginalName("MSG_BtsQuitDs")]
	MsgBtsQuitDs,
	[OriginalName("MSG_BtsDestroyRoom")]
	MsgBtsDestroyRoom,
	[OriginalName("MSG_StbCreateRoom")]
	MsgStbCreateRoom,
	[OriginalName("MSG_BtsCreateRoom")]
	MsgBtsCreateRoom,
	[OriginalName("MSG_StbJoinRoom")]
	MsgStbJoinRoom,
	[OriginalName("MSG_BtsJoinRoom")]
	MsgBtsJoinRoom,
	[OriginalName("MSG_BtsLeaveRoom")]
	MsgBtsLeaveRoom,
	[OriginalName("MSG_StbKickPlayer")]
	MsgStbKickPlayer,
	[OriginalName("MSG_StbCreateRoomExtra")]
	MsgStbCreateRoomExtra
}
