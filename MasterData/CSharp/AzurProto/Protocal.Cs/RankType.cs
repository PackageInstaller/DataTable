using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract(Name = "RANK_TYPE")]
public enum RankType
{
	[ProtoEnum(Name = "RT_INVALID")]
	RtInvalid,
	[ProtoEnum(Name = "RT_ACTIVITY_ENDLESS")]
	RtActivityEndless,
	[ProtoEnum(Name = "RT_ACTIVITY_REPET_EVENT")]
	RtActivityRepetEvent
}
