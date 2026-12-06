using System;
using CommonFrameWork;
using LogEngine;
using UnityEngine;

public class OIGDPENIAMH : EOPCAFGGBCC
{
	public enum BKNJHLPMIKK
	{
		OperationActivity = 1,
		Theme = 2,
		Review = 9
	}

	public const uint HEPICAAODEH = 107u;

	public const uint FKLDJABCEEE = 10701u;

	public const uint MKAAECAEIBE = 10704u;

	public const uint GDEELNNJMHG = 10702u;

	public const uint NGFJKMPOEDG = 10706u;

	public const uint JEGCMMGCIDB = 10710u;

	public const uint BDLGAABEIPI = 10711u;

	public const uint GPAGEKGJGNK = 10713u;

	public const uint GGMLAIEFEGE = 10712u;

	public const uint DBAJGHKKDFC = 10703u;

	public const uint NNGDGAHNIKJ = 10708u;

	public const uint GCOPCJEFKAL = 10707u;

	public const uint GJAADDLABHI = 10705u;

	public const uint IDCGDFJGPOH = 10709u;

	public const uint BCBOCHCHBBN = 10714u;

	public const string IFGOHINPNLF = "{0}_Anniversary2nd_AnniversaryThemeId1FirstClick";

	public const string OJPEHNBNEOD = "{0}_Anniversary2nd_AnniversarySign1FirstClick";

	public const string CGBLHIMCCNE = "{0}_Anniversary2nd_AnniversarySign2FirstClick";

	public const string KMJKLECPCAB = "{0}_Anniversary2nd_AnniversarySkinFirstClick";

	public const string ONNPHCCPJGO = "{0}_Anniversary2nd_AnniversaryGachaFirstClick";

	public const string EOIIKNHLPNL = "{0}_Anniversary2nd_AnniversaryGiftFirstClick";

	public const string ECBJCLAMOKI = "{0}_Anniversary2nd_AnniversaryFirstPayFirstClick";

	public const string LPNJMBCIEMB = "{0}_Anniversary2nd_AnniversaryDelaySignFirstClick";

	public const string NPMHKEDFHEM = "{0}_Anniversary2nd_AnniversaryAcGachaFirstClick";

	public const string HPNDDAGGPCM = "{0}_Anniversary2nd_AnniversaryAnniversaryReviewFirstClick";

	public const string PMKHBEDGOPO = "{0}_Anniversary2nd_AnniversaryChrFirstClick";

	public const string BOHDPDMIPBM = "{0}_Anniversary2nd_AnniversaryAutoOpen";

	public const string OIODAFIIENI = "Anniversary2nd_AnniversaryLastOpenTime";

	public static bool HOEAHAOHELA()
	{
		EDMDMPHADHM dataById = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10713L);
		KHLHEMECDPM dataById2 = LKPKEOCIFAI.GFPDNAOJING.GetDataById(dataById.IMBDBDFDNLH);
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num < dataById2.MNHAHNPNCGH || (dataById2.DPNEGCDHJHI > 0 && num >= dataById2.DPNEGCDHJHI))
		{
			return false;
		}
		return DHGEEAHIPLP("{0}_Anniversary2nd_AnniversaryGiftFirstClick");
	}

	public static bool GCDAPINEFLN()
	{
		EDMDMPHADHM dataById = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10708L);
		IONLBPFBHCB dataById2 = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(dataById.IMBDBDFDNLH);
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num >= dataById2.PJGLDKEOBNI && num < dataById2.DPNEGCDHJHI)
		{
			return !Singleton<MLNAEGGEIGI>.Instance.KKEACBCCELD(dataById.IMBDBDFDNLH);
		}
		return false;
	}

	public static bool NJBOAEMCFAO()
	{
		EDMDMPHADHM dataById = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10711L);
		PPFOGGEBJNC dataById2 = LKPKEOCIFAI.GJLHJFLIMKG.GetDataById(dataById.IMBDBDFDNLH);
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num < dataById2.ACFFDNHHDGH || (dataById2.GINCOJIAGKC > 0 && num >= dataById2.GINCOJIAGKC))
		{
			return false;
		}
		if (DHGEEAHIPLP("{0}_Anniversary2nd_AnniversaryGachaFirstClick"))
		{
			return true;
		}
		return Singleton<HAICIEFCEOB>.Instance.KGJPLIIPIBB(dataById.IMBDBDFDNLH);
	}

	public bool FPICHOPJCDE()
	{
		return DLNHJDMLMDK();
	}

	public static bool NKMLNKNHCPP()
	{
		return DHGEEAHIPLP("{0}_Anniversary2nd_AnniversaryFirstPayFirstClick");
	}

	public void NIJCKENBIHJ()
	{
	}

	public static bool DNAIICBDGGK()
	{
		OLNBBCAONFF dataById = LKPKEOCIFAI.EGDBLNPADIB.GetDataById(107L);
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num < dataById.ACFFDNHHDGH || num >= dataById.EIDLLAIHCCC)
		{
			return false;
		}
		OIGDPENIAMH oIGDPENIAMH = Singleton<LKAAHHHFGCK>.Instance.BIEGNCPDFID<OIGDPENIAMH>(107u);
		if (oIGDPENIAMH == null)
		{
			LoggerHelper.Error("miss Anniversary2ndData!");
			return false;
		}
		return oIGDPENIAMH.HIIEBPJCGFN();
	}

	public static bool GJHNCHELCEF()
	{
		EDMDMPHADHM dataById = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10707L);
		if (!Singleton<AGGGDPHMFMI>.Instance.OEDNIKCDIDN(dataById.IMBDBDFDNLH))
		{
			return false;
		}
		if (DHGEEAHIPLP("{0}_Anniversary2nd_AnniversaryAcGachaFirstClick"))
		{
			return true;
		}
		return Singleton<AGGGDPHMFMI>.Instance.HIIEBPJCGFN(dataById.IMBDBDFDNLH);
	}

	public static bool DEDPHNPMMHC()
	{
		INDFLIBKFDM(10704u, out var OCFEEOEPOME, out var HAKHMKADMOO);
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num < OCFEEOEPOME || num >= HAKHMKADMOO)
		{
			return false;
		}
		if (DHGEEAHIPLP("{0}_Anniversary2nd_AnniversaryThemeId1FirstClick"))
		{
			return true;
		}
		EDMDMPHADHM dataById = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10704L);
		return Singleton<MGAKAMGODCN>.Instance.JLGFPBMFODC(dataById.IMBDBDFDNLH, 0u);
	}

	public static bool CGAKFKOBAMN()
	{
		EDMDMPHADHM dataById = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10703L);
		if (!Singleton<AGGGDPHMFMI>.Instance.OEDNIKCDIDN(dataById.IMBDBDFDNLH) || Singleton<AGGGDPHMFMI>.Instance.AGANGBMGGCI(dataById.IMBDBDFDNLH))
		{
			return false;
		}
		if (DHGEEAHIPLP("{0}_Anniversary2nd_AnniversaryDelaySignFirstClick"))
		{
			return true;
		}
		return Singleton<AGGGDPHMFMI>.Instance.HIIEBPJCGFN(dataById.IMBDBDFDNLH);
	}

	public static bool KADJLNDAMLM()
	{
		uint oMBILOIJOBB = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10701L).IMBDBDFDNLH;
		if (!Singleton<OCBCFICHHNP>.Instance.PPMGLENPLHL(oMBILOIJOBB))
		{
			return Singleton<OCBCFICHHNP>.Instance.OHBOILPDENG(oMBILOIJOBB);
		}
		return true;
	}

	public static bool ACKKFCHAOJC()
	{
		EDMDMPHADHM dataById = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10709L);
		if (!Singleton<AGGGDPHMFMI>.Instance.OEDNIKCDIDN(dataById.IMBDBDFDNLH) || Singleton<AGGGDPHMFMI>.Instance.AGANGBMGGCI(dataById.IMBDBDFDNLH))
		{
			return false;
		}
		if (DHGEEAHIPLP("{0}_Anniversary2nd_AnniversaryChrFirstClick"))
		{
			return true;
		}
		return Singleton<AGGGDPHMFMI>.Instance.HIIEBPJCGFN(dataById.IMBDBDFDNLH);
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

	public static void IHMFABCLMMA(bool FMDHHEJLPML)
	{
		PlayerPrefs.SetInt($"{Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK}_Anniversary2nd_AnniversaryAutoOpen", FMDHHEJLPML ? 1 : 0);
	}

	public static bool CPOFDNCJKNJ()
	{
		EDMDMPHADHM dataById = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10706L);
		if (!Singleton<AGGGDPHMFMI>.Instance.OEDNIKCDIDN(dataById.IMBDBDFDNLH) || Singleton<AGGGDPHMFMI>.Instance.AGANGBMGGCI(dataById.IMBDBDFDNLH))
		{
			return false;
		}
		if (DHGEEAHIPLP("{0}_Anniversary2nd_AnniversarySign2FirstClick"))
		{
			return true;
		}
		return Singleton<AGGGDPHMFMI>.Instance.HIIEBPJCGFN(dataById.IMBDBDFDNLH);
	}

	public static bool DLNHJDMLMDK()
	{
		return PlayerPrefs.GetInt($"{Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK}_Anniversary2nd_AnniversaryAutoOpen", 0) > 0;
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
				DALANANJKPD dataById4 = LKPKEOCIFAI.FHBIFFBLIIF.GetDataById(dataById.IMBDBDFDNLH);
				KCGABDGICPG dataById5 = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(dataById4.DJLAMPPNPGE[0]);
				FIIHKPPPKLA dataById6 = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(dataById5.JCBIJCJMMHJ);
				OCFEEOEPOME = dataById6.EFEEKGFGNAF();
				HAKHMKADMOO = dataById6.COCEFBFAFOA();
				break;
			}
			case 1u:
			{
				IONLBPFBHCB dataById3 = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(dataById.IMBDBDFDNLH);
				OCFEEOEPOME = dataById3.INGKKACELNO;
				HAKHMKADMOO = dataById3.ONICPOLHFEP;
				break;
			}
			case 9u:
			{
				uint num = dataById.IMBDBDFDNLH * 3600;
				OLNBBCAONFF dataById2 = LKPKEOCIFAI.EGDBLNPADIB.GetDataById(107L);
				OCFEEOEPOME = dataById2.OLFFCCHBKAN + num;
				HAKHMKADMOO = dataById2.JIPCEGJDGIF;
				break;
			}
			}
		}
	}

	public void MOEEIJKEIHH(Action OBEDKLNBJGK = null)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIAnniversary2ndWelfarePanel);
	}

	public static bool ECHMCOFPAID()
	{
		INDFLIBKFDM(10714u, out var OCFEEOEPOME, out var _);
		if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() < OCFEEOEPOME)
		{
			return false;
		}
		return DHGEEAHIPLP("{0}_Anniversary2nd_AnniversaryAnniversaryReviewFirstClick");
	}

	public static void HKCHOIEFKMC(uint GIANBBJADPH)
	{
		PGCDLFJOLEL.JLMFMPLFJFL("Anniversary2nd_AnniversaryLastOpenTime", (int)GIANBBJADPH);
	}

	public static bool DCPKIJPJKAD()
	{
		EDMDMPHADHM dataById = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10702L);
		if (!Singleton<AGGGDPHMFMI>.Instance.OEDNIKCDIDN(dataById.IMBDBDFDNLH) || Singleton<AGGGDPHMFMI>.Instance.AGANGBMGGCI(dataById.IMBDBDFDNLH))
		{
			return false;
		}
		if (DHGEEAHIPLP("{0}_Anniversary2nd_AnniversarySign1FirstClick"))
		{
			return true;
		}
		return Singleton<AGGGDPHMFMI>.Instance.HIIEBPJCGFN(dataById.IMBDBDFDNLH);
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

	public OIGDPENIAMH()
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

	public static uint BNDALANPANC()
	{
		return (uint)PGCDLFJOLEL.OOCOIBFDPPE("Anniversary2nd_AnniversaryLastOpenTime", 0);
	}

	public static uint IHNNIAGEKBF()
	{
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		EDMDMPHADHM dataById = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10705L);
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

	public bool HIIEBPJCGFN()
	{
		bool flag = KADJLNDAMLM();
		bool flag2 = DEDPHNPMMHC();
		bool flag3 = DCPKIJPJKAD();
		bool flag4 = CPOFDNCJKNJ();
		bool flag5 = KCMJJLLADOJ();
		bool flag6 = NJBOAEMCFAO();
		bool flag7 = HOEAHAOHELA();
		bool flag8 = NKMLNKNHCPP();
		bool flag9 = CGAKFKOBAMN();
		bool flag10 = GCDAPINEFLN();
		bool flag11 = GJHNCHELCEF();
		bool flag12 = ECHMCOFPAID();
		bool flag13 = NOILPNJKCHE();
		bool flag14 = ACKKFCHAOJC();
		return flag | flag2 | flag3 | flag4 | flag5 | flag6 | flag7 | flag8 | flag9 | flag10 | flag11 | flag13 | flag12 | flag14;
	}

	public static bool KCMJJLLADOJ()
	{
		if (DHGEEAHIPLP("{0}_Anniversary2nd_AnniversarySkinFirstClick"))
		{
			return true;
		}
		POAEMPEPFLG pOAEMPEPFLG = Singleton<LKAAHHHFGCK>.Instance.BIEGNCPDFID<POAEMPEPFLG>(108u);
		if (pOAEMPEPFLG == null)
		{
			LoggerHelper.Error("miss Anniversary2ndGachaData!");
			return false;
		}
		return pOAEMPEPFLG.HIIEBPJCGFN();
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
}
