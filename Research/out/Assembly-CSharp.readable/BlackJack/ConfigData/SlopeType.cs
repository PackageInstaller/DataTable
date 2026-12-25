using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum SlopeType
{
	[OriginalName("SlopeType_None")]
	SlopeType_None,
	[OriginalName("SlopeType_One")]
	SlopeType_One,
	[OriginalName("SlopeType_Two_0")]
	SlopeType_Two_0,
	[OriginalName("SlopeType_Two_1")]
	SlopeType_Two_1,
	[OriginalName("SlopeType_Three_0")]
	SlopeType_Three_0,
	[OriginalName("SlopeType_Three_1")]
	SlopeType_Three_1,
	[OriginalName("SlopeType_Three_2")]
	SlopeType_Three_2
}
