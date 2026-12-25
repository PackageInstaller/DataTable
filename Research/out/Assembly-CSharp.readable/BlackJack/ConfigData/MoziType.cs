using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum MoziType
{
	[OriginalName("MoziType_Unknow")]
	MoziType_Unknow,
	[OriginalName("MoziType_Spider")]
	MoziType_Spider,
	[OriginalName("MoziType_Shitiechong")]
	MoziType_Shitiechong,
	[OriginalName("MoziType_TianJingSha")]
	MoziType_TianJingSha,
	[OriginalName("MoziType_YunNi")]
	MoziType_YunNi
}
