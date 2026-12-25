using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public sealed class SouShenBufActiveCondFactory
{
	public static SouShenBufActiveCondBase _0024akA(ConfigDataSouShenActiveCondInfo p1)
	{
		return p1.ActiveCondType switch
		{
			SouShenActiveCondType.SouShenActiveCondType_SelfHpPercent => (SouShenBufActiveCondBase)new SouShenBufActiveCondSelfHpPercent(p1), 
			SouShenActiveCondType.SouShenActiveCondType_SelfLastTurnBeDamaged => new SouShenBufActiveCondSelfLastTurnBeDamaged(p1), 
			SouShenActiveCondType.SouShenActiveCondType_HaveHandCards => new SouShenBufActiveCondHaveHandCards(p1), 
			_ => throw new ArgumentOutOfRangeException(), 
		};
	}
}
