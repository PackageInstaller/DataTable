using System.Collections.Generic;
using CommonFrameWork;

public class CAAKKFHGFCA : NJLCPAIDHHI
{
	public uint NLCEOGLCJCH
	{
		get
		{
			/*Error: Read out of bounds.*/;
		}
	}

	public void LFOBCGNGCPB(uint HDJGHIGNODI, uint IHCHOJFOAAJ)
	{
		if (LKPKEOCIFAI.JNNOMDOJPJK.GetDataById(IHCHOJFOAAJ) != null)
		{
			NJKEDFPFDIH.CBGJEAMDAKB();
		}
	}

	public bool FFCPKNEIDJI(uint IHCHOJFOAAJ)
	{
		if (Singleton<MHJIIPMGNOD>.Instance.ACOMAGONNML == 0)
		{
			return false;
		}
		if (Singleton<MHJIIPMGNOD>.Instance.NEEMGEAACGF == null)
		{
			return false;
		}
		return true;
	}

	public List<MAKJIIPLNFH> AIAHCFENFGM(IList<DGNBLJCCFNF> GNIEPDPAEEG, string GIDBNECCLLE)
	{
		List<MAKJIIPLNFH> list = new List<MAKJIIPLNFH>();
		if (Singleton<MHJIIPMGNOD>.Instance.ACOMAGONNML == 0)
		{
			return list;
		}
		NBKJEELCDOO nBKJEELCDOO = Singleton<MHJIIPMGNOD>.Instance.NEEMGEAACGF;
		if (nBKJEELCDOO == null)
		{
			return list;
		}
		foreach (DGNBLJCCFNF item in GNIEPDPAEEG)
		{
			if (item.MMPBBFEFAJN == 5)
			{
				list.Add(new MAKJIIPLNFH
				{
					IHCHOJFOAAJ = item.IHCHOJFOAAJ,
					LOFOELMBDBM = string.Format(JPKBLHJDOAI.MEKONCAOKFG(item.IGHOOGIMNNI), nBKJEELCDOO.LOFOELMBDBM.EFBNCCHMFCE),
					PAPJDGEPNMB = 5u,
					HDJGHIGNODI = item.AGDOCOMJNKD,
					DHMJHHCDCNI = item.LJKHBFDMHLB,
					CJNEODFGAGP = item.OFFAGGDDJAM,
					GIDBNECCLLE = GIDBNECCLLE,
					JLMAJEAHKPC = true
				});
				break;
			}
		}
		return list;
	}

	public CAAKKFHGFCA()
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

	public bool CCBGKAOAONN(MAKJIIPLNFH AKOPIEPIMGE, out long DHNBGBLLJDH)
	{
		DHNBGBLLJDH = 0L;
		NBKJEELCDOO nBKJEELCDOO = Singleton<MHJIIPMGNOD>.Instance.NEEMGEAACGF;
		if (nBKJEELCDOO == null)
		{
			return false;
		}
		DHNBGBLLJDH = nBKJEELCDOO.OLHCEDOOEKK;
		return true;
	}
}
