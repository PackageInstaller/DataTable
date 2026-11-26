using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum PlayableStatusType
{
	[ProtoEnum(Name = "PST_NONE")]
	PstNone,
	[ProtoEnum(Name = "PST_START")]
	PstStart,
	[ProtoEnum(Name = "PST_COMPLETE")]
	PstComplete,
	[ProtoEnum(Name = "PST_FINISH")]
	PstFinish
}
