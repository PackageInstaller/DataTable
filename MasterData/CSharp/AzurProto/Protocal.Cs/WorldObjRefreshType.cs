using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum WorldObjRefreshType
{
	[ProtoEnum(Name = "WORT_FINISH")]
	WortFinish = 1,
	[ProtoEnum(Name = "WORT_DAILY")]
	WortDaily = 2,
	[ProtoEnum(Name = "WORT_GROUP_DAILY")]
	WortGroupDaily = 4,
	[ProtoEnum(Name = "WORT_WEEKLY")]
	WortWeekly = 5,
	[ProtoEnum(Name = "WORT_FINISH_DAILY")]
	WortFinishDaily = 6
}
