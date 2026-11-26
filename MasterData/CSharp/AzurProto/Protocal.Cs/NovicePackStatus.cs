using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum NovicePackStatus
{
	[ProtoEnum(Name = "NPS_UNBOUGHT")]
	NpsUnbought,
	[ProtoEnum(Name = "NPS_BOUGHT")]
	NpsBought,
	[ProtoEnum(Name = "NPS_PAUSE")]
	NpsPause
}
