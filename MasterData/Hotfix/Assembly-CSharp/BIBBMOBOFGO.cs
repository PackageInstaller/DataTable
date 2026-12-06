using System.Collections.Generic;
using CommonFrameWork;

public class BIBBMOBOFGO : NJLCPAIDHHI
{
	public uint NLCEOGLCJCH
	{
		get
		{
			/*Error: Invalid branch target*/;
		}
	}

	public BIBBMOBOFGO()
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
		return false;
	}

	private static bool MNDFOFDHNDB(uint JBNLGMDCFFI)
	{
		List<CNIHEGJDDHA> list = HOMJKCMHFCE.DDIKJJEAFPH(JBNLGMDCFFI);
		if (list == null || list.Count == 0)
		{
			return false;
		}
		foreach (CNIHEGJDDHA item in list)
		{
			OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(item.AKLDKDNDKIP, NOFFPLPFIDD: false);
			if (oJKLJBHFLLF != null && oJKLJBHFLLF.IGAHIEELFOG > 0)
			{
				return true;
			}
		}
		return false;
	}

	public List<MAKJIIPLNFH> AIAHCFENFGM(IList<DGNBLJCCFNF> GNIEPDPAEEG, string GIDBNECCLLE)
	{
		List<MAKJIIPLNFH> list = new List<MAKJIIPLNFH>();
		foreach (DGNBLJCCFNF item2 in GNIEPDPAEEG)
		{
			if (item2.MMPBBFEFAJN == 2 && Singleton<ANLAMDLLMCM>.Instance.JHIENMAPIJD(item2.AGDOCOMJNKD) && Singleton<ANLAMDLLMCM>.Instance.ABDGOMMIJMF(item2.MNEECAKLJIA))
			{
				list.Add(new MAKJIIPLNFH
				{
					IHCHOJFOAAJ = item2.IHCHOJFOAAJ,
					LOFOELMBDBM = JPKBLHJDOAI.MEKONCAOKFG(item2.IGHOOGIMNNI),
					PAPJDGEPNMB = 2u,
					HDJGHIGNODI = item2.AGDOCOMJNKD,
					DHMJHHCDCNI = item2.LJKHBFDMHLB,
					CJNEODFGAGP = item2.OFFAGGDDJAM,
					GIDBNECCLLE = GIDBNECCLLE,
					JLMAJEAHKPC = false
				});
			}
		}
		if (list.Count == 0)
		{
			return list;
		}
		MAKJIIPLNFH item = list.get_Item(0);
		for (int i = 1; i < list.Count; i++)
		{
			if (list.get_Item(i).IHCHOJFOAAJ > item.IHCHOJFOAAJ)
			{
				item = list.get_Item(i);
			}
		}
		return new List<MAKJIIPLNFH> { item };
	}

	public void LFOBCGNGCPB(uint HDJGHIGNODI, uint IHCHOJFOAAJ)
	{
		HLKODPCMKNO.CCBBBNMKEPO(HDJGHIGNODI);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoryChapterPanel, new uint[4] { 1u, HDJGHIGNODI, 0u, 1u });
	}

	public bool FFCPKNEIDJI(uint IHCHOJFOAAJ)
	{
		DGNBLJCCFNF dataById = LKPKEOCIFAI.JNNOMDOJPJK.GetDataById(IHCHOJFOAAJ);
		if (dataById == null)
		{
			return false;
		}
		return Singleton<ANLAMDLLMCM>.Instance.JHIENMAPIJD(dataById.AGDOCOMJNKD);
	}
}
