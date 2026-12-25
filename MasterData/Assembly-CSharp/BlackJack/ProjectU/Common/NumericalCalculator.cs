using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class NumericalCalculator
{
	private readonly Dictionary<NumericalId, NumericalCalcAgent> _0024JR = new Dictionary<NumericalId, NumericalCalcAgent>();

	public void _0024tmA(NumericalId p1, Fix64 p2)
	{
		_0024vmA(p1, p2: true)._0024VmA(p2);
	}

	public void _0024TmA()
	{
		_0024JR.Clear();
	}

	public Fix64 _0024umA(NumericalId p1)
	{
		return _0024vmA(p1)?._0024wmA() ?? Fix64.Zero;
	}

	public void _0024UmA(NumericalId p1, NumericalALG p2, Fix64 p3)
	{
		_0024vmA(p1, p2: true)._0024WmA(p2, p3);
	}

	private NumericalCalcAgent _0024vmA(NumericalId p1, bool p2 = false)
	{
		NumericalCalcAgent value = null;
		if (_0024JR.TryGetValue(p1, out value))
		{
			return value;
		}
		if (p2)
		{
			value = new NumericalCalcAgent(p1);
			_0024JR.Add(p1, value);
		}
		return value;
	}
}
