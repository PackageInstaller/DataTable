using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum TeamV2State
{
	[ProtoEnum(Name = "TS_INVALID")]
	TsInvalid,
	[ProtoEnum(Name = "TS_NORMAL")]
	TsNormal,
	[ProtoEnum(Name = "TS_PREPARE")]
	TsPrepare,
	[ProtoEnum(Name = "TS_PRE_START")]
	TsPreStart,
	[ProtoEnum(Name = "TS_PLAY")]
	TsPlay
}
