using Google.Protobuf.Reflection;

namespace ProtoObject;

public enum LotteryTableType
{
	[OriginalName("LTT_None")]
	LttNone,
	[OriginalName("LTT_Normal")]
	LttNormal,
	[OriginalName("LTT_Reset")]
	LttReset,
	[OriginalName("LTT_Back")]
	LttBack
}
