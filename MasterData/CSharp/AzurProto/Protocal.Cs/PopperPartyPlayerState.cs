using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum PopperPartyPlayerState
{
	[ProtoEnum(Name = "CCPS_NONE")]
	CcpsNone,
	[ProtoEnum(Name = "CCPS_LOAD")]
	CcpsLoad,
	[ProtoEnum(Name = "CCPS_READY")]
	CcpsReady,
	[ProtoEnum(Name = "CCPS_QUIT")]
	CcpsQuit
}
