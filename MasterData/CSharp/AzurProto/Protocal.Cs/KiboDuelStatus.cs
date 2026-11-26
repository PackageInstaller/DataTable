using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum KiboDuelStatus
{
	[ProtoEnum(Name = "KDS_NORMAL")]
	KdsNormal,
	[ProtoEnum(Name = "KDS_QUIT")]
	KdsQuit,
	[ProtoEnum(Name = "KDS_START")]
	KdsStart,
	[ProtoEnum(Name = "KDS_AGOING")]
	KdsAgoing,
	[ProtoEnum(Name = "KDS_END")]
	KdsEnd
}
