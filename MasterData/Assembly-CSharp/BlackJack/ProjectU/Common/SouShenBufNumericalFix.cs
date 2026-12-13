using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class SouShenBufNumericalFix : SouShenBufBase, INumericalCalcUnit
{
	public SouShenBufNumericalFix(int _1, ISouShenBufEnv _1)
		: base(_1, _1)
	{
	}

	public NumericalId _0024xvC()
	{
		return (NumericalId)_0024LJA().P1;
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
		ControllerId controllerId = (ControllerId)_1._0024KmA(0);
		if (_0024VJA() ^ (controllerId == m_env._0024iWC()))
		{
			return false;
		}
		BattleSouShenCard battleSouShenCard = _1._0024JmA<BattleSouShenCard>(0);
		if (battleSouShenCard == null)
		{
			return false;
		}
		if (m_conf.P5 != null && m_conf.P5.Count > 0)
		{
			if (m_conf.P4 == 0 && !m_conf.P5.Contains((int)battleSouShenCard._0024RLA().CardType))
			{
				return false;
			}
			if (m_conf.P4 > 0 && !m_conf.P5.Contains(battleSouShenCard._0024rLA()))
			{
				return false;
			}
		}
		return true;
	}

	public NumericalALG _0024yvC()
	{
		return (NumericalALG)_0024LJA().P2;
	}

	public Fix64 _0024YvC()
	{
		return new Fix64(_0024LJA().P3);
	}

	public NumericalCalcUnitLifetime _0024zvC()
	{
		return NumericalCalcUnitLifetime.Continuous;
	}

	public void _0024ZvC(NumericalCalcUnitLifetime _1)
	{
	}

	private object _0024vJA(object[] _1, int _1)
	{
		if (_1 == null)
		{
			return null;
		}
		if (_1.Length > _1)
		{
			return _1[_1];
		}
		return null;
	}

	private bool _0024VJA()
	{
		return m_conf.P6 == 0;
	}

	private void _0024wJA()
	{
		if (!m_env._0024AxC())
		{
			return;
		}
		ControllerId controllerId = m_env._0024iWC();
		foreach (BattleSouShenCard item in m_env._0024DWC())
		{
			int num = (int)(long)_0024YvC();
			m_env._0024fWC()._0024xab(controllerId, item, num);
		}
	}

	public override void _0024wvC()
	{
		base._0024wvC();
		if (_0024xvC() == NumericalId.NumericalId_CardCost)
		{
			_0024wJA();
		}
	}

	public override void _0024WvC()
	{
		base._0024WvC();
		if (_0024xvC() == NumericalId.NumericalId_CardCost)
		{
			_0024wJA();
		}
	}
}
