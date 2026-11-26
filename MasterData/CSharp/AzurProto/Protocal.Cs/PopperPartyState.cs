using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum PopperPartyState
{
	[ProtoEnum(Name = "PPCS_NONE")]
	PpcsNone,
	[ProtoEnum(Name = "PPCS_READY1")]
	PpcsReady1,
	[ProtoEnum(Name = "PPCS_READY2")]
	PpcsReady2,
	[ProtoEnum(Name = "PPCS_QUIT_TIMEOUT")]
	PpcsQuitTimeout,
	[ProtoEnum(Name = "PPCS_PRE_START")]
	PpcsPreStart,
	[ProtoEnum(Name = "PPCS_START")]
	PpcsStart,
	[ProtoEnum(Name = "PPCS_END")]
	PpcsEnd
}
