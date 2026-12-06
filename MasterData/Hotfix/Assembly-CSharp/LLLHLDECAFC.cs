using System.Collections.Generic;

public static class LLLHLDECAFC
{
	public const long CCCGBMENLBA = 15000L;

	public const long JLBDFPBJANE = 3000L;

	private static bool CGIHIPMLBFG(NOIBENINIII IGHOKCLHMJE, long DCAOFPINCBJ, string MOCNOCHBIGD)
	{
		NCKPFMJOBJH nCKPFMJOBJH = ((IGHOKCLHMJE != null && IGHOKCLHMJE.IGIGMFBACPM) ? IGHOKCLHMJE.BLLNJPPEOKF : null);
		if (nCKPFMJOBJH == null || (!BBKMJOEJEMP.DIGJDBHGEDO(nCKPFMJOBJH) && !BBKMJOEJEMP.HACDKFALHOD(nCKPFMJOBJH)))
		{
			return false;
		}
		BBKMJOEJEMP.OOIOCDECABA(IGHOKCLHMJE, "force release, reason=" + (MOCNOCHBIGD ?? "-"));
		BBKMJOEJEMP.PAIDBGBKJCA(nCKPFMJOBJH, 15000L, AGPLCMIDIGI: false, (DCAOFPINCBJ > 0) ? DCAOFPINCBJ : 0);
		return true;
	}

	public static int NIFJDBIKOFK(long DCAOFPINCBJ = 3000L, string MOCNOCHBIGD = null)
	{
		IReadOnlyList<AGGEBKLHHBE> readOnlyList = DMAIBPDOCDD.OGEJIHNMBNJ?.DINOAIELMGP();
		if (readOnlyList == null)
		{
			return 0;
		}
		List<AGGEBKLHHBE> list = new List<AGGEBKLHHBE>(readOnlyList);
		int num = 0;
		for (int i = 0; i < list.Count; i++)
		{
			if (CGIHIPMLBFG(list.get_Item(i) as NOIBENINIII, DCAOFPINCBJ, MOCNOCHBIGD))
			{
				num++;
			}
		}
		BBKMJOEJEMP.OOIOCDECABA(null, string.Format("force release all: {0} monsters, reason={1}", num, MOCNOCHBIGD ?? "-"));
		return num;
	}

	public static bool CLGIGBJFFBF(uint BELEJMIPJMO, long DCAOFPINCBJ = 3000L, string MOCNOCHBIGD = null)
	{
		return CGIHIPMLBFG(DMAIBPDOCDD.DDIEJIKCEEN?.FCADPJACLIC(BELEJMIPJMO), DCAOFPINCBJ, MOCNOCHBIGD);
	}
}
