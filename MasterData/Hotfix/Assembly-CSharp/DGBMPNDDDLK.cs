using System;
using CommonFrameWork;
using LogEngine;
using UnityEngine;

public class DGBMPNDDDLK : EOPCAFGGBCC
{
	public enum HEJOACIFFCB
	{
		OperationActivity = 1,
		Theme
	}

	public const uint HEPICAAODEH = 106u;

	public const uint FKLDJABCEEE = 10601u;

	public const uint MKAAECAEIBE = 10602u;

	public const uint MDGFLDAEDKF = 10603u;

	public const uint GDEELNNJMHG = 10605u;

	public const uint NGFJKMPOEDG = 10611u;

	public const uint BCFJKGDEBOM = 10614u;

	public const uint JEGCMMGCIDB = 10608u;

	public const uint BDLGAABEIPI = 10612u;

	public const uint GPAGEKGJGNK = 10613u;

	public const uint GGMLAIEFEGE = 10615u;

	public const uint DBAJGHKKDFC = 10606u;

	public const uint CFCLFDODFPE = 10616u;

	public const uint GCOPCJEFKAL = 10610u;

	public const uint DALKINEJOKM = 10609u;

	public const uint GJAADDLABHI = 10607u;

	public const string IFGOHINPNLF = "{0}_OverSeaAnniversary1st_AnniversaryThemeId1FirstClick";

	public const string FCIJCHKBBOJ = "{0}_OverSeaAnniversary1st_AnniversaryThemeId2FirstClick";

	public const string PMJONJEJMPH = "{0}_OverSeaAnniversary1st_AnniversaryLobbyJumpFirstClick";

	public const string OJPEHNBNEOD = "{0}_OverSeaAnniversary1st_AnniversarySign1FirstClick";

	public const string CGBLHIMCCNE = "{0}_OverSeaAnniversary1st_AnniversarySign2FirstClick";

	public const string DIHFEIDPDAM = "{0}_OverSeaAnniversary1st_AnniversarySign3FirstClick";

	public const string KMJKLECPCAB = "{0}_OverSeaAnniversary1st_AnniversarySkinFirstClick";

	public const string ONNPHCCPJGO = "{0}_OverSeaAnniversary1st_AnniversaryGachaFirstClick";

	public const string EOIIKNHLPNL = "{0}_OverSeaAnniversary1st_AnniversaryGiftFirstClick";

	public const string ECBJCLAMOKI = "{0}_OverSeaAnniversary1st_AnniversaryFirstPayFirstClick";

	public const string LPNJMBCIEMB = "{0}_OverSeaAnniversary1st_AnniversaryDelaySignFirstClick";

	public const string NPMHKEDFHEM = "{0}_OverSeaAnniversary1st_AnniversaryAcGachaFirstClick";

	public const string HPNDDAGGPCM = "{0}_OverSeaAnniversary1st_AnniversaryAnniversaryReviewFirstClick";

	public const string BOHDPDMIPBM = "{0}_OverSeaAnniversary1st_AnniversaryAutoOpen";

	public const string OIODAFIIENI = "OverSeaAnniversary1st_AnniversaryLastOpenTime";

	public static bool CFBBINCLJOF()
	{
		EDMDMPHADHM dataById = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10616L);
		IONLBPFBHCB dataById2 = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(dataById.IMBDBDFDNLH);
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num >= dataById2.PJGLDKEOBNI && num < dataById2.DPNEGCDHJHI)
		{
			return !Singleton<MLNAEGGEIGI>.Instance.KKEACBCCELD(dataById.IMBDBDFDNLH);
		}
		return false;
	}

	public static bool ECHMCOFPAID()
	{
		return DHGEEAHIPLP("{0}_OverSeaAnniversary1st_AnniversaryAnniversaryReviewFirstClick");
	}

	public static bool EGAEMGEDLPM()
	{
		EDMDMPHADHM dataById = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10614L);
		if (!Singleton<AGGGDPHMFMI>.Instance.OEDNIKCDIDN(dataById.IMBDBDFDNLH) || Singleton<AGGGDPHMFMI>.Instance.AGANGBMGGCI(dataById.IMBDBDFDNLH))
		{
			return false;
		}
		if (DHGEEAHIPLP("{0}_OverSeaAnniversary1st_AnniversarySign3FirstClick"))
		{
			return true;
		}
		return Singleton<AGGGDPHMFMI>.Instance.HIIEBPJCGFN(dataById.IMBDBDFDNLH);
	}

	public static void IHMFABCLMMA(bool FMDHHEJLPML)
	{
		PlayerPrefs.SetInt($"{Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK}_OverSeaAnniversary1st_AnniversaryAutoOpen", FMDHHEJLPML ? 1 : 0);
	}

	public static bool NOILPNJKCHE()
	{
		uint num = IHNNIAGEKBF();
		if (num == 0)
		{
			return false;
		}
		return Singleton<BNDNAEHHCIL>.Instance.FIHBBJAHPIM(num) != 0;
	}

	public static void INDFLIBKFDM(uint NFDEICABPIG, out long OCFEEOEPOME, out long HAKHMKADMOO)
	{
		EDMDMPHADHM dataById = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(NFDEICABPIG);
		OCFEEOEPOME = (HAKHMKADMOO = 0L);
		if (dataById != null)
		{
			switch (dataById.PAPJDGEPNMB)
			{
			case 2u:
			{
				DALANANJKPD dataById3 = LKPKEOCIFAI.FHBIFFBLIIF.GetDataById(dataById.IMBDBDFDNLH);
				KCGABDGICPG dataById4 = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(dataById3.DJLAMPPNPGE[0]);
				FIIHKPPPKLA dataById5 = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(dataById4.JCBIJCJMMHJ);
				OCFEEOEPOME = dataById5.EFEEKGFGNAF();
				HAKHMKADMOO = dataById5.COCEFBFAFOA();
				break;
			}
			case 1u:
			{
				IONLBPFBHCB dataById2 = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(dataById.IMBDBDFDNLH);
				OCFEEOEPOME = dataById2.INGKKACELNO;
				HAKHMKADMOO = dataById2.ONICPOLHFEP;
				break;
			}
			}
		}
	}

	public static bool NJBOAEMCFAO()
	{
		EDMDMPHADHM dataById = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10612L);
		PPFOGGEBJNC dataById2 = LKPKEOCIFAI.GJLHJFLIMKG.GetDataById(dataById.IMBDBDFDNLH);
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num < dataById2.ACFFDNHHDGH || (dataById2.GINCOJIAGKC > 0 && num >= dataById2.GINCOJIAGKC))
		{
			return false;
		}
		if (DHGEEAHIPLP("{0}_OverSeaAnniversary1st_AnniversaryGachaFirstClick"))
		{
			return true;
		}
		return Singleton<HAICIEFCEOB>.Instance.KGJPLIIPIBB(dataById.IMBDBDFDNLH);
	}

	public bool FPICHOPJCDE()
	{
		return DLNHJDMLMDK();
	}

	public static bool HOEAHAOHELA()
	{
		EDMDMPHADHM dataById = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10613L);
		KHLHEMECDPM dataById2 = LKPKEOCIFAI.GFPDNAOJING.GetDataById(dataById.IMBDBDFDNLH);
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num < dataById2.MNHAHNPNCGH || (dataById2.DPNEGCDHJHI > 0 && num >= dataById2.DPNEGCDHJHI))
		{
			return false;
		}
		return DHGEEAHIPLP("{0}_OverSeaAnniversary1st_AnniversaryGiftFirstClick");
	}

	public bool HIIEBPJCGFN()
	{
		bool flag = KADJLNDAMLM();
		bool flag2 = DEDPHNPMMHC();
		bool flag3 = KCBOKMAHHPG();
		bool flag4 = MJDLKEBPNPB();
		bool flag5 = DCPKIJPJKAD();
		bool flag6 = CPOFDNCJKNJ();
		bool flag7 = EGAEMGEDLPM();
		bool flag8 = KCMJJLLADOJ();
		bool flag9 = NJBOAEMCFAO();
		bool flag10 = HOEAHAOHELA();
		bool flag11 = NKMLNKNHCPP();
		bool flag12 = CGAKFKOBAMN();
		bool flag13 = CFBBINCLJOF();
		bool flag14 = GJHNCHELCEF();
		bool flag15 = DNAIICBDGGK();
		bool flag16 = ECHMCOFPAID();
		bool flag17 = NOILPNJKCHE();
		return flag | flag2 | flag3 | flag4 | flag5 | flag6 | flag7 | flag8 | flag9 | flag10 | flag11 | flag12 | flag13 | flag14 | flag15 | flag17 | flag16;
	}

	public static void HKCHOIEFKMC(uint GIANBBJADPH)
	{
		PGCDLFJOLEL.JLMFMPLFJFL("OverSeaAnniversary1st_AnniversaryLastOpenTime", (int)GIANBBJADPH);
	}

	public void MOEEIJKEIHH(Action OBEDKLNBJGK = null)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIAnniversaryGlobal1stWelfarePanel);
	}

	public static bool KADJLNDAMLM()
	{
		uint oMBILOIJOBB = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10601L).IMBDBDFDNLH;
		if (!Singleton<OCBCFICHHNP>.Instance.PPMGLENPLHL(oMBILOIJOBB))
		{
			return Singleton<OCBCFICHHNP>.Instance.OHBOILPDENG(oMBILOIJOBB);
		}
		return true;
	}

	public static bool DCPKIJPJKAD()
	{
		EDMDMPHADHM dataById = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10605L);
		if (!Singleton<AGGGDPHMFMI>.Instance.OEDNIKCDIDN(dataById.IMBDBDFDNLH) || Singleton<AGGGDPHMFMI>.Instance.AGANGBMGGCI(dataById.IMBDBDFDNLH))
		{
			return false;
		}
		if (DHGEEAHIPLP("{0}_OverSeaAnniversary1st_AnniversarySign1FirstClick"))
		{
			return true;
		}
		return Singleton<AGGGDPHMFMI>.Instance.HIIEBPJCGFN(dataById.IMBDBDFDNLH);
	}

	public static bool KCBOKMAHHPG()
	{
		INDFLIBKFDM(10603u, out var OCFEEOEPOME, out var HAKHMKADMOO);
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num < OCFEEOEPOME || num >= HAKHMKADMOO)
		{
			return false;
		}
		if (DHGEEAHIPLP("{0}_OverSeaAnniversary1st_AnniversaryThemeId2FirstClick"))
		{
			return true;
		}
		EDMDMPHADHM dataById = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10603L);
		return Singleton<MGAKAMGODCN>.Instance.JLGFPBMFODC(dataById.IMBDBDFDNLH, 0u);
	}

	private unsafe static bool DHGEEAHIPLP(string JJHIEGJDPCP)
	{
		//IL_0013: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
			if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000a: Stack underflow*/ >= /*Error near IL_000a: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000c: Stack underflow*/ > /*Error near IL_000c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_000c: Unknown opcode: 0xB1*/;
		}
		if ((int)/*Error near IL_0018: Stack underflow*/ < (int)(short)/*Error near IL_0013: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0018: Read out of bounds.*/;
	}

	public static uint BNDALANPANC()
	{
		return (uint)PGCDLFJOLEL.OOCOIBFDPPE("OverSeaAnniversary1st_AnniversaryLastOpenTime", 0);
	}

	public static bool DLNHJDMLMDK()
	{
		return PlayerPrefs.GetInt($"{Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK}_OverSeaAnniversary1st_AnniversaryAutoOpen", 0) > 0;
	}

	public unsafe static void ADLLLHMNCIH(string JJHIEGJDPCP)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
			if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000a: Stack underflow*/ >= /*Error near IL_000a: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000c: Stack underflow*/ >= /*Error near IL_000c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			checked
			{
				_ = (ushort)/*Error near IL_000d: Stack underflow*/;
				/*Error near IL_000d: Invalid branch target*/;
			}
		}
		if (/*Error near IL_0015: Stack underflow*/ > /*Error near IL_0015: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0016: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		/*Error: End of method reached without returning.*/;
	}

	public static bool NKMLNKNHCPP()
	{
		return DHGEEAHIPLP("{0}_OverSeaAnniversary1st_AnniversaryFirstPayFirstClick");
	}

	public static bool GJHNCHELCEF()
	{
		EDMDMPHADHM dataById = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10610L);
		if (!Singleton<AGGGDPHMFMI>.Instance.OEDNIKCDIDN(dataById.IMBDBDFDNLH))
		{
			return false;
		}
		if (DHGEEAHIPLP("{0}_OverSeaAnniversary1st_AnniversaryAcGachaFirstClick"))
		{
			return true;
		}
		return Singleton<AGGGDPHMFMI>.Instance.HIIEBPJCGFN(dataById.IMBDBDFDNLH);
	}

	public void NIJCKENBIHJ()
	{
	}

	public static bool KCMJJLLADOJ()
	{
		EDMDMPHADHM dataById = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10608L);
		if (!Singleton<AGGGDPHMFMI>.Instance.OEDNIKCDIDN(dataById.IMBDBDFDNLH) || Singleton<AGGGDPHMFMI>.Instance.AGANGBMGGCI(dataById.IMBDBDFDNLH))
		{
			return false;
		}
		if (DHGEEAHIPLP("{0}_OverSeaAnniversary1st_AnniversarySkinFirstClick"))
		{
			return true;
		}
		return Singleton<AGGGDPHMFMI>.Instance.HIIEBPJCGFN(dataById.IMBDBDFDNLH);
	}

	public static bool CGAKFKOBAMN()
	{
		EDMDMPHADHM dataById = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10606L);
		if (!Singleton<AGGGDPHMFMI>.Instance.OEDNIKCDIDN(dataById.IMBDBDFDNLH) || Singleton<AGGGDPHMFMI>.Instance.AGANGBMGGCI(dataById.IMBDBDFDNLH))
		{
			return false;
		}
		if (DHGEEAHIPLP("{0}_OverSeaAnniversary1st_AnniversaryDelaySignFirstClick"))
		{
			return true;
		}
		return Singleton<AGGGDPHMFMI>.Instance.HIIEBPJCGFN(dataById.IMBDBDFDNLH);
	}

	public static bool CPOFDNCJKNJ()
	{
		EDMDMPHADHM dataById = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10611L);
		if (!Singleton<AGGGDPHMFMI>.Instance.OEDNIKCDIDN(dataById.IMBDBDFDNLH) || Singleton<AGGGDPHMFMI>.Instance.AGANGBMGGCI(dataById.IMBDBDFDNLH))
		{
			return false;
		}
		if (DHGEEAHIPLP("{0}_OverSeaAnniversary1st_AnniversarySign2FirstClick"))
		{
			return true;
		}
		return Singleton<AGGGDPHMFMI>.Instance.HIIEBPJCGFN(dataById.IMBDBDFDNLH);
	}

	public static bool MJDLKEBPNPB()
	{
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Lobby))
		{
			return false;
		}
		if (DHGEEAHIPLP("{0}_OverSeaAnniversary1st_AnniversaryLobbyJumpFirstClick"))
		{
			return true;
		}
		return false;
	}

	public static uint IHNNIAGEKBF()
	{
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		EDMDMPHADHM dataById = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10607L);
		for (int i = 0; i < dataById.KIGFCKJIJIA.Count; i++)
		{
			IONLBPFBHCB dataById2 = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(dataById.KIGFCKJIJIA[i]);
			if (num >= dataById2.PJGLDKEOBNI && num < dataById2.DPNEGCDHJHI)
			{
				return dataById2.IHCHOJFOAAJ;
			}
		}
		return 0u;
	}

	public static bool DEDPHNPMMHC()
	{
		INDFLIBKFDM(10602u, out var OCFEEOEPOME, out var HAKHMKADMOO);
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num < OCFEEOEPOME || num >= HAKHMKADMOO)
		{
			return false;
		}
		if (DHGEEAHIPLP("{0}_OverSeaAnniversary1st_AnniversaryThemeId1FirstClick"))
		{
			return true;
		}
		EDMDMPHADHM dataById = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10602L);
		return Singleton<MGAKAMGODCN>.Instance.JLGFPBMFODC(dataById.IMBDBDFDNLH, 0u);
	}

	public static bool DNAIICBDGGK()
	{
		OLNBBCAONFF dataById = LKPKEOCIFAI.EGDBLNPADIB.GetDataById(105L);
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num < dataById.ACFFDNHHDGH || num >= dataById.EIDLLAIHCCC)
		{
			return false;
		}
		GKKIHALODPH gKKIHALODPH = Singleton<LKAAHHHFGCK>.Instance.BIEGNCPDFID<GKKIHALODPH>(105u);
		if (gKKIHALODPH == null)
		{
			LoggerHelper.Error("miss OverSeaLobbyAnniversaryData!");
			return false;
		}
		return gKKIHALODPH.HIIEBPJCGFN();
	}

	public DGBMPNDDDLK()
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
