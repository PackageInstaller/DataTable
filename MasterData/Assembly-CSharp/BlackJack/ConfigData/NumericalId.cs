using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum NumericalId
{
	[OriginalName("NumericalId_None")]
	NumericalId_None,
	[OriginalName("NumericalId_CardCost")]
	NumericalId_CardCost,
	[OriginalName("NumericalId_ManaPointMax")]
	NumericalId_ManaPointMax,
	[OriginalName("NumericalId_HandCardMax")]
	NumericalId_HandCardMax,
	[OriginalName("NumericalId_DrawCardNum")]
	NumericalId_DrawCardNum,
	[OriginalName("NumericalId_CurrManaPoint")]
	NumericalId_CurrManaPoint
}
