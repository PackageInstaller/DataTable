using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum NestCoopFinReason
{
	[ProtoEnum(Name = "NCFR_INVALID")]
	NcfrInvalid,
	[ProtoEnum(Name = "NCFR_KILL_BOSS")]
	NcfrKillBoss,
	[ProtoEnum(Name = "NCFR_TIMEOUT")]
	NcfrTimeout,
	[ProtoEnum(Name = "NCFR_KILL_CLAM")]
	NcfrKillClam
}
