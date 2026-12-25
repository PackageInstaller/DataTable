using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class SouShenBufAccumCardCostFix : SouShenBufBase, INumericalCalcUnit
{
	public SouShenBufAccumCardCostFix(int p1, ISouShenBufEnv p2)
		: base(p1, p2)
	{
		m_triggerCount = 1;
	}

	public NumericalId _0024XwC()
	{
		return NumericalId.NumericalId_CardCost;
	}

	public bool _0024ywC(NumericalCalcParam p1 = null)
	{
		if (!_0024ekA())
		{
			return false;
		}
		if (p1 == null)
		{
			return false;
		}
		BattleSouShenCard battleSouShenCard = p1._0024ZmA<BattleSouShenCard>(0);
		if (battleSouShenCard == null || battleSouShenCard != m_owner)
		{
			return false;
		}
		return true;
	}

	public NumericalALG _0024YwC()
	{
		return NumericalALG.NumericalALG_Add;
	}

	public Fix64 _0024zwC()
	{
		return new Fix64(_0024BkA().P1 * m_triggerCount);
	}

	public NumericalCalcUnitLifetime _0024ZwC()
	{
		return NumericalCalcUnitLifetime.Continuous;
	}

	public void _0024aWC(NumericalCalcUnitLifetime p1)
	{
	}

	private void _0024GkA()
	{
		if (m_env._0024byC() && m_owner is BattleSouShenCard battleSouShenCard && m_env._0024eXC().Contains(battleSouShenCard))
		{
			ControllerId p = m_env._0024IXC();
			int p2 = (int)(long)_0024zwC();
			m_env._0024FXC()._0024Bbb(p, battleSouShenCard, p2);
		}
	}

	protected override void _0024wwC(BattleEvent p1)
	{
		base._0024wwC(p1);
		_0024GkA();
	}

	public override void _0024WwC()
	{
		base._0024WwC();
		if (m_owner is BattleSouShenCard battleSouShenCard)
		{
			battleSouShenCard._0024JmA(SouShenTag.SouShenTag_TempReduceCost);
			_0024GkA();
		}
	}

	public override void _0024xwC()
	{
		if (m_owner is BattleSouShenCard battleSouShenCard)
		{
			battleSouShenCard._0024kmA(SouShenTag.SouShenTag_TempReduceCost);
			base._0024xwC();
			_0024GkA();
		}
	}
}
