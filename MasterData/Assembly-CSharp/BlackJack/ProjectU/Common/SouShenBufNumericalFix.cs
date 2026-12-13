using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class SouShenBufNumericalFix : SouShenBufBase, INumericalCalcUnit
{
	public SouShenBufNumericalFix(int _1, ISouShenBufEnv _1)
		: base(_1, _1)
	{
	}

	public NumericalId _0024UQC()
	{
		return (NumericalId)_0024hJA().P1;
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
		ControllerId controllerId = (ControllerId)_1._0024gmA(0);
		if (_0024rJA() ^ (controllerId == m_env._0024FsC()))
		{
			return false;
		}
		BattleSouShenCard battleSouShenCard = _1._0024fmA<BattleSouShenCard>(0);
		if (battleSouShenCard == null)
		{
			return false;
		}
		if (m_conf.P5 != null && m_conf.P5.Count > 0)
		{
			if (m_conf.P4 == 0 && !m_conf.P5.Contains((int)battleSouShenCard._0024nLA().CardType))
			{
				return false;
			}
			if (m_conf.P4 > 0 && !m_conf.P5.Contains(battleSouShenCard._0024MLA()))
			{
				return false;
			}
		}
		return true;
	}

	public NumericalALG _0024VQC()
	{
		return (NumericalALG)_0024hJA().P2;
	}

	public Fix64 _0024wQC()
	{
		return new Fix64(_0024hJA().P3);
	}

	public NumericalCalcUnitLifetime _0024WQC()
	{
		return NumericalCalcUnitLifetime.Continuous;
	}

	public void _0024xQC(NumericalCalcUnitLifetime _1)
	{
	}

	private object _0024QJA(object[] _1, int _1)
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

	private bool _0024rJA()
	{
		return m_conf.P6 == 0;
	}

	private void _0024RJA()
	{
		if (!m_env._0024ysC())
		{
			return;
		}
		ControllerId controllerId = m_env._0024FsC();
		foreach (BattleSouShenCard item in m_env._0024bsC())
		{
			int num = (int)(long)_0024wQC();
			m_env._0024CsC()._0024Vab(controllerId, item, num);
		}
	}

	public override void _0024TQC()
	{
		base._0024TQC();
		if (_0024UQC() == NumericalId.NumericalId_CardCost)
		{
			_0024RJA();
		}
	}

	public override void _0024uQC()
	{
		base._0024uQC();
		if (_0024UQC() == NumericalId.NumericalId_CardCost)
		{
			_0024RJA();
		}
	}
}
