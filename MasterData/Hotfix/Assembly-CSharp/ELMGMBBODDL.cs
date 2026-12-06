using System;

public static class ELMGMBBODDL
{
	public static void MGDHHFIMLHO(double PDMKCIEFIKL, double PJMJKEJPLBK, out double IFBKMIBFDHJ, out double KAAJHBCMAIJ)
	{
		FEBKCEPJAHO("u1", PDMKCIEFIKL);
		FEBKCEPJAHO("u2", PJMJKEJPLBK);
		if (PDMKCIEFIKL <= 0.0)
		{
			PDMKCIEFIKL = double.Epsilon;
		}
		double num = Math.Sqrt(-2.0 * Math.Log(PDMKCIEFIKL));
		double num2 = Math.PI * 2.0 * PJMJKEJPLBK;
		IFBKMIBFDHJ = num * Math.Cos(num2);
		KAAJHBCMAIJ = num * Math.Sin(num2);
	}

	public static void IBPOADGNGJM(double PDMKCIEFIKL, double PJMJKEJPLBK, double NMBLAKGLIMJ, double GEHIEFKKGNF, out double IBELIJGMBIE, out double FDNNDMIBFEN)
	{
		MGDHHFIMLHO(PDMKCIEFIKL, PJMJKEJPLBK, out var IFBKMIBFDHJ, out var KAAJHBCMAIJ);
		IBELIJGMBIE = NMBLAKGLIMJ + GEHIEFKKGNF * IFBKMIBFDHJ;
		FDNNDMIBFEN = NMBLAKGLIMJ + GEHIEFKKGNF * KAAJHBCMAIJ;
	}

	private static void FEBKCEPJAHO(string LOFOELMBDBM, double IMBDBDFDNLH)
	{
		if (double.IsNaN(IMBDBDFDNLH) || IMBDBDFDNLH < 0.0 || IMBDBDFDNLH > 1.0)
		{
			throw new ArgumentOutOfRangeException(LOFOELMBDBM, IMBDBDFDNLH, "box-muller input out of range [0,1]");
		}
	}
}
