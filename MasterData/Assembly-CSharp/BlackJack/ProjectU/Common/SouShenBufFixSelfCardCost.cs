using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class SouShenBufFixSelfCardCost : SouShenBufBase
{
	public SouShenBufFixSelfCardCost(int _1, ISouShenBufEnv _1)
		: base(_1, _1)
	{
	}

	protected override void _0024VvC(BattleEvent _1)
	{
		if (m_owner is BattleSouShenCard battleSouShenCard)
		{
			battleSouShenCard._0024bmA(NumericalId.NumericalId_CardCost, NumericalALG.NumericalALG_Add, new Fix64(_0024WJA()));
		}
	}

	private int _0024WJA()
	{
		return m_conf.P1;
	}
}
