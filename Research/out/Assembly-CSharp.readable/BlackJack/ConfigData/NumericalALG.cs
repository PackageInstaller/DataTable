using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum NumericalALG
{
	[OriginalName("NumericalALG_None")]
	NumericalALG_None,
	[OriginalName("NumericalALG_Add")]
	NumericalALG_Add,
	[OriginalName("NumericalALG_Multi")]
	NumericalALG_Multi,
	[OriginalName("NumericalALG_Set")]
	NumericalALG_Set
}
