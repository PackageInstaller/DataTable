using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum FishMoveType
{
	[OriginalName("FishMoveType_Invalid")]
	FishMoveType_Invalid = 0,
	[OriginalName("FishMoveType_Accelerate")]
	FishMoveType_Accelerate = 1,
	[OriginalName("FishMoveType_Wander")]
	FishMoveType_Wander = 3
}
