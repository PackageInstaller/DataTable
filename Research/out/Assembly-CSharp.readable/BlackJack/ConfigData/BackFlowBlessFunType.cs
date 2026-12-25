using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum BackFlowBlessFunType
{
	[OriginalName("BackFlowBlessFunType_Unknow")]
	BackFlowBlessFunType_Unknow,
	[OriginalName("BackFlowBlessFunType_JiuruTower")]
	BackFlowBlessFunType_JiuruTower,
	[OriginalName("BackFlowBlessFunType_CliqueChallenge")]
	BackFlowBlessFunType_CliqueChallenge
}
