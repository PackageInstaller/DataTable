using System.Collections.Generic;
using CommonFrameWork;

public class FKCCPDHJAKL : NJLCPAIDHHI
{
	public uint NLCEOGLCJCH
	{
		get
		{
			/*Error: Read out of bounds.*/;
		}
	}

	public FKCCPDHJAKL()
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

	public List<MAKJIIPLNFH> AIAHCFENFGM(IList<DGNBLJCCFNF> GNIEPDPAEEG, string GIDBNECCLLE)
	{
		List<MAKJIIPLNFH> list = new List<MAKJIIPLNFH>();
		foreach (DGNBLJCCFNF item in GNIEPDPAEEG)
		{
			if (item.MMPBBFEFAJN == 4)
			{
				list.Add(new MAKJIIPLNFH
				{
					IHCHOJFOAAJ = item.IHCHOJFOAAJ,
					LOFOELMBDBM = JPKBLHJDOAI.MEKONCAOKFG(item.IGHOOGIMNNI),
					PAPJDGEPNMB = 4u,
					HDJGHIGNODI = item.AGDOCOMJNKD,
					DHMJHHCDCNI = item.LJKHBFDMHLB,
					CJNEODFGAGP = item.OFFAGGDDJAM,
					GIDBNECCLLE = GIDBNECCLLE,
					JLMAJEAHKPC = false
				});
			}
		}
		return list;
	}

	public bool FFCPKNEIDJI(uint IHCHOJFOAAJ)
	{
		DGNBLJCCFNF dataById = LKPKEOCIFAI.JNNOMDOJPJK.GetDataById(IHCHOJFOAAJ);
		if (dataById == null)
		{
			return false;
		}
		return Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(dataById.AGDOCOMJNKD);
	}

	public void LFOBCGNGCPB(uint HDJGHIGNODI, uint IHCHOJFOAAJ)
	{
		DGNBLJCCFNF dataById = LKPKEOCIFAI.JNNOMDOJPJK.GetDataById(IHCHOJFOAAJ);
		if (dataById != null)
		{
			if (dataById.KMAKCOELHIJ != 0)
			{
				Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP((int)dataById.KMAKCOELHIJ);
			}
			else
			{
				ODKAAFDOJPK(IHCHOJFOAAJ);
			}
		}
	}

	private void ODKAAFDOJPK(uint IHCHOJFOAAJ)
	{
		DGNBLJCCFNF dataById = LKPKEOCIFAI.JNNOMDOJPJK.GetDataById(IHCHOJFOAAJ);
		if (dataById != null)
		{
			switch (dataById.MNEECAKLJIA)
			{
			case 14000u:
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIPVPMainPanel);
				break;
			case 43001u:
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UISimCombatMythicMainPanel);
				break;
			case 33001u:
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIUniteChapterPanel);
				break;
			case 44001u:
				Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP(32017);
				break;
			case 44009u:
				Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP(32007);
				break;
			}
		}
	}
}
