using System.Collections.Generic;
using CommonFrameWork;

public class HDNKLCIDFDE : NJLCPAIDHHI
{
	public uint NLCEOGLCJCH => 1u;

	public bool CCBGKAOAONN(MAKJIIPLNFH AKOPIEPIMGE, out long DHNBGBLLJDH)
	{
		DHNBGBLLJDH = 0L;
		ABODIJCIPCF aBODIJCIPCF = Singleton<AGGGDPHMFMI>.Instance.HMJBLFCBCGG(AKOPIEPIMGE.HDJGHIGNODI);
		if (aBODIJCIPCF == null)
		{
			return false;
		}
		DHNBGBLLJDH = aBODIJCIPCF.ONICPOLHFEP;
		return true;
	}

	public HDNKLCIDFDE()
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

	private void ODKAAFDOJPK(uint IHCHOJFOAAJ)
	{
		DGNBLJCCFNF dataById = LKPKEOCIFAI.JNNOMDOJPJK.GetDataById(IHCHOJFOAAJ);
		if (dataById != null)
		{
			uint num = dataById.MNEECAKLJIA;
			IONLBPFBHCB dataById2 = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(num);
			if (dataById2 != null)
			{
				JPPBGENMFEI(dataById2.PAPJDGEPNMB, dataById.MNEECAKLJIA);
			}
		}
	}

	public bool FFCPKNEIDJI(uint IHCHOJFOAAJ)
	{
		DGNBLJCCFNF dataById = LKPKEOCIFAI.JNNOMDOJPJK.GetDataById(IHCHOJFOAAJ);
		if (dataById == null)
		{
			return false;
		}
		return Singleton<AGGGDPHMFMI>.Instance.OEDNIKCDIDN(dataById.AGDOCOMJNKD);
	}

	public List<MAKJIIPLNFH> AIAHCFENFGM(IList<DGNBLJCCFNF> GNIEPDPAEEG, string GIDBNECCLLE)
	{
		List<MAKJIIPLNFH> list = new List<MAKJIIPLNFH>();
		foreach (DGNBLJCCFNF item in GNIEPDPAEEG)
		{
			if (item.MMPBBFEFAJN == 1 && Singleton<AGGGDPHMFMI>.Instance.OEDNIKCDIDN(item.AGDOCOMJNKD))
			{
				list.Add(new MAKJIIPLNFH
				{
					IHCHOJFOAAJ = item.IHCHOJFOAAJ,
					LOFOELMBDBM = JPKBLHJDOAI.MEKONCAOKFG(item.IGHOOGIMNNI),
					PAPJDGEPNMB = 1u,
					HDJGHIGNODI = item.AGDOCOMJNKD,
					DHMJHHCDCNI = item.LJKHBFDMHLB,
					CJNEODFGAGP = item.OFFAGGDDJAM,
					GIDBNECCLLE = GIDBNECCLLE,
					JJBPJAPNEKF = item.KMAKCOELHIJ,
					JLMAJEAHKPC = true
				});
			}
		}
		return list;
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

	private void JPPBGENMFEI(uint PAPJDGEPNMB, uint FFKOCPJABGH)
	{
		switch (PAPJDGEPNMB)
		{
		case 43u:
			Singleton<EFEPLNMFCBB>.Instance.CDBCDEGKCPF(FFKOCPJABGH);
			break;
		case 40u:
			CBLHNAADKHA.ONABOELMJHO();
			break;
		}
	}
}
