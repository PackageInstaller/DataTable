using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class SouShenBufNumericalFix : SouShenBufBase, INumericalCalcUnit
{
	public SouShenBufNumericalFix(int p1, ISouShenBufEnv p2)
		: base(p1, p2)
	{
	}

	public NumericalId _0024XwC()
	{
		return (NumericalId)_0024BkA().P1;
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
		ControllerId controllerId = (ControllerId)p1._0024AMA(0);
		if (_0024LkA() ^ (controllerId == m_env._0024IXC()))
		{
			return false;
		}
		BattleSouShenCard battleSouShenCard = p1._0024ZmA<BattleSouShenCard>(0);
		if (battleSouShenCard == null)
		{
			return false;
		}
		if (m_conf.P5 != null && m_conf.P5.Count > 0)
		{
			if (m_conf.P4 == 0 && !m_conf.P5.Contains((int)battleSouShenCard._0024HmA().CardType))
			{
				return false;
			}
			if (m_conf.P4 > 0 && !m_conf.P5.Contains(battleSouShenCard._0024hmA()))
			{
				return false;
			}
		}
		return true;
	}

	public NumericalALG _0024YwC()
	{
		return (NumericalALG)_0024BkA().P2;
	}

	public Fix64 _0024zwC()
	{
		return new Fix64(_0024BkA().P3);
	}

	public NumericalCalcUnitLifetime _0024ZwC()
	{
		return NumericalCalcUnitLifetime.Continuous;
	}

	public void _0024aWC(NumericalCalcUnitLifetime p1)
	{
	}

	private object _0024lkA(object[] p1, int p2)
	{
		if (p1 == null)
		{
			return null;
		}
		if (p1.Length > p2)
		{
			return p1[p2];
		}
		return null;
	}

	private bool _0024LkA()
	{
		return m_conf.P6 == 0;
	}

	private void _0024mkA()
	{
		if (!m_env._0024byC())
		{
			return;
		}
		ControllerId p = m_env._0024IXC();
		foreach (BattleSouShenCard item in m_env._0024eXC())
		{
			int p2 = (int)(long)_0024zwC();
			m_env._0024FXC()._0024Bbb(p, item, p2);
		}
	}

	public override void _0024WwC()
	{
		base._0024WwC();
		if (_0024XwC() == NumericalId.NumericalId_CardCost)
		{
			_0024mkA();
		}
	}

	public override void _0024xwC()
	{
		base._0024xwC();
		if (_0024XwC() == NumericalId.NumericalId_CardCost)
		{
			_0024mkA();
		}
	}
}
