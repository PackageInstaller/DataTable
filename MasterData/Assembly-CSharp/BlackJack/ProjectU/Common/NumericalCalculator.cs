using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class NumericalCalculator
{
	private readonly Dictionary<NumericalId, NumericalCalcAgent> _0024Vr = new Dictionary<NumericalId, NumericalCalcAgent>();

	public void _0024YLA(NumericalId _1, Fix64 _1)
	{
		_0024AmA(_1, _1: true)._0024bmA(_1);
	}

	public void _0024zLA()
	{
		_0024Vr.Clear();
	}

	public Fix64 _0024ZLA(NumericalId _1)
	{
		return _0024AmA(_1)?._0024BmA() ?? Fix64.Zero;
	}

	public void _0024amA(NumericalId _1, NumericalALG _1, Fix64 _1)
	{
		_0024AmA(_1, _1: true)._0024cmA(_1, _1);
	}

	private NumericalCalcAgent _0024AmA(NumericalId _1, bool _1 = false)
	{
		NumericalCalcAgent value = null;
		if (_0024Vr.TryGetValue(_1, out value))
		{
			return value;
		}
		if (_1)
		{
			value = new NumericalCalcAgent(_1);
			_0024Vr.Add(_1, value);
		}
		return value;
	}
}
