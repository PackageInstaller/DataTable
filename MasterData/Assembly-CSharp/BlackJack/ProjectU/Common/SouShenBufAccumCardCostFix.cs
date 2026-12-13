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

	public NumericalId _0024UQC()
	{
		return NumericalId.NumericalId_CardCost;
	}

	public bool _0024vQC(NumericalCalcParam _1 = null)
	{
		if (!_0024JJA())
		{
			return false;
		}
		if (_1 == null)
		{
			return false;
		}
		BattleSouShenCard battleSouShenCard = _1._0024fmA<BattleSouShenCard>(0);
		if (battleSouShenCard == null || battleSouShenCard != m_owner)
		{
			return false;
		}
		return true;
	}

	public NumericalALG _0024VQC()
	{
		return NumericalALG.NumericalALG_Add;
	}

	public Fix64 _0024wQC()
	{
		return new Fix64(_0024hJA().P1 * m_triggerCount);
	}

	public NumericalCalcUnitLifetime _0024WQC()
	{
		return NumericalCalcUnitLifetime.Continuous;
	}

	public void _0024xQC(NumericalCalcUnitLifetime _1)
	{
	}

	private void _0024mJA()
	{
		if (m_env._0024ysC() && m_owner is BattleSouShenCard battleSouShenCard && m_env._0024bsC().Contains(battleSouShenCard))
		{
			ControllerId controllerId = m_env._0024FsC();
			int num = (int)(long)_0024wQC();
			m_env._0024CsC()._0024Vab(controllerId, battleSouShenCard, num);
		}
	}

	protected override void _0024tQC(BattleEvent _1)
	{
		base._0024tQC(_1);
		_0024mJA();
	}

	public override void _0024TQC()
	{
		base._0024TQC();
		if (m_owner is BattleSouShenCard battleSouShenCard)
		{
			battleSouShenCard._0024pLA(SouShenTag.SouShenTag_TempReduceCost);
			_0024mJA();
		}
	}

	public override void _0024uQC()
	{
		if (m_owner is BattleSouShenCard battleSouShenCard)
		{
			battleSouShenCard._0024PLA(SouShenTag.SouShenTag_TempReduceCost);
			base._0024uQC();
			_0024mJA();
		}
	}
}
