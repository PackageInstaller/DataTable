using System;

public static class GOHDHPEJODO
{
	private static string[] KBDNCBAAOBL;

	public static bool MCNMODKPJDJ(string LOFOELMBDBM, out MINCEENPJJJ IMBDBDFDNLH)
	{
		if (KBDNCBAAOBL == null)
		{
			KBDNCBAAOBL = Enum.GetNames(typeof(MINCEENPJJJ));
		}
		return Enum.TryParse<MINCEENPJJJ>(LOFOELMBDBM, out IMBDBDFDNLH);
	}

	public static string MJNCBIBBBIA(this MINCEENPJJJ IMBDBDFDNLH)
	{
		if (KBDNCBAAOBL == null)
		{
			KBDNCBAAOBL = Enum.GetNames(typeof(MINCEENPJJJ));
		}
		return KBDNCBAAOBL[(int)IMBDBDFDNLH];
	}
}
