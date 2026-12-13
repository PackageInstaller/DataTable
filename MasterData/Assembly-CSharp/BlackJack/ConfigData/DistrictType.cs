using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum DistrictType
{
	[OriginalName("DistrictType_None")]
	DistrictType_None = 0,
	[OriginalName("DistrictType_OldRegion")]
	DistrictType_OldRegion = 8,
	[OriginalName("DistrictType_Plain")]
	DistrictType_Plain = 1,
	[OriginalName("DistrictType_Border")]
	DistrictType_Border = 2,
	[OriginalName("DistrictType_Water")]
	DistrictType_Water = 3,
	[OriginalName("DistrictType_Desert")]
	DistrictType_Desert = 4,
	[OriginalName("DistrictType_Forest")]
	DistrictType_Forest = 5,
	[OriginalName("DistrictType_Secret")]
	DistrictType_Secret = 6,
	[OriginalName("DistrictType_Snow")]
	DistrictType_Snow = 7,
	[OriginalName("DistrictType_Wild")]
	DistrictType_Wild = 9,
	[OriginalName("DistrictType_Cave")]
	DistrictType_Cave = 10
}
