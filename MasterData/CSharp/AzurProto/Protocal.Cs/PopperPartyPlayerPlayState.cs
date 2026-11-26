using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum PopperPartyPlayerPlayState
{
	[ProtoEnum(Name = "PPPPS_INVALID")]
	PpppsInvalid,
	[ProtoEnum(Name = "PPPPS_PLAY")]
	PpppsPlay,
	[ProtoEnum(Name = "PPPPS_QUIT")]
	PpppsQuit,
	[ProtoEnum(Name = "PPPPS_END")]
	PpppsEnd,
	[ProtoEnum(Name = "PPPPS_WIN")]
	PpppsWin
}
