using System.Collections.Generic;

public class JEPOKOBOKOA
{
	private Dictionary<OPAIOHOAACK, OJCOOELDPEF> AALPFGPNHKI;

	private OJCOOELDPEF HKMEPAMOMPN;

	private OJCOOELDPEF BNGDOGHAEDH;

	public int ALJNEAICCBP()
	{
		if (BNGDOGHAEDH != null)
		{
			return BNGDOGHAEDH.ALJNEAICCBP();
		}
		return 0;
	}

	public MDAJHMOKBBG MHLMGFELEJF(string MHCLLDKNEPE, OPAIOHOAACK IHDOLLGDFEG)
	{
		if (AALPFGPNHKI.TryGetValue(IHDOLLGDFEG, out var value))
		{
			return value.MHLMGFELEJF(MHCLLDKNEPE);
		}
		return HKMEPAMOMPN.MHLMGFELEJF(MHCLLDKNEPE);
	}

	public int BBFINDBJOKF()
	{
		if (BNGDOGHAEDH != null)
		{
			return BNGDOGHAEDH.BBFINDBJOKF();
		}
		return 0;
	}

	public void EJCJBKAJDBH(OPAIOHOAACK IHDOLLGDFEG)
	{
		if (BNGDOGHAEDH != null)
		{
			BNGDOGHAEDH.DPCFMBIMPJA();
		}
		if (AALPFGPNHKI.TryGetValue(IHDOLLGDFEG, out var value))
		{
			BNGDOGHAEDH = value;
		}
		else
		{
			BNGDOGHAEDH = HKMEPAMOMPN;
		}
		BNGDOGHAEDH.CLMHKIKNFKA();
	}

	public void GCOIBHGFMOC()
	{
		HKMEPAMOMPN.GCOIBHGFMOC();
		foreach (KeyValuePair<OPAIOHOAACK, OJCOOELDPEF> item in AALPFGPNHKI)
		{
			item.Value.GCOIBHGFMOC();
		}
		AALPFGPNHKI.Clear();
		BNGDOGHAEDH = null;
	}

	public MDAJHMOKBBG FPIPJEEKIPP(string MHCLLDKNEPE)
	{
		return BNGDOGHAEDH.MHLMGFELEJF(MHCLLDKNEPE);
	}

	public int COIDGLLAMHB()
	{
		if (BNGDOGHAEDH != null)
		{
			return BNGDOGHAEDH.COIDGLLAMHB();
		}
		return 0;
	}

	public void LPGHBBNLIFA()
	{
		HKMEPAMOMPN = new EFPGLPEAHAE();
		HKMEPAMOMPN.LPGHBBNLIFA();
		AALPFGPNHKI = new Dictionary<OPAIOHOAACK, OJCOOELDPEF>();
		OJCOOELDPEF oJCOOELDPEF = new KFGEIAHNDBA();
		oJCOOELDPEF.LPGHBBNLIFA();
		AALPFGPNHKI.Add(OPAIOHOAACK.Lobby, oJCOOELDPEF);
		BNGDOGHAEDH = HKMEPAMOMPN;
	}

	public EBCJIPKAPGO.FKLBLEGNADL DNKLBLOECLD()
	{
		if (BNGDOGHAEDH != null)
		{
			int num = BNGDOGHAEDH.JEANMHPKIMF();
			if (num < DOIAAKIFOEE.OIELNBPCAKG.Length)
			{
				return (EBCJIPKAPGO.FKLBLEGNADL)DOIAAKIFOEE.OIELNBPCAKG[num];
			}
		}
		return EBCJIPKAPGO.FKLBLEGNADL.eLow;
	}

	public JEPOKOBOKOA()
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
}
