using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum CampaignType
{
	[ProtoEnum(Name = "CT_SCENE")]
	CtScene = 1,
	[ProtoEnum(Name = "CT_BATTLE")]
	CtBattle = 2,
	[ProtoEnum(Name = "CT_STORY_COMPAIGN")]
	CtStoryCompaign = 3,
	[ProtoEnum(Name = "CT_REPEAT_EVENT")]
	CtRepeatEvent = 10,
	[ProtoEnum(Name = "CT_TEACH")]
	CtTeach = 100,
	[ProtoEnum(Name = "CT_DUNGEON_MATERIAL")]
	CtDungeonMaterial = 101,
	[ProtoEnum(Name = "CT_CULT_TRIAL")]
	CtCultTrial = 102,
	[ProtoEnum(Name = "CT_KIBODUEL_PVE")]
	CtKiboduelPve = 200,
	[ProtoEnum(Name = "CT_KIBODUEL_PVP")]
	CtKiboduelPvp = 201,
	[ProtoEnum(Name = "CT_KIBODUEL_PVP_PVE")]
	CtKiboduelPvpPve = 202,
	[ProtoEnum(Name = "CT_NEST_COOP")]
	CtNestCoop = 300,
	[ProtoEnum(Name = "CT_KIBODUEL_ARENA_PVE")]
	CtKiboduelArenaPve = 400,
	[ProtoEnum(Name = "CT_KIBODUEL_ARENA_PVP")]
	CtKiboduelArenaPvp = 401,
	[ProtoEnum(Name = "CT_DUNGEON_WEEKLY")]
	CtDungeonWeekly = 500
}
