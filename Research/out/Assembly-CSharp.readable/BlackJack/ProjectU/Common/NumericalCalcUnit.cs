using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class NumericalCalcUnit : INumericalCalcUnit
{
	public NumericalId m_id;

	public NumericalALG m_alg;

	public Fix64 m_value;

	public NumericalCalcUnitLifetime m_lifetime;

	public NumericalCalcUnit(NumericalId p1, NumericalALG p2, Fix64 p3, NumericalCalcUnitLifetime p4 = NumericalCalcUnitLifetime.Once)
	{
		m_id = p1;
		m_alg = p2;
		m_value = p3;
		m_lifetime = p4;
	}

	public NumericalId _0024XwC()
	{
		return m_id;
	}

	public bool _0024ywC(NumericalCalcParam p1 = null)
	{
		return true;
	}

	public NumericalALG _0024YwC()
	{
		return m_alg;
	}

	public Fix64 _0024zwC()
	{
		return m_value;
	}

	public NumericalCalcUnitLifetime _0024ZwC()
	{
		return m_lifetime;
	}

	public void _0024aWC(NumericalCalcUnitLifetime p1)
	{
		m_lifetime = p1;
	}
}
