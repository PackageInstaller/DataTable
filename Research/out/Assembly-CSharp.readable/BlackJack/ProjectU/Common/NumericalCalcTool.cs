using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public static class NumericalCalcTool
{
	public static void _0024XmA(Fix64 p1, NumericalALG p2, Fix64 p3, out Fix64 p4)
	{
		switch (p2)
		{
		case NumericalALG.NumericalALG_Add:
			p4 = p1 + p3;
			break;
		case NumericalALG.NumericalALG_Multi:
			p4 = p1 * p3;
			break;
		case NumericalALG.NumericalALG_Set:
			p4 = p3;
			break;
		default:
			p4 = p1;
			break;
		}
	}

	public static void _0024ymA(Fix64 p1, NumericalALG p2, Fix64 p3, out Fix64 p4)
	{
		_0024XmA(p1, p2, p3, out p4);
		p4 = Fix64.Max(p4, Fix64.Zero);
	}
}
