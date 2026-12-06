using System.Collections.Generic;
using UnityEngine;

internal static class KNBNBNHKCDC
{
	private static uint KPFIHLFFLMD;

	private static readonly Dictionary<uint, float> DFGEMINKFDB = new Dictionary<uint, float>();

	private static bool HJKEHLFBPLL;

	private static bool NLENOGOIBFJ;

	public static float JJCKJLGNCMM(uint PAPNJOHELJJ, uint PBKALMJHNED, float NPMAOLHJDAH, float KOAIDIELBKF, float DBEOOCJHPCE)
	{
		PGJGMJANDMD(PAPNJOHELJJ);
		float value;
		return Mathf.Clamp(DFGEMINKFDB.TryGetValue(PBKALMJHNED, out value) ? value : NPMAOLHJDAH, KOAIDIELBKF, DBEOOCJHPCE);
	}

	public static void GGMBBFPLMHH()
	{
		KPFIHLFFLMD = 0u;
		DFGEMINKFDB.Clear();
		HJKEHLFBPLL = false;
		NLENOGOIBFJ = false;
	}

	public static bool IJJJIBHGKEI(uint PAPNJOHELJJ, bool FCHEJIGGIKG)
	{
		PGJGMJANDMD(PAPNJOHELJJ);
		if (!HJKEHLFBPLL)
		{
			return FCHEJIGGIKG;
		}
		return NLENOGOIBFJ;
	}

	public static void IJHFMMHIDAK(uint PAPNJOHELJJ, bool IJGFEIPLPLK)
	{
		PGJGMJANDMD(PAPNJOHELJJ);
		HJKEHLFBPLL = true;
		NLENOGOIBFJ = IJGFEIPLPLK;
	}

	private static void PGJGMJANDMD(uint PAPNJOHELJJ)
	{
		if (KPFIHLFFLMD != PAPNJOHELJJ)
		{
			KPFIHLFFLMD = PAPNJOHELJJ;
			DFGEMINKFDB.Clear();
			HJKEHLFBPLL = false;
			NLENOGOIBFJ = false;
		}
	}

	public static void EKHICLKLKKM(uint PAPNJOHELJJ, uint PBKALMJHNED, float MILFLGMEPPI)
	{
		PGJGMJANDMD(PAPNJOHELJJ);
		DFGEMINKFDB.set_Item(PBKALMJHNED, MILFLGMEPPI);
	}
}
