using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CPJMPOBKCPC : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public struct EBKJJNAKCDL
	{
		public uint HLGOBEKGCCA;

		public int JOFKANPGNHN;
	}

	public struct DMLPCELDONE
	{
		public uint HFECNFHCGGM;

		public int MBDABOECGJH;

		public bool BAHAOJPLAEG;

		public bool CLKKKGMFCLD;
	}

	[CompilerGenerated]
	private sealed class OFHNCGAPCJE
	{
		public uint costItemNum;

		public CPJMPOBKCPC _003C_003E4__this;

		public OFHNCGAPCJE()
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

		internal bool JGCAAKECAGN(int curRaidTimes)
		{
			if (curRaidTimes <= 0)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(601));
				return false;
			}
			if (!Singleton<KPCJJPMADCP>.Instance.BDBJILMGCHD(costItemNum * (uint)curRaidTimes))
			{
				return false;
			}
			for (int i = 0; i < _003C_003E4__this.KLBAGJAAHKG.MHJMDENCIDI.OMLJOLDNBOE.Count; i++)
			{
				uint kOKKEMABOMA = _003C_003E4__this.KLBAGJAAHKG.MHJMDENCIDI.OMLJOLDNBOE[i];
				long num = _003C_003E4__this.KLBAGJAAHKG.MHJMDENCIDI.DNKINNAGKKE[i] * curRaidTimes;
				if (Singleton<KPCJJPMADCP>.Instance.GDJPJPKHPOA(kOKKEMABOMA, (uint)num))
				{
					return false;
				}
			}
			return true;
		}
	}

	[CompilerGenerated]
	private sealed class JOFFNGLJPFJ
	{
		public PDAFOIPJKBJ item;

		public CPJMPOBKCPC _003C_003E4__this;

		public JOFFNGLJPFJ()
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

		internal void HJJLLMGPIAA(GameObject go)
		{
			_003C_003E4__this.ANCINCNHBEF(item);
		}
	}

	[CompilerGenerated]
	private sealed class ELGAHNLOKEB
	{
		public CPJMPOBKCPC _003C_003E4__this;

		public MCDCJFPOFPB.DOEPMJFOPAK param;

		internal void PGNMDEOOEMP(int code)
		{
			if (code == -1000001)
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIBatHardAnalysisDialog, param);
			}
		}

		internal void PDFOAGMBFLJ()
		{
			_003C_003E4__this.BJKJLDGBGOL();
			_003C_003E4__this.KNLOEPNJDIK.SetTrigger("GrpRight_FadeIn");
			_003C_003E4__this.KNLOEPNJDIK.SetTrigger("GrpContent_Analysis_FadeIn");
		}

		public ELGAHNLOKEB()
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
	private sealed class BINEINDKKDB
	{
		public uint enemyId;

		public CPJMPOBKCPC _003C_003E4__this;

		internal void OJPHCKOMKAA(GameObject go)
		{
			_003C_003E4__this.CEEEJPLHKLN(enemyId);
		}

		public BINEINDKKDB()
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

	private uint FEKFMOEGPFJ;

	private int HNLAHPKCBMC;

	private int LGNHNDGNDGN;

	private int HMAKLDEJICA;

	private uint OHAPIKODIHL;

	private Color NADGGPPKJHP;

	private bool NJLNEANMNIN;

	private bool EAABLINPOFO;

	private bool KDLKIKDIPLN;

	private bool FCCGMABLDJL;

	private bool MGFIBMBFLMA;

	private bool FDOPEKJNOAG;

	private string OGCHEHECAII;

	private uint APCAIDKNHLB;

	private AMHABFANAKA ACMELIIHHHB;

	private int OILALMBJAIK;

	private ulong BOIMINDJIPE;

	private Animator LLPCNOOLHGC;

	private static int LOABIALIPED;

	private static int LNODDMPCHIG;

	private uint BEIGALHEFAI;

	private uint POBLBKCDCFF;

	private List<PDAFOIPJKBJ> GEOPHJGFBDP = new List<PDAFOIPJKBJ>();

	private PDAFOIPJKBJ BCANOIADPFE;

	private bool BDHCDCGFCMM = true;

	private PDAFOIPJKBJ COAHGHPEDDP;

	private bool OLOOIPIAEHA;

	private AFCKECHJEKA PIKAHMLIMBM;

	private List<NMMLJFEIGFD> OIEBKFCNLCK = new List<NMMLJFEIGFD>();

	private int LEGIPCNMENK;

	private int OBDCJJGFLDA;

	private bool FMDFAGLILCK;

	private bool OBIKOKFDLCH;

	private OIJFLKHENML CFBPECFINIH;

	private bool? JLCMJKNIPIP;

	private AFCKECHJEKA KLBAGJAAHKG;

	private int KPHMIKPDGJC;

	private OJKLJBHFLLF IMBAOKAEAEB;

	private HNOIJIAPLAD LKMLFKCBOPF;

	private HHJMIOFNAOC KKOPLAMDPIG;

	private bool MLEFEFPOLPO;

	private int PDJNLEHNPPL;

	private float? MPFNOKGDOHN;

	private uint OAHOKDEBDLE;

	private List<DMHOHOIPPAF> KOEGNFACIAL = new List<DMHOHOIPPAF>();

	private List<AAMIONOAJFP> JIELGCJKMNM = new List<AAMIONOAJFP>();

	private uint JJPCEAJCCEP;

	private List<MJHJCPICCOD> DDLKLMMAMDN = new List<MJHJCPICCOD>();

	private List<MJHJCPICCOD> CKHFPBEGKPJ = new List<MJHJCPICCOD>();

	private List<MJHJCPICCOD> MMIBIOJMNHK = new List<MJHJCPICCOD>();

	private List<FDJMKKJAIGE> EFCMPJLFMHB = new List<FDJMKKJAIGE>();

	private const int PPCKLOGENAA = 1;

	private const int PKLHELKDGEA = 2;

	private const int GPGOFOPPGEA = 3;

	private const int HFNGKCGCFJH = 4;

	private const int BBBAFOKCFHA = 5;

	private const int IOMJFNOBJIK = 6;

	private LuaBindingNew EBPOFLJGDIC;

	private Text NKFLLBODAHL;

	private Text HEDHMMMFFAB;

	private Component ABPCCMNKLBL;

	private RectTransform FEMIDAPHIGN;

	private GFButton CNIINIAEBBJ;

	private GFButton GJFKJBCODGE;

	private Text FPEEIBOAPIJ;

	private RectTransform DMIKCECDGDC;

	private RectTransform DHNEJFKBHCM;

	private Button OMBLGEKENFA;

	private Button JIJFBPOCODN;

	private RectTransform JEDCPFPIGPG;

	private Text DCLHIBHKHKB;

	private RectTransform KLGPDLHHNBH;

	private GFButton NAOJIKOGCMD;

	private RectTransform PKIPOLOAHLH;

	private RectTransform AANNLLBCPNA;

	private GFButton FNAICLPGFJO;

	private RectTransform JAKBNMHKFKL;

	private RectTransform KCIKHAJAENA;

	private GFButton NNECMNMADMK;

	private RectTransform OPKAKDPBFLM;

	private RectTransform JNLBDJOCENB;

	private GFButton DEFEKCCEGHG;

	private RectTransform OOOBJGHAEEI;

	private RectTransform ADJPNNADOCP;

	private Image CMFAAAAEAMF;

	private Text AGBBIOKBAGB;

	private RectTransform NGAHDLCHJLE;

	private Button LKCDBAIEFKO;

	private Animator JCBBJGAKIOL;

	private Animator CMAIEMOHENC;

	private Animator OKPDIGJEKKB;

	private Animator JICKFIDGJGK;

	private Text CIJNKIBPJNL;

	private Text FANDGABLLPP;

	private Text ENLFHBKPHGO;

	private RectTransform NNOPGIEGMPN;

	private RectTransform AGHBOLGMLBE;

	private Animator KNLOEPNJDIK;

	private Image NGOMPBNBGJO;

	private RectTransform CKLJDPPCFCP;

	private Text ICKGFLAIPBJ;

	private RectTransform DALOJGKBKMG;

	private Text APCGOKGBMKG;

	private Text ALHHIKCCEPA;

	private ScrollRect LNNDBEFAGOG;

	private RectTransform BCCPMNKIBEM;

	private Animator HCMMKBGBALP;

	private RectTransform JNDHKOFICKO;

	private GFButton FFJOCDKFOPF;

	private RectTransform NGNPMGJDMDH;

	private TextFit KICFFPPPMPJ;

	private GFButton HFLGLJBNFBP;

	private Animator KOCPFDNNGBF;

	private RectTransform FLLOKEMAJBG;

	private GFButton KNINCJKMALP;

	private RectTransform MAPPPADFFEB;

	private RectTransform AEJKHIPKDNJ;

	private RectTransform OPMCAAFEACI;

	private RectTransform CNCGEFLLPFE;

	private void PJDBHIFDAPJ()
	{
		FEKFMOEGPFJ = 0u;
		HNLAHPKCBMC = 0;
		LGNHNDGNDGN = 0;
		HMAKLDEJICA = -1;
		uint num = LKPKEOCIFAI.HJEOEEHIBHG.NHPCOEIKKFL;
		uint num2 = (OHAPIKODIHL = ((num != 0) ? num : 99u));
		if (num != 0)
		{
			OHAPIKODIHL = num2 - Singleton<KILGDGPEMBF>.Instance.KPCMPBNGIAI;
		}
		NADGGPPKJHP = AGBBIOKBAGB.color;
		NJLNEANMNIN = true;
		EAABLINPOFO = true;
		KDLKIKDIPLN = true;
		FCCGMABLDJL = true;
		MGFIBMBFLMA = true;
		FDOPEKJNOAG = true;
	}

	private void EFIFMHNLHOF()
	{
		for (int num = EFCMPJLFMHB.Count - 1; num >= 0; num--)
		{
			EFCMPJLFMHB.get_Item(num).GCOIBHGFMOC();
		}
		EFCMPJLFMHB.Clear();
	}

	[CompilerGenerated]
	private void CKCNNOICEAG(GameObject PJIBLJBPEAO)
	{
		BBHGCOOAMNI();
	}

	private void HGFDGDHJPPJ()
	{
		DLHAOHNLNBL lCHDHKPOFMB = new DLHAOHNLNBL
		{
			KGKBBHMKDGP = 1
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComGuideDialogV2PPT, lCHDHKPOFMB);
	}

	private void ANCINCNHBEF(PDAFOIPJKBJ OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI == null)
		{
			return;
		}
		bool flag = COAHGHPEDDP != null && COAHGHPEDDP.ALIJFKIGCGC.IHCHOJFOAAJ != OIAPNLFMIFI.ALIJFKIGCGC.IHCHOJFOAAJ;
		if (COAHGHPEDDP != null)
		{
			COAHGHPEDDP.OCJHPGDFPFE(GFDABLKFBKG: false);
		}
		HNOIJIAPLAD hNOIJIAPLAD = HOMJKCMHFCE.AFEFBLCNOHI(OIAPNLFMIFI.ALIJFKIGCGC.IHCHOJFOAAJ);
		if (hNOIJIAPLAD != null)
		{
			OJKLJBHFLLF lJFHMANBFNC = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(hNOIJIAPLAD.IHCHOJFOAAJ);
			DGBGPAJHEEC(OIAPNLFMIFI, hNOIJIAPLAD);
			FBJMIPPOLGO(lJFHMANBFNC, OIAPNLFMIFI.ALIJFKIGCGC, hNOIJIAPLAD);
			PEACGHJOLNL();
			OIAPNLFMIFI.OCJHPGDFPFE(GFDABLKFBKG: true);
			COAHGHPEDDP = OIAPNLFMIFI;
			if (flag)
			{
				KNLOEPNJDIK.SetTrigger("GrpContent_FadeIn");
				KNLOEPNJDIK.SetTrigger("GrpRight_FadeIn");
				LNNDBEFAGOG.verticalNormalizedPosition = 1f;
				HNDIFJJIKBI(JNFINIOCLBP: true);
				AGOIKLHPIGB(JNFINIOCLBP: true);
				JFACNCFKAOH(JNFINIOCLBP: true);
				EHLFJPNBMIK(JNFINIOCLBP: true);
				NOJCDOGLMAF(JNFINIOCLBP: true);
				PFCEAOHFMLH(JNFINIOCLBP: true);
			}
			KNLOEPNJDIK.SetBool("Btn_Description_Bool", LEGIPCNMENK == 1 && !OLOOIPIAEHA);
		}
	}

	private List<DMLPCELDONE> NDNKBLCLEAO(List<DMLPCELDONE> JPFCMHEDDEJ)
	{
		JPFCMHEDDEJ.Sort((DMLPCELDONE a, DMLPCELDONE b) =>
		{
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(a.HFECNFHCGGM);
			OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(b.HFECNFHCGGM);
			return (dataById.LLHOLOLDGHL == dataById2.LLHOLOLDGHL) ? (-dataById.IHCHOJFOAAJ.CompareTo(dataById2.IHCHOJFOAAJ)) : (-dataById.LLHOLOLDGHL.CompareTo(dataById2.LLHOLOLDGHL));
		});
		return JPFCMHEDDEJ;
	}

	[CompilerGenerated]
	private void PIDJBLFKJLP(int HHKGPIFHNFE)
	{
		Singleton<KILGDGPEMBF>.Instance.ILPANFNFHNB(PIKAHMLIMBM.IHCHOJFOAAJ, (uint)HHKGPIFHNFE, (int CLPIBAHMDDP) =>
		{
			if (CLPIBAHMDDP == -1000001)
			{
				GANEKDACNAK lCHDHKPOFMB = new GANEKDACNAK
				{
					NHGFCGPKFNB = NHGFCGPKFNB
				};
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRaidDuringPanelV2, lCHDHKPOFMB);
			}
		});
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		JPNOPOCODEK();
		EFIFMHNLHOF();
		Singleton<ANLAMDLLMCM>.Instance.FEDDPFCICKE(0u);
		BDHCDCGFCMM = true;
		for (int num = GEOPHJGFBDP.Count - 1; num >= 0; num--)
		{
			GEOPHJGFBDP.get_Item(num).MHEEICBDOEE();
		}
		GEOPHJGFBDP.Clear();
		for (int num2 = KOEGNFACIAL.Count - 1; num2 >= 0; num2--)
		{
			Object.Destroy(KOEGNFACIAL.get_Item(num2).PJAAFIACCHN().gameObject);
		}
		KOEGNFACIAL.Clear();
		for (int num3 = JIELGCJKMNM.Count - 1; num3 >= 0; num3--)
		{
			JIELGCJKMNM.get_Item(num3).MHEEICBDOEE();
		}
		JIELGCJKMNM.Clear();
		for (int num4 = DDLKLMMAMDN.Count - 1; num4 >= 0; num4--)
		{
			DDLKLMMAMDN.get_Item(num4).MHEEICBDOEE();
		}
		DDLKLMMAMDN.Clear();
		for (int num5 = CKHFPBEGKPJ.Count - 1; num5 >= 0; num5--)
		{
			CKHFPBEGKPJ.get_Item(num5).MHEEICBDOEE();
		}
		CKHFPBEGKPJ.Clear();
		for (int num6 = OIEBKFCNLCK.Count - 1; num6 >= 0; num6--)
		{
			OIEBKFCNLCK.get_Item(num6).MHEEICBDOEE();
		}
		OIEBKFCNLCK.Clear();
	}

	[CompilerGenerated]
	private void JMNCDIEGAFN(object BPHHALPPCME)
	{
		AFCKECHJEKA dataById = LKPKEOCIFAI.EOBCIONHJNF.GetDataById(POBLBKCDCFF);
		if (dataById.IHMDKCLPDML.Count > 0)
		{
			List<Dictionary<string, uint>> list = new List<Dictionary<string, uint>>();
			foreach (KeyValuePair<uint, uint> item2 in dataById.JNHAFJCGGLF)
			{
				Dictionary<string, uint> item = new Dictionary<string, uint>
				{
					{ "ItemId", item2.Key },
					{ "ItemNum", item2.Value }
				};
				list.Add(item);
			}
			PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, null, EGNEOBEKBEO: false, KGLOKKNMGBF: false, list);
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
		}
		Singleton<ANLAMDLLMCM>.Instance.FEDDPFCICKE(BCANOIADPFE.ALIJFKIGCGC.IHCHOJFOAAJ);
	}

	[CompilerGenerated]
	private void PPDELAEBDKN(GameObject PJIBLJBPEAO)
	{
		EPPDILBOIKJ();
	}

	[CompilerGenerated]
	private void GBNEJIHELFC(int CLPIBAHMDDP)
	{
		if (CLPIBAHMDDP == -1000001)
		{
			GANEKDACNAK lCHDHKPOFMB = new GANEKDACNAK
			{
				NHGFCGPKFNB = NHGFCGPKFNB
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRaidDuringPanelV2, lCHDHKPOFMB);
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void DPGPJFBMLHP()
	{
	}

	private void GEGAOBODHOE()
	{
		bool active = Singleton<ANLAMDLLMCM>.Instance.IFFCBAACGOF(FEKFMOEGPFJ) != 0;
		DMIKCECDGDC.gameObject.SetActive(active);
		int num = Singleton<ANLAMDLLMCM>.Instance.MIAFKDBIJHB(FEKFMOEGPFJ);
		RepeatedField<uint> repeatedField = ACMELIIHHHB.INJMNEOMHJB;
		int count = repeatedField.Count;
		uint num2 = repeatedField[count - 1];
		FPEEIBOAPIJ.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(194001), num, num2);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void BLCJCOKPOPD()
	{
		base.BLCJCOKPOPD();
		JLCMJKNIPIP = true;
		Singleton<ANLAMDLLMCM>.Instance.FEDDPFCICKE(BCANOIADPFE.ALIJFKIGCGC.IHCHOJFOAAJ);
	}

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[CompilerGenerated]
	internal static int FPFBNMIEFCC(int ACCGGGPIHAM, int FMDHHEJLPML)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ < /*Error near IL_0008: Stack underflow*/)
		{
			if (/*Error near IL_0009: Stack underflow*/ >> (int)/*Error near IL_0009: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0013: Stack underflow*/ < /*Error near IL_0013: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0015: Stack underflow*/ < /*Error near IL_0015: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_001a: Stack underflow*/ < /*Error near IL_001a: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_001d: Stack underflow*/ >= (int)(short)/*Error near IL_001b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0020: Stack underflow*/ < /*Error near IL_0020: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0025: Stack underflow*/ < /*Error near IL_0025: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0027: Stack underflow*/ >= /*Error near IL_0027: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0027: Invalid calli metadata token*/;
		}
		_ = 2;
		/*Error: End of method reached without returning.*/;
	}

	private void CEEEJPLHKLN(uint MHNEDBJJAJC)
	{
		KIGIFPPMDJM kIGIFPPMDJM = HOMJKCMHFCE.BCAMEMFLENF(MHNEDBJJAJC);
		Singleton<BAOMMGKLFOI>.Instance.FNDDINAJCAE((int)MHNEDBJJAJC, (int)LKMLFKCBOPF.BDJMJJMOJBK + kIGIFPPMDJM.DNODFMAFGGN, (int)LKMLFKCBOPF.IHCHOJFOAAJ);
	}

	private void BBHGCOOAMNI()
	{
		if (CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		if (!FMDFAGLILCK)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(103078));
			return;
		}
		OFHNCGAPCJE CS_0024_003C_003E8__locals10 = new OFHNCGAPCJE();
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		if ((int)Mathf.Min(OHAPIKODIHL, OBDCJJGFLDA) <= 0)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(601));
			return;
		}
		uint bFJLACHNEHM = 0u;
		CS_0024_003C_003E8__locals10.costItemNum = 0u;
		foreach (KeyValuePair<uint, uint> item in PIKAHMLIMBM.JBHGLJOEEDI)
		{
			bFJLACHNEHM = item.Key;
			CS_0024_003C_003E8__locals10.costItemNum = item.Value;
		}
		if (!Singleton<KPCJJPMADCP>.Instance.BDBJILMGCHD(CS_0024_003C_003E8__locals10.costItemNum))
		{
			Singleton<KPCJJPMADCP>.Instance.AHNOCEECOBO();
			return;
		}
		HDPFNLOBAJL.OFDKEAHPHBP oFDKEAHPHBP = new HDPFNLOBAJL.OFDKEAHPHBP();
		oFDKEAHPHBP.BNPENNEIKKM = 1u;
		long num = HOMJKCMHFCE.JFPKFJBPMFL(101u) / CS_0024_003C_003E8__locals10.costItemNum;
		if (num == 0L)
		{
			num = 1L;
		}
		oFDKEAHPHBP.MDOLOIJLDHE = (uint)num;
		oFDKEAHPHBP.BFJLACHNEHM = bFJLACHNEHM;
		oFDKEAHPHBP.BFLFFCKNHKG = CS_0024_003C_003E8__locals10.costItemNum;
		oFDKEAHPHBP.KPFOMAHDJOL = true;
		oFDKEAHPHBP.HGJGEMBKLLL = ((PIKAHMLIMBM != null && PIKAHMLIMBM.PAPJDGEPNMB == 4) ? true : false);
		oFDKEAHPHBP.OMBCLECEJJC = true;
		oFDKEAHPHBP.KAGKDPCMADF = true;
		oFDKEAHPHBP.KCPMDLDAPKL = (int curRaidTimes) =>
		{
			if (curRaidTimes <= 0)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(601));
				return false;
			}
			if (!Singleton<KPCJJPMADCP>.Instance.BDBJILMGCHD(CS_0024_003C_003E8__locals10.costItemNum * (uint)curRaidTimes))
			{
				return false;
			}
			for (int i = 0; i < CS_0024_003C_003E8__locals10._003C_003E4__this.KLBAGJAAHKG.MHJMDENCIDI.OMLJOLDNBOE.Count; i++)
			{
				uint kOKKEMABOMA = CS_0024_003C_003E8__locals10._003C_003E4__this.KLBAGJAAHKG.MHJMDENCIDI.OMLJOLDNBOE[i];
				long num2 = CS_0024_003C_003E8__locals10._003C_003E4__this.KLBAGJAAHKG.MHJMDENCIDI.DNKINNAGKKE[i] * curRaidTimes;
				if (Singleton<KPCJJPMADCP>.Instance.GDJPJPKHPOA(kOKKEMABOMA, (uint)num2))
				{
					return false;
				}
			}
			return true;
		};
		oFDKEAHPHBP.HOLNGGADBOO = (int HHKGPIFHNFE) =>
		{
			Singleton<KILGDGPEMBF>.Instance.ILPANFNFHNB(PIKAHMLIMBM.IHCHOJFOAAJ, (uint)HHKGPIFHNFE, (int CLPIBAHMDDP) =>
			{
				if (CLPIBAHMDDP == -1000001)
				{
					GANEKDACNAK lCHDHKPOFMB = new GANEKDACNAK
					{
						NHGFCGPKFNB = NHGFCGPKFNB
					};
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRaidDuringPanelV2, lCHDHKPOFMB);
				}
			});
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRaidDialog, oFDKEAHPHBP);
	}

	private void FGJBANIBOHB()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(1104u, KFMOMOACGOA);
		Singleton<MessageSystemEx>.Instance.AddListener(1135u, HFMFPIPDNCE);
		Singleton<MessageSystemEx>.Instance.AddListener(9007u, NKBEJBBCCHB);
		Singleton<MessageSystemEx>.Instance.AddListener(2020u, NKBEJBBCCHB);
		Singleton<MessageSystemEx>.Instance.AddListener(5000u, BHGONMIKCKP);
	}

	private void NKBEJBBCCHB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		MNAMKOALMAB();
	}

	private bool AEHDEMEDFMI(uint LDEJDNMLBFD)
	{
		int num = BNGMAKOMKFF.HGFLMPLBCBD(101u);
		if (LDEJDNMLBFD > num)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComStaminaGetDialogV2);
			return false;
		}
		return true;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		NKFLLBODAHL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TitleName");
		HEDHMMMFFAB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_StageCollectNum");
		ABPCCMNKLBL = EBPOFLJGDIC.GMBACJEEACH<Component>("mTextFit_StageDetails");
		FEMIDAPHIGN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Analysis");
		CNIINIAEBBJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Description");
		GJFKJBCODGE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ChapterReward");
		FPEEIBOAPIJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RewardNum");
		DMIKCECDGDC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RewardRedPoint");
		DHNEJFKBHCM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LevelList");
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		JIJFBPOCODN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Guide");
		JEDCPFPIGPG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Right");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		KLGPDLHHNBH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ChallengeContent");
		NAOJIKOGCMD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Target");
		PKIPOLOAHLH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ChallengeList");
		AANNLLBCPNA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_EnemyContent");
		FNAICLPGFJO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Enemy");
		JAKBNMHKFKL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_EnemyList");
		KCIKHAJAENA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_FirstDropContent");
		NNECMNMADMK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_FirstDrop");
		OPKAKDPBFLM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_FirstDropList");
		JNLBDJOCENB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_DropContent");
		DEFEKCCEGHG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Drop");
		OOOBJGHAEEI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_DropList");
		ADJPNNADOCP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Stamina");
		CMFAAAAEAMF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_StaminaIcon");
		AGBBIOKBAGB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_StaminaCost");
		NGAHDLCHJLE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Locked");
		LKCDBAIEFKO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Start");
		JCBBJGAKIOL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Target");
		CMAIEMOHENC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Enemy");
		OKPDIGJEKKB = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_FirstDrop");
		JICKFIDGJGK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Drop");
		CIJNKIBPJNL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LockedDesc");
		FANDGABLLPP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_StoryNum");
		ENLFHBKPHGO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Record");
		NNOPGIEGMPN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_DetailsList");
		AGHBOLGMLBE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TextList");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		NGOMPBNBGJO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_AnalysisItem");
		CKLJDPPCFCP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_AnalysisRedPoint");
		ICKGFLAIPBJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ChapterNum");
		DALOJGKBKMG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_AnalysisDesc");
		APCGOKGBMKG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_StageName");
		ALHHIKCCEPA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_StageLvNum");
		LNNDBEFAGOG = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_DetailsList");
		BCCPMNKIBEM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RiddleItemList");
		HCMMKBGBALP = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_RiddleItem");
		JNDHKOFICKO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RiddleItemContent");
		FFJOCDKFOPF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_RiddleItem");
		NGNPMGJDMDH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WinTarget");
		KICFFPPPMPJ = EBPOFLJGDIC.GMBACJEEACH<TextFit>("mText_WinTarget");
		HFLGLJBNFBP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_WinTarget");
		KOCPFDNNGBF = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_WinTarget");
		FLLOKEMAJBG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WinContent");
		KNINCJKMALP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Raid");
		MAPPPADFFEB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Challenge");
		AEJKHIPKDNJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Action");
		OPMCAAFEACI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Up");
		CNCGEFLLPFE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_UpParent");
	}

	private void BJKJLDGBGOL()
	{
		if (FEKFMOEGPFJ == 0)
		{
			return;
		}
		BEIGALHEFAI = Singleton<KILGDGPEMBF>.Instance.MEIONPDFAGJ(FEKFMOEGPFJ);
		NKAOAEGNLFJ();
		EJKAFENPAED();
		POBLBKCDCFF = Singleton<ANLAMDLLMCM>.Instance.FLBMOOLCBKI;
		if (POBLBKCDCFF != 0 && POBLBKCDCFF != BCANOIADPFE.ALIJFKIGCGC.IHCHOJFOAAJ)
		{
			JMNKAHAFJKC(0.7f, (object BPHHALPPCME) =>
			{
				AFCKECHJEKA dataById = LKPKEOCIFAI.EOBCIONHJNF.GetDataById(POBLBKCDCFF);
				if (dataById.IHMDKCLPDML.Count > 0)
				{
					List<Dictionary<string, uint>> list = new List<Dictionary<string, uint>>();
					foreach (KeyValuePair<uint, uint> item2 in dataById.JNHAFJCGGLF)
					{
						Dictionary<string, uint> item = new Dictionary<string, uint>
						{
							{ "ItemId", item2.Key },
							{ "ItemNum", item2.Value }
						};
						list.Add(item);
					}
					PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, null, EGNEOBEKBEO: false, KGLOKKNMGBF: false, list);
					Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
				}
				Singleton<ANLAMDLLMCM>.Instance.FEDDPFCICKE(BCANOIADPFE.ALIJFKIGCGC.IHCHOJFOAAJ);
			});
		}
		EFIFMHNLHOF();
		HELCBGACBBB();
	}

	private void HELCBGACBBB()
	{
		APCAIDKNHLB = ((APCAIDKNHLB == 0) ? 32u : APCAIDKNHLB);
		uint num = Singleton<MKEEOCNKMMM>.Instance.JGDEDKIMMOI((int)APCAIDKNHLB);
		if (num != 0)
		{
			int dPDMPJHJGAD = Singleton<MKEEOCNKMMM>.Instance.ACHCJLMAABI(APCAIDKNHLB);
			FDJMKKJAIGE fDJMKKJAIGE = new FDJMKKJAIGE(Object.Instantiate(OPMCAAFEACI, CNCGEFLLPFE));
			fDJMKKJAIGE.PKBKGFGNFBL(Singleton<MKEEOCNKMMM>.Instance.MEAGMEGFMFJ(), (uint)dPDMPJHJGAD, num);
			EFCMPJLFMHB.Add(fDJMKKJAIGE);
		}
		List<uint> list = Singleton<FMGKANMIAHD>.Instance.FHKOCLCPOJL();
		for (int i = 0; i < list.Count; i++)
		{
			uint num2 = list.get_Item(i);
			long num3 = Singleton<FMGKANMIAHD>.Instance.ILDJNFAHIEI(APCAIDKNHLB, num2);
			if (Singleton<FMGKANMIAHD>.Instance.IKMHELCCEOL(APCAIDKNHLB, num2, out var HIDMHKCBMGC))
			{
				FDJMKKJAIGE fDJMKKJAIGE2 = new FDJMKKJAIGE(Object.Instantiate(OPMCAAFEACI, CNCGEFLLPFE));
				JPKBLHJDOAI gCHCHHOLLNH = LKPKEOCIFAI.AOPFAAMIJOP.GetDataById(num2).CENOKJAJNFD;
				fDJMKKJAIGE2.PKBKGFGNFBL(JPKBLHJDOAI.MEKONCAOKFG(gCHCHHOLLNH), (uint)num3, (uint)HIDMHKCBMGC);
				EFCMPJLFMHB.Add(fDJMKKJAIGE2);
			}
		}
	}

	[CompilerGenerated]
	private void LFFMODCAAAD(GameObject PJIBLJBPEAO)
	{
		KNBFPGBEDAP();
	}

	private void BHGONMIKCKP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		EFIFMHNLHOF();
		HELCBGACBBB();
	}

	private void EPPDILBOIKJ()
	{
		if (MLEFEFPOLPO)
		{
			foreach (KeyValuePair<uint, uint> item in LKMLFKCBOPF.DFIPPKOLGFJ)
			{
				if (Singleton<KPCJJPMADCP>.Instance.NIDEONHKDAO((int)item.Key, (int)item.Value))
				{
					return;
				}
			}
		}
		MapField<uint, uint> mapField = LKMLFKCBOPF.POADAGNMMJL;
		if (mapField.Count > 0)
		{
			List<uint> list = mapField.Keys.ToList();
			for (int i = 0; i < list.Count; i++)
			{
				if (Singleton<KPCJJPMADCP>.Instance.NIDEONHKDAO((int)list.get_Item(i)))
				{
					return;
				}
			}
		}
		if (AEHDEMEDFMI(OAHOKDEBDLE))
		{
			EFPAFAJKLJK();
		}
	}

	private void HFMFPIPDNCE(DNJBEJGCEKM DKMPBDOFJNA)
	{
	}

	[CompilerGenerated]
	private void OLBAGGILECH(GameObject PJIBLJBPEAO)
	{
		FGOAPHEFFMO();
	}

	private void LBCCEJJHPBL()
	{
		APCGOKGBMKG.text = LKMLFKCBOPF.LOFOELMBDBM.EFBNCCHMFCE;
		FANDGABLLPP.text = KLBAGJAAHKG.CLPIBAHMDDP;
		if (LKMLFKCBOPF.LEEIOEODMJG != 0)
		{
			ALHHIKCCEPA.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(103086), LKMLFKCBOPF.LEEIOEODMJG);
		}
		else
		{
			ALHHIKCCEPA.text = ((LKMLFKCBOPF.PLNDMPOOKLH == 0) ? "" : string.Format(HOMJKCMHFCE.OEFJKLGKDEC(803), LKMLFKCBOPF.PLNDMPOOKLH));
		}
		bool flag = LKMLFKCBOPF.AKMOGJKMKAM.Count > 0;
		bool active = LKMLFKCBOPF.POADAGNMMJL.Count + LKMLFKCBOPF.GOLBJICPKEE + LKMLFKCBOPF.NEBFFEHLCFC > 0;
		AANNLLBCPNA.gameObject.SetActive(KPHMIKPDGJC != 5);
		JAKBNMHKFKL.gameObject.SetActive(KPHMIKPDGJC != 5);
		PKIPOLOAHLH.gameObject.SetActive(KPHMIKPDGJC != 5 && KPHMIKPDGJC != 3 && KPHMIKPDGJC != 6);
		KCIKHAJAENA.gameObject.SetActive(flag || MLEFEFPOLPO);
		OPKAKDPBFLM.gameObject.SetActive(FCCGMABLDJL);
		JNLBDJOCENB.gameObject.SetActive(active);
		OOOBJGHAEEI.gameObject.SetActive(LKMLFKCBOPF.POADAGNMMJL.Count > 0 && KDLKIKDIPLN);
		if (KLBAGJAAHKG != null && KLBAGJAAHKG.NLCEOGLCJCH == 5)
		{
			KLGPDLHHNBH.gameObject.SetActive(value: false);
		}
		else
		{
			KLGPDLHHNBH.gameObject.SetActive(LKMLFKCBOPF.EODFAJBFABI.Count > 0);
			if (LKMLFKCBOPF.EODFAJBFABI.Count > 0)
			{
				JFACNCFKAOH(NJLNEANMNIN);
			}
		}
		PFCEAOHFMLH(MGFIBMBFLMA);
		HNDIFJJIKBI(FDOPEKJNOAG);
		AGOIKLHPIGB(EAABLINPOFO);
		EHLFJPNBMIK(KDLKIKDIPLN);
		NOJCDOGLMAF(FCCGMABLDJL);
		JLLDGDGANLE();
		KMDLPKKMIKO();
		IFIICBLNEDC();
		DAHGEMHLLEL();
		MNAMKOALMAB();
	}

	private PDAFOIPJKBJ KIGIGGGAMDF(uint IHCHOJFOAAJ)
	{
		for (int i = 0; i < GEOPHJGFBDP.Count; i++)
		{
			if (IHCHOJFOAAJ == GEOPHJGFBDP.get_Item(i).ALIJFKIGCGC.IHCHOJFOAAJ)
			{
				return GEOPHJGFBDP.get_Item(i);
			}
		}
		return null;
	}

	private void NOJCDOGLMAF(bool JNFINIOCLBP)
	{
		FCCGMABLDJL = JNFINIOCLBP;
		OPKAKDPBFLM.gameObject.SetActive(FCCGMABLDJL);
		OKPDIGJEKKB.SetBool("Selected", FCCGMABLDJL);
	}

	private void KJHHLACPEDH()
	{
		PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, null, EGNEOBEKBEO: true);
		Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
	}

	[CompilerGenerated]
	private void HFIICACENHB(GameObject PJIBLJBPEAO)
	{
		HNDIFJJIKBI(!FDOPEKJNOAG);
	}

	[CompilerGenerated]
	private void ELKCJODCNHK(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	public CPJMPOBKCPC(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
	}

	private void ACFFMDCIHEP()
	{
		for (int i = 0; i < GEOPHJGFBDP.Count; i++)
		{
			GEOPHJGFBDP.get_Item(i).FAIEKDFJKHM();
		}
		GEGAOBODHOE();
	}

	[CompilerGenerated]
	private void DNILKCABBHO(GameObject PJIBLJBPEAO)
	{
		HGFDGDHJPPJ();
	}

	private void AGOIKLHPIGB(bool JNFINIOCLBP)
	{
		EAABLINPOFO = JNFINIOCLBP;
		JAKBNMHKFKL.gameObject.SetActive(EAABLINPOFO);
		CMAIEMOHENC.SetBool("Selected", EAABLINPOFO);
	}

	[CompilerGenerated]
	private void NLEANLOGMBK(GameObject PJIBLJBPEAO)
	{
		EHLFJPNBMIK(!KDLKIKDIPLN);
	}

	private void IFIICBLNEDC()
	{
		if (KKOPLAMDPIG == null)
		{
			return;
		}
		RepeatedField<uint> repeatedField = HOMJKCMHFCE.NOILIBKKKNN(KKOPLAMDPIG.CJMNKOPNMGO);
		ScrollListChild component = JAKBNMHKFKL.GetComponent<ScrollListChild>();
		for (int i = 0; i < JIELGCJKMNM.Count; i++)
		{
			JIELGCJKMNM.get_Item(i).FPNPPHIPMGF(JLDANEKNAAH: false);
		}
		for (int j = 0; j < repeatedField.Count; j++)
		{
			BINEINDKKDB CS_0024_003C_003E8__locals5 = new BINEINDKKDB();
			CS_0024_003C_003E8__locals5._003C_003E4__this = this;
			CS_0024_003C_003E8__locals5.enemyId = repeatedField[j];
			KIGIFPPMDJM cLPIBAHMDDP = HOMJKCMHFCE.BCAMEMFLENF(CS_0024_003C_003E8__locals5.enemyId);
			AAMIONOAJFP aAMIONOAJFP;
			if (j >= JIELGCJKMNM.Count)
			{
				aAMIONOAJFP = new AAMIONOAJFP(component.GHHMGPGKEBD());
				aAMIONOAJFP.PJAAFIACCHN().GGIKAPJFCNL<HIDInputBindPage>().ActiveMode = CHPMMABNCFI.NavigableGrid;
				aAMIONOAJFP.CHGDHFKLIFB.PCADGMCDCHB(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_R3, aAMIONOAJFP.PJAAFIACCHN(), null, PPMBNIEFEDN.Common_R3, 710045);
				JIELGCJKMNM.Add(aAMIONOAJFP);
			}
			else
			{
				aAMIONOAJFP = JIELGCJKMNM.get_Item(j);
			}
			aAMIONOAJFP.FPNPPHIPMGF(JLDANEKNAAH: true);
			aAMIONOAJFP.PKBKGFGNFBL(cLPIBAHMDDP, (int)LKMLFKCBOPF.BDJMJJMOJBK);
			MHCKECCEIAH.DCCGIKDBLPO(aAMIONOAJFP.BBKNIHEPGBA).onClick = (GameObject go) =>
			{
				CS_0024_003C_003E8__locals5._003C_003E4__this.CEEEJPLHKLN(CS_0024_003C_003E8__locals5.enemyId);
			};
		}
	}

	[CompilerGenerated]
	private void GMBKDNODBEN(GameObject PJIBLJBPEAO)
	{
		NOJCDOGLMAF(!FCCGMABLDJL);
	}

	private void EFPAFAJKLJK()
	{
		Singleton<FBMILMFLJFI>.Instance.LIKKNABGLED(LKMLFKCBOPF, IMBAOKAEAEB, (KLBAGJAAHKG != null) ? KLBAGJAAHKG.IHCHOJFOAAJ : 0u);
	}

	private void DGBGPAJHEEC(PDAFOIPJKBJ OIAPNLFMIFI, HNOIJIAPLAD PLIAKPIMEOB)
	{
		for (int i = 0; i < OIEBKFCNLCK.Count; i++)
		{
			OIEBKFCNLCK.get_Item(i).AGHHMENBCAK(IDJOLHPECMD: false);
		}
		PIKAHMLIMBM = OIAPNLFMIFI.ALIJFKIGCGC;
		uint num = OIAPNLFMIFI.ALIJFKIGCGC.KDJGOMNJJDG;
		int num2 = 0;
		if (BEIGALHEFAI >= PIKAHMLIMBM.IHCHOJFOAAJ || !PIKAHMLIMBM.AKJFLNJEBCF)
		{
			num2 = (int)OIAPNLFMIFI.ALIJFKIGCGC.KDJGOMNJJDG;
		}
		ENLFHBKPHGO.text = string.Format(OGCHEHECAII, num2, num);
		_ = string.Empty;
		if (num2 > 0)
		{
			RepeatedField<uint> repeatedField = PIKAHMLIMBM.OELKBOJDKKB;
			for (int j = 0; j < repeatedField.Count; j++)
			{
				uint num3 = repeatedField[j];
				GIMEHLNLOIK dataById = LKPKEOCIFAI.AMNBKLEBACB.GetDataById(num3);
				if (j >= OIEBKFCNLCK.Count)
				{
					NMMLJFEIGFD item = new NMMLJFEIGFD(Object.Instantiate(AGHBOLGMLBE, AGHBOLGMLBE.parent));
					OIEBKFCNLCK.Add(item);
				}
				NMMLJFEIGFD nMMLJFEIGFD = OIEBKFCNLCK.get_Item(j);
				nMMLJFEIGFD.AGHHMENBCAK(IDJOLHPECMD: true);
				nMMLJFEIGFD.EMBLPBIDCMJ().text = dataById.FGEANDDHBBM.EFBNCCHMFCE;
				nMMLJFEIGFD.HOOAGFHDCNF().text = dataById.JHIGOKHAKBG();
			}
		}
		NNOPGIEGMPN.gameObject.SetActive(num2 > 0);
		uint num4 = OIAPNLFMIFI.ALIJFKIGCGC.FHGHOBHELNK;
		AFCKECHJEKA aFCKECHJEKA = null;
		if (num4 != 0)
		{
			aFCKECHJEKA = LKPKEOCIFAI.EOBCIONHJNF.GetDataById(num4);
		}
		LEGIPCNMENK = 0;
		OLOOIPIAEHA = num2 > 0;
		if (!OLOOIPIAEHA)
		{
			if (aFCKECHJEKA != null && aFCKECHJEKA.AKJFLNJEBCF && BEIGALHEFAI < num4)
			{
				LEGIPCNMENK = -1;
			}
			else
			{
				LEGIPCNMENK = 1;
			}
			foreach (KeyValuePair<uint, uint> item2 in OIAPNLFMIFI.ALIJFKIGCGC.GOHLAPNFOGC)
			{
				NGOMPBNBGJO.sprite = APCFNMEIDEM.JDOODAFMHIC(item2.Key);
				if (LEGIPCNMENK > -1 && Singleton<EEDEOLNDCFF>.Instance.DFIOKDOMPMO(item2.Key, KAFGHMIAFED: true, 0L) < item2.Value)
				{
					CFBPECFINIH = HOMJKCMHFCE.OMFPOKKFHHO(item2.Key);
					LEGIPCNMENK = 0;
				}
			}
		}
		CNIINIAEBBJ.gameObject.SetActive(LEGIPCNMENK > -1 && !OLOOIPIAEHA);
		DALOJGKBKMG.gameObject.SetActive(!OLOOIPIAEHA);
		if (LEGIPCNMENK == -1)
		{
			CIJNKIBPJNL.text = HOMJKCMHFCE.OEFJKLGKDEC(193012);
		}
		else
		{
			CIJNKIBPJNL.text = HOMJKCMHFCE.OEFJKLGKDEC(193003);
		}
		CKLJDPPCFCP.gameObject.SetActive(LEGIPCNMENK == 1);
	}

	private void HNDIFJJIKBI(bool JNFINIOCLBP)
	{
		FDOPEKJNOAG = JNFINIOCLBP;
		FLLOKEMAJBG.gameObject.SetActive(FDOPEKJNOAG);
		KOCPFDNNGBF.SetBool("Selected", FDOPEKJNOAG);
	}

	private void KFMOMOACGOA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		ACFFMDCIHEP();
	}

	private void CGHBICBIIPL()
	{
		LOABIALIPED = 0;
		LNODDMPCHIG = 0;
	}

	private void EHLFJPNBMIK(bool JNFINIOCLBP)
	{
		KDLKIKDIPLN = JNFINIOCLBP;
		OOOBJGHAEEI.gameObject.SetActive(KDLKIKDIPLN);
		JICKFIDGJGK.SetBool("Selected", KDLKIKDIPLN);
	}

	private void MPCNKJNKGOL(HNOIJIAPLAD PLIAKPIMEOB, OJKLJBHFLLF LJFHMANBFNC, bool KMPLDBMJEPL)
	{
		LKMLFKCBOPF = PLIAKPIMEOB;
		IMBAOKAEAEB = LJFHMANBFNC;
		OBIKOKFDLCH = KMPLDBMJEPL;
		MLEFEFPOLPO = LKMLFKCBOPF.DFIPPKOLGFJ.Count > 0 && IMBAOKAEAEB.IGAHIEELFOG <= 0;
		KKOPLAMDPIG = HOMJKCMHFCE.JPIBJONFMDH(LKMLFKCBOPF.DABMILPHGHA);
		if (LKMLFKCBOPF.IMEAODHGMCO != 0)
		{
			PDJNLEHNPPL = Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(LKMLFKCBOPF.IMEAODHGMCO, MDNIILLFDAD: false, 0L);
		}
		else
		{
			PDJNLEHNPPL = 0;
		}
	}

	[CompilerGenerated]
	private void FLKKGAPKHPJ(GameObject PJIBLJBPEAO)
	{
		JFACNCFKAOH(!NJLNEANMNIN);
	}

	private bool BPNOGEEJGHH()
	{
		if (JJPCEAJCCEP != 0)
		{
			EHCKIANMLHP eHCKIANMLHP = Singleton<EEDEOLNDCFF>.Instance.LHIHDCMGHKL(JJPCEAJCCEP);
			if (eHCKIANMLHP != null)
			{
				return eHCKIANMLHP.DLNMMODBIIJ > 0;
			}
		}
		return false;
	}

	private void NHGFCGPKFNB()
	{
		PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, BJKJLDGBGOL, EGNEOBEKBEO: false, KGLOKKNMGBF: true);
		Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
	}

	private void PEACGHJOLNL()
	{
		bool flag = PIKAHMLIMBM.ONEAFBEPLOK;
		OBDCJJGFLDA = 0;
		if (flag)
		{
			uint num = ((PIKAHMLIMBM.MLCFACBPJGO != 0) ? PIKAHMLIMBM.MLCFACBPJGO : 99u);
			uint num2 = Singleton<KILGDGPEMBF>.Instance.OPABFHLFEIO(PIKAHMLIMBM.IHCHOJFOAAJ);
			uint oBDCJJGFLDA = num;
			if (PIKAHMLIMBM.MLCFACBPJGO != 0)
			{
				oBDCJJGFLDA = num - num2;
			}
			OBDCJJGFLDA = (int)oBDCJJGFLDA;
			MAPPPADFFEB.gameObject.SetActive(OBDCJJGFLDA <= 0 && OHAPIKODIHL == 0);
		}
		if (FMDFAGLILCK)
		{
			_ = OBDCJJGFLDA;
			_ = 0;
		}
		bool flag2 = flag && OBDCJJGFLDA > 0 && OHAPIKODIHL != 0;
		bool flag3 = true;
		if (flag)
		{
			flag3 = flag2;
		}
		MAPPPADFFEB.gameObject.SetActive(OBIKOKFDLCH && !flag2 && FMDFAGLILCK);
		AEJKHIPKDNJ.gameObject.SetActive(OBIKOKFDLCH && (flag3 || !FMDFAGLILCK));
		HNPDKPBBNJF.EJIOKCJNFOL(KNINCJKMALP.transform, AEJKHIPKDNJ.gameObject.activeSelf & flag);
		if (NCLIFGJMABN.HMPIAHGAOHN())
		{
			KNINCJKMALP.EJIOKCJNFOL(FMDFAGLILCK);
		}
		HNPDKPBBNJF.EJIOKCJNFOL(LKCDBAIEFKO.transform, AEJKHIPKDNJ.gameObject.activeSelf);
		NGAHDLCHJLE.gameObject.SetActive(!OBIKOKFDLCH);
		LLPCNOOLHGC.SetBool("Lock", !FMDFAGLILCK);
		BCCPMNKIBEM.gameObject.SetActive(value: false);
	}

	private void KNBFPGBEDAP()
	{
		ELGAHNLOKEB CS_0024_003C_003E8__locals9 = new ELGAHNLOKEB();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		uint num = PIKAHMLIMBM.FHGHOBHELNK;
		bool flag = true;
		if (num != 0)
		{
			flag = Singleton<ANLAMDLLMCM>.Instance.FKJDKDIEJOC(num);
		}
		if (LEGIPCNMENK == 0)
		{
			PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(225), CFBPECFINIH.LOFOELMBDBM.EFBNCCHMFCE));
			return;
		}
		if (LEGIPCNMENK == -1 || !flag)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(200001));
			return;
		}
		CS_0024_003C_003E8__locals9.param = default;
		CS_0024_003C_003E8__locals9.param.DOIHOGIHGIF = PIKAHMLIMBM;
		CS_0024_003C_003E8__locals9.param.HPACDJGFHPC = COAHGHPEDDP.HPACDJGFHPC;
		CS_0024_003C_003E8__locals9.param.LBMGENDDBAI = () =>
		{
			CS_0024_003C_003E8__locals9._003C_003E4__this.BJKJLDGBGOL();
			CS_0024_003C_003E8__locals9._003C_003E4__this.KNLOEPNJDIK.SetTrigger("GrpRight_FadeIn");
			CS_0024_003C_003E8__locals9._003C_003E4__this.KNLOEPNJDIK.SetTrigger("GrpContent_Analysis_FadeIn");
		};
		Singleton<KILGDGPEMBF>.Instance.GEHCBBICKLB((ushort)PIKAHMLIMBM.IHCHOJFOAAJ, (int code) =>
		{
			if (code == -1000001)
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIBatHardAnalysisDialog, CS_0024_003C_003E8__locals9.param);
			}
		});
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		BJKJLDGBGOL();
	}

	private void DFKLLPGLBBA(HNOIJIAPLAD PLIAKPIMEOB, OJKLJBHFLLF LJFHMANBFNC, AFCKECHJEKA DOIHOGIHGIF, bool KMPLDBMJEPL)
	{
		if (DOIHOGIHGIF.NLCEOGLCJCH == 3)
		{
			KPHMIKPDGJC = 6;
		}
		else if (PLIAKPIMEOB.NLCEOGLCJCH == 2)
		{
			KPHMIKPDGJC = 5;
		}
		else
		{
			KPHMIKPDGJC = 1;
		}
		KLBAGJAAHKG = DOIHOGIHGIF;
		MPCNKJNKGOL(PLIAKPIMEOB, LJFHMANBFNC, KMPLDBMJEPL);
		LBCCEJJHPBL();
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		BJKJLDGBGOL();
	}

	private void MNAMKOALMAB()
	{
		if (LKMLFKCBOPF.IMEAODHGMCO != 0)
		{
			PDJNLEHNPPL = Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(LKMLFKCBOPF.IMEAODHGMCO, MDNIILLFDAD: false, 0L);
		}
		else
		{
			PDJNLEHNPPL = 0;
		}
		if (!MPFNOKGDOHN.HasValue)
		{
			uint num = 0u;
			if (IMBAOKAEAEB.IGAHIEELFOG <= 0 && LKMLFKCBOPF.AEKEJJMGOAH != 0)
			{
				num = LKMLFKCBOPF.AEKEJJMGOAH;
				OAHOKDEBDLE = LKMLFKCBOPF.PNGLPEHOINE;
			}
			else
			{
				num = LKMLFKCBOPF.IMEAODHGMCO;
				OAHOKDEBDLE = LKMLFKCBOPF.JNELCBJGAKC;
			}
			if (num != 0)
			{
				PDJNLEHNPPL = Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(num, MDNIILLFDAD: false, 0L);
			}
			ADJPNNADOCP.gameObject.SetActive(num != 0 && OAHOKDEBDLE != 0);
			if (num != 0)
			{
				PDJNLEHNPPL = Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(num, MDNIILLFDAD: false, 0L);
				ADJPNNADOCP.gameObject.SetActive(num != 0 && OAHOKDEBDLE != 0);
				if (num != 0)
				{
					CMFAAAAEAMF.sprite = APCFNMEIDEM.JDOODAFMHIC(num);
					AGBBIOKBAGB.text = MHCKECCEIAH.DCGHMCOFJIE((int)OAHOKDEBDLE);
					AGBBIOKBAGB.color = ((PDJNLEHNPPL < OAHOKDEBDLE) ? OGHFECDKBND.PKGCJACBLPD : NADGGPPKJHP);
				}
			}
		}
		else
		{
			OAHOKDEBDLE = (uint)Mathf.FloorToInt((float)LKMLFKCBOPF.JNELCBJGAKC * MPFNOKGDOHN.Value);
			ADJPNNADOCP.gameObject.SetActive(LKMLFKCBOPF.IMEAODHGMCO != 0 && OAHOKDEBDLE != 0);
			if (LKMLFKCBOPF.IMEAODHGMCO != 0)
			{
				CMFAAAAEAMF.sprite = APCFNMEIDEM.JDOODAFMHIC(LKMLFKCBOPF.IMEAODHGMCO);
				AGBBIOKBAGB.text = MHCKECCEIAH.DCGHMCOFJIE((int)OAHOKDEBDLE);
				AGBBIOKBAGB.color = ((PDJNLEHNPPL < OAHOKDEBDLE) ? OGHFECDKBND.PKGCJACBLPD : NADGGPPKJHP);
			}
		}
	}

	private void JFACNCFKAOH(bool JNFINIOCLBP)
	{
		NJLNEANMNIN = JNFINIOCLBP;
		PKIPOLOAHLH.gameObject.SetActive(NJLNEANMNIN);
		JCBBJGAKIOL.SetBool("Selected", NJLNEANMNIN);
	}

	private void FBJMIPPOLGO(OJKLJBHFLLF LJFHMANBFNC, AFCKECHJEKA DOIHOGIHGIF, HNOIJIAPLAD PLIAKPIMEOB)
	{
		bool kMPLDBMJEPL = Singleton<ANLAMDLLMCM>.Instance.AHKAFGDPDMG(PLIAKPIMEOB.IHCHOJFOAAJ) && OLOOIPIAEHA;
		DFKLLPGLBBA(PLIAKPIMEOB, LJFHMANBFNC, DOIHOGIHGIF, kMPLDBMJEPL);
	}

	private void JPNOPOCODEK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1104u, KFMOMOACGOA);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1135u, HFMFPIPDNCE);
		Singleton<MessageSystemEx>.Instance.RemoveListener(9007u, NKBEJBBCCHB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(2020u, NKBEJBBCCHB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(5000u, BHGONMIKCKP);
	}

	private void EJKAFENPAED()
	{
		GEGAOBODHOE();
	}

	private void JLLDGDGANLE()
	{
		string text = LKMLFKCBOPF.JAHKKHCNIIK.EFBNCCHMFCE;
		KICFFPPPMPJ.text = text;
		NGNPMGJDMDH.gameObject.SetActive(LKMLFKCBOPF.CBHCDMJBLJD && IMBAOKAEAEB.IGAHIEELFOG <= 0);
		FLLOKEMAJBG.gameObject.SetActive(!MFOJJCADFLK.FNGCCMMKDEK(text));
	}

	private void NKAOAEGNLFJ()
	{
		List<AFCKECHJEKA> list = HOMJKCMHFCE.ABBDJGLAEJA(FEKFMOEGPFJ);
		HNLAHPKCBMC = list.Count;
		for (int i = 0; i < GEOPHJGFBDP.Count; i++)
		{
			GEOPHJGFBDP.get_Item(i).PKBKGFGNFBL(null);
		}
		List<AFCKECHJEKA> list2 = new List<AFCKECHJEKA>();
		for (int j = 0; j < list.Count; j++)
		{
			list2.Add(list.get_Item(j));
		}
		list2.Sort((AFCKECHJEKA a, AFCKECHJEKA b) => a.IHCHOJFOAAJ.CompareTo(b.IHCHOJFOAAJ));
		BCANOIADPFE = null;
		for (int num = 0; num < list2.Count; num++)
		{
			JOFFNGLJPFJ CS_0024_003C_003E8__locals13 = new JOFFNGLJPFJ();
			CS_0024_003C_003E8__locals13._003C_003E4__this = this;
			ScrollListChild component = DHNEJFKBHCM.GetComponent<ScrollListChild>();
			if (num < GEOPHJGFBDP.Count)
			{
				CS_0024_003C_003E8__locals13.item = GEOPHJGFBDP.get_Item(num);
			}
			else
			{
				CS_0024_003C_003E8__locals13.item = new PDAFOIPJKBJ(component.GHHMGPGKEBD());
				MHCKECCEIAH.DCCGIKDBLPO(CS_0024_003C_003E8__locals13.item.MJLBLFMILPK()).onClick = (GameObject go) =>
				{
					CS_0024_003C_003E8__locals13._003C_003E4__this.ANCINCNHBEF(CS_0024_003C_003E8__locals13.item);
				};
				GEOPHJGFBDP.Add(CS_0024_003C_003E8__locals13.item);
			}
			if (BEIGALHEFAI != 0 && BEIGALHEFAI >= list2.get_Item(num).IHCHOJFOAAJ)
			{
				CS_0024_003C_003E8__locals13.item.HFDCGHLONOL = true;
			}
			CS_0024_003C_003E8__locals13.item.PKBKGFGNFBL(list2.get_Item(num));
			CS_0024_003C_003E8__locals13.item.BHFBFJNCCOF(GFDABLKFBKG: false);
			CS_0024_003C_003E8__locals13.item.CLJNEKIMMLI(num + 1 == list2.Count);
			if (LGNHNDGNDGN > 0 && CS_0024_003C_003E8__locals13.item.ALIJFKIGCGC.IHCHOJFOAAJ == LGNHNDGNDGN)
			{
				COAHGHPEDDP = CS_0024_003C_003E8__locals13.item;
				LGNHNDGNDGN = 0;
				BDHCDCGFCMM = false;
			}
		}
		for (int num2 = 0; num2 < GEOPHJGFBDP.Count; num2++)
		{
			PDAFOIPJKBJ pDAFOIPJKBJ = GEOPHJGFBDP.get_Item(num2);
			if (pDAFOIPJKBJ.ALIJFKIGCGC == null || pDAFOIPJKBJ.ALIJFKIGCGC.FHGHOBHELNK == 0)
			{
				continue;
			}
			PDAFOIPJKBJ pDAFOIPJKBJ2 = KIGIGGGAMDF(pDAFOIPJKBJ.ALIJFKIGCGC.FHGHOBHELNK);
			if (pDAFOIPJKBJ2 != null)
			{
				pDAFOIPJKBJ.PIJBICHLPCB = pDAFOIPJKBJ2;
				pDAFOIPJKBJ2.GDNLFJDJKHO = pDAFOIPJKBJ;
				if (!pDAFOIPJKBJ.MLAEJJNBIAI && pDAFOIPJKBJ.PIJBICHLPCB != null && pDAFOIPJKBJ.PIJBICHLPCB.MLAEJJNBIAI && BCANOIADPFE == null)
				{
					BCANOIADPFE = pDAFOIPJKBJ.PIJBICHLPCB;
				}
			}
		}
		if (BCANOIADPFE == null)
		{
			BCANOIADPFE = GEOPHJGFBDP.get_Item(GEOPHJGFBDP.Count - 1);
		}
		if (BDHCDCGFCMM)
		{
			EBPOFLJGDIC.DHNDPMHPEJB(DHNEJFKBHCM);
			EBPOFLJGDIC.JDDIIOKDCEM(DHNEJFKBHCM, BCANOIADPFE.IIOABMACGMK, MJCHDMEICGH: true);
			ANCINCNHBEF(BCANOIADPFE);
			BDHCDCGFCMM = false;
		}
		else
		{
			EBPOFLJGDIC.DHNDPMHPEJB(DHNEJFKBHCM);
			EBPOFLJGDIC.JDDIIOKDCEM(DHNEJFKBHCM, COAHGHPEDDP.IIOABMACGMK, MJCHDMEICGH: true);
			ANCINCNHBEF(COAHGHPEDDP);
		}
		if (BCANOIADPFE != null)
		{
			BCANOIADPFE.BHFBFJNCCOF(GFDABLKFBKG: true);
		}
		int num3 = 0;
		uint num4 = BEIGALHEFAI;
		if (BEIGALHEFAI == 0)
		{
			num4 = GEOPHJGFBDP.get_Item(0).ALIJFKIGCGC.IHCHOJFOAAJ;
		}
		num3 = (int)LKPKEOCIFAI.EOBCIONHJNF.GetDataById(num4).JAMNJJPMBHO;
		HEDHMMMFFAB.text = $"{num3}%";
	}

	private void FGOAPHEFFMO()
	{
		AOJIEKDCFFN aOJIEKDCFFN = new AOJIEKDCFFN();
		aOJIEKDCFFN.HLGOBEKGCCA = FEKFMOEGPFJ;
		aOJIEKDCFFN.BJPGIAFPLDC = true;
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoryChapterRewardlDialogV2, aOJIEKDCFFN);
	}

	private void EAIELJDFLDI()
	{
		MHCKECCEIAH.DCCGIKDBLPO(LKCDBAIEFKO).onClick = (GameObject PJIBLJBPEAO) =>
		{
			EPPDILBOIKJ();
		};
		MHCKECCEIAH.DCCGIKDBLPO(FNAICLPGFJO).onClick = (GameObject PJIBLJBPEAO) =>
		{
			AGOIKLHPIGB(!EAABLINPOFO);
		};
		MHCKECCEIAH.DCCGIKDBLPO(NAOJIKOGCMD).onClick = (GameObject PJIBLJBPEAO) =>
		{
			JFACNCFKAOH(!NJLNEANMNIN);
		};
		MHCKECCEIAH.DCCGIKDBLPO(DEFEKCCEGHG).onClick = (GameObject PJIBLJBPEAO) =>
		{
			EHLFJPNBMIK(!KDLKIKDIPLN);
		};
		MHCKECCEIAH.DCCGIKDBLPO(NNECMNMADMK).onClick = (GameObject PJIBLJBPEAO) =>
		{
			NOJCDOGLMAF(!FCCGMABLDJL);
		};
		MHCKECCEIAH.DCCGIKDBLPO(FFJOCDKFOPF).onClick = (GameObject PJIBLJBPEAO) =>
		{
			PFCEAOHFMLH(!MGFIBMBFLMA);
		};
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = (GameObject PJIBLJBPEAO) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		};
		MHCKECCEIAH.DCCGIKDBLPO(CNIINIAEBBJ).onClick = (GameObject PJIBLJBPEAO) =>
		{
			KNBFPGBEDAP();
		};
		MHCKECCEIAH.DCCGIKDBLPO(GJFKJBCODGE).onClick = (GameObject PJIBLJBPEAO) =>
		{
			FGOAPHEFFMO();
		};
		MHCKECCEIAH.DCCGIKDBLPO(HFLGLJBNFBP).onClick = (GameObject PJIBLJBPEAO) =>
		{
			HNDIFJJIKBI(!FDOPEKJNOAG);
		};
		MHCKECCEIAH.DCCGIKDBLPO(JIJFBPOCODN).onClick = (GameObject PJIBLJBPEAO) =>
		{
			HGFDGDHJPPJ();
		};
		MHCKECCEIAH.DCCGIKDBLPO(KNINCJKMALP).onClick = (GameObject PJIBLJBPEAO) =>
		{
			BBHGCOOAMNI();
		};
	}

	private void DAHGEMHLLEL()
	{
		List<DMLPCELDONE> list = new List<DMLPCELDONE>();
		List<DMLPCELDONE> list2 = new List<DMLPCELDONE>();
		Dictionary<uint, int> dictionary = new Dictionary<uint, int>();
		if (KLBAGJAAHKG.FJMIGGHJDHN != 0)
		{
			foreach (KeyValuePair<uint, uint> item in LKPKEOCIFAI.EOBCIONHJNF.GetDataById(KLBAGJAAHKG.FJMIGGHJDHN).DENJMOOEJNL)
			{
				dictionary.Add(item.Key, (int)item.Value);
			}
		}
		if (MLEFEFPOLPO)
		{
			MapField<uint, uint> mapField = LKMLFKCBOPF.DFIPPKOLGFJ;
			List<uint> list3 = mapField.Keys.ToList();
			list3.Sort(CPCHHGOFGPK.GICCLPGNCIE);
			for (int i = 0; i < list3.Count; i++)
			{
				list2.Add(new DMLPCELDONE
				{
					HFECNFHCGGM = list3.get_Item(i),
					MBDABOECGJH = (int)mapField[list3.get_Item(i)],
					BAHAOJPLAEG = true
				});
			}
		}
		MapField<uint, uint> mapField2 = LKMLFKCBOPF.POADAGNMMJL;
		if (mapField2.Count > 0)
		{
			List<uint> list4 = mapField2.Keys.ToList();
			list4.Sort(CPCHHGOFGPK.GICCLPGNCIE);
			for (int j = 0; j < list4.Count; j++)
			{
				list.Add(new DMLPCELDONE
				{
					HFECNFHCGGM = list4.get_Item(j),
					MBDABOECGJH = (int)mapField2[list4.get_Item(j)],
					BAHAOJPLAEG = false
				});
			}
		}
		if (MLEFEFPOLPO)
		{
			MapField<uint, uint> mapField3 = LKMLFKCBOPF.AKMOGJKMKAM;
			if (mapField3.Count > 0)
			{
				List<uint> list5 = mapField3.Keys.ToList();
				list5.Sort(CPCHHGOFGPK.GICCLPGNCIE);
				for (int k = 0; k < list5.Count; k++)
				{
					list2.Add(new DMLPCELDONE
					{
						HFECNFHCGGM = list5.get_Item(k),
						MBDABOECGJH = (int)mapField3[list5.get_Item(k)],
						BAHAOJPLAEG = true,
						CLKKKGMFCLD = true
					});
				}
			}
		}
		if (MLEFEFPOLPO && LKMLFKCBOPF.HKJMPPKDFGE != 0)
		{
			list2.Add(new DMLPCELDONE
			{
				HFECNFHCGGM = 200u,
				MBDABOECGJH = (int)LKMLFKCBOPF.HKJMPPKDFGE,
				BAHAOJPLAEG = true
			});
		}
		else if (LKMLFKCBOPF.GOLBJICPKEE != 0)
		{
			list.Add(new DMLPCELDONE
			{
				HFECNFHCGGM = 200u,
				MBDABOECGJH = (int)LKMLFKCBOPF.GOLBJICPKEE,
				BAHAOJPLAEG = false
			});
		}
		if (MLEFEFPOLPO && LKMLFKCBOPF.JFBEIMIBHPP != 0)
		{
			list2.Add(new DMLPCELDONE
			{
				HFECNFHCGGM = 231u,
				MBDABOECGJH = (int)LKMLFKCBOPF.JFBEIMIBHPP,
				BAHAOJPLAEG = true
			});
		}
		List<DMLPCELDONE> list6 = NDNKBLCLEAO(list);
		for (int l = 0; l < DDLKLMMAMDN.Count; l++)
		{
			DDLKLMMAMDN.get_Item(l).FPNPPHIPMGF(JMIBAFKJDJF: false);
		}
		int num = 0;
		for (int m = 0; m < list6.Count; m++)
		{
			DMLPCELDONE dMLPCELDONE = list6.get_Item(m);
			uint hFECNFHCGGM = dMLPCELDONE.HFECNFHCGGM;
			OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(hFECNFHCGGM);
			if (oIJFLKHENML != null && !dictionary.ContainsKey(hFECNFHCGGM))
			{
				if (num >= DDLKLMMAMDN.Count)
				{
					MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(OOOBJGHAEEI, OCGOGGDCOFE: true);
					mJHJCPICCOD.HOODHEPCCMM.GGIKAPJFCNL<HIDInputBindPage>().ActiveMode = CHPMMABNCFI.NavigableGrid;
					mJHJCPICCOD.HOODHEPCCMM.GetComponent<LuaBindingNew>().PCADGMCDCHB(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_R3, mJHJCPICCOD.HOODHEPCCMM, null, PPMBNIEFEDN.Common_R3, 710008);
					DDLKLMMAMDN.Add(mJHJCPICCOD);
				}
				MJHJCPICCOD mJHJCPICCOD2 = DDLKLMMAMDN.get_Item(num);
				mJHJCPICCOD2.FPNPPHIPMGF(JMIBAFKJDJF: true);
				AGBIEHDPONB(oIJFLKHENML, dMLPCELDONE.MBDABOECGJH, mJHJCPICCOD2);
				mJHJCPICCOD2.EJPEDHAFEKI(LDIKKALICGJ: false);
				bool cLKKKGMFCLD = dMLPCELDONE.CLKKKGMFCLD;
				if (HOMJKCMHFCE.OMFPOKKFHHO(dMLPCELDONE.HFECNFHCGGM).NLCEOGLCJCH != LGKMAACCKOO.GunWeapon.GetHashCode())
				{
					mJHJCPICCOD2.IKBIKOEMPNH(cLKKKGMFCLD || (dMLPCELDONE.BAHAOJPLAEG && !MLEFEFPOLPO));
				}
				num++;
			}
		}
		list6 = NDNKBLCLEAO(list2);
		for (int n = 0; n < CKHFPBEGKPJ.Count; n++)
		{
			CKHFPBEGKPJ.get_Item(n).FPNPPHIPMGF(JMIBAFKJDJF: false);
		}
		num = 0;
		for (int num2 = 0; num2 < list6.Count; num2++)
		{
			DMLPCELDONE dMLPCELDONE2 = list6.get_Item(num2);
			uint hFECNFHCGGM2 = dMLPCELDONE2.HFECNFHCGGM;
			OIJFLKHENML oIJFLKHENML2 = HOMJKCMHFCE.OMFPOKKFHHO(hFECNFHCGGM2);
			if (oIJFLKHENML2 != null && !dictionary.ContainsKey(hFECNFHCGGM2))
			{
				if (num >= CKHFPBEGKPJ.Count)
				{
					MJHJCPICCOD mJHJCPICCOD3 = new MJHJCPICCOD(OPKAKDPBFLM, OCGOGGDCOFE: true);
					mJHJCPICCOD3.HOODHEPCCMM.GGIKAPJFCNL<HIDInputBindPage>().ActiveMode = CHPMMABNCFI.NavigableGrid;
					mJHJCPICCOD3.HOODHEPCCMM.GetComponent<LuaBindingNew>().PCADGMCDCHB(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_R3, mJHJCPICCOD3.HOODHEPCCMM, null, PPMBNIEFEDN.Common_R3, 710008);
					CKHFPBEGKPJ.Add(mJHJCPICCOD3);
				}
				MJHJCPICCOD mJHJCPICCOD4 = CKHFPBEGKPJ.get_Item(num);
				mJHJCPICCOD4.FPNPPHIPMGF(JMIBAFKJDJF: true);
				AGBIEHDPONB(oIJFLKHENML2, dMLPCELDONE2.MBDABOECGJH, mJHJCPICCOD4);
				mJHJCPICCOD4.EJPEDHAFEKI(LDIKKALICGJ: true);
				bool cLKKKGMFCLD2 = dMLPCELDONE2.CLKKKGMFCLD;
				if (HOMJKCMHFCE.OMFPOKKFHHO(dMLPCELDONE2.HFECNFHCGGM).NLCEOGLCJCH != LGKMAACCKOO.GunWeapon.GetHashCode())
				{
					mJHJCPICCOD4.IKBIKOEMPNH(cLKKKGMFCLD2 || (dMLPCELDONE2.BAHAOJPLAEG && !MLEFEFPOLPO));
				}
				num++;
			}
		}
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
		BJKJLDGBGOL();
	}

	private void KMDLPKKMIKO()
	{
		for (int i = 0; i < KOEGNFACIAL.Count; i++)
		{
			KOEGNFACIAL.get_Item(i).PKBKGFGNFBL(0);
		}
		List<bool> list = new List<bool>();
		uint aCCGGGPIHAM = IMBAOKAEAEB.ILCLKEOEEBF;
		FMDFAGLILCK = true;
		for (int j = 0; j < LKMLFKCBOPF.EODFAJBFABI.Count; j++)
		{
			if (FPFBNMIEFCC((int)aCCGGGPIHAM, 1 << j) > 0)
			{
				list.Add(item: true);
			}
			else
			{
				list.Add(item: false);
			}
		}
		for (int k = 0; k < LKMLFKCBOPF.EODFAJBFABI.Count; k++)
		{
			uint iHCHOJFOAAJ = LKMLFKCBOPF.EODFAJBFABI[k];
			DMHOHOIPPAF dMHOHOIPPAF;
			if (k >= KOEGNFACIAL.Count)
			{
				dMHOHOIPPAF = new DMHOHOIPPAF(PKIPOLOAHLH, HAJIDHAOLJF: false);
				KOEGNFACIAL.Add(dMHOHOIPPAF);
			}
			else
			{
				dMHOHOIPPAF = KOEGNFACIAL.get_Item(k);
			}
			bool flag = k < list.Count && list.get_Item(k);
			if (!flag)
			{
				FMDFAGLILCK = false;
			}
			dMHOHOIPPAF.PKBKGFGNFBL((int)iHCHOJFOAAJ, flag);
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		APCAIDKNHLB = 32u;
		PJDBHIFDAPJ();
		OGCHEHECAII = HOMJKCMHFCE.OEFJKLGKDEC(193008);
		FGJBANIBOHB();
		EAIELJDFLDI();
		if (MMCIMBBDCPD.CEGOMBCLFEM != null && MMCIMBBDCPD.CEGOMBCLFEM is int[])
		{
			int[] array = MMCIMBBDCPD.CEGOMBCLFEM.OEBLPCEKBCC<int[]>();
			if (array.Length == 2)
			{
				if (array[1] > 0)
				{
					FEKFMOEGPFJ = LKPKEOCIFAI.EOBCIONHJNF.GetDataById(array[1]).DDEBGGPJONC;
					LGNHNDGNDGN = array[1];
				}
				else if (array[0] > 0)
				{
					AFCKECHJEKA aFCKECHJEKA = Singleton<ANLAMDLLMCM>.Instance.BKDDOBPDNKN((uint)array[0]);
					FEKFMOEGPFJ = aFCKECHJEKA.DDEBGGPJONC;
					LGNHNDGNDGN = (int)aFCKECHJEKA.IHCHOJFOAAJ;
				}
			}
			else if (array.Length == 1 && array[0] > 0)
			{
				FEKFMOEGPFJ = (uint)array[0];
			}
		}
		else if (MMCIMBBDCPD.CEGOMBCLFEM != null && MMCIMBBDCPD.CEGOMBCLFEM is int)
		{
			FEKFMOEGPFJ = (uint)(int)MMCIMBBDCPD.CEGOMBCLFEM;
		}
		else if (MMCIMBBDCPD.CEGOMBCLFEM != null && MMCIMBBDCPD.CEGOMBCLFEM is EBKJJNAKCDL)
		{
			EBKJJNAKCDL eBKJJNAKCDL = (EBKJJNAKCDL)MMCIMBBDCPD.CEGOMBCLFEM;
			FEKFMOEGPFJ = eBKJJNAKCDL.HLGOBEKGCCA;
			APCAIDKNHLB = (uint)eBKJJNAKCDL.JOFKANPGNHN;
		}
		ACMELIIHHHB = LKPKEOCIFAI.OLDIKGIMAAI.GetDataById(FEKFMOEGPFJ);
		NKFLLBODAHL.text = ACMELIIHHHB.LOFOELMBDBM.EFBNCCHMFCE;
		ICKGFLAIPBJ.text = ACMELIIHHHB.INBEPFFJIJG;
		OILALMBJAIK = ((FEKFMOEGPFJ == BOIMINDJIPE) ? OILALMBJAIK : 0);
		BOIMINDJIPE = FEKFMOEGPFJ;
		AGHBOLGMLBE.gameObject.SetActive(value: false);
		LLPCNOOLHGC = KNINCJKMALP.GetComponent<Animator>();
	}

	private void PFCEAOHFMLH(bool JNFINIOCLBP)
	{
		MGFIBMBFLMA = JNFINIOCLBP;
		JNDHKOFICKO.gameObject.SetActive(MGFIBMBFLMA);
		HCMMKBGBALP.SetBool("Selected", MGFIBMBFLMA);
	}

	private void AGBIEHDPONB(OIJFLKHENML OEDJAIAEONJ, int KKNJLNOCKJM, MJHJCPICCOD OIAPNLFMIFI)
	{
		if (OEDJAIAEONJ.NLCEOGLCJCH == LGKMAACCKOO.GunWeapon.GetHashCode())
		{
			OIAPNLFMIFI.OEFDOBHINHI((uint)OEDJAIAEONJ.FJOHFBDLKDH[0], 1, 0L);
		}
		else
		{
			OIAPNLFMIFI.AGBIEHDPONB(OEDJAIAEONJ, KKNJLNOCKJM, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
		}
	}

	[CompilerGenerated]
	private void CJBGNOKCCON(GameObject PJIBLJBPEAO)
	{
		AGOIKLHPIGB(!EAABLINPOFO);
	}

	[CompilerGenerated]
	private void BMEMHDECMOH(GameObject PJIBLJBPEAO)
	{
		PFCEAOHFMLH(!MGFIBMBFLMA);
	}
}
