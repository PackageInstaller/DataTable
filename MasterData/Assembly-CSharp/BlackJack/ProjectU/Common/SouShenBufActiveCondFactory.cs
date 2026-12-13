using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public sealed class SouShenBufActiveCondFactory
{
	public static SouShenBufActiveCondBase _0024FJA(ConfigDataSouShenActiveCondInfo _1)
	{
		return _1.ActiveCondType switch
		{
			SouShenActiveCondType.SouShenActiveCondType_SelfHpPercent => (SouShenBufActiveCondBase)new SouShenBufActiveCondSelfHpPercent(_1), 
			SouShenActiveCondType.SouShenActiveCondType_SelfLastTurnBeDamaged => new SouShenBufActiveCondSelfLastTurnBeDamaged(_1), 
			SouShenActiveCondType.SouShenActiveCondType_HaveHandCards => new SouShenBufActiveCondHaveHandCards(_1), 
			_ => throw new ArgumentOutOfRangeException(), 
		};
	}
}
