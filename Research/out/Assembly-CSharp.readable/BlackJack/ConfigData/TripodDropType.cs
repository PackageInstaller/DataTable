using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum TripodDropType
{
	[OriginalName("TripodDropType_Normal")]
	TripodDropType_Normal,
	[OriginalName("TripodDropType_Better")]
	TripodDropType_Better,
	[OriginalName("TripodDropType_Best")]
	TripodDropType_Best
}
