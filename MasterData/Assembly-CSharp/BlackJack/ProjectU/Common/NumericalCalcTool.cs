using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public static class NumericalCalcTool
{
	public static void _0024dmA(Fix64 _1, NumericalALG _1, Fix64 _1, out Fix64 _1)
	{
		switch (_1)
		{
		case NumericalALG.NumericalALG_Add:
			_1 += _1;
			break;
		case NumericalALG.NumericalALG_Multi:
			_1 *= _1;
			break;
		case NumericalALG.NumericalALG_Set:
			_1 = _1;
			break;
		default:
			_1 = _1;
			break;
		}
	}

	public static void _0024DmA(Fix64 _1, NumericalALG _1, Fix64 _1, out Fix64 _1)
	{
		_0024dmA(_1, _1, _1, out _1);
		_1 = Fix64.Max(_1, Fix64.Zero);
	}
}
