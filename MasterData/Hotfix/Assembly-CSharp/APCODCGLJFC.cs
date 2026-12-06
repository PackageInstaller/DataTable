using System.Collections.Generic;
using CommonFrameWork;

public class APCODCGLJFC : NJLCPAIDHHI
{
	public uint NLCEOGLCJCH
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public List<MAKJIIPLNFH> AIAHCFENFGM(IList<DGNBLJCCFNF> GNIEPDPAEEG, string GIDBNECCLLE)
	{
		List<MAKJIIPLNFH> list = new List<MAKJIIPLNFH>();
		List<MAKJIIPLNFH> list2 = new List<MAKJIIPLNFH>();
		if (LNHELKLNKFA.IGIJFCAMENK() == null || LNHELKLNKFA.IGIJFCAMENK().Count == 0)
		{
			return list2;
		}
		List<uint> list3 = LNHELKLNKFA.IGIJFCAMENK().get_Item(0);
		if (list3 == null)
		{
			return list2;
		}
		HashSet<uint> hashSet = new HashSet<uint>();
		foreach (uint item4 in list3)
		{
			hashSet.Add(item4);
		}
		foreach (DGNBLJCCFNF item5 in GNIEPDPAEEG)
		{
			if (item5.MMPBBFEFAJN == 3 && LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(item5.AGDOCOMJNKD) != null && Singleton<ANLAMDLLMCM>.Instance.JHIENMAPIJD(item5.AGDOCOMJNKD) && Singleton<MGAKAMGODCN>.Instance.ALHMNHBAOBG(item5.AGDOCOMJNKD) == 1 && hashSet.Contains(item5.AGDOCOMJNKD))
			{
				MAKJIIPLNFH item = new MAKJIIPLNFH
				{
					IHCHOJFOAAJ = item5.IHCHOJFOAAJ,
					LOFOELMBDBM = JPKBLHJDOAI.MEKONCAOKFG(item5.IGHOOGIMNNI),
					PAPJDGEPNMB = 3u,
					HDJGHIGNODI = item5.AGDOCOMJNKD,
					DHMJHHCDCNI = item5.LJKHBFDMHLB,
					CJNEODFGAGP = item5.OFFAGGDDJAM,
					GIDBNECCLLE = GIDBNECCLLE,
					JLMAJEAHKPC = false
				};
				list2.Add(item);
				if (!KELAGKMBLLE(item5.AGDOCOMJNKD))
				{
					list.Add(item);
				}
			}
		}
		if (list.Count > 0)
		{
			MAKJIIPLNFH item2 = list.get_Item(0);
			for (int i = 1; i < list.Count; i++)
			{
				if (list.get_Item(i).IHCHOJFOAAJ > item2.IHCHOJFOAAJ)
				{
					item2 = list.get_Item(i);
				}
			}
			return new List<MAKJIIPLNFH> { item2 };
		}
		if (list2.Count == 0)
		{
			return list2;
		}
		MAKJIIPLNFH item3 = list2.get_Item(0);
		for (int j = 1; j < list2.Count; j++)
		{
			if (list2.get_Item(j).IHCHOJFOAAJ > item3.IHCHOJFOAAJ)
			{
				item3 = list2.get_Item(j);
			}
		}
		return new List<MAKJIIPLNFH> { item3 };
	}

	public APCODCGLJFC()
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

	public bool FFCPKNEIDJI(uint IHCHOJFOAAJ)
	{
		DGNBLJCCFNF dataById = LKPKEOCIFAI.JNNOMDOJPJK.GetDataById(IHCHOJFOAAJ);
		if (dataById == null)
		{
			return false;
		}
		if (!Singleton<ANLAMDLLMCM>.Instance.JHIENMAPIJD(dataById.AGDOCOMJNKD))
		{
			return false;
		}
		return Singleton<MGAKAMGODCN>.Instance.ALHMNHBAOBG(dataById.AGDOCOMJNKD) == 1;
	}

	public bool CCBGKAOAONN(MAKJIIPLNFH AKOPIEPIMGE, out long DHNBGBLLJDH)
	{
		DHNBGBLLJDH = 0L;
		return false;
	}

	public void LFOBCGNGCPB(uint HDJGHIGNODI, uint IHCHOJFOAAJ)
	{
		Singleton<MGAKAMGODCN>.Instance.CHKGNKBGGJK(HDJGHIGNODI, OELOHJPHLGD: true);
	}

	public bool KELAGKMBLLE(uint JBNLGMDCFFI)
	{
		AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(JBNLGMDCFFI);
		if (dataById == null)
		{
			return false;
		}
		if (dataById.INJMNEOMHJB.Count > 0)
		{
			int num = Singleton<ANLAMDLLMCM>.Instance.KBBJNLFKJOG(JBNLGMDCFFI);
			AAINJJBBNDM aAINJJBBNDM = Singleton<ANLAMDLLMCM>.Instance.CPBDEJODHNC(dataById, 2u);
			if (aAINJJBBNDM != null)
			{
				num += Singleton<ANLAMDLLMCM>.Instance.KBBJNLFKJOG(aAINJJBBNDM.IHCHOJFOAAJ);
			}
			uint num2 = dataById.INJMNEOMHJB[dataById.INJMNEOMHJB.Count - 1];
			uint num3 = 0u;
			if (aAINJJBBNDM != null && aAINJJBBNDM.INJMNEOMHJB.Count > 0)
			{
				num3 = aAINJJBBNDM.INJMNEOMHJB[aAINJJBBNDM.INJMNEOMHJB.Count - 1];
			}
			return num >= num2 + num3;
		}
		List<CNIHEGJDDHA> list = HOMJKCMHFCE.DDIKJJEAFPH(JBNLGMDCFFI);
		if (list == null || list.Count == 0)
		{
			return false;
		}
		return Singleton<ANLAMDLLMCM>.Instance.OGHADLEKMNL(JBNLGMDCFFI) >= list.Count;
	}
}
