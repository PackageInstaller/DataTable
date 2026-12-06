using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using LogEngine;
using UnityEngine;

public class EAEEOLAIHFF : Singleton<EAEEOLAIHFF>
{
	private MapField<uint, bool> LFBAIIJOAHG = new MapField<uint, bool>();

	private List<uint> IMICADIDIOI = new List<uint>();

	private List<uint> FGIPANKEGAJ = new List<uint>();

	private List<uint> GBMBGPNHDCK = new List<uint>();

	private List<uint> LMIKFOCLPCH = new List<uint>();

	private List<uint> JNDPALMOFBL = new List<uint>();

	private List<uint> GBIKGBIEELL = new List<uint>();

	private List<uint> PCPIOAEGNGJ()
	{
		List<uint> list = new List<uint>();
		for (int i = 1; i < 6; i++)
		{
			List<uint> second = DMKJADKIIBF((OLPOAGEFGMA)i);
			list = list.Union(second).ToList();
		}
		return list;
	}

	public void CCKKHBGNMHC(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		EDKOCPBGFKE dKMPBDOFJNA = new EDKOCPBGFKE();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public void CIDLNIJLHFL()
	{
		BEGDDHCJLDC dKMPBDOFJNA = new BEGDDHCJLDC();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA);
	}

	public void IKMENFGEMGE()
	{
		if (FJMDKEKDLPJ())
		{
			GBIKGBIEELL = IKJOLIHPJBI();
		}
		else
		{
			GBIKGBIEELL = new List<uint>();
		}
	}

	public List<uint> IKJOLIHPJBI()
	{
		List<uint> list = new List<uint>();
		string text = PlayerPrefs.GetString(Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "-TeachPPT", "");
		if (text.Length > 0)
		{
			string[] array = text.Split('#');
			for (int i = 0; i < array.Count(); i++)
			{
				list.Add(array[i].KBPCOLMMOPB());
			}
		}
		return list;
	}

	public void LPGHBBNLIFA()
	{
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("Main/TeachPPT", LFDPKABNAEH);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<NMNFNMJDPMI>(AFKDMDMGOAJ.MsgScPptInfo, IODCCDELAGL);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<KMHEJGFLMOD>(AFKDMDMGOAJ.MsgScPptFinish, HPPKGDGKPAE);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<MADBGIDPKEJ>(AFKDMDMGOAJ.MsgScPptGetReward, CICAGIMICIN);
		Singleton<MessageSystemEx>.Instance.AddListener(101162u, CHHJEMKHHFN);
	}

	private void CICAGIMICIN(MADBGIDPKEJ AGIAEBKPEIM)
	{
		if (AGIAEBKPEIM.IODAHIMIHPH != null)
		{
			LFBAIIJOAHG = AGIAEBKPEIM.IODAHIMIHPH.LMDLKCEBDEG;
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
			Singleton<MessageSystemEx>.Instance.SendMessage(1920u, null);
		}
	}

	private int OPOCIEBMHBJ(uint ACCGGGPIHAM, uint FMDHHEJLPML)
	{
		DFIKKACHIPG dataById = LKPKEOCIFAI.PBOJFIFCADN.GetDataById(ACCGGGPIHAM);
		DFIKKACHIPG dataById2 = LKPKEOCIFAI.PBOJFIFCADN.GetDataById(FMDHHEJLPML);
		return (int)(dataById.HDLBLNMJEIF - dataById2.HDLBLNMJEIF);
	}

	public void GMFELBEAOFE(uint DONIJOKCEHD)
	{
		if (GBIKGBIEELL.IndexOf(DONIJOKCEHD) < 0)
		{
			string key = Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "-TeachPPT";
			GBIKGBIEELL.Add(DONIJOKCEHD);
			string value = string.Join("#", GBIKGBIEELL);
			PlayerPrefs.SetString(key, value);
		}
	}

	public bool FJMDKEKDLPJ()
	{
		if (!(Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is OFFJEHPJNCP))
		{
			return Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is IIOGOAAHIJH;
		}
		return true;
	}

	public List<uint> DMKJADKIIBF(OLPOAGEFGMA EPCAPMFKLCA)
	{
		if (EPCAPMFKLCA == OLPOAGEFGMA.All)
		{
			return PCPIOAEGNGJ();
		}
		List<uint> list = new List<uint>();
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.OLLAIKMENPP.GetDataById((long)EPCAPMFKLCA)?.NIGNAOPNOIE;
		if (repeatedField != null)
		{
			for (int i = 0; i < repeatedField.Count; i++)
			{
				bool flag = HOMJKCMHFCE.LCKCNCHCODK(repeatedField[i], HOMJKCMHFCE.AMIMOHLAOML.PPT_Group);
				if ((IGJDFPCLLMA(repeatedField[i]) & flag) && HOMJKCMHFCE.GGIAHDKKBIE((int)repeatedField[i]).Count > 0)
				{
					list.Add(repeatedField[i]);
				}
			}
		}
		list.Sort(OPOCIEBMHBJ);
		switch (EPCAPMFKLCA)
		{
		case OLPOAGEFGMA.Fight:
			IMICADIDIOI = list;
			break;
		case OLPOAGEFGMA.System:
			FGIPANKEGAJ = list;
			break;
		case OLPOAGEFGMA.Dark:
			GBMBGPNHDCK = list;
			break;
		case OLPOAGEFGMA.Lobby:
			LMIKFOCLPCH = list;
			break;
		case OLPOAGEFGMA.ES:
			JNDPALMOFBL = list;
			break;
		}
		return list;
	}

	private void CHHJEMKHHFN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		ICOMKCAIPHE(IKJOLIHPJBI());
		PHOFJBGPPMF();
	}

	public bool IKBDBMMDGGO(OLPOAGEFGMA EPCAPMFKLCA)
	{
		List<uint> list = DMKJADKIIBF(EPCAPMFKLCA);
		for (int i = 0; i < list.Count; i++)
		{
			if (LOJPELFAGPD(list.get_Item(i)))
			{
				return true;
			}
		}
		return false;
	}

	public void PHOFJBGPPMF()
	{
		string key = Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "-TeachPPT";
		string value = "";
		PlayerPrefs.SetString(key, value);
	}

	private bool ELBMMEFMFII(uint DONIJOKCEHD)
	{
		if (IMICADIDIOI.Count <= 0)
		{
			DMKJADKIIBF(OLPOAGEFGMA.Fight);
		}
		if (IMICADIDIOI.IndexOf(DONIJOKCEHD) != -1)
		{
			return true;
		}
		return false;
	}

	public int HPFELJLILBN(int NPIKBOHEJED, int OGHBDGPNPJM, uint DONIJOKCEHD, List<uint> LIIPPFLBKCJ, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		int num = LIIPPFLBKCJ.IndexOf(DONIJOKCEHD);
		int num2 = 0;
		if (num < 0)
		{
			LoggerHelper.Info("id不在列表中:" + DONIJOKCEHD);
			return num2;
		}
		ICHHNABDBLG(DONIJOKCEHD);
		if (NPIKBOHEJED > 0 && NPIKBOHEJED < OGHBDGPNPJM - 1)
		{
			num2 |= 2;
			num2 |= 0x10;
		}
		if (NPIKBOHEJED == 0)
		{
			num2 = ((num != 0) ? (num2 | 4) : (num2 | 1));
			if (NPIKBOHEJED < OGHBDGPNPJM - 1)
			{
				num2 |= 0x10;
			}
			if (!PJKMIICPMIH(DONIJOKCEHD))
			{
				if (FJMDKEKDLPJ())
				{
					GMFELBEAOFE(DONIJOKCEHD);
					JJKNCOLEFOO?.Invoke(0);
				}
				else
				{
					ICOMKCAIPHE(new List<uint> { DONIJOKCEHD }, JJKNCOLEFOO);
				}
			}
		}
		if (NPIKBOHEJED >= OGHBDGPNPJM - 1)
		{
			num2 = ((num < LIIPPFLBKCJ.Count - 1) ? (num2 | 0x20) : (num2 | 8));
			if (NPIKBOHEJED > 0)
			{
				num2 |= 2;
			}
		}
		return num2;
	}

	private bool FNAMKNLBGCD(uint DONIJOKCEHD)
	{
		if (FGIPANKEGAJ.Count <= 0)
		{
			DMKJADKIIBF(OLPOAGEFGMA.System);
		}
		if (FGIPANKEGAJ.IndexOf(DONIJOKCEHD) != -1)
		{
			return true;
		}
		return false;
	}

	private int LFDPKABNAEH(MFIGHDBBMCJ CHLOOJCBMLD)
	{
		if (!IKBDBMMDGGO(OLPOAGEFGMA.All) && FJIIPCFCMGK() <= 0)
		{
			return 0;
		}
		return 1;
	}

	private bool HIIPBKKKJMD(uint DONIJOKCEHD)
	{
		if (JNDPALMOFBL.Count <= 0)
		{
			DMKJADKIIBF(OLPOAGEFGMA.ES);
		}
		if (JNDPALMOFBL.IndexOf(DONIJOKCEHD) != -1)
		{
			return true;
		}
		return false;
	}

	private bool PPAMHGFDPGD(uint DONIJOKCEHD)
	{
		if (GBMBGPNHDCK.Count <= 0)
		{
			DMKJADKIIBF(OLPOAGEFGMA.Dark);
		}
		if (GBMBGPNHDCK.IndexOf(DONIJOKCEHD) != -1)
		{
			return true;
		}
		return false;
	}

	public int FJIIPCFCMGK()
	{
		int num = 0;
		foreach (KeyValuePair<uint, bool> item in LFBAIIJOAHG)
		{
			if (!item.Value)
			{
				num++;
			}
		}
		if (FJMDKEKDLPJ())
		{
			num += GBIKGBIEELL.Count;
		}
		return num;
	}

	public void ICOMKCAIPHE(List<uint> LIIPPFLBKCJ, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (LIIPPFLBKCJ.Count <= 0)
		{
			return;
		}
		List<uint> list = LIIPPFLBKCJ.Distinct().ToList();
		PCJMDKAONKG pCJMDKAONKG = new PCJMDKAONKG();
		LKPKEOCIFAI.PBOJFIFCADN.ForcePreLoadAll();
		for (int i = 0; i < list.Count; i++)
		{
			for (int j = 0; j < LKPKEOCIFAI.PBOJFIFCADN.Count; j++)
			{
				if (LKPKEOCIFAI.PBOJFIFCADN[j].KCIPJFKDOHH == list.get_Item(i))
				{
					pCJMDKAONKG.FPDIIHPFOOC.Add(list.get_Item(i));
				}
			}
		}
		if (pCJMDKAONKG.FPDIIHPFOOC.Count > 0)
		{
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(pCJMDKAONKG, JJKNCOLEFOO);
		}
	}

	public void DHANMJGGAFN()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<NMNFNMJDPMI>(AFKDMDMGOAJ.MsgScPptInfo, IODCCDELAGL);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<KMHEJGFLMOD>(AFKDMDMGOAJ.MsgScPptFinish, HPPKGDGKPAE);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<MADBGIDPKEJ>(AFKDMDMGOAJ.MsgScPptGetReward, CICAGIMICIN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101162u, CHHJEMKHHFN);
	}

	private bool LLBPGHDLCLE(uint DONIJOKCEHD)
	{
		if (LMIKFOCLPCH.Count <= 0)
		{
			DMKJADKIIBF(OLPOAGEFGMA.Lobby);
		}
		if (LMIKFOCLPCH.IndexOf(DONIJOKCEHD) != -1)
		{
			return true;
		}
		return false;
	}

	public bool LOJPELFAGPD(uint DONIJOKCEHD)
	{
		return !PJKMIICPMIH(DONIJOKCEHD);
	}

	private bool CKLPGHHCDBH(uint DONIJOKCEHD)
	{
		return GBIKGBIEELL.IndexOf(DONIJOKCEHD) > -1;
	}

	private bool PJKMIICPMIH(uint DONIJOKCEHD)
	{
		if (LFBAIIJOAHG.TryGetValue(DONIJOKCEHD, out var _))
		{
			return true;
		}
		if (FJMDKEKDLPJ() && CKLPGHHCDBH(DONIJOKCEHD))
		{
			return true;
		}
		return false;
	}

	public OLPOAGEFGMA ICHHNABDBLG(uint DONIJOKCEHD)
	{
		if (PPAMHGFDPGD(DONIJOKCEHD))
		{
			return OLPOAGEFGMA.Dark;
		}
		if (ELBMMEFMFII(DONIJOKCEHD))
		{
			return OLPOAGEFGMA.Fight;
		}
		if (FNAMKNLBGCD(DONIJOKCEHD))
		{
			return OLPOAGEFGMA.System;
		}
		if (LLBPGHDLCLE(DONIJOKCEHD))
		{
			return OLPOAGEFGMA.Lobby;
		}
		if (HIIPBKKKJMD(DONIJOKCEHD))
		{
			return OLPOAGEFGMA.ES;
		}
		return OLPOAGEFGMA.None;
	}

	private void HPPKGDGKPAE(KMHEJGFLMOD IDHNLKIIHLM)
	{
		if (IDHNLKIIHLM.IODAHIMIHPH != null)
		{
			LFBAIIJOAHG = IDHNLKIIHLM.IODAHIMIHPH.LMDLKCEBDEG;
			Singleton<MessageSystemEx>.Instance.SendMessage(1920u, null);
		}
	}

	private bool IGJDFPCLLMA(uint JNPDINAFDHC)
	{
		DFIKKACHIPG dataById = LKPKEOCIFAI.PBOJFIFCADN.GetDataById(JNPDINAFDHC);
		for (int i = 0; i < dataById.MMKGGBLDOPP.Count; i++)
		{
			switch (dataById.KAAJGHLDADN)
			{
			case 1u:
				if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(dataById.MMKGGBLDOPP[i]))
				{
					return true;
				}
				break;
			case 2u:
				if (Singleton<APJIDFBGOHG>.Instance.INDIOCIMEJN(dataById.MMKGGBLDOPP[i]))
				{
					return true;
				}
				if (Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB != null && Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.IHCHOJFOAAJ == dataById.MMKGGBLDOPP[i] && Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB != null && Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB.BFNMHCFDELN > JNPLIJFMHMB.eEmbattle)
				{
					return true;
				}
				break;
			case 3u:
				if (Singleton<PLNBFFABBEE>.Instance.JIOPJLCHHJH(dataById.MMKGGBLDOPP[i]) || Singleton<NAPNGFEDADM>.Instance.BPAEGBEKECN(dataById.MMKGGBLDOPP[i]))
				{
					return true;
				}
				break;
			case 4u:
				if (Singleton<BPEPFPEMNPD>.Instance.CHBHOPHEGHL(ADMOHHHBPKL.DarkZone, dataById.MMKGGBLDOPP[i]))
				{
					return true;
				}
				break;
			case 7u:
			{
				OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(dataById.MMKGGBLDOPP[i], NOFFPLPFIDD: false);
				if (oJKLJBHFLLF != null && oJKLJBHFLLF.IGAHIEELFOG > 0)
				{
					return true;
				}
				if (Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB != null && Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.IHCHOJFOAAJ == dataById.MMKGGBLDOPP[i] && Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB != null && Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB.BFNMHCFDELN > JNPLIJFMHMB.eEmbattle)
				{
					return true;
				}
				if (FJMDKEKDLPJ() && CKLPGHHCDBH(JNPDINAFDHC))
				{
					return true;
				}
				break;
			}
			default:
				return true;
			}
		}
		return false;
	}

	public List<uint> JLGOAHODMPP(OLPOAGEFGMA EPCAPMFKLCA, string EFBNCCHMFCE)
	{
		List<uint> list = new List<uint>();
		List<uint> list2 = DMKJADKIIBF(EPCAPMFKLCA);
		for (int i = 0; i < list2.Count; i++)
		{
			if (LKPKEOCIFAI.PBOJFIFCADN.GetDataById(list2.get_Item(i)).MJCCJIAMGLI.EFBNCCHMFCE.Contains(EFBNCCHMFCE))
			{
				list.Add(list2.get_Item(i));
			}
		}
		return list;
	}

	private void IODCCDELAGL(NMNFNMJDPMI CBJNHMPKKCN)
	{
		if (CBJNHMPKKCN.IODAHIMIHPH != null)
		{
			LFBAIIJOAHG = CBJNHMPKKCN.IODAHIMIHPH.LMDLKCEBDEG;
		}
	}
}
