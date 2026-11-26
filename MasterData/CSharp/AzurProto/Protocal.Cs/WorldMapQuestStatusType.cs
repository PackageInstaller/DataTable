using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum WorldMapQuestStatusType
{
	[ProtoEnum(Name = "WMQST_NONE")]
	WmqstNone,
	[ProtoEnum(Name = "WMQST_START")]
	WmqstStart,
	[ProtoEnum(Name = "WMQST_FINISH")]
	WmqstFinish
}
