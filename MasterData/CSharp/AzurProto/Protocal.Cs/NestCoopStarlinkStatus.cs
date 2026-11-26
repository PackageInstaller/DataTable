using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum NestCoopStarlinkStatus
{
	[ProtoEnum(Name = "NCSLS_NONE")]
	NcslsNone,
	[ProtoEnum(Name = "NCSLS_SUCC")]
	NcslsSucc,
	[ProtoEnum(Name = "NCSLS_FAIL")]
	NcslsFail,
	[ProtoEnum(Name = "NCSLS_ABORT")]
	NcslsAbort
}
