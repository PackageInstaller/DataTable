using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum TaskType
{
	[ProtoEnum(Name = "TT_MAIN")]
	TtMain = 1,
	[ProtoEnum(Name = "TT_BRANCH")]
	TtBranch = 2,
	[ProtoEnum(Name = "TT_GUIDE")]
	TtGuide = 3,
	[ProtoEnum(Name = "TT_ACTIVITY")]
	TtActivity = 4,
	[ProtoEnum(Name = "TT_DAILY_RANDOM")]
	TtDailyRandom = 7,
	[ProtoEnum(Name = "TT_JOURNEY")]
	TtJourney = 9,
	[ProtoEnum(Name = "TT_DUNGEON")]
	TtDungeon = 11
}
