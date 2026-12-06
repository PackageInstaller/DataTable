using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using Sirenix.Utilities;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class MGAKAMGODCN : Singleton<MGAKAMGODCN>
{
	[CompilerGenerated]
	private sealed class NMFKHIDDDCB
	{
		public List<KCGABDGICPG> entranceDatasList;

		public NMFKHIDDDCB()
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

		internal int BECOCGFELMF(KCGABDGICPG a, KCGABDGICPG b)
		{
			return entranceDatasList.IndexOf(a).CompareTo(entranceDatasList.IndexOf(b));
		}
	}

	[CompilerGenerated]
	private sealed class BKFBHNFAMEG
	{
		public KCGABDGICPG activityEntranceData;

		public BKFBHNFAMEG()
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

	[CompilerGenerated]
	private sealed class PADMMPFDKNJ
	{
		public FIIHKPPPKLA _planData;

		public BKFBHNFAMEG CS_0024_003C_003E8__locals1;

		internal void ALINKOBAOAD(int no)
		{
			if (no == -1000001)
			{
				MFNFLIEADHP dataById = LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(CS_0024_003C_003E8__locals1.activityEntranceData.FNFIJGALEAC);
				if (dataById.IHKPHLFBMKJ.TryGetValue(22003u, out var value))
				{
					Singleton<LMAIIFAKIDH>.Instance.PIGPBHEECBL(CS_0024_003C_003E8__locals1.activityEntranceData.IHCHOJFOAAJ, dataById, _planData, value);
				}
			}
		}

		public PADMMPFDKNJ()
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

	[CompilerGenerated]
	private sealed class LEJGOAFLIGB
	{
		public Action onClickOkOrCancel;

		internal void HEJFGGHBMGD(object a)
		{
			onClickOkOrCancel?.Invoke();
		}

		public LEJGOAFLIGB()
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

	private uint NACLGHOJEKO;

	private long NLCMPDOMPOM;

	private uint BIDGNPHCIBI;

	private Dictionary<uint, uint> GIFFJMMOFHG = new Dictionary<uint, uint>();

	private Dictionary<uint, List<CNIHEGJDDHA>> PDAJICAKBOF = new Dictionary<uint, List<CNIHEGJDDHA>>();

	private RolePublicCmdData DINHIHIMFOH;

	private uint LNMNMOIPALG;

	public uint PFIEGGKPMHC = 311u;

	public uint LMMFPLDEKON = 312u;

	public uint DHCMCDLJKJA = 313u;

	public string CMHANDCODMN = "";

	public Dictionary<uint, uint> JFOEOGBDEEP = new Dictionary<uint, uint>();

	private uint FMMEEAPJMBC;

	private Dictionary<uint, int> MHLPDCGOJOA = new Dictionary<uint, int>();

	private Dictionary<uint, bool> KAPGNAFFMHB = new Dictionary<uint, bool>();

	public Dictionary<uint, List<uint>> JLAKEIPGGLL = new Dictionary<uint, List<uint>>();

	private Dictionary<uint, bool> JNJPOCGHFHA = new Dictionary<uint, bool>();

	public int AKBNDGNOHLH;

	public uint GCEFELMEABG;

	public uint MGIJMDIGAME;

	public Dictionary<uint, bool> AIKPNOKBBHO = new SerializedDictionary<uint, bool>();

	private List<KCGABDGICPG> PMONIPNLFCN = new List<KCGABDGICPG>();

	private Dictionary<uint, bool> MOMKEOBKFJD = new Dictionary<uint, bool>();

	private List<FIIHKPPPKLA> ICIIMHDKNDK = new List<FIIHKPPPKLA>();

	private AJKNCHEJGEA GOCJIBMENEG;

	public uint NJDKCLLEHIF;

	public uint BBKJLDMDLAG;

	public uint NDIMPHGKJCM()
	{
		return NACLGHOJEKO;
	}

	public uint EAGIIIIEIAJ(uint JBNLGMDCFFI)
	{
		if (JFOEOGBDEEP.ContainsKey(JBNLGMDCFFI))
		{
			return JFOEOGBDEEP.get_Item(JBNLGMDCFFI);
		}
		return 1u;
	}

	public int MAOALJBBGEO(int JBNLGMDCFFI)
	{
		return PlayerPrefs.GetInt(Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "ThemeChapterDiff" + JBNLGMDCFFI, -1);
	}

	public Color OCJEEOEEAOB(uint JBNLGMDCFFI)
	{
		string text = HDIKHCJBMOI(JBNLGMDCFFI)?.HDBEGMNEFPI;
		if (text == null)
		{
			return default;
		}
		return text.AHNBGHIEPGF();
	}

	public Sprite KEDLOEEKCBK(uint JBNLGMDCFFI)
	{
		string text = HDIKHCJBMOI(JBNLGMDCFFI)?.OKLGBAMIMPF;
		string lJOKKHADJFE = EGKOOHPDEEC(JBNLGMDCFFI) + "/" + text;
		return ELMBHNGLMGJ(lJOKKHADJFE);
	}

	public KGPJPBIOJOH COANLDPIBOE(uint KDABBICNPDJ)
	{
		if (JLAKEIPGGLL.Count == 0)
		{
			FPDJANCNKFI();
		}
		foreach (KeyValuePair<uint, List<uint>> item in JLAKEIPGGLL)
		{
			if (item.Value.Contains(KDABBICNPDJ))
			{
				return (KGPJPBIOJOH)item.Key;
			}
		}
		return KGPJPBIOJOH.None;
	}

	public Sprite NIJCGDBCLKC(uint JBNLGMDCFFI)
	{
		string text = HDIKHCJBMOI(JBNLGMDCFFI)?.EJADAOFCKPE;
		string lJOKKHADJFE = EGKOOHPDEEC(JBNLGMDCFFI) + "/" + text;
		return ELMBHNGLMGJ(lJOKKHADJFE);
	}

	public bool LIEJPDPJPNM(uint ELNBMEBDGKJ, MFNFLIEADHP DDOPJCOMBNL, uint PAPNJOHELJJ)
	{
		if (DDOPJCOMBNL == null)
		{
			return false;
		}
		foreach (KeyValuePair<uint, uint> item in DDOPJCOMBNL.IHKPHLFBMKJ)
		{
			uint key = item.Key;
			uint value = item.Value;
			switch (key)
			{
			case 2003u:
			{
				AAINJJBBNDM dataById4 = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(value);
				if (dataById4 != null)
				{
					int num5 = JOOBFFIAAOM(dataById4.PFINJNBFBFG, out var _);
					if (num5 == 1)
					{
						return false;
					}
					if (Singleton<ANLAMDLLMCM>.Instance.JDOCHIBBGDP(value) != 0)
					{
						return true;
					}
					bool flag3 = Singleton<MGBNOPPFPEK>.Instance.HMHAJAKMNKF(dataById4.AKJFLNJEBCF);
					if (((num5 == 0) & flag3) && ONBAMADCPKL(value) == -1)
					{
						return true;
					}
				}
				break;
			}
			case 2004u:
			{
				AAINJJBBNDM dataById2 = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(value);
				if (dataById2 == null)
				{
					break;
				}
				int num2 = JOOBFFIAAOM(dataById2.PFINJNBFBFG, out var _);
				if (num2 == 1)
				{
					return false;
				}
				if (Singleton<ANLAMDLLMCM>.Instance.JDOCHIBBGDP(value) != 0)
				{
					return true;
				}
				bool flag = Singleton<MGBNOPPFPEK>.Instance.HMHAJAKMNKF(dataById2.AKJFLNJEBCF);
				if (((num2 == 0) & flag) && ONBAMADCPKL(value) == -1)
				{
					return true;
				}
				bool flag2 = false;
				if (Singleton<FDBHFFLALCK>.Instance.PLDMAJBJMHD && DDOPJCOMBNL.IHKPHLFBMKJ.TryGetValue(11003u, out var value2))
				{
					OIJFLKHENML dataById3 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(value2);
					if (dataById3 != null && dataById3.FJOHFBDLKDH.Count > 2)
					{
						int num3 = Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(value2, MDNIILLFDAD: false, 0L);
						int num4 = dataById3.FJOHFBDLKDH[2];
						flag2 = num3 >= num4;
					}
				}
				if (flag2)
				{
					return true;
				}
				break;
			}
			case 2002u:
			{
				AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(value);
				if (dataById == null)
				{
					break;
				}
				int num = JOOBFFIAAOM(dataById.PFINJNBFBFG, out var _);
				if (!Singleton<MGBNOPPFPEK>.Instance.HMHAJAKMNKF(dataById.AKJFLNJEBCF) || num != 0)
				{
					break;
				}
				if (ONBAMADCPKL(value) == -1)
				{
					return true;
				}
				List<CNIHEGJDDHA> list = HOMJKCMHFCE.DDIKJJEAFPH(value, EPDPIGGHLGA: false);
				for (int i = 0; i < list.Count; i++)
				{
					if (!JHDOICONKEJ(list.get_Item(i), out var _) && HOBNOCBHMIM(list.get_Item(i).IHCHOJFOAAJ) < 0)
					{
						if (!MOMKEOBKFJD.ContainsKey(list.get_Item(i).IHCHOJFOAAJ))
						{
							MOMKEOBKFJD.Add(list.get_Item(i).IHCHOJFOAAJ, value: true);
						}
						return true;
					}
				}
				break;
			}
			}
		}
		uint bOMMPOGHGMC = DGIPNOEPILJ(ELNBMEBDGKJ, PAOHBBIKMBI.MainTask);
		return DKOLPJCAEKI(bOMMPOGHGMC);
	}

	public void OCBOJADGCML(uint JBNLGMDCFFI)
	{
		FMMEEAPJMBC = JBNLGMDCFFI;
	}

	public Color BDBFNGGBJDI(uint JBNLGMDCFFI)
	{
		string text = HDIKHCJBMOI(JBNLGMDCFFI)?.DFLMMOIBGGK;
		if (text == null)
		{
			return default;
		}
		return text.AHNBGHIEPGF();
	}

	public void EDBKGGKDFAC(MaskableGraphic EAPNOODLPDG, List<LANLKNFDMKP> HMJEBGCBKHD, int JFDBEBMJNEE)
	{
		JFDBEBMJNEE--;
		if (HMJEBGCBKHD != null && HMJEBGCBKHD.Count > JFDBEBMJNEE)
		{
			LANLKNFDMKP lANLKNFDMKP = HMJEBGCBKHD.get_Item(JFDBEBMJNEE);
			if (!string.IsNullOrEmpty(lANLKNFDMKP.DEMILDDLMBN))
			{
				Color color = BJELBPNBMGF.JPDCCPKBBJJ(lANLKNFDMKP.DEMILDDLMBN);
				color.a = EAPNOODLPDG.color.a;
				EAPNOODLPDG.color = color;
			}
		}
	}

	public int ICBMEGOGAGN(CNIHEGJDDHA DOIHOGIHGIF, out string EHLKBLKIECO)
	{
		EHLKBLKIECO = null;
		AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(DOIHOGIHGIF.DDEBGGPJONC);
		if (dataById == null)
		{
			return 0;
		}
		FIIHKPPPKLA dataById2 = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(dataById.JCBIJCJMMHJ);
		if (dataById2 == null)
		{
			return 0;
		}
		int result = KCCKGBBLIHM(dataById2.PJGLDKEOBNI, DOIHOGIHGIF.GMKPBCPJMOO * 60);
		EHLKBLKIECO = NJLJGIPKOMP.DPNHHMCGAOC(dataById2.PJGLDKEOBNI + DOIHOGIHGIF.GMKPBCPJMOO * 60);
		return result;
	}

	public void OGFOIHOOLAM(uint JBNLGMDCFFI)
	{
		List<CNIHEGJDDHA> list = HOMJKCMHFCE.DDIKJJEAFPH(JBNLGMDCFFI, EPDPIGGHLGA: false);
		for (int i = 0; i < list.Count; i++)
		{
			if (!JHDOICONKEJ(list.get_Item(i), out var _) && HOBNOCBHMIM(list.get_Item(i).IHCHOJFOAAJ) < 0)
			{
				if (!MOMKEOBKFJD.ContainsKey(list.get_Item(i).IHCHOJFOAAJ))
				{
					MOMKEOBKFJD.Add(list.get_Item(i).IHCHOJFOAAJ, value: false);
				}
				else
				{
					MOMKEOBKFJD.set_Item(list.get_Item(i).IHCHOJFOAAJ, false);
				}
				PKOGOBHKLEB(list.get_Item(i).IHCHOJFOAAJ, 1);
			}
		}
	}

	public uint ALHMNHBAOBG(uint JBNLGMDCFFI)
	{
		uint result = 1u;
		AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(JBNLGMDCFFI);
		if (dataById == null)
		{
			return result;
		}
		FIIHKPPPKLA dataById2 = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(dataById.JCBIJCJMMHJ);
		if (dataById2 == null)
		{
			return result;
		}
		if (NLCMPDOMPOM >= dataById2.DPNEGCDHJHI)
		{
			result = 2u;
		}
		return result;
	}

	public KCGABDGICPG LLMDBLIPCGK(uint BBADBPKMNDA)
	{
		DALANANJKPD dataById = LKPKEOCIFAI.FHBIFFBLIIF.GetDataById(BBADBPKMNDA);
		if (dataById == null)
		{
			return null;
		}
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		for (int i = 0; i < dataById.DJLAMPPNPGE.Count; i++)
		{
			KCGABDGICPG dataById2 = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(dataById.DJLAMPPNPGE[i]);
			if (dataById2 != null)
			{
				FIIHKPPPKLA dataById3 = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(dataById2.JCBIJCJMMHJ);
				if (dataById3 != null && num >= dataById3.PJGLDKEOBNI && num <= dataById3.DPNEGCDHJHI)
				{
					return dataById2;
				}
			}
		}
		return null;
	}

	public uint IJIOKNOKAJE(uint DJNFMGONDPM)
	{
		return DGIPNOEPILJ(DJNFMGONDPM, PAOHBBIKMBI.ActivityDungeon);
	}

	public string EGKOOHPDEEC(uint JBNLGMDCFFI)
	{
		return HDIKHCJBMOI(JBNLGMDCFFI)?.CLPIBAHMDDP ?? "Jiangyu";
	}

	public Sprite KOANKFLBOGJ(uint JBNLGMDCFFI)
	{
		string text = HDIKHCJBMOI(JBNLGMDCFFI)?.GDPCINALCGG;
		string lJOKKHADJFE = EGKOOHPDEEC(JBNLGMDCFFI) + "/" + text;
		return ELMBHNGLMGJ(lJOKKHADJFE);
	}

	public void FHCPAFPKBPH(uint JBNLGMDCFFI, bool IMBDBDFDNLH)
	{
		KAPGNAFFMHB.set_Item(JBNLGMDCFFI, IMBDBDFDNLH);
	}

	public string DBOHBLJILEI(uint JBNLGMDCFFI)
	{
		return LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(JBNLGMDCFFI)?.LOFOELMBDBM.EFBNCCHMFCE;
	}

	public uint CILNJKCKOMM(uint KDABBICNPDJ)
	{
		if (KDABBICNPDJ != 0)
		{
			for (int i = 0; i < LKPKEOCIFAI.FHBIFFBLIIF.Count; i++)
			{
				DALANANJKPD dALANANJKPD = LKPKEOCIFAI.FHBIFFBLIIF[i];
				foreach (uint item in dALANANJKPD.DJLAMPPNPGE)
				{
					if (item == KDABBICNPDJ)
					{
						return dALANANJKPD.IHCHOJFOAAJ;
					}
				}
			}
		}
		return 0u;
	}

	public bool KNDNHHNOGIO(uint JBNLGMDCFFI = 0u)
	{
		uint num = FAFJMKCKEHK(2u, 3001u);
		if (num != 0 && !Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(num))
		{
			return false;
		}
		string GHCHGFLLMFF = "";
		if (JBNLGMDCFFI == 0)
		{
			IKGAFMPCJGI dataById = LKPKEOCIFAI.FAANMFFIKHM.GetDataById(5L);
			if (dataById == null)
			{
				return false;
			}
			for (int i = 0; i < dataById.GMEBEJJFBAI.Count; i++)
			{
				if (!HOMJKCMHFCE.LCKCNCHCODK(dataById.GMEBEJJFBAI[i], HOMJKCMHFCE.AMIMOHLAOML.Chapter))
				{
					continue;
				}
				AAINJJBBNDM dataById2 = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(dataById.GMEBEJJFBAI[i], ignoreEmpty: true);
				if (Singleton<FDBHFFLALCK>.Instance.NGHNMOEKMHN(dataById2.PFINJNBFBFG, out GHCHGFLLMFF) == -1)
				{
					continue;
				}
				List<AAINJJBBNDM> list = dataById2.BIPPGFMJDIN();
				for (int j = 0; j < list.Count; j++)
				{
					if (Singleton<ANLAMDLLMCM>.Instance.JDOCHIBBGDP(list.get_Item(j).IHCHOJFOAAJ) != 0 || Singleton<MGAKAMGODCN>.Instance.LHFLOLMCGLG(list.get_Item(j).IHCHOJFOAAJ, null, null, HIHEFJJNAHF: true))
					{
						return true;
					}
				}
			}
		}
		else
		{
			if (!HOMJKCMHFCE.LCKCNCHCODK(JBNLGMDCFFI, HOMJKCMHFCE.AMIMOHLAOML.Chapter))
			{
				return false;
			}
			AAINJJBBNDM dataById3 = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(JBNLGMDCFFI, ignoreEmpty: true);
			if (Singleton<FDBHFFLALCK>.Instance.NGHNMOEKMHN(dataById3.PFINJNBFBFG, out GHCHGFLLMFF) != -1)
			{
				List<AAINJJBBNDM> list2 = dataById3.BIPPGFMJDIN();
				for (int k = 0; k < list2.Count; k++)
				{
					if (Singleton<ANLAMDLLMCM>.Instance.JDOCHIBBGDP(list2.get_Item(k).IHCHOJFOAAJ) != 0 || LHFLOLMCGLG(list2.get_Item(k).IHCHOJFOAAJ, null, null, HIHEFJJNAHF: true))
					{
						return true;
					}
				}
			}
		}
		if (PHLCHDNBAPN() < 0)
		{
			return true;
		}
		return false;
	}

	public uint JPMJIGADIGA()
	{
		return BIDGNPHCIBI;
	}

	public Sprite PLKJCDEFLCN(uint JBNLGMDCFFI)
	{
		string text = HDIKHCJBMOI(JBNLGMDCFFI)?.EKOJMFCDMAD;
		string lJOKKHADJFE = EGKOOHPDEEC(JBNLGMDCFFI) + "/" + text;
		return ELMBHNGLMGJ(lJOKKHADJFE);
	}

	public bool CKPBGGPCMFC(uint PAPNJOHELJJ)
	{
		HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(PAPNJOHELJJ);
		if (dataById == null)
		{
			return false;
		}
		return Singleton<KMGAMKPNMOB>.Instance.PPDCBHLDMGC(dataById);
	}

	public List<uint> DFEGCHPIHBH(uint BBADBPKMNDA)
	{
		if (JLAKEIPGGLL.Count == 0)
		{
			FPDJANCNKFI();
		}
		if (JLAKEIPGGLL.ContainsKey(BBADBPKMNDA))
		{
			return JLAKEIPGGLL.get_Item(BBADBPKMNDA);
		}
		return null;
	}

	public Color EIEMGDGIFBL(uint JBNLGMDCFFI)
	{
		string text = HDIKHCJBMOI(JBNLGMDCFFI)?.IJCGENKGMAE;
		if (text == null)
		{
			return default;
		}
		return text.AHNBGHIEPGF();
	}

	public int PHLCHDNBAPN()
	{
		return PlayerPrefs.GetInt(Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "ThemeActivityFinish", -1);
	}

	public uint DFONBLHDGMM()
	{
		return LNMNMOIPALG;
	}

	public bool JOOBFFIAAOM(uint OAENJCJJELG)
	{
		string GHCHGFLLMFF;
		return Singleton<FDBHFFLALCK>.Instance.NGHNMOEKMHN(OAENJCJJELG, out GHCHGFLLMFF) == 0;
	}

	public Sprite DBDMKEMDLKI(uint JBNLGMDCFFI)
	{
		string text = HDIKHCJBMOI(JBNLGMDCFFI)?.HAFNGEKNEHI;
		string lJOKKHADJFE = EGKOOHPDEEC(JBNLGMDCFFI) + "/" + text;
		return ELMBHNGLMGJ(lJOKKHADJFE);
	}

	public void PKOGOBHKLEB(uint PAPNJOHELJJ, int IMBDBDFDNLH)
	{
		PlayerPrefs.SetInt(Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "ChallengeStageUnLock" + PAPNJOHELJJ, IMBDBDFDNLH);
	}

	public int KCCKGBBLIHM(long IMLCKNJCCOI, uint EEDJKGBKIAG)
	{
		_ = -92;
		/*Error near IL_0002: Invalid branch target*/;
	}

	public void PBGFKNJFALI(uint JBNLGMDCFFI, int IMBDBDFDNLH)
	{
		PlayerPrefs.SetInt(Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "ThemeChapterOpen" + JBNLGMDCFFI, IMBDBDFDNLH);
	}

	public bool LBCGMCHNNDE(uint DJNFMGONDPM)
	{
		if (LKPKEOCIFAI.FHBIFFBLIIF.GetDataById(DJNFMGONDPM).DAJEJNAGDLM != 0)
		{
			return true;
		}
		return false;
	}

	public bool FNFEACBCPCM(uint KFIAGMMNHNG)
	{
		KCGABDGICPG dataById = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(KFIAGMMNHNG);
		if (dataById == null)
		{
			return false;
		}
		string GHCHGFLLMFF;
		return Singleton<FDBHFFLALCK>.Instance.NGHNMOEKMHN(dataById.PFINJNBFBFG, out GHCHGFLLMFF) == 0;
	}

	public bool KPMIPLLDNIL(uint IHKNFMPMKKJ, uint HLFBECJGMPA)
	{
		FIIHKPPPKLA dataById = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(IHKNFMPMKKJ, ignoreEmpty: true);
		if (dataById == null)
		{
			return false;
		}
		List<CNIHEGJDDHA> list = HOMJKCMHFCE.DDIKJJEAFPH(HLFBECJGMPA, EPDPIGGHLGA: false, LBOHAHPMCJI: true);
		for (int i = 0; i < list.Count; i++)
		{
			OJKLJBHFLLF oJKLJBHFLLF = Singleton<ANLAMDLLMCM>.Instance.CJFEDHMKPEP(list.get_Item(i).AKLDKDNDKIP);
			if (oJKLJBHFLLF != null)
			{
				_ = oJKLJBHFLLF.IGAHIEELFOG;
				if (oJKLJBHFLLF.IGAHIEELFOG >= dataById.PJGLDKEOBNI && oJKLJBHFLLF.IGAHIEELFOG < dataById.DPNEGCDHJHI)
				{
					return true;
				}
			}
		}
		return false;
	}

	public GameObject KIDAGELIKBP(uint JBNLGMDCFFI, Transform NMMILDIJDLE)
	{
		string text = HDIKHCJBMOI(JBNLGMDCFFI)?.MHAMBKMDHIA ?? "ActivityThemeBChapterPanelBg";
		return DKHODDEONKL.GHHMGPGKEBD("Assets/_UI/story/ActivityTheme_B/Bg/" + EGKOOHPDEEC(JBNLGMDCFFI) + "/" + text + ".prefab", NMMILDIJDLE);
	}

	public Sprite FLAOAHHGJAB(uint JBNLGMDCFFI)
	{
		string text = HDIKHCJBMOI(JBNLGMDCFFI)?.HJIPLFOPEAG;
		string lJOKKHADJFE = EGKOOHPDEEC(JBNLGMDCFFI) + "/" + text;
		return ELMBHNGLMGJ(lJOKKHADJFE);
	}

	public void MKPLCENMLFM(uint JFDBEBMJNEE)
	{
		LNMNMOIPALG = JFDBEBMJNEE;
	}

	public Sprite BPGIJAPDMJL(uint JBNLGMDCFFI)
	{
		string text = HDIKHCJBMOI(JBNLGMDCFFI)?.CGCLGFOBFOF;
		string lJOKKHADJFE = EGKOOHPDEEC(JBNLGMDCFFI) + "/" + text;
		return ELMBHNGLMGJ(lJOKKHADJFE);
	}

	public uint AIBDMPGOIEC(uint JBNLGMDCFFI)
	{
		if (GIFFJMMOFHG.ContainsKey(JBNLGMDCFFI))
		{
			return GIFFJMMOFHG.get_Item(JBNLGMDCFFI);
		}
		return 0u;
	}

	public Color DPKHKDDNNIL(uint JBNLGMDCFFI)
	{
		string text = HDIKHCJBMOI(JBNLGMDCFFI)?.DBGGEEEDBLA;
		if (text == null)
		{
			return default;
		}
		return text.AHNBGHIEPGF();
	}

	public Sprite KGCBFNPFHDO(uint JBNLGMDCFFI)
	{
		string text = HDIKHCJBMOI(JBNLGMDCFFI)?.KFNLHODPNDG;
		string lJOKKHADJFE = EGKOOHPDEEC(JBNLGMDCFFI) + "/" + text;
		return ELMBHNGLMGJ(lJOKKHADJFE);
	}

	public int KDCJOIJNGPC(uint JBNLGMDCFFI)
	{
		return LKPKEOCIFAI.DHOMDOHFFCD.GetDataById(JBNLGMDCFFI)?.BJHIGAPDGBP.Count ?? 0;
	}

	public void FNIPIOPDMIG(HNOIJIAPLAD DMLAAAJAFLL)
	{
		CNIHEGJDDHA dataById = LKPKEOCIFAI.JFCAOAOGKMG.GetDataById(DMLAAAJAFLL.IHCHOJFOAAJ, ignoreEmpty: true);
		if (dataById != null)
		{
			AAINJJBBNDM dataById2 = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(dataById.MGKMNPILIHJ, ignoreEmpty: true);
			if (dataById2 != null && (dataById2.PAPJDGEPNMB == 3 || dataById2.PAPJDGEPNMB == 4))
			{
				GIFFJMMOFHG.set_Item(dataById2.MGKMNPILIHJ, DMLAAAJAFLL.BJHIGAPDGBP);
				KAPGNAFFMHB.set_Item(dataById2.MGKMNPILIHJ, true);
			}
		}
	}

	public void FPDJANCNKFI()
	{
		JLAKEIPGGLL.Clear();
		for (int i = 0; i < LKPKEOCIFAI.FHBIFFBLIIF.Count; i++)
		{
			DALANANJKPD dALANANJKPD = LKPKEOCIFAI.FHBIFFBLIIF[i];
			JLAKEIPGGLL.set_Item(dALANANJKPD.IHCHOJFOAAJ, new List<uint>());
			for (int j = 0; j < dALANANJKPD.DJLAMPPNPGE.Count; j++)
			{
				JLAKEIPGGLL.get_Item(dALANANJKPD.IHCHOJFOAAJ).Add(dALANANJKPD.DJLAMPPNPGE[j]);
			}
		}
	}

	public Sprite JIACEAKKNHH(uint JBNLGMDCFFI)
	{
		string text = HDIKHCJBMOI(JBNLGMDCFFI)?.NFAPGCKMJAO;
		string lJOKKHADJFE = EGKOOHPDEEC(JBNLGMDCFFI) + "/" + text;
		return ELMBHNGLMGJ(lJOKKHADJFE);
	}

	public string NHMLMIGCNKF(uint JBNLGMDCFFI)
	{
		return LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(JBNLGMDCFFI)?.DDBPIHKDGCM.EFBNCCHMFCE;
	}

	public Color OMPHGDGOMJA(uint JBNLGMDCFFI)
	{
		string text = HDIKHCJBMOI(JBNLGMDCFFI)?.LJIHBHEFEFA;
		if (text == null)
		{
			return default;
		}
		return text.AHNBGHIEPGF();
	}

	private void DGHOOJPNBPD()
	{
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		for (int num2 = ICIIMHDKNDK.Count - 1; num2 >= 0; num2--)
		{
			FIIHKPPPKLA fIIHKPPPKLA = ICIIMHDKNDK.get_Item(num2);
			if (num < fIIHKPPPKLA.EFEEKGFGNAF() || num >= fIIHKPPPKLA.COCEFBFAFOA())
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(OCCHHEPOCNL.ActivityEnd, fIIHKPPPKLA, null);
				if (fIIHKPPPKLA.HBGJFAHPLDI == EAOCDGOHLLM.PlanFunctionActivityThematic)
				{
					uint num3 = ((fIIHKPPPKLA.FJOHFBDLKDH.Count > 0) ? fIIHKPPPKLA.FJOHFBDLKDH[0] : 0u);
					Singleton<MessageSystemEx>.Instance.SendMessage(OCCHHEPOCNL.ThemeActivityEnd, fIIHKPPPKLA, num3);
				}
				else if (fIIHKPPPKLA.HBGJFAHPLDI == EAOCDGOHLLM.PlanFunctionActivitySubmodule)
				{
					uint result = 0u;
					uint result2 = 0u;
					if (!string.IsNullOrEmpty(fIIHKPPPKLA.LGOIJLLEAIE))
					{
						string[] array = fIIHKPPPKLA.LGOIJLLEAIE.Split(':');
						if (array.Length != 0)
						{
							uint.TryParse(array[0], out result);
						}
						if (array.Length > 1)
						{
							uint.TryParse(array[1], out result2);
						}
					}
					Singleton<MessageSystemEx>.Instance.SendMessage(OCCHHEPOCNL.ThemeActivitySubmoduleEnd, fIIHKPPPKLA, new uint[2] { result, result2 });
				}
				ICIIMHDKNDK.RemoveAt(num2);
			}
		}
	}

	private void HPMKHHBEEJC()
	{
		if (PMONIPNLFCN == null || PMONIPNLFCN.Count == 0)
		{
			return;
		}
		for (int i = 0; i < PMONIPNLFCN.Count; i++)
		{
			FIIHKPPPKLA dataById = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(PMONIPNLFCN.get_Item(i).JCBIJCJMMHJ);
			if (dataById != null && DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= dataById.DPNEGCDHJHI)
			{
				PMONIPNLFCN.RemoveAt(i);
			}
		}
	}

	public bool CJDNMIEOKCN(uint IMMJDDPMPDO, KGPJPBIOJOH PAPJDGEPNMB)
	{
		if (JLAKEIPGGLL.Count == 0 || !JLAKEIPGGLL.ContainsKey(IMMJDDPMPDO))
		{
			FPDJANCNKFI();
		}
		DALANANJKPD dataById = LKPKEOCIFAI.FHBIFFBLIIF.GetDataById(IMMJDDPMPDO);
		foreach (KeyValuePair<uint, List<uint>> item in JLAKEIPGGLL)
		{
			if (dataById.FOPMADAGIDE.Count > 0 && item.Value.Contains(dataById.FOPMADAGIDE[0]) && item.Key == (uint)PAPJDGEPNMB)
			{
				return true;
			}
		}
		return false;
	}

	public uint DGIPNOEPILJ(uint BBADBPKMNDA, PAOHBBIKMBI PAPJDGEPNMB)
	{
		DALANANJKPD dataById = LKPKEOCIFAI.FHBIFFBLIIF.GetDataById(BBADBPKMNDA);
		if (dataById == null)
		{
			return 0u;
		}
		DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		for (int i = 0; i < dataById.DJLAMPPNPGE.Count; i++)
		{
			KCGABDGICPG dataById2 = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(dataById.DJLAMPPNPGE[i]);
			if (dataById2 == null)
			{
				continue;
			}
			MFNFLIEADHP dataById3 = LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(dataById2.FNFIJGALEAC);
			if (dataById3 == null)
			{
				continue;
			}
			foreach (KeyValuePair<uint, uint> item in dataById3.IHKPHLFBMKJ)
			{
				if (item.Key.Equals((uint)PAPJDGEPNMB))
				{
					return item.Value;
				}
			}
		}
		return 0u;
	}

	public void JBKGPCBHHIM(int IMBDBDFDNLH)
	{
		PlayerPrefs.SetInt(Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "ThemeActivityFinish", IMBDBDFDNLH);
	}

	public int OHOCEAENMAO()
	{
		int num = 3;
		uint num2 = FAFJMKCKEHK(1u, 1u);
		if (num2 != 0 && !Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(num2))
		{
			return num;
		}
		if (Singleton<LCHCJLPEHJI>.Instance.CDCOLGGJPLI())
		{
			num = 1;
		}
		List<uint> list = Singleton<LCHCJLPEHJI>.Instance.GMAAPHPKCEL();
		for (int i = 0; i < list.Count; i++)
		{
			if (JLGFPBMFODC(list.get_Item(i), 1u) || JLGFPBMFODC(list.get_Item(i), 2u) || JLGFPBMFODC(list.get_Item(i), 3u))
			{
				num = 1;
				break;
			}
		}
		if (num != 1)
		{
			List<KCGABDGICPG> list2 = Singleton<LCHCJLPEHJI>.Instance.PFBMKBOEJLI();
			if (list2 != null && list2.Count > 0)
			{
				num = 2;
			}
		}
		return num;
	}

	public bool MKFCKDOBIEJ(uint IPOPMAMCKGL)
	{
		CNIHEGJDDHA dataById = LKPKEOCIFAI.JFCAOAOGKMG.GetDataById(IPOPMAMCKGL);
		if (dataById == null)
		{
			return true;
		}
		if (dataById.FHGHOBHELNK.Count == 0)
		{
			return true;
		}
		int num = 0;
		for (int i = 0; i < dataById.FHGHOBHELNK.Count; i++)
		{
			OJKLJBHFLLF oJKLJBHFLLF = Singleton<ANLAMDLLMCM>.Instance.CJFEDHMKPEP(dataById.FHGHOBHELNK[i]);
			if (oJKLJBHFLLF != null && oJKLJBHFLLF.IGAHIEELFOG > 0)
			{
				num++;
			}
		}
		return num >= dataById.FHGHOBHELNK.Count;
	}

	public uint FAFJMKCKEHK(uint PAPJDGEPNMB, uint FJHKJINAEOI)
	{
		uint result = 0u;
		if (PAPJDGEPNMB == 1)
		{
			DALANANJKPD dataById = LKPKEOCIFAI.FHBIFFBLIIF.GetDataById(FJHKJINAEOI);
			if (dataById != null)
			{
				result = dataById.MIGCHIKPBIL;
			}
		}
		else
		{
			AAINJJBBNDM dataById2 = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(FJHKJINAEOI);
			if (dataById2 != null && dataById2.AKJFLNJEBCF.Count > 0)
			{
				result = dataById2.AKJFLNJEBCF[0];
			}
		}
		return result;
	}

	public int ONBAMADCPKL(uint JBNLGMDCFFI)
	{
		return PlayerPrefs.GetInt(Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "ThemeChapterOpen" + JBNLGMDCFFI, -1);
	}

	public bool DKOLPJCAEKI(uint BOMMPOGHGMC)
	{
		Dictionary<uint, List<KBNGIGGAEGA>> dictionary = CDMEOKNKGAA(BOMMPOGHGMC);
		if (dictionary == null)
		{
			return false;
		}
		foreach (KeyValuePair<uint, List<KBNGIGGAEGA>> item in dictionary)
		{
			foreach (KBNGIGGAEGA item2 in item.Value)
			{
				if (!Singleton<JIOGEJPBIEP>.Instance.PFFEHNLGLAG(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ActivityMainTask, item2.IHCHOJFOAAJ) && Singleton<JIOGEJPBIEP>.Instance.PJJEOBAKIAN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ActivityMainTask, item2.IHCHOJFOAAJ))
				{
					return true;
				}
			}
		}
		return false;
	}

	public void HIEEPMPIBJD()
	{
		MPCNKJNKGOL();
	}

	public bool NHMNDCHHJOE(uint IPOPMAMCKGL)
	{
		CNIHEGJDDHA dataById = LKPKEOCIFAI.JFCAOAOGKMG.GetDataById(IPOPMAMCKGL);
		if (dataById == null)
		{
			return false;
		}
		if (dataById.FHGHOBHELNK.Count == 0)
		{
			OJKLJBHFLLF oJKLJBHFLLF = Singleton<ANLAMDLLMCM>.Instance.CJFEDHMKPEP(IPOPMAMCKGL);
			if (oJKLJBHFLLF == null)
			{
				return false;
			}
			return oJKLJBHFLLF.IGAHIEELFOG > 0;
		}
		int num = 0;
		for (int i = 0; i < dataById.FHGHOBHELNK.Count; i++)
		{
			OJKLJBHFLLF oJKLJBHFLLF2 = Singleton<ANLAMDLLMCM>.Instance.CJFEDHMKPEP(dataById.FHGHOBHELNK[i]);
			if (oJKLJBHFLLF2 != null && oJKLJBHFLLF2.IGAHIEELFOG > 0)
			{
				num++;
			}
		}
		return num >= dataById.FHGHOBHELNK.Count;
	}

	public bool PCJLOLDIPKF(uint JBNLGMDCFFI)
	{
		List<CNIHEGJDDHA> list = HOMJKCMHFCE.DDIKJJEAFPH(JBNLGMDCFFI, EPDPIGGHLGA: false);
		for (int i = 0; i < list.Count; i++)
		{
			if (!JHDOICONKEJ(list.get_Item(i), out var _) && HOBNOCBHMIM(list.get_Item(i).IHCHOJFOAAJ) < 0)
			{
				if (!MOMKEOBKFJD.ContainsKey(list.get_Item(i).IHCHOJFOAAJ))
				{
					MOMKEOBKFJD.Add(list.get_Item(i).IHCHOJFOAAJ, value: true);
				}
				return true;
			}
		}
		return false;
	}

	public Sprite DDAIAJAHPMJ(uint JBNLGMDCFFI)
	{
		string text = HDIKHCJBMOI(JBNLGMDCFFI)?.AECOGGPLFIH;
		string lJOKKHADJFE = EGKOOHPDEEC(JBNLGMDCFFI) + "/" + text;
		return ELMBHNGLMGJ(lJOKKHADJFE);
	}

	public Sprite JJECPCLCNEK(uint JBNLGMDCFFI)
	{
		string text = HDIKHCJBMOI(JBNLGMDCFFI)?.BBGMANCCPBG;
		string lJOKKHADJFE = EGKOOHPDEEC(JBNLGMDCFFI) + "/" + text;
		return ELMBHNGLMGJ(lJOKKHADJFE);
	}

	public Sprite JMJEONFCPHK(uint JBNLGMDCFFI)
	{
		string text = HDIKHCJBMOI(JBNLGMDCFFI)?.BHDHJGLHGBB;
		string lJOKKHADJFE = EGKOOHPDEEC(JBNLGMDCFFI) + "/" + text;
		return ELMBHNGLMGJ(lJOKKHADJFE);
	}

	public Dictionary<uint, List<KBNGIGGAEGA>> CDMEOKNKGAA(uint BOMMPOGHGMC)
	{
		HEGFJPLFOLM dataById = LKPKEOCIFAI.HGCADPLBKDD.GetDataById(BOMMPOGHGMC);
		if (dataById == null)
		{
			return null;
		}
		Dictionary<uint, List<KBNGIGGAEGA>> dictionary = new Dictionary<uint, List<KBNGIGGAEGA>>();
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			KBNGIGGAEGA dataById2 = LKPKEOCIFAI.NIEDIGONDNK.GetDataById(item);
			if (dataById2 != null)
			{
				if (!dictionary.ContainsKey(dataById2.LCHEENAAGGA))
				{
					dictionary.Add(dataById2.LCHEENAAGGA, new List<KBNGIGGAEGA>());
				}
				dictionary.get_Item(dataById2.LCHEENAAGGA).Add(dataById2);
			}
		}
		return dictionary;
	}

	public void CHKGNKBGGJK(uint JBNLGMDCFFI, bool OELOHJPHLGD = false)
	{
		AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(JBNLGMDCFFI);
		if (dataById == null)
		{
			return;
		}
		IKGAFMPCJGI dataById2 = LKPKEOCIFAI.FAANMFFIKHM.GetDataById(5L);
		uint num = 0u;
		for (int i = 0; i < dataById2.GILKJABBCCK.Count; i++)
		{
			if (dataById2.GILKJABBCCK[i] == JBNLGMDCFFI)
			{
				num = dataById2.FCOKPLKDGLF[i];
				break;
			}
		}
		FIIHKPPPKLA dataById3 = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(dataById.PFINJNBFBFG, ignoreEmpty: true);
		if (dataById3 != null)
		{
			long num2 = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			if (num2 >= dataById3.PJGLDKEOBNI && num2 < dataById3.DPNEGCDHJHI)
			{
				GCEFELMEABG = JBNLGMDCFFI;
				DALANANJKPD dataById4 = LKPKEOCIFAI.FHBIFFBLIIF.GetDataById(num);
				KCGABDGICPG dataById5 = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(dataById4.FOPMADAGIDE[0], ignoreEmpty: true);
				MFNFLIEADHP dataById6 = LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(dataById5.FNFIJGALEAC, ignoreEmpty: true);
				FHDOAHMDBEJ.JFPNPECLGFM lCHDHKPOFMB = new FHDOAHMDBEJ.JFPNPECLGFM(OBIFHDEBLBB: true, dataById.PFINJNBFBFG, num, dataById6, OELOHJPHLGD);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIActivityThemeBChapterPanel, lCHDHKPOFMB);
			}
		}
	}

	public bool LHFLOLMCGLG(uint JBNLGMDCFFI, KCGABDGICPG LCKIJLBGJKO = null, MFNFLIEADHP DDOPJCOMBNL = null, bool HIHEFJJNAHF = false)
	{
		if (LCKIJLBGJKO != null)
		{
			if (!Singleton<LCHCJLPEHJI>.Instance.PDLINEKPMDL(LCKIJLBGJKO.BJHIGAPDGBP))
			{
				return false;
			}
			if (DDOPJCOMBNL.HOADMGEFGNP.TryGetValue(2003u, out var value))
			{
				long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
				FIIHKPPPKLA dataById = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(value);
				if (dataById == null)
				{
					return false;
				}
				if (num < dataById.INGKKACELNO || num > dataById.ONICPOLHFEP)
				{
					return false;
				}
			}
		}
		List<CNIHEGJDDHA> list = new List<CNIHEGJDDHA>();
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.DHOMDOHFFCD.GetDataById(JBNLGMDCFFI)?.BJHIGAPDGBP;
		if ((repeatedField == null) & HIHEFJJNAHF)
		{
			AAINJJBBNDM dataById2 = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(JBNLGMDCFFI);
			repeatedField = LKPKEOCIFAI.DHOMDOHFFCD.GetDataById(dataById2.EKHBJHLEMNL)?.BJHIGAPDGBP;
		}
		if (repeatedField != null)
		{
			repeatedField.Sort();
			for (int i = 0; i < repeatedField.Count; i++)
			{
				CNIHEGJDDHA dataById3 = LKPKEOCIFAI.JFCAOAOGKMG.GetDataById(repeatedField[i]);
				if (dataById3.PAPJDGEPNMB == 12)
				{
					list.Add(dataById3);
				}
			}
		}
		bool result = false;
		for (int j = 0; j < list.Count; j++)
		{
			OJKLJBHFLLF oJKLJBHFLLF = Singleton<ANLAMDLLMCM>.Instance.CJFEDHMKPEP(list.get_Item(j).IHCHOJFOAAJ);
			if (oJKLJBHFLLF != null && (oJKLJBHFLLF == null || oJKLJBHFLLF.IGAHIEELFOG > 0))
			{
				continue;
			}
			bool flag = true;
			for (int k = 0; k < list.get_Item(j).FHGHOBHELNK.Count; k++)
			{
				OJKLJBHFLLF oJKLJBHFLLF2 = Singleton<ANLAMDLLMCM>.Instance.CJFEDHMKPEP(list.get_Item(j).FHGHOBHELNK[k]);
				if (oJKLJBHFLLF2 == null)
				{
					flag = false;
				}
				else if (oJKLJBHFLLF2.IGAHIEELFOG <= 0)
				{
					flag = false;
				}
			}
			if (flag)
			{
				result = flag;
				break;
			}
		}
		return result;
	}

	public uint JLNAMOOJPEM(uint CHKEMPKIOCP, uint HOGCFNNGDGE)
	{
		uint result = 0u;
		uint num = 0u;
		for (int i = 0; i < LKPKEOCIFAI.ACLKNDNHHOK.Count; i++)
		{
			MFNFLIEADHP mFNFLIEADHP = LKPKEOCIFAI.ACLKNDNHHOK[i];
			bool flag = false;
			foreach (KeyValuePair<uint, uint> item in mFNFLIEADHP.IHKPHLFBMKJ)
			{
				if (item.Key == CHKEMPKIOCP && item.Value == HOGCFNNGDGE)
				{
					num = mFNFLIEADHP.IHCHOJFOAAJ;
					flag = true;
					break;
				}
			}
			if (flag)
			{
				break;
			}
		}
		if (num != 0)
		{
			for (int j = 0; j < LKPKEOCIFAI.JLFLFIOBJGF.Count; j++)
			{
				if (LKPKEOCIFAI.JLFLFIOBJGF[j].FNFIJGALEAC == num)
				{
					result = LKPKEOCIFAI.JLFLFIOBJGF[j].JCBIJCJMMHJ;
					break;
				}
			}
		}
		return result;
	}

	public Sprite HOBAPOKNDAA(uint JBNLGMDCFFI)
	{
		string text = HDIKHCJBMOI(JBNLGMDCFFI)?.HBHHIFPPGLL;
		string lJOKKHADJFE = EGKOOHPDEEC(JBNLGMDCFFI) + "/" + text;
		return ELMBHNGLMGJ(lJOKKHADJFE);
	}

	public bool JLGFPBMFODC(uint ELNBMEBDGKJ, uint PAPNJOHELJJ)
	{
		uint num = FAFJMKCKEHK(1u, 1u);
		if (num != 0 && !Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(num))
		{
			return false;
		}
		DALANANJKPD dataById = LKPKEOCIFAI.FHBIFFBLIIF.GetDataById(ELNBMEBDGKJ);
		if (dataById == null)
		{
			return false;
		}
		for (int i = 0; i < dataById.DJLAMPPNPGE.Count; i++)
		{
			KCGABDGICPG dataById2 = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(dataById.DJLAMPPNPGE[i]);
			if (dataById2 == null)
			{
				continue;
			}
			MFNFLIEADHP dataById3 = LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(dataById2.FNFIJGALEAC);
			if (PAPNJOHELJJ != 0)
			{
				if (dataById3.JOFKANPGNHN == PAPNJOHELJJ && dataById.FOPMADAGIDE.Contains(dataById2.BJHIGAPDGBP) && GCJDMPKLNNG(ELNBMEBDGKJ, dataById3, PAPNJOHELJJ, dataById2))
				{
					return true;
				}
			}
			else if (GCJDMPKLNNG(ELNBMEBDGKJ, dataById3, dataById3.BHOIKAIOJIH, dataById2))
			{
				return true;
			}
			foreach (KeyValuePair<uint, uint> item in dataById3.JFGMAJNDNND)
			{
				if (item.Key == 2003)
				{
					AAINJJBBNDM dataById4 = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(item.Value, ignoreEmpty: true);
					if (dataById4 != null && dataById4.FJEIALIGHOM == 1 && LHFLOLMCGLG(dataById4.IHCHOJFOAAJ, dataById2, dataById3))
					{
						return true;
					}
				}
			}
			foreach (uint key in dataById3.CMPFLCGJGOL.Keys)
			{
				if (Singleton<FDBHFFLALCK>.Instance.MLGMKALJEDF(dataById2.IHCHOJFOAAJ, key))
				{
					return true;
				}
			}
		}
		return false;
	}

	public NFGKOOLLNEM HDIKHCJBMOI(uint JBNLGMDCFFI)
	{
		AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(JBNLGMDCFFI);
		if (dataById == null)
		{
			return null;
		}
		return LKPKEOCIFAI.FMCPPNKCBFL.GetDataById(dataById.LFBPGBOGMCF);
	}

	[CompilerGenerated]
	private void FFNMNOBBADK(object BPHHALPPCME)
	{
		DGHOOJPNBPD();
	}

	public bool NPEFCCNHBEL(CNIHEGJDDHA DOIHOGIHGIF)
	{
		if (!MOMKEOBKFJD.ContainsKey(DOIHOGIHGIF.AKLDKDNDKIP))
		{
			if (HOBNOCBHMIM(DOIHOGIHGIF.AKLDKDNDKIP) < 0)
			{
				MOMKEOBKFJD.Add(DOIHOGIHGIF.AKLDKDNDKIP, value: true);
			}
			else
			{
				MOMKEOBKFJD.Add(DOIHOGIHGIF.AKLDKDNDKIP, value: false);
			}
		}
		return MOMKEOBKFJD.get_Item(DOIHOGIHGIF.AKLDKDNDKIP);
	}

	public bool HLPBHBNBAJL()
	{
		List<KCGABDGICPG> list = Singleton<LCHCJLPEHJI>.Instance.PFBMKBOEJLI();
		if (list != null)
		{
			return list.Count > 0;
		}
		return false;
	}

	private Sprite ELMBHNGLMGJ(string LJOKKHADJFE)
	{
		return APCFNMEIDEM.CBCCOEEJCOB("UIRes/Sprites/StoryChapter/" + LJOKKHADJFE);
	}

	public bool OFLBACIGMDO(uint IHKNFMPMKKJ, uint LBOHEPAFEBM)
	{
		FIIHKPPPKLA dataById = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(IHKNFMPMKKJ, ignoreEmpty: true);
		if (dataById == null)
		{
			return false;
		}
		OJKLJBHFLLF oJKLJBHFLLF = Singleton<ANLAMDLLMCM>.Instance.CJFEDHMKPEP(LBOHEPAFEBM);
		if (oJKLJBHFLLF != null)
		{
			_ = oJKLJBHFLLF.IGAHIEELFOG;
			if (oJKLJBHFLLF.IGAHIEELFOG >= dataById.PJGLDKEOBNI && oJKLJBHFLLF.IGAHIEELFOG < dataById.DPNEGCDHJHI)
			{
				return true;
			}
			return false;
		}
		return false;
	}

	public Color OHIBGBIBDHK(uint JBNLGMDCFFI)
	{
		if (HDIKHCJBMOI(JBNLGMDCFFI)?.FFIAOKAMGMH != 1)
		{
			return "1A2C33".AHNBGHIEPGF();
		}
		return "C9C8CE".AHNBGHIEPGF();
	}

	public Sprite IDDHDOLOOPO(uint JBNLGMDCFFI)
	{
		string text = HDIKHCJBMOI(JBNLGMDCFFI)?.GEANGOCBDBG;
		string lJOKKHADJFE = EGKOOHPDEEC(JBNLGMDCFFI) + "/" + text;
		return ELMBHNGLMGJ(lJOKKHADJFE);
	}

	public LANLKNFDMKP BMNAEGIDFAM(List<LANLKNFDMKP> HMJEBGCBKHD, int JFDBEBMJNEE)
	{
		JFDBEBMJNEE--;
		if (HMJEBGCBKHD != null && HMJEBGCBKHD.Count > JFDBEBMJNEE)
		{
			return HMJEBGCBKHD.get_Item(JFDBEBMJNEE);
		}
		return null;
	}

	public uint GGKFNNFFNEE(List<KCGABDGICPG> CLALHPLHOMB)
	{
		uint num = 0u;
		for (int i = 0; i < CLALHPLHOMB.Count; i++)
		{
			if (AIKPNOKBBHO.ContainsKey(CLALHPLHOMB.get_Item(i).BJHIGAPDGBP))
			{
				num++;
			}
			else if (IKMAGFJOKGG(CLALHPLHOMB.get_Item(i).BJHIGAPDGBP) > 0)
			{
				AIKPNOKBBHO.set_Item(CLALHPLHOMB.get_Item(i).BJHIGAPDGBP, true);
				num++;
			}
		}
		return num;
	}

	public void BCFPBHNMAOC()
	{
		Singleton<EDKIFPKEJCF>.Instance.BPPPLLEIOLJ("Main/Battle/PastEvent/ActivityChapter");
	}

	public uint KNEHOELGBIH(uint GIKFPLHPKDD)
	{
		uint result = 0u;
		FIIHKPPPKLA dataById = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(GIKFPLHPKDD, ignoreEmpty: true);
		if (dataById != null)
		{
			KCGABDGICPG dataById2 = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(dataById.JJJJFNFNCAI[0]);
			if (dataById2 != null)
			{
				MFNFLIEADHP dataById3 = LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(dataById2.FNFIJGALEAC);
				if (dataById3 != null)
				{
					result = dataById3.JOFKANPGNHN;
				}
			}
		}
		return result;
	}

	public void ODNPAFMBICA(uint JBNLGMDCFFI)
	{
		HFHNELNBBGO dataById = LKPKEOCIFAI.DHOMDOHFFCD.GetDataById(JBNLGMDCFFI, ignoreEmpty: true);
		if (dataById == null)
		{
			return;
		}
		NACLGHOJEKO = dataById.BJHIGAPDGBP[0];
		BIDGNPHCIBI = dataById.BJHIGAPDGBP[0];
		if (!PDAJICAKBOF.ContainsKey(JBNLGMDCFFI))
		{
			PDAJICAKBOF.set_Item(JBNLGMDCFFI, new List<CNIHEGJDDHA>());
			for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
			{
				CNIHEGJDDHA dataById2 = LKPKEOCIFAI.JFCAOAOGKMG.GetDataById(dataById.BJHIGAPDGBP[i]);
				PDAJICAKBOF.get_Item(JBNLGMDCFFI).Add(dataById2);
				string[] array = dataById2.OPADFCOKLIM.Split(',');
				MHLPDCGOJOA.set_Item(dataById2.BJHIGAPDGBP, Convert.ToInt32(array[0]));
			}
		}
		PDAJICAKBOF.get_Item(JBNLGMDCFFI).Sort((CNIHEGJDDHA x, CNIHEGJDDHA y) =>
		{
			string[] array2 = x.OPADFCOKLIM.Split(FOLNGIKNDAM.DLOCGCPIOLD);
			string[] array3 = y.OPADFCOKLIM.Split(FOLNGIKNDAM.DLOCGCPIOLD);
			int num2 = Convert.ToInt32(array2[0]);
			int value = Convert.ToInt32(array3[0]);
			return num2.CompareTo(value);
		});
		for (int num = 0; num < PDAJICAKBOF.get_Item(JBNLGMDCFFI).Count; num++)
		{
			CNIHEGJDDHA cNIHEGJDDHA = PDAJICAKBOF.get_Item(JBNLGMDCFFI).get_Item(num);
			OJKLJBHFLLF oJKLJBHFLLF = Singleton<ANLAMDLLMCM>.Instance.CJFEDHMKPEP(cNIHEGJDDHA.IHCHOJFOAAJ);
			if (cNIHEGJDDHA.NLCEOGLCJCH == 1 || cNIHEGJDDHA.NLCEOGLCJCH == 2)
			{
				if (MKFCKDOBIEJ(cNIHEGJDDHA.AKLDKDNDKIP))
				{
					NACLGHOJEKO = cNIHEGJDDHA.IHCHOJFOAAJ;
				}
				if (oJKLJBHFLLF != null && oJKLJBHFLLF.IGAHIEELFOG > 0)
				{
					BIDGNPHCIBI = cNIHEGJDDHA.IHCHOJFOAAJ;
				}
			}
			if (oJKLJBHFLLF?.IGAHIEELFOG > NLCMPDOMPOM)
			{
				NLCMPDOMPOM = oJKLJBHFLLF.IGAHIEELFOG;
			}
		}
	}

	public RolePublicCmdData KICPLBBGEEM(CAEGLBFAMDG OOOGHJHIOOK)
	{
		DINHIHIMFOH = new RolePublicCmdData(OOOGHJHIOOK, 0L);
		return DINHIHIMFOH;
	}

	public bool AGACMENOGGA(long IMLCKNJCCOI, uint EEDJKGBKIAG)
	{
		_ = 5;
		/*Error near IL_0001: Unknown opcode: 0xA7*/;
	}

	public Sprite GIKLDKALDCN(uint JBNLGMDCFFI, string OONMKOPJJJJ)
	{
		string lJOKKHADJFE = EGKOOHPDEEC(JBNLGMDCFFI) + "/" + OONMKOPJJJJ;
		return ELMBHNGLMGJ(lJOKKHADJFE);
	}

	public int NLGNFDKCMOF(int BBADBPKMNDA)
	{
		return PlayerPrefs.GetInt(Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "ThemeActivity_" + BBADBPKMNDA, -1);
	}

	public bool GCJDMPKLNNG(uint ELNBMEBDGKJ, MFNFLIEADHP DDOPJCOMBNL, uint PAPNJOHELJJ, KCGABDGICPG IPKDLILJHJP = null)
	{
		if (IPKDLILJHJP != null && !Singleton<LCHCJLPEHJI>.Instance.PDLINEKPMDL(IPKDLILJHJP.BJHIGAPDGBP))
		{
			return false;
		}
		if (JLAKEIPGGLL.Count == 0)
		{
			FPDJANCNKFI();
		}
		foreach (KeyValuePair<uint, List<uint>> item in JLAKEIPGGLL)
		{
			if (!item.Value.Contains(IPKDLILJHJP.IHCHOJFOAAJ))
			{
				continue;
			}
			if (item.Key == 11001)
			{
				if (PAPNJOHELJJ == 1 || PAPNJOHELJJ == 2)
				{
					if (Singleton<FDBHFFLALCK>.Instance.MLGMKALJEDF(IPKDLILJHJP.BJHIGAPDGBP, 21003u))
					{
						return true;
					}
					if (LIEJPDPJPNM(ELNBMEBDGKJ, DDOPJCOMBNL, PAPNJOHELJJ))
					{
						return true;
					}
				}
				continue;
			}
			if (LBCGMCHNNDE(ELNBMEBDGKJ))
			{
				uint num = Singleton<MGAKAMGODCN>.Instance.DGIPNOEPILJ(ELNBMEBDGKJ, PAOHBBIKMBI.MainTask);
				if (num != 0 && DKOLPJCAEKI(num))
				{
					return true;
				}
				if (Singleton<FDBHFFLALCK>.Instance.FJFFEFJBBGC(IPKDLILJHJP.IHCHOJFOAAJ))
				{
					return true;
				}
				return LIEJPDPJPNM(ELNBMEBDGKJ, DDOPJCOMBNL, PAPNJOHELJJ);
			}
			if (Singleton<FDBHFFLALCK>.Instance.KBJBGOAGMOD(IPKDLILJHJP.IHCHOJFOAAJ))
			{
				return true;
			}
		}
		return false;
	}

	public bool PIIGHMBKJPP(uint JBNLGMDCFFI)
	{
		NFGKOOLLNEM nFGKOOLLNEM = HDIKHCJBMOI(JBNLGMDCFFI);
		if (nFGKOOLLNEM == null)
		{
			return true;
		}
		return nFGKOOLLNEM.DFIEHEPHBHC != 1;
	}

	public void AGPPDLBPAEG(uint JBNLGMDCFFI, uint FLMCCPHGMCC)
	{
		JFOEOGBDEEP.set_Item(JBNLGMDCFFI, FLMCCPHGMCC);
	}

	public Sprite FOMIKFDDJAL(uint JBNLGMDCFFI)
	{
		string text = HDIKHCJBMOI(JBNLGMDCFFI)?.KBFHOLDIONF;
		string lJOKKHADJFE = EGKOOHPDEEC(JBNLGMDCFFI) + "/" + text;
		return ELMBHNGLMGJ(lJOKKHADJFE);
	}

	public Sprite EIEOLJDJKIC(uint JBNLGMDCFFI)
	{
		string text = HDIKHCJBMOI(JBNLGMDCFFI)?.PHIBIADNEIH;
		string lJOKKHADJFE = EGKOOHPDEEC(JBNLGMDCFFI) + "/" + text;
		return ELMBHNGLMGJ(lJOKKHADJFE);
	}

	public void AEJLEAOBOGJ(int JBNLGMDCFFI, int FLMCCPHGMCC)
	{
		PlayerPrefs.SetInt(Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "ThemeChapterDiff" + JBNLGMDCFFI, FLMCCPHGMCC);
	}

	public void PIJLPGKHPJH()
	{
		if (CMHANDCODMN != "")
		{
			PDOCNHDPILG.LKIEPGNONHF(CMHANDCODMN);
			CMHANDCODMN = "";
		}
	}

	public void LIHCILDLAAC(RepeatedField<uint> OANBCJLGDEE)
	{
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.RecentActivity) || !Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.ThemeActivity) || OANBCJLGDEE == null || OANBCJLGDEE.Count == 0)
		{
			return;
		}
		ICIIMHDKNDK.Clear();
		for (int i = 0; i < OANBCJLGDEE.Count; i++)
		{
			BKFBHNFAMEG bKFBHNFAMEG = new BKFBHNFAMEG();
			FIIHKPPPKLA dataById = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(OANBCJLGDEE[i], ignoreEmpty: true);
			if (dataById == null)
			{
				continue;
			}
			long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			if (num >= dataById.EFEEKGFGNAF() && num < dataById.COCEFBFAFOA())
			{
				ICIIMHDKNDK.Add(dataById);
			}
			if (dataById.HBGJFAHPLDI == EAOCDGOHLLM.PlanFunctionActivityThematic)
			{
				if (dataById.FJOHFBDLKDH.Count == 0)
				{
					continue;
				}
				uint num2 = dataById.FJOHFBDLKDH[0];
				KCGABDGICPG dataById2 = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(num2);
				if (dataById2 == null)
				{
					continue;
				}
				MFNFLIEADHP dataById3 = LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(dataById2.FNFIJGALEAC);
				if (dataById3 == null)
				{
					continue;
				}
				foreach (KeyValuePair<uint, uint> item in dataById3.HOADMGEFGNP)
				{
					_ = item.Key;
					uint value = item.Value;
					FIIHKPPPKLA dataById4 = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(value);
					if (dataById4 != null && num >= dataById4.EFEEKGFGNAF() && num < dataById4.COCEFBFAFOA())
					{
						ICIIMHDKNDK.Add(dataById4);
					}
				}
			}
			bKFBHNFAMEG.activityEntranceData = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(dataById.FJOHFBDLKDH[0], ignoreEmpty: true);
			if (bKFBHNFAMEG.activityEntranceData == null)
			{
				continue;
			}
			MFNFLIEADHP dataById5 = LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(bKFBHNFAMEG.activityEntranceData.FNFIJGALEAC, ignoreEmpty: true);
			if (dataById5 == null)
			{
				continue;
			}
			foreach (KeyValuePair<uint, uint> item2 in dataById5.IHKPHLFBMKJ)
			{
				PADMMPFDKNJ CS_0024_003C_003E8__locals18 = new PADMMPFDKNJ();
				CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals1 = bKFBHNFAMEG;
				if (!Singleton<FDBHFFLALCK>.Instance.IGKKBMEHGFP(CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals1.activityEntranceData.IHCHOJFOAAJ, item2.Key, out CS_0024_003C_003E8__locals18._planData, out var _))
				{
					continue;
				}
				if (item2.Key == 20006)
				{
					Singleton<IBNODCBIFKG>.Instance.IEODHJEKPHM(CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals1.activityEntranceData.IHCHOJFOAAJ, item2.Value);
				}
				else if (item2.Key == 21004)
				{
					Singleton<BDFHNBHCONP>.Instance.HALKIJFLACK = item2.Value;
					Singleton<BDFHNBHCONP>.Instance.BGCAEAAMFGH(CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals1.activityEntranceData.IHCHOJFOAAJ);
				}
				else if (item2.Key == 22001)
				{
					Singleton<LMAIIFAKIDH>.Instance.JFCKJOFPADJ(CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals1.activityEntranceData.IHCHOJFOAAJ);
				}
				else if (item2.Key == 22003)
				{
					Singleton<LMAIIFAKIDH>.Instance.ALFDIMAPLKL(CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals1.activityEntranceData.IHCHOJFOAAJ, (int no) =>
					{
						if (no == -1000001)
						{
							MFNFLIEADHP dataById6 = LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals1.activityEntranceData.FNFIJGALEAC);
							if (dataById6.IHKPHLFBMKJ.TryGetValue(22003u, out var value2))
							{
								Singleton<LMAIIFAKIDH>.Instance.PIGPBHEECBL(CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals1.activityEntranceData.IHCHOJFOAAJ, dataById6, CS_0024_003C_003E8__locals18._planData, value2);
							}
						}
					});
				}
				else if (item2.Key == 21001)
				{
					Singleton<JEJFJPOIEMN>.Instance.GCNFJGKLMDE(CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals1.activityEntranceData.IHCHOJFOAAJ);
				}
				else if (item2.Key == 23002)
				{
					Singleton<PODBCEGJJLE>.Instance.KHKBLAPHDOF(CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals1.activityEntranceData.IHCHOJFOAAJ, item2.Value);
				}
				else if (item2.Key == 28001)
				{
					Singleton<OEFDBCLGLED>.Instance.KHKBLAPHDOF(CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals1.activityEntranceData.IHCHOJFOAAJ, item2.Value);
				}
				else if (item2.Key == 23003)
				{
					Singleton<NALBPDCCJAH>.Instance.KHKBLAPHDOF(CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals1.activityEntranceData.IHCHOJFOAAJ, item2.Value);
				}
				else if (item2.Key == 23001)
				{
					Singleton<CKBFIFNGCJJ>.Instance.EDEJJDHDHLP(CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals1.activityEntranceData.IHCHOJFOAAJ, 23001u);
				}
				else if (item2.Key == 21005)
				{
					Singleton<JBNKCOEAHKC>.Instance.KHKBLAPHDOF(CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals1.activityEntranceData.IHCHOJFOAAJ, item2.Value);
				}
				else if (item2.Key == 24001)
				{
					Singleton<GAIMAAJAEGN>.Instance.LLCOGEEMFGA(CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals1.activityEntranceData.IHCHOJFOAAJ);
				}
				else if (item2.Key == 24002)
				{
					Singleton<IKLGPGLPCHM>.Instance.GALFBCDNANP(CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals1.activityEntranceData.IHCHOJFOAAJ, item2.Value);
				}
			}
		}
		if (GOCJIBMENEG == null)
		{
			GOCJIBMENEG = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object BPHHALPPCME) =>
			{
				DGHOOJPNBPD();
			}, null, 0);
		}
	}

	public Sprite KILPHJLOIJJ(uint JBNLGMDCFFI)
	{
		string text = HDIKHCJBMOI(JBNLGMDCFFI)?.APDELKLPJHG;
		string lJOKKHADJFE = EGKOOHPDEEC(JBNLGMDCFFI) + "/" + text;
		return ELMBHNGLMGJ(lJOKKHADJFE);
	}

	public uint OCJHNMGJOPE()
	{
		return FMMEEAPJMBC;
	}

	public List<LANLKNFDMKP> BHPBJNFAEHL(uint BBADBPKMNDA)
	{
		List<LANLKNFDMKP> list = new List<LANLKNFDMKP>();
		DALANANJKPD dataById = LKPKEOCIFAI.FHBIFFBLIIF.GetDataById(BBADBPKMNDA, ignoreEmpty: true);
		if (dataById == null)
		{
			Debug.LogError("当前的活动Id在activity_config未配置 activityId = " + BBADBPKMNDA);
			return list;
		}
		if (dataById.DAJEJNAGDLM != 0)
		{
			ABCBPOBANJF dataById2 = LKPKEOCIFAI.FGEKHNFDBFF.GetDataById(dataById.DAJEJNAGDLM);
			if (dataById2 != null)
			{
				for (int i = 0; i < dataById2.BJHIGAPDGBP.Count; i++)
				{
					list.Add(LKPKEOCIFAI.POHOLHLJJAE.GetDataById(dataById2.BJHIGAPDGBP[i]));
				}
			}
		}
		return list;
	}

	public Color OHLPDEDNPDO(uint JBNLGMDCFFI)
	{
		string text = HDIKHCJBMOI(JBNLGMDCFFI)?.NGCINPJLDBE;
		if (text == null)
		{
			return default;
		}
		return text.AHNBGHIEPGF();
	}

	public string GDCAOPLKHAH(uint BBADBPKMNDA)
	{
		DALANANJKPD dataById = LKPKEOCIFAI.FHBIFFBLIIF.GetDataById(BBADBPKMNDA);
		if (dataById != null && dataById.LCFMEAJMBMB != "")
		{
			return dataById.LCFMEAJMBMB;
		}
		return "";
	}

	public bool FPJGHBIFGGJ(uint BOMMPOGHGMC)
	{
		List<DLKJKMKGOIC> list = MLNGIIJKIHP(BOMMPOGHGMC);
		if (list == null)
		{
			return false;
		}
		foreach (DLKJKMKGOIC item in list)
		{
			if (!Singleton<JIOGEJPBIEP>.Instance.PFFEHNLGLAG(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ActivityItemTask, item.IHCHOJFOAAJ) && Singleton<JIOGEJPBIEP>.Instance.PJJEOBAKIAN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ActivityItemTask, item.IHCHOJFOAAJ))
			{
				return true;
			}
		}
		return false;
	}

	public uint GIKKIGBMAFG(uint JBNLGMDCFFI)
	{
		AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(JBNLGMDCFFI, ignoreEmpty: true);
		if (dataById == null)
		{
			return 0u;
		}
		uint num = 0u;
		HFHNELNBBGO dataById2 = LKPKEOCIFAI.DHOMDOHFFCD.GetDataById(dataById.MGKMNPILIHJ, ignoreEmpty: true);
		if (dataById2 == null)
		{
			return 0u;
		}
		for (int i = 0; i < dataById2.BJHIGAPDGBP.Count; i++)
		{
			CNIHEGJDDHA dataById3 = LKPKEOCIFAI.JFCAOAOGKMG.GetDataById(dataById2.BJHIGAPDGBP[i], ignoreEmpty: true);
			Singleton<ANLAMDLLMCM>.Instance.CJFEDHMKPEP(dataById3.IHCHOJFOAAJ);
			if (dataById3.NLCEOGLCJCH != 1 || !MKFCKDOBIEJ(dataById3.AKLDKDNDKIP))
			{
				continue;
			}
			if (num == 0)
			{
				num = dataById3.IHCHOJFOAAJ;
			}
			else if (MHLPDCGOJOA.ContainsKey(num) && MHLPDCGOJOA.ContainsKey(dataById3.IHCHOJFOAAJ))
			{
				if (MHLPDCGOJOA.get_Item(dataById3.IHCHOJFOAAJ) >= MHLPDCGOJOA.get_Item(num))
				{
					num = dataById3.IHCHOJFOAAJ;
				}
			}
			else
			{
				num = dataById3.IHCHOJFOAAJ;
			}
		}
		return num;
	}

	public int POILMGBGLIL(List<KCGABDGICPG> CLALHPLHOMB)
	{
		int result = -1;
		if (PMONIPNLFCN.Count == 0)
		{
			return 0;
		}
		for (int i = 0; i < CLALHPLHOMB.Count; i++)
		{
			if (PMONIPNLFCN.IndexOf(CLALHPLHOMB.get_Item(i)) == -1)
			{
				result = i;
				break;
			}
		}
		return result;
	}

	public Sprite FDNMEKPGPDK(uint JBNLGMDCFFI, bool JNFINIOCLBP)
	{
		if (!JNFINIOCLBP)
		{
			return DDAIAJAHPMJ(JBNLGMDCFFI);
		}
		return FOMIKFDDJAL(JBNLGMDCFFI);
	}

	public void HAIFPCAAHDG(uint NAJIIMOICOE)
	{
		JNJPOCGHFHA.set_Item(NAJIIMOICOE, true);
	}

	public List<DLKJKMKGOIC> MLNGIIJKIHP(uint BOMMPOGHGMC)
	{
		KBIDJPKALIJ dataById = LKPKEOCIFAI.GGLJKPCMBLO.GetDataById(BOMMPOGHGMC);
		if (dataById == null)
		{
			return null;
		}
		List<DLKJKMKGOIC> list = new List<DLKJKMKGOIC>();
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			DLKJKMKGOIC dataById2 = LKPKEOCIFAI.OBGFKDJCAAA.GetDataById(item);
			if (dataById2 != null)
			{
				list.Add(dataById2);
			}
		}
		return list;
	}

	public bool INHDJGIFIGO(uint JBNLGMDCFFI)
	{
		if (KAPGNAFFMHB.ContainsKey(JBNLGMDCFFI))
		{
			return KAPGNAFFMHB.get_Item(JBNLGMDCFFI);
		}
		return false;
	}

	public int JOOBFFIAAOM(uint OAENJCJJELG, out string GHCHGFLLMFF)
	{
		return Singleton<FDBHFFLALCK>.Instance.NGHNMOEKMHN(OAENJCJJELG, out GHCHGFLLMFF);
	}

	public Sprite IIBMFHHOGDA(uint JBNLGMDCFFI)
	{
		string text = HDIKHCJBMOI(JBNLGMDCFFI)?.NOOMENKMJOP;
		string lJOKKHADJFE = EGKOOHPDEEC(JBNLGMDCFFI) + "/" + text;
		return ELMBHNGLMGJ(lJOKKHADJFE);
	}

	[CompilerGenerated]
	private int AMLDBLHLODL(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		if (PHLCHDNBAPN() < 0 || KNDNHHNOGIO())
		{
			return 1;
		}
		return 0;
	}

	public void AMPOBPPNAJM(int BBADBPKMNDA, int IMBDBDFDNLH)
	{
		PlayerPrefs.SetInt(Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "ThemeActivity_" + BBADBPKMNDA, IMBDBDFDNLH);
	}

	public List<KCGABDGICPG> MJIPHCNOMFE(List<KCGABDGICPG> CLALHPLHOMB)
	{
		NMFKHIDDDCB CS_0024_003C_003E8__locals7 = new NMFKHIDDDCB();
		CS_0024_003C_003E8__locals7.entranceDatasList = CLALHPLHOMB;
		HPMKHHBEEJC();
		bool flag = false;
		for (int i = 0; i < CS_0024_003C_003E8__locals7.entranceDatasList.Count; i++)
		{
			if (PMONIPNLFCN.IndexOf(CS_0024_003C_003E8__locals7.entranceDatasList.get_Item(i)) != -1)
			{
				continue;
			}
			KCGABDGICPG kCGABDGICPG = CS_0024_003C_003E8__locals7.entranceDatasList.get_Item(i);
			if (kCGABDGICPG != null)
			{
				bool flag2 = false;
				MFNFLIEADHP dataById = LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(CS_0024_003C_003E8__locals7.entranceDatasList.get_Item(i).FNFIJGALEAC);
				flag2 = dataById != null && dataById.BHOIKAIOJIH == 3;
				uint num = kCGABDGICPG.ADDDNOBGJDJ;
				uint num2 = kCGABDGICPG.JCBIJCJMMHJ;
				if (num != 0)
				{
					uint num3 = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
					FIIHKPPPKLA dataById2 = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(num, ignoreEmpty: true);
					FIIHKPPPKLA dataById3 = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(num2, ignoreEmpty: true);
					bool flag3 = dataById2 != null && dataById2.DPNEGCDHJHI <= num3;
					bool flag4 = dataById3 != null && dataById3.DPNEGCDHJHI <= num3;
					flag2 = flag2 || (flag3 && !flag4);
				}
				if (flag2 || IKMAGFJOKGG(kCGABDGICPG.BJHIGAPDGBP) > 0)
				{
					PMONIPNLFCN.Add(kCGABDGICPG);
					flag = true;
				}
			}
		}
		if (flag)
		{
			PMONIPNLFCN.Sort((KCGABDGICPG a, KCGABDGICPG b) => CS_0024_003C_003E8__locals7.entranceDatasList.IndexOf(a).CompareTo(CS_0024_003C_003E8__locals7.entranceDatasList.IndexOf(b)));
		}
		return PMONIPNLFCN;
	}

	public void LPGHBBNLIFA()
	{
		MPCNKJNKGOL();
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("Main/Battle/PastEvent/ActivityChapter", (MFIGHDBBMCJ CBJNHMPKKCN) => (PHLCHDNBAPN() < 0 || KNDNHHNOGIO()) ? 1 : 0);
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Battle/PastEvent/ActivityChapter");
	}

	public void MPCNKJNKGOL()
	{
		AKBNDGNOHLH = 0;
		GCEFELMEABG = 0u;
		MGIJMDIGAME = 0u;
		AIKPNOKBBHO.Clear();
		PMONIPNLFCN.Clear();
		ICIIMHDKNDK.Clear();
		if (GOCJIBMENEG != null)
		{
			GOCJIBMENEG.OFCHJEBIIKP();
			GOCJIBMENEG = null;
		}
	}

	public void NJBMFPFEOJJ(CNIHEGJDDHA DOIHOGIHGIF)
	{
		if (!JHDOICONKEJ(DOIHOGIHGIF, out var _))
		{
			if (!MOMKEOBKFJD.ContainsKey(DOIHOGIHGIF.AKLDKDNDKIP))
			{
				MOMKEOBKFJD.Add(DOIHOGIHGIF.AKLDKDNDKIP, value: false);
			}
			else
			{
				MOMKEOBKFJD.set_Item(DOIHOGIHGIF.AKLDKDNDKIP, false);
			}
			PKOGOBHKLEB(DOIHOGIHGIF.AKLDKDNDKIP, 1);
		}
	}

	public uint OLAAHJGLLBJ()
	{
		uint result = 0u;
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		MNEMBDNIJFI dataById = LKPKEOCIFAI.HABNFKLGNIG.GetDataById(5L);
		if (dataById != null && dataById.BJHIGAPDGBP.Count > 0)
		{
			for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
			{
				FIIHKPPPKLA dataById2 = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(dataById.BJHIGAPDGBP[i], ignoreEmpty: true);
				if (dataById2.JJJJFNFNCAI[0] >= PFIEGGKPMHC && dataById2.JJJJFNFNCAI[0] <= DHCMCDLJKJA && num >= dataById2.INGKKACELNO && num <= dataById2.ONICPOLHFEP)
				{
					result = dataById2.BJHIGAPDGBP;
					break;
				}
			}
		}
		return result;
	}

	public bool GCBGJNMEKEH(uint OAENJCJJELG, Action EFDDKIFCIHI)
	{
		LEJGOAFLIGB CS_0024_003C_003E8__locals2 = new LEJGOAFLIGB();
		CS_0024_003C_003E8__locals2.onClickOkOrCancel = EFDDKIFCIHI;
		if (OAENJCJJELG == 0)
		{
			return true;
		}
		FIIHKPPPKLA dataById = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(OAENJCJJELG);
		if (dataById == null)
		{
			return true;
		}
		if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= dataById.DPNEGCDHJHI)
		{
			MessageBox.KMAIKLFCPGD(HOMJKCMHFCE.OEFJKLGKDEC(270144), (object a) =>
			{
				CS_0024_003C_003E8__locals2.onClickOkOrCancel?.Invoke();
			}, null, MessageBox.MNHIMMPCGOE.eMidBtn);
			return true;
		}
		return false;
	}

	public Sprite IMDBKEAGCOG(uint JBNLGMDCFFI)
	{
		string text = HDIKHCJBMOI(JBNLGMDCFFI)?.BDHLBPDGLJM;
		string lJOKKHADJFE = EGKOOHPDEEC(JBNLGMDCFFI) + "/" + text;
		return ELMBHNGLMGJ(lJOKKHADJFE);
	}

	public bool GONMKEJLDJO(uint JBNLGMDCFFI)
	{
		AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(JBNLGMDCFFI, ignoreEmpty: true);
		if (dataById.IBHFENKJCOL == 2)
		{
			uint oAENJCJJELG = dataById.JCBIJCJMMHJ;
			int num = JOOBFFIAAOM(oAENJCJJELG, out var _);
			bool flag = Singleton<MGBNOPPFPEK>.Instance.HMHAJAKMNKF(dataById.AKJFLNJEBCF);
			if ((!PlayerPrefs.HasKey($"HardChapter-{dataById.IHCHOJFOAAJ}-{Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK}") && num == 0) & flag)
			{
				return true;
			}
		}
		return false;
	}

	public int OFAGFOHAPDD(int KDABBICNPDJ)
	{
		return PlayerPrefs.GetInt(Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "ThemeEntrance_" + KDABBICNPDJ, -1);
	}

	public int HOBNOCBHMIM(uint PAPNJOHELJJ)
	{
		return PlayerPrefs.GetInt(Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "ChallengeStageUnLock" + PAPNJOHELJJ, -1);
	}

	public void PIFFEFJBIBL(int KDABBICNPDJ, int IMBDBDFDNLH)
	{
		PlayerPrefs.SetInt(Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "ThemeEntrance_" + KDABBICNPDJ, IMBDBDFDNLH);
	}

	public Sprite CIJKCBEGCCP(uint JBNLGMDCFFI, CNIHEGJDDHA DOIHOGIHGIF)
	{
		if (DOIHOGIHGIF == null)
		{
			return BPGIJAPDMJL(JBNLGMDCFFI);
		}
		if (DOIHOGIHGIF.PAPJDGEPNMB == 1)
		{
			return JMJEONFCPHK(JBNLGMDCFFI);
		}
		return KILPHJLOIJJ(JBNLGMDCFFI);
	}

	public List<uint> JOFPLEFDJGL(uint IEILGMKCPBD)
	{
		List<uint> list = new List<uint>();
		LKPKEOCIFAI.HGMFFMCAHOO.ForcePreLoadAll();
		for (int i = 0; i < LKPKEOCIFAI.HGMFFMCAHOO.Count; i++)
		{
			AAINJJBBNDM aAINJJBBNDM = LKPKEOCIFAI.HGMFFMCAHOO[i];
			if (aAINJJBBNDM != null && aAINJJBBNDM.GOCHLPJNPIF == 1)
			{
				list.Add(aAINJJBBNDM.BJHIGAPDGBP);
			}
		}
		list.Sort((uint a, uint b) => a.CompareTo(b));
		return list;
	}

	public Sprite OKPEIMKCLKP(uint JBNLGMDCFFI)
	{
		string text = HDIKHCJBMOI(JBNLGMDCFFI)?.HCGMPCIFAPG;
		string lJOKKHADJFE = EGKOOHPDEEC(JBNLGMDCFFI) + "/" + text;
		return ELMBHNGLMGJ(lJOKKHADJFE);
	}

	public bool JHDOICONKEJ(CNIHEGJDDHA DOIHOGIHGIF, out string EHLKBLKIECO, uint JBNLGMDCFFI = 0u)
	{
		if (DOIHOGIHGIF == null)
		{
			throw new Exception("storyData is null!");
		}
		if (!MKFCKDOBIEJ(DOIHOGIHGIF.IHCHOJFOAAJ))
		{
			EHLKBLKIECO = HOMJKCMHFCE.OEFJKLGKDEC(196002);
			return true;
		}
		if (Singleton<AccountNetCmdHandler>.Instance.GetLevel() < DOIHOGIHGIF.DOOMPPCCIDO)
		{
			EHLKBLKIECO = HOMJKCMHFCE.OEFJKLGKDEC(103121, DOIHOGIHGIF.DOOMPPCCIDO);
			return true;
		}
		AAINJJBBNDM aAINJJBBNDM = ((JBNLGMDCFFI == 0) ? LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(DOIHOGIHGIF.DDEBGGPJONC) : LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(JBNLGMDCFFI));
		if (aAINJJBBNDM == null)
		{
			throw new Exception($"chapterData is null! {DOIHOGIHGIF.DDEBGGPJONC}");
		}
		if (JOOBFFIAAOM(aAINJJBBNDM.PFINJNBFBFG, out EHLKBLKIECO) != 0)
		{
			return true;
		}
		EHLKBLKIECO = MHCKECCEIAH.DDJAFONMJDC(aAINJJBBNDM.AKJFLNJEBCF);
		if (EHLKBLKIECO.Length > 0)
		{
			return true;
		}
		FIIHKPPPKLA dataById = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(aAINJJBBNDM.JCBIJCJMMHJ);
		if (dataById == null)
		{
			throw new Exception($"planData is null! {aAINJJBBNDM.JCBIJCJMMHJ}");
		}
		if (LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(DOIHOGIHGIF.AKLDKDNDKIP) == null)
		{
			throw new Exception($"stageData is null! {DOIHOGIHGIF.AKLDKDNDKIP}");
		}
		if (KCCKGBBLIHM(dataById.PJGLDKEOBNI, DOIHOGIHGIF.GMKPBCPJMOO * 60) > 0)
		{
			EHLKBLKIECO = NJLJGIPKOMP.DPNHHMCGAOC(dataById.PJGLDKEOBNI + DOIHOGIHGIF.GMKPBCPJMOO * 60);
			return true;
		}
		return false;
	}

	public int IKMAGFJOKGG(uint NPEPEMBCBBN)
	{
		return PlayerPrefs.GetInt(Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "ThemeActivityPalyAnimation" + NPEPEMBCBBN, -1);
	}

	public Sprite NCILMPDALGP(uint JBNLGMDCFFI)
	{
		string text = HDIKHCJBMOI(JBNLGMDCFFI)?.OMIAFNBONGA;
		string lJOKKHADJFE = EGKOOHPDEEC(JBNLGMDCFFI) + "/" + text;
		return ELMBHNGLMGJ(lJOKKHADJFE);
	}

	public DALANANJKPD GGIPCNNLFNO(uint KDABBICNPDJ)
	{
		for (int i = 0; i < LKPKEOCIFAI.FHBIFFBLIIF.Count; i++)
		{
			for (int j = 0; j < LKPKEOCIFAI.FHBIFFBLIIF[i].DJLAMPPNPGE.Count; j++)
			{
				if (KDABBICNPDJ == LKPKEOCIFAI.FHBIFFBLIIF[i].DJLAMPPNPGE[j])
				{
					return LKPKEOCIFAI.FHBIFFBLIIF[i];
				}
			}
		}
		return null;
	}

	public void NKJAOHCBLMB(uint NPEPEMBCBBN, int IMBDBDFDNLH)
	{
		PlayerPrefs.SetInt(Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "ThemeActivityPalyAnimation" + NPEPEMBCBBN, IMBDBDFDNLH);
	}

	public uint HIABIKJAHOM(uint HOGCFNNGDGE)
	{
		uint result = 0u;
		uint num = 0u;
		for (int i = 0; i < LKPKEOCIFAI.ACLKNDNHHOK.Count; i++)
		{
			MFNFLIEADHP mFNFLIEADHP = LKPKEOCIFAI.ACLKNDNHHOK[i];
			bool flag = false;
			foreach (KeyValuePair<uint, uint> item in mFNFLIEADHP.IHKPHLFBMKJ)
			{
				if (item.Key == HOGCFNNGDGE)
				{
					num = mFNFLIEADHP.IHCHOJFOAAJ;
					flag = true;
					break;
				}
			}
			if (flag)
			{
				break;
			}
		}
		if (num != 0)
		{
			for (int j = 0; j < LKPKEOCIFAI.JLFLFIOBJGF.Count; j++)
			{
				if (LKPKEOCIFAI.JLFLFIOBJGF[j].FNFIJGALEAC == num)
				{
					result = LKPKEOCIFAI.JLFLFIOBJGF[j].JCBIJCJMMHJ;
					break;
				}
			}
		}
		return result;
	}
}
