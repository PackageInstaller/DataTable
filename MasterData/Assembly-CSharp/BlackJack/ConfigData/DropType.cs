using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum DropType
{
	[OriginalName("DropType_Unknow")]
	DropType_Unknow,
	[OriginalName("DropType_Normal")]
	DropType_Normal,
	[OriginalName("DropType_ItemGroup")]
	DropType_ItemGroup
}
