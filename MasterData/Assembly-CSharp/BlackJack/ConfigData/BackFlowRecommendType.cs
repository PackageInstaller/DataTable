using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum BackFlowRecommendType
{
	[OriginalName("BackFlowRecommendType_None")]
	BackFlowRecommendType_None,
	[OriginalName("BackFlowRecommendType_Power")]
	BackFlowRecommendType_Power,
	[OriginalName("BackFlowRecommendType_Resource")]
	BackFlowRecommendType_Resource
}
