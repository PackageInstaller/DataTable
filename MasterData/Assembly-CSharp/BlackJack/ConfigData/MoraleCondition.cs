using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum MoraleCondition
{
	[OriginalName("MoraleCondition_None")]
	MoraleCondition_None,
	[OriginalName("MoraleCondition_High")]
	MoraleCondition_High,
	[OriginalName("MoraleCondition_HighEqual")]
	MoraleCondition_HighEqual,
	[OriginalName("MoraleCondition_Low")]
	MoraleCondition_Low,
	[OriginalName("MoraleCondition_LowEqual")]
	MoraleCondition_LowEqual,
	[OriginalName("MoraleCondition_Equal")]
	MoraleCondition_Equal
}
