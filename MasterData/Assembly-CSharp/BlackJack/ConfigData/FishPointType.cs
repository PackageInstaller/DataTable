using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum FishPointType
{
	[OriginalName("FishPointType_Invalid")]
	FishPointType_Invalid,
	[OriginalName("FishPointType_Normal")]
	FishPointType_Normal,
	[OriginalName("FishPointType_Senior")]
	FishPointType_Senior,
	[OriginalName("FishPointType_Fast")]
	FishPointType_Fast,
	[OriginalName("FishPointType_Special")]
	FishPointType_Special
}
