using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class NumericalFixAgentCalculator<T> : INumericalFixAgentCalculator where T : class
{
	private readonly List<INumericalFixAgent<T>> _0024Xr = new List<INumericalFixAgent<T>>();

	public void _0024emA(INumericalFixAgent<T> _1)
	{
		if (!_0024Xr.Contains(_1))
		{
			_0024Xr.Add(_1);
		}
	}

	public void _0024YsC(NumericalId _1, Fix64 _1, out Fix64 _1, NumericalCalcParam _1)
	{
		Fix64 _2 = _1;
		List<T> list = null;
		foreach (INumericalFixAgent<T> item in _0024Xr)
		{
			foreach (T item2 in item._0024ksC())
			{
				if (!(item2 is INumericalCalcUnit))
				{
					continue;
				}
				INumericalCalcUnit numericalCalcUnit = item2 as INumericalCalcUnit;
				NumericalALG numericalALG = numericalCalcUnit._0024VQC();
				if (numericalALG == NumericalALG.NumericalALG_Set)
				{
					if (list == null)
					{
						list = new List<T>();
					}
					list.Add(item2);
				}
				else
				{
					_0024EmA(item2, _1, _2, numericalALG, numericalCalcUnit._0024wQC(), out _2, _1);
				}
			}
		}
		if (list != null)
		{
			foreach (T item3 in list)
			{
				INumericalCalcUnit numericalCalcUnit2 = item3 as INumericalCalcUnit;
				_0024EmA(item3, _1, _2, numericalCalcUnit2._0024VQC(), numericalCalcUnit2._0024wQC(), out _2, _1);
			}
		}
		_1 = Fix64.Max(_2, Fix64.Zero);
	}

	private void _0024EmA(T _1, NumericalId _1, Fix64 _1, NumericalALG _1, Fix64 _1, out Fix64 _1, NumericalCalcParam _1)
	{
		_1 = _1;
		if (_1 is INumericalCalcUnit)
		{
			INumericalCalcUnit numericalCalcUnit = _1 as INumericalCalcUnit;
			if (numericalCalcUnit._0024UQC() == _1 && numericalCalcUnit._0024vQC(_1) && numericalCalcUnit._0024WQC() != NumericalCalcUnitLifetime.Success)
			{
				NumericalCalcTool._0024dmA(_1, numericalCalcUnit._0024VQC(), numericalCalcUnit._0024wQC(), out _1);
			}
		}
	}
}
