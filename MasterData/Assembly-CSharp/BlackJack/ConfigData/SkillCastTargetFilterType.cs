using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum SkillCastTargetFilterType
{
	[OriginalName("SkillCastTargetFilterType_All")]
	SkillCastTargetFilterType_All,
	[OriginalName("SkillCastTargetFilterType_NotFriendly")]
	SkillCastTargetFilterType_NotFriendly,
	[OriginalName("SkillCastTargetFilterType_Friendly")]
	SkillCastTargetFilterType_Friendly,
	[OriginalName("SkillCastTargetFilterType_OpenSpace")]
	SkillCastTargetFilterType_OpenSpace,
	[OriginalName("SkillCastTargetFilterType_FriendlyExceptSelf")]
	SkillCastTargetFilterType_FriendlyExceptSelf,
	[OriginalName("SkillCastTargetFilterType_FriendlyActionEnd")]
	SkillCastTargetFilterType_FriendlyActionEnd,
	[OriginalName("SkillCastTargetFilterType_SameTeamTypeExceptSelf")]
	SkillCastTargetFilterType_SameTeamTypeExceptSelf,
	[OriginalName("SkillCastTargetFilterType_AllExceptSelf")]
	SkillCastTargetFilterType_AllExceptSelf,
	[OriginalName("SkillCastTargetFilterType_Master")]
	SkillCastTargetFilterType_Master,
	[OriginalName("SkillCastTargetFilterType_NotFriendlyAndSelf")]
	SkillCastTargetFilterType_NotFriendlyAndSelf,
	[OriginalName("SkillCastTargetFilterType_FriendlyNotFulHealth")]
	SkillCastTargetFilterType_FriendlyNotFulHealth,
	[OriginalName("SkillCastTargetFilterType_NotFriendlyExceptMonsterRefiner")]
	SkillCastTargetFilterType_NotFriendlyExceptMonsterRefiner,
	[OriginalName("SkillCastTargetFilterType_FriendlyExceptMonsterRefiner")]
	SkillCastTargetFilterType_FriendlyExceptMonsterRefiner,
	[OriginalName("SkillCastTargetFilterType_AllExceptMonsterRefiner")]
	SkillCastTargetFilterType_AllExceptMonsterRefiner,
	[OriginalName("SkillCastTargetFilterType_OpenSpace3by3")]
	SkillCastTargetFilterType_OpenSpace3by3,
	[OriginalName("SkillCastTargetFilterType_FriendlyNotActionEnd")]
	SkillCastTargetFilterType_FriendlyNotActionEnd,
	[OriginalName("SkillCastTargetFilterType_CareerType")]
	SkillCastTargetFilterType_CareerType
}
