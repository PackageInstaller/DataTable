using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class GroundAlignedGridEffectController : MonoBehaviour
{
	private struct DIBOLMIFPCJ
	{
		public GOOAOGCPNHL.CELNEHJGCNI PLBJLNMMDCI;

		public double EGPGCKBIHLM;
	}

	private sealed class BMLGPBNDILI
	{
		public Vector2 DOLFEIIDMNJ;

		public float FMDDONDECMJ;

		public Vector2 BMKECDJALMK;

		public int OIMOKAJJANE = -1;
	}

	private struct EJNMPCHCOBE
	{
		public float GNPBLFGJKDM;

		public float BIOCKGJNEOP;

		public int PCLNDLHAMKN;

		public int IGGPKDNEDOE;

		public int OLPFNENJJLB;

		public int MOHGPFHFMPM;

		public FilterMode MODJLNFBHEH;

		public OJHODJFKBGC GDOKHMHOCKH;
	}

	[CompilerGenerated]
	private sealed class HLDFCDLAFNH
	{
		public GroundAlignedGridEffectController _003C_003E4__this;

		public GroundAlignedGridCircleData circle;

		public GOOAOGCPNHL.ANHBHIAOMMH budget;

		public HLDFCDLAFNH()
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

		internal GOOAOGCPNHL GJGIMAADEHI(BIKNDHFJJJP previous, GOOAOGCPNHL raw)
		{
			return _003C_003E4__this.BOCDLKJJBGC(circle, previous, raw, budget);
		}
	}

	[CompilerGenerated]
	private sealed class AJIEFEJECFK : IEnumerable<GroundAlignedGridCircleData>, IEnumerable, IEnumerator<GroundAlignedGridCircleData>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private GroundAlignedGridCircleData _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private Dictionary<int, GroundAlignedGridCircleData> inputs;

		public Dictionary<int, GroundAlignedGridCircleData> _003C_003E3__inputs;

		private OIMADJONCLP regions;

		public OIMADJONCLP _003C_003E3__regions;

		private Dictionary<int, GroundAlignedGridCircleData>.ValueCollection.Enumerator _003C_003E7__wrap1;

		private IEnumerator<BIKNDHFJJJP> _003C_003E7__wrap2;

		GroundAlignedGridCircleData IEnumerator<GroundAlignedGridCircleData>.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		private void CFLOAMBEKHM()
		{
			_003C_003E1__state = -1;
			((IDisposable)_003C_003E7__wrap1/*cast due to constrained. prefix*/).Dispose();
		}

		private void LPPHLEGPGFA()
		{
			_003C_003E1__state = -1;
			if (_003C_003E7__wrap2 != null)
			{
				_003C_003E7__wrap2.Dispose();
			}
		}

		private bool MoveNext()
		{
			try
			{
				switch (_003C_003E1__state)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					_003C_003E7__wrap1 = inputs.Values.GetEnumerator();
					_003C_003E1__state = -3;
					goto IL_0070;
				case 1:
					_003C_003E1__state = -3;
					goto IL_0070;
				case 2:
					{
						_003C_003E1__state = -4;
						break;
					}
					IL_0070:
					if (_003C_003E7__wrap1.MoveNext())
					{
						GroundAlignedGridCircleData current = _003C_003E7__wrap1.Current;
						_003C_003E2__current = current;
						_003C_003E1__state = 1;
						return true;
					}
					CFLOAMBEKHM();
					_003C_003E7__wrap1 = default;
					_003C_003E7__wrap2 = regions.DJNJEKPMEHP.GetEnumerator();
					_003C_003E1__state = -4;
					break;
				}
				if (_003C_003E7__wrap2.MoveNext())
				{
					BIKNDHFJJJP current2 = _003C_003E7__wrap2.Current;
					_003C_003E2__current = current2.LJCDACMECBD;
					_003C_003E1__state = 2;
					return true;
				}
				LPPHLEGPGFA();
				_003C_003E7__wrap2 = null;
				return false;
			}
			catch
			{
				//try-fault
				((IDisposable)this).Dispose();
				throw;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		public AJIEFEJECFK(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<GroundAlignedGridCircleData>)this).GetEnumerator();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		IEnumerator<GroundAlignedGridCircleData> IEnumerable<GroundAlignedGridCircleData>.GetEnumerator()
		{
			AJIEFEJECFK aJIEFEJECFK;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				aJIEFEJECFK = this;
			}
			else
			{
				aJIEFEJECFK = new AJIEFEJECFK(0);
			}
			aJIEFEJECFK.inputs = _003C_003E3__inputs;
			aJIEFEJECFK.regions = _003C_003E3__regions;
			return aJIEFEJECFK;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			switch (_003C_003E1__state)
			{
			case -3:
			case 1:
				try
				{
					break;
				}
				finally
				{
					CFLOAMBEKHM();
				}
			case -4:
			case 2:
				try
				{
					break;
				}
				finally
				{
					LPPHLEGPGFA();
				}
			case -2:
			case -1:
			case 0:
				break;
			}
		}
	}

	[Min(1f)]
	public int maxActiveCircles = (int)(LKPKEOCIFAI.PBKDJDIEMAG?.IFMBMGMFODK ?? 4);

	private int PLFGPIMPBGP = 4;

	private readonly Dictionary<int, long> EGHKIOIHEAJ = new Dictionary<int, long>();

	private readonly Dictionary<int, long> HDEKMMEPENM = new Dictionary<int, long>();

	private long NBKPDOFENGP;

	private long BCMLIFFKJDA;

	private int EJKIFINGDGP;

	private bool FAOPOACLEBJ;

	private bool HCKBDLEBEHI;

	private int KKGMHCPDAHJ;

	private int OOFFFGOFIMI;

	private string EBJCABNBGDC;

	private OIMADJONCLP DOGKNKMNJNM;

	public NNKMACOLLNF projectionMode;

	[Obsolete("The center-height gate was removed. Use raycastHeight/raycastDistance and explicit expected-height constraints.")]
	[HideInInspector]
	public float projectionHeightTolerance = 0.5f;

	private NNGKAHNNNLD DNAFBAJKBNA;

	private readonly BMLHLFPOGAP NNPPKCEGLOB = new BMLHLFPOGAP();

	private int OPGNPDABOHL;

	[CompilerGenerated]
	private IPAKMNKCNOA LKLHCEGEIHG__BackingField;

	[CompilerGenerated]
	private string DDPMMAFHJCL__BackingField;

	[CompilerGenerated]
	private string NOILGMAGEOI__BackingField;

	[CompilerGenerated]
	private long AEIJAOOGPCF__BackingField;

	[CompilerGenerated]
	private long FFFKBDLBCJE__BackingField;

	private int BKPFONCBOPK;

	[Tooltip("采样网格的原点和朝向。圆心与半径始终使用世界单位。")]
	public Transform gridSpace;

	[Min(0.001f)]
	public float cellSize = 1f;

	[Range(1f, 32f)]
	public int chunkSize = 16;

	[Range(1f, 8f)]
	public int surfaceSubdivisions = 4;

	[Min(1f)]
	public int maxChunkCount = 128;

	[Tooltip("原有模式使用网格尺寸 / 每格采样数；固定世界间距模式使用独立的采样网格。")]
	public OJHODJFKBGC fieldSamplingMode;

	[Min(0.0001f)]
	public float coverageTexelSpacing = 0.125f;

	[Range(1f, 16f)]
	public int coverageResolution = 4;

	public FilterMode coverageFilterMode = FilterMode.Bilinear;

	public LayerMask groundMask = -1;

	[Min(0.01f)]
	public float raycastHeight = 50f;

	[Min(0.01f)]
	public float raycastDistance = 150f;

	[Min(0f)]
	public float surfaceOffset = 0.1f;

	[Min(0f)]
	public float expectedHeightTolerance = 0.5f;

	[Min(0f)]
	public float maxHeightDelta = 1f;

	[Range(0f, 180f)]
	public float maxNormalAngle = 85f;

	public bool requireSameColliderPerTriangle;

	public QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Ignore;

	[Tooltip("优先取 NavMesh 高度，取不到再走射线；显式 expected-height 约束继续生效。")]
	public bool useNavMesh = true;

	[Min(0.01f)]
	public float navMeshSampleDistance = 2f;

	public int navMeshAreaMask = -1;

	[Min(0.01f)]
	public float transitionDuration = 1.5f;

	public List<GroundAlignedGridMaterialBinding> materialBindings = new List<GroundAlignedGridMaterialBinding>();

	[Tooltip("按列表顺序匹配第一条规则；未匹配的异材质仍抵消，同材质保持 Union。只影响后续创建，不重放已有状态。")]
	public List<GroundAlignedGridInteractionRule> interactionRules = new List<GroundAlignedGridInteractionRule>();

	private readonly Dictionary<int, GroundAlignedGridCircleData> GCDFEDBCIFD = new Dictionary<int, GroundAlignedGridCircleData>();

	private readonly Dictionary<int, GroundAlignedGridCircleData> HJNGGJAIPNI = new Dictionary<int, GroundAlignedGridCircleData>();

	private OIMADJONCLP IKNDGCBOPNB = new OIMADJONCLP();

	private OIMADJONCLP GPFPEEBLKKC = new OIMADJONCLP();

	private readonly Dictionary<int, GroundAlignedGridCircleData> NBPBJPEPIIO = new Dictionary<int, GroundAlignedGridCircleData>();

	private readonly Dictionary<int, GroundAlignedGridCircleData> FEJJAJIPAIN = new Dictionary<int, GroundAlignedGridCircleData>();

	private Dictionary<MPLNILCIGMA, PAGPEGGKCKL> LLFLBCJLBAD = new Dictionary<MPLNILCIGMA, PAGPEGGKCKL>();

	private readonly Dictionary<MPLNILCIGMA, FMAAJJPGCIP> PCJHJPBCLBN = new Dictionary<MPLNILCIGMA, FMAAJJPGCIP>();

	private global::HPFAEOBHMDM<GBILFDIJNJE> IIENOEGIOCP = new global::HPFAEOBHMDM<GBILFDIJNJE>();

	private readonly Dictionary<int, Material> NICAFNNABBO = new Dictionary<int, Material>();

	private readonly HashSet<MPLNILCIGMA> JGMELCMHPJB = new HashSet<MPLNILCIGMA>();

	private readonly List<MPLNILCIGMA> LEFJENPKBPB = new List<MPLNILCIGMA>();

	private readonly List<DJFEGKEOLEE> OJHLKILBNIG = new List<DJFEGKEOLEE>();

	private readonly List<GBILFDIJNJE> KANFCHHGCFI = new List<GBILFDIJNJE>();

	private readonly List<JOECGLAHBAP> EAOBELHDIEK = new List<JOECGLAHBAP>();

	private readonly HashSet<int> PNNJPCPPDHO = new HashSet<int>();

	private readonly HashSet<int> LFLHKCFNLAL = new HashSet<int>();

	private readonly HashSet<int> KHAOPNLLJGE = new HashSet<int>();

	private readonly HashSet<int> GFFKHKBLLKA = new HashSet<int>();

	private readonly HashSet<MPLNILCIGMA> ODGNDJLFIHH = new HashSet<MPLNILCIGMA>();

	private readonly FBNBHJHDFJH LLGIAKJNAMB = new FBNBHJHDFJH();

	private const long OIDDHDPCPDH = 2097152L;

	private const int KFGHDBDAEII = 2048;

	private const long LJENLMANEMO = 134217728L;

	private const int JCGAGDAFFLL = 16384;

	private readonly HashSet<int> HEPAHCOOCKO = new HashSet<int>();

	private List<HDCMBAPDCGE> AJIHDPOJPFK = new List<HDCMBAPDCGE>();

	private List<HDCMBAPDCGE> EKKFJJPOEOL;

	private Dictionary<MPLNILCIGMA, PAGPEGGKCKL> PJABFHKPCFC;

	private global::HPFAEOBHMDM<GBILFDIJNJE> KDLDCPHAHPA;

	private HashSet<HDMKNBDJLEA> PMJEMFPOCPL;

	private float AMFMJAJBBAA;

	private string CIIHECMICAO;

	private long HLHOMBDFNNA;

	private EJNMPCHCOBE AMMIHDNJDMF;

	private bool NAPPPHFDCNN;

	private readonly Dictionary<Material, BMLGPBNDILI> KEMHHAOMACJ = new Dictionary<Material, BMLGPBNDILI>();

	private readonly Dictionary<Material, Vector2> JDEJLGIBBCE = new Dictionary<Material, Vector2>();

	private readonly List<Material> PHJFLFDBMHK = new List<Material>();

	private int ENDPNAEGANJ;

	private Material NPNICHHGDBE;

	private Vector2 LCHJPJELPOG;

	private Material FCNKBCMCLPD;

	private int PGGNMFEBCBN;

	private Vector2 JKGAIIAGGGG;

	private OIMADJONCLP ABFNCOHLKLH;

	private OIMADJONCLP BJFHJGNGIMA;

	private string JBMGBCNKIAK;

	private bool AGDEMPDEIAH;

	private float JKMECODBBLN;

	private bool KFMDCPMEOLA;

	private bool KHNNJNNNFAM;

	private int MLABNEFOFPP;

	private int MFOCDIPCKMN;

	private int GGGECEJPBAD;

	private int EJKINKKJAOB;

	private int CGEPDAEFPAL;

	private string DCALLDLLKCI;

	public int BMHFOINOELL => PLFGPIMPBGP;

	public string LNPCBNFPLKM => EBJCABNBGDC;

	public int LNPEIOMAKAK
	{
		get
		{
			int num = 0;
			foreach (KeyValuePair<int, GroundAlignedGridCircleData> item in GCDFEDBCIFD)
			{
				if (!HJNGGJAIPNI.ContainsKey(item.Key))
				{
					num++;
				}
			}
			return num;
		}
	}

	public IPAKMNKCNOA FHBMDAOAKLL
	{
		[CompilerGenerated]
		get
		{
			return LKLHCEGEIHG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LKLHCEGEIHG__BackingField = value;
		}
	}

	public string JHDIEJDMMMC
	{
		[CompilerGenerated]
		get
		{
			return DDPMMAFHJCL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DDPMMAFHJCL__BackingField = value;
		}
	}

	public string MDKKBFDNALN
	{
		[CompilerGenerated]
		get
		{
			return NOILGMAGEOI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NOILGMAGEOI__BackingField = value;
		}
	}

	public long GKNOLLOAPDK
	{
		[CompilerGenerated]
		get
		{
			return AEIJAOOGPCF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AEIJAOOGPCF__BackingField = value;
		}
	}

	public long MKJGHELCBGG
	{
		[CompilerGenerated]
		get
		{
			return FFFKBDLBCJE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FFFKBDLBCJE__BackingField = value;
		}
	}

	public long CFPEDEOEIFL => NNPPKCEGLOB.FPHPGIFPFOJ + IIENOEGIOCP.INKPDMNODOG;

	public long FGHIOOFMLNM
	{
		get
		{
			if (projectionMode != NNKMACOLLNF.BakedHeightfield)
			{
				return 0L;
			}
			return NNPPKCEGLOB.PBOCHGGEOKP;
		}
	}

	public int HPGBHILGCLI => (((LFDHKCPBFBO(LNIAAMHGPMB()) * 397) ^ CDDPCFBNHJL()) * 397) ^ BKPFONCBOPK;

	public long PDCAAMEEICE => NNPPKCEGLOB.KCLJIOEJFDO;

	public long LHJBGEDDKNB => NNPPKCEGLOB.MEHICCNBKEM;

	[Obsolete("Heightfield v2 has no faces. Use HeightfieldDirectQueries/HeightfieldInterpolatedQueries.")]
	public long EIMLJDGILGG => 0L;

	private double HOILKGDGOEN
	{
		get
		{
			if (projectionMode != NNKMACOLLNF.BakedHeightfield || DNAFBAJKBNA == null)
			{
				return 0.001;
			}
			return Math.Max(0.001, 1.0 / (double)DNAFBAJKBNA.GFACGEDMOCL);
		}
	}

	public int OGHJDIBGLNP => HJNGGJAIPNI.Count;

	public int LOJBBDHOPDA => LLFLBCJLBAD.Count;

	public bool GDBLJGDCDOC => AGDEMPDEIAH;

	public float PMINDBBJJFK => cellSize / (float)Mathf.Max(1, surfaceSubdivisions);

	public float HICHBHPBCBO
	{
		get
		{
			if (fieldSamplingMode != OJHODJFKBGC.WorldSpace)
			{
				return cellSize / (float)Mathf.Max(1, coverageResolution);
			}
			return coverageTexelSpacing;
		}
	}

	public string MPDGFDHKCJH
	{
		get
		{
			int num = 0;
			int num2 = int.MaxValue;
			int num3 = int.MaxValue;
			int num4 = 0;
			int num5 = 0;
			long num6 = 0L;
			foreach (HDCMBAPDCGE item in AJIHDPOJPFK)
			{
				Texture2D texture2D = ((item.JGKAHBPHPFO != null) ? item.JGKAHBPHPFO.IOLKFCPJKBE : null);
				if (!(texture2D == null))
				{
					num++;
					num2 = Mathf.Min(num2, texture2D.width);
					num3 = Mathf.Min(num3, texture2D.height);
					num4 = Mathf.Max(num4, texture2D.width);
					num5 = Mathf.Max(num5, texture2D.height);
					num6 += (long)texture2D.width * (long)texture2D.height;
				}
			}
			if (num != 0)
			{
				return num + " textures; " + num2 + "-" + num4 + " x " + num3 + "-" + num5 + "; " + num6 + " texels (both states packed)";
			}
			return "None (no active field textures)";
		}
	}

	public int NCOIEAEABCK
	{
		get
		{
			int num = 0;
			foreach (PAGPEGGKCKL value in LLFLBCJLBAD.Values)
			{
				foreach (GACCAKLLHJB item in value.FDHAKJMAHMA)
				{
					if (item.ANABEILDJNP != null && item.FFGKAHJEJMD.Count > 0)
					{
						num++;
					}
				}
			}
			return num;
		}
	}

	public int LAHIAIOODDJ
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public long LLEMICHGJPE => 0L;

	public int KAPPJEGHNGJ => GPFPEEBLKKC.PLOJGEPEHHL;

	public int AFKCKFLBLGF => GPFPEEBLKKC.NMNCNFPDCDO;

	public int HJFCKCAOCMB => GPFPEEBLKKC.CDIPGKGEIPH;

	public int ICGMEHLCPHP => GPFPEEBLKKC.FHPPIOJGJHN;

	public long KPHOLKHNDFE
	{
		get
		{
			long num = BBNCBBFLOHL(GPFPEEBLKKC);
			if (IKNDGCBOPNB != GPFPEEBLKKC)
			{
				num += BBNCBBFLOHL(IKNDGCBOPNB);
			}
			foreach (HDCMBAPDCGE item in AJIHDPOJPFK)
			{
				num += item.NMJLGIOEAFN;
			}
			return num;
		}
	}

	public long IDFMINJOCHH
	{
		get
		{
			long num = 0L;
			foreach (HDCMBAPDCGE item in AJIHDPOJPFK)
			{
				if (item.JGKAHBPHPFO != null)
				{
					num += item.JGKAHBPHPFO.IOMDHEMBFKO;
				}
			}
			return num;
		}
	}

	public long LIPKIDIMCNJ
	{
		get
		{
			long num = 0L;
			foreach (HDCMBAPDCGE item in AJIHDPOJPFK)
			{
				if (item.JGKAHBPHPFO != null)
				{
					num += item.JGKAHBPHPFO.AJMEIBBMIDA;
				}
			}
			return num;
		}
	}

	public long OGPLPMEHNJA => HLHOMBDFNNA;

	public float NFOOKFHDKIN => PFEALFOLDPD();

	private bool PIAACFDHCPO
	{
		get
		{
			//IL_0003: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0005: Stack underflow*/ != ((byte[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/])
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

	private void IJEILGBGHLI(IEnumerable<GroundAlignedGridCircleData> DCNCKLOKFJM, MPLNILCIGMA JJHIEGJDPCP, List<GroundAlignedGridCircleData> PIFOJEPECGA)
	{
		PIFOJEPECGA.Clear();
		OKINAGCOKEO pJAICFJAHNK = JPIKGAEGHLJ();
		float lIAJHOKAFPH = LOCFMHCPNEG() + cellSize * 2f;
		foreach (GroundAlignedGridCircleData item in DCNCKLOKFJM)
		{
			if (IONCIIPJNIP(item, JJHIEGJDPCP) && LKMDGFLPPJO.IBMBAPFDFGC(item, JJHIEGJDPCP, pJAICFJAHNK, chunkSize, lIAJHOKAFPH))
			{
				PIFOJEPECGA.Add(item);
			}
		}
		PIFOJEPECGA.Sort(PKPHCALKBIC.FDNOCGBGPAO);
	}

	private bool ECDMCCGLLCD(GroundAlignedGridCircleData ACCGGGPIHAM, GroundAlignedGridCircleData FMDHHEJLPML)
	{
		if (ACCGGGPIHAM.materialId != FMDHHEJLPML.materialId || !ACCGGGPIHAM.radius.Equals(FMDHHEJLPML.radius))
		{
			return false;
		}
		OKINAGCOKEO pJAICFJAHNK = JPIKGAEGHLJ();
		Vector2 vector = LKMDGFLPPJO.PCLBFGODHND(ACCGGGPIHAM, pJAICFJAHNK);
		Vector2 vector2 = LKMDGFLPPJO.PCLBFGODHND(FMDHHEJLPML, pJAICFJAHNK);
		if (NNGKAHNNNLD.INHPOOJPCNB(vector.x) && NNGKAHNNNLD.INHPOOJPCNB(vector.y) && NNGKAHNNNLD.INHPOOJPCNB(vector2.x) && NNGKAHNNNLD.INHPOOJPCNB(vector2.y) && Math.Floor((double)vector.x + 0.5) == Math.Floor((double)vector2.x + 0.5))
		{
			return Math.Floor((double)vector.y + 0.5) == Math.Floor((double)vector2.y + 0.5);
		}
		return false;
	}

	private bool CGBPLDKBCHC(HDCMBAPDCGE EOPKFABAINC, int MGBMMFPNKKA)
	{
		return FFDJDMEPKCA(EOPKFABAINC, MGBMMFPNKKA);
	}

	private void MPNOGLKAFKP()
	{
		EAOBELHDIEK.Clear();
		foreach (JOECGLAHBAP item in IIENOEGIOCP.FIEDCPEEAPO)
		{
			int num = LKMDGFLPPJO.LHMLLPNMHED(item.MKDADJAHLFC, item.IGGPKDNEDOE);
			int num2 = LKMDGFLPPJO.LHMLLPNMHED(item.CMDHCAPOEDJ, item.IGGPKDNEDOE);
			bool flag = false;
			for (int i = 0; i <= 1; i++)
			{
				if (flag)
				{
					break;
				}
				for (int j = 0; j <= 1; j++)
				{
					MPLNILCIGMA key = new MPLNILCIGMA(LKMDGFLPPJO.LHMLLPNMHED(num - j, chunkSize), LKMDGFLPPJO.LHMLLPNMHED(num2 - i, chunkSize), item.FLPBGHJNCKL, item.NIHLECCPOBD);
					if (LLFLBCJLBAD.ContainsKey(key))
					{
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				EAOBELHDIEK.Add(item);
			}
		}
		for (int k = 0; k < EAOBELHDIEK.Count; k++)
		{
			IIENOEGIOCP.BPHECINOEEH(EAOBELHDIEK.get_Item(k));
		}
	}

	internal bool LMLIIBGHNEE(GroundAlignedGridCircleData LAPECPONGPF, GroundAlignedGridCircleData HDONKAAPFGN)
	{
		int num = HPKLFOJCCDL(LAPECPONGPF);
		if (num >= 0)
		{
			return num == HPKLFOJCCDL(HDONKAAPFGN);
		}
		return false;
	}

	private void KLEFPCHNLJG()
	{
		foreach (int item in PNNJPCPPDHO)
		{
			if (LFLHKCFNLAL.Add(item))
			{
				UnityEngine.Debug.LogWarning("GroundAlignedGridEffect has no valid Material binding for materialId=" + item + ".", this);
			}
		}
	}

	private void OnDestroy()
	{
		NIJCKENBIHJ();
		DNAFBAJKBNA = null;
	}

	private bool IONCIIPJNIP(GroundAlignedGridCircleData LJCDACMECBD, MPLNILCIGMA JJHIEGJDPCP)
	{
		return HPKLFOJCCDL(LJCDACMECBD) == JJHIEGJDPCP.NIHLECCPOBD;
	}

	private void IEPKLGFJOOG()
	{
		if (!AGDEMPDEIAH)
		{
			return;
		}
		JKMECODBBLN += Time.deltaTime;
		float num = PFEALFOLDPD();
		MFNPPEKHHCA(num);
		if (!(num < 1f))
		{
			if (!LOKBCLLHECI(HJNGGJAIPNI, HJNGGJAIPNI, GPFPEEBLKKC, GPFPEEBLKKC))
			{
				APABPALEEMD(CIIHECMICAO);
				return;
			}
			KILHLHIBIMJ(GCDFEDBCIFD, HJNGGJAIPNI);
			OMNCIMBFCEK(IKNDGCBOPNB);
			OMNCIMBFCEK(GPFPEEBLKKC);
			PKPHCALKBIC.CFNAOEAFCEB(HJNGGJAIPNI, GCDFEDBCIFD);
			IKNDGCBOPNB = GPFPEEBLKKC;
			AGDEMPDEIAH = false;
			JKMECODBBLN = 0f;
			KFMDCPMEOLA = true;
			BNPKLOBKLEH();
			MFNPPEKHHCA(1f);
		}
	}

	private static bool CMNMACDKEDN(List<GroundAlignedGridCircleData> LAPECPONGPF, List<GroundAlignedGridCircleData> HDONKAAPFGN)
	{
		if (LAPECPONGPF.Count != HDONKAAPFGN.Count)
		{
			return false;
		}
		for (int i = 0; i < LAPECPONGPF.Count; i++)
		{
			if (!LAPECPONGPF.get_Item(i).Equals(HDONKAAPFGN.get_Item(i)))
			{
				return false;
			}
		}
		return true;
	}

	public bool PGPFEDKJNGL(Material ACCGGGPIHAM, Material FMDHHEJLPML, Material PLDNADKNAIA)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	private void JJHOBPJPMEF(OIMADJONCLP AHDNMPCLDBC, GroundAlignedGridCircleData LJCDACMECBD, GOOAOGCPNHL.ANHBHIAOMMH GLCCCIMHHDB)
	{
		HLDFCDLAFNH CS_0024_003C_003E8__locals15 = new HLDFCDLAFNH();
		CS_0024_003C_003E8__locals15._003C_003E4__this = this;
		CS_0024_003C_003E8__locals15.circle = LJCDACMECBD;
		CS_0024_003C_003E8__locals15.budget = GLCCCIMHHDB;
		if (interactionRules != null)
		{
			if (interactionRules.Count > 64)
			{
				throw new InvalidOperationException("Interaction rules exceed the 64-rule budget.");
			}
			foreach (GroundAlignedGridInteractionRule interactionRule in interactionRules)
			{
				if (interactionRule != null)
				{
					if (interactionRule.existingMaterialId == interactionRule.incomingMaterialId || interactionRule.operation < AMEMNPCAILJ.Cancel || interactionRule.operation > AMEMNPCAILJ.Fuse)
					{
						throw new InvalidOperationException("Interaction rules require distinct Material IDs and a valid operation.");
					}
					if (interactionRule.operation == AMEMNPCAILJ.Fuse && FBPDJJAPMDI(interactionRule.resultMaterialId) == null)
					{
						throw new InvalidOperationException("Fusion requires a loaded result Material binding: " + interactionRule.resultMaterialId + ".");
					}
				}
			}
		}
		if (projectionMode == NNKMACOLLNF.BakedHeightfield && FHBMDAOAKLL != IPAKMNKCNOA.Ready && FHBMDAOAKLL != IPAKMNKCNOA.Missing)
		{
			throw new InvalidOperationException(string.Concat("Ground projection is not ready: ", FHBMDAOAKLL, "."));
		}
		Dictionary<int, GroundAlignedGridCircleData> dictionary = new Dictionary<int, GroundAlignedGridCircleData>(FEJJAJIPAIN);
		dictionary.set_Item(CS_0024_003C_003E8__locals15.circle.circleId, CS_0024_003C_003E8__locals15.circle);
		LEICGBLHPBJ(HJNGGJAIPNI, dictionary, GPFPEEBLKKC, AHDNMPCLDBC);
		GOOAOGCPNHL gOOAOGCPNHL = ADMDAMPKOLK(AHDNMPCLDBC, CS_0024_003C_003E8__locals15.circle, CS_0024_003C_003E8__locals15.budget);
		if (gOOAOGCPNHL != null)
		{
			AHDNMPCLDBC.FONGKFPGCNB(CS_0024_003C_003E8__locals15.circle, gOOAOGCPNHL);
		}
		else
		{
			AHDNMPCLDBC.CPHAJOBJLKL(CS_0024_003C_003E8__locals15.circle, CS_0024_003C_003E8__locals15.budget, interactionRules, (BIKNDHFJJJP previous, GOOAOGCPNHL raw) => CS_0024_003C_003E8__locals15._003C_003E4__this.BOCDLKJJBGC(CS_0024_003C_003E8__locals15.circle, previous, raw, CS_0024_003C_003E8__locals15.budget));
		}
		FEJJAJIPAIN.set_Item(CS_0024_003C_003E8__locals15.circle.circleId, CS_0024_003C_003E8__locals15.circle);
	}

	public void NCHFBDNOHNM(List<AANJAOMEHJL> JNPKKNPHAOK)
	{
		if (JNPKKNPHAOK == null)
		{
			return;
		}
		JNPKKNPHAOK.Clear();
		foreach (BIKNDHFJJJP item in GPFPEEBLKKC.DJNJEKPMEHP)
		{
			JNPKKNPHAOK.Add(new AANJAOMEHJL
			{
				NBOLBBCBGIB = item.NBOLBBCBGIB,
				NBHLDDCDGLL = item.LJCDACMECBD.circleId,
				FLDNMCBJCLG = item.FLDNMCBJCLG,
				DLOLKLOKGHI = item.DLOLKLOKGHI,
				FKIACENIBCI = item.LJCDACMECBD.materialId,
				NLLMELHCOKN = item.OFFJPDGKNDL.ILMGCCFPDEN.Length,
				BMCKDHMLBPI = (item.LJCDACMECBD.hasProjectionHeight ? item.LJCDACMECBD.projectionWorldY : (item.LJCDACMECBD.hasExpectedHeight ? item.LJCDACMECBD.expectedWorldY : JPIKGAEGHLJ().KEEEHFNDALF.y))
			});
		}
		JNPKKNPHAOK.Sort((AANJAOMEHJL a, AANJAOMEHJL b) => a.NBOLBBCBGIB.CompareTo(b.NBOLBBCBGIB));
	}

	private void JJBIFFPPEND()
	{
		LFLHKCFNLAL.Clear();
		KHAOPNLLJGE.Clear();
		GFFKHKBLLKA.Clear();
		ODGNDJLFIHH.Clear();
	}

	public bool JNJMPEDPGOC(long NBOLBBCBGIB, bool CDIIGGJBEFF = false)
	{
		OIMADJONCLP oIMADJONCLP = GPFPEEBLKKC.MIAONEDPMMA();
		if (!oIMADJONCLP.PPMOAAOHGNG(NBOLBBCBGIB))
		{
			return true;
		}
		return MFCIBAPKKHG(oIMADJONCLP, CDIIGGJBEFF);
	}

	private GOOAOGCPNHL BOCDLKJJBGC(GroundAlignedGridCircleData AELCNKBMPLD, BIKNDHFJJJP AEPJJGGOCLM, GOOAOGCPNHL AOFIBJHNADB, GOOAOGCPNHL.ANHBHIAOMMH GLCCCIMHHDB)
	{
		GOOAOGCPNHL gOOAOGCPNHL = GOOAOGCPNHL.OLKBNJGGEAD(AOFIBJHNADB, AEPJJGGOCLM.OFFJPDGKNDL, GLCCCIMHHDB);
		if (gOOAOGCPNHL.ACICCCDGLIF)
		{
			return gOOAOGCPNHL;
		}
		OKINAGCOKEO oKINAGCOKEO = JPIKGAEGHLJ();
		GOOAOGCPNHL.MGEFAPIEFOM dFADCJIPDON = gOOAOGCPNHL.DFADCJIPDON;
		double num = double.PositiveInfinity;
		double num2 = num;
		double num3 = double.NegativeInfinity;
		double num4 = num3;
		for (int i = 0; i < 4; i++)
		{
			Vector2 vector = oKINAGCOKEO.ECKIIOJOJLF(new Vector3((float)(((i & 1) == 0) ? dFADCJIPDON.AONBOMAEOHM : dFADCJIPDON.IPECNGCHNGO), oKINAGCOKEO.KEEEHFNDALF.y, (float)(((i & 2) == 0) ? dFADCJIPDON.GBOCHNIMIFF : dFADCJIPDON.KNANNLAAHBJ)));
			num = Math.Min(num, vector.x);
			num3 = Math.Max(num3, vector.x);
			num2 = Math.Min(num2, vector.y);
			num4 = Math.Max(num4, vector.y);
		}
		double num5 = Math.Floor((num + 0.5) * (double)surfaceSubdivisions);
		double num6 = Math.Floor((num2 + 0.5) * (double)surfaceSubdivisions);
		double num7 = Math.Ceiling((num3 + 0.5) * (double)surfaceSubdivisions);
		double num8 = Math.Ceiling((num4 + 0.5) * (double)surfaceSubdivisions);
		if (num5 <= -2147483648.0 || num6 <= -2147483648.0 || num7 >= 2147483647.0 || num8 >= 2147483647.0 || (num7 - num5 + 1.0) * (num8 - num6 + 1.0) * 384.0 > 67108864.0)
		{
			throw new InvalidOperationException("Projected overlap exceeds the local sample budget.");
		}
		List<GOOAOGCPNHL.CELNEHJGCNI[]> cAALLGOCCBH = new List<GOOAOGCPNHL.CELNEHJGCNI[]>();
		bool flag = true;
		NCEPPACEDIK jLGHAFBMMJN = LFBFIJIMFJP();
		double bHLKFAOFBKK = HOILKGDGOEN;
		for (int j = (int)num6; j < (int)num8; j++)
		{
			for (int k = (int)num5; k < (int)num7; k++)
			{
				GLCCCIMHHDB.PCNIAOLNFKG(16);
				GBILFDIJNJE jFCLCGEAGBI = NNPPKCEGLOB.JGKBJNMGBKI(AELCNKBMPLD, k, j, surfaceOffset);
				GBILFDIJNJE fAJEDEMCPIB = NNPPKCEGLOB.JGKBJNMGBKI(AELCNKBMPLD, k, j + 1, surfaceOffset);
				GBILFDIJNJE gBILFDIJNJE = NNPPKCEGLOB.JGKBJNMGBKI(AELCNKBMPLD, k + 1, j + 1, surfaceOffset);
				GBILFDIJNJE cALJLCJCLLJ = NNPPKCEGLOB.JGKBJNMGBKI(AELCNKBMPLD, k + 1, j, surfaceOffset);
				GBILFDIJNJE jCNKMPBLHKI = NNPPKCEGLOB.JGKBJNMGBKI(AEPJJGGOCLM.LJCDACMECBD, k, j, surfaceOffset);
				GBILFDIJNJE kGLEDBMNDKK = NNPPKCEGLOB.JGKBJNMGBKI(AEPJJGGOCLM.LJCDACMECBD, k, j + 1, surfaceOffset);
				GBILFDIJNJE gBILFDIJNJE2 = NNPPKCEGLOB.JGKBJNMGBKI(AEPJJGGOCLM.LJCDACMECBD, k + 1, j + 1, surfaceOffset);
				GBILFDIJNJE fBAIHBFDFPI = NNPPKCEGLOB.JGKBJNMGBKI(AEPJJGGOCLM.LJCDACMECBD, k + 1, j, surfaceOffset);
				flag &= IMPGLBBHEMP(cAALLGOCCBH, jFCLCGEAGBI, gBILFDIJNJE, fAJEDEMCPIB, jCNKMPBLHKI, gBILFDIJNJE2, kGLEDBMNDKK, jLGHAFBMMJN, bHLKFAOFBKK);
				flag &= IMPGLBBHEMP(cAALLGOCCBH, jFCLCGEAGBI, cALJLCJCLLJ, gBILFDIJNJE, jCNKMPBLHKI, fBAIHBFDFPI, gBILFDIJNJE2, jLGHAFBMMJN, bHLKFAOFBKK);
			}
		}
		if (flag)
		{
			return gOOAOGCPNHL;
		}
		GOOAOGCPNHL kOKKONFAHHP = GOOAOGCPNHL.BFEEFPNKBJO(cAALLGOCCBH, GLCCCIMHHDB);
		return GOOAOGCPNHL.OLKBNJGGEAD(gOOAOGCPNHL, kOKKONFAHHP, GLCCCIMHHDB);
	}

	private void GAKBHALBHEP()
	{
		NICAFNNABBO.Clear();
		LFLHKCFNLAL.Clear();
		KHAOPNLLJGE.Clear();
		for (int i = 0; i < materialBindings.Count; i++)
		{
			GroundAlignedGridMaterialBinding groundAlignedGridMaterialBinding = materialBindings.get_Item(i);
			if (groundAlignedGridMaterialBinding == null)
			{
				continue;
			}
			if (NICAFNNABBO.ContainsKey(groundAlignedGridMaterialBinding.materialId))
			{
				if (KHAOPNLLJGE.Add(groundAlignedGridMaterialBinding.materialId))
				{
					UnityEngine.Debug.LogWarning("GroundAlignedGridEffect ignored a duplicate Material binding for materialId=" + groundAlignedGridMaterialBinding.materialId + ".", this);
				}
			}
			else
			{
				NICAFNNABBO.Add(groundAlignedGridMaterialBinding.materialId, groundAlignedGridMaterialBinding.material);
			}
		}
	}

	public void ENNKONBDFGI(string IGCJFEMAFAG)
	{
		string text = NNGKAHNNNLD.BGLAGFPJCIB(IGCJFEMAFAG);
		if (!(JHDIEJDMMMC == text) || DNAFBAJKBNA == null)
		{
			projectionMode = NNKMACOLLNF.BakedHeightfield;
			DNAFBAJKBNA = null;
			GKNOLLOAPDK = 0L;
			JHDIEJDMMMC = text;
			FHBMDAOAKLL = IPAKMNKCNOA.Missing;
			MDKKBFDNALN = "Missing: flat fallback enabled";
			JPFKAHOHIHI();
		}
	}

	private static bool IMPGLBBHEMP(List<GOOAOGCPNHL.CELNEHJGCNI[]> CAALLGOCCBH, GBILFDIJNJE JFCLCGEAGBI, GBILFDIJNJE CALJLCJCLLJ, GBILFDIJNJE FAJEDEMCPIB, GBILFDIJNJE JCNKMPBLHKI, GBILFDIJNJE FBAIHBFDFPI, GBILFDIJNJE KGLEDBMNDKK, NCEPPACEDIK JLGHAFBMMJN, double BHLKFAOFBKK)
	{
		if (!FBNBHJHDFJH.HBDKFENHMFK(JFCLCGEAGBI, CALJLCJCLLJ, FAJEDEMCPIB, JLGHAFBMMJN) || !FBNBHJHDFJH.HBDKFENHMFK(JCNKMPBLHKI, FBAIHBFDFPI, KGLEDBMNDKK, JLGHAFBMMJN))
		{
			return false;
		}
		List<DIBOLMIFPCJ> nJLELAOLJLP = new List<DIBOLMIFPCJ>(3)
		{
			CEMOOPIJNDL(JFCLCGEAGBI, JCNKMPBLHKI),
			CEMOOPIJNDL(CALJLCJCLLJ, FBAIHBFDFPI),
			CEMOOPIJNDL(FAJEDEMCPIB, KGLEDBMNDKK)
		};
		nJLELAOLJLP = LLBIOBECBGO(nJLELAOLJLP, BHLKFAOFBKK, GKMAKFGNCGJ: true);
		nJLELAOLJLP = LLBIOBECBGO(nJLELAOLJLP, 0.0 - BHLKFAOFBKK, GKMAKFGNCGJ: false);
		if (nJLELAOLJLP.Count < 3)
		{
			return false;
		}
		GOOAOGCPNHL.CELNEHJGCNI[] array = new GOOAOGCPNHL.CELNEHJGCNI[nJLELAOLJLP.Count];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = nJLELAOLJLP.get_Item(i).PLBJLNMMDCI;
		}
		double num = 0.0;
		for (int j = 1; j + 1 < array.Length; j++)
		{
			num += (array[j].MDLJCPCEJCM - array[0].MDLJCPCEJCM) * (array[j + 1].JNMGEKPDOCF - array[0].JNMGEKPDOCF) - (array[j].JNMGEKPDOCF - array[0].JNMGEKPDOCF) * (array[j + 1].MDLJCPCEJCM - array[0].MDLJCPCEJCM);
		}
		if (num > 0.0)
		{
			CAALLGOCCBH.Add(array);
		}
		if (num > 0.0 && Math.Abs((double)JFCLCGEAGBI.IGFIFGLIPDK - (double)JCNKMPBLHKI.IGFIFGLIPDK) <= BHLKFAOFBKK && Math.Abs((double)CALJLCJCLLJ.IGFIFGLIPDK - (double)FBAIHBFDFPI.IGFIFGLIPDK) <= BHLKFAOFBKK)
		{
			return Math.Abs((double)FAJEDEMCPIB.IGFIFGLIPDK - (double)KGLEDBMNDKK.IGFIFGLIPDK) <= BHLKFAOFBKK;
		}
		return false;
	}

	private void AFEFAFPGGCG()
	{
		cellSize = AMMIHDNJDMF.GNPBLFGJKDM;
		coverageTexelSpacing = AMMIHDNJDMF.BIOCKGJNEOP;
		chunkSize = AMMIHDNJDMF.PCLNDLHAMKN;
		surfaceSubdivisions = AMMIHDNJDMF.IGGPKDNEDOE;
		coverageResolution = AMMIHDNJDMF.OLPFNENJJLB;
		maxChunkCount = AMMIHDNJDMF.MOHGPFHFMPM;
		coverageFilterMode = AMMIHDNJDMF.MODJLNFBHEH;
		fieldSamplingMode = AMMIHDNJDMF.GDOKHMHOCKH;
	}

	private static HDCMBAPDCGE KFACAIMLKOO(List<HDCMBAPDCGE> NCNLJJDIAOC, MPLNILCIGMA JJHIEGJDPCP, GACCAKLLHJB NLNIODAMACF)
	{
		foreach (HDCMBAPDCGE item in NCNLJJDIAOC)
		{
			if (item.FKIACENIBCI == NLNIODAMACF.FKIACENIBCI && item.NBPKHPAJGLN.Contains(JJHIEGJDPCP) && HDCMBAPDCGE.JNDBGGMOIPE(item.KCDKNPMIAGC, NLNIODAMACF.KCDKNPMIAGC))
			{
				return item;
			}
		}
		return null;
	}

	public bool IPNHOMGJMHE(Material EGJOAKNJCJF, Material FAGMGGJEEDO)
	{
		return DENIPJMPNOK(EGJOAKNJCJF, FAGMGGJEEDO, BOPHLPGGAHG: true);
	}

	private void CBOBIGPNNJD()
	{
		for (int i = 0; i < KANFCHHGCFI.Count; i++)
		{
			GBILFDIJNJE iMBDBDFDNLH = KANFCHHGCFI.get_Item(i);
			IIENOEGIOCP.FEFCMDCNIAL(iMBDBDFDNLH.JJHIEGJDPCP, iMBDBDFDNLH, iMBDBDFDNLH.LOILLEENKPO);
			if (iMBDBDFDNLH.JGKGMNMJIMK && GFFKHKBLLKA.Add(iMBDBDFDNLH.JJHIEGJDPCP.NIHLECCPOBD))
			{
				UnityEngine.Debug.LogWarning("GroundAlignedGridEffect rejected a hit outside the expected height constraint. Projection=" + iMBDBDFDNLH.JJHIEGJDPCP.NIHLECCPOBD, this);
			}
		}
	}

	private bool LOKBCLLHECI(Dictionary<int, GroundAlignedGridCircleData> LAPECPONGPF, Dictionary<int, GroundAlignedGridCircleData> HDONKAAPFGN, OIMADJONCLP EFLJCCDJCDA, OIMADJONCLP EDEAIOIDFCF, float? HEHGOKEBIPF = null)
	{
		ICIFIGGCCPC();
		if (FCNKBCMCLPD != null && EFLJCCDJCDA == ABFNCOHLKLH && EDEAIOIDFCF == BJFHJGNGIMA && FBPDJJAPMDI(PGGNMFEBCBN) == FCNKBCMCLPD && JOAPNEODMME(HHCKMFPIFOG(FCNKBCMCLPD), JKGAIIAGGGG) && !OGKDPFIIFHJ(JKGAIIAGGGG, out var _))
		{
			return HCBJBFEGPHM(JBMGBCNKIAK);
		}
		FCNKBCMCLPD = null;
		ABFNCOHLKLH = (BJFHJGNGIMA = null);
		JDEJLGIBBCE.Clear();
		if (NPNICHHGDBE == null)
		{
			ENDPNAEGANJ++;
		}
		Action action = NNPPKCEGLOB.FMGMCEJGNEJ();
		try
		{
			LEICGBLHPBJ(LAPECPONGPF, HDONKAAPFGN, EFLJCCDJCDA, EDEAIOIDFCF);
			if (!GGBDFDBJLCJ(LAPECPONGPF, HDONKAAPFGN, EFLJCCDJCDA, EDEAIOIDFCF, out var NCNLJJDIAOC))
			{
				throw new InvalidOperationException(CIIHECMICAO);
			}
			EKKFJJPOEOL = NCNLJJDIAOC;
			AMFMJAJBBAA = HEHGOKEBIPF ?? PFEALFOLDPD();
			long num = IDFMINJOCHH + LIPKIDIMCNJ + KPHOLKHNDFE;
			foreach (PAGPEGGKCKL value3 in LLFLBCJLBAD.Values)
			{
				num += value3.IDGLBCKIDOD;
			}
			if (EFLJCCDJCDA != IKNDGCBOPNB && EFLJCCDJCDA != GPFPEEBLKKC)
			{
				num += BBNCBBFLOHL(EFLJCCDJCDA);
			}
			if (EDEAIOIDFCF != EFLJCCDJCDA && EDEAIOIDFCF != IKNDGCBOPNB && EDEAIOIDFCF != GPFPEEBLKKC)
			{
				num += BBNCBBFLOHL(EDEAIOIDFCF);
			}
			long num2 = num + 4194304;
			foreach (HDCMBAPDCGE item in NCNLJJDIAOC)
			{
				if (item.GBHHJDCNCLH != null)
				{
					num2 += item.GNPMELNAPCO * 24;
				}
			}
			if (num2 > 134217728)
			{
				throw new InvalidOperationException("Prepared fields and Support exceed the 128 MiB replacement estimate.");
			}
			if (PIAACFDHCPO)
			{
				num += FPHMGLOBKLB(LAPECPONGPF, HDONKAAPFGN, EFLJCCDJCDA, EDEAIOIDFCF, num2);
			}
			NCNLJJDIAOC = (EKKFJJPOEOL = MPFGCPFLAEC(NCNLJJDIAOC));
			num2 = num + 4194304;
			long num3 = 0L;
			foreach (HDCMBAPDCGE item2 in NCNLJJDIAOC)
			{
				num3 += item2.GNPMELNAPCO;
				if (item2.GBHHJDCNCLH != null)
				{
					num2 += item2.GNPMELNAPCO * 24;
				}
			}
			if (fieldSamplingMode == OJHODJFKBGC.WorldSpace && num3 > 2097152)
			{
				throw new InvalidOperationException("Shared Coverage exceeds the 2097152 resident texel budget.");
			}
			if (num2 > 134217728)
			{
				throw new InvalidOperationException("Participant fields and Support exceed the 128 MiB replacement estimate.");
			}
			GOOAOGCPNHL.ANHBHIAOMMH gLCCCIMHHDB = new GOOAOGCPNHL.ANHBHIAOMMH();
			int num4 = 0;
			foreach (HDCMBAPDCGE item3 in NCNLJJDIAOC)
			{
				JIKMDFEDMAM(item3, EFLJCCDJCDA, item3.JOCLPKEJGPM, gLCCCIMHHDB);
				JIKMDFEDMAM(item3, EDEAIOIDFCF, item3.IEELGIJIDAL, gLCCCIMHHDB);
				item3.HABMJDEJKHJ(gLCCCIMHHDB);
				num4 += item3.DNHMMHMJGLB.Length + ((!item3.BMGAJGFHLBE) ? item3.PEBLKFCFNKM.Length : 0);
				if (num4 > 16384)
				{
					throw new InvalidOperationException("Shared Coverage exceeds the 16384 CPU boundary primitive budget.");
				}
				num += item3.NMJLGIOEAFN;
				if (item3.GBHHJDCNCLH == null)
				{
					continue;
				}
				foreach (HDCMBAPDCGE item4 in AJIHDPOJPFK)
				{
					if (item4.JGKAHBPHPFO != null && item3.EFCMENNDHPI(item4))
					{
						item3.JGKAHBPHPFO = item4.JGKAHBPHPFO;
						break;
					}
				}
				if (item3.JGKAHBPHPFO == null)
				{
					num += item3.GNPMELNAPCO * (16L + (long)(SystemInfo.SupportsTextureFormat(TextureFormat.RGBAHalf) ? 8 : 4));
				}
			}
			if (num > 134217728)
			{
				throw new InvalidOperationException("Prepared fields and Support exceed the 128 MiB replacement estimate.");
			}
			if (!PIAACFDHCPO)
			{
				return true;
			}
			List<MPLNILCIGMA> list = new List<MPLNILCIGMA>();
			foreach (KeyValuePair<MPLNILCIGMA, PAGPEGGKCKL> item5 in PJABFHKPCFC)
			{
				if (!LLFLBCJLBAD.TryGetValue(item5.Key, out var value) || value != item5.Value)
				{
					continue;
				}
				foreach (GACCAKLLHJB item6 in value.FDHAKJMAHMA)
				{
					HDCMBAPDCGE hDCMBAPDCGE = KFACAIMLKOO(NCNLJJDIAOC, item5.Key, item6);
					if (hDCMBAPDCGE == null)
					{
						throw new InvalidOperationException("Prepared Support has no matching Coverage field.");
					}
					if (hDCMBAPDCGE.JGKAHBPHPFO != item6.ANABEILDJNP || !JOAPNEODMME(hDCMBAPDCGE.MKNAHOPCDLL, item6.MKNAHOPCDLL))
					{
						list.Add(item5.Key);
						num += value.IDGLBCKIDOD;
						break;
					}
				}
			}
			if (num > 134217728)
			{
				throw new InvalidOperationException("Prepared field bindings and Support exceed the 128 MiB replacement estimate.");
			}
			foreach (MPLNILCIGMA item7 in list)
			{
				PJABFHKPCFC.set_Item(item7, PJABFHKPCFC.get_Item(item7).NCFCBCBJIFL(transform));
			}
			PMJEMFPOCPL = new HashSet<HDMKNBDJLEA>();
			foreach (HDCMBAPDCGE item8 in NCNLJJDIAOC)
			{
				if (!(item8.GBHHJDCNCLH == null))
				{
					if (item8.JGKAHBPHPFO == null)
					{
						item8.JGKAHBPHPFO = new HDMKNBDJLEA();
						item8.JGKAHBPHPFO.PALIFCKHMGC(item8.AFCNNBHAJKO, item8.MJOJBJIMBME, string.Concat(new object[4] { "GroundAlignedGrid Field ", item8.JJHIEGJDPCP, " Material ", item8.FKIACENIBCI }));
						item8.JGKAHBPHPFO.FDCHEKJPFDJ(item8);
					}
					PMJEMFPOCPL.Add(item8.JGKAHBPHPFO);
				}
			}
			foreach (KeyValuePair<MPLNILCIGMA, PAGPEGGKCKL> item9 in PJABFHKPCFC)
			{
				if (LLFLBCJLBAD.TryGetValue(item9.Key, out var value2) && value2 == item9.Value)
				{
					continue;
				}
				foreach (GACCAKLLHJB item10 in item9.Value.FDHAKJMAHMA)
				{
					HDCMBAPDCGE hDCMBAPDCGE2 = KFACAIMLKOO(NCNLJJDIAOC, item9.Key, item10);
					if (hDCMBAPDCGE2 == null)
					{
						throw new InvalidOperationException("Prepared Support has no matching Coverage field.");
					}
					item10.ANABEILDJNP = hDCMBAPDCGE2.JGKAHBPHPFO;
					item10.MKNAHOPCDLL = hDCMBAPDCGE2.MKNAHOPCDLL;
				}
				item9.Value.JHJIKENAMHC(AMFMJAJBBAA);
			}
			HLHOMBDFNNA = Math.Max(HLHOMBDFNNA, num);
			return true;
		}
		catch (Exception ex)
		{
			ICIFIGGCCPC();
			action();
			CIIHECMICAO = "Preparation failed; existing states and render resources were retained. " + ex.Message;
			return false;
		}
	}

	private int NDELKNKLOGP()
	{
		int num = ((fieldSamplingMode == OJHODJFKBGC.Legacy) ? coverageResolution : 0);
		num = (num * 397) ^ (int)fieldSamplingMode;
		if (fieldSamplingMode == OJHODJFKBGC.WorldSpace)
		{
			num = (num * 397) ^ coverageTexelSpacing.GetHashCode();
		}
		return (num * 397) ^ (int)coverageFilterMode;
	}

	[IteratorStateMachine(typeof(AJIEFEJECFK))]
	private static IEnumerable<GroundAlignedGridCircleData> GAOPGGHELKB(Dictionary<int, GroundAlignedGridCircleData> ADAPFLOCEIJ, OIMADJONCLP NKJJGLOLOFM)
	{
		//yield-return decompiler failed: Could not find currentField
		return new AJIEFEJECFK(-2)
		{
			_003C_003E3__inputs = ADAPFLOCEIJ,
			_003C_003E3__regions = NKJJGLOLOFM
		};
	}

	private void IFJHBAIALNB(IEnumerable<GroundAlignedGridCircleData> DCNCKLOKFJM, MPLNILCIGMA JJHIEGJDPCP, OKINAGCOKEO PJAICFJAHNK)
	{
		foreach (GroundAlignedGridCircleData item in DCNCKLOKFJM)
		{
			if (IONCIIPJNIP(item, JJHIEGJDPCP) && LKMDGFLPPJO.IBMBAPFDFGC(item, JJHIEGJDPCP, PJAICFJAHNK, chunkSize, LOCFMHCPNEG()))
			{
				HEPAHCOOCKO.Add(item.materialId);
			}
		}
	}

	private void OMNCIMBFCEK(OIMADJONCLP DCNCKLOKFJM)
	{
		foreach (BIKNDHFJJJP item in DCNCKLOKFJM.DJNJEKPMEHP)
		{
			LMHHLKPDPIC(item.LJCDACMECBD);
		}
	}

	private void BEJKHNKOAKJ()
	{
		if (EKKFJJPOEOL == null || PJABFHKPCFC == null)
		{
			return;
		}
		Dictionary<MPLNILCIGMA, PAGPEGGKCKL> lLFLBCJLBAD = LLFLBCJLBAD;
		List<HDCMBAPDCGE> aJIHDPOJPFK = AJIHDPOJPFK;
		LLFLBCJLBAD = PJABFHKPCFC;
		PJABFHKPCFC = null;
		IIENOEGIOCP = KDLDCPHAHPA;
		KDLDCPHAHPA = null;
		AJIHDPOJPFK = EKKFJJPOEOL;
		EKKFJJPOEOL = null;
		foreach (KeyValuePair<MPLNILCIGMA, PAGPEGGKCKL> item in lLFLBCJLBAD)
		{
			if (!LLFLBCJLBAD.TryGetValue(item.Key, out var value) || value != item.Value)
			{
				item.Value.FCHGPGONDMM(KGLHBNLBMMA: false);
			}
		}
		foreach (PAGPEGGKCKL value4 in LLFLBCJLBAD.Values)
		{
			value4.FCHGPGONDMM(KGLHBNLBMMA: true);
		}
		foreach (KeyValuePair<MPLNILCIGMA, PAGPEGGKCKL> item2 in lLFLBCJLBAD)
		{
			if (!LLFLBCJLBAD.TryGetValue(item2.Key, out var value2) || value2 != item2.Value)
			{
				item2.Value.GCOIBHGFMOC();
			}
		}
		foreach (HDCMBAPDCGE item3 in aJIHDPOJPFK)
		{
			if (item3.JGKAHBPHPFO != null && !PMJEMFPOCPL.Contains(item3.JGKAHBPHPFO))
			{
				item3.JGKAHBPHPFO.GCOIBHGFMOC();
				item3.JGKAHBPHPFO = null;
			}
		}
		PMJEMFPOCPL = null;
		DOKGPPMOFPF();
		foreach (HDCMBAPDCGE item4 in AJIHDPOJPFK)
		{
			if (!(item4.GBHHJDCNCLH == null) && item4.JGKAHBPHPFO != null)
			{
				if (!KEMHHAOMACJ.TryGetValue(item4.GBHHJDCNCLH, out var value3))
				{
					value3 = new BMLGPBNDILI();
					KEMHHAOMACJ.Add(item4.GBHHJDCNCLH, value3);
				}
				value3.DOLFEIIDMNJ = item4.MKNAHOPCDLL;
				value3.FMDDONDECMJ = Mathf.Max(value3.FMDDONDECMJ, item4.CFEIHMNHGGE);
			}
		}
		List<Material> list = new List<Material>();
		foreach (Material key in KEMHHAOMACJ.Keys)
		{
			bool flag = false;
			foreach (HDCMBAPDCGE item5 in AJIHDPOJPFK)
			{
				if (item5.GBHHJDCNCLH == key && item5.JGKAHBPHPFO != null)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				list.Add(key);
			}
		}
		foreach (Material item6 in list)
		{
			KEMHHAOMACJ.Remove(item6);
		}
	}

	private void APFHKNALDKG(bool CPOCOMDEBMK = true)
	{
		foreach (PAGPEGGKCKL value in LLFLBCJLBAD.Values)
		{
			value.GCOIBHGFMOC();
		}
		LLFLBCJLBAD.Clear();
		if (!CPOCOMDEBMK)
		{
			return;
		}
		ICIFIGGCCPC();
		HashSet<HDMKNBDJLEA> hashSet = new HashSet<HDMKNBDJLEA>();
		foreach (HDCMBAPDCGE item in AJIHDPOJPFK)
		{
			if (item.JGKAHBPHPFO != null && hashSet.Add(item.JGKAHBPHPFO))
			{
				item.JGKAHBPHPFO.GCOIBHGFMOC();
			}
		}
		AJIHDPOJPFK.Clear();
		KEMHHAOMACJ.Clear();
		JDEJLGIBBCE.Clear();
		PHJFLFDBMHK.Clear();
		FCNKBCMCLPD = null;
		ABFNCOHLKLH = (BJFHJGNGIMA = null);
		JBMGBCNKIAK = null;
		HLHOMBDFNNA = 0L;
	}

	private void IAFCKOMMLIM()
	{
		HDEKMMEPENM.Clear();
		foreach (KeyValuePair<int, long> item in EGHKIOIHEAJ)
		{
			if (FEJJAJIPAIN.ContainsKey(item.Key))
			{
				HDEKMMEPENM.Add(item.Key, item.Value);
			}
		}
		BCMLIFFKJDA = NBKPDOFENGP;
		EJKIFINGDGP = maxActiveCircles;
		FAOPOACLEBJ = true;
	}

	private int HPKLFOJCCDL(GroundAlignedGridCircleData LJCDACMECBD)
	{
		return NNPPKCEGLOB.JLMICOGNMBA(LJCDACMECBD);
	}

	private bool MFCIBAPKKHG(OIMADJONCLP AHDNMPCLDBC, bool CDIIGGJBEFF)
	{
		PKPHCALKBIC.CFNAOEAFCEB(HJNGGJAIPNI, FEJJAJIPAIN);
		return BHNONLNPLGP(CDIIGGJBEFF, AHDNMPCLDBC);
	}

	private void KMBIBLNNNBL()
	{
		if (!FAOPOACLEBJ)
		{
			return;
		}
		EGHKIOIHEAJ.Clear();
		foreach (KeyValuePair<int, long> item in HDEKMMEPENM)
		{
			if (HJNGGJAIPNI.ContainsKey(item.Key))
			{
				EGHKIOIHEAJ.Add(item.Key, item.Value);
			}
		}
		NBKPDOFENGP = BCMLIFFKJDA;
		PLFGPIMPBGP = EJKIFINGDGP;
		FAOPOACLEBJ = false;
		HCKBDLEBEHI = false;
		EBJCABNBGDC = null;
	}

	private void Update()
	{
		if (!DOHEHIOBKJM())
		{
			if (HCKBDLEBEHI)
			{
				IEPKLGFJOOG();
			}
		}
		else if (BNPKLOBKLEH())
		{
			IEPKLGFJOOG();
		}
	}

	private void FFFCPIJFPKD()
	{
		if (!PIAACFDHCPO || EKKFJJPOEOL != null)
		{
			return;
		}
		PHJFLFDBMHK.Clear();
		foreach (Material key in KEMHHAOMACJ.Keys)
		{
			PHJFLFDBMHK.Add(key);
		}
		for (int i = 0; i < PHJFLFDBMHK.Count; i++)
		{
			Material material = PHJFLFDBMHK.get_Item(i);
			if (material == null || !KEMHHAOMACJ.TryGetValue(material, out var value))
			{
				continue;
			}
			Vector2 vector = HHCKMFPIFOG(material);
			if (JOAPNEODMME(vector, value.BMKECDJALMK) && value.OIMOKAJJANE == ENDPNAEGANJ)
			{
				continue;
			}
			value.BMKECDJALMK = vector;
			value.OIMOKAJJANE = ENDPNAEGANJ;
			if (JOAPNEODMME(vector, value.DOLFEIIDMNJ))
			{
				continue;
			}
			if (!OGKDPFIIFHJ(vector, out var FMDDONDECMJ))
			{
				UnityEngine.Debug.LogWarning("GroundAlignedGridEffect retained accepted edge parameters. Invalid Material edge values or distance range: " + material.name + ".", this);
				continue;
			}
			if (FMDDONDECMJ <= value.FMDDONDECMJ)
			{
				value.DOLFEIIDMNJ = vector;
				foreach (HDCMBAPDCGE item in AJIHDPOJPFK)
				{
					if (item.GBHHJDCNCLH == material)
					{
						item.MKNAHOPCDLL = vector;
					}
				}
				foreach (PAGPEGGKCKL value2 in LLFLBCJLBAD.Values)
				{
					foreach (GACCAKLLHJB item2 in value2.FDHAKJMAHMA)
					{
						if (item2.GBHHJDCNCLH == material)
						{
							item2.MKNAHOPCDLL = vector;
						}
					}
					value2.JHJIKENAMHC(PFEALFOLDPD(), material);
				}
				continue;
			}
			NPNICHHGDBE = material;
			LCHJPJELPOG = vector;
			try
			{
				if (LOKBCLLHECI(GCDFEDBCIFD, HJNGGJAIPNI, IKNDGCBOPNB, GPFPEEBLKKC))
				{
					BEJKHNKOAKJ();
				}
				else
				{
					UnityEngine.Debug.LogWarning("GroundAlignedGridEffect retained accepted edge parameters for " + material.name + ". " + CIIHECMICAO, this);
				}
			}
			finally
			{
				NPNICHHGDBE = null;
			}
		}
	}

	public bool FJMMEHPFKAI(Vector3 ANGOFDGKFAF, float PDALIMMJEJG, float NELLDIAGKLO, out float KLCPEBDGJAM, out Vector3 EDMLKCMJGCP)
	{
		KLCPEBDGJAM = 0f;
		EDMLKCMJGCP = Vector3.up;
		if (FHBMDAOAKLL != IPAKMNKCNOA.Ready || DNAFBAJKBNA == null || !NNGKAHNNNLD.INHPOOJPCNB(ANGOFDGKFAF.x) || !NNGKAHNNNLD.INHPOOJPCNB(ANGOFDGKFAF.y) || !NNGKAHNNNLD.INHPOOJPCNB(ANGOFDGKFAF.z) || !NNGKAHNNNLD.INHPOOJPCNB(PDALIMMJEJG) || !NNGKAHNNNLD.INHPOOJPCNB(NELLDIAGKLO) || PDALIMMJEJG < 0f || NELLDIAGKLO < 0f)
		{
			return false;
		}
		NNGKAHNNNLD.PDMMJFLGCHA pDMMJFLGCHA = DNAFBAJKBNA.EHMPPDHGAEJ(ANGOFDGKFAF.x, ANGOFDGKFAF.z, ANGOFDGKFAF.y, PDALIMMJEJG, NELLDIAGKLO, OKDABHFINID: false, 0f, 0f, out var _);
		if (!pDMMJFLGCHA.LOILLEENKPO)
		{
			return false;
		}
		KLCPEBDGJAM = pDMMJFLGCHA.KLCPEBDGJAM;
		EDMLKCMJGCP = pDMMJFLGCHA.EDMLKCMJGCP;
		return true;
	}

	public void OMMBABBBMMM(string IGCJFEMAFAG)
	{
		string text = NNGKAHNNNLD.BGLAGFPJCIB(IGCJFEMAFAG);
		projectionMode = NNKMACOLLNF.BakedHeightfield;
		if (!(JHDIEJDMMMC == text) || (FHBMDAOAKLL != IPAKMNKCNOA.Loading && FHBMDAOAKLL != IPAKMNKCNOA.Ready))
		{
			DNAFBAJKBNA = null;
			GKNOLLOAPDK = 0L;
			JHDIEJDMMMC = text;
			FHBMDAOAKLL = IPAKMNKCNOA.Loading;
			MDKKBFDNALN = "Loading";
			JPFKAHOHIHI();
		}
	}

	private Dictionary<int, List<int>> GCELDOEKEFL(MPLNILCIGMA JJHIEGJDPCP, OIMADJONCLP LAPECPONGPF, OIMADJONCLP HDONKAAPFGN, GOOAOGCPNHL.ANHBHIAOMMH GLCCCIMHHDB)
	{
		Dictionary<int, List<int>> dictionary = new Dictionary<int, List<int>>();
		foreach (HDCMBAPDCGE item in EKKFJJPOEOL)
		{
			if (!item.NBPKHPAJGLN.Contains(JJHIEGJDPCP))
			{
				continue;
			}
			if (!dictionary.TryGetValue(item.FKIACENIBCI, out var value))
			{
				value = new List<int>();
				dictionary.Add(item.FKIACENIBCI, value);
			}
			if (!IPOILOFFICG(JJHIEGJDPCP, item.PJAICFJAHNK, out var AFCNNBHAJKO))
			{
				throw new InvalidOperationException("Support influence layout exceeds the coordinate range.");
			}
			GOOAOGCPNHL.MGEFAPIEFOM fAGMGGJEEDO = new HDCMBAPDCGE
			{
				PJAICFJAHNK = item.PJAICFJAHNK,
				AFCNNBHAJKO = AFCNNBHAJKO,
				CFEIHMNHGGE = item.CFEIHMNHGGE
			}.GAGOJAPAFPC();
			OIMADJONCLP[] array = new OIMADJONCLP[2] { LAPECPONGPF, HDONKAAPFGN };
			for (int i = 0; i < array.Length; i++)
			{
				foreach (BIKNDHFJJJP item2 in array[i].JKLDBCGPGKM)
				{
					GLCCCIMHHDB.PCNIAOLNFKG();
					if (item2.LJCDACMECBD.materialId == item.FKIACENIBCI && item2.OFFJPDGKNDL.DFADCJIPDON.FDKPODBCEFD(fAGMGGJEEDO))
					{
						int num = HPKLFOJCCDL(item2.LJCDACMECBD);
						if (num >= 0 && !value.Contains(num))
						{
							value.Add(num);
						}
					}
				}
			}
			if (!value.Contains(JJHIEGJDPCP.NIHLECCPOBD))
			{
				value.Add(JJHIEGJDPCP.NIHLECCPOBD);
			}
			value.Sort();
		}
		return dictionary;
	}

	private float CPFFOCEHFEE()
	{
		float num = LOCFMHCPNEG();
		foreach (GroundAlignedGridMaterialBinding materialBinding in materialBindings)
		{
			if (materialBinding != null && !(materialBinding.material == null))
			{
				Vector2 oIPNMIIEPGM;
				BMLGPBNDILI value;
				if (materialBinding.material == NPNICHHGDBE)
				{
					oIPNMIIEPGM = LCHJPJELPOG;
				}
				else
				{
					oIPNMIIEPGM = (KEMHHAOMACJ.TryGetValue(materialBinding.material, out value) ? value.DOLFEIIDMNJ : HHCKMFPIFOG(materialBinding.material));
				}
				if (OGKDPFIIFHJ(oIPNMIIEPGM, out var FMDDONDECMJ))
				{
					num = Mathf.Max(num, FMDDONDECMJ);
				}
				if (KEMHHAOMACJ.TryGetValue(materialBinding.material, out value))
				{
					num = Mathf.Max(num, value.FMDDONDECMJ);
				}
			}
		}
		return LOCFMHCPNEG() + num + cellSize + HICHBHPBCBO * 2f;
	}

	public bool JOLHNFBIIEM(Material ACCGGGPIHAM, Material FMDHHEJLPML)
	{
		return DENIPJMPNOK(ACCGGGPIHAM, FMDHHEJLPML, BOPHLPGGAHG: false);
	}

	private void MFNPPEKHHCA(float HEHGOKEBIPF)
	{
		foreach (PAGPEGGKCKL value in LLFLBCJLBAD.Values)
		{
			value.JHJIKENAMHC(HEHGOKEBIPF);
		}
	}

	public bool AOEMLHGABBE(GroundAlignedGridCircleData LJCDACMECBD, Material GBHHJDCNCLH, bool CDIIGGJBEFF)
	{
		if (GBHHJDCNCLH == null)
		{
			return APABPALEEMD("Circle creation requires a loaded Material.");
		}
		if (!PKPHCALKBIC.AFFJPPPMDLD(LJCDACMECBD) || HJNGGJAIPNI.ContainsKey(LJCDACMECBD.circleId))
		{
			return APABPALEEMD("Invalid Circle or duplicate Circle ID: " + LJCDACMECBD.circleId + ".");
		}
		if (materialBindings == null)
		{
			materialBindings = new List<GroundAlignedGridMaterialBinding>();
		}
		if (!DOHEHIOBKJM() || !BNPKLOBKLEH())
		{
			return false;
		}
		if (!EMEKLBDHJGO(GBHHJDCNCLH, NICAFNNABBO, out var FKIACENIBCI))
		{
			return false;
		}
		if (NICAFNNABBO.ContainsKey(FKIACENIBCI))
		{
			LJCDACMECBD.materialId = FKIACENIBCI;
			return AOEMLHGABBE(LJCDACMECBD, CDIIGGJBEFF);
		}
		GroundAlignedGridMaterialBinding item = new GroundAlignedGridMaterialBinding
		{
			materialId = FKIACENIBCI,
			material = GBHHJDCNCLH
		};
		materialBindings.Add(item);
		LJCDACMECBD.materialId = FKIACENIBCI;
		bool flag = false;
		try
		{
			if (!KFDBAJGPFDP(new GroundAlignedGridCircleChange[1] { GroundAlignedGridCircleChange.LDLOOKIHCMO(LJCDACMECBD) }, CDIIGGJBEFF, LDMHEHEFKNL: false))
			{
				return false;
			}
			GAKBHALBHEP();
			EJKINKKJAOB = CDDPCFBNHJL();
			flag = true;
			return true;
		}
		finally
		{
			if (!flag)
			{
				materialBindings.Remove(item);
				GAKBHALBHEP();
			}
		}
	}

	private bool APABPALEEMD(string DKMPBDOFJNA)
	{
		if (DCALLDLLKCI != DKMPBDOFJNA)
		{
			DCALLDLLKCI = DKMPBDOFJNA;
			UnityEngine.Debug.LogWarning("GroundAlignedGridEffect rejected input. " + DKMPBDOFJNA, this);
		}
		return false;
	}

	private void JPFKAHOHIHI()
	{
		OPGNPDABOHL++;
		NNPPKCEGLOB.NIJCKENBIHJ();
		IIENOEGIOCP.NIJCKENBIHJ();
		APFHKNALDKG();
		PCJHJPBCLBN.Clear();
		ODGNDJLFIHH.Clear();
		KFMDCPMEOLA = true;
		BGBBAMNHOFN(FMAAJJPGCIP.All);
		if (isActiveAndEnabled)
		{
			NPDMGKJOMDO();
		}
	}

	private void EBIOJILKPEB()
	{
		cellSize = (PKPHCALKBIC.KHJMECKLPGG(cellSize) ? Mathf.Max(0.001f, cellSize) : 1f);
		chunkSize = Mathf.Clamp(chunkSize, 1, 32);
		maxChunkCount = Mathf.Clamp(maxChunkCount, 1, 512);
		surfaceSubdivisions = Mathf.Clamp(surfaceSubdivisions, 1, 8);
		coverageResolution = Mathf.Clamp(coverageResolution, 1, 16);
		if (coverageFilterMode != FilterMode.Point)
		{
			coverageFilterMode = FilterMode.Bilinear;
		}
		raycastHeight = Mathf.Max(0.01f, raycastHeight);
		raycastDistance = Mathf.Max(0.01f, raycastDistance);
		surfaceOffset = Mathf.Max(0f, surfaceOffset);
		expectedHeightTolerance = Mathf.Max(0f, expectedHeightTolerance);
		maxHeightDelta = Mathf.Max(0f, maxHeightDelta);
		maxNormalAngle = Mathf.Clamp(maxNormalAngle, 0f, 180f);
		navMeshSampleDistance = Mathf.Max(0.01f, navMeshSampleDistance);
		transitionDuration = Mathf.Max(0.01f, transitionDuration);
		if (materialBindings == null)
		{
			materialBindings = new List<GroundAlignedGridMaterialBinding>();
		}
	}

	public bool CMABKJFFPNM(int PPDAEEAFCEN, bool CDIIGGJBEFF = false)
	{
		return BGFDBJHBHGH(new GroundAlignedGridCircleChange[1] { GroundAlignedGridCircleChange.BPHECINOEEH(PPDAEEAFCEN) }, CDIIGGJBEFF);
	}

	private int LNIAAMHGPMB()
	{
		Transform transform = ((gridSpace != null) ? gridSpace : base.transform);
		return (((((((((((chunkSize * 397) ^ cellSize.GetHashCode()) * 397) ^ transform.position.GetHashCode()) * 397) ^ transform.rotation.GetHashCode()) * 397) ^ base.transform.position.GetHashCode()) * 397) ^ base.transform.rotation.GetHashCode()) * 397) ^ base.transform.lossyScale.GetHashCode();
	}

	private void DOKGPPMOFPF()
	{
		HashSet<int> hashSet = new HashSet<int>();
		foreach (PAGPEGGKCKL value in LLFLBCJLBAD.Values)
		{
			hashSet.Add(value.OMLJOLDNBOE.NIHLECCPOBD);
			foreach (GACCAKLLHJB item2 in value.FDHAKJMAHMA)
			{
				int[] kCDKNPMIAGC = item2.KCDKNPMIAGC;
				foreach (int item in kCDKNPMIAGC)
				{
					hashSet.Add(item);
				}
			}
		}
		NNPPKCEGLOB.CBBPFDEHAMP(hashSet);
	}

	private bool DENIPJMPNOK(Material ACCGGGPIHAM, Material FMDHHEJLPML, bool BOPHLPGGAHG)
	{
		if (ACCGGGPIHAM == null || FMDHHEJLPML == null || ACCGGGPIHAM == FMDHHEJLPML)
		{
			return APABPALEEMD("Interaction rules require two distinct loaded Materials.");
		}
		List<GroundAlignedGridMaterialBinding> list = ((materialBindings != null) ? new List<GroundAlignedGridMaterialBinding>(materialBindings) : new List<GroundAlignedGridMaterialBinding>());
		Dictionary<int, Material> dictionary = new Dictionary<int, Material>();
		foreach (GroundAlignedGridMaterialBinding item in list)
		{
			if (item != null && !dictionary.ContainsKey(item.materialId))
			{
				dictionary.Add(item.materialId, item.material);
			}
		}
		if (!EMEKLBDHJGO(ACCGGGPIHAM, dictionary, out var FKIACENIBCI))
		{
			return false;
		}
		if (!dictionary.ContainsKey(FKIACENIBCI))
		{
			dictionary.Add(FKIACENIBCI, ACCGGGPIHAM);
			list.Add(new GroundAlignedGridMaterialBinding
			{
				materialId = FKIACENIBCI,
				material = ACCGGGPIHAM
			});
		}
		if (!EMEKLBDHJGO(FMDHHEJLPML, dictionary, out var FKIACENIBCI2))
		{
			return false;
		}
		if (!dictionary.ContainsKey(FKIACENIBCI2))
		{
			dictionary.Add(FKIACENIBCI2, FMDHHEJLPML);
			list.Add(new GroundAlignedGridMaterialBinding
			{
				materialId = FKIACENIBCI2,
				material = FMDHHEJLPML
			});
		}
		List<GroundAlignedGridInteractionRule> list2 = new List<GroundAlignedGridInteractionRule>();
		if (interactionRules != null)
		{
			foreach (GroundAlignedGridInteractionRule interactionRule in interactionRules)
			{
				if (interactionRule == null || !dictionary.TryGetValue(interactionRule.existingMaterialId, out var value) || !dictionary.TryGetValue(interactionRule.incomingMaterialId, out var value2) || ((!(value == ACCGGGPIHAM) || !(value2 == FMDHHEJLPML)) && (!(value == FMDHHEJLPML) || !(value2 == ACCGGGPIHAM))))
				{
					list2.Add(interactionRule);
				}
			}
		}
		if (list2.Count + ((!BOPHLPGGAHG) ? 1 : 2) > 64)
		{
			return APABPALEEMD("Interaction rules exceed the 64-rule budget.");
		}
		list2.Add(new GroundAlignedGridInteractionRule
		{
			existingMaterialId = FKIACENIBCI,
			incomingMaterialId = FKIACENIBCI2,
			matchBothOrders = !BOPHLPGGAHG,
			operation = (BOPHLPGGAHG ? AMEMNPCAILJ.ExistingWins : AMEMNPCAILJ.Cancel)
		});
		if (BOPHLPGGAHG)
		{
			list2.Add(new GroundAlignedGridInteractionRule
			{
				existingMaterialId = FKIACENIBCI2,
				incomingMaterialId = FKIACENIBCI,
				matchBothOrders = false,
				operation = AMEMNPCAILJ.IncomingWins
			});
		}
		materialBindings = list;
		interactionRules = list2;
		return true;
	}

	private void BGBBAMNHOFN(FMAAJJPGCIP BIHOOBHOMMJ)
	{
		foreach (MPLNILCIGMA key in LLFLBCJLBAD.Keys)
		{
			ACINAFOFDED(key, BIHOOBHOMMJ);
		}
	}

	private bool IPOILOFFICG(MPLNILCIGMA JJHIEGJDPCP, OKINAGCOKEO PJAICFJAHNK, out KAFKEDNIIGK AFCNNBHAJKO)
	{
		return KAFKEDNIIGK.HLCMLHODOEA(JJHIEGJDPCP, chunkSize, PJAICFJAHNK, coverageResolution, fieldSamplingMode == OJHODJFKBGC.WorldSpace, coverageTexelSpacing, int.MaxValue, out AFCNNBHAJKO);
	}

	private FMAFIBGNGHD HJLLMOJMJFK()
	{
		return new FMAFIBGNGHD
		{
			BJEEFAMCJLI = groundMask,
			GMGGBJDKIHC = raycastHeight,
			JIOOOINCFHG = raycastDistance,
			BCCIDFAAACE = surfaceOffset,
			DCDEONIAFDP = expectedHeightTolerance,
			KNIMOCMBLOA = triggerInteraction,
			LHHHJHGDCGE = useNavMesh,
			PHGHGGMBGKO = navMeshSampleDistance,
			DCMOGHMBACD = navMeshAreaMask
		};
	}

	public bool BGFDBJHBHGH(IList<GroundAlignedGridCircleChange> FBEPNMGECPC, bool CDIIGGJBEFF = false)
	{
		return KFDBAJGPFDP(FBEPNMGECPC, CDIIGGJBEFF, LDMHEHEFKNL: true);
	}

	private bool FFDJDMEPKCA(HDCMBAPDCGE EOPKFABAINC, int MGBMMFPNKKA)
	{
		return KAFKEDNIIGK.BBMGICGIPOI(EOPKFABAINC.AONBOMAEOHM, EOPKFABAINC.GBOCHNIMIFF, EOPKFABAINC.IPECNGCHNGO, EOPKFABAINC.KNANNLAAHBJ, cellSize, coverageResolution, fieldSamplingMode == OJHODJFKBGC.WorldSpace, coverageTexelSpacing, MGBMMFPNKKA, out EOPKFABAINC.AFCNNBHAJKO);
	}

	private Material FBPDJJAPMDI(int IHCHOJFOAAJ)
	{
		for (int i = 0; i < materialBindings.Count; i++)
		{
			GroundAlignedGridMaterialBinding groundAlignedGridMaterialBinding = materialBindings.get_Item(i);
			if (groundAlignedGridMaterialBinding != null && groundAlignedGridMaterialBinding.materialId == IHCHOJFOAAJ)
			{
				return groundAlignedGridMaterialBinding.material;
			}
		}
		return null;
	}

	private NCEPPACEDIK LFBFIJIMFJP()
	{
		return new NCEPPACEDIK
		{
			IGGPKDNEDOE = surfaceSubdivisions,
			ENFMCJKEMPL = maxHeightDelta,
			DPBFIOHPPIN = maxNormalAngle,
			LPOJHGAINOJ = requireSameColliderPerTriangle
		};
	}

	private void KKBHPIILABC(HDCMBAPDCGE EOPKFABAINC, IEnumerable<GroundAlignedGridCircleData> DCNCKLOKFJM, MPLNILCIGMA JJHIEGJDPCP)
	{
		double num = ((double)JJHIEGJDPCP.MDLJCPCEJCM * (double)chunkSize - 0.5) * (double)cellSize;
		double num2 = ((double)JJHIEGJDPCP.JNMGEKPDOCF * (double)chunkSize - 0.5) * (double)cellSize;
		double val = num + (double)chunkSize * (double)cellSize;
		double val2 = num2 + (double)chunkSize * (double)cellSize;
		foreach (GroundAlignedGridCircleData item in DCNCKLOKFJM)
		{
			if (item.materialId == EOPKFABAINC.FKIACENIBCI && IONCIIPJNIP(item, JJHIEGJDPCP) && LKMDGFLPPJO.IBMBAPFDFGC(item, JJHIEGJDPCP, EOPKFABAINC.PJAICFJAHNK, chunkSize, LOCFMHCPNEG()))
			{
				Vector2 vector = LKMDGFLPPJO.PCLBFGODHND(item, EOPKFABAINC.PJAICFJAHNK);
				double num3 = (double)vector.x * (double)cellSize;
				double num4 = (double)vector.y * (double)cellSize;
				double num5 = (double)item.radius + (double)LOCFMHCPNEG();
				EOPKFABAINC.AONBOMAEOHM = Math.Min(EOPKFABAINC.AONBOMAEOHM, Math.Max(num, num3 - num5));
				EOPKFABAINC.GBOCHNIMIFF = Math.Min(EOPKFABAINC.GBOCHNIMIFF, Math.Max(num2, num4 - num5));
				EOPKFABAINC.IPECNGCHNGO = Math.Max(EOPKFABAINC.IPECNGCHNGO, Math.Min(val, num3 + num5));
				EOPKFABAINC.KNANNLAAHBJ = Math.Max(EOPKFABAINC.KNANNLAAHBJ, Math.Min(val2, num4 + num5));
			}
		}
	}

	private static int EMAAIDBGBHF(MPLNILCIGMA LAPECPONGPF, MPLNILCIGMA HDONKAAPFGN)
	{
		int num = LAPECPONGPF.FLPBGHJNCKL.CompareTo(HDONKAAPFGN.FLPBGHJNCKL);
		if (num != 0)
		{
			return num;
		}
		num = LAPECPONGPF.NIHLECCPOBD.CompareTo(HDONKAAPFGN.NIHLECCPOBD);
		if (num != 0)
		{
			return num;
		}
		num = LAPECPONGPF.MDLJCPCEJCM.CompareTo(HDONKAAPFGN.MDLJCPCEJCM);
		if (num == 0)
		{
			return LAPECPONGPF.JNMGEKPDOCF.CompareTo(HDONKAAPFGN.JNMGEKPDOCF);
		}
		return num;
	}

	private GBILFDIJNJE EJNCANKLHFO(MPLNILCIGMA JJHIEGJDPCP, int MDLJCPCEJCM, int DMDHHKAKIGL)
	{
		JOECGLAHBAP jJHIEGJDPCP = new JOECGLAHBAP(MDLJCPCEJCM, DMDHHKAKIGL, surfaceSubdivisions, int.MinValue, JJHIEGJDPCP.NIHLECCPOBD);
		Vector3 nEBBDNDPPHF = JPIKGAEGHLJ().ECODGCKNFCL((float)MDLJCPCEJCM / (float)surfaceSubdivisions - 0.5f, (float)DMDHHKAKIGL / (float)surfaceSubdivisions - 0.5f, transform.position.y);
		return NNPPKCEGLOB.JGKBJNMGBKI(new DJFEGKEOLEE
		{
			JJHIEGJDPCP = jJHIEGJDPCP,
			NEBBDNDPPHF = nEBBDNDPPHF
		}, surfaceOffset);
	}

	private int CDDPCFBNHJL()
	{
		int num = materialBindings.Count;
		for (int i = 0; i < materialBindings.Count; i++)
		{
			GroundAlignedGridMaterialBinding groundAlignedGridMaterialBinding = materialBindings.get_Item(i);
			if (groundAlignedGridMaterialBinding != null)
			{
				num = (num * 397) ^ groundAlignedGridMaterialBinding.materialId;
				num = (num * 397) ^ ((groundAlignedGridMaterialBinding.material != null) ? groundAlignedGridMaterialBinding.material.GetInstanceID() : 0);
			}
		}
		return num;
	}

	public void CHHGLPBJBLB(string IGCJFEMAFAG, string MOCNOCHBIGD)
	{
		string text = NNGKAHNNNLD.BGLAGFPJCIB(IGCJFEMAFAG);
		string text2 = "[GroundAlignedGridEffect] Heightfield failed for " + text + ": " + MOCNOCHBIGD;
		if (MDKKBFDNALN != text2)
		{
			UnityEngine.Debug.LogWarning(text2, this);
		}
		MDKKBFDNALN = text2;
		if (!(JHDIEJDMMMC == text) || DNAFBAJKBNA == null)
		{
			projectionMode = NNKMACOLLNF.BakedHeightfield;
			DNAFBAJKBNA = null;
			GKNOLLOAPDK = 0L;
			JHDIEJDMMMC = text;
			FHBMDAOAKLL = IPAKMNKCNOA.Failed;
			JPFKAHOHIHI();
		}
	}

	private float PFEALFOLDPD()
	{
		if (!AGDEMPDEIAH)
		{
			return 1f;
		}
		return Mathf.Clamp01(JKMECODBBLN / Mathf.Max(0.0001f, transitionDuration));
	}

	private bool BHNONLNPLGP(bool CDIIGGJBEFF, OIMADJONCLP AHDNMPCLDBC)
	{
		EBIOJILKPEB();
		if (PKPHCALKBIC.KGJKNCHDIIJ(HJNGGJAIPNI, FEJJAJIPAIN) && GPFPEEBLKKC.ECEOPHMNMBO(AHDNMPCLDBC))
		{
			KMBIBLNNNBL();
			return true;
		}
		bool flag = CDIIGGJBEFF && Application.isPlaying && isActiveAndEnabled;
		if (JDLBKKCMKKJ() && AHDNMPCLDBC.KBKAIPBMPCC(GPFPEEBLKKC))
		{
			bool flag2 = PINHEJFHKLP(AHDNMPCLDBC);
			if (flag2)
			{
				KMBIBLNNNBL();
			}
			return flag2;
		}
		if (!LOKBCLLHECI(flag ? HJNGGJAIPNI : FEJJAJIPAIN, FEJJAJIPAIN, flag ? GPFPEEBLKKC : AHDNMPCLDBC, AHDNMPCLDBC, flag ? 0f : 1f))
		{
			return APABPALEEMD(CIIHECMICAO);
		}
		DCALLDLLKCI = null;
		if (AGDEMPDEIAH)
		{
			KILHLHIBIMJ(GCDFEDBCIFD, HJNGGJAIPNI);
		}
		OMNCIMBFCEK(IKNDGCBOPNB);
		OMNCIMBFCEK(GPFPEEBLKKC);
		OMNCIMBFCEK(AHDNMPCLDBC);
		OIMADJONCLP gPFPEEBLKKC = GPFPEEBLKKC;
		PKPHCALKBIC.CFNAOEAFCEB(HJNGGJAIPNI, NBPBJPEPIIO);
		PKPHCALKBIC.CFNAOEAFCEB(FEJJAJIPAIN, HJNGGJAIPNI);
		PKPHCALKBIC.CFNAOEAFCEB(flag ? NBPBJPEPIIO : HJNGGJAIPNI, GCDFEDBCIFD);
		GPFPEEBLKKC = AHDNMPCLDBC;
		IKNDGCBOPNB = (flag ? gPFPEEBLKKC : AHDNMPCLDBC);
		AGDEMPDEIAH = flag;
		JKMECODBBLN = 0f;
		KILHLHIBIMJ(NBPBJPEPIIO, HJNGGJAIPNI);
		KFMDCPMEOLA = true;
		BEJKHNKOAKJ();
		KFMDCPMEOLA = false;
		PCJHJPBCLBN.Clear();
		KMBIBLNNNBL();
		return true;
	}

	private int LFDHKCPBFBO(int AFCNNBHAJKO)
	{
		int num = AFCNNBHAJKO;
		num = (num * 397) ^ (int)projectionMode;
		num = (num * 397) ^ OPGNPDABOHL;
		num = (num * 397) ^ surfaceSubdivisions;
		num = (num * 397) ^ raycastHeight.GetHashCode();
		num = (num * 397) ^ raycastDistance.GetHashCode();
		if (projectionMode == NNKMACOLLNF.LegacyCollider)
		{
			num = (num * 397) ^ groundMask.value;
			num = (num * 397) ^ (int)triggerInteraction;
		}
		num = (num * 397) ^ surfaceOffset.GetHashCode();
		num = (num * 397) ^ expectedHeightTolerance.GetHashCode();
		num = (num * 397) ^ maxHeightDelta.GetHashCode();
		num = (num * 397) ^ maxNormalAngle.GetHashCode();
		num = (num * 397) ^ requireSameColliderPerTriangle.GetHashCode();
		num = (num * 397) ^ useNavMesh.GetHashCode();
		num = (num * 397) ^ navMeshSampleDistance.GetHashCode();
		return (num * 397) ^ navMeshAreaMask;
	}

	private void JIKMDFEDMAM(HDCMBAPDCGE EOPKFABAINC, OIMADJONCLP DCNCKLOKFJM, List<GOOAOGCPNHL> NKJJGLOLOFM, GOOAOGCPNHL.ANHBHIAOMMH GLCCCIMHHDB)
	{
		NKJJGLOLOFM.Clear();
		GOOAOGCPNHL.MGEFAPIEFOM mGEFAPIEFOM = EOPKFABAINC.GAGOJAPAFPC();
		List<BIKNDHFJJJP> list = new List<BIKNDHFJJJP>();
		foreach (BIKNDHFJJJP item in DCNCKLOKFJM.JKLDBCGPGKM)
		{
			GLCCCIMHHDB.PCNIAOLNFKG();
			if (item.LJCDACMECBD.materialId == EOPKFABAINC.FKIACENIBCI && item.OFFJPDGKNDL.DFADCJIPDON.FDKPODBCEFD(mGEFAPIEFOM))
			{
				int value = HPKLFOJCCDL(item.LJCDACMECBD);
				if (Array.IndexOf(EOPKFABAINC.KCDKNPMIAGC, value) >= 0)
				{
					list.Add(item);
				}
			}
		}
		list.Sort(BIKNDHFJJJP.KFFFOLPGEBE);
		foreach (BIKNDHFJJJP item2 in list)
		{
			NKJJGLOLOFM.Add(item2.OFFJPDGKNDL.MLOGMAKDOEA(mGEFAPIEFOM));
		}
	}

	private float LOCFMHCPNEG()
	{
		return HICHBHPBCBO;
	}

	private bool MDLEGAEMMOB(IEnumerable<GroundAlignedGridCircleData> DCNCKLOKFJM)
	{
		OKINAGCOKEO pJAICFJAHNK = JPIKGAEGHLJ();
		float num = LOCFMHCPNEG();
		double num2 = 2147483647.0 / (double)surfaceSubdivisions - (double)chunkSize * 2.0;
		foreach (GroundAlignedGridCircleData item in DCNCKLOKFJM)
		{
			Vector2 vector = LKMDGFLPPJO.PCLBFGODHND(item, pJAICFJAHNK);
			double num3 = ((double)item.radius + (double)num) / (double)cellSize;
			if (!PKPHCALKBIC.KHJMECKLPGG(vector.x) || !PKPHCALKBIC.KHJMECKLPGG(vector.y) || (double)Math.Abs(vector.x) + num3 > num2 || (double)Math.Abs(vector.y) + num3 > num2)
			{
				return false;
			}
			int num4 = LKMDGFLPPJO.LHMLLPNMHED((int)Math.Ceiling((double)vector.x - num3 - 0.5), chunkSize);
			int num5 = LKMDGFLPPJO.LHMLLPNMHED((int)Math.Ceiling((double)vector.y - num3 - 0.5), chunkSize);
			int num6 = LKMDGFLPPJO.LHMLLPNMHED((int)Math.Floor((double)vector.x + num3 + 0.5), chunkSize);
			int num7 = LKMDGFLPPJO.LHMLLPNMHED((int)Math.Floor((double)vector.y + num3 + 0.5), chunkSize);
			if (((long)num6 - (long)num4 + 1) * ((long)num7 - (long)num5 + 1) > maxChunkCount)
			{
				return false;
			}
			int fLPBGHJNCKL = int.MinValue;
			for (int i = num5; i <= num7; i++)
			{
				for (int j = num4; j <= num6; j++)
				{
					MPLNILCIGMA mPLNILCIGMA = new MPLNILCIGMA(j, i, fLPBGHJNCKL, HPKLFOJCCDL(item));
					if (LKMDGFLPPJO.IBMBAPFDFGC(item, mPLNILCIGMA, pJAICFJAHNK, chunkSize, num))
					{
						JGMELCMHPJB.Add(mPLNILCIGMA);
						if (JGMELCMHPJB.Count > maxChunkCount)
						{
							return false;
						}
					}
				}
			}
		}
		return true;
	}

	private bool PINHEJFHKLP(OIMADJONCLP AHDNMPCLDBC)
	{
		Dictionary<int, GroundAlignedGridCircleData> dictionary = new Dictionary<int, GroundAlignedGridCircleData>(GCDFEDBCIFD);
		OIMADJONCLP oIMADJONCLP = IKNDGCBOPNB.MIAONEDPMMA();
		foreach (KeyValuePair<int, GroundAlignedGridCircleData> item in FEJJAJIPAIN)
		{
			if (dictionary.TryGetValue(item.Key, out var value) && value.JDCCPMKECMD(item.Value))
			{
				dictionary.set_Item(item.Key, item.Value);
				oIMADJONCLP.DKHKKHCLHCD(item.Value);
			}
		}
		if (!LOKBCLLHECI(dictionary, FEJJAJIPAIN, oIMADJONCLP, AHDNMPCLDBC))
		{
			return APABPALEEMD(CIIHECMICAO);
		}
		KILHLHIBIMJ(HJNGGJAIPNI, FEJJAJIPAIN);
		PKPHCALKBIC.CFNAOEAFCEB(dictionary, GCDFEDBCIFD);
		PKPHCALKBIC.CFNAOEAFCEB(FEJJAJIPAIN, HJNGGJAIPNI);
		IKNDGCBOPNB = oIMADJONCLP;
		GPFPEEBLKKC = AHDNMPCLDBC;
		KFMDCPMEOLA = true;
		DCALLDLLKCI = null;
		BNPKLOBKLEH();
		return true;
	}

	private bool BNKKCIIKHNG(Bounds? DFADCJIPDON, FMAAJJPGCIP BIHOOBHOMMJ)
	{
		if (!DOHEHIOBKJM())
		{
			return false;
		}
		Action action = NNPPKCEGLOB.FMGMCEJGNEJ();
		Dictionary<MPLNILCIGMA, FMAAJJPGCIP> dictionary = new Dictionary<MPLNILCIGMA, FMAAJJPGCIP>(PCJHJPBCLBN);
		bool kFMDCPMEOLA = KFMDCPMEOLA;
		int bKPFONCBOPK = BKPFONCBOPK;
		bool flag = false;
		try
		{
			if (NNPPKCEGLOB.KLHCJCNOCMH(DFADCJIPDON))
			{
				KFMDCPMEOLA = true;
			}
			BKPFONCBOPK++;
			ICIFIGGCCPC();
			if (!DFADCJIPDON.HasValue)
			{
				BGBBAMNHOFN(BIHOOBHOMMJ);
			}
			else
			{
				OKINAGCOKEO oKINAGCOKEO = JPIKGAEGHLJ();
				Vector2 lhs = new Vector2(float.MaxValue, float.MaxValue);
				Vector2 lhs2 = new Vector2(float.MinValue, float.MinValue);
				for (int i = 0; i < 4; i++)
				{
					Vector2 rhs = oKINAGCOKEO.ECKIIOJOJLF(new Vector3(((i & 1) == 0) ? DFADCJIPDON.Value.min.x : DFADCJIPDON.Value.max.x, oKINAGCOKEO.KEEEHFNDALF.y, ((i & 2) == 0) ? DFADCJIPDON.Value.min.z : DFADCJIPDON.Value.max.z));
					lhs = Vector2.Min(lhs, rhs);
					lhs2 = Vector2.Max(lhs2, rhs);
				}
				foreach (MPLNILCIGMA key in LLFLBCJLBAD.Keys)
				{
					float num = (float)(key.MDLJCPCEJCM * chunkSize) - 0.5f;
					float num2 = (float)(key.JNMGEKPDOCF * chunkSize) - 0.5f;
					if (lhs2.x >= num && lhs.x <= num + (float)chunkSize && lhs2.y >= num2 && lhs.y <= num2 + (float)chunkSize)
					{
						ACINAFOFDED(key, BIHOOBHOMMJ);
					}
				}
			}
			flag = BNPKLOBKLEH();
			return flag;
		}
		catch (InvalidOperationException ex)
		{
			return APABPALEEMD(ex.Message);
		}
		finally
		{
			if (!flag)
			{
				ICIFIGGCCPC();
				action();
				BKPFONCBOPK = bKPFONCBOPK;
				KFMDCPMEOLA = kFMDCPMEOLA;
				PCJHJPBCLBN.Clear();
				foreach (KeyValuePair<MPLNILCIGMA, FMAAJJPGCIP> item in dictionary)
				{
					PCJHJPBCLBN.Add(item.Key, item.Value);
				}
			}
		}
	}

	private void Reset()
	{
		fieldSamplingMode = OJHODJFKBGC.WorldSpace;
		coverageTexelSpacing = 0.125f;
	}

	private void BMOCFJEPMCE(OIMADJONCLP AHDNMPCLDBC, int IHCHOJFOAAJ, string MOCNOCHBIGD, int HPBNJGHHNPA)
	{
		if (FEJJAJIPAIN.Remove(IHCHOJFOAAJ))
		{
			AHDNMPCLDBC.BPHECINOEEH(IHCHOJFOAAJ);
			HDEKMMEPENM.Remove(IHCHOJFOAAJ);
		}
	}

	private void KILHLHIBIMJ(Dictionary<int, GroundAlignedGridCircleData> DIIACNDBBAD, Dictionary<int, GroundAlignedGridCircleData> JNHENNBEPJA)
	{
		foreach (KeyValuePair<int, GroundAlignedGridCircleData> item in DIIACNDBBAD)
		{
			if (!JNHENNBEPJA.TryGetValue(item.Key, out var value) || !item.Value.Equals(value))
			{
				LMHHLKPDPIC(item.Value);
				if (JNHENNBEPJA.TryGetValue(item.Key, out value))
				{
					LMHHLKPDPIC(value);
				}
			}
		}
		foreach (KeyValuePair<int, GroundAlignedGridCircleData> item2 in JNHENNBEPJA)
		{
			if (!DIIACNDBBAD.ContainsKey(item2.Key))
			{
				LMHHLKPDPIC(item2.Value);
			}
		}
	}

	private static DIBOLMIFPCJ CEMOOPIJNDL(GBILFDIJNJE ACCGGGPIHAM, GBILFDIJNJE FMDHHEJLPML)
	{
		return new DIBOLMIFPCJ
		{
			PLBJLNMMDCI = new GOOAOGCPNHL.CELNEHJGCNI(ACCGGGPIHAM.NEBBDNDPPHF.x, ACCGGGPIHAM.NEBBDNDPPHF.z),
			EGPGCKBIHLM = (double)ACCGGGPIHAM.IGFIFGLIPDK - (double)FMDHHEJLPML.IGFIFGLIPDK
		};
	}

	private void LEICGBLHPBJ(Dictionary<int, GroundAlignedGridCircleData> LAPECPONGPF, Dictionary<int, GroundAlignedGridCircleData> HDONKAAPFGN, OIMADJONCLP EFLJCCDJCDA, OIMADJONCLP EDEAIOIDFCF)
	{
		if (projectionMode == NNKMACOLLNF.BakedHeightfield && requireSameColliderPerTriangle)
		{
			throw new InvalidOperationException("Heightfield v3 has no source identity. requireSameColliderPerTriangle is supported only in LegacyCollider mode.");
		}
		int num = LFDHKCPBFBO(LNIAAMHGPMB());
		float eDIOFOLGGMC = CPFFOCEHFEE();
		num = (num * 397) ^ eDIOFOLGGMC.GetHashCode();
		NNPPKCEGLOB.OKKCCPOEPCF(DNAFBAJKBNA, FHBMDAOAKLL, num, JPIKGAEGHLJ(), surfaceSubdivisions, eDIOFOLGGMC, raycastHeight, raycastDistance, expectedHeightTolerance, projectionMode, HJLLMOJMJFK(), requireSameColliderPerTriangle);
		NNPPKCEGLOB.EFOFNHDAKPN(GAOPGGHELKB(LAPECPONGPF, EFLJCCDJCDA), GAOPGGHELKB(HDONKAAPFGN, EDEAIOIDFCF));
	}

	private List<HDCMBAPDCGE> MPFGCPFLAEC(List<HDCMBAPDCGE> PKJBBKMCMGK)
	{
		List<HDCMBAPDCGE> list = new List<HDCMBAPDCGE>();
		foreach (HDCMBAPDCGE item in PKJBBKMCMGK)
		{
			if (PJABFHKPCFC == null)
			{
				item.KCDKNPMIAGC = new int[1] { item.JJHIEGJDPCP.NIHLECCPOBD };
				list.Add(item);
				continue;
			}
			List<HDCMBAPDCGE> list2 = new List<HDCMBAPDCGE>();
			foreach (MPLNILCIGMA item2 in item.NBPKHPAJGLN)
			{
				if (!PJABFHKPCFC.TryGetValue(item2, out var value))
				{
					continue;
				}
				foreach (GACCAKLLHJB item3 in value.FDHAKJMAHMA)
				{
					if (item3.FKIACENIBCI != item.FKIACENIBCI)
					{
						continue;
					}
					HDCMBAPDCGE hDCMBAPDCGE = null;
					foreach (HDCMBAPDCGE item4 in list2)
					{
						if (HDCMBAPDCGE.JNDBGGMOIPE(item4.KCDKNPMIAGC, item3.KCDKNPMIAGC))
						{
							hDCMBAPDCGE = item4;
							break;
						}
					}
					if (hDCMBAPDCGE == null)
					{
						hDCMBAPDCGE = new HDCMBAPDCGE
						{
							JJHIEGJDPCP = item.JJHIEGJDPCP,
							FKIACENIBCI = item.FKIACENIBCI,
							GBHHJDCNCLH = item.GBHHJDCNCLH,
							KCDKNPMIAGC = item3.KCDKNPMIAGC,
							PJAICFJAHNK = item.PJAICFJAHNK,
							AFCNNBHAJKO = item.AFCNNBHAJKO,
							CFEIHMNHGGE = item.CFEIHMNHGGE,
							MKNAHOPCDLL = item.MKNAHOPCDLL,
							MJOJBJIMBME = item.MJOJBJIMBME,
							AONBOMAEOHM = double.PositiveInfinity,
							GBOCHNIMIFF = double.PositiveInfinity,
							IPECNGCHNGO = double.NegativeInfinity,
							KNANNLAAHBJ = double.NegativeInfinity
						};
						list2.Add(hDCMBAPDCGE);
						list.Add(hDCMBAPDCGE);
					}
					if (!hDCMBAPDCGE.NBPKHPAJGLN.Contains(item2))
					{
						hDCMBAPDCGE.NBPKHPAJGLN.Add(item2);
					}
					foreach (int item5 in item3.FFGKAHJEJMD)
					{
						Vector2 vector = value.DKGKLLCCGJF.get_Item(item5);
						double val = value.IINKKMDOANA.AONBOMAEOHM + (double)(vector.x * (float)value.IINKKMDOANA.FGCMPAFPBJP) * value.IINKKMDOANA.BIOCKGJNEOP;
						double val2 = value.IINKKMDOANA.GBOCHNIMIFF + (double)(vector.y * (float)value.IINKKMDOANA.KLCPEBDGJAM) * value.IINKKMDOANA.BIOCKGJNEOP;
						hDCMBAPDCGE.AONBOMAEOHM = Math.Min(hDCMBAPDCGE.AONBOMAEOHM, val);
						hDCMBAPDCGE.GBOCHNIMIFF = Math.Min(hDCMBAPDCGE.GBOCHNIMIFF, val2);
						hDCMBAPDCGE.IPECNGCHNGO = Math.Max(hDCMBAPDCGE.IPECNGCHNGO, val);
						hDCMBAPDCGE.KNANNLAAHBJ = Math.Max(hDCMBAPDCGE.KNANNLAAHBJ, val2);
					}
				}
			}
			foreach (HDCMBAPDCGE item6 in list2)
			{
				if (!CGBPLDKBCHC(item6, Mathf.Min(2048, SystemInfo.maxTextureSize)))
				{
					throw new InvalidOperationException("A participant Coverage field exceeds the texture dimensions.");
				}
			}
		}
		return list;
	}

	private bool MFFKPDBFFIF()
	{
		if (maxActiveCircles == PLFGPIMPBGP)
		{
			HCKBDLEBEHI = false;
			EBJCABNBGDC = null;
			return true;
		}
		int num = HPGBHILGCLI;
		if (HCKBDLEBEHI && KKGMHCPDAHJ == maxActiveCircles && OOFFFGOFIMI == num && DOGKNKMNJNM == GPFPEEBLKKC)
		{
			return false;
		}
		Action action = NNPPKCEGLOB.FMGMCEJGNEJ();
		bool flag = false;
		try
		{
			if (maxActiveCircles < 1)
			{
				throw new InvalidOperationException("Circle limit must be a positive integer.");
			}
			PKPHCALKBIC.CFNAOEAFCEB(HJNGGJAIPNI, FEJJAJIPAIN);
			IAFCKOMMLIM();
			OIMADJONCLP aHDNMPCLDBC = GPFPEEBLKKC.MIAONEDPMMA();
			while (FEJJAJIPAIN.Count > EJKIFINGDGP)
			{
				BMOCFJEPMCE(aHDNMPCLDBC, MJEPFNECPJN(), "LimitReduced", 0);
			}
			flag = BHNONLNPLGP(CDIIGGJBEFF: true, aHDNMPCLDBC);
			if (flag)
			{
				return true;
			}
			EBJCABNBGDC = DCALLDLLKCI;
		}
		catch (InvalidOperationException ex)
		{
			EBJCABNBGDC = ex.Message;
			APABPALEEMD(ex.Message);
		}
		finally
		{
			if (!flag)
			{
				action();
			}
			FAOPOACLEBJ = false;
		}
		HCKBDLEBEHI = true;
		KKGMHCPDAHJ = maxActiveCircles;
		OOFFFGOFIMI = num;
		DOGKNKMNJNM = GPFPEEBLKKC;
		return false;
	}

	private static long BBNCBBFLOHL(OIMADJONCLP DCNCKLOKFJM)
	{
		return (long)DCNCKLOKFJM.FHPPIOJGJHN * 128L + (long)DCNCKLOKFJM.CDIPGKGEIPH * 64L + (long)DCNCKLOKFJM.PLOJGEPEHHL * 64L;
	}

	private bool BNPKLOBKLEH()
	{
		if (!PIAACFDHCPO)
		{
			return true;
		}
		if (!KFMDCPMEOLA && PCJHJPBCLBN.Count == 0 && EKKFJJPOEOL == null)
		{
			FFFCPIJFPKD();
			return true;
		}
		if (EKKFJJPOEOL == null && !LOKBCLLHECI(GCDFEDBCIFD, HJNGGJAIPNI, IKNDGCBOPNB, GPFPEEBLKKC))
		{
			return APABPALEEMD(CIIHECMICAO);
		}
		BEJKHNKOAKJ();
		KFMDCPMEOLA = false;
		PCJHJPBCLBN.Clear();
		FFFCPIJFPKD();
		return true;
	}

	private bool GIMAIKKECFJ(HDCMBAPDCGE EOPKFABAINC)
	{
		if (EOPKFABAINC.GBHHJDCNCLH == null)
		{
			return true;
		}
		bool flag = KEMHHAOMACJ.TryGetValue(EOPKFABAINC.GBHHJDCNCLH, out var value);
		if (!JDEJLGIBBCE.TryGetValue(EOPKFABAINC.GBHHJDCNCLH, out var value2))
		{
			if (EOPKFABAINC.GBHHJDCNCLH == NPNICHHGDBE)
			{
				value2 = LCHJPJELPOG;
			}
			else
			{
				value2 = (flag ? value.DOLFEIIDMNJ : HHCKMFPIFOG(EOPKFABAINC.GBHHJDCNCLH));
			}
			JDEJLGIBBCE.Add(EOPKFABAINC.GBHHJDCNCLH, value2);
		}
		EOPKFABAINC.MKNAHOPCDLL = value2;
		if (!OGKDPFIIFHJ(EOPKFABAINC.MKNAHOPCDLL, out var FMDDONDECMJ))
		{
			FCNKBCMCLPD = EOPKFABAINC.GBHHJDCNCLH;
			PGGNMFEBCBN = EOPKFABAINC.FKIACENIBCI;
			JKGAIIAGGGG = EOPKFABAINC.MKNAHOPCDLL;
			JBMGBCNKIAK = "Material requires finite EdgeSoftness > 0, EdgeNoiseAmplitude >= 0 and a representable distance range: " + EOPKFABAINC.GBHHJDCNCLH.name + ".";
			return HCBJBFEGPHM(JBMGBCNKIAK);
		}
		EOPKFABAINC.CFEIHMNHGGE = (flag ? Mathf.Max(value.FMDDONDECMJ, FMDDONDECMJ) : FMDDONDECMJ);
		return true;
	}

	public void MBCAJNHFMHM()
	{
		DNAFBAJKBNA = null;
		GKNOLLOAPDK = 0L;
		FHBMDAOAKLL = IPAKMNKCNOA.Released;
		MDKKBFDNALN = "Released";
		JPFKAHOHIHI();
	}

	public bool MEBHAEJLDOA(byte[] CBGJPGEAHKH, string IGCJFEMAFAG)
	{
		string text;
		try
		{
			text = NNGKAHNNNLD.BGLAGFPJCIB(IGCJFEMAFAG);
		}
		catch (Exception ex)
		{
			LIHKOEBAGJD(ex.Message);
			return false;
		}
		if (JHDIEJDMMMC != text)
		{
			OMMBABBBMMM(text);
		}
		try
		{
			long num = GKNOLLOAPDK + CFPEDEOEIFL + ((DNAFBAJKBNA == null) ? 0 : DNAFBAJKBNA.BHCCABADAKI) + ((CBGJPGEAHKH == null) ? 0 : (CBGJPGEAHKH.LongLength * 2)) + 524288 + 1048576;
			if (num > 268435456)
			{
				throw new InvalidOperationException("Heightfield replacement exceeds 256 MiB.");
			}
			GKNOLLOAPDK = (DNAFBAJKBNA = NNGKAHNNNLD.EDODLGNHGPF(CBGJPGEAHKH, text)).ELGAAAKOBFM;
			MKJGHELCBGG = Math.Max(MKJGHELCBGG, num);
			FHBMDAOAKLL = IPAKMNKCNOA.Ready;
			MDKKBFDNALN = "Ready";
			projectionMode = NNKMACOLLNF.BakedHeightfield;
			JPFKAHOHIHI();
			return true;
		}
		catch (Exception ex2)
		{
			CHHGLPBJBLB(text, ex2.Message);
			return false;
		}
	}

	private bool OGKDPFIIFHJ(Vector2 OIPNMIIEPGM, out float FMDDONDECMJ)
	{
		FMDDONDECMJ = Mathf.Max(OIPNMIIEPGM.x, 1E-06f) + OIPNMIIEPGM.y + 2f * HICHBHPBCBO;
		if (PKPHCALKBIC.KHJMECKLPGG(OIPNMIIEPGM.x) && OIPNMIIEPGM.x > 0f && PKPHCALKBIC.KHJMECKLPGG(OIPNMIIEPGM.y) && OIPNMIIEPGM.y >= 0f && PKPHCALKBIC.KHJMECKLPGG(FMDDONDECMJ) && FMDDONDECMJ > 0f)
		{
			return PKPHCALKBIC.KHJMECKLPGG(2f * FMDDONDECMJ);
		}
		return false;
	}

	private bool GGBDFDBJLCJ(Dictionary<int, GroundAlignedGridCircleData> LAPECPONGPF, Dictionary<int, GroundAlignedGridCircleData> HDONKAAPFGN, OIMADJONCLP EFLJCCDJCDA, OIMADJONCLP EDEAIOIDFCF, out List<HDCMBAPDCGE> NCNLJJDIAOC)
	{
		NCNLJJDIAOC = new List<HDCMBAPDCGE>();
		CIIHECMICAO = null;
		if (projectionMode == NNKMACOLLNF.BakedHeightfield && requireSameColliderPerTriangle)
		{
			return HCBJBFEGPHM("Heightfield v3 has no source identity. requireSameColliderPerTriangle is supported only in LegacyCollider mode.");
		}
		JGMELCMHPJB.Clear();
		IEnumerable<GroundAlignedGridCircleData> dCNCKLOKFJM = GAOPGGHELKB(LAPECPONGPF, EFLJCCDJCDA);
		IEnumerable<GroundAlignedGridCircleData> dCNCKLOKFJM2 = GAOPGGHELKB(HDONKAAPFGN, EDEAIOIDFCF);
		if (!MDLEGAEMMOB(dCNCKLOKFJM) || !MDLEGAEMMOB(dCNCKLOKFJM2))
		{
			return HCBJBFEGPHM("Circle support exceeds the coordinate range or maxChunkCount=" + maxChunkCount + ".");
		}
		if (JGMELCMHPJB.Count == 0)
		{
			return true;
		}
		long num = (long)chunkSize * (long)surfaceSubdivisions + 1;
		long num2 = JGMELCMHPJB.Count * num * num;
		long num3 = ((num + 15) / 16 + 1) * ((num + 15) / 16 + 1);
		if (NNPPKCEGLOB.FPHPGIFPFOJ + IIENOEGIOCP.INKPDMNODOG + num2 * 192 + JGMELCMHPJB.Count * num3 * 512 + num * num * 256 > 67108864)
		{
			return HCBJBFEGPHM("Ground projection and sample cache exceed the 64 MiB planning budget.");
		}
		if (SystemInfo.graphicsShaderLevel < 30)
		{
			return HCBJBFEGPHM("Shared Coverage requires shader model 3.0. No legacy-mask fallback was used.");
		}
		OKINAGCOKEO pJAICFJAHNK = JPIKGAEGHLJ();
		List<MPLNILCIGMA> list = new List<MPLNILCIGMA>(JGMELCMHPJB);
		list.Sort(EMAAIDBGBHF);
		int mGBMMFPNKKA = Mathf.Min(2048, SystemInfo.maxTextureSize);
		foreach (MPLNILCIGMA item in list)
		{
			if (!IPOILOFFICG(item, pJAICFJAHNK, out var _))
			{
				return HCBJBFEGPHM("A Chunk sampling UV layout exceeds the supported coordinate range.");
			}
			HEPAHCOOCKO.Clear();
			IFJHBAIALNB(dCNCKLOKFJM, item, pJAICFJAHNK);
			if (LAPECPONGPF != HDONKAAPFGN || EFLJCCDJCDA != EDEAIOIDFCF)
			{
				IFJHBAIALNB(dCNCKLOKFJM2, item, pJAICFJAHNK);
			}
			List<int> list2 = new List<int>(HEPAHCOOCKO);
			list2.Sort();
			foreach (int item2 in list2)
			{
				HDCMBAPDCGE hDCMBAPDCGE = new HDCMBAPDCGE
				{
					JJHIEGJDPCP = item,
					FKIACENIBCI = item2,
					GBHHJDCNCLH = FBPDJJAPMDI(item2),
					PJAICFJAHNK = pJAICFJAHNK,
					MJOJBJIMBME = coverageFilterMode,
					AONBOMAEOHM = double.PositiveInfinity,
					GBOCHNIMIFF = double.PositiveInfinity,
					IPECNGCHNGO = double.NegativeInfinity,
					KNANNLAAHBJ = double.NegativeInfinity
				};
				if (!GIMAIKKECFJ(hDCMBAPDCGE))
				{
					return false;
				}
				KKBHPIILABC(hDCMBAPDCGE, dCNCKLOKFJM, item);
				if (LAPECPONGPF != HDONKAAPFGN || EFLJCCDJCDA != EDEAIOIDFCF)
				{
					KKBHPIILABC(hDCMBAPDCGE, dCNCKLOKFJM2, item);
				}
				if (!double.IsPositiveInfinity(hDCMBAPDCGE.AONBOMAEOHM))
				{
					hDCMBAPDCGE.NBPKHPAJGLN.Add(item);
					if (!CGBPLDKBCHC(hDCMBAPDCGE, mGBMMFPNKKA))
					{
						return HCBJBFEGPHM("A compact Coverage field exceeds the texture dimensions.");
					}
					NCNLJJDIAOC.Add(hDCMBAPDCGE);
				}
			}
		}
		while (true)
		{
			int num4 = -1;
			int index = -1;
			long num5 = -1L;
			HDCMBAPDCGE hDCMBAPDCGE2 = null;
			for (int i = 0; i < NCNLJJDIAOC.Count; i++)
			{
				HDCMBAPDCGE hDCMBAPDCGE3 = NCNLJJDIAOC.get_Item(i);
				for (int j = i + 1; j < NCNLJJDIAOC.Count; j++)
				{
					HDCMBAPDCGE hDCMBAPDCGE4 = NCNLJJDIAOC.get_Item(j);
					if (hDCMBAPDCGE3.FKIACENIBCI != hDCMBAPDCGE4.FKIACENIBCI || hDCMBAPDCGE3.JJHIEGJDPCP.FLPBGHJNCKL != hDCMBAPDCGE4.JJHIEGJDPCP.FLPBGHJNCKL || hDCMBAPDCGE3.JJHIEGJDPCP.NIHLECCPOBD != hDCMBAPDCGE4.JJHIEGJDPCP.NIHLECCPOBD)
					{
						continue;
					}
					double num6 = hDCMBAPDCGE3.AFCNNBHAJKO.BIOCKGJNEOP * 2.0;
					if (hDCMBAPDCGE3.AONBOMAEOHM > hDCMBAPDCGE4.IPECNGCHNGO + num6 || hDCMBAPDCGE4.AONBOMAEOHM > hDCMBAPDCGE3.IPECNGCHNGO + num6 || hDCMBAPDCGE3.GBOCHNIMIFF > hDCMBAPDCGE4.KNANNLAAHBJ + num6 || hDCMBAPDCGE4.GBOCHNIMIFF > hDCMBAPDCGE3.KNANNLAAHBJ + num6)
					{
						continue;
					}
					HDCMBAPDCGE hDCMBAPDCGE5 = new HDCMBAPDCGE
					{
						JJHIEGJDPCP = hDCMBAPDCGE3.JJHIEGJDPCP,
						FKIACENIBCI = hDCMBAPDCGE3.FKIACENIBCI,
						GBHHJDCNCLH = hDCMBAPDCGE3.GBHHJDCNCLH,
						PJAICFJAHNK = pJAICFJAHNK,
						CFEIHMNHGGE = hDCMBAPDCGE3.CFEIHMNHGGE,
						MKNAHOPCDLL = hDCMBAPDCGE3.MKNAHOPCDLL,
						MJOJBJIMBME = hDCMBAPDCGE3.MJOJBJIMBME,
						AONBOMAEOHM = Math.Min(hDCMBAPDCGE3.AONBOMAEOHM, hDCMBAPDCGE4.AONBOMAEOHM),
						GBOCHNIMIFF = Math.Min(hDCMBAPDCGE3.GBOCHNIMIFF, hDCMBAPDCGE4.GBOCHNIMIFF),
						IPECNGCHNGO = Math.Max(hDCMBAPDCGE3.IPECNGCHNGO, hDCMBAPDCGE4.IPECNGCHNGO),
						KNANNLAAHBJ = Math.Max(hDCMBAPDCGE3.KNANNLAAHBJ, hDCMBAPDCGE4.KNANNLAAHBJ)
					};
					if (FFDJDMEPKCA(hDCMBAPDCGE5, mGBMMFPNKKA))
					{
						long num7 = hDCMBAPDCGE3.GNPMELNAPCO + hDCMBAPDCGE4.GNPMELNAPCO - hDCMBAPDCGE5.GNPMELNAPCO;
						if (num7 >= 0 && num7 > num5)
						{
							num4 = i;
							index = j;
							num5 = num7;
							hDCMBAPDCGE2 = hDCMBAPDCGE5;
						}
					}
				}
			}
			if (num4 < 0)
			{
				break;
			}
			HDCMBAPDCGE hDCMBAPDCGE6 = NCNLJJDIAOC.get_Item(num4);
			HDCMBAPDCGE hDCMBAPDCGE7 = NCNLJJDIAOC.get_Item(index);
			hDCMBAPDCGE2.NBPKHPAJGLN.AddRange(hDCMBAPDCGE6.NBPKHPAJGLN);
			hDCMBAPDCGE2.NBPKHPAJGLN.AddRange(hDCMBAPDCGE7.NBPKHPAJGLN);
			hDCMBAPDCGE2.NBPKHPAJGLN.Sort(EMAAIDBGBHF);
			NCNLJJDIAOC.set_Item(num4, hDCMBAPDCGE2);
			NCNLJJDIAOC.RemoveAt(index);
		}
		long num8 = 0L;
		foreach (HDCMBAPDCGE item3 in NCNLJJDIAOC)
		{
			num8 += item3.GNPMELNAPCO;
		}
		if (fieldSamplingMode == OJHODJFKBGC.WorldSpace && num8 > 2097152)
		{
			return HCBJBFEGPHM("Shared Coverage exceeds the 2097152 resident texel budget.");
		}
		return true;
	}

	public bool AOEMLHGABBE(GroundAlignedGridCircleData LJCDACMECBD, bool CDIIGGJBEFF = false)
	{
		return BGFDBJHBHGH(new GroundAlignedGridCircleChange[1] { GroundAlignedGridCircleChange.LDLOOKIHCMO(LJCDACMECBD) }, CDIIGGJBEFF);
	}

	private int MJEPFNECPJN()
	{
		int num = 0;
		long num2 = long.MaxValue;
		bool flag = false;
		foreach (KeyValuePair<int, GroundAlignedGridCircleData> item in FEJJAJIPAIN)
		{
			if (!HDEKMMEPENM.TryGetValue(item.Key, out var value))
			{
				value = long.MinValue;
			}
			if (!flag || value < num2 || (value == num2 && item.Key < num))
			{
				flag = true;
				num = item.Key;
				num2 = value;
			}
		}
		if (!flag)
		{
			throw new InvalidOperationException("Circle admission has no eviction candidate.");
		}
		return num;
	}

	private static bool JOAPNEODMME(Vector2 LAPECPONGPF, Vector2 HDONKAAPFGN)
	{
		if (LAPECPONGPF.x.Equals(HDONKAAPFGN.x))
		{
			return LAPECPONGPF.y.Equals(HDONKAAPFGN.y);
		}
		return false;
	}

	private GOOAOGCPNHL ADMDAMPKOLK(OIMADJONCLP AHDNMPCLDBC, GroundAlignedGridCircleData LJCDACMECBD, GOOAOGCPNHL.ANHBHIAOMMH GLCCCIMHHDB)
	{
		int num = 0;
		long num2 = long.MinValue;
		bool flag = false;
		foreach (KeyValuePair<int, GroundAlignedGridCircleData> item in FEJJAJIPAIN)
		{
			GLCCCIMHHDB.PCNIAOLNFKG();
			if (item.Key != LJCDACMECBD.circleId && LIMGGAMDDEK(item.Value, LJCDACMECBD, GLCCCIMHHDB))
			{
				if (!HDEKMMEPENM.TryGetValue(item.Key, out var value))
				{
					value = long.MinValue;
				}
				if (!flag || value > num2 || (value == num2 && item.Key > num))
				{
					flag = true;
					num = item.Key;
					num2 = value;
				}
			}
		}
		GOOAOGCPNHL result = null;
		if (flag)
		{
			GroundAlignedGridCircleData groundAlignedGridCircleData = FEJJAJIPAIN.get_Item(num);
			groundAlignedGridCircleData.circleId = LJCDACMECBD.circleId;
			if (groundAlignedGridCircleData.Equals(LJCDACMECBD) && AHDNMPCLDBC.EJFKOLNJNDA(num, out var ANFEFIIFDKN) && ANFEFIIFDKN.OFFJPDGKNDL.HBBLHPJICAE(LJCDACMECBD))
			{
				bool flag2 = false;
				foreach (BIKNDHFJJJP item2 in AHDNMPCLDBC.JKLDBCGPGKM)
				{
					GLCCCIMHHDB.PCNIAOLNFKG();
					if (item2.LJCDACMECBD.materialId != LJCDACMECBD.materialId && item2.OFFJPDGKNDL.DFADCJIPDON.FDKPODBCEFD(ANFEFIIFDKN.OFFJPDGKNDL.DFADCJIPDON))
					{
						flag2 = true;
						break;
					}
				}
				if (!flag2)
				{
					result = ANFEFIIFDKN.OFFJPDGKNDL;
				}
			}
			BMOCFJEPMCE(AHDNMPCLDBC, num, "EquivalentSlot", LJCDACMECBD.circleId);
		}
		while (FEJJAJIPAIN.Count >= EJKIFINGDGP)
		{
			BMOCFJEPMCE(AHDNMPCLDBC, MJEPFNECPJN(), "Capacity", LJCDACMECBD.circleId);
		}
		if (BCMLIFFKJDA == long.MaxValue)
		{
			throw new InvalidOperationException("Circle admission sequence capacity exceeded.");
		}
		HDEKMMEPENM.set_Item(LJCDACMECBD.circleId, ++BCMLIFFKJDA);
		return result;
	}

	private bool LIMGGAMDDEK(GroundAlignedGridCircleData ACCGGGPIHAM, GroundAlignedGridCircleData FMDHHEJLPML, GOOAOGCPNHL.ANHBHIAOMMH GLCCCIMHHDB)
	{
		if (ECDMCCGLLCD(ACCGGGPIHAM, FMDHHEJLPML))
		{
			return NNPPKCEGLOB.GKHKAMHDFMA(ACCGGGPIHAM, FMDHHEJLPML, GLCCCIMHHDB);
		}
		return false;
	}

	public bool DLIJGDDBLJC(IList<GroundAlignedGridCircleData> PIFOJEPECGA, bool CDIIGGJBEFF = false)
	{
		if (!DOHEHIOBKJM() || !BNPKLOBKLEH())
		{
			return false;
		}
		Action action = NNPPKCEGLOB.FMGMCEJGNEJ();
		bool flag = false;
		try
		{
			FEJJAJIPAIN.Clear();
			if (PIFOJEPECGA != null && (long)PIFOJEPECGA.Count * 128L > 67108864)
			{
				return APABPALEEMD("Circle snapshot exceeds its input memory budget.");
			}
			if (PIFOJEPECGA != null)
			{
				for (int i = 0; i < PIFOJEPECGA.Count; i++)
				{
					GroundAlignedGridCircleData groundAlignedGridCircleData = PIFOJEPECGA.get_Item(i);
					if (!PKPHCALKBIC.AFFJPPPMDLD(groundAlignedGridCircleData) || FEJJAJIPAIN.ContainsKey(groundAlignedGridCircleData.circleId))
					{
						return APABPALEEMD("Invalid Circle or duplicate snapshot ID: " + groundAlignedGridCircleData.circleId + ".");
					}
					FEJJAJIPAIN.Add(groundAlignedGridCircleData.circleId, groundAlignedGridCircleData);
				}
			}
			GOOAOGCPNHL.ANHBHIAOMMH gLCCCIMHHDB = new GOOAOGCPNHL.ANHBHIAOMMH();
			try
			{
				DGDFEJJFPAP(gLCCCIMHHDB);
			}
			catch (InvalidOperationException ex)
			{
				return APABPALEEMD(ex.Message);
			}
			if (PKPHCALKBIC.KGJKNCHDIIJ(HJNGGJAIPNI, FEJJAJIPAIN))
			{
				return flag = NPDMGKJOMDO();
			}
			OIMADJONCLP oIMADJONCLP;
			try
			{
				oIMADJONCLP = GPFPEEBLKKC.MIAONEDPMMA();
				IAFCKOMMLIM();
				foreach (KeyValuePair<int, GroundAlignedGridCircleData> item in HJNGGJAIPNI)
				{
					if (!FEJJAJIPAIN.TryGetValue(item.Key, out var value) || !value.JDCCPMKECMD(item.Value))
					{
						oIMADJONCLP.BPHECINOEEH(item.Key);
					}
				}
				List<GroundAlignedGridCircleData> list = new List<GroundAlignedGridCircleData>();
				foreach (KeyValuePair<int, GroundAlignedGridCircleData> item2 in FEJJAJIPAIN)
				{
					if (!HJNGGJAIPNI.TryGetValue(item2.Key, out var value2) || !value2.JDCCPMKECMD(item2.Value))
					{
						list.Add(item2.Value);
					}
					else if (!value2.Equals(item2.Value))
					{
						oIMADJONCLP.DKHKKHCLHCD(item2.Value);
					}
				}
				list.Sort(PKPHCALKBIC.FDNOCGBGPAO);
				foreach (GroundAlignedGridCircleData item3 in list)
				{
					FEJJAJIPAIN.Remove(item3.circleId);
					HDEKMMEPENM.Remove(item3.circleId);
				}
				foreach (GroundAlignedGridCircleData item4 in list)
				{
					JJHOBPJPMEF(oIMADJONCLP, item4, gLCCCIMHHDB);
				}
			}
			catch (InvalidOperationException ex2)
			{
				return APABPALEEMD(ex2.Message);
			}
			flag = BHNONLNPLGP(CDIIGGJBEFF, oIMADJONCLP);
			return flag;
		}
		finally
		{
			if (!flag)
			{
				action();
			}
			FAOPOACLEBJ = false;
		}
	}

	private void CIJNMDIOMFN(OIMADJONCLP AEPJJGGOCLM, OIMADJONCLP GCJPMPHCKAN, HashSet<Vector2Int> HGLHDPELNPL, GOOAOGCPNHL.ANHBHIAOMMH GLCCCIMHHDB)
	{
		foreach (BIKNDHFJJJP item in AEPJJGGOCLM.JKLDBCGPGKM)
		{
			GLCCCIMHHDB.PCNIAOLNFKG();
			if (KCFCKNKGHPA(item, GCJPMPHCKAN))
			{
				continue;
			}
			foreach (HDCMBAPDCGE item2 in EKKFJJPOEOL)
			{
				GLCCCIMHHDB.PCNIAOLNFKG();
				if (!item2.GAGOJAPAFPC().FDKPODBCEFD(item.OFFJPDGKNDL.DFADCJIPDON))
				{
					continue;
				}
				foreach (MPLNILCIGMA item3 in item2.NBPKHPAJGLN)
				{
					HGLHDPELNPL.Add(new Vector2Int(item3.MDLJCPCEJCM, item3.JNMGEKPDOCF));
				}
			}
		}
	}

	private static bool KCFCKNKGHPA(BIKNDHFJJJP ANFEFIIFDKN, OIMADJONCLP DCNCKLOKFJM)
	{
		BIKNDHFJJJP ANFEFIIFDKN2 = null;
		if (ANFEFIIFDKN.NBOLBBCBGIB == 0L)
		{
			DCNCKLOKFJM.EJFKOLNJNDA(ANFEFIIFDKN.LJCDACMECBD.circleId, out ANFEFIIFDKN2);
		}
		else
		{
			foreach (BIKNDHFJJJP item in DCNCKLOKFJM.DJNJEKPMEHP)
			{
				if (item.NBOLBBCBGIB == ANFEFIIFDKN.NBOLBBCBGIB)
				{
					ANFEFIIFDKN2 = item;
					break;
				}
			}
		}
		if (ANFEFIIFDKN2 != null && ANFEFIIFDKN.OFFJPDGKNDL == ANFEFIIFDKN2.OFFJPDGKNDL)
		{
			return ANFEFIIFDKN.LJCDACMECBD.Equals(ANFEFIIFDKN2.LJCDACMECBD);
		}
		return false;
	}

	private bool HKKFNLCBOBG()
	{
		JGMELCMHPJB.Clear();
		if (!MDLEGAEMMOB(GAOPGGHELKB(GCDFEDBCIFD, IKNDGCBOPNB)) || !MDLEGAEMMOB(GAOPGGHELKB(HJNGGJAIPNI, GPFPEEBLKKC)))
		{
			return APABPALEEMD("Current sampling configuration exceeds the support or field budget. Existing resources were retained.");
		}
		foreach (MPLNILCIGMA item in JGMELCMHPJB)
		{
			if (!LLFLBCJLBAD.ContainsKey(item))
			{
				LLFLBCJLBAD.Add(item, new PAGPEGGKCKL(transform, item));
				ACINAFOFDED(item, FMAAJJPGCIP.All);
			}
		}
		LEFJENPKBPB.Clear();
		foreach (MPLNILCIGMA key in LLFLBCJLBAD.Keys)
		{
			if (!JGMELCMHPJB.Contains(key))
			{
				LEFJENPKBPB.Add(key);
			}
		}
		for (int i = 0; i < LEFJENPKBPB.Count; i++)
		{
			MPLNILCIGMA mPLNILCIGMA = LEFJENPKBPB.get_Item(i);
			LLFLBCJLBAD.get_Item(mPLNILCIGMA).GCOIBHGFMOC();
			LLFLBCJLBAD.Remove(mPLNILCIGMA);
			PCJHJPBCLBN.Remove(mPLNILCIGMA);
			ODGNDJLFIHH.Remove(mPLNILCIGMA);
		}
		MPNOGLKAFKP();
		return true;
	}

	private void BKAMMEMAJNN(MPLNILCIGMA JJHIEGJDPCP, int IJGKMDJPCPM, NOFMMDKDODG PLDNADKNAIA)
	{
		if (IJGKMDJPCPM > 0 && (!PLDNADKNAIA.LHBBBAIFCPN || PLDNADKNAIA.JLDBMLDLEKN == 0))
		{
			if (ODGNDJLFIHH.Add(JJHIEGJDPCP))
			{
				UnityEngine.Debug.LogWarning(string.Concat("GroundAlignedGridEffect generated no valid projected triangles for chunk ", JJHIEGJDPCP, "."), this);
			}
		}
		else
		{
			ODGNDJLFIHH.Remove(JJHIEGJDPCP);
		}
	}

	public void PMIHLADCFDC()
	{
		BNKKCIIKHNG(null, FMAAJJPGCIP.Geometry);
	}

	public void NIJCKENBIHJ()
	{
		GCDFEDBCIFD.Clear();
		HJNGGJAIPNI.Clear();
		IKNDGCBOPNB = (GPFPEEBLKKC = GPFPEEBLKKC.JBJALKJPLDI());
		NBPBJPEPIIO.Clear();
		FEJJAJIPAIN.Clear();
		EGHKIOIHEAJ.Clear();
		HDEKMMEPENM.Clear();
		NBKPDOFENGP = (BCMLIFFKJDA = 0L);
		FAOPOACLEBJ = (HCKBDLEBEHI = false);
		EBJCABNBGDC = null;
		JGMELCMHPJB.Clear();
		IIENOEGIOCP.NIJCKENBIHJ();
		PCJHJPBCLBN.Clear();
		AGDEMPDEIAH = false;
		NNPPKCEGLOB.NIJCKENBIHJ();
		JKMECODBBLN = 0f;
		KFMDCPMEOLA = false;
		DCALLDLLKCI = null;
		APFHKNALDKG();
		JJBIFFPPEND();
	}

	public void FDCHEKJPFDJ()
	{
		BNKKCIIKHNG(null, FMAAJJPGCIP.All);
	}

	public bool NPDMGKJOMDO()
	{
		ENDPNAEGANJ++;
		HCKBDLEBEHI = false;
		if (DOHEHIOBKJM())
		{
			return BNPKLOBKLEH();
		}
		return false;
	}

	private bool JDLBKKCMKKJ()
	{
		if (HJNGGJAIPNI.Count != FEJJAJIPAIN.Count)
		{
			return false;
		}
		bool flag = false;
		foreach (KeyValuePair<int, GroundAlignedGridCircleData> item in HJNGGJAIPNI)
		{
			if (!FEJJAJIPAIN.TryGetValue(item.Key, out var value) || !item.Value.JDCCPMKECMD(value))
			{
				return false;
			}
			flag |= !item.Value.Equals(value);
		}
		return flag;
	}

	internal OKINAGCOKEO JPIKGAEGHLJ()
	{
		Transform transform = ((gridSpace != null) ? gridSpace : base.transform);
		float num = Mathf.Max(0.001f, cellSize);
		Quaternion quaternion = Quaternion.Euler(0f, transform.eulerAngles.y, 0f);
		return new OKINAGCOKEO(transform.position, quaternion * Vector3.right * num, quaternion * Vector3.forward * num, num);
	}

	private void LMHHLKPDPIC(GroundAlignedGridCircleData LJCDACMECBD)
	{
		OKINAGCOKEO pJAICFJAHNK = JPIKGAEGHLJ();
		float lIAJHOKAFPH = LOCFMHCPNEG() + ((fieldSamplingMode == OJHODJFKBGC.Legacy) ? (cellSize * 2f) : Mathf.Max(cellSize * 2f, HICHBHPBCBO * 4f));
		foreach (MPLNILCIGMA key in LLFLBCJLBAD.Keys)
		{
			if (LKMDGFLPPJO.IBMBAPFDFGC(LJCDACMECBD, key, pJAICFJAHNK, chunkSize, lIAJHOKAFPH))
			{
				ACINAFOFDED(key, FMAAJJPGCIP.Shape);
			}
		}
	}

	private bool KFDBAJGPFDP(IList<GroundAlignedGridCircleChange> FBEPNMGECPC, bool CDIIGGJBEFF, bool LDMHEHEFKNL)
	{
		if (LDMHEHEFKNL && (!DOHEHIOBKJM() || !BNPKLOBKLEH()))
		{
			return false;
		}
		Action action = NNPPKCEGLOB.FMGMCEJGNEJ();
		bool flag = false;
		try
		{
			if (FBEPNMGECPC == null || FBEPNMGECPC.Count == 0)
			{
				return true;
			}
			PKPHCALKBIC.CFNAOEAFCEB(HJNGGJAIPNI, FEJJAJIPAIN);
			IAFCKOMMLIM();
			OIMADJONCLP oIMADJONCLP;
			try
			{
				oIMADJONCLP = GPFPEEBLKKC.MIAONEDPMMA();
				GOOAOGCPNHL.ANHBHIAOMMH aNHBHIAOMMH = new GOOAOGCPNHL.ANHBHIAOMMH();
				for (int i = 0; i < FBEPNMGECPC.Count; i++)
				{
					aNHBHIAOMMH.PCNIAOLNFKG();
					GroundAlignedGridCircleChange groundAlignedGridCircleChange = FBEPNMGECPC.get_Item(i);
					int circleId = groundAlignedGridCircleChange.circle.circleId;
					if (groundAlignedGridCircleChange.operation == INEEKPEHJPK.Remove)
					{
						FEJJAJIPAIN.Remove(circleId);
						oIMADJONCLP.BPHECINOEEH(circleId);
						HDEKMMEPENM.Remove(circleId);
						continue;
					}
					if (!PKPHCALKBIC.AFFJPPPMDLD(groundAlignedGridCircleChange.circle))
					{
						return APABPALEEMD("Invalid Circle data for ID: " + circleId + ".");
					}
					bool flag2 = FEJJAJIPAIN.TryGetValue(circleId, out var value);
					switch (groundAlignedGridCircleChange.operation)
					{
					case INEEKPEHJPK.Add:
						if (flag2)
						{
							return APABPALEEMD("Circle Add requires a new ID: " + circleId + ".");
						}
						JJHOBPJPMEF(oIMADJONCLP, groundAlignedGridCircleChange.circle, aNHBHIAOMMH);
						break;
					case INEEKPEHJPK.Update:
						if (!flag2)
						{
							return APABPALEEMD("Circle Update requires an existing ID: " + circleId + ".");
						}
						if (!value.Equals(groundAlignedGridCircleChange.circle))
						{
							if (value.JDCCPMKECMD(groundAlignedGridCircleChange.circle))
							{
								oIMADJONCLP.DKHKKHCLHCD(groundAlignedGridCircleChange.circle);
								FEJJAJIPAIN.set_Item(circleId, groundAlignedGridCircleChange.circle);
								break;
							}
							oIMADJONCLP.BPHECINOEEH(circleId);
							FEJJAJIPAIN.Remove(circleId);
							HDEKMMEPENM.Remove(circleId);
							JJHOBPJPMEF(oIMADJONCLP, groundAlignedGridCircleChange.circle, aNHBHIAOMMH);
						}
						break;
					default:
						return APABPALEEMD("Unknown Circle change operation.");
					}
				}
			}
			catch (InvalidOperationException ex)
			{
				return APABPALEEMD(ex.Message);
			}
			flag = BHNONLNPLGP(CDIIGGJBEFF, oIMADJONCLP);
			return flag;
		}
		finally
		{
			if (!flag)
			{
				action();
			}
			FAOPOACLEBJ = false;
		}
	}

	private void OnDisable()
	{
		PKPHCALKBIC.CFNAOEAFCEB(HJNGGJAIPNI, GCDFEDBCIFD);
		IKNDGCBOPNB = GPFPEEBLKKC;
		AGDEMPDEIAH = false;
		JKMECODBBLN = 0f;
		APFHKNALDKG();
		IIENOEGIOCP.NIJCKENBIHJ();
		PCJHJPBCLBN.Clear();
		KFMDCPMEOLA = false;
		KHNNJNNNFAM = false;
		NNPPKCEGLOB.NIJCKENBIHJ();
	}

	private bool DOHEHIOBKJM()
	{
		EBIOJILKPEB();
		int num = LNIAAMHGPMB();
		int num2 = LFDHKCPBFBO(num);
		int num3 = NDELKNKLOGP();
		int num4 = CDDPCFBNHJL();
		if (!KHNNJNNNFAM || num != MLABNEFOFPP || num3 != GGGECEJPBAD || num2 != MFOCDIPCKMN || num4 != EJKINKKJAOB || maxChunkCount != CGEPDAEFPAL)
		{
			JGMELCMHPJB.Clear();
			if ((fieldSamplingMode != OJHODJFKBGC.Legacy && fieldSamplingMode != OJHODJFKBGC.WorldSpace) || !PKPHCALKBIC.KHJMECKLPGG(HICHBHPBCBO) || !PKPHCALKBIC.KHJMECKLPGG(2f * HICHBHPBCBO) || HICHBHPBCBO <= 0f || !LOKBCLLHECI(GCDFEDBCIFD, HJNGGJAIPNI, IKNDGCBOPNB, GPFPEEBLKKC))
			{
				if (NAPPPHFDCNN)
				{
					AFEFAFPGGCG();
				}
				return APABPALEEMD("Sampling configuration was not committed. Existing resources and Circle states were retained. " + (CIIHECMICAO ?? "Invalid field sampling mode or spacing."));
			}
		}
		if (!KHNNJNNNFAM || num != MLABNEFOFPP)
		{
			PCJHJPBCLBN.Clear();
			KFMDCPMEOLA = true;
		}
		if (!KHNNJNNNFAM || num2 != MFOCDIPCKMN)
		{
			BGBBAMNHOFN(FMAAJJPGCIP.Geometry);
			KFMDCPMEOLA = true;
		}
		if (!KHNNJNNNFAM || num3 != GGGECEJPBAD)
		{
			BGBBAMNHOFN(FMAAJJPGCIP.Shape);
			KFMDCPMEOLA = true;
		}
		if (!KHNNJNNNFAM || num4 != EJKINKKJAOB)
		{
			GAKBHALBHEP();
			BGBBAMNHOFN(FMAAJJPGCIP.Shape | FMAAJJPGCIP.Material);
			KFMDCPMEOLA = true;
		}
		if (!KHNNJNNNFAM || maxChunkCount != CGEPDAEFPAL)
		{
			KFMDCPMEOLA = true;
		}
		MLABNEFOFPP = num;
		MFOCDIPCKMN = num2;
		GGGECEJPBAD = num3;
		EJKINKKJAOB = num4;
		CGEPDAEFPAL = maxChunkCount;
		KHNNJNNNFAM = true;
		AMMIHDNJDMF = new EJNMPCHCOBE
		{
			GNPBLFGJKDM = cellSize,
			BIOCKGJNEOP = coverageTexelSpacing,
			PCLNDLHAMKN = chunkSize,
			IGGPKDNEDOE = surfaceSubdivisions,
			OLPFNENJJLB = coverageResolution,
			MOHGPFHFMPM = maxChunkCount,
			MODJLNFBHEH = coverageFilterMode,
			GDOKHMHOCKH = fieldSamplingMode
		};
		NAPPPHFDCNN = true;
		return MFFKPDBFFIF();
	}

	public Vector2 GNFPJGDKOOL(Vector3 NMKNAJPAIIM)
	{
		return JPIKGAEGHLJ().ECKIIOJOJLF(NMKNAJPAIIM);
	}

	public Vector3 BKJMPFELKHP(Vector2 CAGAGMCCGBM, float IIDLNHFNHMB)
	{
		return JPIKGAEGHLJ().ECODGCKNFCL(CAGAGMCCGBM.x, CAGAGMCCGBM.y, IIDLNHFNHMB);
	}

	private bool EMEKLBDHJGO(Material GBHHJDCNCLH, Dictionary<int, Material> JFECKPKINIC, out int FKIACENIBCI)
	{
		bool flag = false;
		FKIACENIBCI = 0;
		foreach (KeyValuePair<int, Material> item in JFECKPKINIC)
		{
			if (!(item.Value != GBHHJDCNCLH) && (!flag || item.Key < FKIACENIBCI))
			{
				FKIACENIBCI = item.Key;
				flag = true;
			}
		}
		if (flag)
		{
			return true;
		}
		HashSet<int> hashSet = new HashSet<int>(JFECKPKINIC.Keys);
		foreach (GroundAlignedGridCircleData value in GCDFEDBCIFD.Values)
		{
			hashSet.Add(value.materialId);
		}
		foreach (GroundAlignedGridCircleData value2 in HJNGGJAIPNI.Values)
		{
			hashSet.Add(value2.materialId);
		}
		foreach (BIKNDHFJJJP item2 in IKNDGCBOPNB.DJNJEKPMEHP)
		{
			hashSet.Add(item2.LJCDACMECBD.materialId);
		}
		foreach (BIKNDHFJJJP item3 in GPFPEEBLKKC.DJNJEKPMEHP)
		{
			hashSet.Add(item3.LJCDACMECBD.materialId);
		}
		if (interactionRules != null)
		{
			foreach (GroundAlignedGridInteractionRule interactionRule in interactionRules)
			{
				if (interactionRule != null)
				{
					hashSet.Add(interactionRule.existingMaterialId);
					hashSet.Add(interactionRule.incomingMaterialId);
					if (interactionRule.operation == AMEMNPCAILJ.Fuse)
					{
						hashSet.Add(interactionRule.resultMaterialId);
					}
				}
			}
		}
		while (hashSet.Contains(FKIACENIBCI))
		{
			if (FKIACENIBCI == int.MaxValue)
			{
				return APABPALEEMD("No available Material ID.");
			}
			FKIACENIBCI++;
		}
		return true;
	}

	private bool HCBJBFEGPHM(string DKMPBDOFJNA)
	{
		CIIHECMICAO = DKMPBDOFJNA;
		return false;
	}

	private void DGDFEJJFPAP(GOOAOGCPNHL.ANHBHIAOMMH GLCCCIMHHDB)
	{
		List<GroundAlignedGridCircleData> list = new List<GroundAlignedGridCircleData>(FEJJAJIPAIN.Values);
		list.Sort(PKPHCALKBIC.FDNOCGBGPAO);
		FEJJAJIPAIN.Clear();
		foreach (GroundAlignedGridCircleData item in list)
		{
			GLCCCIMHHDB.PCNIAOLNFKG();
			Dictionary<int, GroundAlignedGridCircleData> dictionary = new Dictionary<int, GroundAlignedGridCircleData>(FEJJAJIPAIN);
			dictionary.set_Item(item.circleId, item);
			LEICGBLHPBJ(HJNGGJAIPNI, dictionary, GPFPEEBLKKC, GPFPEEBLKKC);
			int key = 0;
			bool flag = false;
			foreach (KeyValuePair<int, GroundAlignedGridCircleData> item2 in FEJJAJIPAIN)
			{
				if (LIMGGAMDDEK(item2.Value, item, GLCCCIMHHDB))
				{
					key = item2.Key;
					flag = true;
					break;
				}
			}
			if (flag)
			{
				FEJJAJIPAIN.Remove(key);
			}
			if (FEJJAJIPAIN.Count >= maxActiveCircles)
			{
				int num = int.MaxValue;
				foreach (int key2 in FEJJAJIPAIN.Keys)
				{
					num = Math.Min(num, key2);
				}
				FEJJAJIPAIN.Remove(num);
			}
			FEJJAJIPAIN.Add(item.circleId, item);
		}
	}

	public bool JGBGDMNFCKL(bool CDIIGGJBEFF = false)
	{
		if (GPFPEEBLKKC.NMNCNFPDCDO == 0)
		{
			return true;
		}
		OIMADJONCLP oIMADJONCLP = GPFPEEBLKKC.MIAONEDPMMA();
		oIMADJONCLP.GEJKLCDDLFK();
		return MFCIBAPKKHG(oIMADJONCLP, CDIIGGJBEFF);
	}

	private void OnValidate()
	{
		EBIOJILKPEB();
	}

	private void ACINAFOFDED(MPLNILCIGMA JJHIEGJDPCP, FMAAJJPGCIP BIHOOBHOMMJ)
	{
		PCJHJPBCLBN.TryGetValue(JJHIEGJDPCP, out var value);
		PCJHJPBCLBN.set_Item(JJHIEGJDPCP, value | BIHOOBHOMMJ);
	}

	private void OnEnable()
	{
		KHNNJNNNFAM = false;
		if (DOHEHIOBKJM())
		{
			BNPKLOBKLEH();
		}
	}

	private void ICIFIGGCCPC()
	{
		if (PJABFHKPCFC != null)
		{
			foreach (KeyValuePair<MPLNILCIGMA, PAGPEGGKCKL> item in PJABFHKPCFC)
			{
				if (!LLFLBCJLBAD.TryGetValue(item.Key, out var value) || value != item.Value)
				{
					item.Value.GCOIBHGFMOC();
				}
			}
			PJABFHKPCFC = null;
		}
		KDLDCPHAHPA = null;
		PMJEMFPOCPL = null;
		if (EKKFJJPOEOL == null)
		{
			return;
		}
		HashSet<HDMKNBDJLEA> hashSet = new HashSet<HDMKNBDJLEA>();
		foreach (HDCMBAPDCGE item2 in AJIHDPOJPFK)
		{
			if (item2.JGKAHBPHPFO != null)
			{
				hashSet.Add(item2.JGKAHBPHPFO);
			}
		}
		foreach (HDCMBAPDCGE item3 in EKKFJJPOEOL)
		{
			if (item3.JGKAHBPHPFO != null && hashSet.Add(item3.JGKAHBPHPFO))
			{
				item3.JGKAHBPHPFO.GCOIBHGFMOC();
			}
		}
		EKKFJJPOEOL = null;
	}

	private long FPHMGLOBKLB(Dictionary<int, GroundAlignedGridCircleData> LAPECPONGPF, Dictionary<int, GroundAlignedGridCircleData> HDONKAAPFGN, OIMADJONCLP EFLJCCDJCDA, OIMADJONCLP EDEAIOIDFCF, long HAJBOODDJOK)
	{
		PJABFHKPCFC = new Dictionary<MPLNILCIGMA, PAGPEGGKCKL>();
		KDLDCPHAHPA = new global::HPFAEOBHMDM<GBILFDIJNJE>();
		HashSet<Vector2Int> hashSet = new HashSet<Vector2Int>();
		List<MPLNILCIGMA> list = new List<MPLNILCIGMA>(JGMELCMHPJB);
		list.Sort(EMAAIDBGBHF);
		List<GroundAlignedGridCircleData> list2 = new List<GroundAlignedGridCircleData>();
		List<GroundAlignedGridCircleData> list3 = new List<GroundAlignedGridCircleData>();
		bool flag = !KHNNJNNNFAM || LNIAAMHGPMB() != MLABNEFOFPP || LFDHKCPBFBO(LNIAAMHGPMB()) != MFOCDIPCKMN || NDELKNKLOGP() != GGGECEJPBAD || CDDPCFBNHJL() != EJKINKKJAOB || NPNICHHGDBE != null;
		foreach (MPLNILCIGMA item in list)
		{
			IJEILGBGHLI(GAOPGGHELKB(LAPECPONGPF, EFLJCCDJCDA), item, list2);
			IJEILGBGHLI(GAOPGGHELKB(HDONKAAPFGN, EDEAIOIDFCF), item, list3);
			if (flag || !LLFLBCJLBAD.TryGetValue(item, out var value) || !CMNMACDKEDN(list2, value.EHFKHPGKONB) || !CMNMACDKEDN(list3, value.BCKNOBEDEGJ) || (PCJHJPBCLBN.TryGetValue(item, out var value2) && (value2 & (FMAAJJPGCIP.Geometry | FMAAJJPGCIP.Material)) != 0))
			{
				hashSet.Add(new Vector2Int(item.MDLJCPCEJCM, item.JNMGEKPDOCF));
			}
		}
		foreach (MPLNILCIGMA key in LLFLBCJLBAD.Keys)
		{
			if (!JGMELCMHPJB.Contains(key))
			{
				hashSet.Add(new Vector2Int(key.MDLJCPCEJCM, key.JNMGEKPDOCF));
			}
		}
		GOOAOGCPNHL.ANHBHIAOMMH gLCCCIMHHDB = new GOOAOGCPNHL.ANHBHIAOMMH();
		CIJNMDIOMFN(IKNDGCBOPNB, EFLJCCDJCDA, hashSet, gLCCCIMHHDB);
		CIJNMDIOMFN(EFLJCCDJCDA, IKNDGCBOPNB, hashSet, gLCCCIMHHDB);
		CIJNMDIOMFN(GPFPEEBLKKC, EDEAIOIDFCF, hashSet, gLCCCIMHHDB);
		CIJNMDIOMFN(EDEAIOIDFCF, GPFPEEBLKKC, hashSet, gLCCCIMHHDB);
		Dictionary<int, Material> dictionary = new Dictionary<int, Material>();
		foreach (GroundAlignedGridMaterialBinding materialBinding in materialBindings)
		{
			if (materialBinding != null && !dictionary.ContainsKey(materialBinding.materialId))
			{
				dictionary.Add(materialBinding.materialId, materialBinding.material);
			}
		}
		long num = 0L;
		OKINAGCOKEO pJAICFJAHNK = JPIKGAEGHLJ();
		List<PAGPEGGKCKL> list4 = new List<PAGPEGGKCKL>();
		foreach (MPLNILCIGMA item2 in list)
		{
			if (!hashSet.Contains(new Vector2Int(item2.MDLJCPCEJCM, item2.JNMGEKPDOCF)))
			{
				PJABFHKPCFC.Add(item2, LLFLBCJLBAD.get_Item(item2));
				continue;
			}
			PAGPEGGKCKL pAGPEGGKCKL = new PAGPEGGKCKL(transform, item2, ABNNCEIBMHB: true);
			PJABFHKPCFC.Add(item2, pAGPEGGKCKL);
			IJEILGBGHLI(GAOPGGHELKB(LAPECPONGPF, EFLJCCDJCDA), item2, pAGPEGGKCKL.EHFKHPGKONB);
			IJEILGBGHLI(GAOPGGHELKB(HDONKAAPFGN, EDEAIOIDFCF), item2, pAGPEGGKCKL.BCKNOBEDEGJ);
			PNNJPCPPDHO.Clear();
			pAGPEGGKCKL.FADFAGPEJPL(chunkSize, pJAICFJAHNK, LOCFMHCPNEG(), dictionary, PNNJPCPPDHO);
			KLEFPCHNLJG();
			if (!IPOILOFFICG(item2, pJAICFJAHNK, out var AFCNNBHAJKO))
			{
				throw new InvalidOperationException("Support UV layout exceeds the coordinate range.");
			}
			pAGPEGGKCKL.IINKKMDOANA = AFCNNBHAJKO;
			LLGIAKJNAMB.JCHGGADFJFH(pAGPEGGKCKL, chunkSize, surfaceSubdivisions, pJAICFJAHNK, KDLDCPHAHPA, OJHLKILBNIG);
			foreach (DJFEGKEOLEE item3 in OJHLKILBNIG)
			{
				GBILFDIJNJE iMBDBDFDNLH = NNPPKCEGLOB.JGKBJNMGBKI(item3, surfaceOffset);
				KDLDCPHAHPA.FEFCMDCNIAL(item3.JJHIEGJDPCP, iMBDBDFDNLH, iMBDBDFDNLH.LOILLEENKPO);
			}
			if (NNPPKCEGLOB.FPHPGIFPFOJ + IIENOEGIOCP.INKPDMNODOG + KDLDCPHAHPA.INKPDMNODOG > 67108864)
			{
				throw new InvalidOperationException("Prepared projection caches exceed the 64 MiB estimate.");
			}
			list4.Clear();
			foreach (PAGPEGGKCKL value3 in PJABFHKPCFC.Values)
			{
				if (value3.OMLJOLDNBOE.MDLJCPCEJCM == item2.MDLJCPCEJCM && value3.OMLJOLDNBOE.JNMGEKPDOCF == item2.JNMGEKPDOCF && value3.OMLJOLDNBOE.NIHLECCPOBD < item2.NIHLECCPOBD)
				{
					list4.Add(value3);
				}
			}
			list4.Sort((PAGPEGGKCKL a, PAGPEGGKCKL b) => a.OMLJOLDNBOE.NIHLECCPOBD.CompareTo(b.OMLJOLDNBOE.NIHLECCPOBD));
			NOFMMDKDODG pLDNADKNAIA = LLGIAKJNAMB.LCDPGLOIAGK(pAGPEGGKCKL, chunkSize, pJAICFJAHNK, KDLDCPHAHPA, LFBFIJIMFJP(), list4, GCELDOEKEFL(item2, EFLJCCDJCDA, EDEAIOIDFCF, gLCCCIMHHDB), EJNCANKLHFO, HOILKGDGOEN, gLCCCIMHHDB, 134217728 - HAJBOODDJOK - num);
			num += pAGPEGGKCKL.IDGLBCKIDOD;
			if (NNPPKCEGLOB.FPHPGIFPFOJ + IIENOEGIOCP.INKPDMNODOG + KDLDCPHAHPA.INKPDMNODOG > 67108864)
			{
				throw new InvalidOperationException("Prepared projection caches exceed the 64 MiB estimate.");
			}
			BKAMMEMAJNN(item2, pAGPEGGKCKL.CGNLLOMBNLC.Count, pLDNADKNAIA);
		}
		return num;
	}

	public bool KKMCIEBDNPG(int PPDAEEAFCEN)
	{
		return HJNGGJAIPNI.ContainsKey(PPDAEEAFCEN);
	}

	private static Vector2 HHCKMFPIFOG(Material GBHHJDCNCLH)
	{
		return new Vector2(GBHHJDCNCLH.HasProperty(PAGPEGGKCKL.FIFIDGCKBPK) ? GBHHJDCNCLH.GetFloat(PAGPEGGKCKL.FIFIDGCKBPK) : float.NaN, GBHHJDCNCLH.HasProperty(PAGPEGGKCKL.GOKGHAKGDOI) ? GBHHJDCNCLH.GetFloat(PAGPEGGKCKL.GOKGHAKGDOI) : float.NaN);
	}

	public bool BGFDBJHBHGH(GroundAlignedGridCircleChangeSet PJICACJBJKE, bool CDIIGGJBEFF = false)
	{
		return BGFDBJHBHGH(PJICACJBJKE?.changes, CDIIGGJBEFF);
	}

	public void LIHKOEBAGJD(string MOCNOCHBIGD)
	{
		if (DNAFBAJKBNA == null)
		{
			projectionMode = NNKMACOLLNF.BakedHeightfield;
			FHBMDAOAKLL = IPAKMNKCNOA.Failed;
			MDKKBFDNALN = "Heightfield Scene identity unavailable: " + MOCNOCHBIGD;
			UnityEngine.Debug.LogWarning("[GroundAlignedGridEffect] " + MDKKBFDNALN, this);
			JPFKAHOHIHI();
		}
	}

	private static List<DIBOLMIFPCJ> LLBIOBECBGO(List<DIBOLMIFPCJ> NJLELAOLJLP, double ADMFKLMEHJJ, bool GKMAKFGNCGJ)
	{
		List<DIBOLMIFPCJ> list = new List<DIBOLMIFPCJ>(NJLELAOLJLP.Count + 1);
		if (NJLELAOLJLP.Count == 0)
		{
			return list;
		}
		DIBOLMIFPCJ dIBOLMIFPCJ = NJLELAOLJLP.get_Item(NJLELAOLJLP.Count - 1);
		bool flag = (GKMAKFGNCGJ ? (dIBOLMIFPCJ.EGPGCKBIHLM <= ADMFKLMEHJJ) : (dIBOLMIFPCJ.EGPGCKBIHLM >= ADMFKLMEHJJ));
		foreach (DIBOLMIFPCJ item in NJLELAOLJLP)
		{
			bool flag2 = (GKMAKFGNCGJ ? (item.EGPGCKBIHLM <= ADMFKLMEHJJ) : (item.EGPGCKBIHLM >= ADMFKLMEHJJ));
			if (flag2 != flag)
			{
				DIBOLMIFPCJ dIBOLMIFPCJ2 = dIBOLMIFPCJ;
				DIBOLMIFPCJ dIBOLMIFPCJ3 = item;
				if (dIBOLMIFPCJ2.PLBJLNMMDCI.MDLJCPCEJCM > dIBOLMIFPCJ3.PLBJLNMMDCI.MDLJCPCEJCM || (dIBOLMIFPCJ2.PLBJLNMMDCI.MDLJCPCEJCM == dIBOLMIFPCJ3.PLBJLNMMDCI.MDLJCPCEJCM && dIBOLMIFPCJ2.PLBJLNMMDCI.JNMGEKPDOCF > dIBOLMIFPCJ3.PLBJLNMMDCI.JNMGEKPDOCF))
				{
					DIBOLMIFPCJ dIBOLMIFPCJ4 = dIBOLMIFPCJ2;
					dIBOLMIFPCJ2 = dIBOLMIFPCJ3;
					dIBOLMIFPCJ3 = dIBOLMIFPCJ4;
				}
				double num = (ADMFKLMEHJJ - dIBOLMIFPCJ2.EGPGCKBIHLM) / (dIBOLMIFPCJ3.EGPGCKBIHLM - dIBOLMIFPCJ2.EGPGCKBIHLM);
				list.Add(new DIBOLMIFPCJ
				{
					EGPGCKBIHLM = ADMFKLMEHJJ,
					PLBJLNMMDCI = new GOOAOGCPNHL.CELNEHJGCNI(dIBOLMIFPCJ2.PLBJLNMMDCI.MDLJCPCEJCM + (dIBOLMIFPCJ3.PLBJLNMMDCI.MDLJCPCEJCM - dIBOLMIFPCJ2.PLBJLNMMDCI.MDLJCPCEJCM) * num, dIBOLMIFPCJ2.PLBJLNMMDCI.JNMGEKPDOCF + (dIBOLMIFPCJ3.PLBJLNMMDCI.JNMGEKPDOCF - dIBOLMIFPCJ2.PLBJLNMMDCI.JNMGEKPDOCF) * num)
				});
			}
			if (flag2)
			{
				list.Add(item);
			}
			dIBOLMIFPCJ = item;
			flag = flag2;
		}
		return list;
	}

	public void PMIHLADCFDC(Bounds NHIFFHODDDI)
	{
		BNKKCIIKHNG(NHIFFHODDDI, FMAAJJPGCIP.Geometry);
	}
}
