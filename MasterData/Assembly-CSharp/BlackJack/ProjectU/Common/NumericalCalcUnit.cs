using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class NumericalCalcUnit : INumericalCalcUnit
{
	public NumericalId m_id;

	public NumericalALG m_alg;

	public Fix64 m_value;

	public NumericalCalcUnitLifetime m_lifetime;

	public NumericalCalcUnit(NumericalId _1, NumericalALG _1, Fix64 _1, NumericalCalcUnitLifetime _1 = NumericalCalcUnitLifetime.Once)
	{
		m_id = _1;
		m_alg = _1;
		m_value = _1;
		m_lifetime = _1;
	}

	public NumericalId _0024UQC()
	{
		return m_id;
	}

	public bool _0024vQC(NumericalCalcParam _1 = null)
	{
		return true;
	}

	public NumericalALG _0024VQC()
	{
		return m_alg;
	}

	public Fix64 _0024wQC()
	{
		return m_value;
	}

	public NumericalCalcUnitLifetime _0024WQC()
	{
		return m_lifetime;
	}

	public void _0024xQC(NumericalCalcUnitLifetime _1)
	{
		m_lifetime = _1;
	}
}
