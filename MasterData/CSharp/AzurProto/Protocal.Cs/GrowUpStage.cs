using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum GrowUpStage
{
	[ProtoEnum(Name = "GUS_Primary")]
	GUSPrimary = 1,
	[ProtoEnum(Name = "GUS_Middle")]
	GUSMiddle,
	[ProtoEnum(Name = "GUS_Advanced")]
	GUSAdvanced,
	[ProtoEnum(Name = "GUS_Endless")]
	GUSEndless
}
