using System;
using System.Collections.Generic;

public class NBPIBLFGHBO
{
	private NJBJOMLGMAB JKGCGJEILDL;

	private Dictionary<int, NJBJOMLGMAB> HCFNLNDFEDP;

	private Dictionary<int, global::LPKGJADKMOM<uint>> DFADMILANGC;

	private HashSet<string> NMGANMMEAEJ;

	public NBPIBLFGHBO(NJBJOMLGMAB[] PDDJJPFGMJO)
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void MODICEEOPPK(string LJOKKHADJFE, Action<uint> FGNENDIPBHM)
	{
		if (NMGANMMEAEJ.Contains(LJOKKHADJFE))
		{
			int hashCode = LJOKKHADJFE.GetHashCode();
			if (DFADMILANGC.ContainsKey(hashCode))
			{
				Dictionary<int, global::LPKGJADKMOM<uint>> dFADMILANGC = DFADMILANGC;
				int key = hashCode;
				dFADMILANGC.set_Item(key, global::LPKGJADKMOM<uint>.LIPKFHHPDOF(dFADMILANGC.get_Item(key), FGNENDIPBHM));
			}
		}
	}

	public NJBJOMLGMAB HBHPEJABANN(string LJOKKHADJFE)
	{
		if (!NMGANMMEAEJ.Contains(LJOKKHADJFE))
		{
			return null;
		}
		int hashCode = LJOKKHADJFE.GetHashCode();
		return HCFNLNDFEDP.get_Item(hashCode);
	}

	public void BKLNOBHICGJ(string LJOKKHADJFE, Action<uint> FGNENDIPBHM)
	{
		if (NMGANMMEAEJ.Contains(LJOKKHADJFE))
		{
			int hashCode = LJOKKHADJFE.GetHashCode();
			if (!DFADMILANGC.ContainsKey(hashCode))
			{
				DFADMILANGC.Add(hashCode, new global::LPKGJADKMOM<uint>());
			}
			Dictionary<int, global::LPKGJADKMOM<uint>> dFADMILANGC = DFADMILANGC;
			int key = hashCode;
			dFADMILANGC.set_Item(key, global::LPKGJADKMOM<uint>.PFGINIDOEPH(dFADMILANGC.get_Item(key), FGNENDIPBHM));
		}
	}

	private void HEOOJNCFIFF(NJBJOMLGMAB[] PDDJJPFGMJO)
	{
		for (int i = 0; i < PDDJJPFGMJO.Length; i++)
		{
		}
	}
}
