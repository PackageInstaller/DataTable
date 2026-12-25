using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class NumericalFixAgentCalculator<T> : INumericalFixAgentCalculator where T : class
{
	private readonly List<INumericalFixAgent<T>> _0024LR = new List<INumericalFixAgent<T>>();

	public void _0024YmA(INumericalFixAgent<T> p1)
	{
		if (!_0024LR.Contains(p1))
		{
			_0024LR.Add(p1);
		}
	}

	public void _0024ByC(NumericalId p1, Fix64 p2, out Fix64 p3, NumericalCalcParam p4)
	{
		Fix64 p5 = p2;
		List<T> list = null;
		foreach (INumericalFixAgent<T> item in _0024LR)
		{
			foreach (T item2 in item._0024nXC())
			{
				if (!(item2 is INumericalCalcUnit))
				{
					continue;
				}
				INumericalCalcUnit numericalCalcUnit = item2 as INumericalCalcUnit;
				NumericalALG numericalALG = numericalCalcUnit._0024YwC();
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
					_0024zmA(item2, p1, p5, numericalALG, numericalCalcUnit._0024zwC(), out p5, p4);
				}
			}
		}
		if (list != null)
		{
			foreach (T item3 in list)
			{
				INumericalCalcUnit numericalCalcUnit2 = item3 as INumericalCalcUnit;
				_0024zmA(item3, p1, p5, numericalCalcUnit2._0024YwC(), numericalCalcUnit2._0024zwC(), out p5, p4);
			}
		}
		p3 = Fix64.Max(p5, Fix64.Zero);
	}

	private void _0024zmA(T p1, NumericalId p2, Fix64 p3, NumericalALG p4, Fix64 p5, out Fix64 p6, NumericalCalcParam p7)
	{
		p6 = p3;
		if (p1 is INumericalCalcUnit)
		{
			INumericalCalcUnit numericalCalcUnit = p1 as INumericalCalcUnit;
			if (numericalCalcUnit._0024XwC() == p2 && numericalCalcUnit._0024ywC(p7) && numericalCalcUnit._0024ZwC() != NumericalCalcUnitLifetime.Success)
			{
				NumericalCalcTool._0024XmA(p3, numericalCalcUnit._0024YwC(), numericalCalcUnit._0024zwC(), out p6);
			}
		}
	}
}
