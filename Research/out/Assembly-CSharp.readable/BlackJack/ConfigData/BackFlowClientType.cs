using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum BackFlowClientType
{
	[OriginalName("BackFlowClientType_None")]
	BackFlowClientType_None = 0,
	[OriginalName("BackFlowClientType_Sign")]
	BackFlowClientType_Sign = 1,
	[OriginalName("BackFlowClientType_Gift")]
	BackFlowClientType_Gift = 2,
	[OriginalName("BackFlowClientType_Task")]
	BackFlowClientType_Task = 3,
	[OriginalName("BackFlowClientType_TaskThree")]
	BackFlowClientType_TaskThree = 4,
	[OriginalName("BackFlowClientType_ExchangeStore")]
	BackFlowClientType_ExchangeStore = 5,
	[OriginalName("BackFlowClientType_RecommendActivity")]
	BackFlowClientType_RecommendActivity = 7,
	[OriginalName("BackFlowClientType_RecommendGamePlay")]
	BackFlowClientType_RecommendGamePlay = 8,
	[OriginalName("BackFlowClientType_Bless")]
	BackFlowClientType_Bless = 9
}
