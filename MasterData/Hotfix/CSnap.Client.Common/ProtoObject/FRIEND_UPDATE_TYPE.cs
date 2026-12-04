using Google.Protobuf.Reflection;

namespace ProtoObject;

public enum FRIEND_UPDATE_TYPE
{
	[OriginalName("ADD")]
	Add,
	[OriginalName("DELETE")]
	Delete,
	[OriginalName("BLACK")]
	Black,
	[OriginalName("DELETE_BLACK")]
	DeleteBlack,
	[OriginalName("DELETE_PENDING_APPLICATION")]
	DeletePendingApplication
}
