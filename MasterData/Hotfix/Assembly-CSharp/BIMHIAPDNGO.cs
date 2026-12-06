using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using AVG3D.Common;
using AVG3DSystem;
using Cinemachine;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using Lobby.World;
using Lobby.World.Model;
using LogEngine;
using RootMotion.FinalIK;
using UI._3DModel.FacilityBarrack;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

public class BIMHIAPDNGO
{
	public class MAJPIPOEAFN
	{
		public uint HAGMJNENMFP;

		public MAJPIPOEAFN()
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

	public class ALGGFIHAGHD
	{
		public ALGGFIHAGHD()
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

	public class GMIDAFLJADB
	{
		public string CJHHMFPOHGD = "";

		public string HLBNBCBLKFE = "";

		public GameObject AJLAGJBGCPA;

		public bool NIEPBAHFJHB = true;

		public GMIDAFLJADB(string DLKNFFECCEJ, string DKOHAFHHDJG, bool EBJEDACDLJL)
		{
			CJHHMFPOHGD = DLKNFFECCEJ;
			HLBNBCBLKFE = DKOHAFHHDJG;
			NIEPBAHFJHB = EBJEDACDLJL;
		}

		public GMIDAFLJADB(string DLKNFFECCEJ, GameObject LPNKNLMBKKF, bool EBJEDACDLJL)
		{
			CJHHMFPOHGD = DLKNFFECCEJ;
			AJLAGJBGCPA = LPNKNLMBKKF;
			NIEPBAHFJHB = EBJEDACDLJL;
		}
	}

	public class NKPEAEEOLKI
	{
		public uint GLMHFKJLMDP;

		public uint GLMELCHINHI;

		public GPDCPOHFKPD EAMMGDANNBK;

		public bool JICDDPLNENP;

		public bool LNMPALMMDAP;

		public bool IICBFEDAKPH;

		public NKPEAEEOLKI(uint GLMHFKJLMDP, uint GLMELCHINHI, bool JICDDPLNENP = false, bool IICBFEDAKPH = false)
		{
			this.GLMHFKJLMDP = GLMHFKJLMDP;
			this.GLMELCHINHI = GLMELCHINHI;
			this.JICDDPLNENP = JICDDPLNENP;
			LNMPALMMDAP = OKPKMGEMDLE(GLMHFKJLMDP);
			this.IICBFEDAKPH = IICBFEDAKPH;
		}

		public NKPEAEEOLKI(uint GLMHFKJLMDP, GPDCPOHFKPD EAMMGDANNBK)
		{
			this.GLMHFKJLMDP = GLMHFKJLMDP;
			this.EAMMGDANNBK = EAMMGDANNBK;
			LNMPALMMDAP = OKPKMGEMDLE(GLMHFKJLMDP);
		}
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct EPGMMHNKFOJ
	{
	}

	public class CGOOJLLCNAG
	{
		public string JCKKEMPFJOB = "";

		public Action AEJPFHPMAHG;

		public Sprite CMDEJGAGEPA;

		public uint DGHHDPMHDAG;

		public string LFMNMMKHFOL = "";

		public bool LNHBGBEAHIP;

		public bool BAPDIFPPHLH = true;

		public void LDIGECBNBIM()
		{
			if (AEJPFHPMAHG != null)
			{
				AEJPFHPMAHG();
			}
		}

		public CGOOJLLCNAG(string GKLHMFMBJBG, Action HEDDKEGPEPF, Sprite IFECOKPIPNB = null, uint GHODHJDJGFC = uint.MaxValue, string MJIDMAAHGLO = "", bool JGOFOKFGDKI = false, bool FFLNAHPLBCJ = true)
		{
			JCKKEMPFJOB = GKLHMFMBJBG;
			AEJPFHPMAHG = HEDDKEGPEPF;
			CMDEJGAGEPA = IFECOKPIPNB;
			DGHHDPMHDAG = GHODHJDJGFC;
			LFMNMMKHFOL = MJIDMAAHGLO;
			LNHBGBEAHIP = JGOFOKFGDKI;
			BAPDIFPPHLH = FFLNAHPLBCJ;
		}
	}

	public class PHBOCIGOKEC
	{
		private Transform DBJOIDADKOE;

		private Vector3 NOKKGPADENC = Vector3.zero;

		private Quaternion DCJKBPCJHNE = Quaternion.identity;

		private Vector3 OHCLPPIHFBE = Vector3.one;

		[CompilerGenerated]
		private bool KKEBLFICGBB__BackingField;

		private bool DJLBADINMCN;

		public Transform PPJGFEAOAKE
		{
			get
			{
				return DBJOIDADKOE;
			}
			set
			{
				DBJOIDADKOE = value;
				DJLBADINMCN = false;
			}
		}

		public Vector3 OPADFCOKLIM
		{
			get
			{
				return NOKKGPADENC;
			}
			set
			{
				NOKKGPADENC = value;
				DJLBADINMCN = false;
			}
		}

		public Quaternion LLKOLAIIBDB
		{
			get
			{
				return DCJKBPCJHNE;
			}
			set
			{
				DCJKBPCJHNE = value;
				DJLBADINMCN = false;
			}
		}

		public Vector3 NLEPJEHDPIN
		{
			get
			{
				return OHCLPPIHFBE;
			}
			set
			{
				OHCLPPIHFBE = value;
				DJLBADINMCN = false;
			}
		}

		public bool GNLHCNJHMHL
		{
			[CompilerGenerated]
			get
			{
				return KKEBLFICGBB__BackingField;
			}
			[CompilerGenerated]
			set
			{
				KKEBLFICGBB__BackingField = value;
			}
		}

		public PHBOCIGOKEC()
		{
			GNLHCNJHMHL = true;
			OPADFCOKLIM = Vector3.zero;
			LLKOLAIIBDB = Quaternion.identity;
			NLEPJEHDPIN = Vector3.one;
		}

		public PHBOCIGOKEC(Transform PPJGFEAOAKE)
		{
			GNLHCNJHMHL = false;
			this.PPJGFEAOAKE = PPJGFEAOAKE;
			OPADFCOKLIM = PPJGFEAOAKE.position;
			LLKOLAIIBDB = PPJGFEAOAKE.rotation;
			NLEPJEHDPIN = PPJGFEAOAKE.localScale;
		}

		public PHBOCIGOKEC(Vector3 OPADFCOKLIM, Quaternion LLKOLAIIBDB, Vector3 NLEPJEHDPIN)
		{
			GNLHCNJHMHL = false;
			this.OPADFCOKLIM = OPADFCOKLIM;
			this.LLKOLAIIBDB = LLKOLAIIBDB;
			this.NLEPJEHDPIN = NLEPJEHDPIN;
		}
	}

	[CompilerGenerated]
	private sealed class LCHDKBLOANB
	{
		public BIMHIAPDNGO _003C_003E4__this;

		public Transform parent;

		public uint gunId;

		internal void NEFEEKCLIFJ(string s, UnityEngine.Object o, object arg3)
		{
			if (o == null || !_003C_003E4__this.CEGLHPJPGDC)
			{
				_003C_003E4__this.OMMELKJIJKM();
				return;
			}
			GameObject gameObject = o as GameObject;
			gameObject.transform.SetParent(parent);
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localRotation = Quaternion.identity;
			LODCustomGroup component = gameObject.GetComponent<LODCustomGroup>();
			component?.FMIGCLBEFLP(0, BOGLNCMNGGG: false);
			component?.FOILKELLMPC(0);
			OCPKOJOMJJE.IBHLNCGFODE(gameObject, KBEBLHEANKM.HFBHJCMDEBI, DEGIKJNDPNE: true);
			GPDCPOHFKPD gPDCPOHFKPD = new GPDCPOHFKPD
			{
				GHOANJEJADK = gunId,
				LLJMDMEOLKJ = gameObject
			};
			gPDCPOHFKPD.CDGBJPIFIIN(parent);
			gPDCPOHFKPD.JILAOJOCHLL(_003C_003E4__this);
			gPDCPOHFKPD.DJEADODEMPN(_003C_003E4__this.HPPLELFEEAN, 0, _003C_003E4__this.HGLCEGCFIDG);
			_003C_003E4__this.NILFJEBFDDF(gPDCPOHFKPD);
		}

		public LCHDKBLOANB()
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
	private sealed class OPJLPBIKCKH
	{
		public JJMMCMGCCEC furnitureInteractData;

		public Action _003C_003E9__1;

		public OPJLPBIKCKH()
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

		internal void PDMIKCFHGGC()
		{
			furnitureInteractData.LFOBCGNGCPB();
		}

		internal void CBPNHGHICOM()
		{
			if (AVG3DMainSystem.IMEHFOJFKKB.AFCNKFAELJK.IBLHFEPPAHI.MetaData != null)
			{
				AVG3DMainSystem.IMEHFOJFKKB.AFCNKFAELJK.IBLHFEPPAHI.MetaData.JAGIHOMJNHF(() =>
				{
					furnitureInteractData.LFOBCGNGCPB();
				});
			}
			AVG3DMainSystem.IMEHFOJFKKB.ALDDGIOOJEO();
		}
	}

	[CompilerGenerated]
	private sealed class HKBCKNKLPND
	{
		public int loadCount;

		public int totalCount;

		public BIMHIAPDNGO _003C_003E4__this;

		public HKBCKNKLPND()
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
	private sealed class HFEJMJAFIIA
	{
		public string tlName;

		public HKBCKNKLPND CS_0024_003C_003E8__locals1;

		internal void HEGNFFPAJDM(string path, UnityEngine.Object obj, object userData)
		{
			GameObject gameObject = obj as GameObject;
			if (gameObject != null)
			{
				gameObject.KJKHOEOBEPE(JLDANEKNAAH: false);
				CS_0024_003C_003E8__locals1._003C_003E4__this.IFENGEGCOME.set_Item(tlName, gameObject);
			}
			int num = CS_0024_003C_003E8__locals1.loadCount;
			CS_0024_003C_003E8__locals1.loadCount = num + 1;
			if (CS_0024_003C_003E8__locals1.loadCount >= CS_0024_003C_003E8__locals1.totalCount)
			{
				CS_0024_003C_003E8__locals1._003C_003E4__this.HDHJABBKEGL = 2;
			}
			LoggerHelper.Info($"[AVG3D] Timeline预加载: {tlName} ({CS_0024_003C_003E8__locals1.loadCount}/{CS_0024_003C_003E8__locals1.totalCount})");
		}

		public HFEJMJAFIIA()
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

	public Action AGBEKLOGCKA;

	public Action EPPPBHLOMBD;

	public Action DIOEBKHCPJC;

	public bool ODHJCKIDCIC = true;

	public Action<MAJPIPOEAFN> JFPLKKFDFMI;

	private uint MLEIPFMHPAF = 20u;

	public Action<ALGGFIHAGHD> APGHCIACPMD;

	public Dictionary<string, GameObject> OMJEDNJEBBN = new Dictionary<string, GameObject>();

	public Dictionary<string, GMIDAFLJADB> FBHBKJPDNOE = new Dictionary<string, GMIDAFLJADB>();

	private List<GameObject> OPGEBNCIODO = new List<GameObject>();

	private Dictionary<string, Transform> LEFJBIDKNOJ = new Dictionary<string, Transform>();

	public Dictionary<string, GameObject> KLOJHPLGENB = new Dictionary<string, GameObject>();

	public static uint COEKDGKIKHA = 11000000u;

	public static uint OAAMHKIECKP = 120001000u;

	public static uint IKCKHDHBEIN = 130000000u;

	public bool PMKMNHMBHOP;

	public bool HMLNFDLOIMN;

	public GameObject BKBDAJIKDND;

	public GameObject CBLHGECALJF;

	private List<NKPEAEEOLKI> DCDMMPLMFDK = new List<NKPEAEEOLKI>();

	private Dictionary<uint, GPDCPOHFKPD> CLCMPJMOCKG = new Dictionary<uint, GPDCPOHFKPD>();

	private Dictionary<uint, NKPEAEEOLKI> HAHMCBCDGPL = new Dictionary<uint, NKPEAEEOLKI>();

	private Dictionary<uint, GameObject> OPFIBMLFIMG = new Dictionary<uint, GameObject>();

	private Dictionary<uint, GPDCPOHFKPD> MCALOIJPCGM = new Dictionary<uint, GPDCPOHFKPD>();

	private Dictionary<uint, Vector3> FJDEOMAHOMM = new Dictionary<uint, Vector3>();

	private Dictionary<uint, Dictionary<uint, bool>> LEJEGAIPGBB = new Dictionary<uint, Dictionary<uint, bool>>();

	private bool KOMLCPIJOGN;

	private bool MPMCIKKNCEO;

	private Dictionary<uint, List<GameObject>> FNKFAKOELEB = new Dictionary<uint, List<GameObject>>();

	private List<string> CMEDBDCEEEI = new List<string>();

	public bool LOBDJJIGDGJ = true;

	public bool HADJFCGNIDN;

	public bool GJLMGFDKHII = true;

	public bool BCOELJGOHMO;

	private List<string> ABMINCENCFP = new List<string>();

	public List<string> FAFMEAMMPOF = new List<string>();

	private List<string> BDECJBMAJAC = new List<string>();

	public List<string> AFGJPNOMMPA = new List<string>();

	private List<string> KODNHBNLAGM = new List<string>();

	public List<string> OANFBAIBONJ = new List<string>();

	public bool IGPJNKMKENC;

	public uint IDCDOBMGOKG = COEKDGKIKHA;

	public uint EMHLEDFNBBD;

	[CompilerGenerated]
	private string NNGKEJPAOJP__BackingField = "";

	public bool HPPLELFEEAN = true;

	public bool HGLCEGCFIDG;

	private bool PGNPGOFDKBL;

	private bool HOCIJKDJDKE;

	private bool FEECLGNPKBD;

	public bool LGHBDIOAGOM;

	public PGHHLLCJJJH NAHEPDAHGII;

	public KNJIPKOPCLH KAALFCONENL;

	public bool CFEAFMCKEJN;

	public bool EIBHLCEMDFG = true;

	public bool PGLJAGLMHGK = true;

	public bool HBBLFJKELIK = true;

	public bool OOELFJLFGBK = true;

	public bool LCKMGCLKDGK;

	public bool GKLNJBICKJJ;

	public bool JINNJEGELDP;

	public bool PKHEHCPBCPC;

	public bool KHPCDEPPEFH = true;

	public bool FIBCOCMCKBC;

	public bool KCNCLIHDLKJ;

	public bool CGKAGBHOMPH;

	public bool LOPKFJDJIAM = true;

	public bool LKKFDJONMKN;

	public bool PBBCJAOBHCJ = true;

	public Action<Action> PIMKFHGDCDL;

	public bool IBIDGAALIHO;

	public List<uint> GHLKLCGPOGA = new List<uint>();

	public bool AFIKNLDIJMI = true;

	public Action<EPGMMHNKFOJ> IEIOOBBAIJF;

	public bool EGBPHDEFJBI;

	public float LELAJMIKFCK;

	public IIHAPHKNLBJ AHICGOPLHOB = IIHAPHKNLBJ.Default;

	public bool LJBINKBABNK = true;

	public bool PDGKCDAHKLK;

	public bool FADLJBHPDKA;

	public bool LEPHAKAHIEA;

	public Vector3 CJJPOLJCLFF = new Vector3(0f, 0f, 0f);

	public Vector3 CKLOMPDHLLF = new Vector3(0f, 0f, 0f);

	private const double IOFKKBKBLAL = 0.30000001192092896;

	public Dictionary<string, AVG3DCharacterManager.NMHEAHMIGMN> HMNOGEMOGHA = new Dictionary<string, AVG3DCharacterManager.NMHEAHMIGMN>();

	public Dictionary<string, string> MPBCIHMCLEF = new Dictionary<string, string>();

	public Dictionary<string, GameObject> IDFABMAFECE = new Dictionary<string, GameObject>();

	public Dictionary<PlayableDirector, AVG3DCharacterManager.NMHEAHMIGMN> OMJKKCCEFPB = new Dictionary<PlayableDirector, AVG3DCharacterManager.NMHEAHMIGMN>();

	public Dictionary<PlayableDirector, double> BBBBAKFKJJA = new Dictionary<PlayableDirector, double>();

	public Dictionary<PlayableDirector, double> ALLLFELILPB = new Dictionary<PlayableDirector, double>();

	public Dictionary<string, TimelineAsset> HDNBMBNHEEJ = new Dictionary<string, TimelineAsset>();

	public List<AnimationClip> MJNFGHBPCHH = new List<AnimationClip>();

	private Dictionary<uint, Tuple<string, PlayableDirector, AnimationTrack>> CLCLIJHOKID = new Dictionary<uint, Tuple<string, PlayableDirector, AnimationTrack>>();

	private double DJDDCCODKNM;

	public GameObject LPLAPHFKGHB;

	public GameObject DBGAODACANG;

	public GameObject HCEGEKOJNNH;

	public GameObject KKDPCNKOEHF;

	public GameObject KJDJDABADOF;

	public GameObject OBMLHAKFKBF;

	public GameObject IHPNHCKCDAC;

	public GameObject PGCABOHGPFI;

	public GameObject DAHOHLFJBON;

	private bool KEMCAABOPPC = true;

	private bool BMPBOBKPPIP;

	private bool KAIFFCFHMFJ;

	public GameObject DKKPHINOAAI;

	public bool LLILKIDCGFB;

	public AVG3DScenarioData JANLOIPDOJK;

	public Dictionary<string, string> LBOCHPOOGOP = new Dictionary<string, string>();

	private Dictionary<string, DCHOHJHIGOA> HKGKEIGELAC = new Dictionary<string, DCHOHJHIGOA>();

	private DCHOHJHIGOA LJOHKFKKGBG;

	private List<uint> OEHLGLMHHNK = new List<uint>();

	private List<int> LFGLJCENJMH = new List<int>();

	private List<bool> FDFAKKIPDKH = new List<bool>();

	private uint HPBNJMMAPLB;

	public List<uint> BJHNEMNIFEK = new List<uint>();

	public List<int> OLBGFPPNGOG = new List<int>();

	public uint NLFDFDNALFF;

	private Dictionary<uint, List<CGOOJLLCNAG>> ACACEPEOFMG = new Dictionary<uint, List<CGOOJLLCNAG>>();

	private Dictionary<uint, List<GDLAKOLCFKA.CAFDPJGAALG>> EKABAHFOLEE = new Dictionary<uint, List<GDLAKOLCFKA.CAFDPJGAALG>>();

	private Dictionary<uint, AVG3DSelectionManager.LHPPDBPLIOO> GLINDPOMLIC = new Dictionary<uint, AVG3DSelectionManager.LHPPDBPLIOO>();

	private int HDHJABBKEGL;

	private Dictionary<string, GameObject> IFENGEGCOME = new Dictionary<string, GameObject>();

	private GameObject NDMPEMIHGOH;

	private static Dictionary<string, string> LIAFCNCGHCF = new Dictionary<string, string>
	{
		["NemesisSR0103"] = "NemesisSR01",
		["NemesisSR0104"] = "NemesisSR01",
		["GrozaSR0103"] = "GrozaSR01",
		["CharolicSR0103"] = "CharolicSR01",
		["ColphneSR0103"] = "ColphneSR01"
	};

	public uint BJHIGAPDGBP;

	public string BPOBEPCMNIC = "";

	public LOAFHNPIJMJ AEMNNNLIDJP;

	public List<uint> LGBDOLHEMDN = new List<uint>();

	public List<string> ANDHHGJPLDK = new List<string>();

	public List<LOAFHNPIJMJ> EFGCAIFJDNM = new List<LOAFHNPIJMJ>();

	public string JAHCDHJCNAE = "";

	public List<string> OKHMNEBIENB = new List<string>();

	public bool ACFCHHFPLNB;

	public PHBOCIGOKEC BOAFMNBAFLG = new PHBOCIGOKEC();

	public string FOPAOAMGKIC = "";

	public OPAIOHOAACK ILCBHCICCNI;

	private AVG3DEngine NJJGDJLCBCC;

	[CompilerGenerated]
	private bool OLGAAPIMHIK__BackingField;

	private Dictionary<uint, GameObject> JFOIGFFMGCL = new Dictionary<uint, GameObject>();

	private Dictionary<string, GameObject> LBPLEANIOCH = new Dictionary<string, GameObject>();

	private Dictionary<uint, GPDCPOHFKPD> FLGPCDELOBM = new Dictionary<uint, GPDCPOHFKPD>();

	private Dictionary<string, GPDCPOHFKPD> GGNCLOANMIA = new Dictionary<string, GPDCPOHFKPD>();

	private bool LIFDKEIMIAE;

	private AJKNCHEJGEA JCIMFBIIPOG;

	private bool PDENOFJOBDE;

	public uint IHIKHPGJBMM => MLEIPFMHPAF;

	public List<string> IIENJIMFEAJ => CMEDBDCEEEI;

	public List<string> MOJHEOHAKNG => ABMINCENCFP;

	public List<string> OIEFPNJGIEM => FAFMEAMMPOF;

	public List<string> BFIOPFIEPFO => BDECJBMAJAC;

	public List<string> CKEGIMBEDNF => AFGJPNOMMPA;

	public List<string> OKGGNMOPJHC => KODNHBNLAGM;

	public List<string> HMBOLKNNHGA => OANFBAIBONJ;

	public string AGGDDIOIAMJ
	{
		[CompilerGenerated]
		get
		{
			return NNGKEJPAOJP__BackingField;
		}
		[CompilerGenerated]
		set
		{
			NNGKEJPAOJP__BackingField = value;
		}
	}

	public bool GIBMKMFOBHH
	{
		get
		{
			return PGNPGOFDKBL;
		}
		set
		{
			PGNPGOFDKBL = value;
		}
	}

	public bool BHCJDEABDCM
	{
		get
		{
			return HOCIJKDJDKE;
		}
		set
		{
			HOCIJKDJDKE = value;
		}
	}

	public bool HMIFHBNLBCM
	{
		get
		{
			return FEECLGNPKBD;
		}
		set
		{
			FEECLGNPKBD = value;
		}
	}

	public DCHOHJHIGOA CCFPDLPLAAL
	{
		get
		{
			if (JANLOIPDOJK == null)
			{
				return null;
			}
			if (LJOHKFKKGBG != null)
			{
				return LJOHKFKKGBG;
			}
			LJOHKFKKGBG = new DCHOHJHIGOA(JANLOIPDOJK.OOCMGHNNHDA());
			return LJOHKFKKGBG;
		}
	}

	public List<uint> KEODIIIOKOE => OEHLGLMHHNK;

	public List<int> EDPGIEHGAJO => LFGLJCENJMH;

	public List<bool> MPGAELOIKBD => FDFAKKIPDKH;

	public uint AGPEGCKLHFK => HPBNJMMAPLB;

	public List<CGOOJLLCNAG> PHOIJBLDBPC
	{
		get
		{
			if (ACACEPEOFMG.ContainsKey(NLFDFDNALFF))
			{
				return ACACEPEOFMG.get_Item(NLFDFDNALFF);
			}
			return new List<CGOOJLLCNAG>();
		}
	}

	public List<GDLAKOLCFKA.CAFDPJGAALG> NPFFJOHJHOD
	{
		get
		{
			if (EKABAHFOLEE.ContainsKey(NLFDFDNALFF))
			{
				return EKABAHFOLEE.get_Item(NLFDFDNALFF);
			}
			return new List<GDLAKOLCFKA.CAFDPJGAALG>();
		}
	}

	public AVG3DSelectionManager.LHPPDBPLIOO MDOBHPAOEME
	{
		get
		{
			if (GLINDPOMLIC.ContainsKey(NLFDFDNALFF))
			{
				return GLINDPOMLIC.get_Item(NLFDFDNALFF);
			}
			return AVG3DSelectionManager.LHPPDBPLIOO.SideOption;
		}
	}

	internal AVG3DEngine HEKHEAHDAFN
	{
		get
		{
			if (NJJGDJLCBCC == null && AVG3DMainSystem.IMEHFOJFKKB != null)
			{
				NJJGDJLCBCC = AVG3DMainSystem.IMEHFOJFKKB.AFCNKFAELJK;
			}
			return NJJGDJLCBCC;
		}
	}

	public bool CEGLHPJPGDC
	{
		[CompilerGenerated]
		get
		{
			return OLGAAPIMHIK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OLGAAPIMHIK__BackingField = value;
		}
	}

	public Dictionary<uint, GameObject> LMOHMLIMBJO => JFOIGFFMGCL;

	public Dictionary<string, GameObject> LHHHMMOBKLP => LBPLEANIOCH;

	public Dictionary<uint, GPDCPOHFKPD> LJEADAOHPEC => FLGPCDELOBM;

	public Dictionary<string, GPDCPOHFKPD> JHDMGCNNFCP => GGNCLOANMIA;

	public bool DDBBDMFGOFN => LIFDKEIMIAE;

	public bool GCAEECLLDMD
	{
		get
		{
			return PDENOFJOBDE;
		}
		set
		{
			PDENOFJOBDE = value;
		}
	}

	private AVG3DSelectionManager.LHPPDBPLIOO GLNFIPIEPAL(AVG3DCommand_Selection.DGEEGGHFGMI NHMGDCAIBCG)
	{
		return NHMGDCAIBCG switch
		{
			AVG3DCommand_Selection.DGEEGGHFGMI.KeyChoice => AVG3DSelectionManager.LHPPDBPLIOO.KeyChoice, 
			AVG3DCommand_Selection.DGEEGGHFGMI.SideOption => AVG3DSelectionManager.LHPPDBPLIOO.SideOption, 
			AVG3DCommand_Selection.DGEEGGHFGMI.CafeTalk => AVG3DSelectionManager.LHPPDBPLIOO.CafeTalk, 
			_ => AVG3DSelectionManager.LHPPDBPLIOO.SideOption, 
		};
	}

	[CompilerGenerated]
	private void DEHCMBKOEEG(AVG3DScenarioData CDOLFAMNDNK)
	{
		if (CEGLHPJPGDC)
		{
			if (CDOLFAMNDNK == null)
			{
				LLILKIDCGFB = true;
				return;
			}
			JANLOIPDOJK = CDOLFAMNDNK;
			NCEIDBLDJJC();
		}
	}

	public void FGIFPAPGGJB()
	{
		if (NDMPEMIHGOH != null)
		{
			UnityEngine.Object.Destroy(NDMPEMIHGOH);
		}
		NDMPEMIHGOH = null;
		IFENGEGCOME.Clear();
	}

	private void DGDKHGFEMGD(AVG3DCharacterManager.NMHEAHMIGMN BLBAOLKJKLI, PlayableDirector KIGJDEBCEIE, TimelineAsset FMDMOPMBGMK, AnimationTrack EBOOMEMFKOE, bool BNOPMGHLOHL = true, bool IINHHHNKGOE = false)
	{
		float num = math.max(0f, DHMJJGDJHJC(KIGJDEBCEIE));
		ALLLFELILPB.set_Item(KIGJDEBCEIE, (double)num);
		BBBBAKFKJJA.set_Item(KIGJDEBCEIE, 0.0);
		DJDDCCODKNM = 0.30000001192092896;
		NCJGPCPONEH(KIGJDEBCEIE, EBOOMEMFKOE);
		double num2 = 0.0;
		double num3 = 0.0;
		string eCKIOIOPFIB = BLBAOLKJKLI.ECKIOIOPFIB;
		HEKHEAHDAFN.IEMJPCPOJKP.NNDILPIJKBE(eCKIOIOPFIB);
		for (int i = 0; i < BLBAOLKJKLI.MFAGODJLAOG.Count; i++)
		{
			int num4 = EBOOMEMFKOE.GetClips().Count();
			AnimationParam animationParam = BLBAOLKJKLI.MFAGODJLAOG.get_Item(i);
			AnimationClip animationClip = JANKFKDIJFI(BLBAOLKJKLI, animationParam.animationName);
			MJNFGHBPCHH.Add(animationClip);
			TimelineClip timelineClip = EBOOMEMFKOE.CreateClip(animationClip);
			if (timelineClip == null)
			{
				LoggerHelper.Error("AVG3D SetAnimationData anim clip is null:" + animationParam.animationName);
				continue;
			}
			float num5 = (float)num3;
			if (num == 0f)
			{
				timelineClip.start = (double)num + num3;
			}
			else
			{
				timelineClip.start = (double)num + num3;
			}
			timelineClip.blendInCurveMode = TimelineClip.BlendCurveMode.Auto;
			timelineClip.blendOutCurveMode = TimelineClip.BlendCurveMode.Auto;
			if (i + 1 < BLBAOLKJKLI.MFAGODJLAOG.Count)
			{
				if (num == 0f)
				{
					timelineClip.duration = animationClip.length;
				}
				else
				{
					timelineClip.duration = animationClip.length;
				}
				timelineClip.easeOutDuration = 0.30000001192092896;
				num3 += (double)animationClip.length - 0.30000001192092896;
			}
			else
			{
				timelineClip.duration = animationClip.length;
				num3 += (double)animationClip.length;
				BBBBAKFKJJA.set_Item(KIGJDEBCEIE, timelineClip.start);
			}
			if (num4 != 0)
			{
				if (timelineClip.start != 0.0)
				{
					timelineClip.easeInDuration = 0.30000001192092896;
				}
				if (i == 0)
				{
					timelineClip.easeInDuration = DJDDCCODKNM;
				}
			}
			num2 = timelineClip.start + timelineClip.duration;
			float num6 = HEKHEAHDAFN.IEMJPCPOJKP.GIFOPFHMLNM(animationParam.animationName);
			if (IINHHHNKGOE && Mathf.Abs(num6) > 0f)
			{
				float mKLGCENPBKL = (float)math.min(num3 - (double)num5, timelineClip.duration);
				HEKHEAHDAFN.IEMJPCPOJKP.DOGMOJFMGCI(eCKIOIOPFIB, animationParam, num6, num5, mKLGCENPBKL);
			}
		}
		double fixedDuration = num2;
		FMDMOPMBGMK.durationMode = TimelineAsset.DurationMode.FixedLength;
		FMDMOPMBGMK.fixedDuration = fixedDuration;
		KIGJDEBCEIE.RebuildGraph();
		KIGJDEBCEIE.RebindPlayableGraphOutputs();
		KIGJDEBCEIE.time = num;
		if (BNOPMGHLOHL)
		{
			KIGJDEBCEIE.Evaluate();
			KIGJDEBCEIE.Play();
		}
	}

	public uint IOGKHGNAGDF(uint GLMHFKJLMDP)
	{
		if (!LPBLMFOHMJK(GLMHFKJLMDP))
		{
			return GLMHFKJLMDP;
		}
		return Singleton<JPNCPBHPNLA>.Instance.DNGCDPOAHFN(GLMHFKJLMDP);
	}

	private void CPGCNEHKFHB()
	{
		Transform transform = BDGBLFKONHI(LPLAPHFKGHB.transform, "TimelineRoot");
		if (!(transform == null))
		{
			OBMLHAKFKBF = transform.gameObject;
			transform.transform.localPosition = Vector3.zero;
			transform.transform.localRotation = Quaternion.identity;
			transform.transform.localScale = Vector3.one;
		}
	}

	public void NHLOFGMLCAL()
	{
		if (HDHJABBKEGL > 0 || JANLOIPDOJK == null)
		{
			return;
		}
		HDHJABBKEGL = 1;
		AVG3DPageData aVG3DPageData = JANLOIPDOJK.OOCMGHNNHDA();
		HashSet<string> hashSet = new HashSet<string>();
		while (aVG3DPageData != null && !hashSet.Contains(aVG3DPageData.id))
		{
			hashSet.Add(aVG3DPageData.id);
			bool flag = false;
			foreach (AVG3DCommandBase command in aVG3DPageData.commands)
			{
				if (command is AVG3DCommand_Timeline)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				List<MLAFDGOEEII> nOGGJKBDKPP = new DCHOHJHIGOA(aVG3DPageData).NOGGJKBDKPP;
				if (nOGGJKBDKPP != null && nOGGJKBDKPP.Count > 0)
				{
					HKBCKNKLPND hKBCKNKLPND = new HKBCKNKLPND();
					hKBCKNKLPND._003C_003E4__this = this;
					hKBCKNKLPND.loadCount = 0;
					hKBCKNKLPND.totalCount = nOGGJKBDKPP.Count;
					foreach (MLAFDGOEEII item in nOGGJKBDKPP)
					{
						HFEJMJAFIIA CS_0024_003C_003E8__locals17 = new HFEJMJAFIIA();
						CS_0024_003C_003E8__locals17.CS_0024_003C_003E8__locals1 = hKBCKNKLPND;
						CS_0024_003C_003E8__locals17.tlName = item.LOFOELMBDBM;
						if (IFENGEGCOME.ContainsKey(CS_0024_003C_003E8__locals17.tlName))
						{
							LoggerHelper.Error("[AVG3D] Timeline 重复加载: " + CS_0024_003C_003E8__locals17.tlName);
							int num = CS_0024_003C_003E8__locals17.CS_0024_003C_003E8__locals1.totalCount;
							CS_0024_003C_003E8__locals17.CS_0024_003C_003E8__locals1.totalCount = num - 1;
							continue;
						}
						Singleton<JIHMNDGPNMF>.Instance.FHIJIPKBGAO(CS_0024_003C_003E8__locals17.tlName, (string path, UnityEngine.Object obj, object userData) =>
						{
							GameObject gameObject = obj as GameObject;
							if (gameObject != null)
							{
								gameObject.KJKHOEOBEPE(JLDANEKNAAH: false);
								CS_0024_003C_003E8__locals17.CS_0024_003C_003E8__locals1._003C_003E4__this.IFENGEGCOME.set_Item(CS_0024_003C_003E8__locals17.tlName, gameObject);
							}
							int num2 = CS_0024_003C_003E8__locals17.CS_0024_003C_003E8__locals1.loadCount;
							CS_0024_003C_003E8__locals17.CS_0024_003C_003E8__locals1.loadCount = num2 + 1;
							if (CS_0024_003C_003E8__locals17.CS_0024_003C_003E8__locals1.loadCount >= CS_0024_003C_003E8__locals17.CS_0024_003C_003E8__locals1.totalCount)
							{
								CS_0024_003C_003E8__locals17.CS_0024_003C_003E8__locals1._003C_003E4__this.HDHJABBKEGL = 2;
							}
							LoggerHelper.Info($"[AVG3D] Timeline预加载: {CS_0024_003C_003E8__locals17.tlName} ({CS_0024_003C_003E8__locals17.CS_0024_003C_003E8__locals1.loadCount}/{CS_0024_003C_003E8__locals17.CS_0024_003C_003E8__locals1.totalCount})");
						}, null, JJGKGMOLIAM());
					}
					if (hKBCKNKLPND.loadCount >= hKBCKNKLPND.totalCount)
					{
						HDHJABBKEGL = 2;
					}
				}
				else
				{
					HDHJABBKEGL = 2;
				}
				return;
			}
			aVG3DPageData = ((aVG3DPageData.nextPageIds.Count <= 0) ? null : JANLOIPDOJK.DGBPBNDJKID(aVG3DPageData.nextPageIds.get_Item(0)));
		}
		HDHJABBKEGL = 2;
	}

	private void HHEBJEANIPA()
	{
		if (LGBDOLHEMDN.Count != 0)
		{
			IEKODKAAHKE.BMCDEMGJAMJ bMCDEMGJAMJ = IEKODKAAHKE.DJMOCKOBPFL(ANDHHGJPLDK);
			JANLOIPDOJK = bMCDEMGJAMJ.JANLOIPDOJK;
			LBOCHPOOGOP = bMCDEMGJAMJ.LBOCHPOOGOP;
			return;
		}
		IEKODKAAHKE.EMPPAHCFOJC(BPOBEPCMNIC, (AVG3DScenarioData CDOLFAMNDNK) =>
		{
			if (CEGLHPJPGDC)
			{
				if (CDOLFAMNDNK == null)
				{
					LLILKIDCGFB = true;
				}
				else
				{
					JANLOIPDOJK = CDOLFAMNDNK;
					NCEIDBLDJJC();
				}
			}
		});
	}

	public void PJJCLNLNNAD(bool JLDANEKNAAH)
	{
		BMPBOBKPPIP = JLDANEKNAAH;
		if (DBGAODACANG == null)
		{
			Transform transform = BDGBLFKONHI(LPLAPHFKGHB.transform, "CharacterRoot");
			if (transform == null)
			{
				return;
			}
			DBGAODACANG = transform.gameObject;
		}
		DBGAODACANG.KJKHOEOBEPE(JLDANEKNAAH && KEMCAABOPPC);
	}

	public void OIBEGEKOHPE()
	{
		if (DKKPHINOAAI != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(DKKPHINOAAI);
		}
		DKKPHINOAAI = null;
	}

	public GPDCPOHFKPD ENCCNKJMGJM(string DCILFHENEEI)
	{
		if (GGNCLOANMIA.ContainsKey(DCILFHENEEI) && GGNCLOANMIA.get_Item(DCILFHENEEI) != null)
		{
			return GGNCLOANMIA.get_Item(DCILFHENEEI);
		}
		GPDCPOHFKPD result = null;
		foreach (KeyValuePair<uint, GPDCPOHFKPD> item in MCALOIJPCGM)
		{
			if (item.Value != null && !item.Value.BFNOJBBAEOP && !(item.Value.LLJMDMEOLKJ == null) && KOLKOCADAJJ(DCILFHENEEI, item.Key))
			{
				result = item.Value;
				GGNCLOANMIA.set_Item(DCILFHENEEI, result);
				return result;
			}
		}
		return result;
	}

	private void NKEAMIHBFBA(GPDCPOHFKPD BPHHALPPCME)
	{
		OPFIBMLFIMG.set_Item(BPHHALPPCME.GHOANJEJADK, BPHHALPPCME.LLJMDMEOLKJ);
		MCALOIJPCGM.set_Item(BPHHALPPCME.GHOANJEJADK, BPHHALPPCME);
		LookAtIKFixerLobby component = OPFIBMLFIMG.get_Item(BPHHALPPCME.GHOANJEJADK).GetComponent<LookAtIKFixerLobby>();
		if (component != null)
		{
			component.AFMOMHOKFHJ = false;
		}
		LookAtIK component2 = OPFIBMLFIMG.get_Item(BPHHALPPCME.GHOANJEJADK).GetComponent<LookAtIK>();
		if (component2 != null)
		{
			component2.solver.target = null;
		}
		DitherSetting ditherSetting = OPFIBMLFIMG.get_Item(BPHHALPPCME.GHOANJEJADK).GGIKAPJFCNL<DitherSetting>();
		if (ditherSetting != null)
		{
			ditherSetting.OGAJPHOPEJG();
		}
		HMLNFDLOIMN = true;
		if (HPPLELFEEAN)
		{
			BPHHALPPCME.DJEADODEMPN(BIADIIAIDHG: true, 0, HGLCEGCFIDG);
		}
		else
		{
			BPHHALPPCME.DJEADODEMPN(BIADIIAIDHG: false);
		}
		if (!KPKKHNNCCEO() || LIFDKEIMIAE)
		{
			return;
		}
		if (DBGAODACANG == null)
		{
			PMGKPICJKKJ();
		}
		foreach (Transform item in DBGAODACANG.transform)
		{
			if (item.transform.name.KBPCOLMMOPB() != BPHHALPPCME.GHOANJEJADK)
			{
				continue;
			}
			if (BPHHALPPCME != null && !BPHHALPPCME.BFNOJBBAEOP)
			{
				OCPKOJOMJJE.IBHLNCGFODE(item.gameObject, KBEBLHEANKM.HFBHJCMDEBI, DEGIKJNDPNE: true);
				BPHHALPPCME.CDGBJPIFIIN(item);
				if (BPHHALPPCME.PPJGFEAOAKE != null)
				{
					BPHHALPPCME.PPJGFEAOAKE.localPosition = Vector3.zero;
					BPHHALPPCME.PPJGFEAOAKE.localRotation = Quaternion.identity;
					BPHHALPPCME.PPJGFEAOAKE.localScale = Vector3.one;
				}
				if (BPHHALPPCME.LLJMDMEOLKJ != null && BPHHALPPCME.LLJMDMEOLKJ.GetComponent<LookAtIK>() != null)
				{
					BPHHALPPCME.LLJMDMEOLKJ.GetComponent<LookAtIK>().solver.AFDNJLJFNAG(0f);
				}
				BPHHALPPCME.FJCKNDEFDKB(KGLHBNLBMMA: true);
			}
			else
			{
				if (item.GetComponent<LODCustomGroup>() != null)
				{
					item.GetComponent<LODCustomGroup>().FOILKELLMPC(0);
				}
				if (item.GetComponent<LookAtIK>() != null)
				{
					item.GetComponent<LookAtIK>().solver.AFDNJLJFNAG(0f);
				}
			}
		}
		GFJCBBKCGMM(BPHHALPPCME.GHOANJEJADK);
		LIFDKEIMIAE = true;
		CEGLHPJPGDC = false;
	}

	public bool KAEAGPNFOAK(string LOFOELMBDBM)
	{
		return IFENGEGCOME.ContainsKey(LOFOELMBDBM);
	}

	internal void GCLFBGJKDKK()
	{
		CMEDBDCEEEI.Clear();
		IGPJNKMKENC = false;
		PGNPGOFDKBL = false;
		CFEAFMCKEJN = false;
		EIBHLCEMDFG = true;
		HBBLFJKELIK = true;
		OOELFJLFGBK = true;
		CGKAGBHOMPH = false;
		IEIOOBBAIJF = null;
	}

	public void HEAHGBMBIPL()
	{
		if (JCIMFBIIPOG != null)
		{
			JCIMFBIIPOG.OFCHJEBIIKP();
			JCIMFBIIPOG = null;
		}
		JCIMFBIIPOG = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.4f, (object BPHHALPPCME) =>
		{
			JCIMFBIIPOG = null;
			foreach (KeyValuePair<PlayableDirector, AVG3DCharacterManager.NMHEAHMIGMN> item in OMJKKCCEFPB)
			{
				item.Key.Pause();
				GameObject gameObject = JIPOHBMMHEL(item.Value.ECKIOIOPFIB);
				if (gameObject != null)
				{
					gameObject.GetComponent<Animator>().enabled = false;
				}
			}
		});
	}

	private TimelineAsset LFNIDEBOENI(AVG3DCharacterManager.NMHEAHMIGMN BLBAOLKJKLI, PlayableDirector KIGJDEBCEIE)
	{
		if (HDNBMBNHEEJ.ContainsKey(BLBAOLKJKLI.ECKIOIOPFIB))
		{
			return HDNBMBNHEEJ.get_Item(BLBAOLKJKLI.ECKIOIOPFIB);
		}
		TimelineAsset timelineAsset = ScriptableObject.CreateInstance<TimelineAsset>();
		timelineAsset.name = "TimelineAsset_" + BLBAOLKJKLI.ECKIOIOPFIB;
		HDNBMBNHEEJ.set_Item(BLBAOLKJKLI.ECKIOIOPFIB, timelineAsset);
		KIGJDEBCEIE.playableAsset = timelineAsset;
		return timelineAsset;
	}

	public GameObject JIPOHBMMHEL(string DCILFHENEEI)
	{
		if (LBPLEANIOCH.ContainsKey(DCILFHENEEI) && LBPLEANIOCH.get_Item(DCILFHENEEI) != null)
		{
			return LBPLEANIOCH.get_Item(DCILFHENEEI);
		}
		if (DCILFHENEEI.StartsWith("CommanderNeutral"))
		{
			GameObject cBLHGECALJF = CBLHGECALJF;
			LBPLEANIOCH.set_Item(DCILFHENEEI, cBLHGECALJF);
			return cBLHGECALJF;
		}
		if (DCILFHENEEI.StartsWith("Commander") && !DCILFHENEEI.StartsWith("CommanderNeutral"))
		{
			GameObject bKBDAJIKDND = BKBDAJIKDND;
			LBPLEANIOCH.set_Item(DCILFHENEEI, bKBDAJIKDND);
			return bKBDAJIKDND;
		}
		GameObject gameObject = null;
		foreach (KeyValuePair<uint, GPDCPOHFKPD> item in CLCMPJMOCKG)
		{
			if (item.Value != null && !item.Value.BFNOJBBAEOP && !(item.Value.LLJMDMEOLKJ == null) && KOLKOCADAJJ(DCILFHENEEI, item.Key))
			{
				gameObject = item.Value.LLJMDMEOLKJ;
				LBPLEANIOCH.set_Item(DCILFHENEEI, gameObject);
				return gameObject;
			}
		}
		foreach (KeyValuePair<uint, GPDCPOHFKPD> item2 in MCALOIJPCGM)
		{
			if (item2.Value != null && !item2.Value.BFNOJBBAEOP && !(item2.Value.LLJMDMEOLKJ == null) && KOLKOCADAJJ(DCILFHENEEI, item2.Key))
			{
				gameObject = item2.Value.LLJMDMEOLKJ;
				LBPLEANIOCH.set_Item(DCILFHENEEI, gameObject);
				return gameObject;
			}
		}
		foreach (Transform item3 in DBGAODACANG.transform)
		{
			if (DCILFHENEEI != "Commander")
			{
				break;
			}
			if (item3.name.ToLower().Contains(DCILFHENEEI.ToLower()))
			{
				gameObject = item3.gameObject;
				LBPLEANIOCH.set_Item(DCILFHENEEI, gameObject);
				return gameObject;
			}
		}
		if (BHCJDEABDCM && MonoSingleton<LobbyHelper>.IMEHFOJFKKB != null)
		{
			GPDCPOHFKPD gPDCPOHFKPD = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.IIJBCNNFEMO(DCILFHENEEI);
			if (gPDCPOHFKPD != null)
			{
				return gPDCPOHFKPD.LLJMDMEOLKJ;
			}
		}
		return gameObject;
	}

	private void OMMELKJIJKM()
	{
		if (HAHMCBCDGPL.Count == OPFIBMLFIMG.Count && FBHBKJPDNOE.Count == OMJEDNJEBBN.Count)
		{
			HMLNFDLOIMN = true;
			NCEIDBLDJJC();
		}
	}

	public GameObject LEEIOFMCJHH(AVG3DCharacterManager.NMHEAHMIGMN BLBAOLKJKLI)
	{
		GameObject gameObject = null;
		if (IDFABMAFECE.ContainsKey(BLBAOLKJKLI.ECKIOIOPFIB))
		{
			gameObject = IDFABMAFECE.get_Item(BLBAOLKJKLI.ECKIOIOPFIB);
			if (gameObject != null)
			{
				PlayableDirector component = gameObject.GetComponent<PlayableDirector>();
				OMJKKCCEFPB.set_Item(component, BLBAOLKJKLI);
			}
		}
		else
		{
			gameObject = new GameObject("AVG3DTL_" + BLBAOLKJKLI.ECKIOIOPFIB);
			gameObject.transform.SetParent(OBMLHAKFKBF.transform);
			IDFABMAFECE.set_Item(BLBAOLKJKLI.ECKIOIOPFIB, gameObject);
			PlayableDirector playableDirector = gameObject.AddComponent<PlayableDirector>();
			playableDirector.extrapolationMode = DirectorWrapMode.None;
			playableDirector.stopped += JJHFJIOGGPK;
			OMJKKCCEFPB.set_Item(playableDirector, BLBAOLKJKLI);
		}
		return gameObject;
	}

	public void DPGNAPGGBAG(bool KGEMIELIJDO)
	{
		if (KGEMIELIJDO)
		{
			BDECJBMAJAC = KODNHBNLAGM.ToList();
			AFGJPNOMMPA = OANFBAIBONJ.ToList();
		}
	}

	public bool GFPGACKJAIG(string AIFDMEKCIKB)
	{
		return ABMINCENCFP.Contains(AIFDMEKCIKB);
	}

	private Transform JJGKGMOLIAM()
	{
		if (NDMPEMIHGOH == null)
		{
			NDMPEMIHGOH = new GameObject("[AVG3D Preloaded Timelines]");
			NDMPEMIHGOH.SetActive(value: false);
			if (AVG3DMainSystem.IMEHFOJFKKB != null)
			{
				NDMPEMIHGOH.transform.SetParent(AVG3DMainSystem.IMEHFOJFKKB.transform);
			}
		}
		return NDMPEMIHGOH.transform;
	}

	internal void OMDBAAADCJL()
	{
		foreach (KeyValuePair<uint, GPDCPOHFKPD> item in CLCMPJMOCKG)
		{
			if (item.Value != null)
			{
				item.Value.DJEADODEMPN(BIADIIAIDHG: false);
			}
		}
		CLCMPJMOCKG.Clear();
		HAHMCBCDGPL.Clear();
		FJDEOMAHOMM.Clear();
		JGKHODELMGE();
		JDIDAGAADGL();
		GGICOCBJBCL();
		PBDADEIOOEE();
		MHOGOFJFEDO();
		HMLNFDLOIMN = false;
		PMKMNHMBHOP = false;
	}

	public static string PIMONAKJDED(string EEOJANDGDGI, bool JNICACFKOOD = true)
	{
		if (JGEJNDODHIP.FNGCCMMKDEK(EEOJANDGDGI))
		{
			return "";
		}
		EEOJANDGDGI = EEOJANDGDGI.Replace("(Clone)", "");
		EEOJANDGDGI = EEOJANDGDGI.Replace("(clone)", "");
		if (JNICACFKOOD)
		{
			string pattern = "(^.*?)(SSR|SR|R|Dorm)\\d*$";
			Match match = Regex.Match(EEOJANDGDGI, pattern);
			if (match.Success)
			{
				return match.Groups.get_Item(1).Value;
			}
		}
		return EEOJANDGDGI;
	}

	public PlayableDirector LEEIOFMCJHH(string EEOJANDGDGI)
	{
		PlayableDirector result = null;
		if (IDFABMAFECE.ContainsKey(EEOJANDGDGI))
		{
			return IDFABMAFECE.get_Item(EEOJANDGDGI).GetComponent<PlayableDirector>();
		}
		return result;
	}

	public void MANDJJAKHKB(uint JFDBEBMJNEE, List<CGOOJLLCNAG> MOLPLOFMBDG, AVG3DCommand_Selection.DGEEGGHFGMI NHMGDCAIBCG = AVG3DCommand_Selection.DGEEGGHFGMI.SideOption)
	{
		LoggerHelper.Info("ayou functionalSelectionsDict + " + JFDBEBMJNEE);
		ACACEPEOFMG.set_Item(JFDBEBMJNEE, MOLPLOFMBDG);
		GLINDPOMLIC.set_Item(JFDBEBMJNEE, GLNFIPIEPAL(NHMGDCAIBCG));
		DBPAGMLPFEP(JFDBEBMJNEE);
	}

	private void KFPBGMLIKFE()
	{
		if (CCFPDLPLAAL == null || !EIBHLCEMDFG)
		{
			return;
		}
		foreach (MHBKGGJEDMD item in CCFPDLPLAAL.FEDBILGJCIE)
		{
			if (item is GMEMOILEAHI)
			{
				GMEMOILEAHI gMEMOILEAHI = item as GMEMOILEAHI;
				GameObject gameObject = JIPOHBMMHEL(gMEMOILEAHI.EEOJANDGDGI);
				List<AnimationParam> list = new List<AnimationParam>();
				if (gameObject != null)
				{
					string kKECMLEGODA = gameObject.name.Replace("(Clone)", "");
					for (int i = 0; i < gMEMOILEAHI.CJEDAHBCPJG.Length; i++)
					{
						AnimationParam animationParam = new AnimationParam();
						AnimationParam animationParam2 = gMEMOILEAHI.CJEDAHBCPJG[i];
						animationParam.animationName = animationParam2.animationName;
						animationParam.delay = animationParam2.delay;
						animationParam.isLoop = animationParam2.isLoop;
						animationParam.animationCandidates = animationParam2.animationCandidates;
						list.Add(animationParam);
						animationParam.animationName = ECGLOGBBDMB(gMEMOILEAHI, animationParam, kKECMLEGODA);
					}
				}
				AVG3DCharacterManager.NMHEAHMIGMN bLBAOLKJKLI = new AVG3DCharacterManager.NMHEAHMIGMN(gMEMOILEAHI.EEOJANDGDGI, gMEMOILEAHI.GLMHFKJLMDP, list, gMEMOILEAHI.OPLHBDHKIJK, LKAHMMGPCIF: false);
				BLNHJDFAADF(bLBAOLKJKLI);
			}
			else
			{
				if (!(item is HBLKEHFHGOM))
				{
					continue;
				}
				HBLKEHFHGOM hBLKEHFHGOM = item as HBLKEHFHGOM;
				GameObject gameObject2 = JIPOHBMMHEL(hBLKEHFHGOM.AJBFGKLLGIO);
				List<AnimationParam> list2 = new List<AnimationParam>();
				if (gameObject2 != null)
				{
					string kKECMLEGODA2 = gameObject2.name.Replace("(Clone)", "");
					for (int j = 0; j < hBLKEHFHGOM.CJEDAHBCPJG.Length; j++)
					{
						AnimationParam animationParam3 = new AnimationParam();
						AnimationParam animationParam4 = hBLKEHFHGOM.CJEDAHBCPJG[j];
						animationParam3.animationName = animationParam4.animationName;
						animationParam3.delay = animationParam4.delay;
						animationParam3.isLoop = animationParam4.isLoop;
						animationParam3.animationCandidates = animationParam4.animationCandidates;
						list2.Add(animationParam3);
						animationParam3.animationName = ECGLOGBBDMB(hBLKEHFHGOM, animationParam4, kKECMLEGODA2);
					}
				}
				AVG3DCharacterManager.NMHEAHMIGMN bLBAOLKJKLI2 = new AVG3DCharacterManager.NMHEAHMIGMN(hBLKEHFHGOM.AJBFGKLLGIO, hBLKEHFHGOM.CLJKOPMDEHI, list2, hBLKEHFHGOM.OPLHBDHKIJK, LKAHMMGPCIF: true);
				BLNHJDFAADF(bLBAOLKJKLI2);
			}
		}
	}

	public static bool OKPKMGEMDLE(uint GLMHFKJLMDP)
	{
		return LKPKEOCIFAI.EDNMADKKMCG.GetDataById(GLMHFKJLMDP, ignoreEmpty: true) != null;
	}

	private void JGKHODELMGE()
	{
		foreach (KeyValuePair<uint, GPDCPOHFKPD> item in MCALOIJPCGM)
		{
			if (item.Value == null || item.Value.BFNOJBBAEOP || !(item.Value.LLJMDMEOLKJ != null))
			{
				continue;
			}
			item.Value.DJEADODEMPN(BIADIIAIDHG: false);
			item.Value.CJFIKHPDBNM();
			if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB != null && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr != null && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.JCLMCLNMAKE != null)
			{
				item.Value.CDGBJPIFIIN(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.JCLMCLNMAKE.transform);
			}
			if (item.Value.LLJMDMEOLKJ != null)
			{
				LookAtIKFixerLobby component = item.Value.LLJMDMEOLKJ.GetComponent<LookAtIKFixerLobby>();
				if (component != null)
				{
					component.AFMOMHOKFHJ = true;
				}
				LookAtIK component2 = item.Value.LLJMDMEOLKJ.GetComponent<LookAtIK>();
				if (component2 != null)
				{
					component2.solver.target = null;
				}
				PDAJHJMBBEB(item.Key, item.Value.LLJMDMEOLKJ);
			}
			if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB?.GunModelManager != null)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.JNCJOOKMONO(IDCDOBMGOKG + BJHIGAPDGBP, item.Value.GHOANJEJADK);
			}
			else if (item.Value != null && !item.Value.BFNOJBBAEOP && item.Value.LLJMDMEOLKJ != null)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item.Value.LLJMDMEOLKJ);
			}
		}
		MCALOIJPCGM.Clear();
		OPFIBMLFIMG.Clear();
		DCDMMPLMFDK.Clear();
		if (KHPCDEPPEFH && MonoSingleton<LobbyHelper>.IMEHFOJFKKB?.GunModelManager != null)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.OINIOEJHLNJ(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH);
		}
		if (FIBCOCMCKBC && MonoSingleton<LobbyHelper>.IMEHFOJFKKB?.EventManager != null)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.EventManager.GPJFFOAIJOO(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH);
		}
	}

	public void MBKJGMGHPEE(uint CCFNJIAIHMB)
	{
		HPBNJMMAPLB = CCFNJIAIHMB;
	}

	public void MEKHENNLJOD(Action MJFIHEICIJP)
	{
		EPPPBHLOMBD = MJFIHEICIJP;
	}

	private void PBDADEIOOEE()
	{
		if (BKBDAJIKDND != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(BKBDAJIKDND);
		}
		BKBDAJIKDND = null;
		PGCABOHGPFI = null;
		KOMLCPIJOGN = false;
	}

	public DCHOHJHIGOA DGBPBNDJKID(string DDDBJCFCICI)
	{
		if (HKGKEIGELAC.ContainsKey(DDDBJCFCICI))
		{
			return HKGKEIGELAC.get_Item(DDDBJCFCICI);
		}
		AVG3DPageData aVG3DPageData = JANLOIPDOJK.DGBPBNDJKID(DDDBJCFCICI);
		if (aVG3DPageData == null)
		{
			return null;
		}
		DCHOHJHIGOA value = new DCHOHJHIGOA(aVG3DPageData);
		HKGKEIGELAC.set_Item(DDDBJCFCICI, value);
		return HKGKEIGELAC.get_Item(DDDBJCFCICI);
	}

	private void LOLPMGJLFMO()
	{
		Transform transform = BDGBLFKONHI(LPLAPHFKGHB.transform, "CameraRoot");
		if (!(transform == null))
		{
			KKDPCNKOEHF = transform.gameObject;
			transform.transform.localPosition = Vector3.zero;
			transform.transform.localRotation = Quaternion.identity;
			transform.transform.localScale = Vector3.one;
			CinemachineVirtualCamera[] componentsInChildren = KKDPCNKOEHF.GetComponentsInChildren<CinemachineVirtualCamera>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}
	}

	public void MANDJJAKHKB(uint JFDBEBMJNEE, List<JJMMCMGCCEC> POLKCBGIENI, AVG3DCommand_Selection.DGEEGGHFGMI NHMGDCAIBCG = AVG3DCommand_Selection.DGEEGGHFGMI.SideOption)
	{
		GLINDPOMLIC.set_Item(JFDBEBMJNEE, GLNFIPIEPAL(NHMGDCAIBCG));
		List<CGOOJLLCNAG> list = new List<CGOOJLLCNAG>();
		using (List<JJMMCMGCCEC>.Enumerator enumerator = POLKCBGIENI.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				OPJLPBIKCKH CS_0024_003C_003E8__locals5 = new OPJLPBIKCKH();
				CS_0024_003C_003E8__locals5.furnitureInteractData = enumerator.Current;
				list.Add(new CGOOJLLCNAG(CS_0024_003C_003E8__locals5.furnitureInteractData.JCKKEMPFJOB, () =>
				{
					if (AVG3DMainSystem.IMEHFOJFKKB.AFCNKFAELJK.IBLHFEPPAHI.MetaData != null)
					{
						AVG3DMainSystem.IMEHFOJFKKB.AFCNKFAELJK.IBLHFEPPAHI.MetaData.JAGIHOMJNHF(() =>
						{
							CS_0024_003C_003E8__locals5.furnitureInteractData.LFOBCGNGCPB();
						});
					}
					AVG3DMainSystem.IMEHFOJFKKB.ALDDGIOOJEO();
				}, CS_0024_003C_003E8__locals5.furnitureInteractData.CMDEJGAGEPA, CS_0024_003C_003E8__locals5.furnitureInteractData.DGHHDPMHDAG));
			}
		}
		ACACEPEOFMG.set_Item(JFDBEBMJNEE, list);
		DBPAGMLPFEP(JFDBEBMJNEE);
	}

	internal void GEDOGGFHLAK()
	{
		DEKKCFENEHO();
		DBGAODACANG = null;
		HCEGEKOJNNH = null;
		KKDPCNKOEHF = null;
		KJDJDABADOF = null;
		OBMLHAKFKBF = null;
		IHPNHCKCDAC = null;
		PGCABOHGPFI = null;
		DAHOHLFJBON = null;
		if (LPLAPHFKGHB != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(LPLAPHFKGHB);
		}
		LPLAPHFKGHB = null;
		OIBEGEKOHPE();
	}

	[CompilerGenerated]
	private void CPAKPIGLBKH(object BPHHALPPCME)
	{
		JCIMFBIIPOG = null;
		foreach (KeyValuePair<PlayableDirector, AVG3DCharacterManager.NMHEAHMIGMN> item in OMJKKCCEFPB)
		{
			item.Key.Pause();
			GameObject gameObject = JIPOHBMMHEL(item.Value.ECKIOIOPFIB);
			if (gameObject != null)
			{
				gameObject.GetComponent<Animator>().enabled = false;
			}
		}
	}

	private void PMGKPICJKKJ()
	{
		Transform transform = BDGBLFKONHI(LPLAPHFKGHB.transform, "CharacterRoot");
		if (transform == null)
		{
			return;
		}
		DBGAODACANG = transform.gameObject;
		transform.transform.localPosition = Vector3.zero;
		transform.transform.localRotation = Quaternion.identity;
		transform.transform.localScale = Vector3.one;
		foreach (Transform item in DBGAODACANG.transform)
		{
			FJDEOMAHOMM.set_Item(item.transform.name.KBPCOLMMOPB(), item.position);
		}
	}

	private bool HJMGJJCPCKL(uint GLMHFKJLMDP, uint GLMELCHINHI, NKPEAEEOLKI LBBODALDDDM, HBNAENDIDKG FHGMPJGHKJF)
	{
		LCHDKBLOANB CS_0024_003C_003E8__locals16 = new LCHDKBLOANB();
		CS_0024_003C_003E8__locals16._003C_003E4__this = this;
		CS_0024_003C_003E8__locals16.gunId = GLMHFKJLMDP;
		string text;
		if (LBBODALDDDM.LNMPALMMDAP)
		{
			text = LKPKEOCIFAI.EDNMADKKMCG.GetDataById(CS_0024_003C_003E8__locals16.gunId)?.KDOFGHLOOCC ?? "";
		}
		else if (FHGMPJGHKJF != null)
		{
			text = FHGMPJGHKJF.OIHEGFCFBPG;
		}
		else
		{
			OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(GLMELCHINHI);
			if (dataById == null)
			{
				LoggerHelper.Error($"[AVG3D] gunId={CS_0024_003C_003E8__locals16.gunId}, clothId={GLMELCHINHI} 找不到 clothesData");
				return false;
			}
			text = HOMJKCMHFCE.NMLFEMACNPN(dataById.DHHOFLAJEIH)?.OIHEGFCFBPG ?? "";
		}
		if (string.IsNullOrEmpty(text))
		{
			LoggerHelper.Error($"[AVG3D] gunId={CS_0024_003C_003E8__locals16.gunId} 无法解析模型名");
			return false;
		}
		CS_0024_003C_003E8__locals16.parent = DBGAODACANG.transform.Find(JHDKHDOJBJN(CS_0024_003C_003E8__locals16.gunId).ToString());
		Action<string, UnityEngine.Object, object> jJKNCOLEFOO = (string s, UnityEngine.Object o, object arg3) =>
		{
			if (o == null || !CS_0024_003C_003E8__locals16._003C_003E4__this.CEGLHPJPGDC)
			{
				CS_0024_003C_003E8__locals16._003C_003E4__this.OMMELKJIJKM();
			}
			else
			{
				GameObject gameObject = o as GameObject;
				gameObject.transform.SetParent(CS_0024_003C_003E8__locals16.parent);
				gameObject.transform.localPosition = Vector3.zero;
				gameObject.transform.localRotation = Quaternion.identity;
				LODCustomGroup component = gameObject.GetComponent<LODCustomGroup>();
				component?.FMIGCLBEFLP(0, BOGLNCMNGGG: false);
				component?.FOILKELLMPC(0);
				OCPKOJOMJJE.IBHLNCGFODE(gameObject, KBEBLHEANKM.HFBHJCMDEBI, DEGIKJNDPNE: true);
				GPDCPOHFKPD gPDCPOHFKPD = new GPDCPOHFKPD
				{
					GHOANJEJADK = CS_0024_003C_003E8__locals16.gunId,
					LLJMDMEOLKJ = gameObject
				};
				gPDCPOHFKPD.CDGBJPIFIIN(CS_0024_003C_003E8__locals16.parent);
				gPDCPOHFKPD.JILAOJOCHLL(CS_0024_003C_003E8__locals16._003C_003E4__this);
				gPDCPOHFKPD.DJEADODEMPN(CS_0024_003C_003E8__locals16._003C_003E4__this.HPPLELFEEAN, 0, CS_0024_003C_003E8__locals16._003C_003E4__this.HGLCEGCFIDG);
				CS_0024_003C_003E8__locals16._003C_003E4__this.NILFJEBFDDF(gPDCPOHFKPD);
			}
		};
		if (LBBODALDDDM.LNMPALMMDAP)
		{
			Singleton<JIHMNDGPNMF>.Instance.ONENFGKCKEF(text, jJKNCOLEFOO);
		}
		else
		{
			Singleton<JIHMNDGPNMF>.Instance.EOHFFFHFAKI(text, jJKNCOLEFOO);
		}
		return true;
	}

	private void NCJGPCPONEH(PlayableDirector KIGJDEBCEIE, AnimationTrack EBOOMEMFKOE)
	{
		float num = DHMJJGDJHJC(KIGJDEBCEIE);
		List<TimelineClip> list = new List<TimelineClip>();
		TimelineClip timelineClip = null;
		foreach (TimelineClip clip in EBOOMEMFKOE.GetClips())
		{
			if (clip.start >= (double)num || clip.end <= (double)num)
			{
				list.Add(clip);
			}
			else if (clip.end > (double)num)
			{
				if (timelineClip != null)
				{
					list.Add(timelineClip);
				}
				timelineClip = clip;
				clip.blendInCurveMode = TimelineClip.BlendCurveMode.Auto;
				clip.blendOutCurveMode = TimelineClip.BlendCurveMode.Auto;
				clip.easeInDuration = 0.0;
				clip.duration = (double)num - clip.start + 0.30000001192092896;
				if (clip.asset is AnimationPlayableAsset animationPlayableAsset)
				{
					animationPlayableAsset.loop = AnimationPlayableAsset.LoopMode.On;
				}
				DJDDCCODKNM = 0.30000001192092896;
				clip.easeOutDuration = 0.30000001192092896;
			}
		}
		foreach (TimelineClip item in list)
		{
			EBOOMEMFKOE.DeleteClip(item);
		}
	}

	public BIMHIAPDNGO(uint KANBFHACCCK, PHBOCIGOKEC IKBICKDANDO = null)
	{
		BJHIGAPDGBP = KANBFHACCCK;
		AEMNNNLIDJP = LKPKEOCIFAI.GOLJKKHFKPG.GetDataById(KANBFHACCCK);
		BPOBEPCMNIC = JKGACNJEDDG(AEMNNNLIDJP);
		if (string.IsNullOrEmpty(BPOBEPCMNIC))
		{
			LoggerHelper.Error($"{KANBFHACCCK} - Cannot read Avg3DPlot.PlotId ");
			switch (KANBFHACCCK)
			{
			case 3030102u:
				BPOBEPCMNIC = "L00104";
				break;
			case 10340104u:
				BPOBEPCMNIC = "L00105";
				break;
			}
		}
		BOAFMNBAFLG = ((IKBICKDANDO == null) ? new PHBOCIGOKEC() : IKBICKDANDO);
	}

	public bool LNCNFHAEDLM(string AIFDMEKCIKB)
	{
		return FAFMEAMMPOF.Contains(AIFDMEKCIKB);
	}

	private void IAKJAGFEHPC()
	{
		if (AEMNNNLIDJP != null)
		{
			foreach (KeyValuePair<uint, uint> item in AEMNNNLIDJP.HICCGMJOEAA)
			{
				uint num = IOGKHGNAGDF(item.Key);
				uint num2 = item.Value;
				if (num2 == 0 && !OKPKMGEMDLE(num))
				{
					EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(num);
					if (eOICOPLMKAL == null)
					{
						LoggerHelper.Error($"AVG3D MetaData FileName: {BPOBEPCMNIC}, gunId: {num}, lobbyRoomGun=null, clothId=0.");
						continue;
					}
					num2 = eOICOPLMKAL.DECHLBKEAOK;
				}
				HAHMCBCDGPL.set_Item(num, new NKPEAEEOLKI(num, num2));
			}
		}
		foreach (NKPEAEEOLKI item2 in DCDMMPLMFDK)
		{
			if (item2.EAMMGDANNBK != null)
			{
				CLCMPJMOCKG.set_Item(item2.GLMHFKJLMDP, item2.EAMMGDANNBK);
			}
			else
			{
				HAHMCBCDGPL.set_Item(item2.GLMHFKJLMDP, item2);
			}
		}
		if (DBGAODACANG == null)
		{
			PMGKPICJKKJ();
		}
		bool flag = LobbyHelper.OKCKBGDBJJG();
		List<uint> list = new List<uint>();
		foreach (KeyValuePair<uint, NKPEAEEOLKI> item3 in HAHMCBCDGPL)
		{
			uint gLMHFKJLMDP = item3.Value.GLMHFKJLMDP;
			uint gLMELCHINHI = item3.Value.GLMELCHINHI;
			HBNAENDIDKG hBNAENDIDKG = null;
			if (item3.Value.JICDDPLNENP)
			{
				EOICOPLMKAL eOICOPLMKAL2 = new EOICOPLMKAL();
				eOICOPLMKAL2.PKBKGFGNFBL(gLMHFKJLMDP);
				eOICOPLMKAL2.KPJMPKBBDDP(gLMELCHINHI);
				hBNAENDIDKG = LKPKEOCIFAI.BFDPMJGGGML.GetDataById(eOICOPLMKAL2.FFHKAFDGNAD.EIAGDLKHAPI, ignoreEmpty: true);
			}
			if (flag)
			{
				bool flag2 = AEMNNNLIDJP?.EIPABHBOBCJ?.Contains(gLMHFKJLMDP) ?? false;
				FABJCMHDBFF gunModelManager = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager;
				Transform nMMILDIJDLE = DBGAODACANG.transform.Find(JHDKHDOJBJN(gLMHFKJLMDP).ToString());
				uint num3 = gLMELCHINHI;
				Action<GPDCPOHFKPD> action = NILFJEBFDDF;
				gunModelManager.FJAPGKIPHLB(FGGOFDJBDKM: IDCDOBMGOKG + BJHIGAPDGBP, EBJJJMIADAP: action, IBGDHGAEIGC: false, OGDLOCNGFKM: true, GLMELCHINHI: num3, FHGMPJGHKJF: hBNAENDIDKG, OMMCDCHEIBA: item3.Value.LNMPALMMDAP, IHPGBEIMPGG: BMBAMAFMGMP.AVG, GLMHFKJLMDP: gLMHFKJLMDP, NMMILDIJDLE: nMMILDIJDLE, GHBFIPLHELO: 0u, OPADFCOKLIM: default, LLKOLAIIBDB: default, IICBFEDAKPH: item3.Value.IICBFEDAKPH, BDLNFNCOEOI: true, CPAOMMBKNGN: EMHLEDFNBBD, MHICLHFDHOB: !flag2).JILAOJOCHLL(this);
			}
			else if (!HJMGJJCPCKL(gLMHFKJLMDP, gLMELCHINHI, item3.Value, hBNAENDIDKG))
			{
				list.Add(gLMHFKJLMDP);
			}
		}
		foreach (uint item4 in list)
		{
			HAHMCBCDGPL.Remove(item4);
		}
		if (HAHMCBCDGPL.Count == 0)
		{
			OMMELKJIJKM();
		}
	}

	internal void JPEMIKGBOKK()
	{
		OEHLGLMHHNK.Clear();
		LFGLJCENJMH.Clear();
		FDFAKKIPDKH.Clear();
		HPBNJMMAPLB = 0u;
		BJHNEMNIFEK.Clear();
		NLFDFDNALFF = 0u;
		ACACEPEOFMG.Clear();
		EKABAHFOLEE.Clear();
		GLINDPOMLIC.Clear();
	}

	internal void JIDCBPCPNDJ()
	{
		AGBEKLOGCKA = null;
		DIOEBKHCPJC = null;
		JFPLKKFDFMI = null;
		MLEIPFMHPAF = 20u;
		APGHCIACPMD = null;
	}

	public void BFPJPBOBCBI()
	{
		KODNHBNLAGM.Clear();
		OANFBAIBONJ.Clear();
	}

	public Dictionary<uint, GameObject> FPIBGBDCCNM()
	{
		if (BKBDAJIKDND != null)
		{
			LBPLEANIOCH.set_Item("Commander", BKBDAJIKDND);
			LBPLEANIOCH.set_Item("CommanderMale", BKBDAJIKDND);
			LBPLEANIOCH.set_Item("CommanderFemale", BKBDAJIKDND);
		}
		if (CBLHGECALJF != null)
		{
			LBPLEANIOCH.set_Item("CommanderNeutral", CBLHGECALJF);
		}
		GameObject gameObject = null;
		foreach (KeyValuePair<uint, GPDCPOHFKPD> item in CLCMPJMOCKG)
		{
			if (item.Value != null && !item.Value.BFNOJBBAEOP && item.Value.LLJMDMEOLKJ != null)
			{
				gameObject = item.Value.LLJMDMEOLKJ;
				JFOIGFFMGCL.set_Item(item.Key, gameObject);
				LBPLEANIOCH.set_Item(PIMONAKJDED(item.Value.LLJMDMEOLKJ.name).ToLower(), gameObject);
			}
		}
		foreach (KeyValuePair<uint, GPDCPOHFKPD> item2 in MCALOIJPCGM)
		{
			if (item2.Value != null && !item2.Value.BFNOJBBAEOP && item2.Value.LLJMDMEOLKJ != null)
			{
				gameObject = item2.Value.LLJMDMEOLKJ;
				JFOIGFFMGCL.set_Item(item2.Key, gameObject);
				LBPLEANIOCH.set_Item(PIMONAKJDED(item2.Value.LLJMDMEOLKJ.name).ToLower(), gameObject);
			}
		}
		return JFOIGFFMGCL;
	}

	[CompilerGenerated]
	private void NNKAINGCGAO(string ILNNHDBMNMF, UnityEngine.Object BPHHALPPCME, object KBPOAHCNKOE)
	{
		if (!CEGLHPJPGDC)
		{
			if (BPHHALPPCME != null)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(BPHHALPPCME as GameObject);
			}
			return;
		}
		BKBDAJIKDND = BPHHALPPCME as GameObject;
		BKBDAJIKDND.KJKHOEOBEPE(JLDANEKNAAH: false);
		LODCustomGroup component = BKBDAJIKDND.GetComponent<LODCustomGroup>();
		if (component != null)
		{
			component.EnableIfUsedforShadow = (int lod) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xCF*/;
			};
			component.FMIGCLBEFLP(0, BOGLNCMNGGG: false);
			component.FOILKELLMPC(0);
			PDJIJCBFNHM.ILIFIPLCMDL(component);
		}
		foreach (Transform item in BKBDAJIKDND.transform.KOBFMKENBEE())
		{
			item.gameObject.layer = KBEBLHEANKM.HFBHJCMDEBI;
		}
		CharacterController component2 = BKBDAJIKDND.GetComponent<CharacterController>();
		if (component2 != null)
		{
			component2.enabled = false;
		}
		GrounderIK component3 = BKBDAJIKDND.GetComponent<GrounderIK>();
		if (component3 != null)
		{
			component3.enabled = false;
		}
		LegIK[] components = BKBDAJIKDND.GetComponents<LegIK>();
		foreach (LegIK legIK in components)
		{
			if (legIK != null)
			{
				legIK.enabled = false;
			}
		}
		LobbyCharacterController component4 = BKBDAJIKDND.GetComponent<LobbyCharacterController>();
		if (component4 != null)
		{
			component4.enabled = false;
		}
		if (PGCABOHGPFI != null)
		{
			BKBDAJIKDND.transform.SetParent(PGCABOHGPFI.transform);
		}
		BKBDAJIKDND.transform.localPosition = Vector3.zero;
		BKBDAJIKDND.transform.localRotation = Quaternion.identity;
		BKBDAJIKDND.transform.localScale = Vector3.one;
		KOMLCPIJOGN = false;
		JEHDGKCPBPM();
	}

	public uint JHDKHDOJBJN(uint GLMHFKJLMDP)
	{
		if (!LPBLMFOHMJK(GLMHFKJLMDP))
		{
			return GLMHFKJLMDP;
		}
		return Singleton<JPNCPBHPNLA>.Instance.BPJJMLIGAJI(GLMHFKJLMDP)?.BJHIGAPDGBP ?? 0;
	}

	private void OPKBFCPGMPB()
	{
		if (KOMLCPIJOGN || PGCABOHGPFI == null || BKBDAJIKDND != null)
		{
			return;
		}
		string cLPIBAHMDDP = "CommanderMale";
		if (Singleton<AccountNetCmdHandler>.Instance != null)
		{
			cLPIBAHMDDP = ((Singleton<AccountNetCmdHandler>.Instance.INKHHLBJPNH() == CKAPHICAFCE.Male) ? "CommanderMale" : "CommanderFemale");
		}
		KOMLCPIJOGN = true;
		Singleton<JIHMNDGPNMF>.Instance.LDPOLOBFHJO(cLPIBAHMDDP, (string ILNNHDBMNMF, UnityEngine.Object BPHHALPPCME, object KBPOAHCNKOE) =>
		{
			if (!CEGLHPJPGDC)
			{
				if (BPHHALPPCME != null)
				{
					Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(BPHHALPPCME as GameObject);
				}
			}
			else
			{
				BKBDAJIKDND = BPHHALPPCME as GameObject;
				BKBDAJIKDND.KJKHOEOBEPE(JLDANEKNAAH: false);
				LODCustomGroup component = BKBDAJIKDND.GetComponent<LODCustomGroup>();
				if (component != null)
				{
					component.EnableIfUsedforShadow = (int lod) =>
					{
						if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						/*Error near IL_0002: Unknown opcode: 0xCF*/;
					};
					component.FMIGCLBEFLP(0, BOGLNCMNGGG: false);
					component.FOILKELLMPC(0);
					PDJIJCBFNHM.ILIFIPLCMDL(component);
				}
				foreach (Transform item in BKBDAJIKDND.transform.KOBFMKENBEE())
				{
					item.gameObject.layer = KBEBLHEANKM.HFBHJCMDEBI;
				}
				CharacterController component2 = BKBDAJIKDND.GetComponent<CharacterController>();
				if (component2 != null)
				{
					component2.enabled = false;
				}
				GrounderIK component3 = BKBDAJIKDND.GetComponent<GrounderIK>();
				if (component3 != null)
				{
					component3.enabled = false;
				}
				LegIK[] components = BKBDAJIKDND.GetComponents<LegIK>();
				foreach (LegIK legIK in components)
				{
					if (legIK != null)
					{
						legIK.enabled = false;
					}
				}
				LobbyCharacterController component4 = BKBDAJIKDND.GetComponent<LobbyCharacterController>();
				if (component4 != null)
				{
					component4.enabled = false;
				}
				if (PGCABOHGPFI != null)
				{
					BKBDAJIKDND.transform.SetParent(PGCABOHGPFI.transform);
				}
				BKBDAJIKDND.transform.localPosition = Vector3.zero;
				BKBDAJIKDND.transform.localRotation = Quaternion.identity;
				BKBDAJIKDND.transform.localScale = Vector3.one;
				KOMLCPIJOGN = false;
				JEHDGKCPBPM();
			}
		});
	}

	private Transform BDGBLFKONHI(Transform PPJGFEAOAKE, string AHEIGFLMOBP)
	{
		Transform transform = PPJGFEAOAKE.Find(AHEIGFLMOBP);
		if (transform == null)
		{
			LoggerHelper.Info("[AVG3D] GetOrCreateChild " + AHEIGFLMOBP + " == null.");
			transform = new GameObject(AHEIGFLMOBP).transform;
			transform.SetParent(PPJGFEAOAKE, worldPositionStays: false);
		}
		return transform;
	}

	public void GKAKGENMOGH(List<GMIDAFLJADB> HLOEDDODAJJ)
	{
		foreach (GMIDAFLJADB item in HLOEDDODAJJ)
		{
			FBHBKJPDNOE.set_Item(item.CJHHMFPOHGD, item);
		}
	}

	public void OMOFLMAEAOG(List<string> LLPEAOKBAJF)
	{
		CMEDBDCEEEI = LLPEAOKBAJF.ToList();
	}

	private void KJACNNPKGKB()
	{
		if (DBGAODACANG == null)
		{
			PMGKPICJKKJ();
		}
		CJGGOHGIGDJ();
	}

	public void JNGEEGEOFCI()
	{
		if (JCIMFBIIPOG != null)
		{
			JCIMFBIIPOG.OFCHJEBIIKP();
			JCIMFBIIPOG = null;
		}
		foreach (KeyValuePair<PlayableDirector, AVG3DCharacterManager.NMHEAHMIGMN> item in OMJKKCCEFPB)
		{
			item.Key.Resume();
			GameObject gameObject = JIPOHBMMHEL(item.Value.ECKIOIOPFIB);
			if (gameObject != null)
			{
				gameObject.GetComponent<Animator>().enabled = true;
			}
		}
	}

	public void FAGNLEEIMHG(bool MDGMOALONOI)
	{
		foreach (KeyValuePair<uint, GPDCPOHFKPD> item in MCALOIJPCGM)
		{
			if (item.Value != null)
			{
				item.Value.DJEADODEMPN(MDGMOALONOI, 0, HGLCEGCFIDG);
			}
		}
		foreach (KeyValuePair<uint, GPDCPOHFKPD> item2 in CLCMPJMOCKG)
		{
			if (item2.Value != null)
			{
				item2.Value.DJEADODEMPN(MDGMOALONOI, 0, HGLCEGCFIDG);
			}
		}
	}

	public void MNIMGAGOEHJ(List<uint> LFJAMJPIMDK)
	{
		BJHNEMNIFEK = LFJAMJPIMDK;
	}

	public void CDIEPHMJOCM(Dictionary<int, string> KPFJEIEMFIM)
	{
		if (EKABAHFOLEE.Count == 0 || NLFDFDNALFF >= EKABAHFOLEE.Count)
		{
			return;
		}
		List<GDLAKOLCFKA.CAFDPJGAALG> list = NPFFJOHJHOD;
		for (int i = 0; i < list.Count; i++)
		{
			int key = i;
			if (KPFJEIEMFIM.ContainsKey(key))
			{
				if (MDOBHPAOEME == AVG3DSelectionManager.LHPPDBPLIOO.SideOption)
				{
					(list.get_Item(i) as CAANIMCHMAK.POGHCOJHGON).EFAOABPGIJN = KPFJEIEMFIM.get_Item(key);
				}
				else if (MDOBHPAOEME == AVG3DSelectionManager.LHPPDBPLIOO.KeyChoice)
				{
					(list.get_Item(i) as JCDIBFCJHKA.PAPAEAHBNMD).EFAOABPGIJN = KPFJEIEMFIM.get_Item(key);
				}
			}
		}
	}

	public Vector3 DAEACBMHAMN(uint GLMHFKJLMDP)
	{
		Transform transform = DKKPHINOAAI.transform.Find("CharacterRoot");
		if (transform == null)
		{
			return Vector3.zero;
		}
		Matrix4x4 inverse = Matrix4x4.TRS(transform.localPosition, transform.localRotation, transform.localScale).inverse;
		foreach (Transform item in transform)
		{
			if (item.name.KBPCOLMMOPB() == GLMHFKJLMDP)
			{
				Vector3 localPosition = item.localPosition;
				Vector3 point = inverse.MultiplyPoint3x4(localPosition);
				Matrix4x4 matrix4x = Matrix4x4.TRS(BOAFMNBAFLG.OPADFCOKLIM, BOAFMNBAFLG.LLKOLAIIBDB, BOAFMNBAFLG.NLEPJEHDPIN);
				if (BOAFMNBAFLG.GNLHCNJHMHL)
				{
					matrix4x = Matrix4x4.TRS(DKKPHINOAAI.transform.position, DKKPHINOAAI.transform.rotation, DKKPHINOAAI.transform.localScale);
				}
				return matrix4x.MultiplyPoint3x4(point);
			}
		}
		return Vector3.zero;
	}

	public void CFHGBHAACBC(List<NKPEAEEOLKI> HHPPKDKALPG)
	{
		DCDMMPLMFDK = HHPPKDKALPG;
	}

	public void KKANCHCDGGO(string DDDBJCFCICI)
	{
		CMEDBDCEEEI.Add(DDDBJCFCICI);
	}

	public void EHLOPKCFFIF(GPDCPOHFKPD BPHHALPPCME)
	{
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB == null || MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunNpcManager == null || BPHHALPPCME == null || BPHHALPPCME.LLJMDMEOLKJ == null || !BPHHALPPCME.OKPKMGEMDLE || BPHHALPPCME.GHOANJEJADK != LKPKEOCIFAI.IHMIGPPBMCB.DKDGEHJJHBO)
		{
			return;
		}
		RepeatedField<uint> repeatedField = Singleton<ELCLECKEIGP>.Instance.MDKMJFGKKPK.DPOFEFNKBDA;
		if (!FNKFAKOELEB.TryGetValue(BPHHALPPCME.GHOANJEJADK, out var value))
		{
			value = new List<GameObject>();
			FNKFAKOELEB.Add(BPHHALPPCME.GHOANJEJADK, value);
		}
		for (int i = 0; i < repeatedField.Count; i++)
		{
			if (i < value.Count && value.get_Item(i) != null)
			{
				value.get_Item(i).KJKHOEOBEPE(JLDANEKNAAH: false);
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunNpcManager.KKIEHJJHGON(value.get_Item(i));
				value.set_Item(i, (GameObject)null);
			}
			uint num = repeatedField[i];
			if (num == 0)
			{
				continue;
			}
			EGOAJDKJOJL dataById = LKPKEOCIFAI.AGPBDGPDJKH.GetDataById(num);
			if (dataById == null)
			{
				continue;
			}
			Transform head = BPHHALPPCME.LLJMDMEOLKJ.GetComponentInChildren<ModelBonesGroup>().Head;
			if (!(head == null))
			{
				while (value.Count <= i)
				{
					value.Add(null);
				}
				GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.DHEMOHEABAG(dataById.MJFBLBIJOFG);
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunNpcManager.LBJGHCCDLCI(gameObject, head, i);
				value.set_Item(i, gameObject);
			}
		}
	}

	[CompilerGenerated]
	private void KGIBNCEPLAF(string ILNNHDBMNMF, UnityEngine.Object BPHHALPPCME, object KBPOAHCNKOE)
	{
		LoggerHelper.Info("AVG3D AVG3DPrefabData LoadAvgPrefab:" + BPOBEPCMNIC + " loaded finish");
		if (!CEGLHPJPGDC)
		{
			if (BPHHALPPCME != null)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(BPHHALPPCME as GameObject);
			}
			return;
		}
		LPLAPHFKGHB = (GameObject)BPHHALPPCME;
		if (LPLAPHFKGHB == null)
		{
			LoggerHelper.Error("AVG3D AVG3DPrefabData LoadAvgPrefab:" + BPOBEPCMNIC + " loaded ERROR");
			return;
		}
		LPLAPHFKGHB.name = BPOBEPCMNIC;
		if (BOAFMNBAFLG.PPJGFEAOAKE != null)
		{
			LPLAPHFKGHB.transform.SetParent(BOAFMNBAFLG.PPJGFEAOAKE);
		}
		if (!BOAFMNBAFLG.GNLHCNJHMHL || BOAFMNBAFLG.OPADFCOKLIM != Vector3.zero)
		{
			LPLAPHFKGHB.transform.position = BOAFMNBAFLG.OPADFCOKLIM;
			LPLAPHFKGHB.transform.rotation = BOAFMNBAFLG.LLKOLAIIBDB;
			LPLAPHFKGHB.transform.localScale = BOAFMNBAFLG.NLEPJEHDPIN;
		}
		LPLAPHFKGHB.SetActive(value: true);
		PMGKPICJKKJ();
		IOEACFBIPMC();
		PJJCLNLNNAD(KCNCLIHDLKJ);
		JBJCCHKAIHF();
		JLIHDNLNNME(KCNCLIHDLKJ);
		CPGCNEHKFHB();
		IJBKBIBDFJG();
		EKDJNFGKAIO();
		LOLPMGJLFMO();
		EGEIFIHCGJA();
		NCEIDBLDJJC();
	}

	public bool BDEFAALCOIE()
	{
		if (DBGAODACANG == null)
		{
			LoggerHelper.Info("AVG3DMetaData CheckAllModelInCharacterRoot CharacterRoot == null.");
			return false;
		}
		foreach (Transform item in DBGAODACANG.transform)
		{
			Renderer[] componentsInChildren = item.GetComponentsInChildren<SkinnedMeshRenderer>();
			if (componentsInChildren.Length == 0)
			{
				return false;
			}
		}
		return true;
	}

	internal void CEOAIAGKGJL()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.ChangeMaylingChooseInterTypes, DDANHGPLMAE);
	}

	internal void MJGACLOPFJE()
	{
		JANLOIPDOJK = null;
		LLILKIDCGFB = false;
		HKGKEIGELAC = new Dictionary<string, DCHOHJHIGOA>();
	}

	public void NIJCKENBIHJ()
	{
		if (GCAEECLLDMD)
		{
			if (JCIMFBIIPOG != null)
			{
				JCIMFBIIPOG.OFCHJEBIIKP();
			}
			JCIMFBIIPOG = null;
			LIFDKEIMIAE = false;
			CEGLHPJPGDC = false;
			JAHCDHJCNAE = "";
			LBPLEANIOCH.Clear();
			JFOIGFFMGCL.Clear();
			FLGPCDELOBM.Clear();
			GGNCLOANMIA.Clear();
			MJGACLOPFJE();
			NOHAMMMJPCM();
			KKPONINDHCB();
			OMDBAAADCJL();
			OPGELEINKKO();
			GEDOGGFHLAK();
			FGIFPAPGGJB();
			return;
		}
		if (JCIMFBIIPOG != null)
		{
			JCIMFBIIPOG.OFCHJEBIIKP();
		}
		JCIMFBIIPOG = null;
		LIFDKEIMIAE = false;
		CEGLHPJPGDC = false;
		JAHCDHJCNAE = "";
		LBPLEANIOCH.Clear();
		JFOIGFFMGCL.Clear();
		FLGPCDELOBM.Clear();
		GGNCLOANMIA.Clear();
		MJGACLOPFJE();
		NOHAMMMJPCM();
		KKPONINDHCB();
		OMDBAAADCJL();
		GCLFBGJKDKK();
		JPEMIKGBOKK();
		JIDCBPCPNDJ();
		OPGELEINKKO();
		GEDOGGFHLAK();
		FGIFPAPGGJB();
	}

	private void GGICOCBJBCL()
	{
		KLOJHPLGENB.Clear();
	}

	public BIMHIAPDNGO(List<uint> JAMBFJILCAB, PHBOCIGOKEC IKBICKDANDO = null)
	{
		LGBDOLHEMDN = JAMBFJILCAB;
		foreach (uint item in JAMBFJILCAB)
		{
			LOAFHNPIJMJ dataById = LKPKEOCIFAI.GOLJKKHFKPG.GetDataById(item);
			EFGCAIFJDNM.Add(dataById);
			ANDHHGJPLDK.Add(JKGACNJEDDG(dataById));
		}
		BJHIGAPDGBP = LGBDOLHEMDN.get_Item(0);
		AEMNNNLIDJP = EFGCAIFJDNM.get_Item(0);
		BPOBEPCMNIC = ANDHHGJPLDK.get_Item(0);
		BOAFMNBAFLG = ((IKBICKDANDO == null) ? new PHBOCIGOKEC() : IKBICKDANDO);
	}

	public void JAGIHOMJNHF(Action JGMLHLFPPIF)
	{
		DIOEBKHCPJC = JGMLHLFPPIF;
	}

	private void HEBMHKLNMNH()
	{
		string lJOKKHADJFE = FKJLMABNILC.HPBLDDJAHLP(BPOBEPCMNIC);
		Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(lJOKKHADJFE, (string ILNNHDBMNMF, UnityEngine.Object BPHHALPPCME, object KBPOAHCNKOE) =>
		{
			LoggerHelper.Info("AVG3D AVG3DPrefabData LoadAvgPrefab:" + BPOBEPCMNIC + " loaded finish");
			if (!CEGLHPJPGDC)
			{
				if (BPHHALPPCME != null)
				{
					Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(BPHHALPPCME as GameObject);
				}
			}
			else
			{
				LPLAPHFKGHB = (GameObject)BPHHALPPCME;
				if (LPLAPHFKGHB == null)
				{
					LoggerHelper.Error("AVG3D AVG3DPrefabData LoadAvgPrefab:" + BPOBEPCMNIC + " loaded ERROR");
				}
				else
				{
					LPLAPHFKGHB.name = BPOBEPCMNIC;
					if (BOAFMNBAFLG.PPJGFEAOAKE != null)
					{
						LPLAPHFKGHB.transform.SetParent(BOAFMNBAFLG.PPJGFEAOAKE);
					}
					if (!BOAFMNBAFLG.GNLHCNJHMHL || BOAFMNBAFLG.OPADFCOKLIM != Vector3.zero)
					{
						LPLAPHFKGHB.transform.position = BOAFMNBAFLG.OPADFCOKLIM;
						LPLAPHFKGHB.transform.rotation = BOAFMNBAFLG.LLKOLAIIBDB;
						LPLAPHFKGHB.transform.localScale = BOAFMNBAFLG.NLEPJEHDPIN;
					}
					LPLAPHFKGHB.SetActive(value: true);
					PMGKPICJKKJ();
					IOEACFBIPMC();
					PJJCLNLNNAD(KCNCLIHDLKJ);
					JBJCCHKAIHF();
					JLIHDNLNNME(KCNCLIHDLKJ);
					CPGCNEHKFHB();
					IJBKBIBDFJG();
					EKDJNFGKAIO();
					LOLPMGJLFMO();
					EGEIFIHCGJA();
					NCEIDBLDJJC();
				}
			}
		});
	}

	private void IOEACFBIPMC()
	{
		if (DBGAODACANG == null || !LEPHAKAHIEA)
		{
			return;
		}
		List<uint> list = new List<uint>();
		foreach (NKPEAEEOLKI item in DCDMMPLMFDK)
		{
			if (item.EAMMGDANNBK != null && !list.Contains(item.GLMHFKJLMDP))
			{
				list.Add(item.GLMHFKJLMDP);
			}
		}
		if (AEMNNNLIDJP != null)
		{
			foreach (KeyValuePair<uint, uint> item2 in AEMNNNLIDJP.HICCGMJOEAA)
			{
				uint num = IOGKHGNAGDF(item2.Key);
				if (!list.Contains(num))
				{
					IMEPAAHHLDM(num);
				}
			}
		}
		foreach (NKPEAEEOLKI item3 in DCDMMPLMFDK)
		{
			if (item3.EAMMGDANNBK == null)
			{
				IMEPAAHHLDM(item3.GLMHFKJLMDP);
			}
		}
	}

	public void JLIHDNLNNME(bool JLDANEKNAAH)
	{
		KAIFFCFHMFJ = JLDANEKNAAH;
		if (HCEGEKOJNNH == null)
		{
			Transform transform = BDGBLFKONHI(LPLAPHFKGHB.transform, "ItemRoot");
			if (transform == null)
			{
				return;
			}
			HCEGEKOJNNH = transform.gameObject;
		}
		HCEGEKOJNNH.KJKHOEOBEPE(JLDANEKNAAH && KEMCAABOPPC);
	}

	private void DBPAGMLPFEP(uint JFDBEBMJNEE)
	{
		if (ACACEPEOFMG.Count == 0)
		{
			return;
		}
		List<GDLAKOLCFKA.CAFDPJGAALG> list = new List<GDLAKOLCFKA.CAFDPJGAALG>();
		for (int i = 0; i < PHOIJBLDBPC.Count; i++)
		{
			CGOOJLLCNAG cGOOJLLCNAG = PHOIJBLDBPC.get_Item(i);
			string jCKKEMPFJOB = cGOOJLLCNAG.JCKKEMPFJOB;
			string lFMNMMKHFOL = cGOOJLLCNAG.LFMNMMKHFOL;
			uint kOKKEMABOMA = 0u;
			int ePCCKONNCLD = 0;
			if (MDOBHPAOEME == AVG3DSelectionManager.LHPPDBPLIOO.SideOption)
			{
				list.Add(new CAANIMCHMAK.POGHCOJHGON(i, AVG3DSelectionManager.KPGEJGIDBGC.None, jCKKEMPFJOB, kOKKEMABOMA, ePCCKONNCLD, cGOOJLLCNAG.CMDEJGAGEPA, cGOOJLLCNAG.BAPDIFPPHLH));
			}
			else if (MDOBHPAOEME == AVG3DSelectionManager.LHPPDBPLIOO.KeyChoice)
			{
				list.Add(new JCDIBFCJHKA.PAPAEAHBNMD(i, AVG3DSelectionManager.KPGEJGIDBGC.None, jCKKEMPFJOB, lFMNMMKHFOL, cGOOJLLCNAG.LNHBGBEAHIP));
			}
		}
		EKABAHFOLEE.set_Item(JFDBEBMJNEE, list);
	}

	private void EGEIFIHCGJA()
	{
		Transform transform = BDGBLFKONHI(LPLAPHFKGHB.transform, "TrackRoot");
		if (!(transform == null))
		{
			KJDJDABADOF = transform.gameObject;
			transform.transform.localPosition = Vector3.zero;
			transform.transform.localRotation = Quaternion.identity;
			transform.transform.localScale = Vector3.one;
		}
	}

	public bool FBHDJINEDCI(string AHPOHNGDEHL)
	{
		return BDECJBMAJAC.Contains(AHPOHNGDEHL);
	}

	public void LNMLDFBNBON(uint MLEIPFMHPAF, Action<ALGGFIHAGHD> KDONJLDPMBG)
	{
		this.MLEIPFMHPAF = MLEIPFMHPAF;
		APGHCIACPMD = KDONJLDPMBG;
	}

	public void DFLIMHDEKNK(uint GLMHFKJLMDP)
	{
		HMLNFDLOIMN = false;
		LIFDKEIMIAE = false;
		CEGLHPJPGDC = true;
		uint num = 0u;
		if (AEMNNNLIDJP != null)
		{
			foreach (KeyValuePair<uint, uint> item in AEMNNNLIDJP.HICCGMJOEAA)
			{
				if (item.Key != GLMHFKJLMDP)
				{
					continue;
				}
				num = item.Value;
				if (num == 0)
				{
					EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
					if (eOICOPLMKAL != null)
					{
						num = eOICOPLMKAL.DECHLBKEAOK;
					}
					else
					{
						LoggerHelper.Error($"AVG3D MetaData FileName: {BPOBEPCMNIC}, gunId: {GLMHFKJLMDP}, lobbyRoomGun=null, clothId=0.");
					}
				}
				break;
			}
		}
		if (MCALOIJPCGM.TryGetValue(GLMHFKJLMDP, out var value) && value != null && !value.BFNOJBBAEOP && value.LLJMDMEOLKJ != null)
		{
			value.DJEADODEMPN(BIADIIAIDHG: false);
			value.CJFIKHPDBNM();
			if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB != null && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr != null && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.JCLMCLNMAKE != null)
			{
				value.CDGBJPIFIIN(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.JCLMCLNMAKE.transform);
			}
			if (value.LLJMDMEOLKJ != null)
			{
				LookAtIKFixerLobby component = value.LLJMDMEOLKJ.GetComponent<LookAtIKFixerLobby>();
				if (component != null)
				{
					component.AFMOMHOKFHJ = true;
				}
				LookAtIK component2 = value.LLJMDMEOLKJ.GetComponent<LookAtIK>();
				if (component2 != null)
				{
					component2.solver.target = null;
				}
			}
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.JNCJOOKMONO(IDCDOBMGOKG + BJHIGAPDGBP, value.GHOANJEJADK);
		}
		bool flag = AEMNNNLIDJP?.EIPABHBOBCJ?.Contains(GLMHFKJLMDP) ?? false;
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.FJAPGKIPHLB(BMBAMAFMGMP.AVG, GLMHFKJLMDP, DBGAODACANG.transform.Find(GLMHFKJLMDP.ToString()), 0u, default, default, GLMELCHINHI: num, EBJJJMIADAP: NKEAMIHBFBA, FGGOFDJBDKM: IDCDOBMGOKG + BJHIGAPDGBP, IBGDHGAEIGC: false, OGDLOCNGFKM: true, FHGMPJGHKJF: null, IICBFEDAKPH: false, OMMCDCHEIBA: false, BDLNFNCOEOI: true, CPAOMMBKNGN: EMHLEDFNBBD, MHICLHFDHOB: !flag).JILAOJOCHLL(this);
	}

	private bool KPKKHNNCCEO()
	{
		LoggerHelper.Info("AVG3D IsAllLoaded");
		if (JANLOIPDOJK != null && LPLAPHFKGHB != null && HMLNFDLOIMN)
		{
			LoggerHelper.Info("AVG3D IsAllLoaded true");
			return true;
		}
		LoggerHelper.Info("AVG3D IsAllLoaded false");
		return false;
	}

	public GameObject HNOGMECDACG(string GBKLMOLBCEI)
	{
		if (OMJEDNJEBBN.ContainsKey(GBKLMOLBCEI))
		{
			return OMJEDNJEBBN.get_Item(GBKLMOLBCEI);
		}
		return null;
	}

	public void BLNHJDFAADF(AVG3DCharacterManager.NMHEAHMIGMN BLBAOLKJKLI, bool BNOPMGHLOHL = true, bool IINHHHNKGOE = false)
	{
		if (JGEJNDODHIP.FNGCCMMKDEK(BLBAOLKJKLI.ECKIOIOPFIB) && BLBAOLKJKLI.OMPKIALFHKL == 0)
		{
			if (JGEJNDODHIP.FNGCCMMKDEK(BLBAOLKJKLI.ECKIOIOPFIB))
			{
				LoggerHelper.Error("AVG3D AVG3DMetaData.PrefabData.Anim param.CharacterName is empty.");
			}
			if (BLBAOLKJKLI.OMPKIALFHKL == 0)
			{
				LoggerHelper.Error("AVG3D AVG3DMetaData.PrefabData.Anim param.GunId is 0.");
			}
			return;
		}
		if (!string.IsNullOrEmpty(BLBAOLKJKLI.ECKIOIOPFIB) && !string.IsNullOrEmpty(BLBAOLKJKLI.JIHMJKMMILL) && (!MPBCIHMCLEF.TryGetValue(BLBAOLKJKLI.ECKIOIOPFIB, out var value) || value != BLBAOLKJKLI.JIHMJKMMILL))
		{
			MPBCIHMCLEF.set_Item(BLBAOLKJKLI.ECKIOIOPFIB, BLBAOLKJKLI.JIHMJKMMILL);
			HMNOGEMOGHA.Remove(BLBAOLKJKLI.ECKIOIOPFIB);
		}
		GameObject gameObject = LEEIOFMCJHH(BLBAOLKJKLI);
		if (gameObject == null)
		{
			LoggerHelper.Error("AVG3D AVG3DMetaData.PrefabData.Anim targetPlayableGO == null.");
			return;
		}
		gameObject.KJKHOEOBEPE(JLDANEKNAAH: true);
		PlayableDirector component = gameObject.GetComponent<PlayableDirector>();
		GameObject gameObject2 = JIPOHBMMHEL(BLBAOLKJKLI.ECKIOIOPFIB);
		if (gameObject2 == null)
		{
			LoggerHelper.Info("AVG3D AVG3DMetaData.PrefabData.Anim targetGun == null. " + BLBAOLKJKLI.ECKIOIOPFIB);
			return;
		}
		TimelineAsset fMDMOPMBGMK = LFNIDEBOENI(BLBAOLKJKLI, component);
		AnimationTrack animationTrack = BCDBNEGICMG(BLBAOLKJKLI, fMDMOPMBGMK);
		Animator component2 = gameObject2.GetComponent<Animator>();
		if (component2 != null)
		{
			component.SetGenericBinding(animationTrack, component2);
			if (BLBAOLKJKLI.LNLKCGIIGPE)
			{
				component2.enabled = true;
			}
		}
		CLCLIJHOKID.set_Item(BLBAOLKJKLI.OMPKIALFHKL, new Tuple<string, PlayableDirector, AnimationTrack>(BLBAOLKJKLI.ECKIOIOPFIB, component, animationTrack));
		animationTrack.trackOffset = TrackOffset.ApplyTransformOffsets;
		DGDKHGFEMGD(BLBAOLKJKLI, component, fMDMOPMBGMK, animationTrack, BNOPMGHLOHL, IINHHHNKGOE);
	}

	public void MBFGHMLMNKL()
	{
		foreach (KeyValuePair<uint, GPDCPOHFKPD> item in MCALOIJPCGM)
		{
			if (item.Value != null && !item.Value.BFNOJBBAEOP && !(item.Value.LLJMDMEOLKJ == null) && !(item.Value.LGFMNPMFJMC == null))
			{
				item.Value.LGFMNPMFJMC.enabled = true;
				item.Value.LGFMNPMFJMC.Rebind();
			}
		}
	}

	public GameObject DEOHMFLIEFA()
	{
		string lJOKKHADJFE = FKJLMABNILC.HPBLDDJAHLP(BPOBEPCMNIC);
		DKKPHINOAAI = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<GameObject>(lJOKKHADJFE);
		return DKKPHINOAAI;
	}

	public void KEJBAKJOBOF()
	{
		CEGLHPJPGDC = true;
		LIFDKEIMIAE = false;
		CEOAIAGKGJL();
		HHEBJEANIPA();
		HEBMHKLNMNH();
	}

	private AnimationTrack BCDBNEGICMG(AVG3DCharacterManager.NMHEAHMIGMN BLBAOLKJKLI, TimelineAsset FMDMOPMBGMK)
	{
		string text = "AnimTrack_" + BLBAOLKJKLI.ECKIOIOPFIB;
		foreach (TrackAsset rootTrack in FMDMOPMBGMK.GetRootTracks())
		{
			if (rootTrack is AnimationTrack && rootTrack.name == text)
			{
				return rootTrack as AnimationTrack;
			}
		}
		return FMDMOPMBGMK.CreateTrack<AnimationTrack>(null, text);
	}

	public GameObject BMBGGLBOFAM(uint GLMHFKJLMDP)
	{
		if (JFOIGFFMGCL.ContainsKey(GLMHFKJLMDP) && JFOIGFFMGCL.get_Item(GLMHFKJLMDP) != null)
		{
			return JFOIGFFMGCL.get_Item(GLMHFKJLMDP);
		}
		GameObject gameObject = null;
		GLMHFKJLMDP = IOGKHGNAGDF(GLMHFKJLMDP);
		if (CLCMPJMOCKG.ContainsKey(GLMHFKJLMDP))
		{
			GPDCPOHFKPD gPDCPOHFKPD = CLCMPJMOCKG.get_Item(GLMHFKJLMDP);
			if (gPDCPOHFKPD != null && !gPDCPOHFKPD.BFNOJBBAEOP && gPDCPOHFKPD.LLJMDMEOLKJ != null)
			{
				gameObject = gPDCPOHFKPD.LLJMDMEOLKJ;
				JFOIGFFMGCL.set_Item(GLMHFKJLMDP, gameObject);
			}
			return gameObject;
		}
		if (MCALOIJPCGM.ContainsKey(GLMHFKJLMDP))
		{
			GPDCPOHFKPD gPDCPOHFKPD2 = MCALOIJPCGM.get_Item(GLMHFKJLMDP);
			if (gPDCPOHFKPD2 != null && !gPDCPOHFKPD2.BFNOJBBAEOP && gPDCPOHFKPD2.LLJMDMEOLKJ != null)
			{
				gameObject = gPDCPOHFKPD2.LLJMDMEOLKJ;
				JFOIGFFMGCL.set_Item(GLMHFKJLMDP, gameObject);
			}
			return gameObject;
		}
		return gameObject;
	}

	private float DHMJJGDJHJC(PlayableDirector DGHDEHALJAN)
	{
		if (DGHDEHALJAN != null)
		{
			return (float)DGHDEHALJAN.time;
		}
		return 0f;
	}

	private void JDIDAGAADGL()
	{
		foreach (GameObject item in OPGEBNCIODO)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item);
		}
		FBHBKJPDNOE.Clear();
		OPGEBNCIODO.Clear();
		OMJEDNJEBBN.Clear();
		LEFJBIDKNOJ.Clear();
	}

	public GPDCPOHFKPD BLGFCLJCMMG(uint GLMHFKJLMDP)
	{
		if (FLGPCDELOBM.ContainsKey(GLMHFKJLMDP) && FLGPCDELOBM.get_Item(GLMHFKJLMDP) != null)
		{
			return FLGPCDELOBM.get_Item(GLMHFKJLMDP);
		}
		GPDCPOHFKPD result = null;
		GLMHFKJLMDP = IOGKHGNAGDF(GLMHFKJLMDP);
		if (CLCMPJMOCKG.ContainsKey(GLMHFKJLMDP))
		{
			result = CLCMPJMOCKG.get_Item(GLMHFKJLMDP);
			FLGPCDELOBM.set_Item(GLMHFKJLMDP, result);
			return result;
		}
		if (MCALOIJPCGM.ContainsKey(GLMHFKJLMDP))
		{
			result = MCALOIJPCGM.get_Item(GLMHFKJLMDP);
			FLGPCDELOBM.set_Item(GLMHFKJLMDP, result);
			return result;
		}
		return result;
	}

	private void AJCOMBFBEDN()
	{
		if (AEMNNNLIDJP != null)
		{
			foreach (uint item in AEMNNNLIDJP.HFECNFHCGGM)
			{
				LKDOLPNHBCP dataById = LKPKEOCIFAI.LIOFHNABAPA.GetDataById(item);
				string text = item.ToString();
				if (dataById != null && !FBHBKJPDNOE.ContainsKey(text))
				{
					FBHBKJPDNOE.set_Item(text, new GMIDAFLJADB(text, dataById.LIDBADMIFNA, EBJEDACDLJL: false));
				}
			}
		}
		if (HCEGEKOJNNH == null)
		{
			JBJCCHKAIHF();
		}
		foreach (KeyValuePair<string, GMIDAFLJADB> item2 in FBHBKJPDNOE)
		{
			GMIDAFLJADB value = item2.Value;
			if (value.AJLAGJBGCPA != null)
			{
				OMJEDNJEBBN.set_Item(value.CJHHMFPOHGD, value.AJLAGJBGCPA);
				continue;
			}
			GameObject gameObject = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(value.HLBNBCBLKFE);
			OMJEDNJEBBN.set_Item(value.CJHHMFPOHGD, gameObject);
			OPGEBNCIODO.Add(gameObject);
			gameObject.KJKHOEOBEPE(AEMNNNLIDJP.BLPKHAFLOGH.Contains(item2.Key.KBPCOLMMOPB()));
		}
		OMMELKJIJKM();
	}

	public void AOGMLPPEDNC(Action MJFIHEICIJP)
	{
		AGBEKLOGCKA = MJFIHEICIJP;
	}

	public bool LPBLMFOHMJK(uint GLMHFKJLMDP)
	{
		if (AEMNNNLIDJP == null)
		{
			return false;
		}
		return AEMNNNLIDJP.IHHHOCCAIJI.Count != 0;
	}

	public bool KOLKOCADAJJ(string LOFOELMBDBM, uint GLMHFKJLMDP)
	{
		LOFOELMBDBM = PIMONAKJDED(LOFOELMBDBM).ToLower();
		if (OKPKMGEMDLE(GLMHFKJLMDP))
		{
			return LOFOELMBDBM.Equals(PIMONAKJDED(LKPKEOCIFAI.EDNMADKKMCG.GetDataById(GLMHFKJLMDP)?.KDOFGHLOOCC ?? "").ToLower());
		}
		uint num = Singleton<JPNCPBHPNLA>.Instance.EBKECMLHDEK(GLMHFKJLMDP);
		if (LOFOELMBDBM.Equals(PIMONAKJDED(LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(num)?.KDOFGHLOOCC ?? "").ToLower()))
		{
			return true;
		}
		uint num2 = Singleton<JPNCPBHPNLA>.Instance.AGPMGLLMNCA(num);
		if (num2 == 0)
		{
			return false;
		}
		return LOFOELMBDBM.Equals(PIMONAKJDED(LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(num2)?.KDOFGHLOOCC ?? "").ToLower());
	}

	public void ADFJFDHHEMA(List<string> NGFKKIMDIHJ, List<string> CIJBPGLPLGN)
	{
		ABMINCENCFP.AddRange(NGFKKIMDIHJ);
		FAFMEAMMPOF.AddRange(CIJBPGLPLGN);
	}

	public void KCOFJEEBBHB()
	{
		JFOIGFFMGCL.Clear();
		LBPLEANIOCH.Clear();
		FLGPCDELOBM.Clear();
		GGNCLOANMIA.Clear();
	}

	private void IOIAGPOGEHP()
	{
		foreach (KeyValuePair<string, GameObject> item in OMJEDNJEBBN)
		{
			string key = item.Key;
			GameObject value = item.Value;
			if (LEFJBIDKNOJ.ContainsKey(key))
			{
				value.transform.SetParent(LEFJBIDKNOJ.get_Item(key));
				value.transform.localPosition = Vector3.zero;
				value.transform.localRotation = Quaternion.identity;
				value.transform.localScale = Vector3.one;
			}
		}
	}

	public void CJGGOHGIGDJ()
	{
		if (DBGAODACANG == null)
		{
			PMGKPICJKKJ();
		}
		if (DBGAODACANG == null)
		{
			return;
		}
		foreach (Transform item in DBGAODACANG.transform)
		{
			string name = item.transform.name;
			if (name == "Commander")
			{
				PGCABOHGPFI = item.gameObject;
				OPKBFCPGMPB();
			}
			else if (name.Contains("Commander"))
			{
				DAHOHLFJBON = item.gameObject;
				IIJOIFGJOKI(name);
			}
		}
		foreach (Transform item2 in DBGAODACANG.transform)
		{
			GPDCPOHFKPD gPDCPOHFKPD = BLGFCLJCMMG(item2.transform.name.KBPCOLMMOPB());
			if (gPDCPOHFKPD != null && !gPDCPOHFKPD.BFNOJBBAEOP)
			{
				OCPKOJOMJJE.IBHLNCGFODE(item2.gameObject, KBEBLHEANKM.HFBHJCMDEBI, DEGIKJNDPNE: true);
				gPDCPOHFKPD.CDGBJPIFIIN(item2);
				if (gPDCPOHFKPD.PPJGFEAOAKE != null)
				{
					gPDCPOHFKPD.PPJGFEAOAKE.localPosition = Vector3.zero;
					gPDCPOHFKPD.PPJGFEAOAKE.localRotation = Quaternion.identity;
					gPDCPOHFKPD.PPJGFEAOAKE.localScale = Vector3.one;
				}
				if (gPDCPOHFKPD.LLJMDMEOLKJ != null && gPDCPOHFKPD.LLJMDMEOLKJ.GetComponent<LookAtIK>() != null)
				{
					gPDCPOHFKPD.LLJMDMEOLKJ.GetComponent<LookAtIK>().solver.AFDNJLJFNAG(0f);
				}
				if (AEMNNNLIDJP.EIPABHBOBCJ.Contains(item2.transform.name.KBPCOLMMOPB()))
				{
					gPDCPOHFKPD.FJCKNDEFDKB(KGLHBNLBMMA: false);
					continue;
				}
				gPDCPOHFKPD.FJCKNDEFDKB(KGLHBNLBMMA: true);
				EHLOPKCFFIF(gPDCPOHFKPD);
			}
			else
			{
				if (item2.GetComponent<LODCustomGroup>() != null)
				{
					item2.GetComponent<LODCustomGroup>().FOILKELLMPC(0);
				}
				if (item2.GetComponent<LookAtIK>() != null)
				{
					item2.GetComponent<LookAtIK>().solver.AFDNJLJFNAG(0f);
				}
			}
		}
	}

	public GameObject JNABHBFKNJA(string NJHECGCPAAF)
	{
		if (KLOJHPLGENB.ContainsKey(NJHECGCPAAF))
		{
			return KLOJHPLGENB.get_Item(NJHECGCPAAF);
		}
		return null;
	}

	private void MJFPIOMDPNK()
	{
		LLPMEANCFIK();
	}

	private void JBJCCHKAIHF()
	{
		Transform transform = BDGBLFKONHI(LPLAPHFKGHB.transform, "ItemRoot");
		if (transform == null)
		{
			return;
		}
		HCEGEKOJNNH = transform.gameObject;
		transform.transform.localPosition = Vector3.zero;
		transform.transform.localRotation = Quaternion.identity;
		transform.transform.localScale = Vector3.one;
		foreach (Transform item in HCEGEKOJNNH.transform)
		{
			LEFJBIDKNOJ.set_Item(item.transform.name, item);
		}
	}

	private void DEKKCFENEHO()
	{
		if (KKDPCNKOEHF != null)
		{
			CinemachineVirtualCamera[] componentsInChildren = KKDPCNKOEHF.GetComponentsInChildren<CinemachineVirtualCamera>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}
		if (DBGAODACANG != null)
		{
			foreach (Transform item in DBGAODACANG.transform)
			{
				item.DetachChildren();
			}
		}
		if (!(HCEGEKOJNNH != null))
		{
			return;
		}
		foreach (Transform item2 in HCEGEKOJNNH.transform)
		{
			item2.DetachChildren();
		}
	}

	public GameObject NNHCCJJNGFH(string LOFOELMBDBM)
	{
		if (IFENGEGCOME.TryGetValue(LOFOELMBDBM, out var value))
		{
			IFENGEGCOME.Remove(LOFOELMBDBM);
			return value;
		}
		return null;
	}

	public void JGEMIIMACGC()
	{
		foreach (KeyValuePair<uint, Tuple<string, PlayableDirector, AnimationTrack>> item in CLCLIJHOKID)
		{
			PlayableDirector playableDirector = item.Value?.Item2;
			if (playableDirector != null)
			{
				playableDirector.Stop();
				playableDirector.time = 0.0;
			}
		}
	}

	private void IJBKBIBDFJG()
	{
		Transform transform = BDGBLFKONHI(LPLAPHFKGHB.transform, "LookAtTargetRoot");
		if (transform == null)
		{
			return;
		}
		IHPNHCKCDAC = transform.gameObject;
		foreach (Transform item in IHPNHCKCDAC.transform)
		{
			KLOJHPLGENB.set_Item(item.transform.name, item.gameObject);
		}
	}

	public void DHCOFDFPMMI(CAANIMCHMAK KJOOIELFCJG)
	{
		if (FDFAKKIPDKH.Count == 0)
		{
			foreach (uint item in OEHLGLMHHNK)
			{
				_ = item;
				FDFAKKIPDKH.Add(item: false);
			}
		}
		if (OEHLGLMHHNK.Contains(KJOOIELFCJG.HFECNFHCGGM))
		{
			FDFAKKIPDKH.set_Item(OEHLGLMHHNK.IndexOf(KJOOIELFCJG.HFECNFHCGGM), true);
		}
	}

	public static string JKGACNJEDDG(LOAFHNPIJMJ MJPPEOAKJFE)
	{
		if (MJPPEOAKJFE == null)
		{
			return "";
		}
		if (Singleton<AccountNetCmdHandler>.Instance.FMGODIJHCAL == 0 && !string.IsNullOrEmpty(MJPPEOAKJFE.GPEKJDPNFKE))
		{
			return MJPPEOAKJFE.GPEKJDPNFKE;
		}
		return MJPPEOAKJFE.PGOIBKFGLIA;
	}

	private void EKDJNFGKAIO()
	{
		IAKJAGFEHPC();
		AJCOMBFBEDN();
		OMMELKJIJKM();
	}

	private void MHOGOFJFEDO()
	{
		if (CBLHGECALJF != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(CBLHGECALJF);
		}
		CBLHGECALJF = null;
		DAHOHLFJBON = null;
		MPMCIKKNCEO = false;
	}

	private void LLPMEANCFIK()
	{
		CJGGOHGIGDJ();
		IOIAGPOGEHP();
	}

	private void PDAJHJMBBEB(uint GLMHFKJLMDP, GameObject CBMNGELCHAA)
	{
		if (LEJEGAIPGBB.ContainsKey(GLMHFKJLMDP) && !(CBMNGELCHAA == null))
		{
			GunEffectSetting component = CBMNGELCHAA.GetComponent<GunEffectSetting>();
			if (component != null)
			{
				component.ELHLDJPIKND(LEJEGAIPGBB.get_Item(GLMHFKJLMDP));
				component.ECNPHCPILKO();
			}
		}
	}

	public void EIBHDGANHAB(Action<MAJPIPOEAFN> DEAPNPKJFMA)
	{
		JFPLKKFDFMI = DEAPNPKJFMA;
	}

	public bool HLNEKAGKFFF()
	{
		return HDHJABBKEGL >= 2;
	}

	internal void NOHAMMMJPCM()
	{
		DJDDCCODKNM = 0.30000001192092896;
		foreach (GameObject value in LHHHMMOBKLP.Values)
		{
			if (!(value == null))
			{
				if (value != null && (bool)value.GetComponent<CinemachineDollyCart>())
				{
					JGEJNDODHIP.BBLFBNKGGFJ<CinemachineDollyCart>(value);
				}
				LookAtIK component = value.GetComponent<LookAtIK>();
				if (component != null)
				{
					component.solver.target = null;
					component.enabled = false;
				}
				Animator component2 = value.GetComponent<Animator>();
				if (component2 != null)
				{
					component2.enabled = true;
				}
			}
		}
		LHHHMMOBKLP.Clear();
		HMNOGEMOGHA.Clear();
		MPBCIHMCLEF.Clear();
		foreach (GameObject value2 in IDFABMAFECE.Values)
		{
			UnityEngine.Object.Destroy(value2);
		}
		IDFABMAFECE.Clear();
		OMJKKCCEFPB.Clear();
		ALLLFELILPB.Clear();
		foreach (TimelineAsset value3 in HDNBMBNHEEJ.Values)
		{
			UnityEngine.Object.DestroyImmediate(value3);
		}
		HDNBMBNHEEJ.Clear();
		foreach (AnimationClip item in MJNFGHBPCHH)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(item);
		}
		MJNFGHBPCHH.Clear();
		CLCLIJHOKID.Clear();
	}

	private void GFJCBBKCGMM(uint GLMHFKJLMDP)
	{
		if (CCFPDLPLAAL == null || !EIBHLCEMDFG)
		{
			return;
		}
		foreach (MHBKGGJEDMD item in CCFPDLPLAAL.FEDBILGJCIE)
		{
			if (!(item is GMEMOILEAHI))
			{
				continue;
			}
			GMEMOILEAHI gMEMOILEAHI = item as GMEMOILEAHI;
			if (GLMHFKJLMDP != gMEMOILEAHI.GLMHFKJLMDP)
			{
				continue;
			}
			GameObject gameObject = JIPOHBMMHEL(gMEMOILEAHI.EEOJANDGDGI);
			List<AnimationParam> list = new List<AnimationParam>();
			if (gameObject != null)
			{
				string kKECMLEGODA = gameObject.name.Replace("(Clone)", "");
				for (int i = 0; i < gMEMOILEAHI.CJEDAHBCPJG.Length; i++)
				{
					AnimationParam animationParam = new AnimationParam();
					AnimationParam animationParam2 = gMEMOILEAHI.CJEDAHBCPJG[i];
					animationParam.animationName = animationParam2.animationName;
					animationParam.delay = animationParam2.delay;
					animationParam.isLoop = animationParam2.isLoop;
					animationParam.animationCandidates = animationParam2.animationCandidates;
					list.Add(animationParam);
					animationParam.animationName = ECGLOGBBDMB(gMEMOILEAHI, animationParam2, kKECMLEGODA);
				}
			}
			AVG3DCharacterManager.NMHEAHMIGMN bLBAOLKJKLI = new AVG3DCharacterManager.NMHEAHMIGMN(gMEMOILEAHI.EEOJANDGDGI, gMEMOILEAHI.GLMHFKJLMDP, list, gMEMOILEAHI.OPLHBDHKIJK, LKAHMMGPCIF: false);
			BLNHJDFAADF(bLBAOLKJKLI);
			break;
		}
	}

	public void NDNGOGPFFFI(bool HAMJCPFIONN)
	{
		KEMCAABOPPC = HAMJCPFIONN;
		if (!(LPLAPHFKGHB == null))
		{
			PJJCLNLNNAD(BMPBOBKPPIP);
			JLIHDNLNNME(KAIFFCFHMFJ);
		}
	}

	private void IIJOIFGJOKI(string IDCDGIOHPGO)
	{
		if (MPMCIKKNCEO || DAHOHLFJBON == null || CBLHGECALJF != null)
		{
			return;
		}
		MPMCIKKNCEO = true;
		string lJOKKHADJFE = "Assets/ConfigPrefab/Character/NPC/" + IDCDGIOHPGO + "/" + IDCDGIOHPGO + ".prefab";
		if (Singleton<AHLDGDCHIPA>.Instance.AJNDINDCNLL(lJOKKHADJFE))
		{
			Singleton<JIHMNDGPNMF>.Instance.JGEKIDNCDCA(IDCDGIOHPGO, (string ILNNHDBMNMF, UnityEngine.Object BPHHALPPCME, object KBPOAHCNKOE) =>
			{
				if (!CEGLHPJPGDC)
				{
					if (BPHHALPPCME != null)
					{
						Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(BPHHALPPCME as GameObject);
					}
				}
				else
				{
					CBLHGECALJF = BPHHALPPCME as GameObject;
					if (CBLHGECALJF != null)
					{
						CBLHGECALJF.KJKHOEOBEPE(JLDANEKNAAH: false);
						LODCustomGroup component = CBLHGECALJF.GetComponent<LODCustomGroup>();
						if (component != null)
						{
							component.EnableIfUsedforShadow = (int lod) =>
							{
								if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
								{
									/*Error: Invalid branch target*/;
								}
								/*Error near IL_0002: Unknown opcode: 0xCF*/;
							};
							component.FMIGCLBEFLP(0, BOGLNCMNGGG: false);
							component.FOILKELLMPC(0);
							PDJIJCBFNHM.ILIFIPLCMDL(component);
						}
						foreach (Transform item in CBLHGECALJF.transform.KOBFMKENBEE())
						{
							item.gameObject.layer = KBEBLHEANKM.HFBHJCMDEBI;
						}
						if (DAHOHLFJBON != null)
						{
							CBLHGECALJF.transform.SetParent(DAHOHLFJBON.transform);
						}
						CBLHGECALJF.transform.localPosition = Vector3.zero;
						CBLHGECALJF.transform.localRotation = Quaternion.identity;
						CBLHGECALJF.transform.localScale = Vector3.one;
					}
					MPMCIKKNCEO = false;
					JEHDGKCPBPM();
				}
			});
			return;
		}
		Singleton<JIHMNDGPNMF>.Instance.ONENFGKCKEF(IDCDGIOHPGO, (string ILNNHDBMNMF, UnityEngine.Object BPHHALPPCME, object KBPOAHCNKOE) =>
		{
			if (!CEGLHPJPGDC)
			{
				if (BPHHALPPCME != null)
				{
					Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(BPHHALPPCME as GameObject);
				}
			}
			else
			{
				CBLHGECALJF = BPHHALPPCME as GameObject;
				if (CBLHGECALJF != null)
				{
					CBLHGECALJF.KJKHOEOBEPE(JLDANEKNAAH: false);
					LODCustomGroup component = CBLHGECALJF.GetComponent<LODCustomGroup>();
					if (component != null)
					{
						component.EnableIfUsedforShadow = (int lod) =>
						{
							if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
							{
								/*Error: Invalid branch target*/;
							}
							/*Error near IL_0002: Unknown opcode: 0xCF*/;
						};
						component.FMIGCLBEFLP(0, BOGLNCMNGGG: false);
						component.FOILKELLMPC(0);
						PDJIJCBFNHM.ILIFIPLCMDL(component);
					}
					foreach (Transform item2 in CBLHGECALJF.transform.KOBFMKENBEE())
					{
						item2.gameObject.layer = KBEBLHEANKM.HFBHJCMDEBI;
					}
					if (DAHOHLFJBON != null)
					{
						CBLHGECALJF.transform.SetParent(DAHOHLFJBON.transform);
					}
					CBLHGECALJF.transform.localPosition = Vector3.zero;
					CBLHGECALJF.transform.localRotation = Quaternion.identity;
					CBLHGECALJF.transform.localScale = Vector3.one;
				}
				MPMCIKKNCEO = false;
				JEHDGKCPBPM();
			}
		});
	}

	internal void KKPONINDHCB()
	{
		foreach (List<GameObject> value in FNKFAKOELEB.Values)
		{
			foreach (GameObject item in value)
			{
				if (!(item == null))
				{
					item.KJKHOEOBEPE(JLDANEKNAAH: false);
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunNpcManager.KKIEHJJHGON(item);
				}
			}
		}
		FNKFAKOELEB.Clear();
	}

	private void JJHFJIOGGPK(PlayableDirector EDPPACMIAAL)
	{
		bool flag = false;
		if (OMJKKCCEFPB.ContainsKey(EDPPACMIAAL) && OMJKKCCEFPB.get_Item(EDPPACMIAAL).MFAGODJLAOG != null && OMJKKCCEFPB.get_Item(EDPPACMIAAL).MFAGODJLAOG.Count > 0 && OMJKKCCEFPB.get_Item(EDPPACMIAAL).MFAGODJLAOG.Last().isLoop)
		{
			double time = BBBBAKFKJJA.get_Item(EDPPACMIAAL);
			if (ALLLFELILPB.ContainsKey(EDPPACMIAAL))
			{
				TimelineAsset fMDMOPMBGMK = LFNIDEBOENI(OMJKKCCEFPB.get_Item(EDPPACMIAAL), EDPPACMIAAL);
				AnimationTrack animationTrack = BCDBNEGICMG(OMJKKCCEFPB.get_Item(EDPPACMIAAL), fMDMOPMBGMK);
				List<TimelineClip> list = new List<TimelineClip>();
				List<TimelineClip> list2 = animationTrack.GetClips().ToList();
				for (int i = 0; i < Enumerable.Count(list2); i++)
				{
					TimelineClip timelineClip = list2.get_Item(i);
					if (i < Enumerable.Count(list2) - 1)
					{
						list.Add(timelineClip);
					}
					else
					{
						time = timelineClip.start;
					}
					if (timelineClip.easeInDuration == 0.0)
					{
						_ = timelineClip.easeOutDuration;
						_ = 0.0;
					}
					timelineClip.easeInDuration = 0.0;
					timelineClip.easeOutDuration = 0.0;
				}
				foreach (TimelineClip item in list)
				{
					animationTrack.DeleteClip(item);
				}
			}
			flag = true;
			GameObject gameObject = JIPOHBMMHEL(OMJKKCCEFPB.get_Item(EDPPACMIAAL).ECKIOIOPFIB);
			TimelineAsset timelineAsset = LFNIDEBOENI(OMJKKCCEFPB.get_Item(EDPPACMIAAL), EDPPACMIAAL);
			AnimationTrack animationTrack2 = BCDBNEGICMG(OMJKKCCEFPB.get_Item(EDPPACMIAAL), timelineAsset);
			if (gameObject != null && timelineAsset != null && animationTrack2 != null)
			{
				EDPPACMIAAL.SetGenericBinding(animationTrack2, gameObject.GetComponent<Animator>());
			}
			EDPPACMIAAL.RebuildGraph();
			EDPPACMIAAL.RebindPlayableGraphOutputs();
			EDPPACMIAAL.time = time;
			EDPPACMIAAL.Play();
		}
		if (!flag)
		{
			LoggerHelper.Info("[AVG3D] OnPlayableDirectorStopped do not isPlayAgain");
			EDPPACMIAAL.time = EDPPACMIAAL.duration;
		}
	}

	public void HJFOBIKHKBJ()
	{
	}

	internal void OPGELEINKKO()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.ChangeMaylingChooseInterTypes, DDANHGPLMAE);
	}

	private void IMEPAAHHLDM(uint GLMHFKJLMDP)
	{
		if (GLMHFKJLMDP == 0 || DBGAODACANG == null)
		{
			return;
		}
		uint num = JHDKHDOJBJN(GLMHFKJLMDP);
		if (num == 0)
		{
			num = GLMHFKJLMDP;
		}
		if (!(DBGAODACANG.transform.Find(num.ToString()) != null))
		{
			GameObject gameObject = new GameObject(num.ToString());
			gameObject.transform.SetParent(DBGAODACANG.transform, worldPositionStays: false);
			if (LEPHAKAHIEA)
			{
				gameObject.transform.position = CJJPOLJCLFF;
				gameObject.transform.rotation = Quaternion.Euler(CKLOMPDHLLF);
			}
			else
			{
				gameObject.transform.position = Vector3.zero;
				gameObject.transform.rotation = Quaternion.identity;
			}
			gameObject.transform.localScale = Vector3.one;
			FJDEOMAHOMM.set_Item(num, gameObject.transform.position);
		}
	}

	public bool ICMIMAMICNA(string AHPOHNGDEHL)
	{
		return AFGJPNOMMPA.Contains(AHPOHNGDEHL);
	}

	public bool BAKFLKEMFAJ()
	{
		if (HCEGEKOJNNH == null)
		{
			LoggerHelper.Info("AVG3DMetaData CheckAllModelInItemRoot ItemRoot == null.");
			return false;
		}
		foreach (Transform item in HCEGEKOJNNH.transform)
		{
			Renderer[] componentsInChildren = item.GetComponentsInChildren<SkinnedMeshRenderer>();
			if (componentsInChildren.Length == 0)
			{
				return false;
			}
		}
		return true;
	}

	private void JEHDGKCPBPM()
	{
		if ((!(PGCABOHGPFI != null) || !(BKBDAJIKDND == null)) && (!(DAHOHLFJBON != null) || !(CBLHGECALJF == null)))
		{
			KFPBGMLIKFE();
			LIFDKEIMIAE = true;
			CEGLHPJPGDC = false;
		}
	}

	public BIMHIAPDNGO(string OICLNGFHCKK, PHBOCIGOKEC IKBICKDANDO = null)
	{
		BJHIGAPDGBP = 0u;
		foreach (LOAFHNPIJMJ item in LKPKEOCIFAI.GOLJKKHFKPG.GetList())
		{
			if (!(item.PGOIBKFGLIA != OICLNGFHCKK) || !(item.GPEKJDPNFKE != OICLNGFHCKK))
			{
				if (AEMNNNLIDJP == null)
				{
					BJHIGAPDGBP = item.BJHIGAPDGBP;
					AEMNNNLIDJP = item;
				}
				else if ((item.PGOIBKFGLIA == OICLNGFHCKK || item.GPEKJDPNFKE == OICLNGFHCKK) && AEMNNNLIDJP.HICCGMJOEAA.Count == 0 && item.HICCGMJOEAA.Count != 0)
				{
					BJHIGAPDGBP = item.BJHIGAPDGBP;
					AEMNNNLIDJP = item;
				}
			}
		}
		BPOBEPCMNIC = JKGACNJEDDG(AEMNNNLIDJP);
		if (BPOBEPCMNIC == "")
		{
			BPOBEPCMNIC = OICLNGFHCKK;
		}
		BOAFMNBAFLG = ((IKBICKDANDO == null) ? new PHBOCIGOKEC() : IKBICKDANDO);
	}

	private void NCEIDBLDJJC()
	{
		if (KPKKHNNCCEO() && !LIFDKEIMIAE)
		{
			MJFPIOMDPNK();
			if (PGCABOHGPFI == null && DAHOHLFJBON == null)
			{
				JEHDGKCPBPM();
			}
		}
	}

	public void OKJCMEEDKFO()
	{
		foreach (GameObject value in OPFIBMLFIMG.Values)
		{
			if (!(value == null))
			{
				DitherSetting ditherSetting = value.GGIKAPJFCNL<DitherSetting>();
				if (ditherSetting != null)
				{
					ditherSetting.OGAJPHOPEJG();
				}
			}
		}
	}

	private AnimationClip JANKFKDIJFI(AVG3DCharacterManager.NMHEAHMIGMN BLBAOLKJKLI, string LFGOCJJOAIB)
	{
		AnimationClip animationClip = null;
		if (BLBAOLKJKLI.ECKIOIOPFIB == "Commander" || BLBAOLKJKLI.OMPKIALFHKL == 1)
		{
			string text = LFGOCJJOAIB.Replace('\\', '/');
			string lJOKKHADJFE = "Assets/ArtsResource/Commander/" + text + ".anim";
			return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<AnimationClip>(lJOKKHADJFE);
		}
		if (BLBAOLKJKLI.IGJFBPFCPCC)
		{
			string text2 = LFGOCJJOAIB.Replace('\\', '/');
			string lJOKKHADJFE2 = "Assets/ArtsResource/Lobby_NPC/" + text2 + ".anim";
			return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<AnimationClip>(lJOKKHADJFE2);
		}
		string text3 = LFGOCJJOAIB.Replace('\\', '/');
		string lJOKKHADJFE3 = "Assets/ArtsResource/Player/" + text3 + ".anim";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<AnimationClip>(lJOKKHADJFE3);
	}

	private void NILFJEBFDDF(GPDCPOHFKPD BPHHALPPCME)
	{
		OPFIBMLFIMG.set_Item(BPHHALPPCME.GHOANJEJADK, BPHHALPPCME.LLJMDMEOLKJ);
		MCALOIJPCGM.set_Item(BPHHALPPCME.GHOANJEJADK, BPHHALPPCME);
		LookAtIKFixerLobby component = OPFIBMLFIMG.get_Item(BPHHALPPCME.GHOANJEJADK).GetComponent<LookAtIKFixerLobby>();
		if (component != null)
		{
			component.AFMOMHOKFHJ = false;
		}
		LookAtIK component2 = OPFIBMLFIMG.get_Item(BPHHALPPCME.GHOANJEJADK).GetComponent<LookAtIK>();
		if (component2 != null)
		{
			component2.solver.target = null;
		}
		DitherSetting ditherSetting = OPFIBMLFIMG.get_Item(BPHHALPPCME.GHOANJEJADK).GGIKAPJFCNL<DitherSetting>();
		if (ditherSetting != null)
		{
			ditherSetting.OGAJPHOPEJG();
		}
		GunEffectSetting component3 = OPFIBMLFIMG.get_Item(BPHHALPPCME.GHOANJEJADK).GetComponent<GunEffectSetting>();
		if (component3 != null)
		{
			LEJEGAIPGBB.set_Item(BPHHALPPCME.GHOANJEJADK, new Dictionary<uint, bool>());
			foreach (KeyValuePair<uint, GameObject> item in component3.GPFJMGJCMNG)
			{
				LEJEGAIPGBB.get_Item(BPHHALPPCME.GHOANJEJADK).set_Item(item.Key, item.Value.activeSelf);
				component3.HIECHGDILOF(item.Key, BLMAOJBOADE: false);
				if (AEMNNNLIDJP.GIJACPNFDLI.ContainsKey(BPHHALPPCME.GHOANJEJADK) && AEMNNNLIDJP.GIJACPNFDLI[BPHHALPPCME.GHOANJEJADK] == item.Key)
				{
					component3.HIECHGDILOF(item.Key, BLMAOJBOADE: true);
				}
			}
		}
		if (HPPLELFEEAN)
		{
			BPHHALPPCME.DJEADODEMPN(BIADIIAIDHG: true, 0, HGLCEGCFIDG);
		}
		else
		{
			BPHHALPPCME.DJEADODEMPN(BIADIIAIDHG: false);
		}
		OMMELKJIJKM();
	}

	public void JAJKGFLFOEI(List<string> GBFBHDKCDGD, List<string> KEHFCOGGHCB)
	{
		KODNHBNLAGM.AddRange(GBFBHDKCDGD);
		OANFBAIBONJ.AddRange(KEHFCOGGHCB);
	}

	public void LHJIKALLGHN(bool JLDANEKNAAH)
	{
		if (PGCABOHGPFI != null && BKBDAJIKDND != null)
		{
			BKBDAJIKDND.KJKHOEOBEPE(JLDANEKNAAH);
		}
		if (DAHOHLFJBON != null && CBLHGECALJF != null)
		{
			CBLHGECALJF.KJKHOEOBEPE(JLDANEKNAAH);
		}
	}

	public static string ECGLOGBBDMB(MHBKGGJEDMD IPGDKGJKDNO, AnimationParam PLNAENKOADI, string KKECMLEGODA)
	{
		string animationName = PLNAENKOADI.animationName;
		KKECMLEGODA = KKECMLEGODA.Replace("(Clone)", "");
		if (LIAFCNCGHCF.ContainsKey(KKECMLEGODA))
		{
			KKECMLEGODA = LIAFCNCGHCF.get_Item(KKECMLEGODA);
		}
		if (PLNAENKOADI.animationCandidates != null)
		{
			string[] animationCandidates = PLNAENKOADI.animationCandidates;
			for (int i = 0; i < animationCandidates.Length; i++)
			{
				string text = animationCandidates[i].Replace("{0}", KKECMLEGODA).Replace('\\', '/');
				string text2 = "";
				if (IPGDKGJKDNO is GMEMOILEAHI)
				{
					GMEMOILEAHI gMEMOILEAHI = IPGDKGJKDNO as GMEMOILEAHI;
					if (gMEMOILEAHI.EEOJANDGDGI == "Commander" || gMEMOILEAHI.GLMHFKJLMDP == 1)
					{
						text2 = "Assets/ArtsResource/Commander/" + text + ".anim";
						if (Singleton<AHLDGDCHIPA>.Instance.AJNDINDCNLL(text2))
						{
							return text;
						}
					}
					else
					{
						text2 = "Assets/ArtsResource/Player/" + text + ".anim";
						if (Singleton<AHLDGDCHIPA>.Instance.AJNDINDCNLL(text2))
						{
							return text;
						}
					}
				}
				else if (IPGDKGJKDNO is HBLKEHFHGOM)
				{
					text2 = "Assets/ArtsResource/Lobby_NPC/" + text + ".anim";
					if (Singleton<AHLDGDCHIPA>.Instance.AJNDINDCNLL(text2))
					{
						return text;
					}
				}
			}
		}
		return animationName.Replace("{0}", KKECMLEGODA);
	}

	[CompilerGenerated]
	private void NGCHIHPBNAC(string ILNNHDBMNMF, UnityEngine.Object BPHHALPPCME, object KBPOAHCNKOE)
	{
		if (!CEGLHPJPGDC)
		{
			if (BPHHALPPCME != null)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(BPHHALPPCME as GameObject);
			}
			return;
		}
		CBLHGECALJF = BPHHALPPCME as GameObject;
		if (CBLHGECALJF != null)
		{
			CBLHGECALJF.KJKHOEOBEPE(JLDANEKNAAH: false);
			LODCustomGroup component = CBLHGECALJF.GetComponent<LODCustomGroup>();
			if (component != null)
			{
				component.EnableIfUsedforShadow = (int lod) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Unknown opcode: 0xCF*/;
				};
				component.FMIGCLBEFLP(0, BOGLNCMNGGG: false);
				component.FOILKELLMPC(0);
				PDJIJCBFNHM.ILIFIPLCMDL(component);
			}
			foreach (Transform item in CBLHGECALJF.transform.KOBFMKENBEE())
			{
				item.gameObject.layer = KBEBLHEANKM.HFBHJCMDEBI;
			}
			if (DAHOHLFJBON != null)
			{
				CBLHGECALJF.transform.SetParent(DAHOHLFJBON.transform);
			}
			CBLHGECALJF.transform.localPosition = Vector3.zero;
			CBLHGECALJF.transform.localRotation = Quaternion.identity;
			CBLHGECALJF.transform.localScale = Vector3.one;
		}
		MPMCIKKNCEO = false;
		JEHDGKCPBPM();
	}

	private void DDANHGPLMAE(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK.NGKDJOAJPGD != null)
		{
			List<JJMMCMGCCEC> pOLKCBGIENI = (List<JJMMCMGCCEC>)IHIJNGMLPPK.NGKDJOAJPGD;
			MANDJJAKHKB(0u, pOLKCBGIENI);
			if (AVG3DMainSystem.IMEHFOJFKKB != null && AVG3DMainSystem.IMEHFOJFKKB.AAFAIEOHGEC() && HEKHEAHDAFN != null && HEKHEAHDAFN.BAECKMHJHKB.KMBPEBMHKDL.CPKOKLBKPPO)
			{
				HEKHEAHDAFN.DKNAPGFFHBI.LCEACKJKFJM();
				HEKHEAHDAFN.DKNAPGFFHBI.BDBOFIBPHPH(HEKHEAHDAFN.IBLHFEPPAHI.MetaData.NPFFJOHJHOD, HEKHEAHDAFN.IBLHFEPPAHI.MetaData.MDOBHPAOEME);
				HEKHEAHDAFN.DKNAPGFFHBI.FJCKNDEFDKB(AVG3DSelectionManager.LHPPDBPLIOO.SideOption);
			}
		}
	}

	public void LHOGBEONJCM(uint KMGKKJLEHLP, int CCFNJIAIHMB)
	{
		OEHLGLMHHNK.Add(KMGKKJLEHLP);
		LFGLJCENJMH.Add(CCFNJIAIHMB);
		FDFAKKIPDKH.Add(item: false);
	}
}
