using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DOIIAGHEEMJ
{
	public enum HCPFKKDOMCF
	{
		Name = 1,
		Avatar,
		BirthDay,
		Sign,
		AssistGun,
		Reputation,
		Medal,
		AvatarFrame
	}

	public enum CJCIBEDJDHC
	{
		Self = 1,
		Friend,
		Stranger,
		Black,
		Robot
	}

	[CompilerGenerated]
	private sealed class FHHAEPJAACK
	{
		public DOIIAGHEEMJ _003C_003E4__this;

		public HCPFKKDOMCF type;

		public FHHAEPJAACK()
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

		internal void HCGDNKAIAJB(int ret)
		{
			_003C_003E4__this.BNLLKIMMOEI(ret, (int)type);
		}
	}

	public Color JPFAFBOEIAE = new Color(OGHFECDKBND.KOEGBLJCBEI.r, OGHFECDKBND.KOEGBLJCBEI.g, OGHFECDKBND.KOEGBLJCBEI.b, 0.423f);

	private FOHJKELCBMJ NENGOOHEDMN;

	private Transform CIKOMNEDFOD;

	private uint ACHMOCHFMMA = Singleton<AccountNetCmdHandler>.Instance.IMLADKEHKMC();

	private uint BINOGPENJGJ = Singleton<AccountNetCmdHandler>.Instance.NIKEECHJPLN();

	private uint ABLGBKCNDAO = Singleton<AccountNetCmdHandler>.Instance.LPJBPGMHPIG();

	private uint AFBAFAKPKBD = Singleton<AccountNetCmdHandler>.Instance.AFHPCPOLGHK();

	private List<BOFNPIFOCII> PLJGEHIHGCK = new List<BOFNPIFOCII>();

	private RolePublicCmdData APOGHFCBNIE;

	private OLDEEANKNNL KAPPPNFJGGM;

	private HGCHPJOHMAA BDJGNACBIFC;

	public Transform IIOABMACGMK;

	public LuaBindingNew EBPOFLJGDIC;

	public Text CDOMPHMGAAG;

	public Text LCHLBFGHPDH;

	public Text KHGHOLHKKCM;

	public Text JMCDDFLFFNG;

	public GFButton HNBDNJKODHG;

	public Text FCLKDLHNBFB;

	public Text DMKKHGJDPBO;

	public RectTransform IAPPMOJIJJG;

	public RectTransform LFNIOCFMDGM;

	public GFButton HGOCJOABGHH;

	public TextFit IHAJHHNBFOI;

	public RectTransform ALFFJPBKBJN;

	public GFButton GEDGCPJHPGL;

	public RectTransform IFKNFLHEPFB;

	public Image MALNPKIIMMM;

	public RectTransform EDPIPBJKJAN;

	public GFButton FFEOGGOPAIE;

	public RectTransform OPHCIJMCOLI;

	public GFButton IMMJGMBKNAO;

	public RectTransform JLECHENBOCB;

	public RectTransform HNFKDOCBDGG;

	public Image DHOKFGLOGLB;

	public Image NALJPNKCLGL;

	public Image LOGOEFKCFON;

	public Image FFPBLKHJPBE;

	public Text AOKDBBGBLPG;

	public Text GCFCFFFDCND;

	public GFButton PJMNHHIHIIH;

	public RectTransform HMKEDHOFFNJ;

	public ScrollListChild LOBMHNBMPHA;

	public RectTransform HAGHDLFFCLG;

	public RectTransform PHOANPGFBOK;

	public RectTransform HBNAAACHOMF;

	public Image MFCJMHGPBPJ;

	public RectTransform EKFGGPOKIKI;

	public RectTransform NPJNBENHAJC;

	public RectTransform GEJJGIHFLEC;

	public RectTransform AGHGKBKBIBA;

	public RectTransform FJNLGBMLNAG;

	public GFButton BBFLFFAIFLJ;

	public Image LLGDBAECAJF;

	public ScrollListChild JDMGMMMNJLH;

	[CompilerGenerated]
	private void KHLABOHDJDP(string BELCNPIMCGB)
	{
		DHKANLEIBBF(BELCNPIMCGB, HCPFKKDOMCF.Medal);
		MHCKECCEIAH.MEHAAEBGLAJ(180014);
	}

	public void DJMFMDNEDBP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (APOGHFCBNIE.CKENMDODMMH != 0)
		{
			bool active = Singleton<BJMKLHLNMJL>.Instance.OPBICAHNPGK(36u) != 0;
			IFKNFLHEPFB.gameObject.SetActive(active);
		}
		else
		{
			IFKNFLHEPFB.gameObject.SetActive(value: false);
		}
	}

	public string MJIJPLDACEL(uint JJDBINEHHEK)
	{
		/*Error: stloc 142 (out-of-bounds)*/;
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0002: ldarga 56 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = (float)/*Error near IL_0007: Stack underflow*/;
		/*Error near IL_0007: Unknown opcode: 0xA8*/;
	}

	private void EFLBFBOGMOE()
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICommanderExchangeDialog, APOGHFCBNIE);
	}

	public void EMIGJHIDLIM()
	{
		GUIUtility.systemCopyBuffer = APOGHFCBNIE.FMMHLGLPKKM.ToString();
		MHCKECCEIAH.MEHAAEBGLAJ(7002);
	}

	public void EDAMFFMFPNG()
	{
		uint aEKPKNMDGKC = APOGHFCBNIE.MDEGFOMNGGA;
		if (APOGHFCBNIE.MDEGFOMNGGA == 0)
		{
			aEKPKNMDGKC = BINOGPENJGJ;
		}
		BOMJICLFGNB.OIEHENHOGHG oIEHENHOGHG = new BOMJICLFGNB.OIEHENHOGHG();
		oIEHENHOGHG.NJJGBKBEEOJ = (string BELCNPIMCGB) =>
		{
			DHKANLEIBBF(BELCNPIMCGB, HCPFKKDOMCF.Reputation);
			MHCKECCEIAH.MEHAAEBGLAJ(180014);
		};
		oIEHENHOGHG.AEKPKNMDGKC = aEKPKNMDGKC;
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICommonReputationModifyPanel, oIEHENHOGHG);
	}

	public DOIIAGHEEMJ(Transform IIHMKDNGOAA, FOHJKELCBMJ NENGOOHEDMN)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		this.NENGOOHEDMN = NENGOOHEDMN;
	}

	public void PKBKGFGNFBL(RolePublicCmdData DMLAAAJAFLL, bool NKGGHPAMPLD)
	{
		APOGHFCBNIE = DMLAAAJAFLL;
		if (DMLAAAJAFLL.KAPPEHLAOFG == 0)
		{
			APOGHFCBNIE.KAPPEHLAOFG = AFBAFAKPKBD;
		}
		OHAGNAIBKPJ(NKGGHPAMPLD);
		if (APOGHFCBNIE.CKENMDODMMH != 0 && APOGHFCBNIE.CKENMDODMMH != ACHMOCHFMMA)
		{
			AOIKLDHDCKF dataById = LKPKEOCIFAI.DCJPLGCDMPG.GetDataById(APOGHFCBNIE.CKENMDODMMH);
			bool flag = dataById.HJANMMINPGN != "";
			if (flag)
			{
				MALNPKIIMMM.sprite = APCFNMEIDEM.IDCLFCHCJHK("Item", dataById.HJANMMINPGN);
			}
			MFCJMHGPBPJ.KJKHOEOBEPE(flag);
			PHOANPGFBOK.KJKHOEOBEPE(flag);
		}
		else
		{
			MFCJMHGPBPJ.KJKHOEOBEPE(JLDANEKNAAH: false);
			PHOANPGFBOK.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		EKFGGPOKIKI.KJKHOEOBEPE(JLDANEKNAAH: true);
		DHOKFGLOGLB.KJKHOEOBEPE(JLDANEKNAAH: false);
		NPJNBENHAJC.KJKHOEOBEPE(JLDANEKNAAH: true);
		NALJPNKCLGL.KJKHOEOBEPE(JLDANEKNAAH: false);
		GEJJGIHFLEC.KJKHOEOBEPE(JLDANEKNAAH: true);
		LOGOEFKCFON.KJKHOEOBEPE(JLDANEKNAAH: false);
		AGHGKBKBIBA.KJKHOEOBEPE(JLDANEKNAAH: true);
		FFPBLKHJPBE.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (APOGHFCBNIE.IJDGGJOLAAM.Count <= 0)
		{
			return;
		}
		int num = 0;
		for (int num2 = APOGHFCBNIE.IJDGGJOLAAM.Count - 1; num2 >= 0; num2--)
		{
			AOIKLDHDCKF dataById2 = LKPKEOCIFAI.DCJPLGCDMPG.GetDataById(APOGHFCBNIE.IJDGGJOLAAM[num2]);
			if (num == 0 && dataById2.BJHIGAPDGBP != ACHMOCHFMMA)
			{
				DHOKFGLOGLB.sprite = APCFNMEIDEM.IDCLFCHCJHK("Item", dataById2.HJANMMINPGN);
				EKFGGPOKIKI.KJKHOEOBEPE(JLDANEKNAAH: false);
				DHOKFGLOGLB.KJKHOEOBEPE(JLDANEKNAAH: true);
				num++;
			}
			else if (num == 1 && dataById2.BJHIGAPDGBP != ACHMOCHFMMA)
			{
				NALJPNKCLGL.sprite = APCFNMEIDEM.IDCLFCHCJHK("Item", dataById2.HJANMMINPGN);
				NPJNBENHAJC.KJKHOEOBEPE(JLDANEKNAAH: false);
				NALJPNKCLGL.KJKHOEOBEPE(JLDANEKNAAH: true);
				num++;
			}
			else if (num == 2 && dataById2.BJHIGAPDGBP != ACHMOCHFMMA)
			{
				LOGOEFKCFON.sprite = APCFNMEIDEM.IDCLFCHCJHK("Item", dataById2.HJANMMINPGN);
				GEJJGIHFLEC.KJKHOEOBEPE(JLDANEKNAAH: false);
				LOGOEFKCFON.KJKHOEOBEPE(JLDANEKNAAH: true);
				num++;
			}
			else if (num == 3 && dataById2.BJHIGAPDGBP != ACHMOCHFMMA)
			{
				FFPBLKHJPBE.sprite = APCFNMEIDEM.IDCLFCHCJHK("Item", dataById2.HJANMMINPGN);
				AGHGKBKBIBA.KJKHOEOBEPE(JLDANEKNAAH: false);
				FFPBLKHJPBE.KJKHOEOBEPE(JLDANEKNAAH: true);
				num++;
			}
		}
	}

	public void MHEEICBDOEE()
	{
		if (BDJGNACBIFC != null)
		{
			BDJGNACBIFC.MHEEICBDOEE();
			BDJGNACBIFC = null;
		}
		if (KAPPPNFJGGM != null)
		{
			KAPPPNFJGGM.MHEEICBDOEE();
		}
		if (PLJGEHIHGCK != null)
		{
			for (int i = 0; i < PLJGEHIHGCK.Count; i++)
			{
				PLJGEHIHGCK.get_Item(i).MHEEICBDOEE();
			}
		}
		Singleton<BJMKLHLNMJL>.Instance.NGNMNNJEEIP();
		Singleton<MessageSystemEx>.Instance.RemoveListener(1150u, DJMFMDNEDBP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1607u, LDIOIBNFNOD);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1608u, JPMPOCMNGNC);
	}

	[CompilerGenerated]
	private void GLEKGGBHODC(string BELCNPIMCGB)
	{
		DHKANLEIBBF(BELCNPIMCGB, HCPFKKDOMCF.Name);
	}

	public void MILKJALDAIM()
	{
		AOIKLDHDCKF dataById = LKPKEOCIFAI.DCJPLGCDMPG.GetDataById(APOGHFCBNIE.CKENMDODMMH);
		MALNPKIIMMM.sprite = APCFNMEIDEM.IDCLFCHCJHK("Item", dataById.HJANMMINPGN);
		MFCJMHGPBPJ.KJKHOEOBEPE(APOGHFCBNIE.CKENMDODMMH != 0 && APOGHFCBNIE.CKENMDODMMH != ACHMOCHFMMA);
		PHOANPGFBOK.KJKHOEOBEPE(APOGHFCBNIE.CKENMDODMMH == 0 || APOGHFCBNIE.CKENMDODMMH == ACHMOCHFMMA);
	}

	public void LDGGLKMDPDJ()
	{
		uint aEKPKNMDGKC = APOGHFCBNIE.CKENMDODMMH;
		if (APOGHFCBNIE.CKENMDODMMH == 0)
		{
			aEKPKNMDGKC = ACHMOCHFMMA;
		}
		Action<string> nJJGBKBEEOJ = (string BELCNPIMCGB) =>
		{
			DHKANLEIBBF(BELCNPIMCGB, HCPFKKDOMCF.Medal);
			MHCKECCEIAH.MEHAAEBGLAJ(180014);
		};
		FPHIBFOFFFH.MGMOAIGJEJK mGMOAIGJEJK = new FPHIBFOFFFH.MGMOAIGJEJK();
		mGMOAIGJEJK.NJJGBKBEEOJ = nJJGBKBEEOJ;
		mGMOAIGJEJK.AEKPKNMDGKC = aEKPKNMDGKC;
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICommonMedalModifyPanel, mGMOAIGJEJK);
	}

	public void FIOMPCCMFMB()
	{
		if (APOGHFCBNIE.FMMHLGLPKKM == Singleton<AccountNetCmdHandler>.Instance.GetUID())
		{
			string aEKPKNMDGKC = "";
			if (APOGHFCBNIE.MOLMKCBPIAH != null && APOGHFCBNIE.MOLMKCBPIAH != "")
			{
				aEKPKNMDGKC = APOGHFCBNIE.MOLMKCBPIAH;
			}
			PIHFLPPAFDM.GAPNAOCHGIF gAPNAOCHGIF = new PIHFLPPAFDM.GAPNAOCHGIF();
			gAPNAOCHGIF.AEKPKNMDGKC = aEKPKNMDGKC;
			gAPNAOCHGIF.NJJGBKBEEOJ = (string BELCNPIMCGB) =>
			{
				DHKANLEIBBF(BELCNPIMCGB, HCPFKKDOMCF.Name);
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICommonSelfModifyPanel, gAPNAOCHGIF);
		}
		else if (APOGHFCBNIE.IOAGMPDHOMG != null && APOGHFCBNIE.IOAGMPDHOMG != "")
		{
			_ = APOGHFCBNIE.IOAGMPDHOMG;
		}
	}

	private void OHAGNAIBKPJ(bool NKGGHPAMPLD)
	{
		GNJMFHECCPD();
		AHGCKBIKGOK();
		BCIGLPDPGCI();
		JANLHDPAOBM();
		NENDLLLFDLC(CJCIBEDJDHC.Self);
		JLECHENBOCB.KJKHOEOBEPE(JLDANEKNAAH: true);
		HNBDNJKODHG.KJKHOEOBEPE(JLDANEKNAAH: true);
		HGOCJOABGHH.interactable = true;
		HNBDNJKODHG.interactable = true;
		GEDGCPJHPGL.interactable = true;
		KAPPPNFJGGM.ILIHPGHBMPM(APOGHFCBNIE.GDCAAELMKBE, APOGHFCBNIE.FNECFFMCLPM == CKAPHICAFCE.Female);
		KAPPPNFJGGM.LPIAEEAFBBO(APOGHFCBNIE.KAPPEHLAOFG);
	}

	public void KAEGBNPKDIA()
	{
		string aEKPKNMDGKC = "";
		if (APOGHFCBNIE.PDHMHNHKIIP != null && APOGHFCBNIE.PDHMHNHKIIP != "")
		{
			aEKPKNMDGKC = APOGHFCBNIE.PDHMHNHKIIP;
		}
		Action<string> nJJGBKBEEOJ = (string BELCNPIMCGB) =>
		{
			DHKANLEIBBF(BELCNPIMCGB, HCPFKKDOMCF.Sign);
		};
		JKKBMDDFBFH.LOFCBCMDFHI lOFCBCMDFHI = new JKKBMDDFBFH.LOFCBCMDFHI();
		lOFCBCMDFHI.NJJGBKBEEOJ = nJJGBKBEEOJ;
		lOFCBCMDFHI.AEKPKNMDGKC = aEKPKNMDGKC;
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICommonSignModifyPanel, lOFCBCMDFHI);
	}

	private void KFEMAGMFJJC()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(1608u, JPMPOCMNGNC);
		Singleton<MessageSystemEx>.Instance.AddListener(1150u, DJMFMDNEDBP);
		Singleton<MessageSystemEx>.Instance.AddListener(1607u, LDIOIBNFNOD);
	}

	public void NIAEDPLPIOK()
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICommonAvatarModifyPanel);
	}

	[CompilerGenerated]
	private void HDJNECOGKKC(GameObject BPHHALPPCME)
	{
		LDGGLKMDPDJ();
	}

	private void LDIOIBNFNOD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		FJNLGBMLNAG.KJKHOEOBEPE(Singleton<BJMKLHLNMJL>.Instance.OPBICAHNPGK(37u) != 0);
	}

	public void DHKANLEIBBF(string BELCNPIMCGB, HCPFKKDOMCF PAPJDGEPNMB)
	{
		FHHAEPJAACK fHHAEPJAACK = new FHHAEPJAACK();
		fHHAEPJAACK._003C_003E4__this = this;
		fHHAEPJAACK.type = PAPJDGEPNMB;
		FPMEMJGMAJF jJKNCOLEFOO = (int ret) =>
		{
			fHHAEPJAACK._003C_003E4__this.BNLLKIMMOEI(ret, (int)fHHAEPJAACK.type);
		};
		switch (fHHAEPJAACK.type)
		{
		case HCPFKKDOMCF.Name:
			Singleton<AccountNetCmdHandler>.Instance.JBFMDLCHDPJ(BELCNPIMCGB, jJKNCOLEFOO);
			break;
		case HCPFKKDOMCF.Sign:
			Singleton<AccountNetCmdHandler>.Instance.BLOEFEILKOC(BELCNPIMCGB, jJKNCOLEFOO);
			break;
		case HCPFKKDOMCF.Avatar:
			Singleton<AccountNetCmdHandler>.Instance.FONHMGIIMGH(uint.Parse(BELCNPIMCGB), jJKNCOLEFOO);
			break;
		case HCPFKKDOMCF.AvatarFrame:
			Singleton<AccountNetCmdHandler>.Instance.AACCNKHKJNC(uint.Parse(BELCNPIMCGB), jJKNCOLEFOO);
			break;
		case HCPFKKDOMCF.Reputation:
			Singleton<AccountNetCmdHandler>.Instance.HOEIOHJNNIN(uint.Parse(BELCNPIMCGB), jJKNCOLEFOO);
			break;
		case HCPFKKDOMCF.Medal:
			Singleton<AccountNetCmdHandler>.Instance.BIJLLHAGPGP(uint.Parse(BELCNPIMCGB), jJKNCOLEFOO);
			break;
		default:
			Debug.LogError("Invalid ModifyType");
			break;
		}
	}

	[CompilerGenerated]
	private void MBFGKHDNNMB(GameObject BPHHALPPCME)
	{
		EMIGJHIDLIM();
	}

	public void GNJMFHECCPD()
	{
		if (KAPPPNFJGGM == null)
		{
			Transform iIHMKDNGOAA = UnityEngine.Object.Instantiate(LOBMHNBMPHA.childItem, LFNIOCFMDGM);
			KAPPPNFJGGM = new OLDEEANKNNL(iIHMKDNGOAA);
			KAPPPNFJGGM.AEODKCAPBCM(NMBFAHLNFFF: false);
		}
		if (BDJGNACBIFC == null && APOGHFCBNIE.MDEGFOMNGGA != 0)
		{
			_ = APOGHFCBNIE.MDEGFOMNGGA;
			BDJGNACBIFC = new HGCHPJOHMAA();
			BDJGNACBIFC.BIPHEMFGAFD(IAPPMOJIJJG);
			BDJGNACBIFC.AEODKCAPBCM(NMBFAHLNFFF: false);
		}
		GEDGCPJHPGL.gameObject.SetActive(APOGHFCBNIE.CKENMDODMMH != 0);
		KAPPPNFJGGM.AEODKCAPBCM(NMBFAHLNFFF: true);
		KAPPPNFJGGM.NHICJPKDHFC(NIAEDPLPIOK);
		if (BDJGNACBIFC != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(BBFLFFAIFLJ.gameObject).onClick = (GameObject BPHHALPPCME) =>
			{
				EDAMFFMFPNG();
			};
		}
		if (APOGHFCBNIE.CKENMDODMMH != 0)
		{
			MHCKECCEIAH.DCCGIKDBLPO(GEDGCPJHPGL.gameObject).onClick = (GameObject BPHHALPPCME) =>
			{
				LDGGLKMDPDJ();
			};
		}
		MHCKECCEIAH.DCCGIKDBLPO(HGOCJOABGHH.gameObject).onClick = (GameObject BPHHALPPCME) =>
		{
			KAEGBNPKDIA();
		};
		MHCKECCEIAH.DCCGIKDBLPO(HNBDNJKODHG.gameObject).onClick = (GameObject BPHHALPPCME) =>
		{
			FIOMPCCMFMB();
		};
		MHCKECCEIAH.DCCGIKDBLPO(IMMJGMBKNAO.gameObject).onClick = (GameObject BPHHALPPCME) =>
		{
			EMIGJHIDLIM();
		};
		bool flag = Singleton<NCKLJKNEGLD>.Instance.DLDODDIOEEN(100030) == 1;
		if (HNPDKPBBNJF.HCFFOKPHEBK())
		{
			PJMNHHIHIIH.gameObject.SetActive(!HHAPOIFGEMN.NCICHELCNFC() & flag);
		}
		else
		{
			PJMNHHIHIIH.gameObject.SetActive(flag);
		}
		MHCKECCEIAH.DCCGIKDBLPO(PJMNHHIHIIH.gameObject).onClick = (GameObject BPHHALPPCME) =>
		{
			EFLBFBOGMOE();
		};
	}

	public void MGGLKKGJDED(Transform BPNAMLNEDMJ, Transform NMMILDIJDLE)
	{
		if (NMMILDIJDLE != null)
		{
			CIKOMNEDFOD = NMMILDIJDLE;
			MHCKECCEIAH.CDGBJPIFIIN(BPNAMLNEDMJ.gameObject, NMMILDIJDLE.gameObject);
		}
		KFEMAGMFJJC();
	}

	public void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		CDOMPHMGAAG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_UID");
		LCHLBFGHPDH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PlayerInfoNum");
		KHGHOLHKKCM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PlayerName");
		JMCDDFLFFNG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RemarkName");
		HNBDNJKODHG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Rename");
		FCLKDLHNBFB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PlayerLvNum");
		DMKKHGJDPBO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PlayerExpNum");
		IAPPMOJIJJG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ReputationTitle");
		LFNIOCFMDGM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PlayerAvatar");
		HGOCJOABGHH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Signature");
		IHAJHHNBFOI = EBPOFLJGDIC.GMBACJEEACH<TextFit>("mText_Signature");
		ALFFJPBKBJN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("MTrans_GrpTextSignature");
		GEDGCPJHPGL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Medal");
		IFKNFLHEPFB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_MedalRedPoint");
		MALNPKIIMMM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_MedalIcon");
		EDPIPBJKJAN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Actions");
		FFEOGGOPAIE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_CheckIn");
		OPHCIJMCOLI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LookOverRedPoint");
		IMMJGMBKNAO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Copy");
		JLECHENBOCB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpExp");
		HNFKDOCBDGG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpUID");
		DHOKFGLOGLB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_01");
		NALJPNKCLGL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_02");
		LOGOEFKCFON = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_03");
		FFPBLKHJPBE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_04");
		AOKDBBGBLPG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Attachment");
		GCFCFFFDCND = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_GetOrder");
		PJMNHHIHIIH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Exchange");
		HMKEDHOFFNJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LookOverRedPoint0");
		LOBMHNBMPHA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_PlayerAvatar");
		HAGHDLFFCLG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnBadgeIcon");
		PHOANPGFBOK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NoIcon");
		HBNAAACHOMF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ReputationNo");
		MFCJMHGPBPJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mMedal_Icon");
		EKFGGPOKIKI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_No01");
		NPJNBENHAJC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_No02");
		GEJJGIHFLEC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_No03");
		AGHGKBKBIBA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_No04");
		FJNLGBMLNAG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTransReputaNoRedPoint");
		BBFLFFAIFLJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Add");
		LLGDBAECAJF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_MonthCard");
		JDMGMMMNJLH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_Achieve");
	}

	public void AHGCKBIKGOK(bool NKGGHPAMPLD = false)
	{
		if (string.IsNullOrEmpty(APOGHFCBNIE.IOAGMPDHOMG))
		{
			KHGHOLHKKCM.text = APOGHFCBNIE.MOLMKCBPIAH;
		}
		else
		{
			KHGHOLHKKCM.text = APOGHFCBNIE.MOLMKCBPIAH + "(#" + APOGHFCBNIE.IOAGMPDHOMG + ")";
		}
		LLGDBAECAJF.KJKHOEOBEPE(APOGHFCBNIE.KNKHBGHONKN());
		uint num = APOGHFCBNIE.LDGIGHCJCIM;
		uint num2 = 0u;
		if (APOGHFCBNIE.CBLHHMLLKCE < Singleton<AccountNetCmdHandler>.Instance.FJJKMLCPGFP())
		{
			num2 = LKPKEOCIFAI.PCCIAPPBHLG.GetDataById(APOGHFCBNIE.CBLHHMLLKCE + 1).GOLBJICPKEE;
			DMKKHGJDPBO.text = num + "/" + num2;
		}
		else
		{
			OMFMIFFICBG dataById = LKPKEOCIFAI.PCCIAPPBHLG.GetDataById(Singleton<AccountNetCmdHandler>.Instance.FJJKMLCPGFP());
			num2 = dataById.GOLBJICPKEE;
			num = dataById.GOLBJICPKEE;
			DMKKHGJDPBO.text = HOMJKCMHFCE.OEFJKLGKDEC(111045);
		}
		HNFKDOCBDGG.gameObject.SetActive(value: true);
		if (NKGGHPAMPLD)
		{
			CDOMPHMGAAG.text = Singleton<AccountNetCmdHandler>.Instance.GetUID().ToString();
		}
		else
		{
			CDOMPHMGAAG.text = APOGHFCBNIE.FMMHLGLPKKM.ToString();
		}
		FCLKDLHNBFB.text = MJIJPLDACEL(APOGHFCBNIE.CBLHHMLLKCE);
		if (APOGHFCBNIE.MDEGFOMNGGA != 0 && APOGHFCBNIE.MDEGFOMNGGA != BINOGPENJGJ)
		{
			HBNAAACHOMF.KJKHOEOBEPE(JLDANEKNAAH: false);
			BDJGNACBIFC.IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		else
		{
			HBNAAACHOMF.KJKHOEOBEPE(JLDANEKNAAH: true);
			BDJGNACBIFC.IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		FJNLGBMLNAG.KJKHOEOBEPE(Singleton<BJMKLHLNMJL>.Instance.OPBICAHNPGK(37u) != 0);
		if (KAPPPNFJGGM != null)
		{
			KAPPPNFJGGM.LIECKMJFODD(Singleton<BJMKLHLNMJL>.Instance.OPBICAHNPGK(12u) != 0 || Singleton<BJMKLHLNMJL>.Instance.OPBICAHNPGK(39u) != 0);
		}
		if (BDJGNACBIFC != null)
		{
			BDJGNACBIFC.JDICMDMNGHK(APOGHFCBNIE);
		}
		if (APOGHFCBNIE.CKENMDODMMH != 0)
		{
			IFKNFLHEPFB.gameObject.SetActive(Singleton<BJMKLHLNMJL>.Instance.OPBICAHNPGK(36u) != 0);
		}
		else
		{
			IFKNFLHEPFB.gameObject.SetActive(value: false);
		}
	}

	public void JANLHDPAOBM()
	{
		List<uint> list = new List<uint>();
		for (int i = 0; i < LKPKEOCIFAI.CBJLLPDEMMA.Count; i++)
		{
			HFNGFKHEJMG hFNGFKHEJMG = LKPKEOCIFAI.CBJLLPDEMMA[i];
			int num = Singleton<MGBNOPPFPEK>.Instance.FMJDDPBAGCG(hFNGFKHEJMG.IHCHOJFOAAJ);
			CNELBGNBNPF dataById = LKPKEOCIFAI.HNPEAAGFNKJ.GetDataById(num);
			list.Add(dataById.BGCCEOICDBK);
		}
		for (int j = 0; j <= 4; j++)
		{
			BOFNPIFOCII bOFNPIFOCII = null;
			if (j >= PLJGEHIHGCK.Count)
			{
				bOFNPIFOCII = new BOFNPIFOCII();
				bOFNPIFOCII.BIPHEMFGAFD(JDMGMMMNJLH.childItem, JDMGMMMNJLH.transform);
				PLJGEHIHGCK.Add(bOFNPIFOCII);
			}
			else
			{
				bOFNPIFOCII = PLJGEHIHGCK.get_Item(j);
			}
			int num2 = 0;
			string hJANMMINPGN = LKPKEOCIFAI.CBJLLPDEMMA.GetDataById(j + 1).HJANMMINPGN;
			num2 = (int)Singleton<MGBNOPPFPEK>.Instance.POIIGMOMBGB((uint)j);
			bOFNPIFOCII.PKBKGFGNFBL(num2, hJANMMINPGN);
		}
		GCFCFFFDCND.text = HOMJKCMHFCE.OEFJKLGKDEC(104067);
		AOKDBBGBLPG.text = HOMJKCMHFCE.OEFJKLGKDEC(104066);
	}

	[CompilerGenerated]
	private void JMOLDLLCMAI(GameObject BPHHALPPCME)
	{
		EFLBFBOGMOE();
	}

	public void BCIGLPDPGCI()
	{
		if (string.IsNullOrEmpty(APOGHFCBNIE.PDHMHNHKIIP))
		{
			IHAJHHNBFOI.text = HOMJKCMHFCE.OEFJKLGKDEC(100013);
			IHAJHHNBFOI.color = JPFAFBOEIAE;
		}
		else
		{
			IHAJHHNBFOI.text = APOGHFCBNIE.PDHMHNHKIIP;
			IHAJHHNBFOI.color = OGHFECDKBND.AEGHICAGGAE;
		}
	}

	[CompilerGenerated]
	private void LLIGNDLLKMK(GameObject BPHHALPPCME)
	{
		FIOMPCCMFMB();
	}

	public void OCNNDHFIKMC()
	{
		BDJGNACBIFC.JDICMDMNGHK(APOGHFCBNIE);
	}

	[CompilerGenerated]
	private void PFFLHGMJMPE(GameObject BPHHALPPCME)
	{
		EDAMFFMFPNG();
	}

	[CompilerGenerated]
	private void MDIHJEMEONC(string BELCNPIMCGB)
	{
		DHKANLEIBBF(BELCNPIMCGB, HCPFKKDOMCF.Reputation);
		MHCKECCEIAH.MEHAAEBGLAJ(180014);
	}

	private void NENDLLLFDLC(CJCIBEDJDHC NMNBBPJFOJE)
	{
		EDPIPBJKJAN.KJKHOEOBEPE(NMNBBPJFOJE == CJCIBEDJDHC.Robot);
		EDPIPBJKJAN.KJKHOEOBEPE(NMNBBPJFOJE == CJCIBEDJDHC.Self);
	}

	private void JPMPOCMNGNC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (KAPPPNFJGGM != null)
		{
			bool bLMAOJBOADE = Singleton<BJMKLHLNMJL>.Instance.OPBICAHNPGK(12u) != 0 || Singleton<BJMKLHLNMJL>.Instance.OPBICAHNPGK(39u) != 0;
			KAPPPNFJGGM.LIECKMJFODD(bLMAOJBOADE);
		}
	}

	[CompilerGenerated]
	private void JOILPGBAEHB(GameObject BPHHALPPCME)
	{
		KAEGBNPKDIA();
	}

	public void BNLLKIMMOEI(int FBALCCPOKGO, int PAPJDGEPNMB)
	{
		if (FBALCCPOKGO == -1000001)
		{
			switch (PAPJDGEPNMB)
			{
			case 1:
				PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(7001));
				AHGCKBIKGOK();
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UICommonSelfModifyPanel);
				break;
			case 4:
				PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(7001));
				BCIGLPDPGCI();
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UICommonSignModifyPanel);
				break;
			case 2:
				KAPPPNFJGGM.ILIHPGHBMPM(APOGHFCBNIE.GDCAAELMKBE, APOGHFCBNIE.FNECFFMCLPM == CKAPHICAFCE.Female);
				break;
			case 8:
				KAPPPNFJGGM.LPIAEEAFBBO(APOGHFCBNIE.KAPPEHLAOFG);
				break;
			case 6:
				OCNNDHFIKMC();
				break;
			case 7:
				MILKJALDAIM();
				break;
			}
		}
	}

	[CompilerGenerated]
	private void IOOMFMDNGEP(string BELCNPIMCGB)
	{
		DHKANLEIBBF(BELCNPIMCGB, HCPFKKDOMCF.Sign);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
