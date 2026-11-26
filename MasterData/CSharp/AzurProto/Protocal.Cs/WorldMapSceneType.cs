using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum WorldMapSceneType
{
	[ProtoEnum(Name = "WMST_WORLD")]
	WmstWorld = 1,
	[ProtoEnum(Name = "WMST_CAMPAIGN")]
	WmstCampaign = 2,
	[ProtoEnum(Name = "WMST_HOME")]
	WmstHome = 3,
	[ProtoEnum(Name = "WMST_PUBLIC_WORLD")]
	WmstPublicWorld = 4,
	[ProtoEnum(Name = "WMST_ROGUE")]
	WmstRogue = 5,
	[ProtoEnum(Name = "WMST_PBULIC_DORM")]
	WmstPbulicDorm = 6,
	[ProtoEnum(Name = "WMST_PRI_DORM")]
	WmstPriDorm = 7,
	[ProtoEnum(Name = "WMST_OTAKU")]
	WmstOtaku = 10,
	[ProtoEnum(Name = "WMST_INTERIM")]
	WmstInterim = 11,
	[ProtoEnum(Name = "WMST_MULTI_CAMPAIGN")]
	WmstMultiCampaign = 12,
	[ProtoEnum(Name = "WMST_KIBODUEL")]
	WmstKiboduel = 13,
	[ProtoEnum(Name = "WMST_PUBLIC_WORLD_SHADOW")]
	WmstPublicWorldShadow = 14,
	[ProtoEnum(Name = "WMST_PHOTO_GRAPH")]
	WmstPhotoGraph = 20,
	[ProtoEnum(Name = "WMST_HOME_DORM")]
	WmstHomeDorm = 21,
	[ProtoEnum(Name = "WMST_NEST_COOP")]
	WmstNestCoop = 22,
	[ProtoEnum(Name = "WMST_KIBODUEL_PVP")]
	WmstKiboduelPvp = 23,
	[ProtoEnum(Name = "WMST_POPPER_PARTY")]
	WmstPopperParty = 24,
	[ProtoEnum(Name = "WMST_KIBODUEL_ARENA")]
	WmstKiboduelArena = 25,
	[ProtoEnum(Name = "WMST_ABYSS")]
	WmstAbyss = 26,
	[ProtoEnum(Name = "WMST_CULT_TRIAL")]
	WmstCultTrial = 27,
	[ProtoEnum(Name = "WMST_HOME_STORY")]
	WmstHomeStory = 28,
	[ProtoEnum(Name = "WMST_GROWUP_ACTIVITY")]
	WmstGrowupActivity = 29,
	[ProtoEnum(Name = "WMST_WHITE_BOX")]
	WmstWhiteBox = 100,
	[ProtoEnum(Name = "WMST_INIT")]
	WmstInit = 101
}
