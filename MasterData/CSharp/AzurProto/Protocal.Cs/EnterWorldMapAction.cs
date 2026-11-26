using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum EnterWorldMapAction
{
	[ProtoEnum(Name = "EWMA_INVALID")]
	EwmaInvalid,
	[ProtoEnum(Name = "EWMA_LEAVE_AREA_LINE")]
	EwmaLeaveAreaLine
}
