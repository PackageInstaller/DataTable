using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GF2.Data;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NNPGFBIDBDK
{
	private class MOIONDGMHPC
	{
		public AnimatorControllerParameterType PAPJDGEPNMB;

		public string LOFOELMBDBM;

		public int NHPMKJJBOKC;

		public float LHBGIBIHCMN;

		public bool DGMBKJMDDKC;

		public MOIONDGMHPC()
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

	public enum JADHIBJKGOC
	{
		None,
		Nobunker
	}

	[CompilerGenerated]
	private sealed class LCBCHGCJANG
	{
		public MHDAHALFPGA curBattleObjBuff;

		public OFGOLGMIBEG elementTag;

		public PNJBKICKDLH elementType;

		public LCBCHGCJANG()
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
	private sealed class CBEPHPPOFMN
	{
		public int level;

		public LCBCHGCJANG CS_0024_003C_003E8__locals1;

		public Action _003C_003E9__1;

		internal void GAPDOKDOGJI()
		{
			CS_0024_003C_003E8__locals1.curBattleObjBuff.PKBKGFGNFBL(CS_0024_003C_003E8__locals1.elementTag.BJHIGAPDGBP, CS_0024_003C_003E8__locals1.elementTag.DLGPCKOHPFI, CS_0024_003C_003E8__locals1.elementType, level);
		}

		public CBEPHPPOFMN()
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

		internal void LIHHEFIGDOL(object o)
		{
			CS_0024_003C_003E8__locals1.curBattleObjBuff.FPNPPHIPMGF(JLDANEKNAAH: true);
			CS_0024_003C_003E8__locals1.curBattleObjBuff.LLLJADMLHMO(() =>
			{
				CS_0024_003C_003E8__locals1.curBattleObjBuff.PKBKGFGNFBL(CS_0024_003C_003E8__locals1.elementTag.BJHIGAPDGBP, CS_0024_003C_003E8__locals1.elementTag.DLGPCKOHPFI, CS_0024_003C_003E8__locals1.elementType, level);
			});
		}
	}

	[CompilerGenerated]
	private sealed class FEKKDMFHBLJ
	{
		public float reduceValue;

		public NNPGFBIDBDK _003C_003E4__this;

		public Material bar;

		public float finalValue;

		internal void GGNEMOBPKLI()
		{
			if (finalValue <= 0f || _003C_003E4__this.CBIJMMCFJHF.LADOMFNPHAO)
			{
				_003C_003E4__this.FPNPPHIPMGF(JLDANEKNAAH: false);
				return;
			}
			_003C_003E4__this.ODFNNBFFBBF = 0f;
			_003C_003E4__this.GCMJIICMOOP(bar, FOJGNLDHLAA.Normal);
		}

		public FEKKDMFHBLJ()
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

		internal float MPPBNNHCDAP()
		{
			return reduceValue;
		}

		internal void DJCBCDCLMCN(float x)
		{
			_003C_003E4__this.CAGNOKPFPAH(bar, FOJGNLDHLAA.Result, x);
		}
	}

	[CompilerGenerated]
	private sealed class KPCJBMNJGCK
	{
		public SmoothMask reduceBar;

		public NNPGFBIDBDK _003C_003E4__this;

		public SmoothMask bar;

		internal float OMOGLCMGIKI()
		{
			return reduceBar.FillAmount;
		}

		internal void HJONBLHOOON(float x)
		{
			reduceBar.FillAmount = x;
		}

		internal void BPKJLMDHOPO()
		{
			reduceBar.gameObject.SetActive(value: false);
			if (_003C_003E4__this.EDOCDGDLHCF.Count > 0)
			{
				float iNINKAHFCEO = _003C_003E4__this.EDOCDGDLHCF.Dequeue();
				_003C_003E4__this.BNCMCBBEFOL(bar, reduceBar, iNINKAHFCEO);
			}
		}

		public KPCJBMNJGCK()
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
	private sealed class CEAGJALAIOA
	{
		public Image bar;

		public Image increaseBar;

		public CEAGJALAIOA()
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

		internal void EHBFJJMEDBK(float x)
		{
			bar.fillAmount = x;
		}

		internal float NMBFBHOMAPM()
		{
			return bar.fillAmount;
		}

		internal void BEEFIJGEIGJ()
		{
			increaseBar.gameObject.SetActive(value: false);
		}
	}

	[CompilerGenerated]
	private sealed class KNLJBMCIGLB
	{
		public Image reduceBar;

		public float finalValue;

		public NNPGFBIDBDK _003C_003E4__this;

		public Image bar;

		internal float LCFJCPNDJAF()
		{
			return reduceBar.fillAmount;
		}

		public KNLJBMCIGLB()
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

		internal void JCHMMMNGBKK()
		{
			if (finalValue == 0f)
			{
				_003C_003E4__this.MEKJPFNEOMO.gameObject.SetActive(value: false);
			}
			reduceBar.gameObject.SetActive(value: false);
			if (_003C_003E4__this.HGMJFEPGBOB.Count > 0)
			{
				float iNINKAHFCEO = _003C_003E4__this.HGMJFEPGBOB.Dequeue();
				_003C_003E4__this.HDPEBBGLGAE(bar, reduceBar, iNINKAHFCEO);
			}
		}

		internal void BCPGNMIFLIG(float x)
		{
			reduceBar.fillAmount = x;
		}
	}

	[CompilerGenerated]
	private sealed class MDAAJBLGHDI
	{
		public HOOKCBGHHLC skill;

		public Predicate<MMAGDKMKLKC.ENINPFPBIKA> _003C_003E9__0;

		internal bool LEBNDNNKAIC(MMAGDKMKLKC.ENINPFPBIKA item)
		{
			return item.PJOFGPJCPND.IFJABGMAMOB(skill.BJHIGAPDGBP);
		}

		public MDAAJBLGHDI()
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
	private sealed class ANICICLLBNA
	{
		public NKHLABCOKNA skill;

		public Predicate<MMAGDKMKLKC.ENINPFPBIKA> _003C_003E9__1;

		public Predicate<MMAGDKMKLKC.ENINPFPBIKA> _003C_003E9__2;

		internal bool DFPNJABPBJM(MMAGDKMKLKC.ENINPFPBIKA item)
		{
			return item.PJOFGPJCPND.IFJABGMAMOB(skill.HNOBDDMAMNP.BJHIGAPDGBP);
		}

		public ANICICLLBNA()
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

		internal bool JBIOPCLLJCI(MMAGDKMKLKC.ENINPFPBIKA item)
		{
			return item.PJOFGPJCPND.IFJABGMAMOB(skill.HNOBDDMAMNP.BJHIGAPDGBP);
		}

		internal bool FHJDGBNFNPK(MMAGDKMKLKC.ENINPFPBIKA item)
		{
			return item.PJOFGPJCPND.IFJABGMAMOB(skill.HNOBDDMAMNP.BJHIGAPDGBP);
		}
	}

	private static readonly string HOMPKLONLJP = "NameplateSwitch";

	private static readonly int NKCDIMKGABE = 0;

	private static readonly int HDEPGHKBJOL = 1;

	private static readonly int NCJJGHECNPA = 2;

	private static readonly int PMPCLEFJBNE = 3;

	private static readonly int AKBAIJLHFFK = 4;

	private static readonly int OGFDOKLKEAB = 99;

	private static readonly string POBDFNGAJCA = "Break";

	private static readonly string KLFHAGGPBFH = "Break to Red";

	private static readonly string MHFIFKLKIMG = "GrpNow_0";

	private static readonly string IHCCIEKOGDJ = "GrpAfter_0";

	private static readonly string KOIDNIONGEE = "SteadyGrpNow";

	private static readonly string MGHFKAPEJMP = "SteadyGrpAfter";

	private static readonly int PKHEBIPDCMA = 0;

	private static readonly int KOIACEOLCID = 1;

	private static readonly int ALAOKFEOMEN = 2;

	private static readonly string FODBFLEDPEK = "Preview";

	private static readonly string NLPDDLAEGBB = "Preview2";

	private static readonly int AEOPDOOALEC = 2;

	private static readonly int IBKADHEOJAP = 1;

	private static readonly int NCNHBDBHCCL = 0;

	private static readonly string PODIBHMCHPN = "Break";

	private GameObject ADEEMNGBBNB;

	private Transform FFIMNKMDFIK;

	private Transform AJNNCCECPEA;

	private Text KMMDMKMAJPD;

	private SmoothMask MMDCKMMJKFC;

	private SmoothMask OKCKNKBGLAO;

	private SmoothMask NBMEKEHFBDM;

	private Image HEAJIGEPPKA;

	private Image NILENJMDHPB;

	private Image CEMKOEOIHIA;

	private Image DDIGCALFPJN;

	private Transform MEKJPFNEOMO;

	private Image IDIFAJFMEHE;

	private Image BBNHMDCONKH;

	private Image KLCKAEDNONG;

	private RawImage MGBLDKAINJN;

	private RawImage DKOPCALFEEK;

	private Transform CHHCNGMBACM;

	private SmoothMask MNMIEFPCELF;

	private SmoothMask HBOKNMJCHKH;

	private SmoothMask CGNEGDDPIJO;

	private Image OMBIHHEDKHO;

	private Image BNHKNMGGPJK;

	private int KMDHINMCGBO;

	private int AFENFIECNCO;

	protected int FLCFOJKIFFO;

	private int EJMNGEAEJAA;

	private int MBMDEPMIMLK;

	private Image ENGHDBJFGDG;

	private Transform GFMDEFDOHBB;

	private Transform LBEEICEGLLH;

	private Transform FFELFAFJNKL;

	private Transform HMDBMNMCBKB;

	private Text LLDBHFIMIFD;

	private Text BOCIONEAPMD;

	private Animator FOKIGNCHAFL;

	private Sequence GMBCACCNHMM;

	private HCMEGELGGDA CBIJMMCFJHF;

	private HCMEGELGGDA BMFMMLALHPF;

	private FDCHPMPNOCK HBODPNLBBFI;

	private readonly HBJELOBGBJN AJFFIPEEMKH;

	private Text FEFIEFICELE;

	private Transform LENKILHKBPH;

	private Transform GILHFPFINBC;

	protected Transform CCEKDJPOIMD;

	protected Transform OPKKIGMDEOA;

	protected Animator IEABPFDOJDH;

	protected Transform PMABMKNLBKM;

	protected Animator BOCDNMIACNP;

	protected Transform FBEKMLKJNCF;

	protected Transform AKGOAEIPOCB;

	protected Transform BNLOEAAOENG;

	protected Transform FDBFFIHOHEB;

	private Animator CCOBLLNHGDF;

	private Text KDOKAFBJJBK;

	private Text LCLNDMMMPOA;

	private TweenNumber KPHHPPHILNE;

	private Transform HIDBPBLJEPI;

	private Image JDCANGFAEGE;

	private Text JAPICDNGMCA;

	private Transform HGFOLCIOIDM;

	private Image CAKLODFDEPK;

	private Text IONKHIDBHEG;

	private Animator PJHIGFHJHLN;

	private Transform IODMPPLAAGM;

	private Transform LPAKPALBONF;

	private Animation FAODLEPDHAJ;

	private bool CCIDCPIEBMN = true;

	private Transform HLIBPOGPHKL;

	private Transform AJJBBLCOEAD;

	private Transform ECKJNAECJKK;

	private Transform CDDNABJGHDD;

	private Transform PNIHFHOEPMO;

	private GFButton DEALMAJHAEE;

	private Animator DOJBBCGOLCL;

	private Image IDDCKNKJGDE;

	private Image MPCAGAKMBNE;

	private Transform GDCEIPFOHOA;

	private const float JLGONKBLEBE = 80f;

	private bool MLJMEPCODME;

	private bool HOOPAPCGPKH;

	private List<MMAGDKMKLKC.ENINPFPBIKA> HCENADJNAOF;

	private readonly List<GameObject> CDGLPKDGFAL = new List<GameObject>();

	private readonly List<OBOJOAICGAP> DNOMAGANFOF = new List<OBOJOAICGAP>();

	private readonly List<LCLBKGJCLGN> EDHPGNFKCIJ = new List<LCLBKGJCLGN>();

	private int MNBHIAGHLMB;

	private int AJOBMOOPKJC;

	private Queue<AJKNCHEJGEA> EGLCMHPIAMM = new Queue<AJKNCHEJGEA>();

	private MOIONDGMHPC[] AOFIJMPBENJ;

	private MOIONDGMHPC[] EHKPJODLLHI;

	private Dictionary<int, bool> COBGEFMLKDD = new Dictionary<int, bool>(2);

	private Dictionary<int, int> BGBKJJKBIOC = new Dictionary<int, int>(3);

	private FFLOGEICGNF BBKFNEADOHE;

	private readonly List<MHDAHALFPGA> DHFEABEEDLP = new List<MHDAHALFPGA>();

	private Dictionary<OFGOLGMIBEG, MHDAHALFPGA> GMBBCNOGNDH = new Dictionary<OFGOLGMIBEG, MHDAHALFPGA>();

	private List<OFGOLGMIBEG> OOHHBOOEFGD = new List<OFGOLGMIBEG>();

	private List<OFGOLGMIBEG> LKMAFBGNCGK = new List<OFGOLGMIBEG>();

	private Dictionary<OFGOLGMIBEG, PNJBKICKDLH> MPIJMJPPAIG = new Dictionary<OFGOLGMIBEG, PNJBKICKDLH>();

	private bool NLDKHCCBLFI;

	private Material IFJKBLPNOPK;

	private Material FLAKABEIHBB;

	private List<int> LKHGPECLIHD = new List<int>();

	private Tweener KPKPFICGJAI;

	private Tweener KMKOKFMJHAB;

	private Queue<float> EDOCDGDLHCF = new Queue<float>();

	private Queue<float> HGMJFEPGBOB = new Queue<float>();

	private float ODFNNBFFBBF;

	private float FJBGCMHLOGK;

	private MMAGDKMKLKC MAMAPFHEDNP;

	protected int EHCFGBBPBLD
	{
		get
		{
			return MBMDEPMIMLK;
		}
		set
		{
			MBMDEPMIMLK = value;
			if (MBMDEPMIMLK <= 0)
			{
				MBMDEPMIMLK = 0;
			}
		}
	}

	public void AKAOCLMNGLG()
	{
		foreach (MHDAHALFPGA value in GMBBCNOGNDH.Values)
		{
			value.AKAOCLMNGLG();
			value.DGGKOILCEBJ(1f);
		}
		ONCLBMBDIPP();
	}

	private void JFGPLALGIPM(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (CBIJMMCFJHF != null)
		{
			AKPAGPLMFJM();
		}
	}

	public void LFLFIBHDDKO(Image OLMDOLGNCOL, Image GFCDOJGONNC, float ININKAHFCEO)
	{
		CEAGJALAIOA CS_0024_003C_003E8__locals8 = new CEAGJALAIOA();
		CS_0024_003C_003E8__locals8.bar = OLMDOLGNCOL;
		CS_0024_003C_003E8__locals8.increaseBar = GFCDOJGONNC;
		float duration = Mathf.Abs(ININKAHFCEO - CS_0024_003C_003E8__locals8.increaseBar.fillAmount) * 1.25f;
		CS_0024_003C_003E8__locals8.increaseBar.gameObject.SetActive(value: true);
		CS_0024_003C_003E8__locals8.increaseBar.fillAmount = ININKAHFCEO;
		TweenerCore<float, float, FloatOptions> t = DOTween.To(() => CS_0024_003C_003E8__locals8.bar.fillAmount, (float x) =>
		{
			CS_0024_003C_003E8__locals8.bar.fillAmount = x;
		}, ININKAHFCEO, duration).SetEase(Ease.Linear);
		t.OnComplete(() =>
		{
			CS_0024_003C_003E8__locals8.increaseBar.gameObject.SetActive(value: false);
		});
		t.Play();
	}

	private void CAGNOKPFPAH(Material OLMDOLGNCOL, FOJGNLDHLAA NCKJEFLCKJB, float IMBDBDFDNLH)
	{
		HNGCFMPDNJF(OLMDOLGNCOL, JCDJGMKHCPD.GNIHDIHGNPK.get_Item(NCKJEFLCKJB), IMBDBDFDNLH);
	}

	private void AKPAGPLMFJM()
	{
		FDCHPMPNOCK fDCHPMPNOCK = BBKFNEADOHE.HNJLGJEHPDF(CBIJMMCFJHF.GPNEDNDNELJ);
		BBKFNEADOHE.PPMKFMPLEDF(CBIJMMCFJHF.GPNEDNDNELJ, out var POKJMPINDGN);
		if (POKJMPINDGN == null)
		{
			return;
		}
		List<NPONIEFCCHK> list = global::CBJBMMNFNCJ<List<NPONIEFCCHK>>.BPNNBLKPKGL();
		POKJMPINDGN.LNLHPBEFKOK(list);
		if (list.Count <= 0)
		{
			global::CBJBMMNFNCJ<List<NPONIEFCCHK>>.ReleaseGlobal(list);
			return;
		}
		NPONIEFCCHK iLCIOEJGPBM = default;
		foreach (NPONIEFCCHK item in list)
		{
			if (Singleton<OGNDAJIEOHA>.Instance.FLELAEACHCH >= item.KJAMNHNJCMJ + 1)
			{
				iLCIOEJGPBM = item;
			}
		}
		MMAGDKMKLKC mMAGDKMKLKC = null;
		if (iLCIOEJGPBM.CGMJBLFMMIP == 0)
		{
			if (fDCHPMPNOCK != null)
			{
				mMAGDKMKLKC = LKPKEOCIFAI.HBOIENIDKDF.GetDataById(fDCHPMPNOCK.CEHDLIFIBBH);
			}
		}
		else
		{
			mMAGDKMKLKC = LKPKEOCIFAI.HBOIENIDKDF.GetDataById(iLCIOEJGPBM.CGMJBLFMMIP, ignoreEmpty: true);
		}
		if (mMAGDKMKLKC != null)
		{
			FNBKFAHNIFK(CBIJMMCFJHF.GPNEDNDNELJ, mMAGDKMKLKC, iLCIOEJGPBM);
			global::CBJBMMNFNCJ<List<NPONIEFCCHK>>.ReleaseGlobal(list);
		}
	}

	private void LCLCKGEIBNH(int PAPJDGEPNMB)
	{
		if (BGBKJJKBIOC.ContainsKey(PAPJDGEPNMB))
		{
			BGBKJJKBIOC.set_Item(PAPJDGEPNMB, (BGBKJJKBIOC.get_Item(PAPJDGEPNMB) > 0) ? (BGBKJJKBIOC.get_Item(PAPJDGEPNMB) - 1) : BGBKJJKBIOC.get_Item(PAPJDGEPNMB));
		}
		int num = 0;
		foreach (KeyValuePair<int, int> item in BGBKJJKBIOC)
		{
			num += item.Value;
		}
		if (num <= 0)
		{
			OAEPIMHCDLO(2, MAMAPFHEDNP != null);
		}
		if (BGBKJJKBIOC.ContainsKey(1) && BGBKJJKBIOC.get_Item(1) <= 0)
		{
			AKGOAEIPOCB.gameObject.SetActive(value: false);
		}
		if (BGBKJJKBIOC.ContainsKey(2) && BGBKJJKBIOC.get_Item(2) <= 0)
		{
			BNLOEAAOENG.gameObject.SetActive(value: false);
		}
	}

	public void PNBMFHKKNFO(int NAMCNIHPEPF, int GGGCGFDHIEN, bool GNCHFNJNEJA = false)
	{
		OFGOLGMIBEG fFEPINLCAOM = default;
		fFEPINLCAOM.BJHIGAPDGBP = NAMCNIHPEPF;
		fFEPINLCAOM.DLGPCKOHPFI = AMEELOFALDJ.Element;
		NGJNAHHLJAC(fFEPINLCAOM, GNCHFNJNEJA);
		OFGOLGMIBEG fFEPINLCAOM2 = default;
		fFEPINLCAOM2.BJHIGAPDGBP = GGGCGFDHIEN;
		fFEPINLCAOM2.DLGPCKOHPFI = AMEELOFALDJ.Weapon;
		NGJNAHHLJAC(fFEPINLCAOM2, GNCHFNJNEJA);
	}

	private void KKAOKOIPNEB(Material OLMDOLGNCOL, float ANMLGJEENHK, float ININKAHFCEO, Tweener EMGHKJGHGNK)
	{
		FEKKDMFHBLJ CS_0024_003C_003E8__locals18 = new FEKKDMFHBLJ();
		CS_0024_003C_003E8__locals18.reduceValue = ANMLGJEENHK;
		CS_0024_003C_003E8__locals18._003C_003E4__this = this;
		CS_0024_003C_003E8__locals18.bar = OLMDOLGNCOL;
		CS_0024_003C_003E8__locals18.finalValue = ININKAHFCEO;
		if ((double)Mathf.Abs(CS_0024_003C_003E8__locals18.reduceValue) < 1E-05)
		{
			return;
		}
		float num = Mathf.Abs(CS_0024_003C_003E8__locals18.reduceValue) * 1.25f;
		if (num < 0.2f)
		{
			num *= 4f;
		}
		CAGNOKPFPAH(CS_0024_003C_003E8__locals18.bar, FOJGNLDHLAA.Normal, CS_0024_003C_003E8__locals18.finalValue);
		GCMJIICMOOP(CS_0024_003C_003E8__locals18.bar, FOJGNLDHLAA.Result);
		EMGHKJGHGNK = DOTween.To(() => CS_0024_003C_003E8__locals18.reduceValue, (float x) =>
		{
			CS_0024_003C_003E8__locals18._003C_003E4__this.CAGNOKPFPAH(CS_0024_003C_003E8__locals18.bar, FOJGNLDHLAA.Result, x);
		}, 0f, num).SetEase(Ease.InQuart);
		EMGHKJGHGNK.Play();
		EMGHKJGHGNK.OnComplete(() =>
		{
			if (CS_0024_003C_003E8__locals18.finalValue <= 0f || CS_0024_003C_003E8__locals18._003C_003E4__this.CBIJMMCFJHF.LADOMFNPHAO)
			{
				CS_0024_003C_003E8__locals18._003C_003E4__this.FPNPPHIPMGF(JLDANEKNAAH: false);
			}
			else
			{
				CS_0024_003C_003E8__locals18._003C_003E4__this.ODFNNBFFBBF = 0f;
				CS_0024_003C_003E8__locals18._003C_003E4__this.GCMJIICMOOP(CS_0024_003C_003E8__locals18.bar, FOJGNLDHLAA.Normal);
			}
		});
	}

	private void LACIKEFPEMN(DNJBEJGCEKM IHIJNGMLPPK)
	{
		ANICICLLBNA CS_0024_003C_003E8__locals4 = new ANICICLLBNA();
		HCMEGELGGDA hCMEGELGGDA = (HCMEGELGGDA)IHIJNGMLPPK.PGLIFEADPLM;
		if (hCMEGELGGDA.GPNEDNDNELJ != CBIJMMCFJHF.GPNEDNDNELJ)
		{
			return;
		}
		bool flag = hCMEGELGGDA.HPMLIOLJFFH == Singleton<OGNDAJIEOHA>.Instance.GBMIEDHBDOM;
		CS_0024_003C_003E8__locals4.skill = (IHIJNGMLPPK.NGKDJOAJPGD as CBECIGCMOBD)?.JJPDIFGCGDP.LLECENAFMBE;
		foreach (OBOJOAICGAP item in DNOMAGANFOF)
		{
			int num = -1;
			num = ((HCENADJNAOF == null) ? (-1) : HCENADJNAOF.FindIndex((MMAGDKMKLKC.ENINPFPBIKA item) => item.PJOFGPJCPND.IFJABGMAMOB(CS_0024_003C_003E8__locals4.skill.HNOBDDMAMNP.BJHIGAPDGBP)));
			if (num >= 0)
			{
				bool flag2 = item.LEBLNKIAIOG == num;
				if (flag2)
				{
					item.OJMJFDIHBOD(AJNJHLJLDPI: false);
					item.HGEAEKIEAMJ(flag & flag2);
				}
			}
		}
		foreach (LCLBKGJCLGN item2 in EDHPGNFKCIJ)
		{
			int num2 = -1;
			num2 = ((HCENADJNAOF == null) ? (-1) : HCENADJNAOF.FindIndex((MMAGDKMKLKC.ENINPFPBIKA item) => item.PJOFGPJCPND.IFJABGMAMOB(CS_0024_003C_003E8__locals4.skill.HNOBDDMAMNP.BJHIGAPDGBP)));
			if (num2 >= 0)
			{
				bool flag3 = item2.LEBLNKIAIOG == num2;
				if (flag3)
				{
					item2.OJMJFDIHBOD(AJNJHLJLDPI: false);
					item2.HGEAEKIEAMJ(flag & flag3);
				}
			}
		}
		if (((HCENADJNAOF == null) ? (-1) : HCENADJNAOF.FindIndex((MMAGDKMKLKC.ENINPFPBIKA item) => item.PJOFGPJCPND.IFJABGMAMOB(CS_0024_003C_003E8__locals4.skill.HNOBDDMAMNP.BJHIGAPDGBP))) >= 0)
		{
			HOOPAPCGPKH = true;
		}
	}

	private void CPBEHOOBMBP(DNJBEJGCEKM IHIJNGMLPPK)
	{
	}

	private void NGJNAHHLJAC(OFGOLGMIBEG FFEPINLCAOM, bool GNCHFNJNEJA = false)
	{
		if (GMBBCNOGNDH.TryGetValue(FFEPINLCAOM, out var value) && (value.ELMGNMOCCHH(FFEPINLCAOM) || value.MCMCLHEOHML(FFEPINLCAOM)))
		{
			value.PNBMFHKKNFO(GNCHFNJNEJA);
			if (GNCHFNJNEJA)
			{
				NGKJEMABOHC();
			}
		}
		if (!GNCHFNJNEJA)
		{
			return;
		}
		foreach (MHDAHALFPGA item in DHFEABEEDLP)
		{
			if (item.ELMGNMOCCHH(FFEPINLCAOM) || item.MCMCLHEOHML(FFEPINLCAOM))
			{
				item.DGGKOILCEBJ(1f);
			}
			else
			{
				item.DGGKOILCEBJ(0.7f);
			}
		}
	}

	private void BPDNOJHOPEH()
	{
		PJHIGFHJHLN.SetBool(PODIBHMCHPN, value: false);
		PJHIGFHJHLN.SetInteger(FODBFLEDPEK, IBKADHEOJAP);
		PJHIGFHJHLN.SetInteger(NLPDDLAEGBB, IBKADHEOJAP);
		PJHIGFHJHLN.SetInteger(FODBFLEDPEK, NCNHBDBHCCL);
		PJHIGFHJHLN.SetInteger(NLPDDLAEGBB, NCNHBDBHCCL);
	}

	private void MMGKDANJJIE(bool GGOAIPJMOHC = false)
	{
		int count = MPIJMJPPAIG.Count;
		AJJBBLCOEAD.gameObject.SetActive(count != 0 && KBHNNINKJLI());
		GMBBCNOGNDH.Clear();
		if (DHFEABEEDLP.Count > count)
		{
			for (int i = count; i < DHFEABEEDLP.Count; i++)
			{
				DHFEABEEDLP.get_Item(i).FPNPPHIPMGF(JLDANEKNAAH: false);
			}
		}
		for (int j = 0; j < count; j++)
		{
			LCBCHGCJANG lCBCHGCJANG = new LCBCHGCJANG();
			if (DHFEABEEDLP.Count == j)
			{
				MHDAHALFPGA mHDAHALFPGA = new MHDAHALFPGA(AJJBBLCOEAD);
				mHDAHALFPGA.FPNPPHIPMGF(JLDANEKNAAH: false);
				DHFEABEEDLP.Add(mHDAHALFPGA);
			}
			lCBCHGCJANG.elementTag = default;
			if (j < OOHHBOOEFGD.Count)
			{
				lCBCHGCJANG.elementTag = OOHHBOOEFGD.get_Item(j);
			}
			else if (j - OOHHBOOEFGD.Count < LKMAFBGNCGK.Count)
			{
				lCBCHGCJANG.elementTag = LKMAFBGNCGK.get_Item(j - OOHHBOOEFGD.Count);
			}
			lCBCHGCJANG.curBattleObjBuff = DHFEABEEDLP.get_Item(j);
			if (MPIJMJPPAIG.TryGetValue(lCBCHGCJANG.elementTag, out lCBCHGCJANG.elementType))
			{
				CBEPHPPOFMN CS_0024_003C_003E8__locals23 = new CBEPHPPOFMN();
				CS_0024_003C_003E8__locals23.CS_0024_003C_003E8__locals1 = lCBCHGCJANG;
				CS_0024_003C_003E8__locals23.level = 0;
				if (CS_0024_003C_003E8__locals23.CS_0024_003C_003E8__locals1.elementTag.DLGPCKOHPFI == AMEELOFALDJ.Element)
				{
					CS_0024_003C_003E8__locals23.level = CBIJMMCFJHF.BLHBMMEGEDA(CS_0024_003C_003E8__locals23.CS_0024_003C_003E8__locals1.elementTag.BJHIGAPDGBP);
				}
				if (CS_0024_003C_003E8__locals23.CS_0024_003C_003E8__locals1.elementTag.DLGPCKOHPFI == AMEELOFALDJ.Weapon)
				{
					CS_0024_003C_003E8__locals23.level = CBIJMMCFJHF.NEIPNDLJPIC(CS_0024_003C_003E8__locals23.CS_0024_003C_003E8__locals1.elementTag.BJHIGAPDGBP);
				}
				if (GGOAIPJMOHC)
				{
					Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(j, (object o) =>
					{
						CS_0024_003C_003E8__locals23.CS_0024_003C_003E8__locals1.curBattleObjBuff.FPNPPHIPMGF(JLDANEKNAAH: true);
						CS_0024_003C_003E8__locals23.CS_0024_003C_003E8__locals1.curBattleObjBuff.LLLJADMLHMO(() =>
						{
							CS_0024_003C_003E8__locals23.CS_0024_003C_003E8__locals1.curBattleObjBuff.PKBKGFGNFBL(CS_0024_003C_003E8__locals23.CS_0024_003C_003E8__locals1.elementTag.BJHIGAPDGBP, CS_0024_003C_003E8__locals23.CS_0024_003C_003E8__locals1.elementTag.DLGPCKOHPFI, CS_0024_003C_003E8__locals23.CS_0024_003C_003E8__locals1.elementType, CS_0024_003C_003E8__locals23.level);
						});
					});
				}
				else
				{
					CS_0024_003C_003E8__locals23.CS_0024_003C_003E8__locals1.curBattleObjBuff.PKBKGFGNFBL(CS_0024_003C_003E8__locals23.CS_0024_003C_003E8__locals1.elementTag.BJHIGAPDGBP, CS_0024_003C_003E8__locals23.CS_0024_003C_003E8__locals1.elementTag.DLGPCKOHPFI, CS_0024_003C_003E8__locals23.CS_0024_003C_003E8__locals1.elementType, CS_0024_003C_003E8__locals23.level);
					CS_0024_003C_003E8__locals23.CS_0024_003C_003E8__locals1.curBattleObjBuff.FPNPPHIPMGF(JLDANEKNAAH: true);
				}
				GMBBCNOGNDH.Add(CS_0024_003C_003E8__locals23.CS_0024_003C_003E8__locals1.elementTag, CS_0024_003C_003E8__locals23.CS_0024_003C_003E8__locals1.curBattleObjBuff);
			}
			else
			{
				lCBCHGCJANG.curBattleObjBuff.FPNPPHIPMGF(JLDANEKNAAH: false);
			}
		}
	}

	public void HCFOMJIBDNP(HCMEGELGGDA IOJPEFJHEJM)
	{
		BMFMMLALHPF = IOJPEFJHEJM;
		CPGKOJDKDGJ();
	}

	private void HNGCFMPDNJF(Material OLMDOLGNCOL, int LCHEENAAGGA, float IMBDBDFDNLH)
	{
		JCDJGMKHCPD.LCADCPBFPPK(OLMDOLGNCOL, LCHEENAAGGA, IMBDBDFDNLH);
	}

	private OBOJOAICGAP BOAAHLMEKDO(int JFDBEBMJNEE)
	{
		OBOJOAICGAP oBOJOAICGAP = null;
		if (DNOMAGANFOF.Count > JFDBEBMJNEE)
		{
			oBOJOAICGAP = DNOMAGANFOF.get_Item(JFDBEBMJNEE);
		}
		else
		{
			oBOJOAICGAP = new OBOJOAICGAP(LBEEICEGLLH);
			DNOMAGANFOF.Add(oBOJOAICGAP);
		}
		return oBOJOAICGAP;
	}

	private int DLKGEPLOCNF(int GNJEJFKGGAM, int FHIAAGBIFOL = 0)
	{
		if (FHIAAGBIFOL == 0)
		{
			FHIAAGBIFOL = CBIJMMCFJHF.MDOEPDEILIN.JOKJKBCBJAG(DevelopProperty.MaxWillValue, true);
		}
		return Mathf.Max(GNJEJFKGGAM, FHIAAGBIFOL);
	}

	private void BNCMCBBEFOL(SmoothMask OLMDOLGNCOL, SmoothMask DNEGOHNBBAO, float ININKAHFCEO)
	{
		KPCJBMNJGCK CS_0024_003C_003E8__locals15 = new KPCJBMNJGCK();
		CS_0024_003C_003E8__locals15.reduceBar = DNEGOHNBBAO;
		CS_0024_003C_003E8__locals15._003C_003E4__this = this;
		CS_0024_003C_003E8__locals15.bar = OLMDOLGNCOL;
		float duration = Mathf.Abs(ININKAHFCEO - CS_0024_003C_003E8__locals15.reduceBar.FillAmount) * 1.25f;
		CS_0024_003C_003E8__locals15.bar.FillAmount = ININKAHFCEO;
		CS_0024_003C_003E8__locals15.reduceBar.gameObject.SetActive(value: true);
		if (ININKAHFCEO - CS_0024_003C_003E8__locals15.reduceBar.FillAmount > 0f)
		{
			NILENJMDHPB.color = new Color(1f, 1f, 1f);
		}
		else
		{
			NILENJMDHPB.color = new Color(1f, 201f / 255f, 161f / 255f);
		}
		KPKPFICGJAI = DOTween.To(() => CS_0024_003C_003E8__locals15.reduceBar.FillAmount, (float x) =>
		{
			CS_0024_003C_003E8__locals15.reduceBar.FillAmount = x;
		}, ININKAHFCEO, duration).SetEase(Ease.InQuart);
		KPKPFICGJAI.Play();
		KPKPFICGJAI.OnComplete(() =>
		{
			CS_0024_003C_003E8__locals15.reduceBar.gameObject.SetActive(value: false);
			if (CS_0024_003C_003E8__locals15._003C_003E4__this.EDOCDGDLHCF.Count > 0)
			{
				float iNINKAHFCEO = CS_0024_003C_003E8__locals15._003C_003E4__this.EDOCDGDLHCF.Dequeue();
				CS_0024_003C_003E8__locals15._003C_003E4__this.BNCMCBBEFOL(CS_0024_003C_003E8__locals15.bar, CS_0024_003C_003E8__locals15.reduceBar, iNINKAHFCEO);
			}
		});
	}

	private void CPGKOJDKDGJ()
	{
		IJCKIEAGGPB();
		ECKJNAECJKK.gameObject.SetActive(value: true);
	}

	private void MEFCEDIKOKK(long IHCHOJFOAAJ, FDCHPMPNOCK CBIAKIPKELF)
	{
		if (CBIAKIPKELF == null || CBIAKIPKELF.CEHDLIFIBBH == 0)
		{
			return;
		}
		if (FFELFAFJNKL.gameObject.activeSelf)
		{
			FFELFAFJNKL.gameObject.SetActive(value: false);
			foreach (OBOJOAICGAP item in DNOMAGANFOF)
			{
				item.GHFBIPNAGJM(LIGNLLAANKI: true);
				item.NKKEJDKGIKJ(LIGNLLAANKI: false);
			}
			foreach (LCLBKGJCLGN item2 in EDHPGNFKCIJ)
			{
				item2.GHFBIPNAGJM(LIGNLLAANKI: true);
				item2.NKKEJDKGIKJ(LIGNLLAANKI: false);
			}
		}
		if (HBODPNLBBFI != null && HBODPNLBBFI.BJHIGAPDGBP == CBIAKIPKELF.BJHIGAPDGBP && !MLJMEPCODME)
		{
			return;
		}
		if (HBODPNLBBFI == null || HBODPNLBBFI.BJHIGAPDGBP != CBIAKIPKELF.BJHIGAPDGBP)
		{
			AJOBMOOPKJC = Singleton<OGNDAJIEOHA>.Instance.FLELAEACHCH - 1;
		}
		if (HBODPNLBBFI != null && HBODPNLBBFI.BJHIGAPDGBP != CBIAKIPKELF.BJHIGAPDGBP)
		{
			HCENADJNAOF = null;
		}
		MLJMEPCODME = false;
		HBODPNLBBFI = CBIAKIPKELF;
		MMAGDKMKLKC dataById = LKPKEOCIFAI.HBOIENIDKDF.GetDataById(CBIAKIPKELF.CEHDLIFIBBH);
		if (dataById == null)
		{
			return;
		}
		FOKIGNCHAFL.SetTrigger("GrpSkill_Refresh");
		int key = AJOBMOOPKJC % dataById.EINICLIIEID.Count;
		GFMDEFDOHBB.gameObject.SetActive(value: false);
		if (dataById.EINICLIIEID.TryGetValue((uint)key, out var value))
		{
			GFMDEFDOHBB.gameObject.SetActive(value: true);
			foreach (OBOJOAICGAP item3 in DNOMAGANFOF)
			{
				item3.FPNPPHIPMGF(JLDANEKNAAH: false);
			}
			foreach (LCLBKGJCLGN item4 in EDHPGNFKCIJ)
			{
				item4.FPNPPHIPMGF(JLDANEKNAAH: false);
			}
			int num = 0;
			int num2 = 0;
			HCENADJNAOF = value;
			foreach (MMAGDKMKLKC.ENINPFPBIKA item5 in value)
			{
				HOOKCBGHHLC dataById2 = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(item5.PJOFGPJCPND[0]);
				uint[] pJOFGPJCPND = item5.PJOFGPJCPND;
				for (int i = 0; i < pJOFGPJCPND.Length; i++)
				{
					_ = pJOFGPJCPND[i];
					_ = dataById2?.LFPJDEMLLCC;
				}
				if (item5.HCPMOEEGGLN == MMAGDKMKLKC.ENINPFPBIKA.KPGOMPEMLKK.Move)
				{
					LCLBKGJCLGN lCLBKGJCLGN = GKDHFNEPMIB(num2);
					lCLBKGJCLGN.PKBKGFGNFBL(dataById2, num);
					lCLBKGJCLGN.EHINKEJEODJ.transform.SetSiblingIndex(num + num2);
					num2++;
				}
				BOAAHLMEKDO(num).PKBKGFGNFBL(dataById2, num);
				if (dataById2 != null && dataById2.HJANMMINPGN != null && dataById2.HJANMMINPGN != "")
				{
					num++;
				}
			}
		}
		OAEPIMHCDLO(2, HBODPNLBBFI != null, OHBDNPGDMEF: true);
	}

	private void FLDOHCHBAJP(Material OLMDOLGNCOL, HCEOKBFIEBH EHOBLPENNHP)
	{
		JCDJGMKHCPD.HDKIFICMIKD(OLMDOLGNCOL, JCDJGMKHCPD.FPLMOBNONGG.get_Item(HCEOKBFIEBH.Normal));
		JCDJGMKHCPD.HDKIFICMIKD(OLMDOLGNCOL, JCDJGMKHCPD.FPLMOBNONGG.get_Item(HCEOKBFIEBH.Boss));
		JCDJGMKHCPD.HDKIFICMIKD(OLMDOLGNCOL, JCDJGMKHCPD.FPLMOBNONGG.get_Item(HCEOKBFIEBH.Difficult));
		JCDJGMKHCPD.NJKFMGEGGHO(OLMDOLGNCOL, JCDJGMKHCPD.FPLMOBNONGG.get_Item(EHOBLPENNHP));
	}

	private int ELGKMKMIMJE()
	{
		return CBIJMMCFJHF.MDOEPDEILIN.JOKJKBCBJAG(DevelopProperty.MaxHp, true);
	}

	protected void KNLHPLIAMEA(DNJBEJGCEKM IHIJNGMLPPK)
	{
	}

	protected virtual void EAHOCDHNLBO(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK.PGLIFEADPLM is FEAOJHGABFL fEAOJHGABFL && fEAOJHGABFL == CBIJMMCFJHF)
		{
			DAEMENFMJJM();
		}
	}

	private float DPHOJAAHEJL(Material OLMDOLGNCOL, FOJGNLDHLAA NCKJEFLCKJB)
	{
		return LADJCICKOEG(OLMDOLGNCOL, JCDJGMKHCPD.GNIHDIHGNPK.get_Item(NCKJEFLCKJB));
	}

	private void FOFHBLIJGLA(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if ((int)IHIJNGMLPPK.PGLIFEADPLM == CBIJMMCFJHF.GPNEDNDNELJ)
		{
			int pAPJDGEPNMB = (int)IHIJNGMLPPK.NGKDJOAJPGD;
			LCLCKGEIBNH(pAPJDGEPNMB);
		}
	}

	public void ANCDNMNLLOC()
	{
		int num = CBIJMMCFJHF.IHJPDFHFHHD;
		int pCCDFGIPOCB = CBIJMMCFJHF.BDILEKECPDO;
		if (num == 0)
		{
			PJHIGFHJHLN.gameObject.SetActive(value: false);
			CCIDCPIEBMN = false;
			return;
		}
		int num2 = EEJFDONKMDF(pCCDFGIPOCB, num);
		BPDNOJHOPEH();
		if (num2 == NKCDIMKGABE)
		{
			JDCANGFAEGE.sprite = APCFNMEIDEM.LJKFCBPIPDA("Icon_Steady_2");
			PJHIGFHJHLN.SetInteger(KOIDNIONGEE, PKHEBIPDCMA);
		}
		else if (num2 == HDEPGHKBJOL)
		{
			JDCANGFAEGE.sprite = APCFNMEIDEM.LJKFCBPIPDA("Icon_Steady_1");
			PJHIGFHJHLN.SetInteger(KOIDNIONGEE, KOIACEOLCID);
		}
		else if (num2 == AKBAIJLHFFK)
		{
			JDCANGFAEGE.sprite = APCFNMEIDEM.LJKFCBPIPDA("Icon_Steady_0");
			PJHIGFHJHLN.SetInteger(KOIDNIONGEE, ALAOKFEOMEN);
		}
		JAPICDNGMCA.text = pCCDFGIPOCB.ToString();
	}

	public void EOOPGPMHCMD()
	{
		EHCFGBBPBLD = CBIJMMCFJHF.FNLEFMLEHNK;
		OEBACFCGMDK();
	}

	public void IEGIDPNGJOF()
	{
		if (!NLDKHCCBLFI)
		{
			Material material = UnityEngine.Object.Instantiate(MGBLDKAINJN.GetComponent<Graphic>().material);
			MGBLDKAINJN.GetComponent<Graphic>().material = material;
			IFJKBLPNOPK = material;
			MGBLDKAINJN.gameObject.SetActive(value: true);
			Material material2 = UnityEngine.Object.Instantiate(DKOPCALFEEK.GetComponent<Graphic>().material);
			DKOPCALFEEK.GetComponent<Graphic>().material = material2;
			FLAKABEIHBB = material2;
			NLDKHCCBLFI = true;
		}
		else
		{
			MGBLDKAINJN.GetComponent<Graphic>().material = IFJKBLPNOPK;
			DKOPCALFEEK.GetComponent<Graphic>().material = FLAKABEIHBB;
		}
		FLDOHCHBAJP(IFJKBLPNOPK, HCEOKBFIEBH.Boss);
		GCMJIICMOOP(IFJKBLPNOPK, FOJGNLDHLAA.Normal);
		LGJGFEAKLGJ(IFJKBLPNOPK, 2f);
		CAGNOKPFPAH(IFJKBLPNOPK, FOJGNLDHLAA.Limit, 0f);
	}

	private void OEBACFCGMDK()
	{
		GCMJIICMOOP(IFJKBLPNOPK, FOJGNLDHLAA.Normal);
		GCMJIICMOOP(FLAKABEIHBB, FOJGNLDHLAA.Normal);
		int num = CBIJMMCFJHF.MDOEPDEILIN.JOKJKBCBJAG(DevelopProperty.Hp, false);
		int num2 = ELGKMKMIMJE();
		float iMBDBDFDNLH = (float)num * 1f / (float)num2;
		CAGNOKPFPAH(IFJKBLPNOPK, FOJGNLDHLAA.Normal, iMBDBDFDNLH);
		int num3 = CBIJMMCFJHF.MDOEPDEILIN.JOKJKBCBJAG(DevelopProperty.ShieldHp, false);
		float iMBDBDFDNLH2 = JCDJGMKHCPD.IPBGANNMLMA(num3, num2);
		CAGNOKPFPAH(FLAKABEIHBB, FOJGNLDHLAA.Normal, iMBDBDFDNLH2);
		DKOPCALFEEK.gameObject.SetActive(num3 > 0);
	}

	public void FNKEGAOPJHD(int LCHFINGILBK, FEAOJHGABFL IOJPEFJHEJM)
	{
		int num = ELGKMKMIMJE();
		float iNINKAHFCEO = ((num != 0) ? ((float)LCHFINGILBK / (float)num) : 0f);
		DKOPCALFEEK.gameObject.SetActive(value: true);
		AOICLNLPCCE(FLAKABEIHBB, iNINKAHFCEO);
	}

	private int EEJFDONKMDF(int PCCDFGIPOCB, int BLHIFNLLDDI)
	{
		if (PCCDFGIPOCB == BLHIFNLLDDI)
		{
			return NKCDIMKGABE;
		}
		if (PCCDFGIPOCB == 0)
		{
			return AKBAIJLHFFK;
		}
		return HDEPGHKBJOL;
	}

	public void LPGHBBNLIFA(HCMEGELGGDA IOJPEFJHEJM)
	{
		if (CBIJMMCFJHF != null)
		{
			Debug.LogError("重复注册了两个BOSS，真的没问题吗？");
		}
		CBIJMMCFJHF = IOJPEFJHEJM;
		DEEDBHIBMCM();
		HCJEOIFODKL();
	}

	private void NEPGGHMKFPB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if ((OJEFCEALLMA)DKMPBDOFJNA.NGKDJOAJPGD == OJEFCEALLMA.BossAIData)
		{
			AKPAGPLMFJM();
		}
	}

	private void BGLNFHMPBAA(DNJBEJGCEKM IHIJNGMLPPK)
	{
		MDAAJBLGHDI CS_0024_003C_003E8__locals2 = new MDAAJBLGHDI();
		if ((long)IHIJNGMLPPK.PGLIFEADPLM != CBIJMMCFJHF.GPNEDNDNELJ)
		{
			return;
		}
		CS_0024_003C_003E8__locals2.skill = IHIJNGMLPPK.NGKDJOAJPGD as HOOKCBGHHLC;
		foreach (OBOJOAICGAP item in DNOMAGANFOF)
		{
			int num = -1;
			num = ((HCENADJNAOF == null) ? (-1) : HCENADJNAOF.FindIndex((MMAGDKMKLKC.ENINPFPBIKA item) => item.PJOFGPJCPND.IFJABGMAMOB(CS_0024_003C_003E8__locals2.skill.BJHIGAPDGBP)));
			if (num >= 0)
			{
				item.OJMJFDIHBOD(item.LEBLNKIAIOG == num);
			}
		}
		LNEOPJCJJOD(IHIJNGMLPPK);
	}

	private void IPNLKMMODFF(int PAPJDGEPNMB)
	{
		OAEPIMHCDLO(2, IMBDBDFDNLH: false);
		if (BGBKJJKBIOC != null)
		{
			if (!BGBKJJKBIOC.ContainsKey(PAPJDGEPNMB))
			{
				BGBKJJKBIOC.Add(PAPJDGEPNMB, 0);
			}
			BGBKJJKBIOC.get_Item(PAPJDGEPNMB)++;
		}
	}

	private void DEEDBHIBMCM()
	{
		KIGIFPPMDJM dataById = LKPKEOCIFAI.BFMCMPGPCLP.GetDataById(CBIJMMCFJHF.MCGAGLHLLPG);
		KMMDMKMAJPD.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.LOFOELMBDBM);
		if ((dataById.IMCLHANGPAJ & 1) != 0)
		{
			HMDBMNMCBKB.gameObject.SetActive(value: true);
		}
		else
		{
			HMDBMNMCBKB.gameObject.SetActive(value: false);
		}
		FFIMNKMDFIK.gameObject.SetActive(value: true);
		OKCKNKBGLAO.gameObject.SetActive(value: false);
		NBMEKEHFBDM.FillAmount = 1f;
		ANCDNMNLLOC();
		KMDHINMCGBO = ELGKMKMIMJE();
		AFENFIECNCO = CBIJMMCFJHF.IHJPDFHFHHD;
		EHCFGBBPBLD = CBIJMMCFJHF.FNLEFMLEHNK;
		EJMNGEAEJAA = CBIJMMCFJHF.GDINNFLFIBD;
		FLCFOJKIFFO = CBIJMMCFJHF.BDILEKECPDO;
		EOOPGPMHCMD();
		MDPHNIIDJPP(CBIJMMCFJHF);
		DAEMENFMJJM();
		AKPAGPLMFJM();
		LFFLEMFEEBM();
		MMGKDANJJIE();
		BGBKJJKBIOC?.Clear();
		COBGEFMLKDD?.Clear();
		OENJGOMDGGL(CBIJMMCFJHF.HPMLIOLJFFH);
	}

	private void FNBKFAHNIFK(long IHCHOJFOAAJ, MMAGDKMKLKC DFOIKGJPEJL, NPONIEFCCHK ILCIOEJGPBM)
	{
		if (DFOIKGJPEJL == null)
		{
			return;
		}
		if (FFELFAFJNKL.gameObject.activeSelf)
		{
			FFELFAFJNKL.gameObject.SetActive(value: false);
			foreach (OBOJOAICGAP item in DNOMAGANFOF)
			{
				item.GHFBIPNAGJM(LIGNLLAANKI: true);
				item.NKKEJDKGIKJ(LIGNLLAANKI: false);
			}
			foreach (LCLBKGJCLGN item2 in EDHPGNFKCIJ)
			{
				item2.GHFBIPNAGJM(LIGNLLAANKI: true);
				item2.NKKEJDKGIKJ(LIGNLLAANKI: false);
			}
		}
		if (MAMAPFHEDNP != null && MAMAPFHEDNP.BJHIGAPDGBP == DFOIKGJPEJL.BJHIGAPDGBP && !MLJMEPCODME)
		{
			return;
		}
		if (MAMAPFHEDNP == null || MAMAPFHEDNP.BJHIGAPDGBP != DFOIKGJPEJL.BJHIGAPDGBP)
		{
			AJOBMOOPKJC = ILCIOEJGPBM.KJAMNHNJCMJ;
		}
		if (MAMAPFHEDNP != null && MAMAPFHEDNP.BJHIGAPDGBP != DFOIKGJPEJL.BJHIGAPDGBP)
		{
			HCENADJNAOF = null;
		}
		MLJMEPCODME = false;
		MAMAPFHEDNP = DFOIKGJPEJL;
		FOKIGNCHAFL.SetTrigger("GrpSkill_Refresh");
		_ = AJOBMOOPKJC;
		long num = (ILCIOEJGPBM.HDAJEMGBPII - 1) % DFOIKGJPEJL.EINICLIIEID.Count;
		GFMDEFDOHBB.gameObject.SetActive(value: false);
		if (DFOIKGJPEJL.EINICLIIEID.TryGetValue((uint)num, out var value))
		{
			GFMDEFDOHBB.gameObject.SetActive(value: true);
			foreach (OBOJOAICGAP item3 in DNOMAGANFOF)
			{
				item3.FPNPPHIPMGF(JLDANEKNAAH: false);
			}
			foreach (LCLBKGJCLGN item4 in EDHPGNFKCIJ)
			{
				item4.FPNPPHIPMGF(JLDANEKNAAH: false);
			}
			int num2 = 0;
			int num3 = 0;
			HCENADJNAOF = value;
			foreach (MMAGDKMKLKC.ENINPFPBIKA item5 in value)
			{
				HOOKCBGHHLC dataById = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(item5.PJOFGPJCPND[0]);
				uint[] pJOFGPJCPND = item5.PJOFGPJCPND;
				for (int i = 0; i < pJOFGPJCPND.Length; i++)
				{
					_ = pJOFGPJCPND[i];
					_ = dataById?.LFPJDEMLLCC;
				}
				if (item5.HCPMOEEGGLN == MMAGDKMKLKC.ENINPFPBIKA.KPGOMPEMLKK.Move)
				{
					LCLBKGJCLGN lCLBKGJCLGN = GKDHFNEPMIB(num3);
					lCLBKGJCLGN.PKBKGFGNFBL(dataById, num2);
					lCLBKGJCLGN.EHINKEJEODJ.transform.SetSiblingIndex(num2 + num3);
					num3++;
				}
				BOAAHLMEKDO(num2).PKBKGFGNFBL(dataById, num2);
				if (dataById != null && dataById.HJANMMINPGN != null && dataById.HJANMMINPGN != "")
				{
					num2++;
				}
			}
		}
		OAEPIMHCDLO(2, MAMAPFHEDNP != null, OHBDNPGDMEF: true);
	}

	[CompilerGenerated]
	private void JAELOAGOCGC()
	{
		foreach (OBOJOAICGAP item in DNOMAGANFOF)
		{
			item.GHFBIPNAGJM(LIGNLLAANKI: true);
			item.NKKEJDKGIKJ(LIGNLLAANKI: false);
		}
		foreach (LCLBKGJCLGN item2 in EDHPGNFKCIJ)
		{
			item2.GHFBIPNAGJM(LIGNLLAANKI: true);
			item2.NKKEJDKGIKJ(LIGNLLAANKI: false);
		}
		FFELFAFJNKL.gameObject.SetActive(value: false);
	}

	private void OAEPIMHCDLO(int PAPJDGEPNMB, bool IMBDBDFDNLH, bool OHBDNPGDMEF = false)
	{
		if (!COBGEFMLKDD.ContainsKey(PAPJDGEPNMB))
		{
			COBGEFMLKDD.Add(PAPJDGEPNMB, IMBDBDFDNLH);
		}
		else
		{
			COBGEFMLKDD.set_Item(PAPJDGEPNMB, IMBDBDFDNLH);
		}
		if (OHBDNPGDMEF)
		{
			return;
		}
		bool active = true;
		foreach (KeyValuePair<int, bool> item in COBGEFMLKDD)
		{
			if (!item.Value)
			{
				active = false;
			}
		}
		GFMDEFDOHBB.gameObject.SetActive(active);
	}

	public void CENBINGNOFK(long MGCHOMNCHKJ)
	{
		if (BMFMMLALHPF != null && !BMFMMLALHPF.LADOMFNPHAO && CBIJMMCFJHF != null && !CBIJMMCFJHF.LADOMFNPHAO && MGCHOMNCHKJ == BMFMMLALHPF.GPNEDNDNELJ)
		{
			BCKLOJOFMNJ();
		}
	}

	private void BHJOLAGLIDM()
	{
		int pCCDFGIPOCB = CBIJMMCFJHF.BDILEKECPDO;
		int bLHIFNLLDDI = CBIJMMCFJHF.IHJPDFHFHHD;
		AILKJFOPDOI(pCCDFGIPOCB, bLHIFNLLDDI);
	}

	public void ECDABNCMNAP(int DFEOLOMNKLF, int KOALGAPPHMK, LGKCHFJHBCM PLDNADKNAIA)
	{
	}

	public void ONCLBMBDIPP(bool LAPECPONGPF = false)
	{
		if (HLIBPOGPHKL != null)
		{
			HLIBPOGPHKL.gameObject.SetActive(value: false);
		}
	}

	private void BIKPAJCMNIB()
	{
		LKMAFBGNCGK.Clear();
		if (CBIJMMCFJHF == null || CBIJMMCFJHF == null || CBIJMMCFJHF.LADOMFNPHAO)
		{
			return;
		}
		LKHGPECLIHD.Clear();
		CICBDNJLIBA.LCKBDCGFPHC(CBIJMMCFJHF.LMBCPBEHLAE(), LKHGPECLIHD);
		OFGOLGMIBEG oFGOLGMIBEG = default;
		foreach (int item in LKHGPECLIHD)
		{
			bool flag = false;
			foreach (OFGOLGMIBEG item2 in OOHHBOOEFGD)
			{
				if (item2.BJHIGAPDGBP == item)
				{
					flag = true;
					break;
				}
			}
			oFGOLGMIBEG.BJHIGAPDGBP = item;
			oFGOLGMIBEG.DLGPCKOHPFI = AMEELOFALDJ.Element;
			if (!MPIJMJPPAIG.ContainsKey(oFGOLGMIBEG))
			{
				MPIJMJPPAIG.Add(oFGOLGMIBEG, PNJBKICKDLH.Buff);
			}
			if (!flag)
			{
				LKMAFBGNCGK.Add(oFGOLGMIBEG);
			}
		}
	}

	private void LEJLAKHPGEE(DNJBEJGCEKM IHIJNGMLPPK)
	{
	}

	public void MHEEICBDOEE()
	{
		if (EGLCMHPIAMM != null && EGLCMHPIAMM.Count > 0)
		{
			foreach (AJKNCHEJGEA item in EGLCMHPIAMM)
			{
				if (item != null && !item.LLLONELJNAG)
				{
					item.OFCHJEBIIKP();
				}
			}
		}
		if (EGLCMHPIAMM != null)
		{
			EGLCMHPIAMM.Clear();
		}
		if (DNOMAGANFOF != null && DNOMAGANFOF.Count > 0)
		{
			foreach (OBOJOAICGAP item2 in DNOMAGANFOF)
			{
				item2?.MHEEICBDOEE();
			}
		}
		if (EDHPGNFKCIJ != null && EDHPGNFKCIJ.Count > 0)
		{
			foreach (LCLBKGJCLGN item3 in EDHPGNFKCIJ)
			{
				item3?.MHEEICBDOEE();
			}
		}
		if (CDGLPKDGFAL != null && CDGLPKDGFAL.Count > 0)
		{
			foreach (GameObject item4 in CDGLPKDGFAL)
			{
				if (item4 != null)
				{
					Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item4);
				}
			}
		}
		foreach (MHDAHALFPGA item5 in DHFEABEEDLP)
		{
			item5.MHEEICBDOEE();
		}
		DHFEABEEDLP.Clear();
		BGBKJJKBIOC?.Clear();
		COBGEFMLKDD?.Clear();
		if (ADEEMNGBBNB != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(ADEEMNGBBNB);
		}
	}

	private int CEAKIMAFMCE(FPJOLKOMCBK JPCOPJPNLCI, FPJOLKOMCBK MNBIFOMOPAC)
	{
		if (JPCOPJPNLCI.MCECGOJNAPA < MNBIFOMOPAC.MCECGOJNAPA)
		{
			return -1;
		}
		return 1;
	}

	private void CJKLEODJNIF(DNJBEJGCEKM IHIJNGMLPPK)
	{
		Tuple<uint, int> tuple = (Tuple<uint, int>)IHIJNGMLPPK.PGLIFEADPLM;
		if ((bool)IHIJNGMLPPK.NGKDJOAJPGD)
		{
			HOOKCBGHHLC dataById = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(tuple.Item1);
			if (dataById == null)
			{
				return;
			}
			FFELFAFJNKL.gameObject.SetActive(value: true);
			LLDBHFIMIFD.gameObject.SetActive(value: true);
			LLDBHFIMIFD.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.MOLMKCBPIAH);
			BOCIONEAPMD.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.JPINLMMEIFF);
			foreach (OBOJOAICGAP item in DNOMAGANFOF)
			{
				item.NKKEJDKGIKJ(item.JAJDCPHMGPC.IHCHOJFOAAJ == dataById.BJHIGAPDGBP && item.LEBLNKIAIOG == tuple.Item2);
			}
			{
				foreach (LCLBKGJCLGN item2 in EDHPGNFKCIJ)
				{
					item2.NKKEJDKGIKJ(LIGNLLAANKI: false);
				}
				return;
			}
		}
		FFELFAFJNKL.gameObject.SetActive(value: false);
	}

	public void IKEJHHGJEMI(bool JLDANEKNAAH)
	{
		if (!JLDANEKNAAH)
		{
			return;
		}
		MOIONDGMHPC[] aOFIJMPBENJ;
		if (OPKKIGMDEOA.gameObject.activeInHierarchy && AOFIJMPBENJ != null)
		{
			aOFIJMPBENJ = AOFIJMPBENJ;
			foreach (MOIONDGMHPC mOIONDGMHPC in aOFIJMPBENJ)
			{
				switch (mOIONDGMHPC.PAPJDGEPNMB)
				{
				case AnimatorControllerParameterType.Int:
					IEABPFDOJDH.SetInteger(mOIONDGMHPC.LOFOELMBDBM, mOIONDGMHPC.NHPMKJJBOKC);
					break;
				case AnimatorControllerParameterType.Float:
					IEABPFDOJDH.SetFloat(mOIONDGMHPC.LOFOELMBDBM, mOIONDGMHPC.LHBGIBIHCMN);
					break;
				case AnimatorControllerParameterType.Bool:
					IEABPFDOJDH.SetBool(mOIONDGMHPC.LOFOELMBDBM, mOIONDGMHPC.DGMBKJMDDKC);
					break;
				}
			}
		}
		if (!PMABMKNLBKM.gameObject.activeInHierarchy || EHKPJODLLHI == null)
		{
			return;
		}
		aOFIJMPBENJ = EHKPJODLLHI;
		foreach (MOIONDGMHPC mOIONDGMHPC2 in aOFIJMPBENJ)
		{
			switch (mOIONDGMHPC2.PAPJDGEPNMB)
			{
			case AnimatorControllerParameterType.Int:
				BOCDNMIACNP.SetInteger(mOIONDGMHPC2.LOFOELMBDBM, mOIONDGMHPC2.NHPMKJJBOKC);
				break;
			case AnimatorControllerParameterType.Float:
				BOCDNMIACNP.SetFloat(mOIONDGMHPC2.LOFOELMBDBM, mOIONDGMHPC2.LHBGIBIHCMN);
				break;
			case AnimatorControllerParameterType.Bool:
				BOCDNMIACNP.SetBool(mOIONDGMHPC2.LOFOELMBDBM, mOIONDGMHPC2.DGMBKJMDDKC);
				break;
			}
		}
	}

	public NNPGFBIDBDK(IMACBEIAMOK BBGNIHAKEJI, Transform KMJIHGABOMM)
	{
		BBKFNEADOHE = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.NKGFNBPBCGI<FFLOGEICGNF>();
		AJFFIPEEMKH = BBGNIHAKEJI.HFFOFCMHGFD;
		LuaBindingNew component = KMJIHGABOMM.GetComponent<LuaBindingNew>();
		FFIMNKMDFIK = component.GMBACJEEACH<Transform>("mTransBossNameplate");
		string text = "BossNameplate";
		string lJOKKHADJFE = "Assets/_UI/Combat/" + text + ".prefab";
		ADEEMNGBBNB = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE, FFIMNKMDFIK);
		LuaBindingNew component2 = ADEEMNGBBNB.GetComponent<LuaBindingNew>();
		MMDCKMMJKFC = component2.GMBACJEEACH<SmoothMask>("mBossHPImage");
		OKCKNKBGLAO = component2.GMBACJEEACH<SmoothMask>("mBossHpReduceImage");
		NILENJMDHPB = component2.GMBACJEEACH<Image>("mBossHpReduceImg");
		NBMEKEHFBDM = component2.GMBACJEEACH<SmoothMask>("mBossReduceLightImg");
		HEAJIGEPPKA = component2.GMBACJEEACH<Image>("mBossHPBgImage");
		CEMKOEOIHIA = component2.GMBACJEEACH<Image>("mBossHPLightColorImg");
		DDIGCALFPJN = component2.GMBACJEEACH<Image>("mBossHPColorImg");
		AJNNCCECPEA = component2.GMBACJEEACH<Transform>("mBossBuffRoot");
		KMMDMKMAJPD = component2.GMBACJEEACH<Text>("mBossNameText");
		MEKJPFNEOMO = component2.GMBACJEEACH<Transform>("mTransShieldRoot");
		IDIFAJFMEHE = component2.GMBACJEEACH<Image>("mSmShield");
		BBNHMDCONKH = component2.GMBACJEEACH<Image>("mSmShieldReduce");
		KLCKAEDNONG = component2.GMBACJEEACH<Image>("mSmShieldLightReduce");
		MGBLDKAINJN = component2.GMBACJEEACH<RawImage>("mGrpImgHPBar");
		MGBLDKAINJN.gameObject.SetActive(value: true);
		DKOPCALFEEK = component2.GMBACJEEACH<RawImage>("mGrpImgShieldBar");
		CHHCNGMBACM = component2.GMBACJEEACH<Transform>("mTransSuppressRoot");
		CHHCNGMBACM.gameObject.SetActive(value: false);
		MNMIEFPCELF = component2.GMBACJEEACH<SmoothMask>("mSmSuppress");
		HBOKNMJCHKH = component2.GMBACJEEACH<SmoothMask>("mSmSuppressReduce");
		BNHKNMGGPJK = component2.GMBACJEEACH<Image>("mSmSuppressReduceImg");
		CGNEGDDPIJO = component2.GMBACJEEACH<SmoothMask>("mSmSuppressLightReduce");
		OMBIHHEDKHO = component2.GMBACJEEACH<Image>("mSmSuppressBg");
		HIDBPBLJEPI = component2.GMBACJEEACH<Transform>("mTransNewSuppressNow");
		JDCANGFAEGE = component2.GMBACJEEACH<Image>("mImgNewSuppressNow");
		JAPICDNGMCA = component2.GMBACJEEACH<Text>("mTxtNewSuppressNow");
		HGFOLCIOIDM = component2.GMBACJEEACH<Transform>("mTransNewSuppressAfter");
		CAKLODFDEPK = component2.GMBACJEEACH<Image>("mImgNewSuppressAfter");
		IONKHIDBHEG = component2.GMBACJEEACH<Text>("mTxtNewSuppressAfter");
		PJHIGFHJHLN = component2.GMBACJEEACH<Animator>("mAnimatorNewSuppress");
		PJHIGFHJHLN.keepAnimatorControllerStateOnDisable = true;
		IODMPPLAAGM = component2.GMBACJEEACH<Transform>("mImgCoverNewSuppressNow");
		IODMPPLAAGM.gameObject.SetActive(value: false);
		LPAKPALBONF = component2.GMBACJEEACH<Transform>("mImgCoverNewSuppressAfter");
		LPAKPALBONF.gameObject.SetActive(value: false);
		FAODLEPDHAJ = component2.GMBACJEEACH<Animation>("mAnimationNewSuppressNow");
		HLIBPOGPHKL = component2.GMBACJEEACH<Transform>("mTransElementTips");
		GFMDEFDOHBB = component2.GMBACJEEACH<Transform>("mPreSkillRoot");
		GFMDEFDOHBB.gameObject.SetActive(value: false);
		LBEEICEGLLH = component2.GMBACJEEACH<Transform>("mPreSkillContent");
		FFELFAFJNKL = component2.GMBACJEEACH<Transform>("mTransLongSkillInfo");
		HMDBMNMCBKB = component2.GMBACJEEACH<Transform>("mBossNobunker");
		LLDBHFIMIFD = component2.GMBACJEEACH<Text>("mTxtSkillName");
		BOCIONEAPMD = component2.GMBACJEEACH<Text>("mTxtSkillDes");
		AKGOAEIPOCB = component2.GMBACJEEACH<Transform>("mTransTipsSuppress");
		AKGOAEIPOCB.gameObject.SetActive(value: true);
		LENKILHKBPH = component2.GMBACJEEACH<Transform>("mTransChangeSuppressNum");
		LENKILHKBPH.gameObject.SetActive(value: true);
		GILHFPFINBC = component2.GMBACJEEACH<Transform>("mChangeSuppressRoot");
		GILHFPFINBC.gameObject.SetActive(value: false);
		CCEKDJPOIMD = component2.GMBACJEEACH<Transform>("mMaximumsRoot");
		OPKKIGMDEOA = component2.GMBACJEEACH<Transform>("mTransMaximumsHp");
		IEABPFDOJDH = component2.GMBACJEEACH<Animator>("mAniMaximumsHp");
		PMABMKNLBKM = component2.GMBACJEEACH<Transform>("mTransMaximumsSuppress");
		BOCDNMIACNP = component2.GMBACJEEACH<Animator>("mAniMaximumsSuppress");
		FBEKMLKJNCF = component2.GMBACJEEACH<Transform>("mTransTips");
		BNLOEAAOENG = component2.GMBACJEEACH<Transform>("mTransTipSkill");
		FDBFFIHOHEB = component2.GMBACJEEACH<Transform>("mTransTipBuff");
		LCLNDMMMPOA = component2.GMBACJEEACH<Text>("mTextSuppresNow");
		KPHHPPHILNE = LCLNDMMMPOA.GetComponent<TweenNumber>();
		KPHHPPHILNE.duration = 1f;
		KDOKAFBJJBK = component2.GMBACJEEACH<Text>("mTextSuppresAfter");
		CCOBLLNHGDF = component2.GMBACJEEACH<Animator>("mSupressAnimator");
		CCOBLLNHGDF.keepAnimatorControllerStateOnDisable = true;
		AJJBBLCOEAD = component2.GMBACJEEACH<Transform>("mTransElementCon");
		ECKJNAECJKK = component2.GMBACJEEACH<Transform>("mTransBossExchangeCon");
		CDDNABJGHDD = component2.GMBACJEEACH<Transform>("mTransBossOne");
		PNIHFHOEPMO = component2.GMBACJEEACH<Transform>("mTransBossTwo");
		DEALMAJHAEE = component2.GMBACJEEACH<GFButton>("mTransBossExchangeBtn");
		DOJBBCGOLCL = component2.GMBACJEEACH<Animator>("mTransBossExchangeAnimator");
		IDDCKNKJGDE = component2.GMBACJEEACH<Image>("mTransBossOneImg");
		MPCAGAKMBNE = component2.GMBACJEEACH<Image>("mTransBossTwoImg");
		GDCEIPFOHOA = component2.GMBACJEEACH<Transform>("mTransBossExchangeTips");
		IEABPFDOJDH.keepAnimatorControllerStateOnDisable = true;
		BOCDNMIACNP.keepAnimatorControllerStateOnDisable = true;
		OPKKIGMDEOA.gameObject.SetActive(value: false);
		PMABMKNLBKM.gameObject.SetActive(value: false);
		IEGIDPNGJOF();
		DEALMAJHAEE.onClick.AddListener(IDKDDBACHLG);
		FOKIGNCHAFL = BJELBPNBMGF.HFDJAMHIMAA<Animator>(ADEEMNGBBNB.transform);
		MHCKECCEIAH.KHEEFADOJEE(AJFFIPEEMKH.IIHMKDNGOAA.GetComponent<RectTransform>(), FFELFAFJNKL.GetComponent<RectTransform>(), () =>
		{
			foreach (OBOJOAICGAP item in DNOMAGANFOF)
			{
				item.GHFBIPNAGJM(LIGNLLAANKI: true);
				item.NKKEJDKGIKJ(LIGNLLAANKI: false);
			}
			foreach (LCLBKGJCLGN item2 in EDHPGNFKCIJ)
			{
				item2.GHFBIPNAGJM(LIGNLLAANKI: true);
				item2.NKKEJDKGIKJ(LIGNLLAANKI: false);
			}
			FFELFAFJNKL.gameObject.SetActive(value: false);
		});
	}

	private void LGJGFEAKLGJ(Material OLMDOLGNCOL, float IMBDBDFDNLH)
	{
		HNGCFMPDNJF(OLMDOLGNCOL, JCDJGMKHCPD.MHHFJCNEPAK, IMBDBDFDNLH);
	}

	public bool KBHNNINKJLI()
	{
		if (DOIAAKIFOEE.BMMABFOLLPO == 0)
		{
			return false;
		}
		if (DOIAAKIFOEE.BMMABFOLLPO == 2)
		{
			return true;
		}
		if (DOIAAKIFOEE.BMMABFOLLPO == 1)
		{
			if (CBIJMMCFJHF != null)
			{
				return CBIJMMCFJHF.HPMLIOLJFFH == StageSide.Player2;
			}
			return true;
		}
		return false;
	}

	private void DHKBCCOODDD(int IMBDBDFDNLH)
	{
		CCOBLLNHGDF?.SetInteger(HOMPKLONLJP, IMBDBDFDNLH);
	}

	private void DAEMENFMJJM()
	{
		NKGKLNBDFMN();
		MDPHNIIDJPP(CBIJMMCFJHF);
		AMGDDDNCKCA(CBIJMMCFJHF);
	}

	public void HFNCDIGHPIA()
	{
		if (CBIJMMCFJHF != null)
		{
			BHJOLAGLIDM();
			AILKJFOPDOI(CBIJMMCFJHF.BDILEKECPDO, CBIJMMCFJHF.IHJPDFHFHHD);
			HBOKNMJCHKH.gameObject.SetActive(value: false);
			CGNEGDDPIJO.gameObject.SetActive(value: false);
			OEBACFCGMDK();
			AKAOCLMNGLG();
		}
	}

	public void NOMOOBLGMEJ(int HBHBKILAEMF, int LAGAOCGCMLE, int GMMEHLDKOPF)
	{
		if ((HBHBKILAEMF > 0 || GMMEHLDKOPF > 0) && GMMEHLDKOPF != 0)
		{
			JAPICDNGMCA.text = HBHBKILAEMF.ToString();
			int pCCDFGIPOCB = HBHBKILAEMF + GMMEHLDKOPF;
			int num = EEJFDONKMDF(pCCDFGIPOCB, CBIJMMCFJHF.IHJPDFHFHHD);
			BPDNOJHOPEH();
			if (HBHBKILAEMF + GMMEHLDKOPF <= 0)
			{
				PJHIGFHJHLN.SetInteger(FODBFLEDPEK, AEOPDOOALEC);
			}
			else
			{
				PJHIGFHJHLN.SetInteger(NLPDDLAEGBB, AEOPDOOALEC);
			}
			if (num == NKCDIMKGABE)
			{
				CAKLODFDEPK.sprite = APCFNMEIDEM.LJKFCBPIPDA("Icon_Steady_2");
				PJHIGFHJHLN.SetInteger(MGHFKAPEJMP, PKHEBIPDCMA);
			}
			else if (num == HDEPGHKBJOL)
			{
				CAKLODFDEPK.sprite = APCFNMEIDEM.LJKFCBPIPDA("Icon_Steady_1");
				PJHIGFHJHLN.SetInteger(MGHFKAPEJMP, KOIACEOLCID);
			}
			else if (num == AKBAIJLHFFK)
			{
				CAKLODFDEPK.sprite = APCFNMEIDEM.LJKFCBPIPDA("Icon_Steady_0");
				PJHIGFHJHLN.SetInteger(MGHFKAPEJMP, ALAOKFEOMEN);
			}
			IONKHIDBHEG.text = pCCDFGIPOCB.ToString();
		}
	}

	private void PFIAOLDJLAP(int LCHFINGILBK = 0)
	{
		MEKJPFNEOMO.gameObject.SetActive(LCHFINGILBK > 0);
		int num = ELGKMKMIMJE();
		IDIFAJFMEHE.fillAmount = (float)LCHFINGILBK / (float)num;
		BBNHMDCONKH.gameObject.SetActive(value: false);
		BBNHMDCONKH.fillAmount = 0f;
		KLCKAEDNONG.gameObject.SetActive(value: false);
		KLCKAEDNONG.fillAmount = 0f;
	}

	private void IDKDDBACHLG()
	{
		if (BMFMMLALHPF != null)
		{
			BCKLOJOFMNJ();
		}
	}

	private void PBACLDHDJEP(DNJBEJGCEKM IHIJNGMLPPK)
	{
		Tuple<uint, int> tuple = (Tuple<uint, int>)IHIJNGMLPPK.PGLIFEADPLM;
		if ((bool)IHIJNGMLPPK.NGKDJOAJPGD)
		{
			HOOKCBGHHLC dataById = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(tuple.Item1);
			if (dataById == null)
			{
				return;
			}
			FFELFAFJNKL.gameObject.SetActive(value: true);
			LLDBHFIMIFD.gameObject.SetActive(value: false);
			BOCIONEAPMD.text = HOMJKCMHFCE.OEFJKLGKDEC(80225);
			foreach (OBOJOAICGAP item in DNOMAGANFOF)
			{
				item.NKKEJDKGIKJ(LIGNLLAANKI: false);
			}
			{
				foreach (LCLBKGJCLGN item2 in EDHPGNFKCIJ)
				{
					item2.NKKEJDKGIKJ(item2.JAJDCPHMGPC.IHCHOJFOAAJ == dataById.BJHIGAPDGBP && item2.LEBLNKIAIOG == tuple.Item2);
				}
				return;
			}
		}
		foreach (OBOJOAICGAP item3 in DNOMAGANFOF)
		{
			item3.NKKEJDKGIKJ(LIGNLLAANKI: false);
		}
		foreach (LCLBKGJCLGN item4 in EDHPGNFKCIJ)
		{
			item4.NKKEJDKGIKJ(LIGNLLAANKI: false);
		}
		FFELFAFJNKL.gameObject.SetActive(value: false);
	}

	private void LNEOPJCJJOD(DNJBEJGCEKM IHIJNGMLPPK)
	{
		long num = (long)IHIJNGMLPPK.PGLIFEADPLM;
		HOOKCBGHHLC hOOKCBGHHLC = (HOOKCBGHHLC)IHIJNGMLPPK.NGKDJOAJPGD;
		if (num == CBIJMMCFJHF.GPNEDNDNELJ && !CBIJMMCFJHF.LADOMFNPHAO && hOOKCBGHHLC.AEGDNCGFHCD)
		{
			BNLOEAAOENG.gameObject.SetActive(value: true);
			uint eICKOKPLAJM = ((CBIJMMCFJHF.GOOJKACKHMK != null) ? CBIJMMCFJHF.GOOJKACKHMK.HOHEFNPLCLH : 0u);
			Singleton<ADBOKEOJBJO>.Instance.AJEODGCDBDF(BNLOEAAOENG, (int)num, hOOKCBGHHLC, KHGFLENCFJF: false, eICKOKPLAJM);
			IPNLKMMODFF(2);
		}
	}

	private void GCMJIICMOOP(Material OLMDOLGNCOL, FOJGNLDHLAA NCKJEFLCKJB)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAE*/;
	}

	private void BCKLOJOFMNJ()
	{
		DOJBBCGOLCL.ResetTrigger("Exchange");
		DOJBBCGOLCL.SetTrigger("Exchange");
		HCMEGELGGDA bMFMMLALHPF = BMFMMLALHPF;
		BMFMMLALHPF = CBIJMMCFJHF;
		CBIJMMCFJHF = bMFMMLALHPF;
		DEEDBHIBMCM();
		CPGKOJDKDGJ();
	}

	private void AMLNMHGGPGJ(DNJBEJGCEKM IHIJNGMLPPK)
	{
		long num = (long)IHIJNGMLPPK.PGLIFEADPLM;
		if (IHIJNGMLPPK.NGKDJOAJPGD is FPJOLKOMCBK { KGHCBLOMOJM: var aMOLJFDNBBA } && num == CBIJMMCFJHF.GPNEDNDNELJ && !CBIJMMCFJHF.LADOMFNPHAO && aMOLJFDNBBA.BKFCBAEFEAI != 0)
		{
			FDBFFIHOHEB.gameObject.SetActive(value: true);
			Singleton<ADBOKEOJBJO>.Instance.AJEODGCDBDF(FDBFFIHOHEB, (int)num, aMOLJFDNBBA, KHGFLENCFJF: false);
			IPNLKMMODFF(3);
		}
	}

	public void BKDJKDFBCPO()
	{
		bool flag = true;
		List<HCMEGELGGDA> list = global::CBJBMMNFNCJ<List<HCMEGELGGDA>>.BPNNBLKPKGL();
		if (Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is OFFJEHPJNCP)
		{
			if (Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is OFFJEHPJNCP && Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is NPJHBDMNFLC nPJHBDMNFLC && nPJHBDMNFLC.OCCCBMACGKD.DEDJKCHOPBB)
			{
				List<GEDOJPFMCMG> list2 = global::CBJBMMNFNCJ<List<GEDOJPFMCMG>>.BPNNBLKPKGL();
				Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.BNAPEFONOMC(Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB, list2);
				foreach (GEDOJPFMCMG item in list2)
				{
					if (item is MJDGGFCLNLM mJDGGFCLNLM && mJDGGFCLNLM.LCJGEJKPIFD.LLHOLOLDGHL == 3 && !mJDGGFCLNLM.LADOMFNPHAO)
					{
						list.Add(mJDGGFCLNLM);
						flag = false;
					}
				}
				global::CBJBMMNFNCJ<List<GEDOJPFMCMG>>.ReleaseGlobal(list2);
			}
		}
		else if (Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is IIOGOAAHIJH && Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is IIOGOAAHIJH && Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is PEDGCHGFPEJ)
		{
			List<GEDOJPFMCMG> list3 = global::CBJBMMNFNCJ<List<GEDOJPFMCMG>>.BPNNBLKPKGL();
			Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.BNAPEFONOMC(Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB, list3);
			foreach (HCMEGELGGDA item2 in list3)
			{
				if (item2 is MJDGGFCLNLM mJDGGFCLNLM2 && mJDGGFCLNLM2.LCJGEJKPIFD.LLHOLOLDGHL == 3 && !mJDGGFCLNLM2.LADOMFNPHAO)
				{
					list.Add(mJDGGFCLNLM2);
					flag = false;
				}
			}
			global::CBJBMMNFNCJ<List<GEDOJPFMCMG>>.ReleaseGlobal(list3);
		}
		if (flag && CBIJMMCFJHF != null && list.Count == 0)
		{
			BCFPBHNMAOC();
		}
		if (list.Count == 1)
		{
			CBIJMMCFJHF = list.get_Item(0);
			BMFMMLALHPF = null;
			DEEDBHIBMCM();
			HCJEOIFODKL();
		}
		else if (list.Count == 2)
		{
			CBIJMMCFJHF = list.get_Item(0);
			BMFMMLALHPF = list.get_Item(1);
			DEEDBHIBMCM();
			CPGKOJDKDGJ();
		}
		else
		{
			BCFPBHNMAOC();
		}
		if (CBIJMMCFJHF != null)
		{
			AJOBMOOPKJC = BBKFNEADOHE.FAALJHLMFBP(CBIJMMCFJHF.HPMLIOLJFFH).PNMJLDNDKMG;
			MLJMEPCODME = true;
			AKPAGPLMFJM();
		}
		global::CBJBMMNFNCJ<List<HCMEGELGGDA>>.ReleaseGlobal(list);
	}

	private void IJCKIEAGGPB()
	{
		KIGIFPPMDJM kIGIFPPMDJM = (CBIJMMCFJHF as MJDGGFCLNLM)?.LCJGEJKPIFD;
		if (kIGIFPPMDJM != null)
		{
			IDDCKNKJGDE.sprite = APCFNMEIDEM.HNDNEMKGFFC(kIGIFPPMDJM.NBAJHIOHHID, kIGIFPPMDJM.OMBMBNHHFID());
		}
		KIGIFPPMDJM kIGIFPPMDJM2 = (BMFMMLALHPF as MJDGGFCLNLM)?.LCJGEJKPIFD;
		if (kIGIFPPMDJM2 != null)
		{
			MPCAGAKMBNE.sprite = APCFNMEIDEM.HNDNEMKGFFC(kIGIFPPMDJM2.NBAJHIOHHID, kIGIFPPMDJM2.OMBMBNHHFID());
		}
	}

	private float LADJCICKOEG(Material OLMDOLGNCOL, int LCHEENAAGGA)
	{
		return JCDJGMKHCPD.BHPDELIDIOP(OLMDOLGNCOL, LCHEENAAGGA);
	}

	public void BCFPBHNMAOC()
	{
		CBIJMMCFJHF = null;
		FFIMNKMDFIK.gameObject.SetActive(value: false);
		for (int num = CDGLPKDGFAL.Count - 1; num >= 0; num--)
		{
			if (CDGLPKDGFAL.get_Item(num) != null)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(CDGLPKDGFAL.get_Item(num));
			}
		}
	}

	private void HDPEBBGLGAE(Image OLMDOLGNCOL, Image DNEGOHNBBAO, float ININKAHFCEO)
	{
		KNLJBMCIGLB CS_0024_003C_003E8__locals20 = new KNLJBMCIGLB();
		CS_0024_003C_003E8__locals20.reduceBar = DNEGOHNBBAO;
		CS_0024_003C_003E8__locals20.finalValue = ININKAHFCEO;
		CS_0024_003C_003E8__locals20._003C_003E4__this = this;
		CS_0024_003C_003E8__locals20.bar = OLMDOLGNCOL;
		float duration = Mathf.Abs(CS_0024_003C_003E8__locals20.finalValue - CS_0024_003C_003E8__locals20.reduceBar.fillAmount) * 1.25f;
		CS_0024_003C_003E8__locals20.bar.fillAmount = CS_0024_003C_003E8__locals20.finalValue;
		CS_0024_003C_003E8__locals20.reduceBar.gameObject.SetActive(value: true);
		KMKOKFMJHAB = DOTween.To(() => CS_0024_003C_003E8__locals20.reduceBar.fillAmount, (float x) =>
		{
			CS_0024_003C_003E8__locals20.reduceBar.fillAmount = x;
		}, CS_0024_003C_003E8__locals20.finalValue, duration).SetEase(Ease.InQuart);
		KMKOKFMJHAB.Play();
		KMKOKFMJHAB.OnComplete(() =>
		{
			if (CS_0024_003C_003E8__locals20.finalValue == 0f)
			{
				CS_0024_003C_003E8__locals20._003C_003E4__this.MEKJPFNEOMO.gameObject.SetActive(value: false);
			}
			CS_0024_003C_003E8__locals20.reduceBar.gameObject.SetActive(value: false);
			if (CS_0024_003C_003E8__locals20._003C_003E4__this.HGMJFEPGBOB.Count > 0)
			{
				float iNINKAHFCEO = CS_0024_003C_003E8__locals20._003C_003E4__this.HGMJFEPGBOB.Dequeue();
				CS_0024_003C_003E8__locals20._003C_003E4__this.HDPEBBGLGAE(CS_0024_003C_003E8__locals20.bar, CS_0024_003C_003E8__locals20.reduceBar, iNINKAHFCEO);
			}
		});
	}

	public void NKGKLNBDFMN()
	{
		for (int i = 0; i < CDGLPKDGFAL.Count; i++)
		{
			CDGLPKDGFAL.get_Item(i).SetActive(value: false);
		}
		List<FPJOLKOMCBK> list = global::CBJBMMNFNCJ<List<FPJOLKOMCBK>>.BPNNBLKPKGL();
		foreach (FPJOLKOMCBK item in CBIJMMCFJHF.DIKIAIPKKEG)
		{
			if (item != null && !item.LADOMFNPHAO && item.KGHCBLOMOJM.KKPPGNAGBME)
			{
				list.Add(item);
			}
		}
		list.Sort(CEAKIMAFMCE);
		for (int j = 0; j < list.Count; j++)
		{
			if (CDGLPKDGFAL.Count == j)
			{
				GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.EDLCGCOJHEO("Combat/ComBatBtnSkillBuffItemV2.prefab");
				gameObject.GetComponent<Button>().enabled = false;
				gameObject.transform.SetParent(AJNNCCECPEA, worldPositionStays: false);
				gameObject.transform.localScale = Vector3.one;
				CDGLPKDGFAL.Add(gameObject);
			}
			GameObject gameObject2 = CDGLPKDGFAL.get_Item(j);
			gameObject2.SetActive(value: true);
			LuaBindingNew component = gameObject2.GetComponent<LuaBindingNew>();
			Image image = component.GMBACJEEACH<Image>("mImgIcon");
			Text text = component.GMBACJEEACH<Text>("mTransText");
			int num = list.get_Item(j).NGPABPFGPOL;
			if (num == -1 || num == 1)
			{
				text.text = "";
			}
			else
			{
				text.text = num.ToString();
			}
			image.sprite = APCFNMEIDEM.EDNEPIAHFOO(list.get_Item(j).KGHCBLOMOJM.LOKLNIFDLHI);
		}
		global::CBJBMMNFNCJ<List<FPJOLKOMCBK>>.ReleaseGlobal(list);
	}

	public void KGOPGBGLAAM(int KDOEMGEJCFP, FEAOJHGABFL IOJPEFJHEJM)
	{
		int num = ELGKMKMIMJE();
		float iNINKAHFCEO = (float)KDOEMGEJCFP * 1f / (float)num;
		HPGLJLNDOGC(IFJKBLPNOPK, iNINKAHFCEO);
	}

	private void AILKJFOPDOI(int PCCDFGIPOCB, int BLHIFNLLDDI)
	{
		BPDNOJHOPEH();
	}

	private void AMGDDDNCKCA(FEAOJHGABFL EFKLPICPEEE)
	{
		if (CBIJMMCFJHF != null && AFENFIECNCO != CBIJMMCFJHF.IHJPDFHFHHD)
		{
			CCEKDJPOIMD.gameObject.SetActive(value: true);
			float fillAmount = (float)EFKLPICPEEE.MDOEPDEILIN.JOKJKBCBJAG(DevelopProperty.WillValue, false) / (float)EFKLPICPEEE.MDOEPDEILIN.JOKJKBCBJAG(DevelopProperty.MaxWillValue, false);
			int num = CBIJMMCFJHF.MDOEPDEILIN.JOKJKBCBJAG(DevelopProperty.MaxWillValue, true);
			if (num < EFKLPICPEEE.MDOEPDEILIN.JOKJKBCBJAG(DevelopProperty.MaxWillValue, false))
			{
				MNMIEFPCELF.FillAmount = fillAmount;
				OMBIHHEDKHO.fillAmount = 1f;
			}
			else if (num >= EFKLPICPEEE.MDOEPDEILIN.JOKJKBCBJAG(DevelopProperty.MaxWillValue, false))
			{
				MNMIEFPCELF.FillAmount = (float)EFKLPICPEEE.MDOEPDEILIN.JOKJKBCBJAG(DevelopProperty.WillValue, false) / (float)num;
				OMBIHHEDKHO.fillAmount = (float)EFKLPICPEEE.MDOEPDEILIN.JOKJKBCBJAG(DevelopProperty.WillValue, false) / (float)num;
			}
			AFENFIECNCO = CBIJMMCFJHF.IHJPDFHFHHD;
			PMABMKNLBKM.gameObject.SetActive(num != EFKLPICPEEE.MDOEPDEILIN.JOKJKBCBJAG(DevelopProperty.MaxWillValue, false));
			if (num < EFKLPICPEEE.MDOEPDEILIN.JOKJKBCBJAG(DevelopProperty.MaxWillValue, false))
			{
				BOCDNMIACNP.SetBool("LockState", value: false);
				BOCDNMIACNP.SetInteger("State", 1);
			}
			else if (num > EFKLPICPEEE.MDOEPDEILIN.JOKJKBCBJAG(DevelopProperty.MaxWillValue, false))
			{
				BOCDNMIACNP.SetBool("LockState", value: true);
				BOCDNMIACNP.SetInteger("State", 0);
			}
			EHKPJODLLHI = new MOIONDGMHPC[2];
			MOIONDGMHPC mOIONDGMHPC = new MOIONDGMHPC();
			mOIONDGMHPC.LOFOELMBDBM = "LockState";
			mOIONDGMHPC.PAPJDGEPNMB = AnimatorControllerParameterType.Bool;
			if (num < EFKLPICPEEE.MDOEPDEILIN.JOKJKBCBJAG(DevelopProperty.MaxWillValue, false))
			{
				mOIONDGMHPC.DGMBKJMDDKC = false;
			}
			else if (num > EFKLPICPEEE.MDOEPDEILIN.JOKJKBCBJAG(DevelopProperty.MaxWillValue, false))
			{
				mOIONDGMHPC.DGMBKJMDDKC = true;
			}
			EHKPJODLLHI[0] = mOIONDGMHPC;
			MOIONDGMHPC mOIONDGMHPC2 = new MOIONDGMHPC();
			mOIONDGMHPC2.LOFOELMBDBM = "State";
			mOIONDGMHPC2.PAPJDGEPNMB = AnimatorControllerParameterType.Int;
			if (num < EFKLPICPEEE.MDOEPDEILIN.JOKJKBCBJAG(DevelopProperty.MaxWillValue, false))
			{
				mOIONDGMHPC2.NHPMKJJBOKC = 1;
			}
			else if (num > EFKLPICPEEE.MDOEPDEILIN.JOKJKBCBJAG(DevelopProperty.MaxWillValue, false))
			{
				mOIONDGMHPC2.NHPMKJJBOKC = 0;
			}
			EHKPJODLLHI[1] = mOIONDGMHPC2;
		}
	}

	private void LKBLNBOGICP(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (CBIJMMCFJHF != null && (StageSide)IHIJNGMLPPK.PGLIFEADPLM == Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB)
		{
			AJOBMOOPKJC++;
			HOOPAPCGPKH = false;
			HCENADJNAOF = null;
			MLJMEPCODME = true;
			AKPAGPLMFJM();
		}
	}

	public void OENJGOMDGGL(StageSide FHPKDNAEBCJ)
	{
		string text = JCDJGMKHCPD.AKKLJJFFNLF(FHPKDNAEBCJ);
		ColorUtility.TryParseHtmlString("#" + text, out var color);
		JCDJGMKHCPD.OKBGKKEHCIA(IFJKBLPNOPK, JCDJGMKHCPD.FOKGLPDHEIB, color);
		string text2 = JCDJGMKHCPD.BPKBLOAJHHJ(FHPKDNAEBCJ);
		ColorUtility.TryParseHtmlString("#" + text2, out var color2);
		JCDJGMKHCPD.OKBGKKEHCIA(IFJKBLPNOPK, JCDJGMKHCPD.HJPJBCDOLFJ, color2);
		string text3 = JCDJGMKHCPD.EFFLKINKJME(FHPKDNAEBCJ);
		ColorUtility.TryParseHtmlString("#" + text3, out var color3);
		JCDJGMKHCPD.OKBGKKEHCIA(IFJKBLPNOPK, JCDJGMKHCPD.JHCPAAEKPLL, color3);
	}

	private unsafe void PENBCHIKJOP(Image JJBFCCLIDKJ, Image EICBBNEAHOJ, float LDHPBAIGAGN, float MKEMAJFGGCH)
	{
		//IL_0060: Invalid comparison between Unknown and VT
		//IL_0003: Invalid comparison between Unknown and I4
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Invalid comparison between Unknown and I4
		//IL_005f->IL005f: Incompatible stack heights: 1 vs 0
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			if ((int)/*Error near IL_0005: Stack underflow*/ <= (int)checked((byte)/*Error near IL_0003: Stack underflow*/))
			{
				if (/*Error near IL_000a: Stack underflow*/ >= /*Error near IL_000a: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_000f: Stack underflow*/ != 0)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0014: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0016: Stack underflow*/ == /*Error near IL_0016: Stack underflow*/)
				{
					_ = 6 & -1;
					/*Error near IL_0019: Unknown opcode: 0xAA*/;
				}
				if ((int)/*Error near IL_0054: Stack underflow*/ != 0)
				{
					/*Error: Invalid branch target*/;
				}
				_003F val = /*Error near IL_0055: Stack underflow*/+ /*Error near IL_0055: Stack underflow*/;
				if (/*Error near IL_005a: Stack underflow*/ != val)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_005a: Metadata token must be either a methoddef, memberref or methodspec*/;
			}
			_ = /*Error near IL_003f: Stack underflow*/& /*Error near IL_003f: Stack underflow*/;
			/*Error near IL_003f: stloc 49 (out-of-bounds)*/;
			if (/*Error near IL_0043: Stack underflow*/ < /*Error near IL_0043: Stack underflow*/)
			{
				if (/*Error near IL_0045: Stack underflow*/ <= /*Error near IL_0045: Stack underflow*/)
				{
					if ((int)/*Error near IL_0048: Stack underflow*/ <= 5)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0048: Unknown opcode: 0xB2*/;
				}
				_ = 2;
				/*Error: End of method reached without returning.*/;
			}
			if (/*Error near IL_005e: Stack underflow*/ < /*Error near IL_005e: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = *(byte*)(nint)/*Error near IL_005f: Stack underflow*/;
		}
		Rect rect = default;
		if (Unsafe.As<_003F, UIntPtr>(ref /*Error near IL_0062: Stack underflow*/) >= Unsafe.As<Rect, UIntPtr>(ref rect))
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0062: Invalid branch target*/;
	}

	public void MJKMGPHLLMF(int PCCDFGIPOCB, int NDLMLAFKFII, bool GMFHBPGCDKC = false, int PFOFDJHFBLE = 0)
	{
		if (!CCIDCPIEBMN)
		{
			return;
		}
		BPDNOJHOPEH();
		if (PFOFDJHFBLE != 0)
		{
			int num = EEJFDONKMDF(PCCDFGIPOCB, CBIJMMCFJHF.IHJPDFHFHHD);
			if (num == NKCDIMKGABE)
			{
				JDCANGFAEGE.sprite = APCFNMEIDEM.LJKFCBPIPDA("Icon_Steady_2");
				PJHIGFHJHLN.SetInteger(KOIDNIONGEE, PKHEBIPDCMA);
			}
			else if (num == HDEPGHKBJOL)
			{
				JDCANGFAEGE.sprite = APCFNMEIDEM.LJKFCBPIPDA("Icon_Steady_1");
				PJHIGFHJHLN.SetInteger(KOIDNIONGEE, KOIACEOLCID);
			}
			else if (num == AKBAIJLHFFK)
			{
				JDCANGFAEGE.sprite = APCFNMEIDEM.LJKFCBPIPDA("Icon_Steady_0");
				PJHIGFHJHLN.SetInteger(KOIDNIONGEE, ALAOKFEOMEN);
			}
			JAPICDNGMCA.text = $"{PCCDFGIPOCB}";
		}
		if (PCCDFGIPOCB == 0)
		{
			PJHIGFHJHLN.SetBool(PODIBHMCHPN, value: true);
		}
	}

	private int GCCCOMFEONA(int KOALGAPPHMK, int FHIAAGBIFOL = 0)
	{
		if (FHIAAGBIFOL == 0)
		{
			FHIAAGBIFOL = CBIJMMCFJHF.MDOEPDEILIN.JOKJKBCBJAG(DevelopProperty.MaxHp, true);
		}
		return Mathf.Max(KOALGAPPHMK, FHIAAGBIFOL);
	}

	public void NGKJEMABOHC()
	{
		if (HLIBPOGPHKL != null)
		{
			HLIBPOGPHKL.gameObject.SetActive(value: true);
		}
	}

	private void MAOOBOEDIJF(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (CBIJMMCFJHF != null)
		{
			if (!(bool)IHIJNGMLPPK.NGKDJOAJPGD)
			{
				OAEPIMHCDLO(1, IMBDBDFDNLH: false);
			}
			else
			{
				OAEPIMHCDLO(1, MAMAPFHEDNP != null);
			}
		}
	}

	public void FPNPPHIPMGF(bool JLDANEKNAAH)
	{
		if (!JLDANEKNAAH || (CBIJMMCFJHF != null && !CBIJMMCFJHF.LADOMFNPHAO))
		{
			FFIMNKMDFIK.gameObject.SetActive(value: false);
			IKEJHHGJEMI(JLDANEKNAAH);
		}
	}

	private LCLBKGJCLGN GKDHFNEPMIB(int JFDBEBMJNEE)
	{
		LCLBKGJCLGN lCLBKGJCLGN = null;
		if (EDHPGNFKCIJ.Count > JFDBEBMJNEE)
		{
			lCLBKGJCLGN = EDHPGNFKCIJ.get_Item(JFDBEBMJNEE);
		}
		else
		{
			lCLBKGJCLGN = new LCLBKGJCLGN(LBEEICEGLLH);
			EDHPGNFKCIJ.Add(lCLBKGJCLGN);
		}
		return lCLBKGJCLGN;
	}

	private void EKLCHAELLFL(DNJBEJGCEKM IHIJNGMLPPK)
	{
		long mGCHOMNCHKJ = (long)IHIJNGMLPPK.PGLIFEADPLM;
		CENBINGNOFK(mGCHOMNCHKJ);
		BGLNFHMPBAA(IHIJNGMLPPK);
	}

	private void AAOCANJCEON()
	{
		CCOBLLNHGDF?.SetTrigger(POBDFNGAJCA);
	}

	private void NGBDIAILFMJ()
	{
		OOHHBOOEFGD.Clear();
		MPIJMJPPAIG.Clear();
		KIGIFPPMDJM dataById = LKPKEOCIFAI.BFMCMPGPCLP.GetDataById(CBIJMMCFJHF.MCGAGLHLLPG);
		int DKEAKCEHBDF = 0;
		int PHKIHNGFFMD = 0;
		DGAGCDIJHME.ONJMADNODMM fMJJCMPPEDI = new DGAGCDIJHME.ONJMADNODMM
		{
			CBLHHMLLKCE = CBIJMMCFJHF.CBLHHMLLKCE,
			DEGIHLKPONG = 0,
			MPNPDDJICHI = (int)dataById.IHCHOJFOAAJ
		};
		if (CBIJMMCFJHF is MJDGGFCLNLM mJDGGFCLNLM)
		{
			fMJJCMPPEDI.DEGIHLKPONG = mJDGGFCLNLM.DEGIHLKPONG;
		}
		DGAGCDIJHME.AOLHCJJKHBA(fMJJCMPPEDI, ref PHKIHNGFFMD, ref DKEAKCEHBDF, out var _);
		List<int> list = DGAGCDIJHME.EOKLMPJCMEM(DKEAKCEHBDF);
		List<int> list2 = FKMFKJHEBJL.IPPGDILDPGC(PHKIHNGFFMD);
		if (list2 != null && list2.Count > 0)
		{
			OFGOLGMIBEG oFGOLGMIBEG = default;
			foreach (int item in list2)
			{
				if (item != 0)
				{
					oFGOLGMIBEG.BJHIGAPDGBP = item;
					oFGOLGMIBEG.DLGPCKOHPFI = AMEELOFALDJ.Weapon;
					MPIJMJPPAIG.Add(oFGOLGMIBEG, PNJBKICKDLH.Orignal);
					OOHHBOOEFGD.Add(oFGOLGMIBEG);
				}
			}
		}
		if (list == null || list.Count <= 0)
		{
			return;
		}
		OFGOLGMIBEG oFGOLGMIBEG2 = default;
		foreach (int item2 in list)
		{
			oFGOLGMIBEG2.BJHIGAPDGBP = item2;
			oFGOLGMIBEG2.DLGPCKOHPFI = AMEELOFALDJ.Element;
			OOHHBOOEFGD.Add(oFGOLGMIBEG2);
			MPIJMJPPAIG.Add(oFGOLGMIBEG2, PNJBKICKDLH.Orignal);
		}
	}

	public void HPGLJLNDOGC(Material OLMDOLGNCOL, float ININKAHFCEO)
	{
		if (KPKPFICGJAI != null && KPKPFICGJAI.IsPlaying())
		{
			ODFNNBFFBBF = DPHOJAAHEJL(IFJKBLPNOPK, FOJGNLDHLAA.Result);
			KPKPFICGJAI.Kill();
		}
		else
		{
			ODFNNBFFBBF = 0f;
		}
		float num = DPHOJAAHEJL(IFJKBLPNOPK, FOJGNLDHLAA.Normal) - ININKAHFCEO;
		KKAOKOIPNEB(OLMDOLGNCOL, num + ODFNNBFFBBF, ININKAHFCEO, KPKPFICGJAI);
	}

	public void OIHDJAOJNAI(HCMEGELGGDA IOJPEFJHEJM)
	{
		if (CBIJMMCFJHF != null)
		{
			HCFOMJIBDNP(IOJPEFJHEJM);
		}
		else
		{
			LPGHBBNLIFA(IOJPEFJHEJM);
		}
	}

	private void NBEFJDCLNJB(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (!(IHIJNGMLPPK.PGLIFEADPLM is HCMEGELGGDA hCMEGELGGDA))
		{
			return;
		}
		if (BMFMMLALHPF != null)
		{
			if (hCMEGELGGDA.GPNEDNDNELJ == BMFMMLALHPF.GPNEDNDNELJ)
			{
				HCJEOIFODKL();
			}
			else if (hCMEGELGGDA.GPNEDNDNELJ == CBIJMMCFJHF.GPNEDNDNELJ)
			{
				CBIJMMCFJHF = BMFMMLALHPF;
				DEEDBHIBMCM();
			}
		}
		else if (CBIJMMCFJHF == hCMEGELGGDA)
		{
			BCFPBHNMAOC();
		}
	}

	private void LFFLEMFEEBM()
	{
		NGBDIAILFMJ();
		BIKPAJCMNIB();
	}

	private void IPFGBPGMHBH(DNJBEJGCEKM IHIJNGMLPPK)
	{
	}

	private void HCJEOIFODKL()
	{
		ECKJNAECJKK.gameObject.SetActive(value: false);
	}

	private void KNAHKIIDAJG(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if ((long)IHIJNGMLPPK.PGLIFEADPLM == CBIJMMCFJHF.GPNEDNDNELJ && !CBIJMMCFJHF.LADOMFNPHAO)
		{
			MMGKDANJJIE(GGOAIPJMOHC: true);
		}
	}

	private void MDPHNIIDJPP(FEAOJHGABFL EFKLPICPEEE)
	{
		if (EFKLPICPEEE != null && KMDHINMCGBO != EFKLPICPEEE.BOLNHJPCGLC)
		{
			int num = ELGKMKMIMJE();
			float num2 = (float)EFKLPICPEEE.BOLNHJPCGLC / (float)num;
			if (num < EFKLPICPEEE.BOLNHJPCGLC)
			{
				CAGNOKPFPAH(IFJKBLPNOPK, FOJGNLDHLAA.Limit, num2 - 1f);
			}
			else if (num >= EFKLPICPEEE.BOLNHJPCGLC)
			{
				CAGNOKPFPAH(IFJKBLPNOPK, FOJGNLDHLAA.Limit, (float)EFKLPICPEEE.BOLNHJPCGLC / (float)num - 1f);
			}
			KMDHINMCGBO = EFKLPICPEEE.BOLNHJPCGLC;
		}
	}

	public void AOICLNLPCCE(Material OLMDOLGNCOL, float ININKAHFCEO)
	{
		if (KMKOKFMJHAB != null && KMKOKFMJHAB.active && KMKOKFMJHAB.IsPlaying())
		{
			FJBGCMHLOGK = DPHOJAAHEJL(IFJKBLPNOPK, FOJGNLDHLAA.Result);
			KMKOKFMJHAB.Kill();
		}
		float num = DPHOJAAHEJL(FLAKABEIHBB, FOJGNLDHLAA.Normal) - ININKAHFCEO;
		KKAOKOIPNEB(OLMDOLGNCOL, num + FJBGCMHLOGK, ININKAHFCEO, KMKOKFMJHAB);
	}
}
