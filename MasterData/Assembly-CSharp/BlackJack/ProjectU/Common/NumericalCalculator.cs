using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class NumericalCalculator
{
	private readonly Dictionary<NumericalId, NumericalCalcAgent> _0024Zr = new Dictionary<NumericalId, NumericalCalcAgent>();

	public void _0024dmA(NumericalId _1, Fix64 _1)
	{
		_0024fmA(_1, _1: true)._0024FmA(_1);
	}

	public void _0024DmA()
	{
		_0024Zr.Clear();
	}

	public Fix64 _0024emA(NumericalId _1)
	{
		return _0024fmA(_1)?._0024gmA() ?? Fix64.Zero;
	}

	public void _0024EmA(NumericalId _1, NumericalALG _1, Fix64 _1)
	{
		_0024fmA(_1, _1: true)._0024GmA(_1, _1);
	}

	private NumericalCalcAgent _0024fmA(NumericalId _1, bool _1 = false)
	{
		NumericalCalcAgent value = null;
		if (_0024Zr.TryGetValue(_1, out value))
		{
			return value;
		}
		if (_1)
		{
			value = new NumericalCalcAgent(_1);
			_0024Zr.Add(_1, value);
		}
		return value;
	}
}
