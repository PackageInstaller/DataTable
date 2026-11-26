using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum NestCoopSiteStatus
{
	[ProtoEnum(Name = "NCSS_NONE")]
	NcssNone,
	[ProtoEnum(Name = "NCSS_ACTIVE")]
	NcssActive,
	[ProtoEnum(Name = "NCSS_FINISH")]
	NcssFinish,
	[ProtoEnum(Name = "NCSS_RUNNING")]
	NcssRunning
}
