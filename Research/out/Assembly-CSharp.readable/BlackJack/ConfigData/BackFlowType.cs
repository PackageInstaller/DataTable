using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum BackFlowType
{
	[OriginalName("BackFlowType_None")]
	BackFlowType_None,
	[OriginalName("BackFlowType_Sign")]
	BackFlowType_Sign,
	[OriginalName("BackFlowType_Gift")]
	BackFlowType_Gift,
	[OriginalName("BackFlowType_Task")]
	BackFlowType_Task,
	[OriginalName("BackFlowType_SelectCardPool")]
	BackFlowType_SelectCardPool,
	[OriginalName("BackFlowType_SelectCardGift")]
	BackFlowType_SelectCardGift,
	[OriginalName("BackFlowType_ExchangeStore")]
	BackFlowType_ExchangeStore,
	[OriginalName("BackFlowType_RecommendActivity")]
	BackFlowType_RecommendActivity,
	[OriginalName("BackFlowType_RecommendGamePlay")]
	BackFlowType_RecommendGamePlay,
	[OriginalName("BackFlowType_Bless")]
	BackFlowType_Bless
}
