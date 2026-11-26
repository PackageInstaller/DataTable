using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum CMemOnlineStatus
{
	[ProtoEnum(Name = "CMOS_ONLINE")]
	CmosOnline,
	[ProtoEnum(Name = "CMOS_OFFLINE")]
	CmosOffline
}
