using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum PositveMoveType
{
	[OriginalName("PositveMoveType_None")]
	PositveMoveType_None,
	[OriginalName("PositveMoveType_TeleportToFar")]
	PositveMoveType_TeleportToFar,
	[OriginalName("PositveMoveType_MoveToFar")]
	PositveMoveType_MoveToFar,
	[OriginalName("PositveMoveType_TeleportToRandomFriendInRange")]
	PositveMoveType_TeleportToRandomFriendInRange,
	[OriginalName("PositveMoveType_TeleportToSelectGrid")]
	PositveMoveType_TeleportToSelectGrid,
	[OriginalName("PositveMoveType_ReversePush")]
	PositveMoveType_ReversePush,
	[OriginalName("PositveMoveType_TeleportToFarWithSelect")]
	PositveMoveType_TeleportToFarWithSelect
}
