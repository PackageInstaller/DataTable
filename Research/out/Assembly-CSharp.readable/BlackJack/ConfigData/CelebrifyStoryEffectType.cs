using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum CelebrifyStoryEffectType
{
	[OriginalName("CelebrifyStoryEffectType_Unknow")]
	CelebrifyStoryEffectType_Unknow,
	[OriginalName("CelebrifyStoryEffectType_OriginPropModify")]
	CelebrifyStoryEffectType_OriginPropModify,
	[OriginalName("CelebrifyStoryEffectType_OriginPropRandom")]
	CelebrifyStoryEffectType_OriginPropRandom,
	[OriginalName("CelebrifyStoryEffectType_EventGroupRateModify")]
	CelebrifyStoryEffectType_EventGroupRateModify,
	[OriginalName("CelebrifyStoryEffectType_EventRateModify")]
	CelebrifyStoryEffectType_EventRateModify,
	[OriginalName("CelebrifyStoryEffectType_EventForceTrigge")]
	CelebrifyStoryEffectType_EventForceTrigge,
	[OriginalName("CelebrifyStoryEffectType_SetBackgroupPic")]
	CelebrifyStoryEffectType_SetBackgroupPic,
	[OriginalName("CelebrifyStoryEffectType_DiredAfterYear")]
	CelebrifyStoryEffectType_DiredAfterYear
}
