using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum BackFlowRecommendTag
{
	[OriginalName("BackFlowRecommendTag_None")]
	BackFlowRecommendTag_None,
	[OriginalName("BackFlowRecommendTag_WeaponDivineFirstLevelUp")]
	BackFlowRecommendTag_WeaponDivineFirstLevelUp,
	[OriginalName("BackFlowRecommendTag_WeaponDivineLevelUp")]
	BackFlowRecommendTag_WeaponDivineLevelUp,
	[OriginalName("BackFlowRecommendTag_InnerForceImprove")]
	BackFlowRecommendTag_InnerForceImprove,
	[OriginalName("BackFlowRecommendTag_StargazingStarEnhance")]
	BackFlowRecommendTag_StargazingStarEnhance,
	[OriginalName("BackFlowRecommendTag_StargazingStarActive")]
	BackFlowRecommendTag_StargazingStarActive,
	[OriginalName("BackFlowRecommendTag_ArcaneSkillUpgrade")]
	BackFlowRecommendTag_ArcaneSkillUpgrade,
	[OriginalName("BackFlowRecommendTag_ArcaneSkillUnlock")]
	BackFlowRecommendTag_ArcaneSkillUnlock,
	[OriginalName("BackFlowRecommendTag_CommonImprove")]
	BackFlowRecommendTag_CommonImprove
}
