using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class SouShenBufAccumCardCostFix : SouShenBufBase, INumericalCalcUnit
{
	public SouShenBufAccumCardCostFix(int _1, ISouShenBufEnv _1)
		: base(_1, _1)
	{
		m_triggerCount = 1;
	}

	public NumericalId _0024xvC()
	{
		return NumericalId.NumericalId_CardCost;
	}

	public bool _0024XvC(NumericalCalcParam _1 = null)
	{
		if (!_0024oJA())
		{
			return false;
		}
		if (_1 == null)
		{
			return false;
		}
		BattleSouShenCard battleSouShenCard = _1._0024JmA<BattleSouShenCard>(0);
		if (battleSouShenCard == null || battleSouShenCard != m_owner)
		{
			return false;
		}
		return true;
	}

	public NumericalALG _0024yvC()
	{
		return NumericalALG.NumericalALG_Add;
	}

	public Fix64 _0024YvC()
	{
		return new Fix64(_0024LJA().P1 * m_triggerCount);
	}

	public NumericalCalcUnitLifetime _0024zvC()
	{
		return NumericalCalcUnitLifetime.Continuous;
	}

	public void _0024ZvC(NumericalCalcUnitLifetime _1)
	{
	}

	private void _0024QJA()
	{
		if (m_env._0024AxC() && m_owner is BattleSouShenCard battleSouShenCard && m_env._0024DWC().Contains(battleSouShenCard))
		{
			ControllerId controllerId = m_env._0024iWC();
			int num = (int)(long)_0024YvC();
			m_env._0024fWC()._0024xab(controllerId, battleSouShenCard, num);
		}
	}

	protected override void _0024VvC(BattleEvent _1)
	{
		base._0024VvC(_1);
		_0024QJA();
	}

	public override void _0024wvC()
	{
		base._0024wvC();
		if (m_owner is BattleSouShenCard battleSouShenCard)
		{
			battleSouShenCard._0024TLA(SouShenTag.SouShenTag_TempReduceCost);
			_0024QJA();
		}
	}

	public override void _0024WvC()
	{
		if (m_owner is BattleSouShenCard battleSouShenCard)
		{
			battleSouShenCard._0024uLA(SouShenTag.SouShenTag_TempReduceCost);
			base._0024WvC();
			_0024QJA();
		}
	}
}
