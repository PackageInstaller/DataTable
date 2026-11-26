using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum ActivityTaskState
{
	[ProtoEnum(Name = "KDT_NONE")]
	KdtNone,
	[ProtoEnum(Name = "KDT_GUIDE")]
	KdtGuide,
	[ProtoEnum(Name = "KDT_END")]
	KdtEnd
}
