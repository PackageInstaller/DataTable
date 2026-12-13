using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum CampType
{
	[OriginalName("CampType_Unknow")]
	CampType_Unknow,
	[OriginalName("CampType_Normal")]
	CampType_Normal,
	[OriginalName("CampType_Activity")]
	CampType_Activity
}
