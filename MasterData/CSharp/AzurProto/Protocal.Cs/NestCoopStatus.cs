using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum NestCoopStatus
{
	[ProtoEnum(Name = "NCCS_NONE")]
	NccsNone = 0,
	[ProtoEnum(Name = "NCCS_QUIT")]
	NccsQuit = 1,
	[ProtoEnum(Name = "NCCS_READY1")]
	NccsReady1 = 2,
	[ProtoEnum(Name = "NCCS_READY2")]
	NccsReady2 = 7,
	[ProtoEnum(Name = "NCCS_QUIT_TIMEOUT")]
	NccsQuitTimeout = 8,
	[ProtoEnum(Name = "NCCS_PRE_START")]
	NccsPreStart = 9,
	[ProtoEnum(Name = "NCCS_START")]
	NccsStart = 3,
	[ProtoEnum(Name = "NCCS_WIN")]
	NccsWin = 4,
	[ProtoEnum(Name = "NCCS_LOSE")]
	NccsLose = 5
}
