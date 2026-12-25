using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class SouShenBufFixSelfCardCost : SouShenBufBase
{
	public SouShenBufFixSelfCardCost(int p1, ISouShenBufEnv p2)
		: base(p1, p2)
	{
	}

	protected override void _0024wwC(BattleEvent p1)
	{
		if (m_owner is BattleSouShenCard battleSouShenCard)
		{
			battleSouShenCard._0024rmA(NumericalId.NumericalId_CardCost, NumericalALG.NumericalALG_Add, new Fix64(_0024MkA()));
		}
	}

	private int _0024MkA()
	{
		return m_conf.P1;
	}
}
