using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum NestCoopPlayerState
{
	[ProtoEnum(Name = "NCPS_NONE")]
	NcpsNone,
	[ProtoEnum(Name = "NCPS_LOAD")]
	NcpsLoad,
	[ProtoEnum(Name = "NCPS_READY")]
	NcpsReady,
	[ProtoEnum(Name = "NCPS_QUIT")]
	NcpsQuit
}
