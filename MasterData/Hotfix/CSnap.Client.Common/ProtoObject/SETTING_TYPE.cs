using Google.Protobuf.Reflection;

namespace ProtoObject;

public enum SETTING_TYPE
{
	[OriginalName("SETTING_PLAY_MODE")]
	SettingPlayMode,
	[OriginalName("SETTING_MEMBER_MODE")]
	SettingMemberMode,
	[OriginalName("SETTING_GUIDANCE")]
	SettingGuidance,
	[OriginalName("SETTING_NOVICE_DRAMA")]
	SettingNoviceDrama,
	[OriginalName("SETTING_GUIDE_COUNT")]
	SettingGuideCount,
	[OriginalName("SETTING_MODE_COUNT")]
	SettingModeCount,
	[OriginalName("SETTING_PASS_GUIDANCE")]
	SettingPassGuidance,
	[OriginalName("SETTING_TEAM_PUBLISH")]
	SettingTeamPublish,
	[OriginalName("SETTING_NOVICE_OR_VETERAN_GUIDE")]
	SettingNoviceOrVeteranGuide
}
