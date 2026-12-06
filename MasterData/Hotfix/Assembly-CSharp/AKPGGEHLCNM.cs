using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Darkov.Common;
using GF.DarKov;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AKPGGEHLCNM
{
	private class ENPAEDJGGME : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
	{
		private AKPGGEHLCNM DNCPDCJEAIG;

		public void LPGHBBNLIFA(AKPGGEHLCNM AGFOOEIJDHF)
		{
			DNCPDCJEAIG = AGFOOEIJDHF;
		}

		public ENPAEDJGGME()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
			if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		public void OnPointerClick(PointerEventData IKDKPBFGCLO)
		{
			if (IKDKPBFGCLO.button == PointerEventData.InputButton.Left)
			{
				DNCPDCJEAIG?.OIJLOHPILHH();
			}
		}
	}

	private class JIPDAMAMMOO : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IBeginDragHandler, IDragHandler, IScrollHandler, IPointerClickHandler
	{
		private AKPGGEHLCNM DNCPDCJEAIG;

		private bool CLANMINFLPP;

		private bool HJADLOLOEAA;

		private bool PKDJNFCALGH;

		private float DNLFCJBJEHB;

		public void OnBeginDrag(PointerEventData IKDKPBFGCLO)
		{
			CLANMINFLPP = true;
		}

		public JIPDAMAMMOO()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
			if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		public void LPGHBBNLIFA(AKPGGEHLCNM AGFOOEIJDHF)
		{
			DNCPDCJEAIG = AGFOOEIJDHF;
		}

		private static bool KJBPIBHOOOL(Touch KBOGMOEDEGL)
		{
			if (KBOGMOEDEGL.phase != TouchPhase.Ended)
			{
				return KBOGMOEDEGL.phase == TouchPhase.Canceled;
			}
			return true;
		}

		public void OnPointerClick(PointerEventData IKDKPBFGCLO)
		{
			if (!CLANMINFLPP && !HJADLOLOEAA && !PKDJNFCALGH && IKDKPBFGCLO.button == PointerEventData.InputButton.Left)
			{
				DNCPDCJEAIG?.EAFPBBAEGOK(IKDKPBFGCLO);
			}
		}

		public void OnScroll(PointerEventData IKDKPBFGCLO)
		{
			DNCPDCJEAIG?.CPKMPFHDBDO(IKDKPBFGCLO.scrollDelta.y);
		}

		private void JNHFIGKJNOK()
		{
			HJADLOLOEAA = false;
			DNLFCJBJEHB = 0f;
		}

		public void OnPointerDown(PointerEventData IKDKPBFGCLO)
		{
			if (!PKDJNFCALGH)
			{
				CLANMINFLPP = false;
			}
		}

		private void Update()
		{
			GBJOGOILHBM();
		}

		private void GBJOGOILHBM()
		{
			if (DNCPDCJEAIG == null || Input.touchCount < 2)
			{
				JNHFIGKJNOK();
				if (Input.touchCount == 0)
				{
					PKDJNFCALGH = false;
				}
				return;
			}
			Touch touch = Input.GetTouch(0);
			Touch touch2 = Input.GetTouch(1);
			if (KJBPIBHOOOL(touch) || KJBPIBHOOOL(touch2))
			{
				JNHFIGKJNOK();
				return;
			}
			float num = Vector2.Distance(touch.position, touch2.position);
			if (!HJADLOLOEAA)
			{
				if (DNCPDCJEAIG.FNBGONMBDDN(touch.position) && DNCPDCJEAIG.FNBGONMBDDN(touch2.position))
				{
					HJADLOLOEAA = true;
					CLANMINFLPP = true;
					PKDJNFCALGH = true;
					DNLFCJBJEHB = num;
				}
			}
			else
			{
				if (DNLFCJBJEHB > 0.01f && num > 0.01f)
				{
					DNCPDCJEAIG.AOHLLHFBIHO(num / DNLFCJBJEHB);
				}
				DNLFCJBJEHB = num;
			}
		}

		public void OnDrag(PointerEventData IKDKPBFGCLO)
		{
			CLANMINFLPP = true;
			if (!HJADLOLOEAA && Input.touchCount < 2)
			{
				DNCPDCJEAIG?.OONOPAJNACL(IKDKPBFGCLO.delta);
			}
		}
	}

	private enum MBFJOLHGEEE
	{
		Idle,
		FadingOut,
		FadingIn
	}

	[CompilerGenerated]
	private sealed class KNPANAOGODB
	{
		public IKGBEANNEMD capturedData;

		public AKPGGEHLCNM _003C_003E4__this;

		public KNPANAOGODB()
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

		internal void NOCEIPINIEL()
		{
			_003C_003E4__this.IAAHHKKHFMP(capturedData);
		}
	}

	[CompilerGenerated]
	private sealed class JEELJMNJEME
	{
		public AKPGGEHLCNM _003C_003E4__this;

		public int requestGeneration;

		public uint stageId;

		public string displayName;

		public bool trackAfterSave;

		internal void OEEFCMMKMII(int errorCode)
		{
			if (_003C_003E4__this.CEBKMHOFOBF(requestGeneration, PKOLPFPOGJG.Create, 0u) && errorCode == -1000001)
			{
				_003C_003E4__this.FNEBHMGPNDE(stageId, displayName, trackAfterSave);
			}
		}

		public JEELJMNJEME()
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
	private sealed class BHCOKHONOIH
	{
		public AKPGGEHLCNM _003C_003E4__this;

		public int requestGeneration;

		public uint editingMarkerId;

		public string displayName;

		public bool trackAfterSave;

		public BHCOKHONOIH()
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

		internal void INJPNPIMDHN(int errorCode)
		{
			if (_003C_003E4__this.CEBKMHOFOBF(requestGeneration, PKOLPFPOGJG.Edit, editingMarkerId) && errorCode == -1000001)
			{
				_003C_003E4__this.OLBCEPMNPKD(editingMarkerId, displayName, trackAfterSave);
			}
		}
	}

	[CompilerGenerated]
	private sealed class OIPBFJOKGNF
	{
		public EKBHOIHCBHH capturedData;

		public AKPGGEHLCNM _003C_003E4__this;

		internal void EPJALKJGCGC()
		{
			MFLDFBBNBIN.IMEHFOJFKKB.ANIGDBPNDFE(capturedData);
			_003C_003E4__this.HFGGNFKHGAE();
		}

		internal void BEMBNOKILME()
		{
			MFLDFBBNBIN.IMEHFOJFKKB.KHHPDJJLNGA(_003C_003E4__this.IAKAGCDMKIK);
			_003C_003E4__this.HFGGNFKHGAE();
		}

		public OIPBFJOKGNF()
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
	private sealed class AFNKFDGEFBE
	{
		public EKBHOIHCBHH capturedData;

		public AKPGGEHLCNM _003C_003E4__this;

		public AFNKFDGEFBE()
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

		internal void FCAKBLGBILF()
		{
			_003C_003E4__this.CJIJJHBHGIJ(capturedData);
		}
	}

	[CompilerGenerated]
	private sealed class EEAPPFOGILO
	{
		public AKPGGEHLCNM _003C_003E4__this;

		public EKBHOIHCBHH capturedData;

		internal void HOGKKFLLMJL()
		{
			MFLDFBBNBIN.IMEHFOJFKKB.KHHPDJJLNGA(_003C_003E4__this.IAKAGCDMKIK);
			_003C_003E4__this.EOHDMPLKJJH();
		}

		public EEAPPFOGILO()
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

		internal void CBONPKALOBE()
		{
			MFLDFBBNBIN.IMEHFOJFKKB.ANIGDBPNDFE(capturedData);
			_003C_003E4__this.EOHDMPLKJJH();
		}
	}

	[CompilerGenerated]
	private sealed class DLJCHKFKBGL
	{
		public uint groupId;

		public EEAPPFOGILO CS_0024_003C_003E8__locals1;

		internal void DPJIKPCMHEM()
		{
			JCFBEKBMEJI.DALEECININJ?.LNKCGDNGJHO(groupId);
			CS_0024_003C_003E8__locals1._003C_003E4__this.EOHDMPLKJJH();
		}

		public DLJCHKFKBGL()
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

		internal void JPGCOHIDAEJ()
		{
			JCFBEKBMEJI.DALEECININJ?.HJPFFNLOEJO(groupId);
			CS_0024_003C_003E8__locals1._003C_003E4__this.EOHDMPLKJJH();
		}
	}

	private ulong AECBLFCGIBF;

	private uint LAKDJGKAAIP;

	private const string HKMOCKHFFMB = "Assets/_UI/ES/PlayerDetails/ESMapEventInfoItem.prefab";

	private Transform NAKICNOGBCC;

	private readonly Vector3[] LIDNCANIABC = new Vector3[4];

	private const string CPAEJENDHHP = "Assets/_UI/UIRes/Atlas/ES/PlayerDetails/MapIcon/{0}.png";

	private const string GBHPKDJKBPL = "尚未到访该区域";

	private const string KOBFKGFCCBA = "SwitchFadeOut";

	private const string JMFHDEHJGPP = "SwitchFadeIn";

	private static readonly int BJDBFEGJJHE = Animator.StringToHash("SwitchFadeOut");

	private static readonly int BEDBJPHDPEL = Animator.StringToHash("SwitchFadeIn");

	private static readonly int FOOGGFKAFBA = Animator.StringToHash("Base Layer.SwitchFadeOut");

	private static readonly int HEFBOEIEPLC = Animator.StringToHash("Base Layer.SwitchFadeIn");

	private RectTransform ILNKNIGAILH;

	private ScrollListChild BBKHMGNDJAM;

	private readonly List<BONDIMEEALO> DCFDKENBMCB = new List<BONDIMEEALO>(8);

	private Animator DGGIHMBENFH;

	private MBFJOLHGEEE JHOHFMAHHDO;

	private uint JFLEDLLBLAF;

	private bool DAAAIANBKDI;

	private static readonly int HJENDJDIJEA = Animator.StringToHash("FadeIn");

	private static readonly int GAAOJPBJLCL = Animator.StringToHash("FadeOut");

	private Animator NJHPABOLGIA;

	private AniTime CDJCLHIBPNH;

	private CanvasGroup MHCJILPHFFM;

	private AJKNCHEJGEA IOEECCIPCNB;

	private const bool COPBINHMDLC = true;

	private const float GHNOJNBKBMB = 0.6f;

	private const float CHIFFFHFNKB = 2.5f;

	private const float LNBPMJBAIEA = 0.1f;

	private const float HNLGOMHCOJC = 0.12f;

	private const float MLPLNJFPEKJ = 0.01f;

	private const float EPHIAPNMADB = 0.4f;

	private const float HDBIGHIJDFB = 0.1f;

	private const float FFEOBBCGMBF = 0.1f;

	private const float BGKBJOJJDLJ = 50f;

	private const float EOEDJMJLOLP = 0.86f;

	private const float DNNKABMGFGO = 0.64f;

	private const string ELEABDGJODD = "标记";

	private const int HICIEGHKAAN = 2013001;

	private const string KOHEPMFMPMC = "已建立自定义标记";

	private const int DHJPEEHBNCP = 2017017;

	private const string LPGCJLIFDFG = "D0432D";

	private const int CLOFACPMHNJ = 50;

	private const int OKKKHIJAEBP = 8;

	private const int KFEAJBBNBGP = 16;

	private const float BFEEBGLDDCG = 44f;

	private static readonly float FNCDDIHJILG = 22f * Mathf.Sqrt(2f);

	private Image NGFJNGIIKEM;

	private RectTransform ODHEBIHJFJG;

	private Canvas NCJNIAKGDKG;

	private Slider LGCCBGNGEAN;

	private GOMPKAKEGOL BDEGPCCNGBI;

	private string CMCNBAKCGDI;

	private ANOPAFDFHCO MECLLHCJKBF;

	private bool OLLBHGOBJCJ;

	private JIPDAMAMMOO MJNLPOOIMKM;

	private ENPAEDJGGME KADCIIMOHBP;

	private RectTransform COANGGBHGEN;

	private readonly List<EKBHOIHCBHH> IGDACJALNMD = new List<EKBHOIHCBHH>(128);

	private readonly List<IKGBEANNEMD> EECIJNKKGFE = new List<IKGBEANNEMD>(8);

	private readonly List<NCOLEKNNJJD> AOPJOENOIDC = new List<NCOLEKNNJJD>(8);

	private readonly Dictionary<string, Sprite> IHLPKALGHEC = new Dictionary<string, Sprite>();

	private readonly List<PlayerDetailsCustomMapMarkerData> AABKMMCPDMM = new List<PlayerDetailsCustomMapMarkerData>(16);

	private readonly HashSet<uint> JPMLDDLPKOK = new HashSet<uint>();

	private readonly List<EKBHOIHCBHH> ILNDEDAADHG = new List<EKBHOIHCBHH>(8);

	private readonly List<EJDACJPAMML> INEFCFDOOGA = new List<EJDACJPAMML>(8);

	private readonly Dictionary<string, Sprite> FOAEOGJCJML = new Dictionary<string, Sprite>();

	private LOMEODGEMOO NFJCMEIDHNH;

	private LOMEODGEMOO GEEICCJGLPO;

	private LOMEODGEMOO BBPOIGKGBNM;

	private LOMEODGEMOO JIIJMDIBCID;

	private BDLMGHOMGEH HOJHCLHKFGF;

	private MIFFDNKNBHJ IHKJJLBLNHI;

	private CKNMMJLCHHH DLIOFFJMGDH;

	private AHIIEJAEODB KCEDIHFANHE;

	private FLMKADIIKNM DAODLLGEKFM;

	private FLMKADIIKNM DLEOAACOOKP;

	private bool AOAILPJEEFJ;

	private RectTransform CILENOJOINP;

	private bool NFFEMIIOMAB;

	private readonly Vector3[] FLKPKJALOBA = new Vector3[4];

	private RectTransform MPGMOGMKKCG;

	private IDHGLOLGFIM MNGIGOKJHPL;

	private JFBKFHIMOIB JFJFOJBJAPL;

	private readonly Vector3[] NEPOMAEAOFF = new Vector3[4];

	private uint IJOBDINNJPB;

	private uint DBEKDIEFCNE;

	private ulong JAGOMIEHBAD;

	private CEMEPHCIJDC EACKNJGEAEH;

	private readonly List<AKJNFJCLGCL> HFHDHNMKKBF = new List<AKJNFJCLGCL>(8);

	private readonly List<BAFGDOHJGHK> IMLCMFBNKLN = new List<BAFGDOHJGHK>(8);

	private InputField GMNONJHODBM;

	private bool FPOOAGELPOP;

	private Vector3 DJBNEEKFAIP;

	private IKGBEANNEMD IGBMGDLBMJD;

	private bool MNCBHKGGKHG;

	private Vector3 GAKCCEHEOEE;

	private PKOLPFPOGJG PGDILEPLGGK;

	private uint NGEJJHKMALF;

	private bool LLFKPBDHMKE;

	private int MDBMCAHBIMC;

	private bool KKEFAHEEHBF;

	private float IFMAOGCGMLD;

	private float GNHFPOEJGHD = 0.6f;

	private int LHCEPDKHAPK;

	private int MNDJCFJOCJN;

	private float FKFDCOANAFN;

	private string EMLGFDHHLDJ;

	private int HOHLFKDIMHB = int.MinValue;

	private int JNGIENCNOKH = int.MinValue;

	private int OLOGMGFDBCC = int.MinValue;

	private int OLKHLHHDEGJ = int.MinValue;

	private GCDGEIKGFKA CFIIKEHKPKP;

	private static float ANHFFAKMDBA = 50f;

	private static float FPOCDPNBLGD;

	private static float OKJAMGNCBIM;

	private static bool KEPCGDKAIKO;

	private static bool HAJJLDGJAPL;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text BIGBFHADIKG;

	private Text LDIMAGLOLCN;

	private Text ALECGJNLLNK;

	private GFButton GBKJOKCBADL;

	private GFButton MEINNPALLAK;

	private GFButton DODANKLOPFJ;

	private GFButton OMFMGBIJFIM;

	private Button HLBCLDBCECP;

	private Button EBMFKDCGBIM;

	private ScrollListChild HCEBENCGAJI;

	private ScrollListChild BFCBCPCAAIP;

	private ScrollListChild GPEDGBIDAEP;

	private ScrollListChild KGHEHEIPCPG;

	private ScrollListChild PNLACEAANMC;

	private ScrollListChild FAALMOIFKAC;

	private ScrollListChild APIADGLLCCJ;

	private ScrollListChild NCGIDJNAMEF;

	private ScrollListChild AODBCECGPOO;

	private SliderHelper ONMEJHDGAPP;

	private RectTransform JEDCPFPIGPG;

	private RectTransform CMGOPFPGHKK;

	private RectTransform KLCBGNNABIB;

	private Button DEPNDIAODIO;

	private Button NBLCGAIAPPE;

	private ScrollListChild AIMHAHMIPGM;

	private ScrollListChild GLLALFHAEMF;

	private RectTransform EGPIFHNHGOM;

	private RectTransform JIIHPLDMGNN;

	private RectTransform MKHIDAGGAKH;

	private RectTransform PJDBBBALLCE;

	private RectTransform EPMPLPGCNAN;

	private RectTransform DGLKICGMHOE;

	private Button GLIELLLBFGJ;

	private Button PDGNCCJFOMJ;

	private int KJLLFFFHGLL
	{
		get
		{
			uint num = LKPKEOCIFAI.PBKDJDIEMAG?.FENNNEDAGJL ?? 0;
			if (num == 0)
			{
				return 50;
			}
			return (int)num;
		}
	}

	private uint IAKAGCDMKIK => OAPJEDFGEFL.IDLNKEFBOMD();

	private float CEGLEAIEBLM => ONADOHNODHD.AEMFKJBMCCO(GNHFPOEJGHD);

	private float OLFGODDBMEL => ONADOHNODHD.NLGDLFHLBON(BDEGPCCNGBI);

	private float EPJJHMFHEFH => ONADOHNODHD.KLHEINMCPMB(BDEGPCCNGBI);

	private unsafe float HJFHMHPJFBK
	{
		get
		{
			//IL_0003: Invalid comparison between Unknown and I8
			*(float*)(nint)/*Error near IL_0002: Stack underflow*/ = (float)(*(double*)(nint)/*Error near IL_0001: Stack underflow*/);
			if ((long)/*Error near IL_0005: Stack underflow*/ < *(long*)(nint)/*Error near IL_0003: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0005: Read out of bounds.*/;
		}
	}

	private bool LNKBPNKHLBI => JHOHFMAHHDO != MBFJOLHGEEE.Idle;

	public unsafe static float KBDIEALPNNH
	{
		get
		{
			//IL_0003: Invalid comparison between Unknown and I8
			*(float*)(nint)/*Error near IL_0002: Stack underflow*/ = (float)(*(double*)(nint)/*Error near IL_0001: Stack underflow*/);
			if ((long)/*Error near IL_0005: Stack underflow*/ < *(long*)(nint)/*Error near IL_0003: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0005: Read out of bounds.*/;
		}
		set
		{
			ANHFFAKMDBA = Mathf.Max(0f, value);
		}
	}

	public static float MMGHNDMNKGA
	{
		get
		{
			return FPOCDPNBLGD;
		}
		set
		{
			FPOCDPNBLGD = Mathf.Max(0f, value);
		}
	}

	public static float POCJADMNJAA
	{
		get
		{
			return OKJAMGNCBIM;
		}
		set
		{
			OKJAMGNCBIM = Mathf.Max(0f, value);
		}
	}

	public static bool DIMPEAGHMEP
	{
		get
		{
			return KEPCGDKAIKO;
		}
		set
		{
			KEPCGDKAIKO = value;
		}
	}

	public static bool EPMDOKLBBKL
	{
		get
		{
			return HAJJLDGJAPL;
		}
		set
		{
			HAJJLDGJAPL = value;
		}
	}

	private static bool CFBMGMEFOPF(BAFGDOHJGHK IEELGIJIDAL, uint HGPFOIDPJJD)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)((double[])/*Error near IL_0005: Stack underflow*/)[-92] == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Read out of bounds.*/;
	}

	public void OOBMAFNFHCM()
	{
		if (BDEGPCCNGBI.HINKHPHGKJN)
		{
			FGMBPFICFDB();
			KLLDFBDAADE(GNHFPOEJGHD, IBDDEPCJOAK: false);
			LGPPDGFHFHP();
			JGBMEGBIGKP();
			IBECKEKEDMM(KOIOGLNOFPH: true);
			HHNLEMNDDGA(KOIOGLNOFPH: true);
		}
	}

	private void JGNONLLGJPC()
	{
		for (int i = 0; i < AOPJOENOIDC.Count; i++)
		{
			AOPJOENOIDC.get_Item(i)?.MHEEICBDOEE();
		}
		AOPJOENOIDC.Clear();
		APIADGLLCCJ?.PNIJEOPHBEE();
	}

	public AKPGGEHLCNM(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		RectTransform rectTransform = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBorn");
		if ((object)rectTransform != null)
		{
			rectTransform.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		}
		RectTransform jEDCPFPIGPG = JEDCPFPIGPG;
		if ((object)jEDCPFPIGPG != null)
		{
			jEDCPFPIGPG.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		}
		HPIEEMFHFAP();
		PAKOCAHENOM();
		MFLDFBBNBIN.IMEHFOJFKKB.GJINAEJONLE(Singleton<AccountNetCmdHandler>.Instance.GetUID(), IAKAGCDMKIK);
		MFLDFBBNBIN.DHHOLONLCKF.BKLNOBHICGJ(MDDKPAHMJPK);
		FOHDAFKDBMM.DHDLAENLEHO.BKLNOBHICGJ(EHFIBEEPNHD);
		if (BDEGPCCNGBI.HINKHPHGKJN || ICCLKILKKGL.IMEHFOJFKKB.GLHILHOKHFD)
		{
			MPALHICMPPN();
			CBDCLFJAFBI();
			AIJFDKNNHJA();
			PPFJLPBPNIJ();
		}
	}

	private void PGCLOLOKEMB()
	{
		InputField inputField = ODCIDFHDBCN();
		if (inputField != null)
		{
			inputField.text = string.Empty;
		}
		if (BIGBFHADIKG != null)
		{
			BIGBFHADIKG.text = string.Format("{0}{1}", "标记", AABKMMCPDMM.Count + 1);
		}
		if (inputField == null && LDIMAGLOLCN != null)
		{
			LDIMAGLOLCN.text = string.Empty;
		}
	}

	private void EEDHBAGKFPC()
	{
		InputField inputField = ODCIDFHDBCN();
		if (inputField != null)
		{
			inputField.onValueChanged.RemoveListener(PEGHHGOHHAP);
			inputField.onValidateInput = null;
		}
	}

	private bool LAIKPGANBGK(AKJNFJCLGCL OIAPNLFMIFI, EKBHOIHCBHH DMLAAAJAFLL)
	{
		if (OIAPNLFMIFI == null || DMLAAAJAFLL.EDNGIPAJIEK <= 0f)
		{
			return false;
		}
		RectTransform rectTransform = EJNOJMNAEKO();
		if (rectTransform == null)
		{
			OIAPNLFMIFI.FJCKNDEFDKB(IDJOLHPECMD: false);
			return false;
		}
		Vector2 mICLJJNHJEA = BKAPOFJCAEG.LGIGJKPPHIO(DMLAAAJAFLL.EDNGIPAJIEK, BDEGPCCNGBI.IOAHDOMAJCD, rectTransform.rect.size);
		if (mICLJJNHJEA.x <= 0f || mICLJJNHJEA.y <= 0f)
		{
			OIAPNLFMIFI.FJCKNDEFDKB(IDJOLHPECMD: false);
			return false;
		}
		Color dEMILDDLMBN = ((DMLAAAJAFLL.MIAAHFLBBPC.a > 0f) ? DMLAAAJAFLL.MIAAHFLBBPC : DAJPEDJKCPJ.IAEMHDLCLEH);
		OIAPNLFMIFI.PKBKGFGNFBL(1u, BNBIOBFBKGH(DMLAAAJAFLL.PKGABAEELAA), mICLJJNHJEA, HFOPHNKDKPL.BEMEGMEGDHL(DMLAAAJAFLL.LAFNMPJEFAO, DMLAAAJAFLL.HEAKDELLBPK), dEMILDDLMBN);
		return true;
	}

	private bool PPHAFEKCFPP()
	{
		if (DGGIHMBENFH == null || !DGGIHMBENFH.isActiveAndEnabled || DGGIHMBENFH.runtimeAnimatorController == null || DGGIHMBENFH.layerCount == 0)
		{
			return false;
		}
		bool flag = false;
		bool flag2 = false;
		AnimatorControllerParameter[] parameters = DGGIHMBENFH.parameters;
		foreach (AnimatorControllerParameter animatorControllerParameter in parameters)
		{
			if (animatorControllerParameter.type == AnimatorControllerParameterType.Trigger)
			{
				flag |= animatorControllerParameter.nameHash == BJDBFEGJJHE;
				flag2 |= animatorControllerParameter.nameHash == BEDBJPHDPEL;
			}
		}
		if ((flag & flag2) && DGGIHMBENFH.HasState(0, FOOGGFKAFBA))
		{
			return DGGIHMBENFH.HasState(0, HEFBOEIEPLC);
		}
		return false;
	}

	private void HPIEEMFHFAP()
	{
		ICCLKILKKGL.IMEHFOJFKKB.JPEHLEEGJHK();
		BDEGPCCNGBI = OAPJEDFGEFL.JLMICOGNMBA();
		NAMKKFCGHPD();
		NGFJNGIIKEM = INLPAECDCGI<Image>(new string[4] { "Root/GrpBg/GrpMapInfo/Content/GrpMap/Img_Map", "Root/GrpBg/GrpMaplnfo/Content/GrpMap/Img_Map", "GrpBg/GrpMapInfo/Content/GrpMap/Img_Map", "GrpBg/GrpMaplnfo/Content/GrpMap/Img_Map" });
		ODHEBIHJFJG = INLPAECDCGI<RectTransform>(new string[4] { "Root/GrpBg/GrpMapInfo/Content", "Root/GrpBg/GrpMaplnfo/Content", "GrpBg/GrpMapInfo/Content", "GrpBg/GrpMaplnfo/Content" });
		NCJNIAKGDKG = IIOABMACGMK.GetComponentInParent<Canvas>();
		CILENOJOINP = JIAEJFFKJKA();
		GNHFPOEJGHD = KNBNBNHKCDC.JJCKJLGNCMM(IAKAGCDMKIK, BDEGPCCNGBI.JMDOGCNAFMP, (BDEGPCCNGBI.EDLKPEIPPIG > 0f) ? BDEGPCCNGBI.EDLKPEIPPIG : EPJJHMFHEFH, OLFGODDBMEL, EPJJHMFHEFH);
		if (ODHEBIHJFJG != null)
		{
			MJNLPOOIMKM = ODHEBIHJFJG.gameObject.GetComponent<JIPDAMAMMOO>();
			if (MJNLPOOIMKM == null)
			{
				MJNLPOOIMKM = ODHEBIHJFJG.gameObject.AddComponent<JIPDAMAMMOO>();
			}
			MJNLPOOIMKM.LPGHBBNLIFA(this);
		}
		Image image = INLPAECDCGI<Image>(new string[1] { "Root/GrpBg/ImgBg/GrpBg/ImgBg1" });
		if (image != null)
		{
			KADCIIMOHBP = image.GetComponent<ENPAEDJGGME>();
			if (KADCIIMOHBP == null)
			{
				KADCIIMOHBP = image.gameObject.AddComponent<ENPAEDJGGME>();
			}
			KADCIIMOHBP.LPGHBBNLIFA(this);
		}
		if (BDEGPCCNGBI.HINKHPHGKJN)
		{
			FGMBPFICFDB();
		}
		IGKJPNCKFLK();
		KLLDFBDAADE(GNHFPOEJGHD, IBDDEPCJOAK: false);
	}

	private static bool MAHGMNEEHKD(Transform IEELGIJIDAL, ScrollListChild OKPCKJFLLPD)
	{
		if (IEELGIJIDAL != null && OKPCKJFLLPD != null)
		{
			return IEELGIJIDAL.IsChildOf(OKPCKJFLLPD.transform);
		}
		return false;
	}

	private void CPLBANDHOAK(Sprite IFECOKPIPNB)
	{
		MECLLHCJKBF = MECLLHCJKBF ?? new ANOPAFDFHCO();
		if (!MECLLHCJKBF.PFMOKNBCNKK(IFECOKPIPNB) && !OLLBHGOBJCJ)
		{
			OLLBHGOBJCJ = true;
			ICGIBJMKKJL.JDBICMFCDPD("[PlayerDetailsMap] map sprite visible mesh is invalid; custom marker placement falls back to the map rectangle.");
		}
	}

	private Vector2 BNBIOBFBKGH(Vector3 MJKKFAGFKPA)
	{
		Vector2 vector = BDEGPCCNGBI.AICHLLLHMPC(MJKKFAGFKPA);
		RectTransform rectTransform = EJNOJMNAEKO();
		if (rectTransform == null)
		{
			return Vector2.zero;
		}
		Rect rect = rectTransform.rect;
		return new Vector2((vector.x - rectTransform.pivot.x) * rect.width, (vector.y - rectTransform.pivot.y) * rect.height);
	}

	private void PFEMLOLBGFC()
	{
		KNEECLNOHBK(-1);
	}

	private void CHADPMEMHPA()
	{
		for (int i = 0; i < INEFCFDOOGA.Count; i++)
		{
			INEFCFDOOGA.get_Item(i)?.MHEEICBDOEE();
		}
		INEFCFDOOGA.Clear();
		GLLALFHAEMF?.PNIJEOPHBEE();
		if (MPGMOGMKKCG != null)
		{
			RectTransform mPGMOGMKKCG = MPGMOGMKKCG;
			if ((object)mPGMOGMKKCG != null)
			{
				mPGMOGMKKCG.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			}
		}
	}

	private void PCEEIBOMKLA()
	{
		if (!OPHAIKHBOMC(-1))
		{
			FKGILGIAGAD(GNHFPOEJGHD - 0.1f);
		}
	}

	private T INLPAECDCGI<T>(params string[] DPNDBEBCAGB) where T : Component
	{
		for (int i = 0; i < DPNDBEBCAGB.Length; i++)
		{
			Transform transform = IIOABMACGMK.Find(DPNDBEBCAGB[i]);
			if (!(transform == null))
			{
				T component = transform.GetComponent<T>();
				if (component != null)
				{
					return component;
				}
			}
		}
		return null;
	}

	private void AFLFJJEKODA()
	{
		JGNONLLGJPC();
		FIDGGMOKLDN();
		for (int i = 0; i < EECIJNKKGFE.Count; i++)
		{
			KNPANAOGODB CS_0024_003C_003E8__locals4 = new KNPANAOGODB();
			CS_0024_003C_003E8__locals4._003C_003E4__this = this;
			IKGBEANNEMD iKGBEANNEMD = EECIJNKKGFE.get_Item(i);
			Transform transform = APIADGLLCCJ?.JBJILGPFMHJ();
			if (!(transform == null))
			{
				CS_0024_003C_003E8__locals4.capturedData = iKGBEANNEMD;
				NCOLEKNNJJD nCOLEKNNJJD = new NCOLEKNNJJD(transform);
				nCOLEKNNJJD.PKBKGFGNFBL(HONIBKMHANK(iKGBEANNEMD.NOKBAEAGAHG));
				nCOLEKNNJJD.BIAOPJMJOEO(() =>
				{
					CS_0024_003C_003E8__locals4._003C_003E4__this.IAAHHKKHFMP(CS_0024_003C_003E8__locals4.capturedData);
				});
				nCOLEKNNJJD.AGHHMENBCAK(IDJOLHPECMD: true);
				AOPJOENOIDC.Add(nCOLEKNNJJD);
			}
		}
		if (EECIJNKKGFE.Count > 0)
		{
			IAAHHKKHFMP(NKFBEPNMNJI((IGBMGDLBMJD != null) ? IGBMGDLBMJD.IHCHOJFOAAJ : 0u) ?? EECIJNKKGFE.get_Item(0));
		}
		else
		{
			IGBMGDLBMJD = null;
			if (EBMFKDCGBIM != null)
			{
				EBMFKDCGBIM.interactable = false;
			}
			if (NBLCGAIAPPE != null)
			{
				NBLCGAIAPPE.interactable = false;
			}
		}
		NCLGNPOJPCM();
	}

	private void IBECKEKEDMM(bool KOIOGLNOFPH)
	{
		if (EACKNJGEAEH != null)
		{
			NNPMFOJLHLO nNPMFOJLHLO = DMAIBPDOCDD.NLLDHFAACJG;
			string text = OAPJEDFGEFL.AJADEGGNPFD();
			int num = nNPMFOJLHLO?.HJAJDIOHKIK ?? 0;
			int num2 = nNPMFOJLHLO?.AIIEFCPAAPD ?? 0;
			int num3 = nNPMFOJLHLO?.KMMKCHBBEIL ?? 0;
			int num4 = DMAIBPDOCDD.EEHCBCKHNHE.JCCMLADCCHB();
			if (KOIOGLNOFPH || !(EMLGFDHHLDJ == text) || HOHLFKDIMHB != num || JNGIENCNOKH != num2 || OLOGMGFDBCC != num3 || OLKHLHHDEGJ != num4)
			{
				EMLGFDHHLDJ = text;
				HOHLFKDIMHB = num;
				JNGIENCNOKH = num2;
				OLOGMGFDBCC = num3;
				OLKHLHHDEGJ = num4;
				EACKNJGEAEH.PKBKGFGNFBL(text, num, num2, num3, num4);
			}
		}
	}

	private bool FMHFGGKCBLO(Vector2 BBFNGFLLDGM)
	{
		RectTransform rectTransform = EJNOJMNAEKO();
		if (rectTransform == null)
		{
			return false;
		}
		Rect rect = rectTransform.rect;
		float num = FNCDDIHJILG * CEGLEAIEBLM;
		if (MECLLHCJKBF != null && MECLLHCJKBF.AFFJPPPMDLD)
		{
			return MECLLHCJKBF.JKOLFPIIHJJ(BBFNGFLLDGM, rect, num);
		}
		if (BBFNGFLLDGM.x - num >= rect.xMin && BBFNGFLLDGM.x + num <= rect.xMax && BBFNGFLLDGM.y - num >= rect.yMin)
		{
			return BBFNGFLLDGM.y + num <= rect.yMax;
		}
		return false;
	}

	private void FIDGGMOKLDN()
	{
		EECIJNKKGFE.Clear();
		List<IKGBEANNEMD> list = LKPKEOCIFAI.HIIIMHOCAOC?.GetList();
		if (list == null)
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			IKGBEANNEMD iKGBEANNEMD = list.get_Item(i);
			if (iKGBEANNEMD != null && iKGBEANNEMD.IHCHOJFOAAJ != 0)
			{
				EECIJNKKGFE.Add(iKGBEANNEMD);
			}
		}
		EECIJNKKGFE.Sort((IKGBEANNEMD left, IKGBEANNEMD right) => left.IHCHOJFOAAJ.CompareTo(right.IHCHOJFOAAJ));
	}

	private void EOHDMPLKJJH()
	{
		IHKJJLBLNHI?.DMLHJAMGMAB(IJOBDINNJPB);
		MNGIGOKJHPL?.MHEEICBDOEE();
		MNGIGOKJHPL = null;
		IJOBDINNJPB = 0u;
		AODBCECGPOO?.PNIJEOPHBEE();
		ScrollListChild aODBCECGPOO = AODBCECGPOO;
		if ((object)aODBCECGPOO != null)
		{
			aODBCECGPOO.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		}
	}

	private void NAMKKFCGHPD()
	{
		bool hINKHPHGKJN = BDEGPCCNGBI.HINKHPHGKJN;
		JIIHPLDMGNN?.gameObject.JMHGAPHAOEO(hINKHPHGKJN);
		MKHIDAGGAKH?.gameObject.JMHGAPHAOEO(hINKHPHGKJN);
		PJDBBBALLCE?.gameObject.JMHGAPHAOEO(hINKHPHGKJN);
		EPMPLPGCNAN?.gameObject.JMHGAPHAOEO(!hINKHPHGKJN);
	}

	private void IAAHHKKHFMP(IKGBEANNEMD DMLAAAJAFLL)
	{
		IGBMGDLBMJD = DMLAAAJAFLL;
		for (int i = 0; i < AOPJOENOIDC.Count; i++)
		{
			bool aEGBDPPNNHC = i < EECIJNKKGFE.Count && DMLAAAJAFLL != null && EECIJNKKGFE.get_Item(i).IHCHOJFOAAJ == DMLAAAJAFLL.IHCHOJFOAAJ;
			AOPJOENOIDC.get_Item(i)?.OCJHPGDFPFE(aEGBDPPNNHC);
		}
		BKPDCAOIFMN();
		NCLGNPOJPCM();
		IEKDJOLLHEA();
	}

	private void OOABFLPKKOF()
	{
		JHOHFMAHHDO = MBFJOLHGEEE.Idle;
		uint jFLEDLLBLAF = JFLEDLLBLAF;
		if (jFLEDLLBLAF == 0 || jFLEDLLBLAF == BDEGPCCNGBI.JMDOGCNAFMP)
		{
			JFLEDLLBLAF = 0u;
		}
		else
		{
			PJJKJPOMLGM(jFLEDLLBLAF);
		}
	}

	private static bool HECAPJHMAEI()
	{
		GBOPGKBJMFI gBOPGKBJMFI = DMAIBPDOCDD.MHLBKMBMMJI;
		if (gBOPGKBJMFI != null)
		{
			return gBOPGKBJMFI.JLKAOBMDGLP == GBOPGKBJMFI.AFFGBMCACNC.Online;
		}
		return true;
	}

	private bool LHKHFGGIJCJ(EKBHOIHCBHH DMLAAAJAFLL, out GHCJGELIJML BBBCBJOMFIE)
	{
		BBBCBJOMFIE = null;
		LKPOBDHKNKA lKPOBDHKNKA = JCFBEKBMEJI.DALEECININJ;
		if (lKPOBDHKNKA == null)
		{
			return false;
		}
		if (DMLAAAJAFLL.DBOHNGAAECE != 0)
		{
			if (lKPOBDHKNKA.KMPCABJPFMF(DMLAAAJAFLL.DBOHNGAAECE, out BBBCBJOMFIE))
			{
				return BBBCBJOMFIE != null;
			}
			return false;
		}
		if (!OELPNCEHFFN.HOHJNDDIPMC(DMLAAAJAFLL.BJHIGAPDGBP, out var MDGKPNMCALN))
		{
			return false;
		}
		MILELMBOCLO mILELMBOCLO = KIAJOKALMMB();
		if (!mILELMBOCLO.AFFJPPPMDLD || !lKPOBDHKNKA.KMPCABJPFMF(mILELMBOCLO.DBOHNGAAECE, out BBBCBJOMFIE) || BBBCBJOMFIE == null)
		{
			BBBCBJOMFIE = null;
			return false;
		}
		IReadOnlyList<BAFGDOHJGHK> readOnlyList = BBBCBJOMFIE.CPKAEMIMMKK;
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			if (readOnlyList.get_Item(i) != null && readOnlyList.get_Item(i).AEBGIGLHENM == MDGKPNMCALN)
			{
				return true;
			}
		}
		BBBCBJOMFIE = null;
		return false;
	}

	private bool AGFJIJOCDHK(out NHBPMKLECML KFDHPCJLIPL)
	{
		KFDHPCJLIPL = default;
		RectTransform rectTransform = EJNOJMNAEKO();
		RectTransform rectTransform2 = IHENDJBIBNN();
		Rect gHIHNFMHHOA = FAOBMLKHNGB(rectTransform2);
		RectTransform rectTransform3 = DGAJDOLJJCO();
		bool flag = rectTransform3 == null;
		if (flag)
		{
			rectTransform3 = PNNNOKOOBJE();
			if (!AOAILPJEEFJ)
			{
				AOAILPJEEFJ = true;
				ICGIBJMKKJL.JDBICMFCDPD("[PlayerDetailsMap] missing Root/Trans_BubbleEllipse, fallback to legacy bubble ellipse ratios.");
			}
		}
		RectTransform rectTransform4 = KFGLEEJCBFD();
		if (rectTransform == null || rectTransform2 == null || rectTransform3 == null || rectTransform4 == null)
		{
			return false;
		}
		Rect rect = rectTransform3.rect;
		Vector2 size = rect.size;
		if (size.x <= 0.0001f || size.y <= 0.0001f)
		{
			return false;
		}
		float num;
		if (FPOCDPNBLGD > 0f)
		{
			num = FPOCDPNBLGD;
		}
		else
		{
			num = (flag ? (size.x * 0.86f) : size.x);
		}
		float num2;
		if (OKJAMGNCBIM > 0f)
		{
			num2 = OKJAMGNCBIM;
		}
		else
		{
			num2 = (flag ? (size.y * 0.64f) : size.y);
		}
		KFDHPCJLIPL = new NHBPMKLECML
		{
			FPNONOHPDHI = rectTransform,
			EPMPEPJEPOA = rectTransform2,
			GHIHNFMHHOA = gHIHNFMHHOA,
			LCKEDANPIDG = rectTransform3,
			DAJAOCGNKLF = rectTransform4,
			LLNFIDOBHCG = rect.center,
			EAEOCKOMKAO = new Vector2(Mathf.Max(1f, num * 0.5f), Mathf.Max(1f, num2 * 0.5f)),
			PNMNDEILBFP = KEPCGDKAIKO
		};
		return true;
	}

	private void PEOAABCKDGJ(RectTransform GKDMIBHGCOH, bool ECACABAAFDJ)
	{
		if (GKDMIBHGCOH != null)
		{
			GKDMIBHGCOH.gameObject.JMHGAPHAOEO(ECACABAAFDJ);
		}
	}

	private void IGKJPNCKFLK()
	{
		COANGGBHGEN = GDKBOHJGAOC(GPEDGBIDAEP);
		LGPPDGFHFHP();
	}

	private void LNBKEBOGDPE()
	{
		LCFFCOOHHJJ();
		OIJLOHPILHH();
		JHOHFMAHHDO = MBFJOLHGEEE.FadingOut;
		DGGIHMBENFH.ResetTrigger(BEDBJPHDPEL);
		DGGIHMBENFH.SetTrigger(BJDBFEGJJHE);
	}

	private void MDIOAEFNGPM()
	{
		NAMKKFCGHPD();
		if (!BDEGPCCNGBI.HINKHPHGKJN)
		{
			IGDACJALNMD.Clear();
			HHLLPEPOFED();
			JGBMEGBIGKP();
			return;
		}
		GNHFPOEJGHD = KNBNBNHKCDC.JJCKJLGNCMM(IAKAGCDMKIK, BDEGPCCNGBI.JMDOGCNAFMP, BDEGPCCNGBI.EDLKPEIPPIG, OLFGODDBMEL, EPJJHMFHEFH);
		KLLDFBDAADE(GNHFPOEJGHD, IBDDEPCJOAK: false);
		LGPPDGFHFHP();
		OPIIAMJLHKC();
		JGBMEGBIGKP();
		HHNLEMNDDGA(KOIOGLNOFPH: true);
		CJJOLACCFIJ();
	}

	private RectTransform GDKBOHJGAOC(ScrollListChild OKPCKJFLLPD)
	{
		if (OKPCKJFLLPD == null)
		{
			return null;
		}
		OKPCKJFLLPD.PNIJEOPHBEE();
		Transform transform = OKPCKJFLLPD.JBJILGPFMHJ();
		if (transform == null)
		{
			return null;
		}
		transform.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		return (transform as RectTransform) ?? transform.GetComponent<RectTransform>();
	}

	private void HKFJKNPKBFG()
	{
		EFPIKEDELEK();
		HHLLPEPOFED();
	}

	private void KNEECLNOHBK(int MAFGBGEHLBJ)
	{
		if (LHCEPDKHAPK == MAFGBGEHLBJ)
		{
			LHCEPDKHAPK = 0;
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BIGBFHADIKG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Placeholder");
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		GBKJOKCBADL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Mark");
		MEINNPALLAK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Increase");
		DODANKLOPFJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Reduce");
		OMFMGBIJFIM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnClose");
		HLBCLDBCECP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Cancel");
		EBMFKDCGBIM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Create");
		HCEBENCGAJI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_PlaceName");
		BFCBCPCAAIP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Area");
		GPEDGBIDAEP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Player");
		KGHEHEIPCPG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Event");
		PNLACEAANMC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Direction");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		APIADGLLCCJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content_PinList");
		NCGIDJNAMEF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Weather");
		AODBCECGPOO = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_ESMapQuest");
		ONMEJHDGAPP = EBPOFLJGDIC.GMBACJEEACH<SliderHelper>("mGrpSlider");
		JEDCPFPIGPG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Right");
		CMGOPFPGHKK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_MarkList");
		KLCBGNNABIB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PinList");
		DEPNDIAODIO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_DeletePin");
		NBLCGAIAPPE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_ConfirmModifyPin");
		AIMHAHMIPGM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_AreaName");
		GLLALFHAEMF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_InteractiveList");
		EGPIFHNHGOM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BubbleEllipse");
		JIIHPLDMGNN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpMapInfo");
		MKHIDAGGAKH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpAction");
		PJDBBBALLCE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpResize");
		EPMPLPGCNAN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNone");
		DGLKICGMHOE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTrack");
		GLIELLLBFGJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Track");
		PDGNCCJFOMJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_TrackCancel");
	}

	private void EHFIBEEPNHD(ulong OOBKKGPNJOK, uint PAPNJOHELJJ)
	{
		if (AECBLFCGIBF == OOBKKGPNJOK && LAKDJGKAAIP == PAPNJOHELJJ)
		{
			GLKPGKDFGEG();
			AKEINJFHIBF(LDMHEHEFKNL: false);
			if (CFIIKEHKPKP == GCDGEIKGFKA.CustomMarker)
			{
				OBEFAPIDOOG();
			}
			if (IAKAGCDMKIK == PAPNJOHELJJ && Singleton<AccountNetCmdHandler>.Instance.GetUID() == OOBKKGPNJOK)
			{
				HHNLEMNDDGA(KOIOGLNOFPH: true);
			}
		}
	}

	private void PEGHHGOHHAP(string IMBDBDFDNLH)
	{
		string text = ODGFHEAPBFO(IMBDBDFDNLH);
		if (text != (IMBDBDFDNLH ?? string.Empty))
		{
			InputField inputField = ODCIDFHDBCN();
			if (inputField != null)
			{
				inputField.text = text;
				inputField.caretPosition = text.Length;
				inputField.selectionAnchorPosition = text.Length;
				inputField.selectionFocusPosition = text.Length;
			}
			else if (LDIMAGLOLCN != null)
			{
				LDIMAGLOLCN.text = text;
			}
		}
		IEKDJOLLHEA();
	}

	private void AKEINJFHIBF(bool LDMHEHEFKNL)
	{
		if (MNCBHKGGKHG)
		{
			MNCBHKGGKHG = false;
			if (LDMHEHEFKNL)
			{
				HHNLEMNDDGA(KOIOGLNOFPH: true);
			}
		}
	}

	private bool EBGBNFLJFLC(uint CECFCELDKHO)
	{
		if (!OELPNCEHFFN.JPIANJJIKJM(CECFCELDKHO, out var PFFMPCEFEEN))
		{
			return false;
		}
		PlayerDetailsCustomMapMarkerData playerDetailsCustomMapMarkerData = KIIPEIBIMKF(PFFMPCEFEEN);
		if (playerDetailsCustomMapMarkerData == null)
		{
			return false;
		}
		FJMJOOEELHN(playerDetailsCustomMapMarkerData);
		return true;
	}

	private Vector3 DKNCCKCLHKF(Vector2 AGGJPFNCODF)
	{
		return new Vector3(Mathf.Lerp(BDEGPCCNGBI.LNCPGHKBIDB.x, BDEGPCCNGBI.LNCPGHKBIDB.x + BDEGPCCNGBI.IOAHDOMAJCD.x, AGGJPFNCODF.x), 0f, Mathf.Lerp(BDEGPCCNGBI.LNCPGHKBIDB.y, BDEGPCCNGBI.LNCPGHKBIDB.y + BDEGPCCNGBI.IOAHDOMAJCD.y, AGGJPFNCODF.y));
	}

	[CompilerGenerated]
	private void PNKDDGDCDDK(object NAPOICNDPCB)
	{
		IOEECCIPCNB = null;
		if (CFIIKEHKPKP == GCDGEIKGFKA.None)
		{
			RectTransform jEDCPFPIGPG = JEDCPFPIGPG;
			if ((object)jEDCPFPIGPG != null)
			{
				jEDCPFPIGPG.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			}
		}
	}

	private void HHKNOKBEBFH(int INLLLLLKLDA)
	{
		for (int i = Mathf.Max(0, INLLLLLKLDA); i < HFHDHNMKKBF.Count; i++)
		{
			HFHDHNMKKBF.get_Item(i)?.FJCKNDEFDKB(IDJOLHPECMD: false);
		}
	}

	private void CJJOLACCFIJ()
	{
		ICCLKILKKGL iCCLKILKKGL = ICCLKILKKGL.IMEHFOJFKKB;
		if (iCCLKILKKGL.MLCCMEPDDGO == iCCLKILKKGL.FHBLCKGFABL)
		{
			AIHEJFOAPCL();
		}
	}

	private void GAJCLGDEBBO(EKBHOIHCBHH DMLAAAJAFLL, GHCJGELIJML BBBCBJOMFIE)
	{
		EEAPPFOGILO CS_0024_003C_003E8__locals15 = new EEAPPFOGILO();
		CS_0024_003C_003E8__locals15._003C_003E4__this = this;
		if (MNGIGOKJHPL == null)
		{
			return;
		}
		if (BBBCBJOMFIE != null && (DMLAAAJAFLL.AFCKCGOPEPP == GMKOGKNBNCK.Quest || DMLAAAJAFLL.PNJFNFMIEAA == PABGMDOBDPM.Doing || DMLAAAJAFLL.PNJFNFMIEAA == PABGMDOBDPM.CanFinish))
		{
			DLJCHKFKBGL CS_0024_003C_003E8__locals11 = new DLJCHKFKBGL();
			CS_0024_003C_003E8__locals11.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals15;
			CS_0024_003C_003E8__locals11.groupId = BBBCBJOMFIE.NIGNAOPNOIE;
			MILELMBOCLO mILELMBOCLO = KIAJOKALMMB();
			bool nMAELDPFMAB = mILELMBOCLO.AFFJPPPMDLD && mILELMBOCLO.DBOHNGAAECE == CS_0024_003C_003E8__locals11.groupId;
			MNGIGOKJHPL.HGGPOBMLFJP(BNDDNOOCKKD: true, nMAELDPFMAB, () =>
			{
				JCFBEKBMEJI.DALEECININJ?.HJPFFNLOEJO(CS_0024_003C_003E8__locals11.groupId);
				CS_0024_003C_003E8__locals11.CS_0024_003C_003E8__locals1._003C_003E4__this.EOHDMPLKJJH();
			}, () =>
			{
				JCFBEKBMEJI.DALEECININJ?.LNKCGDNGJHO(CS_0024_003C_003E8__locals11.groupId);
				CS_0024_003C_003E8__locals11.CS_0024_003C_003E8__locals1._003C_003E4__this.EOHDMPLKJJH();
			});
		}
		else
		{
			bool flag = NHKHLLMKMPL.PNOCIDPMIFE(DMLAAAJAFLL);
			bool nMAELDPFMAB2 = flag && MFLDFBBNBIN.IMEHFOJFKKB.JAPJOJJLCLN(DMLAAAJAFLL.ABDKPCKMDAI);
			CS_0024_003C_003E8__locals15.capturedData = DMLAAAJAFLL;
			MNGIGOKJHPL.HGGPOBMLFJP(flag, nMAELDPFMAB2, () =>
			{
				MFLDFBBNBIN.IMEHFOJFKKB.ANIGDBPNDFE(CS_0024_003C_003E8__locals15.capturedData);
				CS_0024_003C_003E8__locals15._003C_003E4__this.EOHDMPLKJJH();
			}, () =>
			{
				MFLDFBBNBIN.IMEHFOJFKKB.KHHPDJJLNGA(CS_0024_003C_003E8__locals15._003C_003E4__this.IAKAGCDMKIK);
				CS_0024_003C_003E8__locals15._003C_003E4__this.EOHDMPLKJJH();
			});
		}
	}

	private void KKNGPBNNPCP()
	{
		MDBMCAHBIMC++;
		DDOLADDPEDI(GDOHPHAFIEO: false);
	}

	private void LAENNAALMIA()
	{
		EAKKNMPNGHJ();
		APIADGLLCCJ?.PNIJEOPHBEE();
	}

	private void FKGILGIAGAD(float MILFLGMEPPI)
	{
		IOHBKOAMCIM(Mathf.Clamp(MILFLGMEPPI, OLFGODDBMEL, EPJJHMFHEFH));
	}

	private InputField ODCIDFHDBCN()
	{
		if (FPOOAGELPOP)
		{
			return GMNONJHODBM;
		}
		FPOOAGELPOP = true;
		GMNONJHODBM = JACHLPKCLPH(LDIMAGLOLCN);
		if (GMNONJHODBM == null && BIGBFHADIKG != null)
		{
			GMNONJHODBM = JACHLPKCLPH(BIGBFHADIKG);
		}
		return GMNONJHODBM;
	}

	private NNGHJAJIFFM GOCABAOMPNG()
	{
		return ONADOHNODHD.LNODJAJCKKC(GNHFPOEJGHD, OLFGODDBMEL, EPJJHMFHEFH);
	}

	private bool DLALGENHNPA()
	{
		return AABKMMCPDMM.Count < KJLLFFFHGLL;
	}

	private RectTransform JIAEJFFKJKA()
	{
		Transform transform = IIOABMACGMK;
		while (transform != null)
		{
			Transform transform2 = transform.Find("Root/GrpTop");
			if (transform2 != null)
			{
				return (transform2 as RectTransform) ?? transform2.GetComponent<RectTransform>();
			}
			transform = transform.parent;
		}
		return null;
	}

	private void CPKMPFHDBDO(float LNMBPJHDCHD)
	{
		if (!(Mathf.Abs(LNMBPJHDCHD) <= 0.01f))
		{
			float num = Mathf.Clamp(LNMBPJHDCHD, -1f, 1f);
			IOHBKOAMCIM(GNHFPOEJGHD + num * 0.12f);
		}
	}

	private bool OPHAIKHBOMC(int MAFGBGEHLBJ)
	{
		if (MNDJCFJOCJN != MAFGBGEHLBJ)
		{
			return false;
		}
		MNDJCFJOCJN = 0;
		return true;
	}

	private static string ODGFHEAPBFO(string IMBDBDFDNLH)
	{
		if (!string.IsNullOrEmpty(IMBDBDFDNLH))
		{
			return KBEBLHEANKM.IEBJMHPDBMB(IMBDBDFDNLH, 16);
		}
		return string.Empty;
	}

	private void CMMFOIKKGEN()
	{
		IOEECCIPCNB?.CMDIPCEEPHO();
		IOEECCIPCNB = null;
	}

	private void AIJFDKNNHJA()
	{
		bool flag = LBKIEKEGODH.JIJMPHDCPLJ() != DFBCCPBCCKC.Endgame;
		NCGIDJNAMEF?.gameObject.JMHGAPHAOEO(flag);
		if (flag)
		{
			Transform transform = NCGIDJNAMEF?.JBJILGPFMHJ();
			if (!(transform == null))
			{
				bool fCHEJIGGIKG = KNBNBNHKCDC.IJJJIBHGKEI(IAKAGCDMKIK, FCHEJIGGIKG: true);
				EACKNJGEAEH = new CEMEPHCIJDC(transform, fCHEJIGGIKG, EEBDHNJMOEE);
				EACKNJGEAEH.CFIMEKCGCKE(!LBKIEKEGODH.NNLPLAFNKEC());
				EACKNJGEAEH.AGHHMENBCAK(IDJOLHPECMD: true);
				IBECKEKEDMM(KOIOGLNOFPH: true);
			}
		}
	}

	private void FNEBHMGPNDE(uint PAPNJOHELJJ, string CDDHFHBBCMD, bool IBCEOPIGGFG)
	{
		if (IGBMGDLBMJD == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[PlayerDetailsMap] custom marker pin icon is not selected.");
			return;
		}
		if (!DLALGENHNPA())
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2017017));
			ICGIBJMKKJL.HCACLDKOOCC($"[PlayerDetailsMap] custom marker count reaches limit: {KJLLFFFHGLL}.");
			return;
		}
		PlayerDetailsCustomMapMarkerData playerDetailsCustomMapMarkerData = new PlayerDetailsCustomMapMarkerData
		{
			Id = FOHDAFKDBMM.EIKKMJIAOMI(AABKMMCPDMM),
			StageId = PAPNJOHELJJ,
			WorldX = DJBNEEKFAIP.x,
			WorldZ = DJBNEEKFAIP.z,
			DisplayName = CDDHFHBBCMD,
			PinIconId = IGBMGDLBMJD.IHCHOJFOAAJ,
			IconPath = OAPJEDFGEFL.OKBKOOIDHFD(IGBMGDLBMJD.NOKBAEAGAHG)
		};
		AABKMMCPDMM.Add(playerDetailsCustomMapMarkerData);
		FOHDAFKDBMM.EMIPHNEDBMN(Singleton<AccountNetCmdHandler>.Instance.GetUID(), PAPNJOHELJJ, AABKMMCPDMM);
		if (IBCEOPIGGFG)
		{
			MFLDFBBNBIN.IMEHFOJFKKB.ANIGDBPNDFE(NFEIANOIIDI(playerDetailsCustomMapMarkerData));
		}
		AKEINJFHIBF(LDMHEHEFKNL: false);
		CDCDFEFLHOF();
		HHNLEMNDDGA(KOIOGLNOFPH: true);
		IHKJJLBLNHI?.PDMONJJKONK(OELPNCEHFFN.NBMCFDKOGDO(playerDetailsCustomMapMarkerData.Id));
		OBEFAPIDOOG();
	}

	private void KGGKGPFCLGB(float MILFLGMEPPI, Vector2 HBNPAMGDNCB)
	{
		float num = Mathf.Clamp(MILFLGMEPPI, OLFGODDBMEL, EPJJHMFHEFH);
		if (!(ODHEBIHJFJG == null) && !Mathf.Approximately(num, GNHFPOEJGHD))
		{
			Camera cam = KKANDJNIJDG();
			if (!RectTransformUtility.ScreenPointToWorldPointInRectangle(ODHEBIHJFJG, HBNPAMGDNCB, cam, out var worldPoint))
			{
				KLLDFBDAADE(num, IBDDEPCJOAK: true);
			}
			else
			{
				KLLDFBDAADE(num, IBDDEPCJOAK: true, worldPoint);
			}
		}
	}

	private void PFLAHPELADP()
	{
		GPIBFPIMPDE(IBCEOPIGGFG: false);
	}

	private static EKBHOIHCBHH NFEIANOIIDI(PlayerDetailsCustomMapMarkerData GKDMIBHGCOH)
	{
		if (GKDMIBHGCOH == null)
		{
			return default;
		}
		return new EKBHOIHCBHH
		{
			BJHIGAPDGBP = OELPNCEHFFN.NBMCFDKOGDO(GKDMIBHGCOH.Id),
			ABDKPCKMDAI = BJGJCOHLBAE.NBMCFDKOGDO(GKDMIBHGCOH.Id),
			PKGABAEELAA = new Vector3(GKDMIBHGCOH.WorldX, 0f, GKDMIBHGCOH.WorldZ),
			MHEOFPKFHEI = GKDMIBHGCOH.IconPath,
			HEAKDELLBPK = GKDMIBHGCOH.DisplayName,
			AFCKCGOPEPP = GMKOGKNBNCK.CustomMarker,
			IKCBLPCLLLK = HFOPHNKDKPL.HLNBPANKCND(GKDMIBHGCOH)
		};
	}

	private void BMDBNAFHEOL()
	{
		if (DLIOFFJMGDH == null || !BDEGPCCNGBI.HINKHPHGKJN)
		{
			DLIOFFJMGDH?.BNMIMODLHDJ();
			return;
		}
		NOIBENINIII nOIBENINIII = PLLACMJHICP();
		if (nOIBENINIII == null || !MFLDFBBNBIN.IMEHFOJFKKB.HPNFMJKKGCA(IAKAGCDMKIK, out var PLAJFLGINOI))
		{
			DLIOFFJMGDH.BNMIMODLHDJ();
			return;
		}
		Vector3 vector = nOIBENINIII.COAJIAIFHLN.NNIKPDKALCI;
		Vector3 pKGABAEELAA = PLAJFLGINOI.DLDENPJKBFL.PKGABAEELAA;
		ICCLKILKKGL iCCLKILKKGL = ICCLKILKKGL.IMEHFOJFKKB;
		if (iCCLKILKKGL.GLHILHOKHFD)
		{
			uint num = iCCLKILKKGL.NLBFOLAIDFD(vector);
			uint num2 = iCCLKILKKGL.NLBFOLAIDFD(pKGABAEELAA);
			if (num == 0 || num2 == 0 || num != num2 || iCCLKILKKGL.MLCCMEPDDGO != num)
			{
				DLIOFFJMGDH.BNMIMODLHDJ();
				return;
			}
		}
		DLIOFFJMGDH.FJCKNDEFDKB(BNBIOBFBKGH(vector), BNBIOBFBKGH(pKGABAEELAA));
	}

	private void KDOOCHEPKAC(List<EKBHOIHCBHH> JNPKKNPHAOK)
	{
		if (JNPKKNPHAOK == null)
		{
			return;
		}
		GHCJGELIJML gHCJGELIJML = FLACEKPAMAE(IMLCMFBNKLN);
		if (!DLLDAEDFBOF.LJOPGANNILO(gHCJGELIJML, out var CANCDAMJPBC))
		{
			return;
		}
		uint num = gHCJGELIJML.NIGNAOPNOIE;
		uint hGPFOIDPJJD = IAKAGCDMKIK;
		for (int i = 0; i < IMLCMFBNKLN.Count; i++)
		{
			BAFGDOHJGHK bAFGDOHJGHK = IMLCMFBNKLN.get_Item(i);
			if (CFBMGMEFOPF(bAFGDOHJGHK, hGPFOIDPJJD))
			{
				JNPKKNPHAOK.Add(new EKBHOIHCBHH
				{
					BJHIGAPDGBP = OELPNCEHFFN.OGDOEIAEDJA(bAFGDOHJGHK.AEBGIGLHENM),
					PKGABAEELAA = bAFGDOHJGHK.CHNEFAODPAD,
					MHEOFPKFHEI = CANCDAMJPBC.MHEOFPKFHEI,
					MDNDIBPPOFD = CANCDAMJPBC.MDNDIBPPOFD,
					MIAAHFLBBPC = CANCDAMJPBC.MIAAHFLBBPC,
					HEAKDELLBPK = gHCJGELIJML.MOLMKCBPIAH,
					AFCKCGOPEPP = GMKOGKNBNCK.Quest,
					DBOHNGAAECE = num,
					PNJFNFMIEAA = gHCJGELIJML.BFNMHCFDELN,
					IKCBLPCLLLK = HFOPHNKDKPL.APMMPCAAJID(num, bAFGDOHJGHK)
				});
			}
		}
	}

	private void HNPFCELKMPG()
	{
		PFDIMDJNJFH(1);
	}

	private void JGBMEGBIGKP()
	{
		GHCJGELIJML gHCJGELIJML = FLACEKPAMAE(IMLCMFBNKLN);
		uint mBEJEOAELJK = gHCJGELIJML?.NIGNAOPNOIE ?? 0;
		Color fLEBDCEIKGG = (DLLDAEDFBOF.LJOPGANNILO(gHCJGELIJML, out var CANCDAMJPBC) ? CANCDAMJPBC.MIAAHFLBBPC : DAJPEDJKCPJ.IAEMHDLCLEH);
		int num = 0;
		for (int i = 0; i < IMLCMFBNKLN.Count; i++)
		{
			AKJNFJCLGCL aKJNFJCLGCL = HPBAILDJPHC(num);
			if (aKJNFJCLGCL == null)
			{
				break;
			}
			if (ACLCEPGHAGE(aKJNFJCLGCL, IMLCMFBNKLN.get_Item(i), mBEJEOAELJK, fLEBDCEIKGG))
			{
				num++;
			}
		}
		for (int j = 0; j < IGDACJALNMD.Count; j++)
		{
			EKBHOIHCBHH dMLAAAJAFLL = IGDACJALNMD.get_Item(j);
			if (dMLAAAJAFLL.AFCKCGOPEPP == GMKOGKNBNCK.Event && !(dMLAAAJAFLL.EDNGIPAJIEK <= 0f))
			{
				AKJNFJCLGCL aKJNFJCLGCL2 = HPBAILDJPHC(num);
				if (aKJNFJCLGCL2 == null)
				{
					break;
				}
				if (LAIKPGANBGK(aKJNFJCLGCL2, dMLAAAJAFLL))
				{
					num++;
				}
			}
		}
		HHKNOKBEBFH(num);
	}

	private void OBEFAPIDOOG()
	{
		if (CFIIKEHKPKP == GCDGEIKGFKA.None)
		{
			return;
		}
		if (CFIIKEHKPKP == GCDGEIKGFKA.CustomMarker)
		{
			AKEINJFHIBF(LDMHEHEFKNL: true);
			GLKPGKDFGEG();
		}
		CFIIKEHKPKP = GCDGEIKGFKA.None;
		EHCFIJHIOHD(NGADOECMJMP: false);
		CMMFOIKKGEN();
		GameObject gameObject = ((JEDCPFPIGPG != null) ? JEDCPFPIGPG.gameObject : null);
		float num = ((CDJCLHIBPNH != null) ? CDJCLHIBPNH.m_FadeOutTime : 0f);
		if (gameObject == null || !gameObject.activeSelf || NJHPABOLGIA == null || num <= 0f)
		{
			if ((object)gameObject != null)
			{
				gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			}
			return;
		}
		NJHPABOLGIA.ResetTrigger(HJENDJDIJEA);
		NJHPABOLGIA.SetTrigger(GAAOJPBJLCL);
		IOEECCIPCNB = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(num, (object NAPOICNDPCB) =>
		{
			IOEECCIPCNB = null;
			if (CFIIKEHKPKP == GCDGEIKGFKA.None)
			{
				RectTransform jEDCPFPIGPG = JEDCPFPIGPG;
				if ((object)jEDCPFPIGPG != null)
				{
					jEDCPFPIGPG.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
				}
			}
		});
	}

	private void JIMNNAJOAOG()
	{
		uint jFLEDLLBLAF = JFLEDLLBLAF;
		JFLEDLLBLAF = 0u;
		if (jFLEDLLBLAF == 0 || jFLEDLLBLAF == BDEGPCCNGBI.JMDOGCNAFMP)
		{
			return;
		}
		ICCLKILKKGL iCCLKILKKGL = ICCLKILKKGL.IMEHFOJFKKB;
		GOMPKAKEGOL bDEGPCCNGBI = OAPJEDFGEFL.JLMICOGNMBA(jFLEDLLBLAF);
		if (bDEGPCCNGBI.JMDOGCNAFMP == 0 || !iCCLKILKKGL.FNLGCMJABCJ(jFLEDLLBLAF))
		{
			OFHBHMCLNGA(BDEGPCCNGBI.JMDOGCNAFMP);
			return;
		}
		GOMPKAKEGOL bDEGPCCNGBI2 = BDEGPCCNGBI;
		string cMCNBAKCGDI = CMCNBAKCGDI;
		BDEGPCCNGBI = bDEGPCCNGBI;
		if (BDEGPCCNGBI.HINKHPHGKJN && !FGMBPFICFDB())
		{
			BDEGPCCNGBI = bDEGPCCNGBI2;
			CMCNBAKCGDI = cMCNBAKCGDI;
			FGMBPFICFDB();
			OFHBHMCLNGA(bDEGPCCNGBI2.JMDOGCNAFMP);
		}
		MDIOAEFNGPM();
	}

	private AKJNFJCLGCL HPBAILDJPHC(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < 0 || BFCBCPCAAIP == null)
		{
			return null;
		}
		while (HFHDHNMKKBF.Count <= JFDBEBMJNEE)
		{
			Transform transform = BFCBCPCAAIP.DADLGCOOECC();
			RectTransform rectTransform = (transform as RectTransform) ?? transform?.GetComponent<RectTransform>();
			if (rectTransform == null)
			{
				return null;
			}
			HFHDHNMKKBF.Add(new AKJNFJCLGCL(rectTransform));
		}
		return HFHDHNMKKBF.get_Item(JFDBEBMJNEE);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private string IEJBOOFBLAP(int GPBFNMIBNGM, int HBNMABBAMOJ)
	{
		if (GPBFNMIBNGM >= HBNMABBAMOJ)
		{
			return string.Format("<color=#{0}>{1}/{2}</color>", "D0432D", GPBFNMIBNGM, HBNMABBAMOJ);
		}
		return string.Format("<color=#{0}>{1}</color>/{2}", "D0432D", GPBFNMIBNGM, HBNMABBAMOJ);
	}

	private void HKMKKBKAGOD(string IMBDBDFDNLH)
	{
		string text = ODGFHEAPBFO(IMBDBDFDNLH);
		InputField inputField = ODCIDFHDBCN();
		if (inputField != null)
		{
			inputField.text = text;
		}
		else if (LDIMAGLOLCN != null)
		{
			LDIMAGLOLCN.text = text;
		}
	}

	private void FJMJOOEELHN(PlayerDetailsCustomMapMarkerData GKDMIBHGCOH)
	{
		if (GKDMIBHGCOH != null)
		{
			OIJLOHPILHH();
			PGDILEPLGGK = PKOLPFPOGJG.Edit;
			NGEJJHKMALF = GKDMIBHGCOH.Id;
			GAKCCEHEOEE = new Vector3(GKDMIBHGCOH.WorldX, 0f, GKDMIBHGCOH.WorldZ);
			MNCBHKGGKHG = true;
			IHKCLENJMOJ(GCDGEIKGFKA.CustomMarker);
			AFLFJJEKODA();
			IAAHHKKHFMP(NKFBEPNMNJI(GKDMIBHGCOH.PinIconId) ?? ((EECIJNKKGFE.Count > 0) ? EECIJNKKGFE.get_Item(0) : null));
			HKMKKBKAGOD(GKDMIBHGCOH.DisplayName);
			HHNLEMNDDGA(KOIOGLNOFPH: true);
		}
	}

	private bool MLGABOLNOLE()
	{
		if (JFJFOJBJAPL != null)
		{
			return OOPEHEBKKDK(DBEKDIEFCNE);
		}
		return false;
	}

	private Sprite HONIBKMHANK(string PPLJJKBFGDO)
	{
		string text = OAPJEDFGEFL.OKBKOOIDHFD(PPLJJKBFGDO);
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		if (!IHLPKALGHEC.TryGetValue(text, out var value))
		{
			value = PBBDCHLHEGL.EOOJPPCBNLE<Sprite>(text);
			IHLPKALGHEC.set_Item(text, value);
		}
		if (value == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[PlayerDetailsMap] load pin icon failed: " + text);
		}
		return value;
	}

	private Vector2 EFKDFGKOPBL(uint LMHEDIJCOJE, Vector2 PICKGBIHGBK)
	{
		RectTransform rectTransform = EJNOJMNAEKO();
		if (rectTransform == null || !OKFMKNBGINJ(LMHEDIJCOJE, PICKGBIHGBK))
		{
			return Vector2.zero;
		}
		Rect rect = rectTransform.rect;
		float num = Mathf.Max(BDEGPCCNGBI.IOAHDOMAJCD.x, 0.0001f);
		float num2 = Mathf.Max(BDEGPCCNGBI.IOAHDOMAJCD.y, 0.0001f);
		Vector2 vector;
		switch (LMHEDIJCOJE)
		{
		case 1u:
		{
			float num3 = PICKGBIHGBK.x * 2f;
			vector = new Vector2(num3, num3);
			break;
		}
		case 2u:
			vector = PICKGBIHGBK;
			break;
		default:
			return Vector2.zero;
		}
		return new Vector2(vector.x / num * Mathf.Abs(rect.width), vector.y / num2 * Mathf.Abs(rect.height));
	}

	private void KJHAMEKINIE(EKBHOIHCBHH DMLAAAJAFLL)
	{
		if (AODBCECGPOO == null || DMLAAAJAFLL.LAFNMPJEFAO == 0L)
		{
			return;
		}
		AODBCECGPOO.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		GameObject gameObject = PBBDCHLHEGL.EOOJPPCBNLE<GameObject>("Assets/_UI/ES/PlayerDetails/ESMapEventInfoItem.prefab");
		Transform transform = ((gameObject != null) ? Object.Instantiate(gameObject, AODBCECGPOO.transform, worldPositionStays: false).transform : AODBCECGPOO.JBJILGPFMHJ());
		if (transform == null)
		{
			AODBCECGPOO.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			return;
		}
		NAKICNOGBCC = ((gameObject != null) ? transform : null);
		JFJFOJBJAPL = new JFBKFHIMOIB(transform);
		JFJFOJBJAPL.PKBKGFGNFBL(DMLAAAJAFLL, PFGKKPGEDPD(DMLAAAJAFLL));
		OIGIMEGPDOL(DMLAAAJAFLL);
		DBEKDIEFCNE = DMLAAAJAFLL.BJHIGAPDGBP;
		JAGOMIEHBAD = DMLAAAJAFLL.LAFNMPJEFAO;
		JFJFOJBJAPL.FJCKNDEFDKB(IDJOLHPECMD: true);
		Canvas.ForceUpdateCanvases();
		if (!MLGABOLNOLE())
		{
			HFGGNFKHGAE();
		}
		else
		{
			IHKJJLBLNHI?.GPILKJPKOON(DMLAAAJAFLL.BJHIGAPDGBP);
		}
	}

	private void AMDDPGJOMBM()
	{
		ICCLKILKKGL iCCLKILKKGL = ICCLKILKKGL.IMEHFOJFKKB;
		bool flag = iCCLKILKKGL.FHEKCGFFFOA.Count > 1 && BBKHMGNDJAM != null;
		ILNKNIGAILH?.gameObject.JMHGAPHAOEO(flag);
		if (!flag)
		{
			return;
		}
		for (int i = 0; i < DCFDKENBMCB.Count; i++)
		{
			DCFDKENBMCB.get_Item(i)?.GCOIBHGFMOC();
		}
		DCFDKENBMCB.Clear();
		BBKHMGNDJAM.PNIJEOPHBEE();
		for (int j = 0; j < iCCLKILKKGL.FHEKCGFFFOA.Count; j++)
		{
			Transform transform = BBKHMGNDJAM.JBJILGPFMHJ();
			if (!(transform == null))
			{
				DarkovMapRegionConfig darkovMapRegionConfig = iCCLKILKKGL.FHEKCGFFFOA.get_Item(j);
				BONDIMEEALO bONDIMEEALO = new BONDIMEEALO(transform);
				bONDIMEEALO.PKBKGFGNFBL(darkovMapRegionConfig, j + 1, iCCLKILKKGL.MLCCMEPDDGO == darkovMapRegionConfig.regionId, iCCLKILKKGL.FNLGCMJABCJ(darkovMapRegionConfig.regionId), iCCLKILKKGL.FHBLCKGFABL == darkovMapRegionConfig.regionId, ELGOECOFNNM);
				DCFDKENBMCB.Add(bONDIMEEALO);
			}
		}
	}

	private void MNJENMEOENK()
	{
		LGCCBGNGEAN = ((ONMEJHDGAPP != null) ? ONMEJHDGAPP.GetComponent<Slider>() : null);
		if (!(LGCCBGNGEAN == null))
		{
			LGCCBGNGEAN.minValue = OLFGODDBMEL;
			LGCCBGNGEAN.maxValue = EPJJHMFHEFH;
			LGCCBGNGEAN.wholeNumbers = false;
			LGCCBGNGEAN.SetValueWithoutNotify(GNHFPOEJGHD);
			LGCCBGNGEAN.onValueChanged.AddListener(CHCIINDOECN);
		}
	}

	private void PPFJLPBPNIJ()
	{
		NJHPABOLGIA = ((JEDCPFPIGPG != null) ? JEDCPFPIGPG.GetComponent<Animator>() : null);
		CDJCLHIBPNH = ((JEDCPFPIGPG != null) ? JEDCPFPIGPG.GetComponent<AniTime>() : null);
		MHCJILPHFFM = ((JEDCPFPIGPG != null) ? JEDCPFPIGPG.GetComponent<CanvasGroup>() : null);
		MEINNPALLAK?.onClick.AddListener(IKGGDOKFIID);
		DODANKLOPFJ?.onClick.AddListener(PCEEIBOMKLA);
		MEINNPALLAK?.FEKHJKFFPAE.AddListener(HNPFCELKMPG);
		MEINNPALLAK?.HGLPLLCIFCM.AddListener(PAFNLGIKJNE);
		MEINNPALLAK?.JMEGNLBOCJG.AddListener(PAFNLGIKJNE);
		DODANKLOPFJ?.FEKHJKFFPAE.AddListener(HPLNDPIPNLA);
		DODANKLOPFJ?.HGLPLLCIFCM.AddListener(PFEMLOLBGFC);
		DODANKLOPFJ?.JMEGNLBOCJG.AddListener(PFEMLOLBGFC);
		OMFMGBIJFIM?.onClick.AddListener(OBEFAPIDOOG);
		HLBCLDBCECP?.onClick.AddListener(KAMMILLOANN);
		EBMFKDCGBIM?.onClick.AddListener(PFLAHPELADP);
		DEPNDIAODIO?.onClick.AddListener(HEJFGEONKBN);
		NBLCGAIAPPE?.onClick.AddListener(CECIDFONAOM);
		GLIELLLBFGJ?.onClick.AddListener(FAEPNBDGBJH);
		PDGNCCJFOMJ?.onClick.AddListener(PBLALOCMEOB);
		LAENNAALMIA();
		MNJENMEOENK();
	}

	private bool PEIAMCDIDAI()
	{
		if (JFJFOJBJAPL == null || JAGOMIEHBAD == 0L)
		{
			return false;
		}
		for (int i = 0; i < IGDACJALNMD.Count; i++)
		{
			EKBHOIHCBHH dMLAAAJAFLL = IGDACJALNMD.get_Item(i);
			if (dMLAAAJAFLL.AFCKCGOPEPP == GMKOGKNBNCK.Event && dMLAAAJAFLL.LAFNMPJEFAO == JAGOMIEHBAD)
			{
				JFJFOJBJAPL.PKBKGFGNFBL(dMLAAAJAFLL, PFGKKPGEDPD(dMLAAAJAFLL));
				OIGIMEGPDOL(dMLAAAJAFLL);
				return MLGABOLNOLE();
			}
		}
		return false;
	}

	private char EIMCCLGEFGP(string EFAOABPGIJN, int JPJHILMIKAG, char DBADKJPDAFK)
	{
		string text = EFAOABPGIJN ?? string.Empty;
		int startIndex = Mathf.Clamp(JPJHILMIKAG, 0, text.Length);
		InputField inputField = ODCIDFHDBCN();
		if (inputField != null && inputField.text == text)
		{
			int num = Mathf.Clamp(Mathf.Min(inputField.selectionAnchorPosition, inputField.selectionFocusPosition), 0, text.Length);
			int num2 = Mathf.Clamp(Mathf.Max(inputField.selectionAnchorPosition, inputField.selectionFocusPosition), 0, text.Length);
			if (num2 > num)
			{
				text = text.Remove(num, num2 - num);
				startIndex = num;
			}
		}
		if (!KBEBLHEANKM.BGFCEOICANL(text.Insert(startIndex, DBADKJPDAFK.ToString()), 16))
		{
			return DBADKJPDAFK;
		}
		return '\0';
	}

	private void PAFNLGIKJNE()
	{
		KNEECLNOHBK(1);
	}

	private string NKFGIIBOBNA()
	{
		InputField inputField = ODCIDFHDBCN();
		string iMBDBDFDNLH;
		if (inputField != null)
		{
			iMBDBDFDNLH = inputField.text;
		}
		else
		{
			iMBDBDFDNLH = ((LDIMAGLOLCN != null) ? LDIMAGLOLCN.text : null);
		}
		iMBDBDFDNLH = ODGFHEAPBFO(iMBDBDFDNLH);
		if (!string.IsNullOrEmpty(iMBDBDFDNLH))
		{
			return iMBDBDFDNLH;
		}
		return string.Format("{0}{1}", "标记", AABKMMCPDMM.Count + 1);
	}

	private RectTransform KFGLEEJCBFD()
	{
		if (PNLACEAANMC != null && PNLACEAANMC.transform is RectTransform result)
		{
			return result;
		}
		return EJNOJMNAEKO();
	}

	private void KLLDFBDAADE(float MILFLGMEPPI, bool IBDDEPCJOAK, Vector3? IMEMKNFEIGB = null)
	{
		CHADPMEMHPA();
		GNHFPOEJGHD = MILFLGMEPPI;
		if (ODHEBIHJFJG != null)
		{
			Vector3 position = (IMEMKNFEIGB.HasValue ? ODHEBIHJFJG.InverseTransformPoint(IMEMKNFEIGB.Value) : Vector3.zero);
			ODHEBIHJFJG.localScale = Vector3.one * GNHFPOEJGHD;
			if (IBDDEPCJOAK)
			{
				Vector3 jAKIEOLINEF = (IMEMKNFEIGB.HasValue ? (IMEMKNFEIGB.Value - ODHEBIHJFJG.TransformPoint(position)) : Vector3.zero);
				CGIMLNLFNFJ(jAKIEOLINEF);
			}
		}
		LGCCBGNGEAN?.SetValueWithoutNotify(GNHFPOEJGHD);
		JGBMEGBIGKP();
		DMOJAAPLNHG();
		KOEIADOOPCK();
		HKFJKNPKBFG();
		if (IBDDEPCJOAK)
		{
			LCFFCOOHHJJ();
		}
	}

	private void GDPONBGEEPP()
	{
		EACKNJGEAEH?.MHEEICBDOEE();
		EACKNJGEAEH = null;
		NCGIDJNAMEF?.PNIJEOPHBEE();
		EMLGFDHHLDJ = null;
		HOHLFKDIMHB = int.MinValue;
		JNGIENCNOKH = int.MinValue;
		OLOGMGFDBCC = int.MinValue;
		OLKHLHHDEGJ = int.MinValue;
	}

	private void IKGGDOKFIID()
	{
		if (!OPHAIKHBOMC(1))
		{
			FKGILGIAGAD(GNHFPOEJGHD + 0.1f);
		}
	}

	private void CDCDFEFLHOF()
	{
		if (!(ALECGJNLLNK == null))
		{
			int num = KJLLFFFHGLL;
			int gPBFNMIBNGM = Mathf.Min(AABKMMCPDMM.Count, num);
			ALECGJNLLNK.supportRichText = true;
			ALECGJNLLNK.text = EBCMFHNKFKD() + " " + IEJBOOFBLAP(gPBFNMIBNGM, num);
		}
	}

	private void CGNLFFEIBNO()
	{
		PDOCNHDPILG.DLPJCGHFIBL("尚未到访该区域");
	}

	private Rect FAOBMLKHNGB(RectTransform MBGOAEGANFN)
	{
		if (MBGOAEGANFN == null)
		{
			return default;
		}
		Rect rect = MBGOAEGANFN.rect;
		if (CILENOJOINP == null)
		{
			CILENOJOINP = JIAEJFFKJKA();
		}
		if (CILENOJOINP == null)
		{
			GNMPMFJJKEE("missing ESPlayerDetailsPanel/Root/GrpTop");
			return rect;
		}
		if (CILENOJOINP.rect.height <= 0.0001f)
		{
			GNMPMFJJKEE("GrpTop height is invalid");
			return rect;
		}
		CILENOJOINP.GetWorldCorners(FLKPKJALOBA);
		Vector3 vector = MBGOAEGANFN.InverseTransformPoint(FLKPKJALOBA[0]);
		Vector3 vector2 = MBGOAEGANFN.InverseTransformPoint(FLKPKJALOBA[3]);
		float num = Mathf.Min(rect.yMax, Mathf.Min(vector.y, vector2.y));
		if (num <= rect.yMin + 0.0001f)
		{
			GNMPMFJJKEE("GrpTop produces an empty visibility rect");
			return rect;
		}
		rect.yMax = num;
		return rect;
	}

	private void FAEPNBDGBJH()
	{
		if (!LLFKPBDHMKE)
		{
			if (PGDILEPLGGK == PKOLPFPOGJG.Create)
			{
				GPIBFPIMPDE(IBCEOPIGGFG: true);
			}
			else if (PGDILEPLGGK == PKOLPFPOGJG.Edit)
			{
				LMPEPBFODPI(IBCEOPIGGFG: true);
			}
		}
	}

	private void FECGOLBAEHD(bool ECACABAAFDJ)
	{
		InputField inputField = ODCIDFHDBCN();
		if (inputField != null)
		{
			inputField.gameObject.JMHGAPHAOEO(ECACABAAFDJ);
			inputField.interactable = ECACABAAFDJ && !LLFKPBDHMKE;
			if (ECACABAAFDJ)
			{
				inputField.onValidateInput = EIMCCLGEFGP;
				inputField.onValueChanged.RemoveListener(PEGHHGOHHAP);
				inputField.onValueChanged.AddListener(PEGHHGOHHAP);
			}
			else
			{
				inputField.onValueChanged.RemoveListener(PEGHHGOHHAP);
				inputField.onValidateInput = null;
			}
		}
		else
		{
			PBGFKLPHAOP((!(LDIMAGLOLCN != null)) ? null : LDIMAGLOLCN.transform.parent?.gameObject, ECACABAAFDJ);
			PBGFKLPHAOP((!(BIGBFHADIKG != null)) ? null : BIGBFHADIKG.transform.parent?.gameObject, ECACABAAFDJ);
		}
	}

	private bool FGMBPFICFDB()
	{
		if (NGFJNGIIKEM == null)
		{
			return false;
		}
		string jEJNADDGAPN = BDEGPCCNGBI.JEJNADDGAPN;
		if (NGFJNGIIKEM.sprite != null && CMCNBAKCGDI == jEJNADDGAPN)
		{
			CPLBANDHOAK(NGFJNGIIKEM.sprite);
			HCKLBLDECGG();
			return true;
		}
		Sprite sprite = PBBDCHLHEGL.EOOJPPCBNLE<Sprite>(jEJNADDGAPN);
		if (sprite == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[PlayerDetailsMap] load map sprite failed: " + jEJNADDGAPN);
			CPLBANDHOAK(NGFJNGIIKEM.sprite);
			return false;
		}
		string cMCNBAKCGDI = CMCNBAKCGDI;
		NGFJNGIIKEM.sprite = sprite;
		CMCNBAKCGDI = jEJNADDGAPN;
		HCKLBLDECGG();
		CPLBANDHOAK(sprite);
		if (!string.IsNullOrEmpty(cMCNBAKCGDI) && cMCNBAKCGDI != jEJNADDGAPN)
		{
			PBBDCHLHEGL.DEAGFOOGAHP(cMCNBAKCGDI);
		}
		return true;
	}

	private RectTransform EJNOJMNAEKO()
	{
		if (COANGGBHGEN != null && COANGGBHGEN.parent is RectTransform result)
		{
			return result;
		}
		if (NGFJNGIIKEM != null)
		{
			return NGFJNGIIKEM.rectTransform;
		}
		return ODHEBIHJFJG;
	}

	private void EFPIKEDELEK()
	{
		JPMLDDLPKOK.Clear();
		if (KCEDIHFANHE == null || !AGFJIJOCDHK(out var KFDHPCJLIPL))
		{
			KCEDIHFANHE?.HDOHIOILNED();
			JGBMEGBIGKP();
		}
		else
		{
			KCEDIHFANHE.COLDJCAAFOG(IGDACJALNMD, KFDHPCJLIPL, CEGLEAIEBLM, JPMLDDLPKOK);
			JGBMEGBIGKP();
		}
	}

	private void PFDIMDJNJFH(int MAFGBGEHLBJ)
	{
		LHCEPDKHAPK = MAFGBGEHLBJ;
		MNDJCFJOCJN = 0;
		FKFDCOANAFN = Time.unscaledTime + 0.4f;
	}

	private PlayerDetailsCustomMapMarkerData DEGHCPKAIAI()
	{
		return KIIPEIBIMKF(NGEJJHKMALF);
	}

	private void ELGOECOFNNM(uint PBKALMJHNED)
	{
		ICCLKILKKGL iCCLKILKKGL = ICCLKILKKGL.IMEHFOJFKKB;
		if (!iCCLKILKKGL.FNLGCMJABCJ(PBKALMJHNED))
		{
			CGNLFFEIBNO();
		}
		else
		{
			iCCLKILKKGL.NNILFKJKNOG(PBKALMJHNED);
		}
	}

	private void DDOLADDPEDI(bool GDOHPHAFIEO)
	{
		LLFKPBDHMKE = GDOHPHAFIEO;
		InputField inputField = ODCIDFHDBCN();
		if (inputField != null)
		{
			inputField.interactable = !GDOHPHAFIEO;
		}
		BKPDCAOIFMN();
		NCLGNPOJPCM();
	}

	public static void KOLGJBJEHHL()
	{
		MFLDFBBNBIN.IMEHFOJFKKB.HCBBHLMHHNI();
		KNBNBNHKCDC.GGMBBFPLMHH();
	}

	private static void PBGFKLPHAOP(GameObject LLJMDMEOLKJ, bool ECACABAAFDJ)
	{
		if (LLJMDMEOLKJ != null)
		{
			LLJMDMEOLKJ.JMHGAPHAOEO(ECACABAAFDJ);
		}
	}

	private bool HEHBJIJMEOG(Vector2 AEIPCNLMLBC)
	{
		float a = ((NCJNIAKGDKG != null) ? NCJNIAKGDKG.scaleFactor : 1f);
		return Mathf.Max(AEIPCNLMLBC.x, AEIPCNLMLBC.y) * GNHFPOEJGHD * Mathf.Max(a, 0.01f) >= HJFHMHPJFBK;
	}

	private int GAGFAMAIEBN()
	{
		MDBMCAHBIMC++;
		DDOLADDPEDI(GDOHPHAFIEO: true);
		return MDBMCAHBIMC;
	}

	private void MPALHICMPPN()
	{
		GMCJJLIBEBH();
		NFJCMEIDHNH = new ICILBHOODCA(NCKBLNDKHHN: true);
		GEEICCJGLPO = new CMIINIAPEDI(NCKBLNDKHHN: true);
		BBPOIGKGBNM = new CFFODCBCAIF();
		JIIJMDIBCID = new DJFEEOLNEAG();
		HOJHCLHKFGF = new BDLMGHOMGEH(AABKMMCPDMM);
		ABAPGOGGLOF();
		IHKJJLBLNHI = new MIFFDNKNBHJ(KGHEHEIPCPG, BNBIOBFBKGH, EBLEOHCOCAL);
		DLIOFFJMGDH = new CKNMMJLCHHH(EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Line"), EJNOJMNAEKO());
		DLIOFFJMGDH.FEENCLBGFPF(CEGLEAIEBLM);
		KCEDIHFANHE = new AHIIEJAEODB(PNLACEAANMC, BNBIOBFBKGH, DNBLGHNGOAM);
		DAODLLGEKFM = new FLMKADIIKNM(HCEBENCGAJI, BNBIOBFBKGH);
		DLEOAACOOKP = new FLMKADIIKNM(AIMHAHMIPGM, BNBIOBFBKGH);
		OPIIAMJLHKC();
		IHKJJLBLNHI.FEENCLBGFPF(CEGLEAIEBLM);
		DAODLLGEKFM.FEENCLBGFPF(CEGLEAIEBLM);
		DLEOAACOOKP.FEENCLBGFPF(CEGLEAIEBLM);
		KOEIADOOPCK();
		HHNLEMNDDGA(KOIOGLNOFPH: true);
	}

	private IKGBEANNEMD NKFBEPNMNJI(uint IHCHOJFOAAJ)
	{
		if (IHCHOJFOAAJ == 0)
		{
			return null;
		}
		for (int i = 0; i < EECIJNKKGFE.Count; i++)
		{
			if (EECIJNKKGFE.get_Item(i).IHCHOJFOAAJ == IHCHOJFOAAJ)
			{
				return EECIJNKKGFE.get_Item(i);
			}
		}
		return null;
	}

	private static bool OKFMKNBGINJ(uint LMHEDIJCOJE, Vector2 PICKGBIHGBK)
	{
		switch (LMHEDIJCOJE)
		{
		case 1u:
			return PICKGBIHGBK.x > 0f;
		case 2u:
			if (PICKGBIHGBK.x > 0f)
			{
				return PICKGBIHGBK.y > 0f;
			}
			return false;
		default:
			return false;
		}
	}

	private void CBDCLFJAFBI()
	{
		MPGMOGMKKCG = DCFFKNJBEHK(GLLALFHAEMF?.transform, "GrpInteractiveList") ?? (GLLALFHAEMF?.transform as RectTransform);
		CHADPMEMHPA();
		EOHDMPLKJJH();
		HFGGNFKHGAE();
	}

	private void DNBLGHNGOAM(Vector2 IJNFBOAPPNP)
	{
		CHADPMEMHPA();
		RectTransform rectTransform = EJNOJMNAEKO();
		RectTransform rectTransform2 = PNNNOKOOBJE();
		if (!(ODHEBIHJFJG == null) && !(rectTransform == null) && !(rectTransform2 == null))
		{
			Vector3 vector = rectTransform.TransformPoint(IJNFBOAPPNP);
			Vector3 vector2 = rectTransform2.TransformPoint(rectTransform2.rect.center);
			CGIMLNLFNFJ(vector2 - vector);
			HKFJKNPKBFG();
		}
	}

	private bool FNBGONMBDDN(Vector2 HOCCILHDMBC)
	{
		RectTransform rectTransform = PNNNOKOOBJE();
		if (rectTransform != null)
		{
			return RectTransformUtility.RectangleContainsScreenPoint(rectTransform, HOCCILHDMBC, KKANDJNIJDG());
		}
		return false;
	}

	private void DFMJAPPFNOL()
	{
		ICCLKILKKGL.IMEHFOJFKKB.PJJAIIFIMAG -= LFHHOELCNGD;
		for (int i = 0; i < DCFDKENBMCB.Count; i++)
		{
			DCFDKENBMCB.get_Item(i)?.GCOIBHGFMOC();
		}
		DCFDKENBMCB.Clear();
		BBKHMGNDJAM?.PNIJEOPHBEE();
		OELOPJCEJBI();
	}

	private void LMPEPBFODPI(bool IBCEOPIGGFG)
	{
		BHCOKHONOIH CS_0024_003C_003E8__locals17 = new BHCOKHONOIH();
		CS_0024_003C_003E8__locals17._003C_003E4__this = this;
		CS_0024_003C_003E8__locals17.trackAfterSave = IBCEOPIGGFG;
		if (LLFKPBDHMKE)
		{
			return;
		}
		PlayerDetailsCustomMapMarkerData playerDetailsCustomMapMarkerData = DEGHCPKAIAI();
		if (playerDetailsCustomMapMarkerData == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"[PlayerDetailsMap] custom marker not found, id: {NGEJJHKMALF}.");
			return;
		}
		if (IGBMGDLBMJD == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[PlayerDetailsMap] custom marker pin icon is not selected.");
			return;
		}
		CS_0024_003C_003E8__locals17.displayName = NKFGIIBOBNA();
		if (!HECAPJHMAEI())
		{
			OLBCEPMNPKD(playerDetailsCustomMapMarkerData.Id, CS_0024_003C_003E8__locals17.displayName, CS_0024_003C_003E8__locals17.trackAfterSave);
			return;
		}
		CS_0024_003C_003E8__locals17.editingMarkerId = playerDetailsCustomMapMarkerData.Id;
		CS_0024_003C_003E8__locals17.requestGeneration = GAGFAMAIEBN();
		if (!Singleton<MHJIIPMGNOD>.Instance.LJFPDCMDCPM(CS_0024_003C_003E8__locals17.displayName, (int errorCode) =>
		{
			if (CS_0024_003C_003E8__locals17._003C_003E4__this.CEBKMHOFOBF(CS_0024_003C_003E8__locals17.requestGeneration, PKOLPFPOGJG.Edit, CS_0024_003C_003E8__locals17.editingMarkerId) && errorCode == -1000001)
			{
				CS_0024_003C_003E8__locals17._003C_003E4__this.OLBCEPMNPKD(CS_0024_003C_003E8__locals17.editingMarkerId, CS_0024_003C_003E8__locals17.displayName, CS_0024_003C_003E8__locals17.trackAfterSave);
			}
		}))
		{
			CEBKMHOFOBF(CS_0024_003C_003E8__locals17.requestGeneration, PKOLPFPOGJG.Edit, CS_0024_003C_003E8__locals17.editingMarkerId);
			ICGIBJMKKJL.HCACLDKOOCC("[PlayerDetailsMap] custom marker block word check request was not sent.");
		}
	}

	private string EBCMFHNKFKD()
	{
		LJKAONNAMOB dataById = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(2013001L);
		if (!string.IsNullOrEmpty(JPKBLHJDOAI.MEKONCAOKFG(dataById?.NHIJNFCHPLL)))
		{
			return JPKBLHJDOAI.MEKONCAOKFG(dataById.NHIJNFCHPLL);
		}
		return "已建立自定义标记";
	}

	private void EEBDHNJMOEE(bool IJGFEIPLPLK)
	{
		KNBNBNHKCDC.IJHFMMHIDAK(IAKAGCDMKIK, IJGFEIPLPLK);
	}

	private static string BPNDBBEKAHF(EKBHOIHCBHH DMLAAAJAFLL, JNKJFKJGFFF EHAEPFHCOEL)
	{
		string text;
		if (string.IsNullOrWhiteSpace(DMLAAAJAFLL.CBKAMNBKFLA))
		{
			text = EHAEPFHCOEL?.LFGKLDPELDJ?.EFBNCCHMFCE;
			if (text == null)
			{
				return string.Empty;
			}
		}
		else
		{
			text = DMLAAAJAFLL.CBKAMNBKFLA;
		}
		return text;
	}

	private void IDOJDJHECJN()
	{
		GameObject gameObject = ((JEDCPFPIGPG != null) ? JEDCPFPIGPG.gameObject : null);
		if (!(gameObject == null))
		{
			gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			EHCFIJHIOHD(NGADOECMJMP: true);
			if (NJHPABOLGIA != null)
			{
				NJHPABOLGIA.ResetTrigger(GAAOJPBJLCL);
				NJHPABOLGIA.SetTrigger(HJENDJDIJEA);
			}
		}
	}

	private void HHNLEMNDDGA(bool KOIOGLNOFPH)
	{
		if (IHKJJLBLNHI == null || KKEFAHEEHBF)
		{
			return;
		}
		IFMAOGCGMLD -= Time.unscaledDeltaTime;
		if (!KOIOGLNOFPH && IFMAOGCGMLD > 0f)
		{
			return;
		}
		KKEFAHEEHBF = true;
		try
		{
			IFMAOGCGMLD = 0.1f;
			IGDACJALNMD.Clear();
			NFJCMEIDHNH?.FDJBNFOCFGA(IGDACJALNMD);
			GEEICCJGLPO?.FDJBNFOCFGA(IGDACJALNMD);
			BBPOIGKGBNM?.FDJBNFOCFGA(IGDACJALNMD);
			JIIJMDIBCID?.FDJBNFOCFGA(IGDACJALNMD);
			HOJHCLHKFGF?.FDJBNFOCFGA(IGDACJALNMD);
			NJGHMOEMDCC(IGDACJALNMD);
			KDOOCHEPKAC(IGDACJALNMD);
			MFLDFBBNBIN.IMEHFOJFKKB.FAJECFOEFHH(IAKAGCDMKIK, IGDACJALNMD, IPJGKMKHDLI.JLMICOGNMBA(CLBGJDNFEIC: true));
			ABEKFGPFNPD();
			EFPIKEDELEK();
			HHLLPEPOFED();
		}
		finally
		{
			KKEFAHEEHBF = false;
		}
	}

	private void KAMMILLOANN()
	{
		OBEFAPIDOOG();
	}

	private bool ACLCEPGHAGE(AKJNFJCLGCL OIAPNLFMIFI, BAFGDOHJGHK IEELGIJIDAL, uint MBEJEOAELJK, Color FLEBDCEIKGG)
	{
		if (OIAPNLFMIFI == null)
		{
			return false;
		}
		if (!CMEEAOBCGPJ(IEELGIJIDAL, IAKAGCDMKIK) || JPMLDDLPKOK.Contains(OELPNCEHFFN.OGDOEIAEDJA(IEELGIJIDAL.AEBGIGLHENM)))
		{
			OIAPNLFMIFI.FJCKNDEFDKB(IDJOLHPECMD: false);
			return false;
		}
		ICCLKILKKGL iCCLKILKKGL = ICCLKILKKGL.IMEHFOJFKKB;
		if (iCCLKILKKGL.GLHILHOKHFD && iCCLKILKKGL.NLBFOLAIDFD(IEELGIJIDAL.CHNEFAODPAD) != iCCLKILKKGL.MLCCMEPDDGO)
		{
			OIAPNLFMIFI.FJCKNDEFDKB(IDJOLHPECMD: false);
			return false;
		}
		Vector2 vector = EFKDFGKOPBL(IEELGIJIDAL.EHCHHOIGONO, IEELGIJIDAL.APIFJCINMMB);
		if (vector.x <= 0f || vector.y <= 0f || !HEHBJIJMEOG(vector))
		{
			OIAPNLFMIFI.FJCKNDEFDKB(IDJOLHPECMD: false);
			return false;
		}
		OIAPNLFMIFI.PKBKGFGNFBL(IEELGIJIDAL.EHCHHOIGONO, BNBIOBFBKGH(IEELGIJIDAL.CHNEFAODPAD), vector, HFOPHNKDKPL.FDIGDLNIAGH(MBEJEOAELJK, IEELGIJIDAL), FLEBDCEIKGG);
		return true;
	}

	private RectTransform PNNNOKOOBJE()
	{
		if (ODHEBIHJFJG != null && ODHEBIHJFJG.parent is RectTransform result)
		{
			return result;
		}
		return EJNOJMNAEKO();
	}

	private void LFHHOELCNGD()
	{
		if (DAAAIANBKDI)
		{
			AMDDPGJOMBM();
			return;
		}
		ICCLKILKKGL iCCLKILKKGL = ICCLKILKKGL.IMEHFOJFKKB;
		if (iCCLKILKKGL.DLIGGBAKMDB)
		{
			if (iCCLKILKKGL.GLHILHOKHFD && iCCLKILKKGL.MLCCMEPDDGO != 0)
			{
				PJJKJPOMLGM(iCCLKILKKGL.MLCCMEPDDGO);
			}
			AMDDPGJOMBM();
		}
	}

	private void KJKCCABLAJF()
	{
		if (JHOHFMAHHDO == MBFJOLHGEEE.Idle)
		{
			return;
		}
		if (!PPHAFEKCFPP())
		{
			if (JHOHFMAHHDO == MBFJOLHGEEE.FadingOut)
			{
				JIMNNAJOAOG();
			}
			OOABFLPKKOF();
			return;
		}
		AnimatorStateInfo currentAnimatorStateInfo = DGGIHMBENFH.GetCurrentAnimatorStateInfo(0);
		int num = ((JHOHFMAHHDO == MBFJOLHGEEE.FadingOut) ? FOOGGFKAFBA : HEFBOEIEPLC);
		if (currentAnimatorStateInfo.fullPathHash == num && !(currentAnimatorStateInfo.normalizedTime < 1f) && !DGGIHMBENFH.IsInTransition(0))
		{
			if (JHOHFMAHHDO == MBFJOLHGEEE.FadingOut)
			{
				JIMNNAJOAOG();
				MEJLIDBHJJN();
			}
			else
			{
				OOABFLPKKOF();
			}
		}
	}

	private void PEEEGPAOPGK(EKBHOIHCBHH DMLAAAJAFLL)
	{
		if (AODBCECGPOO == null)
		{
			return;
		}
		LHKHFGGIJCJ(DMLAAAJAFLL, out var BBBCBJOMFIE);
		AODBCECGPOO.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		Transform transform = AODBCECGPOO.JBJILGPFMHJ();
		if (transform == null)
		{
			AODBCECGPOO.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			return;
		}
		MNGIGOKJHPL = new IDHGLOLGFIM(transform);
		Sprite hJANMMINPGN = PFGKKPGEDPD(DMLAAAJAFLL);
		MNGIGOKJHPL.IFMCJJDGPIM(DMLAAAJAFLL.MIAAHFLBBPC, hJANMMINPGN);
		if (BBBCBJOMFIE != null)
		{
			MNGIGOKJHPL.PKBKGFGNFBL(BBBCBJOMFIE, IAKAGCDMKIK, hJANMMINPGN);
		}
		else
		{
			JNKJFKJGFFF jNKJFKJGFFF = MIFFDNKNBHJ.OFGEKJGANKO(DMLAAAJAFLL.DGFJDBCFLNN);
			string jNKJGPLPKNN = BPNDBBEKAHF(DMLAAAJAFLL, jNKJFKJGFFF);
			if (jNKJFKJGFFF == null)
			{
				MNGIGOKJHPL.HIFJHEGMBHF(DMLAAAJAFLL.HEAKDELLBPK, jNKJGPLPKNN, hJANMMINPGN);
			}
			else
			{
				MNGIGOKJHPL.HIFJHEGMBHF(DMLAAAJAFLL.HEAKDELLBPK, jNKJGPLPKNN, APCFNMEIDEM.CBCCOEEJCOB($"Assets/_UI/UIRes/Atlas/ES/PlayerDetails/MapIcon/{jNKJFKJGFFF.BKDNOAABAGI}.png"));
			}
		}
		GAJCLGDEBBO(DMLAAAJAFLL, BBBCBJOMFIE);
		IJOBDINNJPB = DMLAAAJAFLL.BJHIGAPDGBP;
		MNGIGOKJHPL.FJCKNDEFDKB(IDJOLHPECMD: true);
		Canvas.ForceUpdateCanvases();
		if (!AGMHJGEDFBF())
		{
			EOHDMPLKJJH();
		}
		else
		{
			IHKJJLBLNHI?.GPILKJPKOON(DMLAAAJAFLL.BJHIGAPDGBP);
		}
	}

	private void KOEIADOOPCK()
	{
		if (IHKJJLBLNHI != null)
		{
			NNGHJAJIFFM nNGHJAJIFFM = GOCABAOMPNG();
			DAODLLGEKFM?.FCHGPGONDMM(nNGHJAJIFFM != NNGHJAJIFFM.Level3);
			DLEOAACOOKP?.FCHGPGONDMM(nNGHJAJIFFM == NNGHJAJIFFM.Level3);
			switch (nNGHJAJIFFM)
			{
			case NNGHJAJIFFM.Level1:
				IHKJJLBLNHI.GMFAHCGMBKB(GKLHMFMBJBG: true, NIIFDJDJMNP: true);
				break;
			case NNGHJAJIFFM.Level2:
				IHKJJLBLNHI.GMFAHCGMBKB(GKLHMFMBJBG: false, NIIFDJDJMNP: true);
				break;
			default:
				IHKJJLBLNHI.GMFAHCGMBKB(GKLHMFMBJBG: false, NIIFDJDJMNP: false);
				break;
			}
		}
	}

	private void HFGGNFKHGAE()
	{
		IHKJJLBLNHI?.DMLHJAMGMAB(DBEKDIEFCNE);
		JFJFOJBJAPL?.MHEEICBDOEE();
		JFJFOJBJAPL = null;
		DBEKDIEFCNE = 0u;
		JAGOMIEHBAD = 0uL;
		if (NAKICNOGBCC != null)
		{
			Object.Destroy(NAKICNOGBCC.gameObject);
			NAKICNOGBCC = null;
		}
		else
		{
			AODBCECGPOO?.PNIJEOPHBEE();
		}
		ScrollListChild aODBCECGPOO = AODBCECGPOO;
		if ((object)aODBCECGPOO != null)
		{
			aODBCECGPOO.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		}
	}

	private void FBOHEDEMGKD(Vector3 NMKNAJPAIIM)
	{
		OIJLOHPILHH();
		PGDILEPLGGK = PKOLPFPOGJG.Create;
		NGEJJHKMALF = 0u;
		DJBNEEKFAIP = NMKNAJPAIIM;
		GAKCCEHEOEE = NMKNAJPAIIM;
		MNCBHKGGKHG = true;
		IHKCLENJMOJ(GCDGEIKGFKA.CustomMarker);
		PGCLOLOKEMB();
		AFLFJJEKODA();
		HHNLEMNDDGA(KOIOGLNOFPH: true);
	}

	private void DMOJAAPLNHG()
	{
		FPACDBMGDNM(COANGGBHGEN);
		IHKJJLBLNHI?.FEENCLBGFPF(CEGLEAIEBLM);
		DLIOFFJMGDH?.FEENCLBGFPF(CEGLEAIEBLM);
		DAODLLGEKFM?.FEENCLBGFPF(CEGLEAIEBLM);
		DLEOAACOOKP?.FEENCLBGFPF(CEGLEAIEBLM);
	}

	private void LCFFCOOHHJJ()
	{
		KNBNBNHKCDC.EKHICLKLKKM(IAKAGCDMKIK, BDEGPCCNGBI.JMDOGCNAFMP, GNHFPOEJGHD);
	}

	private void PBLALOCMEOB()
	{
		if (!LLFKPBDHMKE)
		{
			MFLDFBBNBIN.IMEHFOJFKKB.KHHPDJJLNGA(IAKAGCDMKIK);
			OBEFAPIDOOG();
		}
	}

	private void PJJKJPOMLGM(uint PBKALMJHNED)
	{
		if (PBKALMJHNED == 0)
		{
			return;
		}
		JFLEDLLBLAF = PBKALMJHNED;
		if (JHOHFMAHHDO == MBFJOLHGEEE.Idle)
		{
			if (JFLEDLLBLAF == BDEGPCCNGBI.JMDOGCNAFMP)
			{
				JFLEDLLBLAF = 0u;
			}
			else if (!PPHAFEKCFPP())
			{
				LCFFCOOHHJJ();
				OIJLOHPILHH();
				JIMNNAJOAOG();
			}
			else
			{
				LNBKEBOGDPE();
			}
		}
	}

	private void OONOPAJNACL(Vector2 LNMBPJHDCHD)
	{
		if (!(ODHEBIHJFJG == null))
		{
			CHADPMEMHPA();
			float a = ((NCJNIAKGDKG != null) ? NCJNIAKGDKG.scaleFactor : 1f);
			ODHEBIHJFJG.anchoredPosition += LNMBPJHDCHD / Mathf.Max(a, 0.01f);
			HKFJKNPKBFG();
		}
	}

	private static InputField JACHLPKCLPH(Component AAKDAINNPBB)
	{
		Transform transform = ((AAKDAINNPBB != null) ? AAKDAINNPBB.transform : null);
		while (transform != null)
		{
			InputField component = transform.GetComponent<InputField>();
			if (component != null)
			{
				return component;
			}
			transform = transform.parent;
		}
		return null;
	}

	private void AOHLLHFBIHO(float HJJFKLFMJGN)
	{
		if (!(ODHEBIHJFJG == null) && !(HJJFKLFMJGN <= 0f) && !Mathf.Approximately(HJJFKLFMJGN, 1f))
		{
			float num = Mathf.Clamp(GNHFPOEJGHD * HJJFKLFMJGN, OLFGODDBMEL, EPJJHMFHEFH);
			if (!Mathf.Approximately(num, GNHFPOEJGHD))
			{
				IOHBKOAMCIM(num);
			}
		}
	}

	private void IHKCLENJMOJ(GCDGEIKGFKA GDOKHMHOCKH)
	{
		if (GDOKHMHOCKH == GCDGEIKGFKA.None)
		{
			OBEFAPIDOOG();
			return;
		}
		CMMFOIKKGEN();
		if (CFIIKEHKPKP == GCDGEIKGFKA.CustomMarker && GDOKHMHOCKH != GCDGEIKGFKA.CustomMarker)
		{
			AKEINJFHIBF(LDMHEHEFKNL: true);
			GLKPGKDFGEG();
		}
		CFIIKEHKPKP = GDOKHMHOCKH;
		bool flag = GDOKHMHOCKH == GCDGEIKGFKA.CustomMarker;
		bool eCACABAAFDJ = flag && PGDILEPLGGK == PKOLPFPOGJG.Create;
		bool eCACABAAFDJ2 = flag && PGDILEPLGGK == PKOLPFPOGJG.Edit;
		PBGFKLPHAOP(HKLMBNBEEAO(), flag);
		if (flag)
		{
			PBGFKLPHAOP(HLBCLDBCECP.transform.parent.gameObject, eCACABAAFDJ);
			PBGFKLPHAOP(EBMFKDCGBIM.transform.parent.gameObject, eCACABAAFDJ);
			PBGFKLPHAOP(DEPNDIAODIO.transform.parent.gameObject, eCACABAAFDJ2);
			PBGFKLPHAOP(NBLCGAIAPPE.transform.parent.gameObject, eCACABAAFDJ2);
			NCLGNPOJPCM();
		}
		else
		{
			RectTransform dGLKICGMHOE = DGLKICGMHOE;
			if ((object)dGLKICGMHOE != null)
			{
				dGLKICGMHOE.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			}
		}
		FECGOLBAEHD(flag);
		PBGFKLPHAOP((ALECGJNLLNK != null) ? ALECGJNLLNK.gameObject : null, flag);
		if (flag)
		{
			CDCDFEFLHOF();
		}
		IDOJDJHECJN();
	}

	private void OIGIMEGPDOL(EKBHOIHCBHH DMLAAAJAFLL)
	{
		OIPBFJOKGNF CS_0024_003C_003E8__locals6 = new OIPBFJOKGNF();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		if (JFJFOJBJAPL != null)
		{
			bool flag = NHKHLLMKMPL.PNOCIDPMIFE(DMLAAAJAFLL);
			bool nMAELDPFMAB = flag && MFLDFBBNBIN.IMEHFOJFKKB.JAPJOJJLCLN(DMLAAAJAFLL.ABDKPCKMDAI);
			CS_0024_003C_003E8__locals6.capturedData = DMLAAAJAFLL;
			JFJFOJBJAPL.HGGPOBMLFJP(flag, nMAELDPFMAB, () =>
			{
				MFLDFBBNBIN.IMEHFOJFKKB.ANIGDBPNDFE(CS_0024_003C_003E8__locals6.capturedData);
				CS_0024_003C_003E8__locals6._003C_003E4__this.HFGGNFKHGAE();
			}, () =>
			{
				MFLDFBBNBIN.IMEHFOJFKKB.KHHPDJJLNGA(CS_0024_003C_003E8__locals6._003C_003E4__this.IAKAGCDMKIK);
				CS_0024_003C_003E8__locals6._003C_003E4__this.HFGGNFKHGAE();
			});
		}
	}

	private bool HHDFDMHJHLA(PointerEventData IKDKPBFGCLO, out Vector3 NMKNAJPAIIM, out Vector2 BBFNGFLLDGM)
	{
		NMKNAJPAIIM = Vector3.zero;
		BBFNGFLLDGM = Vector2.zero;
		RectTransform rectTransform = EJNOJMNAEKO();
		if (IKDKPBFGCLO == null || rectTransform == null)
		{
			return false;
		}
		Camera cam = ((IKDKPBFGCLO.pressEventCamera != null) ? IKDKPBFGCLO.pressEventCamera : IKDKPBFGCLO.enterEventCamera);
		if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, IKDKPBFGCLO.position, cam, out var localPoint))
		{
			return false;
		}
		Rect rect = rectTransform.rect;
		if (Mathf.Abs(rect.width) <= 0.0001f || Mathf.Abs(rect.height) <= 0.0001f)
		{
			return false;
		}
		Vector2 aGGJPFNCODF = new Vector2(localPoint.x / rect.width + rectTransform.pivot.x, localPoint.y / rect.height + rectTransform.pivot.y);
		if (aGGJPFNCODF.x < 0f || aGGJPFNCODF.x > 1f || aGGJPFNCODF.y < 0f || aGGJPFNCODF.y > 1f)
		{
			return false;
		}
		NMKNAJPAIIM = DKNCCKCLHKF(aGGJPFNCODF);
		BBFNGFLLDGM = localPoint;
		return true;
	}

	private void OMELLEOKBJO(MILELMBOCLO GKMEIICPEMB)
	{
		CHADPMEMHPA();
		EOHDMPLKJJH();
		JGBMEGBIGKP();
		HHNLEMNDDGA(KOIOGLNOFPH: true);
	}

	private void PAKOCAHENOM()
	{
		EBPOFLJGDIC?.DEEGNNPPAOH<RectTransform>("mTrans_GrpLayNum", out ILNKNIGAILH);
		EBPOFLJGDIC?.DEEGNNPPAOH<ScrollListChild>("mScrollListChild_MapRegion", out BBKHMGNDJAM);
		EBPOFLJGDIC?.DEEGNNPPAOH<Animator>("mAnimator_MapRegion", out DGGIHMBENFH);
		ICCLKILKKGL.IMEHFOJFKKB.PJJAIIFIMAG += LFHHOELCNGD;
		AMDDPGJOMBM();
	}

	private void HCKLBLDECGG()
	{
		if (!(NGFJNGIIKEM == null) && !(NGFJNGIIKEM.sprite == null) && ODHEBIHJFJG != null)
		{
			ODHEBIHJFJG.sizeDelta = NGFJNGIIKEM.rectTransform.sizeDelta;
		}
	}

	private void EDDPAPCMBAB()
	{
		EAKKNMPNGHJ();
		MEINNPALLAK?.onClick.RemoveListener(IKGGDOKFIID);
		DODANKLOPFJ?.onClick.RemoveListener(PCEEIBOMKLA);
		MEINNPALLAK?.FEKHJKFFPAE.RemoveListener(HNPFCELKMPG);
		MEINNPALLAK?.HGLPLLCIFCM.RemoveListener(PAFNLGIKJNE);
		MEINNPALLAK?.JMEGNLBOCJG.RemoveListener(PAFNLGIKJNE);
		DODANKLOPFJ?.FEKHJKFFPAE.RemoveListener(HPLNDPIPNLA);
		DODANKLOPFJ?.HGLPLLCIFCM.RemoveListener(PFEMLOLBGFC);
		DODANKLOPFJ?.JMEGNLBOCJG.RemoveListener(PFEMLOLBGFC);
		OMFMGBIJFIM?.onClick.RemoveListener(OBEFAPIDOOG);
		HLBCLDBCECP?.onClick.RemoveListener(KAMMILLOANN);
		EBMFKDCGBIM?.onClick.RemoveListener(PFLAHPELADP);
		DEPNDIAODIO?.onClick.RemoveListener(HEJFGEONKBN);
		NBLCGAIAPPE?.onClick.RemoveListener(CECIDFONAOM);
		GLIELLLBFGJ?.onClick.RemoveListener(FAEPNBDGBJH);
		PDGNCCJFOMJ?.onClick.RemoveListener(PBLALOCMEOB);
		if (LGCCBGNGEAN != null)
		{
			LGCCBGNGEAN.onValueChanged.RemoveListener(CHCIINDOECN);
			LGCCBGNGEAN = null;
		}
		LHCEPDKHAPK = 0;
		MNDJCFJOCJN = 0;
		NJHPABOLGIA = null;
		CDJCLHIBPNH = null;
		MHCJILPHFFM = null;
	}

	private void GLKPGKDFGEG()
	{
		PGDILEPLGGK = PKOLPFPOGJG.None;
		NGEJJHKMALF = 0u;
		KKNGPBNNPCP();
	}

	private Sprite JAFHHKCLLAD(string PNGCMDKCJHK)
	{
		if (string.IsNullOrEmpty(PNGCMDKCJHK))
		{
			return null;
		}
		if (!FOAEOGJCJML.TryGetValue(PNGCMDKCJHK, out var value))
		{
			value = PBBDCHLHEGL.EOOJPPCBNLE<Sprite>(PNGCMDKCJHK);
			FOAEOGJCJML.set_Item(PNGCMDKCJHK, value);
		}
		return value;
	}

	private void NCLGNPOJPCM()
	{
		bool flag = CFIIKEHKPKP == GCDGEIKGFKA.CustomMarker && (PGDILEPLGGK == PKOLPFPOGJG.Create || PGDILEPLGGK == PKOLPFPOGJG.Edit);
		DGLKICGMHOE?.gameObject.JMHGAPHAOEO(flag);
		if (flag)
		{
			MFLDFBBNBIN iMEHFOJFKKB = MFLDFBBNBIN.IMEHFOJFKKB;
			bool flag2 = PGDILEPLGGK == PKOLPFPOGJG.Edit && NGEJJHKMALF != 0;
			bool flag3 = flag2 && iMEHFOJFKKB.JAPJOJJLCLN(BJGJCOHLBAE.NBMCFDKOGDO(NGEJJHKMALF));
			if ((!flag3 & flag2) && iMEHFOJFKKB.HPNFMJKKGCA(IAKAGCDMKIK, out var PLAJFLGINOI))
			{
				flag3 = PLAJFLGINOI.DLDENPJKBFL.AFCKCGOPEPP == GMKOGKNBNCK.CustomMarker && PLAJFLGINOI.DLDENPJKBFL.BJHIGAPDGBP == OELPNCEHFFN.NBMCFDKOGDO(NGEJJHKMALF);
			}
			PEJNMIDKAOO.FCHGPGONDMM(GLIELLLBFGJ, !flag3);
			PEJNMIDKAOO.FCHGPGONDMM(PDGNCCJFOMJ, flag3);
			if (GLIELLLBFGJ != null)
			{
				GLIELLLBFGJ.interactable = !LLFKPBDHMKE && IGBMGDLBMJD != null;
			}
			if (PDGNCCJFOMJ != null)
			{
				PDGNCCJFOMJ.interactable = !LLFKPBDHMKE;
			}
		}
	}

	private void CJIJJHBHGIJ(EKBHOIHCBHH DMLAAAJAFLL)
	{
		OIJLOHPILHH();
		switch (DMLAAAJAFLL.AFCKCGOPEPP)
		{
		case GMKOGKNBNCK.Quest:
			PEEEGPAOPGK(DMLAAAJAFLL);
			break;
		case GMKOGKNBNCK.Event:
			KJHAMEKINIE(DMLAAAJAFLL);
			break;
		case GMKOGKNBNCK.CustomMarker:
			EBGBNFLJFLC(DMLAAAJAFLL.BJHIGAPDGBP);
			break;
		case GMKOGKNBNCK.Interact:
		case GMKOGKNBNCK.Boss:
		case GMKOGKNBNCK.Npc:
			PEEEGPAOPGK(DMLAAAJAFLL);
			break;
		}
	}

	private void CGIMLNLFNFJ(Vector3 JAKIEOLINEF)
	{
		RectTransform rectTransform = PNNNOKOOBJE();
		EOBPMBFIDFG.FEEJPOONKEC((rectTransform != null) ? rectTransform.GetComponent<ScrollRect>() : null, ODHEBIHJFJG, JAKIEOLINEF, LIDNCANIABC);
	}

	private void NJGHMOEMDCC(List<EKBHOIHCBHH> JNPKKNPHAOK)
	{
		if (JNPKKNPHAOK == null || !MNCBHKGGKHG || IGBMGDLBMJD == null)
		{
			return;
		}
		string text = OAPJEDFGEFL.OKBKOOIDHFD(IGBMGDLBMJD.NOKBAEAGAHG);
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		string text2 = NKFGIIBOBNA();
		if (PGDILEPLGGK == PKOLPFPOGJG.Edit)
		{
			PlayerDetailsCustomMapMarkerData playerDetailsCustomMapMarkerData = DEGHCPKAIAI();
			if (playerDetailsCustomMapMarkerData == null)
			{
				return;
			}
			EKBHOIHCBHH eKBHOIHCBHH = new EKBHOIHCBHH
			{
				BJHIGAPDGBP = OELPNCEHFFN.NBMCFDKOGDO(playerDetailsCustomMapMarkerData.Id),
				ABDKPCKMDAI = BJGJCOHLBAE.NBMCFDKOGDO(playerDetailsCustomMapMarkerData.Id),
				PKGABAEELAA = new Vector3(playerDetailsCustomMapMarkerData.WorldX, 0f, playerDetailsCustomMapMarkerData.WorldZ),
				MHEOFPKFHEI = text,
				HEAKDELLBPK = text2,
				AFCKCGOPEPP = GMKOGKNBNCK.CustomMarker,
				MHDMOKEMAGI = true,
				HJBIAIOJGHG = true,
				IKCBLPCLLLK = HFOPHNKDKPL.HLNBPANKCND(playerDetailsCustomMapMarkerData)
			};
			for (int i = 0; i < JNPKKNPHAOK.Count; i++)
			{
				if (JNPKKNPHAOK.get_Item(i).BJHIGAPDGBP == eKBHOIHCBHH.BJHIGAPDGBP)
				{
					JNPKKNPHAOK.set_Item(i, eKBHOIHCBHH);
					return;
				}
			}
			JNPKKNPHAOK.Add(eKBHOIHCBHH);
		}
		else
		{
			JNPKKNPHAOK.Add(new EKBHOIHCBHH
			{
				BJHIGAPDGBP = 536870912u,
				PKGABAEELAA = GAKCCEHEOEE,
				MHEOFPKFHEI = text,
				HEAKDELLBPK = text2,
				AFCKCGOPEPP = GMKOGKNBNCK.CustomMarker,
				MHDMOKEMAGI = true,
				HJBIAIOJGHG = true,
				IKCBLPCLLLK = HFOPHNKDKPL.BFNBBECBCKM(GAKCCEHEOEE, text2)
			});
		}
	}

	private void EHCFIJHIOHD(bool NGADOECMJMP)
	{
		if (!(MHCJILPHFFM == null))
		{
			MHCJILPHFFM.interactable = NGADOECMJMP;
			MHCJILPHFFM.blocksRaycasts = NGADOECMJMP;
		}
	}

	private void FPACDBMGDNM(RectTransform GKDMIBHGCOH)
	{
		if (GKDMIBHGCOH != null)
		{
			GKDMIBHGCOH.localScale = Vector3.one * CEGLEAIEBLM;
		}
	}

	private void GNMPMFJJKEE(string MOCNOCHBIGD)
	{
		if (!NFFEMIIOMAB)
		{
			NFFEMIIOMAB = true;
			ICGIBJMKKJL.JDBICMFCDPD("[PlayerDetailsMap] " + MOCNOCHBIGD + "; bubble visibility falls back to the full map item rect.");
		}
	}

	private void KLBBHCLLINE()
	{
		if (LHCEPDKHAPK != 0 && !(Time.unscaledTime < FKFDCOANAFN))
		{
			FKGILGIAGAD(GNHFPOEJGHD + 0.1f * (float)LHCEPDKHAPK);
			MNDJCFJOCJN = LHCEPDKHAPK;
			FKFDCOANAFN = Time.unscaledTime + 0.1f;
		}
	}

	private static bool CHCHGGBHDHM(Transform IEELGIJIDAL, Transform IIHMKDNGOAA)
	{
		if (IEELGIJIDAL != null && IIHMKDNGOAA != null)
		{
			return IEELGIJIDAL.IsChildOf(IIHMKDNGOAA);
		}
		return false;
	}

	private bool GFCNKMPKMFL(PointerEventData IKDKPBFGCLO)
	{
		GameObject gameObject = IKDKPBFGCLO?.pointerCurrentRaycast.gameObject;
		if (gameObject == null)
		{
			return false;
		}
		Transform transform = gameObject.transform;
		if (!MAHGMNEEHKD(transform, KGHEHEIPCPG) && !MAHGMNEEHKD(transform, GPEDGBIDAEP) && !MAHGMNEEHKD(transform, BFCBCPCAAIP) && !MAHGMNEEHKD(transform, HCEBENCGAJI) && !MAHGMNEEHKD(transform, AIMHAHMIPGM) && !MAHGMNEEHKD(transform, PNLACEAANMC) && !CHCHGGBHDHM(transform, MPGMOGMKKCG))
		{
			return MAHGMNEEHKD(transform, AODBCECGPOO);
		}
		return true;
	}

	private bool OIJLOHPILHH()
	{
		bool flag = CFIIKEHKPKP != GCDGEIKGFKA.None;
		bool flag2 = INEFCFDOOGA.Count > 0 || (MPGMOGMKKCG != null && MPGMOGMKKCG.gameObject.activeSelf);
		bool flag3 = MNGIGOKJHPL != null;
		bool flag4 = JFJFOJBJAPL != null;
		if (!(flag | flag2 | flag3 | flag4))
		{
			return false;
		}
		if (flag2)
		{
			CHADPMEMHPA();
		}
		if (flag3)
		{
			EOHDMPLKJJH();
		}
		if (flag4)
		{
			HFGGNFKHGAE();
		}
		if (flag)
		{
			OBEFAPIDOOG();
		}
		return true;
	}

	private void OELOPJCEJBI()
	{
		if (DGGIHMBENFH != null)
		{
			DGGIHMBENFH.ResetTrigger(BJDBFEGJJHE);
			DGGIHMBENFH.ResetTrigger(BEDBJPHDPEL);
		}
		DGGIHMBENFH = null;
		JHOHFMAHHDO = MBFJOLHGEEE.Idle;
		JFLEDLLBLAF = 0u;
		DAAAIANBKDI = false;
	}

	private static float ELBLBFGCFAP(float IMBDBDFDNLH, float AHODKMPDNEP, float HIDMHKCBMGC, float PFELAHGAKCI)
	{
		float num = AHODKMPDNEP + PFELAHGAKCI;
		float num2 = HIDMHKCBMGC - PFELAHGAKCI;
		if (!(num <= num2))
		{
			return (AHODKMPDNEP + HIDMHKCBMGC) * 0.5f;
		}
		return Mathf.Clamp(IMBDBDFDNLH, num, num2);
	}

	private void ABEKFGPFNPD()
	{
		ICCLKILKKGL iCCLKILKKGL = ICCLKILKKGL.IMEHFOJFKKB;
		if (!iCCLKILKKGL.GLHILHOKHFD)
		{
			return;
		}
		uint num = iCCLKILKKGL.MLCCMEPDDGO;
		iCCLKILKKGL.PEDLPEAMHBP("大地图图标");
		for (int num2 = IGDACJALNMD.Count - 1; num2 >= 0; num2--)
		{
			EKBHOIHCBHH eKBHOIHCBHH = IGDACJALNMD.get_Item(num2);
			uint num3 = iCCLKILKKGL.NLBFOLAIDFD(eKBHOIHCBHH.PKGABAEELAA);
			iCCLKILKKGL.DLLEPINAPAH("大地图图标", eKBHOIHCBHH.AFCKCGOPEPP.ToString(), eKBHOIHCBHH.HEAKDELLBPK, eKBHOIHCBHH.PKGABAEELAA, num3);
			if (num3 != num)
			{
				IGDACJALNMD.RemoveAt(num2);
			}
		}
	}

	private void IOHBKOAMCIM(float MILFLGMEPPI)
	{
		float mILFLGMEPPI = Mathf.Clamp(MILFLGMEPPI, OLFGODDBMEL, EPJJHMFHEFH);
		if (COANGGBHGEN == null)
		{
			KLLDFBDAADE(mILFLGMEPPI, IBDDEPCJOAK: true);
			return;
		}
		Camera cam = KKANDJNIJDG();
		Vector3 worldPoint = COANGGBHGEN.TransformPoint(COANGGBHGEN.rect.center);
		Vector2 hBNPAMGDNCB = RectTransformUtility.WorldToScreenPoint(cam, worldPoint);
		KGGKGPFCLGB(mILFLGMEPPI, hBNPAMGDNCB);
	}

	private MILELMBOCLO KIAJOKALMMB()
	{
		return (JCFBEKBMEJI.DALEECININJ?.MPDGANAOAKE)?.OBMDOFGHFBD ?? MILELMBOCLO.KCACOICILOO;
	}

	private void HHLLPEPOFED()
	{
		BJGJCOHLBAE mKMHPMFLKAK = (MFLDFBBNBIN.IMEHFOJFKKB.HPNFMJKKGCA(IAKAGCDMKIK, out var PLAJFLGINOI) ? PLAJFLGINOI.OMLJOLDNBOE : default(BJGJCOHLBAE));
		IHKJJLBLNHI?.COLDJCAAFOG(IGDACJALNMD, JPMLDDLPKOK, mKMHPMFLKAK);
		BMDBNAFHEOL();
		if (MNGIGOKJHPL != null && !AGMHJGEDFBF())
		{
			EOHDMPLKJJH();
		}
		if (JFJFOJBJAPL != null && !PEIAMCDIDAI())
		{
			HFGGNFKHGAE();
		}
	}

	private Camera KKANDJNIJDG()
	{
		if (NCJNIAKGDKG == null || NCJNIAKGDKG.renderMode == RenderMode.ScreenSpaceOverlay)
		{
			return null;
		}
		return NCJNIAKGDKG.worldCamera;
	}

	private PlayerDetailsCustomMapMarkerData KIIPEIBIMKF(uint PFFMPCEFEEN)
	{
		if (PFFMPCEFEEN == 0)
		{
			return null;
		}
		for (int i = 0; i < AABKMMCPDMM.Count; i++)
		{
			PlayerDetailsCustomMapMarkerData playerDetailsCustomMapMarkerData = AABKMMCPDMM.get_Item(i);
			if (playerDetailsCustomMapMarkerData != null && playerDetailsCustomMapMarkerData.Id == PFFMPCEFEEN)
			{
				return playerDetailsCustomMapMarkerData;
			}
		}
		return null;
	}

	private void EAKKNMPNGHJ()
	{
		CMMFOIKKGEN();
		CFIIKEHKPKP = GCDGEIKGFKA.None;
		EHCFIJHIOHD(NGADOECMJMP: false);
		RectTransform jEDCPFPIGPG = JEDCPFPIGPG;
		if ((object)jEDCPFPIGPG != null)
		{
			jEDCPFPIGPG.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		}
	}

	private static bool CMEEAOBCGPJ(BAFGDOHJGHK IEELGIJIDAL, uint HGPFOIDPJJD)
	{
		if (ONADOHNODHD.FKOCGOKFFNM(IEELGIJIDAL, HGPFOIDPJJD))
		{
			return OKFMKNBGINJ(IEELGIJIDAL.EHCHHOIGONO, IEELGIJIDAL.APIFJCINMMB);
		}
		return false;
	}

	private void BKPDCAOIFMN()
	{
		if (EBMFKDCGBIM != null)
		{
			EBMFKDCGBIM.interactable = !LLFKPBDHMKE && PGDILEPLGGK == PKOLPFPOGJG.Create && IGBMGDLBMJD != null;
		}
		if (NBLCGAIAPPE != null)
		{
			NBLCGAIAPPE.interactable = !LLFKPBDHMKE && PGDILEPLGGK == PKOLPFPOGJG.Edit && IGBMGDLBMJD != null && DEGHCPKAIAI() != null;
		}
	}

	private void GPIBFPIMPDE(bool IBCEOPIGGFG)
	{
		JEELJMNJEME CS_0024_003C_003E8__locals17 = new JEELJMNJEME();
		CS_0024_003C_003E8__locals17._003C_003E4__this = this;
		CS_0024_003C_003E8__locals17.trackAfterSave = IBCEOPIGGFG;
		if (LLFKPBDHMKE)
		{
			return;
		}
		if (IGBMGDLBMJD == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[PlayerDetailsMap] custom marker pin icon is not selected.");
			return;
		}
		if (!DLALGENHNPA())
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2017017));
			ICGIBJMKKJL.HCACLDKOOCC($"[PlayerDetailsMap] custom marker count reaches limit: {KJLLFFFHGLL}.");
			return;
		}
		CS_0024_003C_003E8__locals17.stageId = OAPJEDFGEFL.IDLNKEFBOMD();
		if (CS_0024_003C_003E8__locals17.stageId == 0)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[PlayerDetailsMap] current stage id is invalid, cannot save custom marker.");
			return;
		}
		CS_0024_003C_003E8__locals17.displayName = NKFGIIBOBNA();
		if (!HECAPJHMAEI())
		{
			FNEBHMGPNDE(CS_0024_003C_003E8__locals17.stageId, CS_0024_003C_003E8__locals17.displayName, CS_0024_003C_003E8__locals17.trackAfterSave);
			return;
		}
		CS_0024_003C_003E8__locals17.requestGeneration = GAGFAMAIEBN();
		if (!Singleton<MHJIIPMGNOD>.Instance.LJFPDCMDCPM(CS_0024_003C_003E8__locals17.displayName, (int errorCode) =>
		{
			if (CS_0024_003C_003E8__locals17._003C_003E4__this.CEBKMHOFOBF(CS_0024_003C_003E8__locals17.requestGeneration, PKOLPFPOGJG.Create, 0u) && errorCode == -1000001)
			{
				CS_0024_003C_003E8__locals17._003C_003E4__this.FNEBHMGPNDE(CS_0024_003C_003E8__locals17.stageId, CS_0024_003C_003E8__locals17.displayName, CS_0024_003C_003E8__locals17.trackAfterSave);
			}
		}))
		{
			CEBKMHOFOBF(CS_0024_003C_003E8__locals17.requestGeneration, PKOLPFPOGJG.Create, 0u);
			ICGIBJMKKJL.HCACLDKOOCC("[PlayerDetailsMap] custom marker block word check request was not sent.");
		}
	}

	private void OFHBHMCLNGA(uint PBKALMJHNED)
	{
		ICCLKILKKGL iCCLKILKKGL = ICCLKILKKGL.IMEHFOJFKKB;
		if (PBKALMJHNED != 0 && iCCLKILKKGL.MLCCMEPDDGO != PBKALMJHNED)
		{
			DAAAIANBKDI = true;
			try
			{
				iCCLKILKKGL.NNILFKJKNOG(PBKALMJHNED);
			}
			finally
			{
				DAAAIANBKDI = false;
			}
			AMDDPGJOMBM();
		}
	}

	private void CHCIINDOECN(float IMBDBDFDNLH)
	{
		FKGILGIAGAD(IMBDBDFDNLH);
	}

	private void CKMHLHILGFP(List<EKBHOIHCBHH> AEHOBKJIEPP)
	{
		OIJLOHPILHH();
		if (AEHOBKJIEPP == null || AEHOBKJIEPP.Count <= 1 || GLLALFHAEMF == null)
		{
			return;
		}
		AEHOBKJIEPP.Sort(EPDPOJNNPDF.OOOLHOHCFCH);
		RectTransform mPGMOGMKKCG = MPGMOGMKKCG;
		if ((object)mPGMOGMKKCG != null)
		{
			mPGMOGMKKCG.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		}
		for (int i = 0; i < AEHOBKJIEPP.Count; i++)
		{
			AFNKFDGEFBE CS_0024_003C_003E8__locals4 = new AFNKFDGEFBE();
			CS_0024_003C_003E8__locals4._003C_003E4__this = this;
			EKBHOIHCBHH capturedData = AEHOBKJIEPP.get_Item(i);
			Transform transform = GLLALFHAEMF.JBJILGPFMHJ();
			if (!(transform == null))
			{
				transform.SetAsLastSibling();
				CS_0024_003C_003E8__locals4.capturedData = capturedData;
				EJDACJPAMML eJDACJPAMML = new EJDACJPAMML(transform);
				eJDACJPAMML.PKBKGFGNFBL(capturedData.HEAKDELLBPK, JAFHHKCLLAD(capturedData.MHEOFPKFHEI), () =>
				{
					CS_0024_003C_003E8__locals4._003C_003E4__this.CJIJJHBHGIJ(CS_0024_003C_003E8__locals4.capturedData);
				});
				eJDACJPAMML.FJCKNDEFDKB(IDJOLHPECMD: true);
				INEFCFDOOGA.Add(eJDACJPAMML);
			}
		}
	}

	private void OLBCEPMNPKD(uint PFFMPCEFEEN, string CDDHFHBBCMD, bool IBCEOPIGGFG)
	{
		PlayerDetailsCustomMapMarkerData playerDetailsCustomMapMarkerData = KIIPEIBIMKF(PFFMPCEFEEN);
		if (playerDetailsCustomMapMarkerData == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"[PlayerDetailsMap] custom marker not found, id: {PFFMPCEFEEN}.");
			return;
		}
		if (IGBMGDLBMJD == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[PlayerDetailsMap] custom marker pin icon is not selected.");
			return;
		}
		playerDetailsCustomMapMarkerData.DisplayName = CDDHFHBBCMD;
		playerDetailsCustomMapMarkerData.PinIconId = IGBMGDLBMJD.IHCHOJFOAAJ;
		playerDetailsCustomMapMarkerData.IconPath = OAPJEDFGEFL.OKBKOOIDHFD(IGBMGDLBMJD.NOKBAEAGAHG);
		FOHDAFKDBMM.EMIPHNEDBMN(Singleton<AccountNetCmdHandler>.Instance.GetUID(), OAPJEDFGEFL.IDLNKEFBOMD(), AABKMMCPDMM);
		if (IBCEOPIGGFG)
		{
			MFLDFBBNBIN.IMEHFOJFKKB.ANIGDBPNDFE(NFEIANOIIDI(playerDetailsCustomMapMarkerData));
		}
		AKEINJFHIBF(LDMHEHEFKNL: false);
		HHNLEMNDDGA(KOIOGLNOFPH: true);
		OBEFAPIDOOG();
	}

	private bool CEBKMHOFOBF(int HEGHOHOOICM, PKOLPFPOGJG HNFJDPGKNIK, uint BLKBHHIANOH)
	{
		if (HEGHOHOOICM != MDBMCAHBIMC || CFIIKEHKPKP != GCDGEIKGFKA.CustomMarker || PGDILEPLGGK != HNFJDPGKNIK || NGEJJHKMALF != BLKBHHIANOH)
		{
			return false;
		}
		DDOLADDPEDI(GDOHPHAFIEO: false);
		return true;
	}

	private static RectTransform DCFFKNJBEHK(Transform CONEILLICCH, string BKMKLPILHGN)
	{
		Transform transform = CONEILLICCH;
		while (transform != null)
		{
			if (transform.name == BKMKLPILHGN)
			{
				return (transform as RectTransform) ?? transform.GetComponent<RectTransform>();
			}
			transform = transform.parent;
		}
		return null;
	}

	private GameObject HKLMBNBEEAO()
	{
		if (!(KLCBGNNABIB != null))
		{
			return APIADGLLCCJ?.gameObject;
		}
		return KLCBGNNABIB.gameObject;
	}

	public void AIHEJFOAPCL()
	{
		if (BDEGPCCNGBI.HINKHPHGKJN)
		{
			NOIBENINIII nOIBENINIII = PLLACMJHICP();
			if (nOIBENINIII != null)
			{
				DNBLGHNGOAM(BNBIOBFBKGH(nOIBENINIII.COAJIAIFHLN.NNIKPDKALCI));
			}
		}
	}

	public void MHEEICBDOEE()
	{
		DFMJAPPFNOL();
		LCFFCOOHHJJ();
		EDDPAPCMBAB();
		FGBKLDGJDIJ.KNLCPOOGHKI.MODICEEOPPK(OMELLEOKBJO);
		MFLDFBBNBIN.DHHOLONLCKF.MODICEEOPPK(MDDKPAHMJPK);
		FOHDAFKDBMM.DHDLAENLEHO.MODICEEOPPK(EHFIBEEPNHD);
		KKNGPBNNPCP();
		EEDHBAGKFPC();
		AKEINJFHIBF(LDMHEHEFKNL: false);
		JGNONLLGJPC();
		IHLPKALGHEC.Clear();
		CHADPMEMHPA();
		EOHDMPLKJJH();
		HFGGNFKHGAE();
		FOAEOGJCJML.Clear();
		GDPONBGEEPP();
		if (MJNLPOOIMKM != null)
		{
			Object.Destroy(MJNLPOOIMKM);
			MJNLPOOIMKM = null;
		}
		if (KADCIIMOHBP != null)
		{
			KADCIIMOHBP.LPGHBBNLIFA(null);
			Object.Destroy(KADCIIMOHBP);
			KADCIIMOHBP = null;
		}
		COANGGBHGEN = null;
		HFHDHNMKKBF.Clear();
		IMLCMFBNKLN.Clear();
		BFCBCPCAAIP?.PNIJEOPHBEE();
		IHKJJLBLNHI?.GCOIBHGFMOC();
		IHKJJLBLNHI = null;
		DLIOFFJMGDH?.GCOIBHGFMOC();
		DLIOFFJMGDH = null;
		KCEDIHFANHE?.GCOIBHGFMOC();
		KCEDIHFANHE = null;
		DAODLLGEKFM?.GCOIBHGFMOC();
		DAODLLGEKFM = null;
		DLEOAACOOKP?.GCOIBHGFMOC();
		DLEOAACOOKP = null;
		NFJCMEIDHNH = null;
		GEEICCJGLPO = null;
		BBPOIGKGBNM = null;
		JIIJMDIBCID = null;
		HOJHCLHKFGF = null;
		if (!string.IsNullOrEmpty(CMCNBAKCGDI))
		{
			PBBDCHLHEGL.DEAGFOOGAHP(CMCNBAKCGDI);
			CMCNBAKCGDI = null;
		}
		MECLLHCJKBF = null;
		CILENOJOINP = null;
		IGDACJALNMD.Clear();
		JPMLDDLPKOK.Clear();
		ILNDEDAADHG.Clear();
		AABKMMCPDMM.Clear();
	}

	public void Update()
	{
		KJKCCABLAJF();
		if (LNKBPNKHLBI || !BDEGPCCNGBI.HINKHPHGKJN)
		{
			DLIOFFJMGDH?.BNMIMODLHDJ();
			return;
		}
		KLBBHCLLINE();
		LGPPDGFHFHP();
		BMDBNAFHEOL();
		IBECKEKEDMM(KOIOGLNOFPH: false);
		EACKNJGEAEH?.Update();
		HHNLEMNDDGA(KOIOGLNOFPH: false);
	}

	private void OPIIAMJLHKC()
	{
		DAODLLGEKFM?.NIJCKENBIHJ();
		DLEOAACOOKP?.NIJCKENBIHJ();
		List<DarkovMapNameConfig> list = DMAIBPDOCDD.PFHNHIIOKBJ?.ODCBCLAGCEA<BKMDJICAOOE>()?.IEDMLJOAFPB();
		if (list == null)
		{
			return;
		}
		ICCLKILKKGL.IMEHFOJFKKB.PEDLPEAMHBP("大地图名称");
		for (int i = 0; i < list.Count; i++)
		{
			DarkovMapNameConfig darkovMapNameConfig = list.get_Item(i);
			if (darkovMapNameConfig == null)
			{
				continue;
			}
			ICCLKILKKGL iCCLKILKKGL = ICCLKILKKGL.IMEHFOJFKKB;
			if (iCCLKILKKGL.GLHILHOKHFD)
			{
				uint num = ((darkovMapNameConfig.regionId != 0) ? darkovMapNameConfig.regionId : iCCLKILKKGL.NLBFOLAIDFD(new Vector3(darkovMapNameConfig.worldPosition.x, 0f, darkovMapNameConfig.worldPosition.y)));
				iCCLKILKKGL.DLLEPINAPAH("大地图名称", darkovMapNameConfig.nameType.ToString(), darkovMapNameConfig.name, new Vector3(darkovMapNameConfig.worldPosition.x, 0f, darkovMapNameConfig.worldPosition.y), num);
				if (num == 0 || num != iCCLKILKKGL.MLCCMEPDDGO)
				{
					continue;
				}
			}
			switch (darkovMapNameConfig.nameType)
			{
			case MGKNOFPIMFF.Place:
				DAODLLGEKFM?.LDLOOKIHCMO(darkovMapNameConfig);
				break;
			case MGKNOFPIMFF.Area:
				DLEOAACOOKP?.LDLOOKIHCMO(darkovMapNameConfig);
				break;
			default:
				ICGIBJMKKJL.HCACLDKOOCC($"[PlayerDetailsMap] invalid map name type: id={darkovMapNameConfig.id}, type={(int)darkovMapNameConfig.nameType}");
				break;
			}
		}
	}

	private void GFCCMCPBEIJ(RectTransform GKDMIBHGCOH, Vector2 IJNFBOAPPNP)
	{
		if (!(GKDMIBHGCOH == null))
		{
			GKDMIBHGCOH.anchoredPosition = IJNFBOAPPNP;
		}
	}

	private void IEKDJOLLHEA()
	{
		if (MNCBHKGGKHG)
		{
			HHNLEMNDDGA(KOIOGLNOFPH: true);
		}
	}

	private RectTransform DGAJDOLJJCO()
	{
		if (EGPIFHNHGOM != null)
		{
			return EGPIFHNHGOM;
		}
		if (IIOABMACGMK != null)
		{
			Transform transform = IIOABMACGMK.Find("Root/Trans_BubbleEllipse");
			EGPIFHNHGOM = (transform as RectTransform) ?? transform?.GetComponent<RectTransform>();
		}
		return EGPIFHNHGOM;
	}

	private void EAFPBBAEGOK(PointerEventData IKDKPBFGCLO)
	{
		if (!GFCNKMPKMFL(IKDKPBFGCLO) && !OIJLOHPILHH() && HHDFDMHJHLA(IKDKPBFGCLO, out var NMKNAJPAIIM, out var BBFNGFLLDGM) && !DarKovPlayerGM.EHABHGICGBE(NMKNAJPAIIM) && FMHFGGKCBLO(BBFNGFLLDGM))
		{
			ICCLKILKKGL iCCLKILKKGL = ICCLKILKKGL.IMEHFOJFKKB;
			if (!iCCLKILKKGL.GLHILHOKHFD || iCCLKILKKGL.NLBFOLAIDFD(NMKNAJPAIIM) == iCCLKILKKGL.MLCCMEPDDGO)
			{
				FBOHEDEMGKD(NMKNAJPAIIM);
			}
		}
	}

	private void ABAPGOGGLOF()
	{
		AABKMMCPDMM.Clear();
		AECBLFCGIBF = Singleton<AccountNetCmdHandler>.Instance.GetUID();
		LAKDJGKAAIP = OAPJEDFGEFL.IDLNKEFBOMD();
		FOHDAFKDBMM.HCNACLAIJAB(AECBLFCGIBF, LAKDJGKAAIP, AABKMMCPDMM);
	}

	private void LGPPDGFHFHP()
	{
		NOIBENINIII nOIBENINIII = PLLACMJHICP();
		ICCLKILKKGL iCCLKILKKGL = ICCLKILKKGL.IMEHFOJFKKB;
		bool flag = nOIBENINIII != null && (!iCCLKILKKGL.GLHILHOKHFD || iCCLKILKKGL.MLCCMEPDDGO == iCCLKILKKGL.FHBLCKGFABL);
		PEOAABCKDGJ(COANGGBHGEN, flag);
		if (flag)
		{
			Vector2 iJNFBOAPPNP = BNBIOBFBKGH(nOIBENINIII.COAJIAIFHLN.NNIKPDKALCI);
			GFCCMCPBEIJ(COANGGBHGEN, iJNFBOAPPNP);
			FPACDBMGDNM(COANGGBHGEN);
			EDGGOOJDABA(nOIBENINIII.COAJIAIFHLN.KJHBGFCCFCE);
		}
	}

	private Sprite PFGKKPGEDPD(EKBHOIHCBHH DMLAAAJAFLL)
	{
		string pNGCMDKCJHK = (string.IsNullOrEmpty(DMLAAAJAFLL.MDNDIBPPOFD) ? GOICCGMDDHH.NOCFNKLGEPM(DMLAAAJAFLL.MHEOFPKFHEI) : DMLAAAJAFLL.MDNDIBPPOFD);
		Sprite sprite = JAFHHKCLLAD(pNGCMDKCJHK);
		if (sprite != null)
		{
			return sprite;
		}
		string pNGCMDKCJHK2 = (string.IsNullOrEmpty(DMLAAAJAFLL.LKGDECGIPMG) ? GOICCGMDDHH.NOCFNKLGEPM(DMLAAAJAFLL.JKPIMGKIPGP) : DMLAAAJAFLL.LKGDECGIPMG);
		return JAFHHKCLLAD(pNGCMDKCJHK2);
	}

	private RectTransform IHENDJBIBNN()
	{
		return (IIOABMACGMK as RectTransform) ?? PNNNOKOOBJE();
	}

	private void CECIDFONAOM()
	{
		LMPEPBFODPI(IBCEOPIGGFG: false);
	}

	private NOIBENINIII PLLACMJHICP()
	{
		_ = 6;
		/*Error near IL_0001: Unknown opcode: 0xAE*/;
	}

	private void GMCJJLIBEBH()
	{
		HFHDHNMKKBF.Clear();
		BFCBCPCAAIP?.PNIJEOPHBEE();
		FGBKLDGJDIJ.KNLCPOOGHKI.BKLNOBHICGJ(OMELLEOKBJO);
		JGBMEGBIGKP();
	}

	private GHCJGELIJML FLACEKPAMAE(List<BAFGDOHJGHK> JNPKKNPHAOK)
	{
		JNPKKNPHAOK?.Clear();
		if (JNPKKNPHAOK == null)
		{
			return null;
		}
		MILELMBOCLO mILELMBOCLO = KIAJOKALMMB();
		LKPOBDHKNKA lKPOBDHKNKA = JCFBEKBMEJI.DALEECININJ;
		if (!mILELMBOCLO.AFFJPPPMDLD || lKPOBDHKNKA == null || !lKPOBDHKNKA.KMPCABJPFMF(mILELMBOCLO.DBOHNGAAECE, out var NLNIODAMACF) || NLNIODAMACF == null)
		{
			return null;
		}
		JNPKKNPHAOK.AddRange(NLNIODAMACF.EHOMLJOEPPB());
		return NLNIODAMACF;
	}

	private void HPLNDPIPNLA()
	{
		PFDIMDJNJFH(-1);
	}

	private int OHEIJMEMGIB(uint PFFMPCEFEEN)
	{
		if (PFFMPCEFEEN == 0)
		{
			return -1;
		}
		for (int i = 0; i < AABKMMCPDMM.Count; i++)
		{
			PlayerDetailsCustomMapMarkerData playerDetailsCustomMapMarkerData = AABKMMCPDMM.get_Item(i);
			if (playerDetailsCustomMapMarkerData != null && playerDetailsCustomMapMarkerData.Id == PFFMPCEFEEN)
			{
				return i;
			}
		}
		return -1;
	}

	private void EDGGOOJDABA(Vector3 KJHBGFCCFCE)
	{
		if (!(COANGGBHGEN == null))
		{
			Vector2 vector = new Vector2(KJHBGFCCFCE.x, KJHBGFCCFCE.z);
			if (!(vector.sqrMagnitude <= 0.0001f))
			{
				float z = (0f - Mathf.Atan2(vector.x, vector.y)) * 57.29578f;
				COANGGBHGEN.localEulerAngles = new Vector3(0f, 0f, z);
			}
		}
	}

	private bool AGMHJGEDFBF()
	{
		if (MNGIGOKJHPL != null)
		{
			for (int i = 0; i < IGDACJALNMD.Count; i++)
			{
				EKBHOIHCBHH dMLAAAJAFLL = IGDACJALNMD.get_Item(i);
				if (dMLAAAJAFLL.BJHIGAPDGBP != IJOBDINNJPB)
				{
					continue;
				}
				MNGIGOKJHPL.IFMCJJDGPIM(dMLAAAJAFLL.MIAAHFLBBPC, PFGKKPGEDPD(dMLAAAJAFLL));
				if (dMLAAAJAFLL.AFCKCGOPEPP == GMKOGKNBNCK.Interact)
				{
					JNKJFKJGFFF eHAEPFHCOEL = MIFFDNKNBHJ.OFGEKJGANKO(dMLAAAJAFLL.DGFJDBCFLNN);
					if (MNGIGOKJHPL.CFFPNCMJJOG(BPNDBBEKAHF(dMLAAAJAFLL, eHAEPFHCOEL)))
					{
						Canvas.ForceUpdateCanvases();
					}
				}
				break;
			}
		}
		if (MNGIGOKJHPL != null)
		{
			return OOPEHEBKKDK(IJOBDINNJPB);
		}
		return false;
	}

	private void HEJFGEONKBN()
	{
		KKNGPBNNPCP();
		int num = OHEIJMEMGIB(NGEJJHKMALF);
		if (num < 0)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"[PlayerDetailsMap] custom marker not found, id: {NGEJJHKMALF}.");
			return;
		}
		uint pAPNJOHELJJ = OAPJEDFGEFL.IDLNKEFBOMD();
		uint nGEJJHKMALF = NGEJJHKMALF;
		if (MFLDFBBNBIN.IMEHFOJFKKB.JAPJOJJLCLN(BJGJCOHLBAE.NBMCFDKOGDO(nGEJJHKMALF)))
		{
			MFLDFBBNBIN.IMEHFOJFKKB.KHHPDJJLNGA(pAPNJOHELJJ);
		}
		uint iHCHOJFOAAJ = OELPNCEHFFN.NBMCFDKOGDO(NGEJJHKMALF);
		IHKJJLBLNHI?.AKPGFBCHOBE(iHCHOJFOAAJ);
		AABKMMCPDMM.RemoveAt(num);
		FOHDAFKDBMM.EMIPHNEDBMN(Singleton<AccountNetCmdHandler>.Instance.GetUID(), pAPNJOHELJJ, AABKMMCPDMM);
		AKEINJFHIBF(LDMHEHEFKNL: false);
		CDCDFEFLHOF();
		HHNLEMNDDGA(KOIOGLNOFPH: true);
		OBEFAPIDOOG();
	}

	private bool OOPEHEBKKDK(uint CJHJCMGPGCP)
	{
		if (CJHJCMGPGCP == 0 || IHKJJLBLNHI == null || AODBCECGPOO == null)
		{
			return false;
		}
		RectTransform rectTransform = AODBCECGPOO.transform as RectTransform;
		RectTransform rectTransform2 = rectTransform?.parent as RectTransform;
		if (rectTransform == null || rectTransform2 == null || !IHKJJLBLNHI.COKMFALLHIF(CJHJCMGPGCP, NEPOMAEAOFF))
		{
			return false;
		}
		float num = float.PositiveInfinity;
		float num2 = float.NegativeInfinity;
		float num3 = float.PositiveInfinity;
		float num4 = float.NegativeInfinity;
		for (int i = 0; i < NEPOMAEAOFF.Length; i++)
		{
			Vector3 vector = rectTransform2.InverseTransformPoint(NEPOMAEAOFF[i]);
			num = Mathf.Min(num, vector.x);
			num2 = Mathf.Max(num2, vector.x);
			num3 = Mathf.Min(num3, vector.y);
			num4 = Mathf.Max(num4, vector.y);
		}
		Rect rect = rectTransform2.rect;
		Vector2 size = rectTransform.rect.size;
		float num5 = Mathf.Abs(size.x * rectTransform.localScale.x) * 0.5f;
		float num6 = Mathf.Abs(size.y * rectTransform.localScale.y) * 0.5f;
		if (num5 <= Mathf.Epsilon || num6 <= Mathf.Epsilon)
		{
			return false;
		}
		float num7 = num - rect.xMin;
		float num8 = rect.xMax - num2;
		float num9 = rect.yMax - num4;
		float num10 = num3 - rect.yMin;
		float iMBDBDFDNLH = ((num7 >= num8) ? (num - num5) : (num2 + num5));
		float iMBDBDFDNLH2 = ((num9 <= num10) ? (num4 - num6) : (num3 + num6));
		iMBDBDFDNLH = ELBLBFGCFAP(iMBDBDFDNLH, rect.xMin, rect.xMax, num5);
		iMBDBDFDNLH2 = ELBLBFGCFAP(iMBDBDFDNLH2, rect.yMin, rect.yMax, num6);
		rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
		rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
		rectTransform.pivot = new Vector2(0.5f, 0.5f);
		rectTransform.localPosition = new Vector3(iMBDBDFDNLH, iMBDBDFDNLH2, rectTransform.localPosition.z);
		return true;
	}

	private void MDDKPAHMJPK(uint PAPNJOHELJJ)
	{
		if (PAPNJOHELJJ == IAKAGCDMKIK && !KKEFAHEEHBF)
		{
			EOHDMPLKJJH();
			HFGGNFKHGAE();
			NCLGNPOJPCM();
			HHNLEMNDDGA(KOIOGLNOFPH: true);
		}
	}

	private void MEJLIDBHJJN()
	{
		if (!PPHAFEKCFPP())
		{
			OOABFLPKKOF();
			return;
		}
		JHOHFMAHHDO = MBFJOLHGEEE.FadingIn;
		DGGIHMBENFH.ResetTrigger(BJDBFEGJJHE);
		DGGIHMBENFH.SetTrigger(BEDBJPHDPEL);
	}

	private void EBLEOHCOCAL(uint CECFCELDKHO)
	{
		if (IHKJJLBLNHI != null && IHKJJLBLNHI.PAFCHAOIFIB(CECFCELDKHO, ILNDEDAADHG) && ILNDEDAADHG.Count != 0)
		{
			if (ILNDEDAADHG.Count > 1)
			{
				CKMHLHILGFP(ILNDEDAADHG);
			}
			else
			{
				CJIJJHBHGIJ(ILNDEDAADHG.get_Item(0));
			}
		}
	}
}
