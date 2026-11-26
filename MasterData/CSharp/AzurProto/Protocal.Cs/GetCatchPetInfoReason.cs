using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum GetCatchPetInfoReason
{
	[ProtoEnum(Name = "GCPIR_SCAN")]
	GcpirScan = 1,
	[ProtoEnum(Name = "GCPIR_CATCH")]
	GcpirCatch
}
