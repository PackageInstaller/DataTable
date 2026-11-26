using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum SceneMode
{
	[ProtoEnum(Name = "SCENE_MODE_DEFAULT")]
	SceneModeDefault,
	[ProtoEnum(Name = "SCENE_MODE_SINGLE_WORLD")]
	SceneModeSingleWorld,
	[ProtoEnum(Name = "SCENE_MODE_MULTI_WORLD")]
	SceneModeMultiWorld,
	[ProtoEnum(Name = "SCENE_MODE_HOME")]
	SceneModeHome,
	[ProtoEnum(Name = "SCENE_MODE_HOME_BASE")]
	SceneModeHomeBase,
	[ProtoEnum(Name = "SCENE_MODE_HOME_DORM")]
	SceneModeHomeDorm,
	[ProtoEnum(Name = "SCENE_MODE_MAIN_CAMPAIGN")]
	SceneModeMainCampaign,
	[ProtoEnum(Name = "SCENE_MODE_MATERIAL_SOLO")]
	SceneModeMaterialSolo,
	[ProtoEnum(Name = "SCENE_MODE_MATERIAL_MULTI")]
	SceneModeMaterialMulti,
	[ProtoEnum(Name = "SCENE_MODE_STORY")]
	SceneModeStory,
	[ProtoEnum(Name = "SCENE_MODE_MULTI_CAMPAIGN_SOLO")]
	SceneModeMultiCampaignSolo,
	[ProtoEnum(Name = "SCENE_MODE_MULTI_CAMPAIGN_MULTI")]
	SceneModeMultiCampaignMulti,
	[ProtoEnum(Name = "SCENE_MODE_WEEKLY_SOLO")]
	SceneModeWeeklySolo,
	[ProtoEnum(Name = "SCENE_MODE_WEEKLY_MULTI")]
	SceneModeWeeklyMulti,
	[ProtoEnum(Name = "SCENE_MODE_ROGUE_NORMAL")]
	SceneModeRogueNormal,
	[ProtoEnum(Name = "SCENE_MODE_ROGUE_ENDLESS")]
	SceneModeRogueEndless,
	[ProtoEnum(Name = "SCENE_MODE_ABYSS_NORMAL")]
	SceneModeAbyssNormal,
	[ProtoEnum(Name = "SCENE_MODE_ABYSS_ENDLESS")]
	SceneModeAbyssEndless,
	[ProtoEnum(Name = "SCENE_MODE_TEACH")]
	SceneModeTeach,
	[ProtoEnum(Name = "SCENE_MODE_KIBO_DUEL_PVE")]
	SceneModeKiboDuelPve,
	[ProtoEnum(Name = "SCENE_MODE_KIBO_DUEL_PVP")]
	SceneModeKiboDuelPvp,
	[ProtoEnum(Name = "SCENE_MODE_KIBO_DUEL_PVP_PVE")]
	SceneModeKiboDuelPvpPve,
	[ProtoEnum(Name = "SCENE_MODE_NEST_COOP")]
	SceneModeNestCoop,
	[ProtoEnum(Name = "SCENE_MODE_KIBO_ARENA_PVE")]
	SceneModeKiboArenaPve,
	[ProtoEnum(Name = "SCENE_MODE_KIBO_ARENA_PVP")]
	SceneModeKiboArenaPvp,
	[ProtoEnum(Name = "SCENE_MODE_POPPER_PARTY")]
	SceneModePopperParty,
	[ProtoEnum(Name = "SCENE_MODE_CULT_TRIAL_NORMAL")]
	SceneModeCultTrialNormal,
	[ProtoEnum(Name = "SCENE_MODE_CULT_TRIAL_ENDLESS")]
	SceneModeCultTrialEndless,
	[ProtoEnum(Name = "SCENE_MODE_REPEAT_EVENT")]
	SceneModeRepeatEvent,
	[ProtoEnum(Name = "SCENE_MODE_PROLOGUE")]
	SceneModePrologue,
	[ProtoEnum(Name = "SCENE_MODE_PROLOGUE_DRAGON_RELIC")]
	SceneModePrologueDragonRelic,
	[ProtoEnum(Name = "SCENE_MODE_GROWUP_ACTIVITY")]
	SceneModeGrowupActivity
}
