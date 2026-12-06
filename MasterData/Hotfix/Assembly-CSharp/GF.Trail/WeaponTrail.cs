using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace GF.Trail;

[ExecuteAlways]
public class WeaponTrail : MonoBehaviour
{
	public enum CFHLOGLFHNM
	{
		Stretch,
		Tile,
		DistributePerSegment,
		RepeatPerSegment,
		Static
	}

	private struct IOLOCJEIMLL(Vector3 OPADFCOKLIM, Quaternion LLKOLAIIBDB, Vector3 NLEPJEHDPIN)
	{
		public Vector3 OPADFCOKLIM = OPADFCOKLIM;

		public Quaternion LLKOLAIIBDB = LLKOLAIIBDB;

		public Vector3 NLEPJEHDPIN = NLEPJEHDPIN;
	}

	private struct PIGJCNAGHKO
	{
		public bool LOILLEENKPO;

		public int EJCEGJFNNMH;

		public float HENEBMOODHF;

		public Vector3 OPADFCOKLIM;

		public Quaternion LLKOLAIIBDB;

		public Vector3 NLEPJEHDPIN;

		public float AEHCMJNDDHA;
	}

	private struct DJCLGBPAEGE
	{
		public float AEHCMJNDDHA;

		public float HENEBMOODHF;

		public float ILACPGFJCKP;

		public float GDFMJNMAEDM;

		public int NEHFBAAFJCP;

		public Vector3 HLHOGCEHCMD;

		public int HLKAHLLCDJF;
	}

	private struct MMFEAADPJPO
	{
		public int ELODNJKNOPP;

		public int EFOGFHDOPCH;

		public bool LOILLEENKPO;

		public int AMNPAHLBDFN;
	}

	public const float Epsilon = 0.0001f;

	private const int NJNLMCKGMNO = 65535;

	private const int BOCLGPLHBGL = 256;

	private const int HHPBFLIDJBN = 3;

	private const int JJFDGGLGIDM = 32767;

	private const double GLAIICKHMFA = 0.01;

	private static readonly double CFKIBCBKMPA = Math.Cos(8.726646259971648E-05);

	public bool PlayOnEnable = true;

	[Tooltip("拖尾使用的材质")]
	[Header("Material")]
	[SerializeField]
	private Material material;

	[SerializeField]
	[Min(0.01f)]
	[Tooltip("单个采样锚点的存活时间（秒），值越大拖尾越长")]
	[Header("Lifetime")]
	private float duration = 0.5f;

	[Header("Vertex Color")]
	[Tooltip("按截面生命周期控制顶点色和透明度，0 表示新生，1 表示接近消亡")]
	[SerializeField]
	private bool colorOverLifetimeEnabled;

	[Tooltip("生命周期颜色渐变，会写入网格顶点色")]
	[SerializeField]
	private Gradient colorOverLifetime = MKILINGPIDD(Color.white);

	[Tooltip("按拖尾长度位置控制顶点色和透明度，0 表示尾部，1 表示头部")]
	[SerializeField]
	private bool colorOverTrailEnabled;

	[SerializeField]
	[Tooltip("沿拖尾方向的颜色渐变，会与生命周期颜色相乘")]
	private Gradient colorOverTrail = MKILINGPIDD(Color.white);

	[SerializeField]
	[Tooltip("拖尾纹理映射模式，类似 Particle System Trail 的 Texture Mode")]
	[Header("Texture")]
	private CFHLOGLFHNM textureMode;

	[SerializeField]
	[Tooltip("Tile / RepeatPerSegment / Static 使用的长度单位（米）。通常保持 1。")]
	[Min(0.001f)]
	private float tileLength = 1f;

	[Header("Sampling")]
	[Tooltip("提交新锚点的最小位移（米）。低于此值只移动 live head 截面贴合发射器，不新增锚点、不改索引。")]
	[Min(0.001f)]
	[SerializeField]
	private float minVertexDistance = 0.3f;

	[Tooltip("触发强制细分的距离阈值。新旧锚点间距超过此值时按距离均匀插值补采样。")]
	[SerializeField]
	[Min(0.01f)]
	private float maxVertexDistance = 5f;

	[SerializeField]
	[Min(0.01f)]
	[Tooltip("触发强制细分的时间阈值。新旧锚点时间间隔超过此值时按时间均匀插值补采样。内部下限 0.01s。")]
	private float maxSampleInterval = 0.05f;

	[SerializeField]
	[Range(0f, 180f)]
	[Tooltip("触发强制细分的拐角阈值（度）。新旧方向夹角超过此值时按距离补采样。角度越小越平滑、锚点越多。180° 表示完全反向（倒车）才触发。")]
	private float minCornerAngle = 30f;

	[SerializeField]
	[Tooltip("单帧细分次数上限。距离/角度/时间触发时取最大值，最终不超过此上限。锚点池满后自动退化尾部，不会因插入过多而爆顶点。")]
	[Min(1f)]
	private int maxSubdivisionsPerFrame = 2;

	[Header("Section")]
	[Tooltip("截面路径是否闭合，至少需要 3 个路径点才会生效。闭合截面会增加索引数量。")]
	[SerializeField]
	private bool closedLoop;

	[SerializeField]
	[Tooltip("拖尾截面的局部空间路径点，按顺序连接生成截面形状")]
	private Vector3[] pathPoints = new Vector3[2]
	{
		new Vector3(0f, 0f, -0.5f),
		new Vector3(0f, 0f, 0.5f)
	};

	[Range(8f, 256f)]
	[Tooltip("最大锚点数量上限。拖尾历史超过此值时自动退化尾部最老的锚点。")]
	[Header("Capacity")]
	[SerializeField]
	private int maxAnchorPoints = 128;

	[SerializeField]
	[Header("Memory")]
	[Tooltip("禁用组件时释放运行时缓存。对象池里大量闲置拖尾建议开启；频繁启停的武器拖尾可关闭以避免重复分配。")]
	private bool releaseBuffersOnDisable;

	private GameObject ONDBOGJOMBI;

	private Mesh CEMFPDKCEDH;

	private MeshFilter BIEBFNGBLIG;

	private MeshRenderer CCBEAOLAHEG;

	private Transform KMJIHGABOMM;

	private PIGJCNAGHKO[] LBLLBGABIHD;

	private Vector3[] PNHOKGLFNOF;

	private Vector3[] PDEFPOKLEKK;

	private int CAAFOPIHLGK;

	private int NGLLJHDMPDD;

	private int OMONGOBJJFI;

	private int BODLLFPJCOM = -1;

	private int GKLDKJEPMGD;

	private int JHPFLJHDLCP;

	private int DFMBFIAJBKI;

	private int KGKDAAEPEIO;

	private int NCFGONDLFGD;

	private int DMNKPKCPAIM;

	private int LEIDKPDKDNO;

	private int BBJNFOKNBGA = -1;

	private int KANJCONFMPH = -1;

	private int IOJPLPBMICN;

	private int IFDGGFAJCHH;

	private int FJABBDNAMHP = -1;

	private int FCPOJPJEJOG = -1;

	private bool BNCNBPAIGPA = true;

	private bool ABIFNFEAIOP;

	private float LJJAOIOBHKD;

	private int GNOEGICMGED;

	private int FJJBPHDANNO;

	private bool DEJOEJJBFJA;

	private bool DHNLDMBMANG;

	private float MEKBCNDEDFP;

	private IOLOCJEIMLL IFPOBBFCPJI;

	private float JPJHODPPBEM;

	private Vector3 ANBDGDMODKN = Vector3.forward;

	private IOLOCJEIMLL IFKAPGBECMO;

	private float FHLCCPIIAHA;

	private float OFCNMILAKCO;

	private bool OCDLPBCDEOM;

	private bool DDKPFBBNNLA;

	private bool AJFOPBEKJPA = true;

	private bool HAMJCPFIONN = true;

	private bool GCBEEGFALHN;

	private bool DOOICGBCBKA = true;

	private Vector3[] NNFEGIFEHCH;

	private Color32[] BKOGCMLCLLO;

	private Vector2[] FGAPNOLOBOG;

	private ushort[] OAACDOFAPIP;

	private DJCLGBPAEGE[] FHAKIMNDEOI;

	private MMFEAADPJPO[] OHIICNHABLL;

	private Bounds MPIEHGKHLDL;

	private Bounds NMOPNIMOCPK;

	private bool BBGNGKBLMLB;

	private int OMBCOPDGIDF;

	private int DJGNGOECBMB;

	private int OBKOKLFGHIN;

	private int HDGCKHAEOGB;

	private int AHBFMFMJDMF;

	private int DIECMJMCPMJ;

	private int OHHHLCLAGAG;

	private int KLOICLHGIED = int.MaxValue;

	private int EOPDHFJNNGO = -1;

	private bool CDMPOCFELFP = true;

	private bool BKLLDCDBEFF;

	public Vector3[] IJKEAFKNBND
	{
		get
		{
			return pathPoints;
		}
		set
		{
			pathPoints = value;
			ICLIEKKKNNB();
		}
	}

	public bool ILJAGGEBBPE
	{
		get
		{
			if (closedLoop && pathPoints != null)
			{
				return pathPoints.Length >= 3;
			}
			return false;
		}
	}

	public Mesh KHDHHMCMCHG => CEMFPDKCEDH;

	public int DMEONGDEIAL => GKLDKJEPMGD;

	public int EFGOCKNLDKI => OMONGOBJJFI;

	public int IHAJIIIPLEB => EOOCGGJCFJF();

	public int MPCEFDMDAFA => KGKDAAEPEIO;

	public int PJIKAKFEBMO => IOJPLPBMICN;

	public int FHENEBJNMLH => IFDGGFAJCHH;

	public int LNJJDMMDJDO => IFDGGFAJCHH / 3;

	public int DKIEECHEBII => MMHIKFPPMGA();

	public int DJNAMOJKIBC => NKDCPMDNCGC();

	public float JPMKCCDGHAE => minVertexDistance;

	public float HAHKNHFKIOI => maxVertexDistance;

	public float GBOMFEDLANH => maxSampleInterval;

	public float FFPMLGEOIDA => minCornerAngle;

	public bool KJLMFGJFJIG
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public bool GHALLAECBCF => DHNLDMBMANG;

	public bool GCKEKIHDCJN => AJFOPBEKJPA;

	public bool NFPCBJLKFBL => HAMJCPFIONN;

	public int IJMMIIKEPBA => GNOEGICMGED;

	public int PAOKNIGKIBL => CAAFOPIHLGK;

	public int GLFHGFODLKE => NGLLJHDMPDD;

	public long FALAOOCDJLL
	{
		get
		{
			long num = 0L;
			if (LBLLBGABIHD != null)
			{
				num += (long)LBLLBGABIHD.Length * 52L;
			}
			if (PNHOKGLFNOF != null)
			{
				num += (long)PNHOKGLFNOF.Length * 12L;
			}
			if (PDEFPOKLEKK != null)
			{
				num += (long)PDEFPOKLEKK.Length * 12L;
			}
			if (NNFEGIFEHCH != null)
			{
				num += (long)NNFEGIFEHCH.Length * 12L;
			}
			if (BKOGCMLCLLO != null)
			{
				num += (long)BKOGCMLCLLO.Length * 4L;
			}
			if (FGAPNOLOBOG != null)
			{
				num += (long)FGAPNOLOBOG.Length * 8L;
			}
			if (OAACDOFAPIP != null)
			{
				num += (long)OAACDOFAPIP.Length * 2L;
			}
			if (FHAKIMNDEOI != null)
			{
				num += (long)FHAKIMNDEOI.Length * 56L;
			}
			if (OHIICNHABLL != null)
			{
				num += (long)OHIICNHABLL.Length * 16L;
			}
			return num;
		}
	}

	public long AADNPHIOEBK => 0L;

	public long JONJKOLBAFE => AADNPHIOEBK;

	public long EGELMNBBIDC
	{
		get
		{
			if (!CEMFPDKCEDH || CAAFOPIHLGK <= 0 || NGLLJHDMPDD <= 0)
			{
				return 0L;
			}
			long num = (long)CAAFOPIHLGK * 24L;
			long num2 = (long)NGLLJHDMPDD * 2L;
			return num + num2;
		}
	}

	public long GFJNICCIGHP => FALAOOCDJLL + AADNPHIOEBK + EGELMNBBIDC;

	private bool LLDGNNCPBAB
	{
		get
		{
			if (!colorOverLifetimeEnabled)
			{
				return colorOverTrailEnabled;
			}
			return true;
		}
	}

	private static bool KHJMECKLPGG(float IMBDBDFDNLH)
	{
		if (!float.IsNaN(IMBDBDFDNLH))
		{
			return !float.IsInfinity(IMBDBDFDNLH);
		}
		return false;
	}

	internal static Bounds BFBCPHJOABG(Vector3 AHODKMPDNEP, Vector3 HIDMHKCBMGC)
	{
		Vector3 vector = HIDMHKCBMGC - AHODKMPDNEP;
		return new Bounds(AHODKMPDNEP + vector * 0.5f, vector);
	}

	private int PBPOFGOLNDJ(int IEBKLELCPED)
	{
		if (IEBKLELCPED <= 0)
		{
			return 0;
		}
		return Mathf.Max(2, 65535 / IEBKLELCPED);
	}

	private void DMACFKMJGIE()
	{
		if (DCFDCNPPPPB())
		{
			int num = GOFBOGPKCNP(Mathf.Max(IBKGEDMOEMO(), FJJBPHDANNO));
			int num2 = NDBHAEDLGEM(num);
			if (CAAFOPIHLGK > num || NGLLJHDMPDD > num2)
			{
				NFKNLALONBF(num, OGDEBIIGABN: true);
			}
		}
	}

	private void BOFGCIIOLJL(int HAFPGGIEKDM)
	{
		int num = EOOCGGJCFJF();
		if (HAFPGGIEKDM <= OMONGOBJJFI || OMONGOBJJFI >= num)
		{
			return;
		}
		int num2 = Mathf.Min(DFOKFILIHHJ(OMONGOBJJFI, HAFPGGIEKDM, OMHGGKJJFMP()), num);
		if (num2 > OMONGOBJJFI)
		{
			PIGJCNAGHKO[] lBLLBGABIHD = LBLLBGABIHD;
			Vector3[] pNHOKGLFNOF = PNHOKGLFNOF;
			int oMONGOBJJFI = OMONGOBJJFI;
			int gKLDKJEPMGD = GKLDKJEPMGD;
			PIGJCNAGHKO[] array = new PIGJCNAGHKO[num2];
			Vector3[] array2 = new Vector3[num2 * JHPFLJHDLCP];
			for (int i = 0; i < gKLDKJEPMGD; i++)
			{
				int num3 = ((oMONGOBJJFI > 0) ? ((BODLLFPJCOM - gKLDKJEPMGD + 1 + i + oMONGOBJJFI) % oMONGOBJJFI) : i);
				array[i] = lBLLBGABIHD[num3];
				Array.Copy(pNHOKGLFNOF, num3 * JHPFLJHDLCP, array2, i * JHPFLJHDLCP, JHPFLJHDLCP);
			}
			LBLLBGABIHD = array;
			PNHOKGLFNOF = array2;
			OMONGOBJJFI = num2;
			BODLLFPJCOM = ((gKLDKJEPMGD > 0) ? (gKLDKJEPMGD - 1) : (-1));
			BNCNBPAIGPA = true;
		}
	}

	private IOLOCJEIMLL AEJPCNFJFFG()
	{
		if (!KMJIHGABOMM)
		{
			KMJIHGABOMM = transform;
		}
		IOLOCJEIMLL HOCIPHHIENE = new IOLOCJEIMLL(KMJIHGABOMM.position, KMJIHGABOMM.rotation, KMJIHGABOMM.lossyScale);
		if (!KHJMECKLPGG(in HOCIPHHIENE))
		{
			return IFPOBBFCPJI;
		}
		return HOCIPHHIENE;
	}

	private void DLGIMPKIIPA(int POAAELKFHKN, int OGIMDNHHNHN, int AMNPAHLBDFN, ref bool LNJIBHAJNFB)
	{
		if (POAAELKFHKN >= 0 && POAAELKFHKN < OHIICNHABLL.Length)
		{
			LDGCAJAICHH(POAAELKFHKN, OGIMDNHHNHN);
			OHIICNHABLL[POAAELKFHKN].LOILLEENKPO = false;
			OHIICNHABLL[POAAELKFHKN].ELODNJKNOPP = -1;
			OHIICNHABLL[POAAELKFHKN].EFOGFHDOPCH = -1;
			OHIICNHABLL[POAAELKFHKN].AMNPAHLBDFN = AMNPAHLBDFN;
			LNJIBHAJNFB = true;
		}
	}

	private int HPOCGHBLMMB(ref int OGPGCFCPLDI, int[] BOOJBCELCCL)
	{
		if (BOOJBCELCCL == null || BOOJBCELCCL.Length == 0)
		{
			if (OGPGCFCPLDI == int.MaxValue)
			{
				OGPGCFCPLDI = 0;
			}
			return ++OGPGCFCPLDI;
		}
		if (OGPGCFCPLDI == int.MaxValue)
		{
			Array.Clear(BOOJBCELCCL, 0, BOOJBCELCCL.Length);
			OGPGCFCPLDI = 0;
		}
		return ++OGPGCFCPLDI;
	}

	public void BNNFECIHIHC(float PHLIBECGKMO, Vector3 OPADFCOKLIM, Quaternion LLKOLAIIBDB)
	{
		MGIDDDMAKHK();
		IOLOCJEIMLL HOCIPHHIENE = new IOLOCJEIMLL(OPADFCOKLIM, LLKOLAIIBDB, KMJIHGABOMM ? KMJIHGABOMM.lossyScale : Vector3.one);
		if (KHJMECKLPGG(in HOCIPHHIENE))
		{
			ACPPHLEGJGN(PHLIBECGKMO, HOCIPHHIENE, AJFOPBEKJPA, AJFOPBEKJPA);
		}
	}

	private static Vector3 BOJMJGEAMHN(Quaternion LLKOLAIIBDB)
	{
		Vector3 vector = LLKOLAIIBDB * Vector3.forward;
		if (!(vector.sqrMagnitude > 0.0001f))
		{
			return Vector3.forward;
		}
		return vector.normalized;
	}

	private static Vector3 OKIEPLENENN(Vector3 IDFFHLDMBCL, Vector3 DHJCDCCAMOA, Vector3 MMDAOCFNNBE, Vector3 GLNHIDAOGFN, float GIANBBJADPH)
	{
		if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000a: Invalid branch target*/;
	}

	private void PLCHPLJCKKK()
	{
		PLCHPLJCKKK(AIKDMFPCFOL: false);
	}

	private static bool KHJMECKLPGG(Vector3 IMBDBDFDNLH)
	{
		if (KHJMECKLPGG(IMBDBDFDNLH.x) && KHJMECKLPGG(IMBDBDFDNLH.y))
		{
			return KHJMECKLPGG(IMBDBDFDNLH.z);
		}
		return false;
	}

	private int GOFBOGPKCNP(int CBAIANIPBFD)
	{
		int num = IBKGEDMOEMO();
		int num2 = MMHIKFPPMGA();
		int jKHEIMMJJIC = Mathf.Clamp(CBAIANIPBFD, num, num2);
		return Mathf.Min(DFOKFILIHHJ(0, jKHEIMMJJIC, num), num2);
	}

	private void MGIDDDMAKHK()
	{
		DMJBKNHPLIF();
		NGNGJNIOECE();
	}

	private bool DEPIELNCIPN(float NPCCFMGCDCI)
	{
		int num = 0;
		int num2 = CPFMEIHMEHA();
		if (num2 <= 0 || FHAKIMNDEOI == null)
		{
			return false;
		}
		while (NCFGONDLFGD > 0)
		{
			int oMBCOPDGIDF = OMBCOPDGIDF;
			if (oMBCOPDGIDF < 0 || oMBCOPDGIDF >= num2 || FHAKIMNDEOI[oMBCOPDGIDF].HENEBMOODHF + duration > NPCCFMGCDCI)
			{
				break;
			}
			LGEHNEPHIIL(1);
			GILLAKEDDNM(1);
			NCFGONDLFGD--;
			num++;
		}
		if (num <= 0)
		{
			return false;
		}
		if (NCFGONDLFGD > 0)
		{
			MPIEHGKHLDL = DJOCHLBDPMM(OMBCOPDGIDF, NCFGONDLFGD);
		}
		else
		{
			BBGNGKBLMLB = false;
		}
		CDMPOCFELFP = true;
		LCDCOOLANPI();
		BNCNBPAIGPA = true;
		return true;
	}

	private void HOGNGOEEACM()
	{
		if (FHAKIMNDEOI != null)
		{
			for (int i = 0; i < FHAKIMNDEOI.Length; i++)
			{
				FHAKIMNDEOI[i].HLKAHLLCDJF = 0;
			}
		}
		if (OHIICNHABLL != null)
		{
			for (int j = 0; j < OHIICNHABLL.Length; j++)
			{
				OHIICNHABLL[j].ELODNJKNOPP = -1;
				OHIICNHABLL[j].EFOGFHDOPCH = -1;
				OHIICNHABLL[j].LOILLEENKPO = false;
				OHIICNHABLL[j].AMNPAHLBDFN = 0;
			}
		}
		POIIONNCCHJ();
		OBKOKLFGHIN = 0;
		HDGCKHAEOGB = 0;
		AHBFMFMJDMF = 0;
		DIECMJMCPMJ = 0;
		OHHHLCLAGAG = 0;
		JEJEABBMCOK();
		NCFGONDLFGD = 0;
		DMNKPKCPAIM = 0;
		LEIDKPDKDNO = 0;
		BBJNFOKNBGA = -1;
		KANJCONFMPH = -1;
		BKLLDCDBEFF = false;
		CDMPOCFELFP = true;
		BBGNGKBLMLB = false;
	}

	private void EFMILLHHBBK(int JFDBEBMJNEE, Vector3 OPADFCOKLIM)
	{
		NNFEGIFEHCH[JFDBEBMJNEE] = OPADFCOKLIM;
	}

	private bool FMNBCMBAMAD()
	{
		if (!DHNLDMBMANG || !GCBEEGFALHN || GKLDKJEPMGD <= 0)
		{
			return false;
		}
		int num = ENGIMPONKGH(0);
		PIGJCNAGHKO pIGJCNAGHKO = LBLLBGABIHD[num];
		if ((IFKAPGBECMO.OPADFCOKLIM - pIGJCNAGHKO.OPADFCOKLIM).sqrMagnitude > 9.999999E-09f)
		{
			return true;
		}
		if (MFKLHIFCCJB(IFKAPGBECMO.LLKOLAIIBDB, pIGJCNAGHKO.LLKOLAIIBDB))
		{
			return true;
		}
		return (IFKAPGBECMO.NLEPJEHDPIN - pIGJCNAGHKO.NLEPJEHDPIN).sqrMagnitude > 9.999999E-09f;
	}

	private void LGEHNEPHIIL(int CCFNJIAIHMB)
	{
		int num = CPFMEIHMEHA();
		if (num > 0)
		{
			OMBCOPDGIDF = (OMBCOPDGIDF + CCFNJIAIHMB) % num;
			OBKOKLFGHIN += CCFNJIAIHMB;
		}
	}

	private void EOMEIKNCBIK(int CBAIANIPBFD)
	{
		FJJBPHDANNO = Mathf.Max(FJJBPHDANNO, CBAIANIPBFD);
	}

	private Vector3 CAFIKOIDFEG(int NODKAHHFOJF)
	{
		if (APLLJPLACLI(NODKAHHFOJF))
		{
			return IFKAPGBECMO.OPADFCOKLIM;
		}
		return LBLLBGABIHD[LGGENADBGGA(NODKAHHFOJF)].OPADFCOKLIM;
	}

	private float HHPKJHCCDDK(int NODKAHHFOJF)
	{
		if (APLLJPLACLI(NODKAHHFOJF))
		{
			return FHLCCPIIAHA;
		}
		return LBLLBGABIHD[LGGENADBGGA(NODKAHHFOJF)].AEHCMJNDDHA;
	}

	private void EBCEIPHGCBC(int CONEILLICCH, int CCFNJIAIHMB)
	{
		if (CCFNJIAIHMB > 0)
		{
			KLOICLHGIED = Mathf.Min(KLOICLHGIED, Mathf.Max(0, CONEILLICCH));
			EOPDHFJNNGO = Mathf.Max(EOPDHFJNNGO, CONEILLICCH + CCFNJIAIHMB);
		}
	}

	public void GCCHALIGPON(float PHLIBECGKMO, Vector3 OPADFCOKLIM, Quaternion LLKOLAIIBDB, Vector3 NLEPJEHDPIN, bool PKHLJHGIFAM = false, bool MBLLFHNFMFI = true)
	{
		MGIDDDMAKHK();
		IOLOCJEIMLL HOCIPHHIENE = new IOLOCJEIMLL(OPADFCOKLIM, LLKOLAIIBDB, NLEPJEHDPIN);
		if (KHJMECKLPGG(in HOCIPHHIENE))
		{
			if (PKHLJHGIFAM)
			{
				NOFGGMBHJHD(PHLIBECGKMO, HOCIPHHIENE, MBLLFHNFMFI);
			}
			else
			{
				ACPPHLEGJGN(PHLIBECGKMO, HOCIPHHIENE, AJFOPBEKJPA, AJFOPBEKJPA);
			}
		}
	}

	private void AFNJAKPDHPA(int POAAELKFHKN, int ELODNJKNOPP, int EFOGFHDOPCH, int MEOKNCLPIPD, int OGIMDNHHNHN)
	{
		int num = POAAELKFHKN * OGIMDNHHNHN;
		int num2 = ELODNJKNOPP * JHPFLJHDLCP;
		int num3 = EFOGFHDOPCH * JHPFLJHDLCP;
		for (int i = 0; i < MEOKNCLPIPD; i++)
		{
			ushort iMBDBDFDNLH = (ushort)(num2 + i);
			ushort iMBDBDFDNLH2 = (ushort)(num2 + (i + 1) % JHPFLJHDLCP);
			ushort iMBDBDFDNLH3 = (ushort)(num3 + i);
			ushort iMBDBDFDNLH4 = (ushort)(num3 + (i + 1) % JHPFLJHDLCP);
			AAIHLGLNEIB(num++, iMBDBDFDNLH);
			AAIHLGLNEIB(num++, iMBDBDFDNLH3);
			AAIHLGLNEIB(num++, iMBDBDFDNLH2);
			AAIHLGLNEIB(num++, iMBDBDFDNLH2);
			AAIHLGLNEIB(num++, iMBDBDFDNLH3);
			AAIHLGLNEIB(num++, iMBDBDFDNLH4);
		}
	}

	private void OnEnable()
	{
		KMJIHGABOMM = transform;
		if (PlayOnEnable)
		{
			PADJHECFOCO();
		}
	}

	private int LBKEANBNCPA()
	{
		return MAGBFABNBPB(NCFGONDLFGD);
	}

	private static int DFOKFILIHHJ(int JOCLPKEJGPM, int JKHEIMMJJIC, int AEHCINFDPCC)
	{
		if (JKHEIMMJJIC <= 0)
		{
			return KIHDNOOIMLG(0, AEHCINFDPCC, JOCLPKEJGPM);
		}
		int num;
		for (num = KIHDNOOIMLG(1, AEHCINFDPCC, JOCLPKEJGPM); num < JKHEIMMJJIC; num *= 2)
		{
			if (num > 1073741823)
			{
				return JKHEIMMJJIC;
			}
		}
		return num;
	}

	private void OnDisable()
	{
		PLCHPLJCKKK(AIKDMFPCFOL: false);
		if (releaseBuffersOnDisable)
		{
			DGLKEHJKDCB();
		}
		KNOKDOOFPDE();
	}

	private void HJEGINLNLMN()
	{
		if (pathPoints == null || pathPoints.Length < 2)
		{
			pathPoints = new Vector3[2]
			{
				new Vector3(0f, 0f, -0.5f),
				new Vector3(0f, 0f, 0.5f)
			};
		}
		if (pathPoints.Length > 32767)
		{
			Vector3[] destinationArray = new Vector3[32767];
			Array.Copy(pathPoints, destinationArray, 32767);
			pathPoints = destinationArray;
		}
		for (int i = 0; i < pathPoints.Length; i++)
		{
			if (!KHJMECKLPGG(pathPoints[i]))
			{
				pathPoints[i] = Vector3.zero;
			}
		}
	}

	private bool POOLELIHFHN(IOLOCJEIMLL HOCIPHHIENE)
	{
		bool num = !DHNLDMBMANG || !GCBEEGFALHN || (HOCIPHHIENE.OPADFCOKLIM - IFKAPGBECMO.OPADFCOKLIM).sqrMagnitude > 9.999999E-09f || MFKLHIFCCJB(HOCIPHHIENE.LLKOLAIIBDB, IFKAPGBECMO.LLKOLAIIBDB) || (HOCIPHHIENE.NLEPJEHDPIN - IFKAPGBECMO.NLEPJEHDPIN).sqrMagnitude > 9.999999E-09f;
		IFKAPGBECMO = HOCIPHHIENE;
		DHNLDMBMANG = true;
		GCBEEGFALHN = true;
		if (GKLDKJEPMGD > 0)
		{
			int num2 = ENGIMPONKGH(0);
			FHLCCPIIAHA = LBLLBGABIHD[num2].AEHCMJNDDHA + Vector3.Distance(LBLLBGABIHD[num2].OPADFCOKLIM, HOCIPHHIENE.OPADFCOKLIM);
			OFCNMILAKCO = LBLLBGABIHD[num2].HENEBMOODHF;
		}
		else
		{
			FHLCCPIIAHA = 0f;
			OFCNMILAKCO = MEKBCNDEDFP;
		}
		EFGIEHEEPKB(HOCIPHHIENE, PDEFPOKLEKK, 0);
		if (num)
		{
			BNCNBPAIGPA = true;
		}
		return num;
	}

	public void PHHPFBCIHPJ()
	{
		if (IOJPLPBMICN <= 0 && GKLDKJEPMGD <= 0 && !DHNLDMBMANG)
		{
			DMACFKMJGIE();
		}
	}

	private int FJLCAEMHBEE()
	{
		if (GKLDKJEPMGD <= 0)
		{
			return 0;
		}
		if (DHNLDMBMANG && GCBEEGFALHN)
		{
			return Mathf.Clamp(DFMBFIAJBKI - 3, 0, GKLDKJEPMGD);
		}
		return GKLDKJEPMGD;
	}

	private bool FGGKAGFMLBB(IOLOCJEIMLL IFKHGHIAGNM)
	{
		Vector3 vector = IFKHGHIAGNM.OPADFCOKLIM - IFPOBBFCPJI.OPADFCOKLIM;
		float magnitude = vector.magnitude;
		float num = MEKBCNDEDFP - JPJHODPPBEM;
		Vector3 vector2 = ((magnitude > 0.0001f) ? (vector / magnitude) : ANBDGDMODKN);
		float num2 = ((magnitude > 0.0001f && ANBDGDMODKN.sqrMagnitude > 0.0001f) ? Vector3.Angle(ANBDGDMODKN, vector2) : 0f);
		bool flag = magnitude >= minVertexDistance;
		bool flag2 = magnitude >= maxVertexDistance;
		bool flag3 = num2 >= minCornerAngle;
		if (!flag)
		{
			return false;
		}
		int num3 = 1;
		if (flag2)
		{
			num3 = Mathf.Max(num3, Mathf.CeilToInt(magnitude / Mathf.Max(maxVertexDistance, minVertexDistance)));
		}
		if (flag3)
		{
			num3 = Mathf.Max(num3, Mathf.CeilToInt(magnitude / Mathf.Max(minVertexDistance, 0.0001f)));
		}
		if (num > maxSampleInterval)
		{
			num3 = Mathf.Max(num3, Mathf.CeilToInt(num / Mathf.Max(maxSampleInterval, 0.0001f)));
		}
		num3 = Mathf.Clamp(num3, 1, Mathf.Max(1, maxSubdivisionsPerFrame));
		for (int i = 1; i <= num3; i++)
		{
			float num4 = (float)i / (float)num3;
			IOLOCJEIMLL hOCIPHHIENE = KADAJCLAECF(IFPOBBFCPJI, IFKHGHIAGNM, num4);
			float hENEBMOODHF = Mathf.Lerp(JPJHODPPBEM, MEKBCNDEDFP, num4);
			ALDBMAAHAGG(hOCIPHHIENE, hENEBMOODHF);
		}
		IFPOBBFCPJI = IFKHGHIAGNM;
		JPJHODPPBEM = MEKBCNDEDFP;
		ANBDGDMODKN = vector2;
		return true;
	}

	private int PKLPMLKFEBJ(int HGINFGGNBEO)
	{
		if (JHPFLJHDLCP <= 0 || HGINFGGNBEO <= 0)
		{
			return 0;
		}
		int max = DDHOKFBBLFI();
		return Mathf.Clamp(HGINFGGNBEO / JHPFLJHDLCP, 0, max);
	}

	public void FCHGPGONDMM(bool KGLHBNLBMMA)
	{
		HAMJCPFIONN = KGLHBNLBMMA;
		KNOKDOOFPDE();
	}

	internal static Bounds BFBCPHJOABG(Vector3 AHODKMPDNEP, Vector3 HIDMHKCBMGC, float ABMPKKAGGGH)
	{
		Bounds result = BFBCPHJOABG(AHODKMPDNEP, HIDMHKCBMGC);
		if (ABMPKKAGGGH <= 0f)
		{
			return result;
		}
		Vector3 size = result.size;
		size.x = Mathf.Max(size.x, ABMPKKAGGGH);
		size.y = Mathf.Max(size.y, ABMPKKAGGGH);
		size.z = Mathf.Max(size.z, ABMPKKAGGGH);
		result.size = size;
		return result;
	}

	private static bool MFKLHIFCCJB(Quaternion ACCGGGPIHAM, Quaternion FMDHHEJLPML)
	{
		return Math.Abs((double)ACCGGGPIHAM.x * (double)FMDHHEJLPML.x + (double)ACCGGGPIHAM.y * (double)FMDHHEJLPML.y + (double)ACCGGGPIHAM.z * (double)FMDHHEJLPML.z + (double)ACCGGGPIHAM.w * (double)FMDHHEJLPML.w) < CFKIBCBKMPA;
	}

	private int MICBEICOJDA(int KNHLCNEELGC)
	{
		if (KNHLCNEELGC <= 0)
		{
			return 0;
		}
		int num = 1;
		for (int i = 0; i < KNHLCNEELGC - 1; i++)
		{
			int num2 = LGGENADBGGA(i);
			num += Mathf.Max(1, LBLLBGABIHD[num2].EJCEGJFNNMH);
		}
		return num;
	}

	public void NIJCKENBIHJ()
	{
		MGIDDDMAKHK();
		PLCHPLJCKKK();
		KNOKDOOFPDE();
	}

	private int MAGBFABNBPB(int DCHNNOKHJJD)
	{
		int num = CPFMEIHMEHA();
		if (num <= 0)
		{
			return 0;
		}
		return (OMBCOPDGIDF + DCHNNOKHJJD) % num;
	}

	private void HPAJAGADMAE(int OGIMDNHHNHN, int AMNPAHLBDFN, ref bool LNJIBHAJNFB)
	{
		int num = NEACCAJCNFJ(OGIMDNHHNHN);
		for (int i = 0; i < num; i++)
		{
			DLGIMPKIIPA(i, OGIMDNHHNHN, AMNPAHLBDFN, ref LNJIBHAJNFB);
		}
	}

	private void PFEEEPJJKKL(int JFDBEBMJNEE, int CCFNJIAIHMB)
	{
		for (int i = 0; i < CCFNJIAIHMB; i++)
		{
			OAACDOFAPIP[JFDBEBMJNEE + i] = 0;
		}
	}

	private bool ECCHJOHAGBC()
	{
		if (DHNLDMBMANG)
		{
			return GCBEEGFALHN;
		}
		return false;
	}

	private void ALDBMAAHAGG(IOLOCJEIMLL HOCIPHHIENE, float HENEBMOODHF)
	{
		BOFGCIIOLJL(GKLDKJEPMGD + 1);
		if (OMONGOBJJFI > 0)
		{
			CFMFAKDHHIK();
			BODLLFPJCOM = (BODLLFPJCOM + 1 + OMONGOBJJFI) % OMONGOBJJFI;
			if (GKLDKJEPMGD < OMONGOBJJFI)
			{
				GKLDKJEPMGD++;
			}
			int num = ((GKLDKJEPMGD > 1) ? ENGIMPONKGH(1) : (-1));
			PIGJCNAGHKO pIGJCNAGHKO = new PIGJCNAGHKO
			{
				LOILLEENKPO = true,
				EJCEGJFNNMH = 0,
				HENEBMOODHF = HENEBMOODHF,
				OPADFCOKLIM = HOCIPHHIENE.OPADFCOKLIM,
				LLKOLAIIBDB = HOCIPHHIENE.LLKOLAIIBDB,
				NLEPJEHDPIN = HOCIPHHIENE.NLEPJEHDPIN,
				AEHCMJNDDHA = ((num >= 0) ? (LBLLBGABIHD[num].AEHCMJNDDHA + Vector3.Distance(LBLLBGABIHD[num].OPADFCOKLIM, HOCIPHHIENE.OPADFCOKLIM)) : 0f)
			};
			LBLLBGABIHD[BODLLFPJCOM] = pIGJCNAGHKO;
			EFGIEHEEPKB(HOCIPHHIENE, PNHOKGLFNOF, BODLLFPJCOM * JHPFLJHDLCP);
			DEJOEJJBFJA = true;
		}
	}

	private void KNOKDOOFPDE()
	{
		if ((bool)ONDBOGJOMBI)
		{
			bool flag = HAMJCPFIONN && IOJPLPBMICN > 0;
			if (ONDBOGJOMBI.activeSelf != flag)
			{
				ONDBOGJOMBI.SetActive(flag);
			}
		}
	}

	private int NKDCPMDNCGC()
	{
		return ICEGMGEBGHI(DDHOKFBBLFI());
	}

	private Vector3 POKPGOCIFLA(int JFDBEBMJNEE)
	{
		return NNFEGIFEHCH[JFDBEBMJNEE];
	}

	private void LDGCAJAICHH(int POAAELKFHKN, int OGIMDNHHNHN)
	{
		int jFDBEBMJNEE = POAAELKFHKN * OGIMDNHHNHN;
		PFEEEPJJKKL(jFDBEBMJNEE, OGIMDNHHNHN);
	}

	private void GHALDIAAKLI(int OGIMDNHHNHN, int AMNPAHLBDFN, ref bool LNJIBHAJNFB)
	{
		int num = NEACCAJCNFJ(OGIMDNHHNHN);
		if (DIECMJMCPMJ > 0 && num > 0)
		{
			int num2 = Mathf.Min(DIECMJMCPMJ, num);
			int num3 = (DJGNGOECBMB - num2 + num) % num;
			for (int i = 0; i < num2; i++)
			{
				DLGIMPKIIPA((num3 + i) % num, OGIMDNHHNHN, AMNPAHLBDFN, ref LNJIBHAJNFB);
			}
		}
	}

	private int LGGENADBGGA(int NODKAHHFOJF)
	{
		return HFACGGPBIBD(NODKAHHFOJF);
	}

	public void NKALIDNKAIK()
	{
		MGIDDDMAKHK();
		ACPPHLEGJGN(0f, AEJPCNFJFFG(), CEDPBGADGBE: false, GHPIGODMKPM: false);
	}

	public bool MNEKCHKEIJP(Material CGBJLDDKIGH)
	{
		if (material == CGBJLDDKIGH)
		{
			return false;
		}
		material = CGBJLDDKIGH;
		if ((bool)CCBEAOLAHEG)
		{
			JLCJICMNIFI();
		}
		return true;
	}

	private void JEJEABBMCOK()
	{
		KLOICLHGIED = int.MaxValue;
		EOPDHFJNNGO = -1;
	}

	private int HFACGGPBIBD(int CJNEODFGAGP)
	{
		if (OMONGOBJJFI <= 0)
		{
			return 0;
		}
		return ((BODLLFPJCOM - GKLDKJEPMGD + 1 + OMONGOBJJFI) % OMONGOBJJFI + CJNEODFGAGP + OMONGOBJJFI) % OMONGOBJJFI;
	}

	private int ODPLHHKGDNP()
	{
		int num = DDHOKFBBLFI();
		if (DFMBFIAJBKI <= 0 || num <= 0)
		{
			return 0;
		}
		return Mathf.Min(DFMBFIAJBKI, num);
	}

	private int EOOCGGJCFJF()
	{
		return Mathf.Min(EIIKHMKONGJ(DDHOKFBBLFI()), maxAnchorPoints);
	}

	private void AFBOHIFNMBB(int BMNKLIOFPGM, int MMJBDODLPGI)
	{
		if (BMNKLIOFPGM != NCFGONDLFGD || MMJBDODLPGI != DMNKPKCPAIM)
		{
			int cONEILLICCH = Mathf.Max(0, Mathf.Min(BMNKLIOFPGM, NCFGONDLFGD) - 1);
			int cCFNJIAIHMB = Mathf.Max(MMJBDODLPGI, DMNKPKCPAIM) + 2;
			EBCEIPHGCBC(cONEILLICCH, cCFNJIAIHMB);
			BBJNFOKNBGA = NCFGONDLFGD;
			KANJCONFMPH = DMNKPKCPAIM;
		}
	}

	private void HBICPDDOHHM(int AMNPAHLBDFN, ref bool LDJFNPIHGCB, ref bool OFJPAECNDKA, ref bool PFKKCBAOPIM)
	{
		if (!BKLLDCDBEFF)
		{
			return;
		}
		BKLLDCDBEFF = false;
		int b = CPFMEIHMEHA();
		int num = Mathf.Min(NCFGONDLFGD + DMNKPKCPAIM, b);
		for (int i = 0; i < num; i++)
		{
			int num2 = MAGBFABNBPB(i);
			if (FHAKIMNDEOI != null && num2 >= 0 && num2 < FHAKIMNDEOI.Length)
			{
				FHAKIMNDEOI[num2].HLKAHLLCDJF = AMNPAHLBDFN;
			}
		}
		LDJFNPIHGCB = num > 0;
		OFJPAECNDKA = num > 0;
		PFKKCBAOPIM |= num > 0 && (LLDGNNCPBAB || DDKPFBBNNLA);
	}

	private static Gradient MKILINGPIDD(Color DEMILDDLMBN)
	{
		Gradient gradient = new Gradient();
		gradient.SetKeys(new GradientColorKey[2]
		{
			new GradientColorKey(DEMILDDLMBN, 0f),
			new GradientColorKey(DEMILDDLMBN, 1f)
		}, new GradientAlphaKey[2]
		{
			new GradientAlphaKey(DEMILDDLMBN.a, 0f),
			new GradientAlphaKey(DEMILDDLMBN.a, 1f)
		});
		return gradient;
	}

	internal static void JHOFOHLOGAM(Vector3 PLBJLNMMDCI, ref Vector3 AHODKMPDNEP, ref Vector3 HIDMHKCBMGC)
	{
		AHODKMPDNEP = Vector3.Min(AHODKMPDNEP, PLBJLNMMDCI);
		HIDMHKCBMGC = Vector3.Max(HIDMHKCBMGC, PLBJLNMMDCI);
	}

	private float KFMNJDMPGPP()
	{
		if (ECCHJOHAGBC())
		{
			return FHLCCPIIAHA;
		}
		if (GKLDKJEPMGD > 0)
		{
			return LBLLBGABIHD[ENGIMPONKGH(0)].AEHCMJNDDHA;
		}
		return 0f;
	}

	private void HPLLBKMPDBA()
	{
		LBLLBGABIHD = null;
		PNHOKGLFNOF = null;
		PDEFPOKLEKK = null;
		OMONGOBJJFI = 0;
		BODLLFPJCOM = -1;
		GKLDKJEPMGD = 0;
		JHPFLJHDLCP = 0;
		DFMBFIAJBKI = 0;
		KGKDAAEPEIO = 0;
		NCFGONDLFGD = 0;
		DMNKPKCPAIM = 0;
		LEIDKPDKDNO = 0;
		BBJNFOKNBGA = -1;
		KANJCONFMPH = -1;
		IOJPLPBMICN = 0;
		IFDGGFAJCHH = 0;
		DEJOEJJBFJA = false;
		DHNLDMBMANG = false;
		GCBEEGFALHN = false;
		LJJAOIOBHKD = 0f;
		FJJBPHDANNO = 0;
		FHAKIMNDEOI = null;
		OHIICNHABLL = null;
		OMBCOPDGIDF = 0;
		DJGNGOECBMB = 0;
		OBKOKLFGHIN = 0;
		HDGCKHAEOGB = 0;
		AHBFMFMJDMF = 0;
		DIECMJMCPMJ = 0;
		OHHHLCLAGAG = 0;
		JEJEABBMCOK();
		CDMPOCFELFP = true;
		BNCNBPAIGPA = true;
		DIFNBOKFDOP();
	}

	private void AAIHLGLNEIB(int JFDBEBMJNEE, ushort IMBDBDFDNLH)
	{
		OAACDOFAPIP[JFDBEBMJNEE] = IMBDBDFDNLH;
	}

	private int ENGIMPONKGH(int CJNEODFGAGP)
	{
		if (OMONGOBJJFI <= 0)
		{
			return 0;
		}
		return (BODLLFPJCOM - CJNEODFGAGP + OMONGOBJJFI) % OMONGOBJJFI;
	}

	private void CDHCNLNNHFA(int OKAAJMBIOJH)
	{
		int num = MPEFINICMDC(OKAAJMBIOJH);
		if (FHAKIMNDEOI == null)
		{
			CMGILEMIMGL(num);
		}
		else if (FHAKIMNDEOI.Length < num)
		{
			FBDIAGPAINN(num);
		}
	}

	private void PLCHPLJCKKK(bool AIKDMFPCFOL)
	{
		GOJKENLLHFK();
		HOJNDOBKKGL(AIKDMFPCFOL);
	}

	private void HOJNDOBKKGL()
	{
		HOJNDOBKKGL(AIKDMFPCFOL: false);
	}

	private void EFGIEHEEPKB(IOLOCJEIMLL HOCIPHHIENE, Vector3[] PIDKCNDGKEF, int APMPBEBCKHI)
	{
		Matrix4x4 matrix4x = Matrix4x4.TRS(HOCIPHHIENE.OPADFCOKLIM, HOCIPHHIENE.LLKOLAIIBDB, HOCIPHHIENE.NLEPJEHDPIN);
		for (int i = 0; i < JHPFLJHDLCP; i++)
		{
			PIDKCNDGKEF[APMPBEBCKHI + i] = matrix4x.MultiplyPoint3x4(pathPoints[i]);
		}
	}

	private static float KFJNJCBMKDB(float IMBDBDFDNLH, float HHENFOPAKGD, float AHODKMPDNEP, float HIDMHKCBMGC)
	{
		if (float.IsNaN(IMBDBDFDNLH) || float.IsInfinity(IMBDBDFDNLH))
		{
			IMBDBDFDNLH = HHENFOPAKGD;
		}
		return Mathf.Clamp(IMBDBDFDNLH, AHODKMPDNEP, HIDMHKCBMGC);
	}

	private void CAIKCCKGMDN(bool KOIOGLNOFPH)
	{
		if (KOIOGLNOFPH || BNCNBPAIGPA)
		{
			NJPPBCJBHCG();
		}
	}

	private void OHDPAKPCJMO(int AMNPAHLBDFN, float MEJPBHFIHDH, float DNKJGPCBHMH, float OFFGNCMMGKF, int AOBBNDPLOCO, float HDLNEPOFJOE, float CNNDFABFEPD, CFHLOGLFHNM LAILNGJOMOE, ref bool LDJFNPIHGCB, ref bool OFJPAECNDKA, ref bool PFKKCBAOPIM)
	{
		int bBJNFOKNBGA = BBJNFOKNBGA;
		int kANJCONFMPH = KANJCONFMPH;
		DMNKPKCPAIM = 0;
		if (DFMBFIAJBKI < 2)
		{
			AFBOHIFNMBB(bBJNFOKNBGA, kANJCONFMPH);
			return;
		}
		int num = DDHOKFBBLFI();
		int num2 = ((LEIDKPDKDNO > 0) ? (LEIDKPDKDNO - 1) : 0);
		int nCFGONDLFGD = NCFGONDLFGD;
		Vector3 BKLIGMCBHMI;
		Vector3 OGAHIAKJDGD;
		if (LEIDKPDKDNO <= 0)
		{
			int lIIAEDJDEMG = MAGBFABNBPB(nCFGONDLFGD++);
			NEFFPIODMCF(lIIAEDJDEMG, 0, EMMDEDAMKJM: true, JOCBEAHNKPI: true, LLDGNNCPBAB || DDKPFBBNNLA, MEJPBHFIHDH, DNKJGPCBHMH, OFFGNCMMGKF, AOBBNDPLOCO, HDLNEPOFJOE, CNNDFABFEPD, LAILNGJOMOE, out BKLIGMCBHMI, out OGAHIAKJDGD);
			PNGMHDGDODM(lIIAEDJDEMG, AMNPAHLBDFN, ref LDJFNPIHGCB, ref OFJPAECNDKA, ref PFKKCBAOPIM, CBMEEKPEEOB: true, NJAKEJJCGPL: true, LLDGNNCPBAB || DDKPFBBNNLA);
			DMNKPKCPAIM++;
		}
		for (int i = num2; i < DFMBFIAJBKI - 1; i++)
		{
			if (NCFGONDLFGD + DMNKPKCPAIM >= num)
			{
				break;
			}
			int lIIAEDJDEMG2 = MAGBFABNBPB(NCFGONDLFGD + DMNKPKCPAIM);
			NEFFPIODMCF(lIIAEDJDEMG2, i + 1, EMMDEDAMKJM: true, JOCBEAHNKPI: true, LLDGNNCPBAB || DDKPFBBNNLA, MEJPBHFIHDH, DNKJGPCBHMH, OFFGNCMMGKF, AOBBNDPLOCO, HDLNEPOFJOE, CNNDFABFEPD, LAILNGJOMOE, out BKLIGMCBHMI, out OGAHIAKJDGD);
			PNGMHDGDODM(lIIAEDJDEMG2, AMNPAHLBDFN, ref LDJFNPIHGCB, ref OFJPAECNDKA, ref PFKKCBAOPIM, CBMEEKPEEOB: true, NJAKEJJCGPL: true, LLDGNNCPBAB || DDKPFBBNNLA);
			DMNKPKCPAIM++;
		}
		if (DMNKPKCPAIM > 0)
		{
			NMOPNIMOCPK = DJOCHLBDPMM(MAGBFABNBPB(NCFGONDLFGD), DMNKPKCPAIM);
		}
		AFBOHIFNMBB(bBJNFOKNBGA, kANJCONFMPH);
	}

	private int NDBHAEDLGEM(int HGINFGGNBEO)
	{
		return GLMKLCAHAPO(PKLPMLKFEBJ(HGINFGGNBEO));
	}

	private void PNGMHDGDODM(int LIIAEDJDEMG, int OGPGCFCPLDI, ref bool LDJFNPIHGCB, ref bool OFJPAECNDKA, ref bool PFKKCBAOPIM, bool CBMEEKPEEOB, bool NJAKEJJCGPL, bool IJKBJIFMIOA)
	{
		if (FHAKIMNDEOI != null && LIIAEDJDEMG >= 0 && LIIAEDJDEMG < FHAKIMNDEOI.Length && (CBMEEKPEEOB | NJAKEJJCGPL | IJKBJIFMIOA))
		{
			FHAKIMNDEOI[LIIAEDJDEMG].HLKAHLLCDJF = OGPGCFCPLDI;
		}
		LDJFNPIHGCB |= CBMEEKPEEOB;
		OFJPAECNDKA |= NJAKEJJCGPL;
		PFKKCBAOPIM |= IJKBJIFMIOA;
	}

	private void LCDCOOLANPI()
	{
	}

	private void OBECHHFNFDP(int AMNPAHLBDFN, float MEJPBHFIHDH, float DNKJGPCBHMH, float OFFGNCMMGKF, int AOBBNDPLOCO, float HDLNEPOFJOE, float CNNDFABFEPD, CFHLOGLFHNM LAILNGJOMOE, ref bool LDJFNPIHGCB, ref bool OFJPAECNDKA, ref bool PFKKCBAOPIM)
	{
		int num = FJLCAEMHBEE();
		HNAKBFAEEJF(num);
		if (num <= 0)
		{
			return;
		}
		if (LEIDKPDKDNO <= 0 && NCFGONDLFGD > 0)
		{
			LEIDKPDKDNO = 1;
		}
		Vector3 BKLIGMCBHMI;
		Vector3 OGAHIAKJDGD;
		if (LEIDKPDKDNO <= 0)
		{
			if (NCFGONDLFGD >= CPFMEIHMEHA())
			{
				return;
			}
			int lIIAEDJDEMG = LBKEANBNCPA();
			NEFFPIODMCF(lIIAEDJDEMG, 0, EMMDEDAMKJM: true, JOCBEAHNKPI: true, LLDGNNCPBAB || DDKPFBBNNLA, MEJPBHFIHDH, DNKJGPCBHMH, OFFGNCMMGKF, AOBBNDPLOCO, HDLNEPOFJOE, CNNDFABFEPD, LAILNGJOMOE, out BKLIGMCBHMI, out OGAHIAKJDGD);
			PNGMHDGDODM(lIIAEDJDEMG, AMNPAHLBDFN, ref LDJFNPIHGCB, ref OFJPAECNDKA, ref PFKKCBAOPIM, CBMEEKPEEOB: true, NJAKEJJCGPL: true, LLDGNNCPBAB || DDKPFBBNNLA);
			EBCEIPHGCBC(NCFGONDLFGD - 1, 1);
			NCFGONDLFGD++;
			LEIDKPDKDNO = 1;
			EBIJGEKLBGJ(ref MPIEHGKHLDL, ref BBGNGKBLMLB, BFBCPHJOABG(BKLIGMCBHMI, OGAHIAKJDGD));
			int num2 = LGGENADBGGA(0);
			PIGJCNAGHKO pIGJCNAGHKO = LBLLBGABIHD[num2];
			pIGJCNAGHKO.EJCEGJFNNMH = Mathf.Max(1, pIGJCNAGHKO.EJCEGJFNNMH);
			LBLLBGABIHD[num2] = pIGJCNAGHKO;
		}
		while (LEIDKPDKDNO < num)
		{
			int num3 = CPFMEIHMEHA();
			if (num3 > 0 && NCFGONDLFGD < num3)
			{
				int nODKAHHFOJF = LEIDKPDKDNO - 1;
				int num4 = LGGENADBGGA(nODKAHHFOJF);
				PIGJCNAGHKO pIGJCNAGHKO2 = LBLLBGABIHD[num4];
				pIGJCNAGHKO2.EJCEGJFNNMH = 1;
				LBLLBGABIHD[num4] = pIGJCNAGHKO2;
				int lEIDKPDKDNO = LEIDKPDKDNO;
				int lIIAEDJDEMG2 = LBKEANBNCPA();
				NEFFPIODMCF(lIIAEDJDEMG2, lEIDKPDKDNO, EMMDEDAMKJM: true, JOCBEAHNKPI: true, LLDGNNCPBAB || DDKPFBBNNLA, MEJPBHFIHDH, DNKJGPCBHMH, OFFGNCMMGKF, AOBBNDPLOCO, HDLNEPOFJOE, CNNDFABFEPD, LAILNGJOMOE, out BKLIGMCBHMI, out OGAHIAKJDGD);
				PNGMHDGDODM(lIIAEDJDEMG2, AMNPAHLBDFN, ref LDJFNPIHGCB, ref OFJPAECNDKA, ref PFKKCBAOPIM, CBMEEKPEEOB: true, NJAKEJJCGPL: true, LLDGNNCPBAB || DDKPFBBNNLA);
				EBCEIPHGCBC(NCFGONDLFGD - 1, 1);
				NCFGONDLFGD++;
				LEIDKPDKDNO++;
				EBIJGEKLBGJ(ref MPIEHGKHLDL, ref BBGNGKBLMLB, BFBCPHJOABG(BKLIGMCBHMI, OGAHIAKJDGD));
				int num5 = LGGENADBGGA(lEIDKPDKDNO);
				PIGJCNAGHKO pIGJCNAGHKO3 = LBLLBGABIHD[num5];
				pIGJCNAGHKO3.EJCEGJFNNMH = Mathf.Max(1, pIGJCNAGHKO3.EJCEGJFNNMH);
				LBLLBGABIHD[num5] = pIGJCNAGHKO3;
				continue;
			}
			break;
		}
	}

	public void BNNFECIHIHC(float PHLIBECGKMO)
	{
		if (Application.isPlaying && enabled && gameObject.activeInHierarchy && (AJFOPBEKJPA || GKLDKJEPMGD > 0 || DHNLDMBMANG || KGKDAAEPEIO > 0))
		{
			MGIDDDMAKHK();
			if (!AJFOPBEKJPA)
			{
				MEKBCNDEDFP += Mathf.Max(0f, PHLIBECGKMO);
				HNFCAAABHGD(MEKBCNDEDFP);
				NJPPBCJBHCG();
				KNOKDOOFPDE();
			}
			else
			{
				ACPPHLEGJGN(PHLIBECGKMO, AEJPCNFJFFG(), AJFOPBEKJPA, AJFOPBEKJPA);
			}
		}
	}

	private void FGCFPPJIBDJ(int LIIAEDJDEMG, int KNLILJCJMMG, float AKGODOJMCOL, bool EMMDEDAMKJM, bool JOCBEAHNKPI, bool NEECIKLACBJ, float MEJPBHFIHDH, float DNKJGPCBHMH, float OFFGNCMMGKF, int AOBBNDPLOCO, float HDLNEPOFJOE, float CNNDFABFEPD, CFHLOGLFHNM LAILNGJOMOE, out Vector3 BKLIGMCBHMI, out Vector3 OGAHIAKJDGD)
	{
		int num = LIIAEDJDEMG * JHPFLJHDLCP;
		float aEHCMJNDDHA = FHAKIMNDEOI[LIIAEDJDEMG].AEHCMJNDDHA;
		float cCKPAPGIHFI = KIAFPAADIAM(FHAKIMNDEOI[LIIAEDJDEMG].HENEBMOODHF);
		float jKHCGLOIDEM = (aEHCMJNDDHA - MEJPBHFIHDH) / DNKJGPCBHMH;
		Color32 dEMILDDLMBN = (NEECIKLACBJ ? CCMPEGLMFMM(cCKPAPGIHFI, jKHCGLOIDEM) : default(Color32));
		Vector3 vector = Vector3.zero;
		Vector3 AHODKMPDNEP = Vector3.zero;
		Vector3 HIDMHKCBMGC = Vector3.zero;
		if (EMMDEDAMKJM)
		{
			int nODKAHHFOJF = ((KNLILJCJMMG > 0) ? (KNLILJCJMMG - 1) : KNLILJCJMMG);
			int nODKAHHFOJF2 = Mathf.Min(KNLILJCJMMG + 1, DFMBFIAJBKI - 1);
			int nODKAHHFOJF3 = Mathf.Min(KNLILJCJMMG + 2, DFMBFIAJBKI - 1);
			bool flag = AKGODOJMCOL >= 0f;
			bool flag2 = APLLJPLACLI(KNLILJCJMMG);
			int num2 = ((!flag2) ? (LGGENADBGGA(KNLILJCJMMG) * JHPFLJHDLCP) : 0);
			if (flag)
			{
				bool flag3 = APLLJPLACLI(nODKAHHFOJF);
				bool flag4 = APLLJPLACLI(nODKAHHFOJF2);
				bool flag5 = APLLJPLACLI(nODKAHHFOJF3);
				int num3 = ((!flag3) ? (LGGENADBGGA(nODKAHHFOJF) * JHPFLJHDLCP) : 0);
				int num4 = ((!flag4) ? (LGGENADBGGA(nODKAHHFOJF2) * JHPFLJHDLCP) : 0);
				int num5 = ((!flag5) ? (LGGENADBGGA(nODKAHHFOJF3) * JHPFLJHDLCP) : 0);
				for (int i = 0; i < JHPFLJHDLCP; i++)
				{
					Vector3 iDFFHLDMBCL = (flag3 ? PDEFPOKLEKK[i] : PNHOKGLFNOF[num3 + i]);
					Vector3 dHJCDCCAMOA = (flag2 ? PDEFPOKLEKK[i] : PNHOKGLFNOF[num2 + i]);
					Vector3 mMDAOCFNNBE = (flag4 ? PDEFPOKLEKK[i] : PNHOKGLFNOF[num4 + i]);
					Vector3 gLNHIDAOGFN = (flag5 ? PDEFPOKLEKK[i] : PNHOKGLFNOF[num5 + i]);
					Vector3 vector2 = OKIEPLENENN(iDFFHLDMBCL, dHJCDCCAMOA, mMDAOCFNNBE, gLNHIDAOGFN, AKGODOJMCOL);
					int jFDBEBMJNEE = num + i;
					EFMILLHHBBK(jFDBEBMJNEE, vector2);
					vector += vector2;
					if (i == 0)
					{
						AHODKMPDNEP = vector2;
						HIDMHKCBMGC = vector2;
					}
					else
					{
						JHOFOHLOGAM(vector2, ref AHODKMPDNEP, ref HIDMHKCBMGC);
					}
				}
			}
			else if (flag2)
			{
				for (int j = 0; j < JHPFLJHDLCP; j++)
				{
					Vector3 vector3 = PDEFPOKLEKK[j];
					int jFDBEBMJNEE2 = num + j;
					EFMILLHHBBK(jFDBEBMJNEE2, vector3);
					vector += vector3;
					if (j == 0)
					{
						AHODKMPDNEP = vector3;
						HIDMHKCBMGC = vector3;
					}
					else
					{
						JHOFOHLOGAM(vector3, ref AHODKMPDNEP, ref HIDMHKCBMGC);
					}
				}
			}
			else
			{
				for (int k = 0; k < JHPFLJHDLCP; k++)
				{
					Vector3 vector4 = PNHOKGLFNOF[num2 + k];
					int jFDBEBMJNEE3 = num + k;
					EFMILLHHBBK(jFDBEBMJNEE3, vector4);
					vector += vector4;
					if (k == 0)
					{
						AHODKMPDNEP = vector4;
						HIDMHKCBMGC = vector4;
					}
					else
					{
						JHOFOHLOGAM(vector4, ref AHODKMPDNEP, ref HIDMHKCBMGC);
					}
				}
			}
			FHAKIMNDEOI[LIIAEDJDEMG].HLHOGCEHCMD = vector;
			BKLIGMCBHMI = AHODKMPDNEP;
			OGAHIAKJDGD = HIDMHKCBMGC;
		}
		else
		{
			BKLIGMCBHMI = Vector3.zero;
			OGAHIAKJDGD = Vector3.zero;
		}
		if (JOCBEAHNKPI && !EMMDEDAMKJM && LAILNGJOMOE == CFHLOGLFHNM.Static)
		{
			vector = FHAKIMNDEOI[LIIAEDJDEMG].HLHOGCEHCMD;
		}
		if (JOCBEAHNKPI)
		{
			vector *= CNNDFABFEPD;
			float y = AONOGGLBNGE(LAILNGJOMOE, FHAKIMNDEOI[LIIAEDJDEMG].NEHFBAAFJCP, aEHCMJNDDHA, MEJPBHFIHDH, DNKJGPCBHMH, OFFGNCMMGKF, AOBBNDPLOCO, HDLNEPOFJOE, vector, FHAKIMNDEOI[LIIAEDJDEMG].ILACPGFJCKP, FHAKIMNDEOI[LIIAEDJDEMG].GDFMJNMAEDM);
			for (int l = 0; l < JHPFLJHDLCP; l++)
			{
				IBOAILHKKMA(num + l, new Vector2((float)l * LJJAOIOBHKD, y));
			}
		}
		if (NEECIKLACBJ)
		{
			for (int m = 0; m < JHPFLJHDLCP; m++)
			{
				KCGDGLOFDEE(num + m, dEMILDDLMBN);
			}
		}
	}

	private int DDHOKFBBLFI()
	{
		return PBPOFGOLNDJ(JHPFLJHDLCP);
	}

	private int OMHGGKJJFMP()
	{
		int b = Mathf.Max(2, IBKGEDMOEMO() / Mathf.Max(1, JHPFLJHDLCP));
		return Mathf.Min(Mathf.Max(8, b), EOOCGGJCFJF());
	}

	private void ACPPHLEGJGN(float PHLIBECGKMO, IOLOCJEIMLL IFKHGHIAGNM, bool CEDPBGADGBE, bool GHPIGODMKPM)
	{
		if (JHPFLJHDLCP < 2)
		{
			HOJNDOBKKGL();
			KNOKDOOFPDE();
			return;
		}
		MEKBCNDEDFP += Mathf.Max(0f, PHLIBECGKMO);
		if (CEDPBGADGBE && (!DEJOEJJBFJA || GKLDKJEPMGD == 0))
		{
			ALDBMAAHAGG(IFKHGHIAGNM, MEKBCNDEDFP);
			IFPOBBFCPJI = IFKHGHIAGNM;
			JPJHODPPBEM = MEKBCNDEDFP;
			ANBDGDMODKN = BOJMJGEAMHN(IFKHGHIAGNM.LLKOLAIIBDB);
			BNCNBPAIGPA = true;
		}
		else if (CEDPBGADGBE && FGGKAGFMLBB(IFKHGHIAGNM))
		{
			BNCNBPAIGPA = true;
		}
		bool flag = HNFCAAABHGD(MEKBCNDEDFP);
		bool flag2 = false;
		if (GHPIGODMKPM)
		{
			flag2 = POOLELIHFHN(IFKHGHIAGNM);
		}
		bool flag3 = colorOverLifetimeEnabled && (GKLDKJEPMGD > 0 || DHNLDMBMANG);
		CAIKCCKGMDN(flag | flag2 | flag3);
		KNOKDOOFPDE();
	}

	private static int KIHDNOOIMLG(int ACCGGGPIHAM, int FMDHHEJLPML, int EPCMFJADIGC)
	{
		return Mathf.Max(ACCGGGPIHAM, Mathf.Max(FMDHHEJLPML, EPCMFJADIGC));
	}

	private bool APLLJPLACLI(int NODKAHHFOJF)
	{
		if (NODKAHHFOJF == GKLDKJEPMGD)
		{
			return ECCHJOHAGBC();
		}
		return false;
	}

	private static bool KHJMECKLPGG(in IOLOCJEIMLL HOCIPHHIENE)
	{
		if (KHJMECKLPGG(HOCIPHHIENE.OPADFCOKLIM) && KHJMECKLPGG(HOCIPHHIENE.LLKOLAIIBDB))
		{
			return KHJMECKLPGG(HOCIPHHIENE.NLEPJEHDPIN);
		}
		return false;
	}

	public void OFCHJEBIIKP()
	{
		MGIDDDMAKHK();
		if (AJFOPBEKJPA && FMNBCMBAMAD())
		{
			IOLOCJEIMLL iFKAPGBECMO = IFKAPGBECMO;
			ALDBMAAHAGG(iFKAPGBECMO, MEKBCNDEDFP);
			IFPOBBFCPJI = iFKAPGBECMO;
			JPJHODPPBEM = MEKBCNDEDFP;
			ANBDGDMODKN = BOJMJGEAMHN(iFKAPGBECMO.LLKOLAIIBDB);
		}
		AJFOPBEKJPA = false;
		GCBEEGFALHN = false;
		NJPPBCJBHCG();
		KNOKDOOFPDE();
	}

	private void CMGILEMIMGL(int KPIJGLEMDJB)
	{
		int b = DDHOKFBBLFI();
		KPIJGLEMDJB = Mathf.Clamp(KPIJGLEMDJB, 2, Mathf.Max(2, b));
		FHAKIMNDEOI = new DJCLGBPAEGE[KPIJGLEMDJB];
		OHIICNHABLL = new MMFEAADPJPO[KPIJGLEMDJB];
		OMBCOPDGIDF = 0;
		DJGNGOECBMB = 0;
		HDGCKHAEOGB = 0;
		AHBFMFMJDMF = 0;
		CDMPOCFELFP = true;
		for (int i = 0; i < KPIJGLEMDJB; i++)
		{
			OHIICNHABLL[i].ELODNJKNOPP = -1;
			OHIICNHABLL[i].EFOGFHDOPCH = -1;
		}
	}

	private void NEFFPIODMCF(int LIIAEDJDEMG, int NODKAHHFOJF, bool EMMDEDAMKJM, bool JOCBEAHNKPI, bool NEECIKLACBJ, float MEJPBHFIHDH, float DNKJGPCBHMH, float OFFGNCMMGKF, int AOBBNDPLOCO, float HDLNEPOFJOE, float CNNDFABFEPD, CFHLOGLFHNM LAILNGJOMOE, out Vector3 BKLIGMCBHMI, out Vector3 OGAHIAKJDGD)
	{
		float aEHCMJNDDHA = HHPKJHCCDDK(NODKAHHFOJF);
		float hENEBMOODHF = AILEIJEACEF(NODKAHHFOJF);
		int num = Mathf.Clamp(NODKAHHFOJF, 0, Mathf.Max(0, AOBBNDPLOCO - 1));
		float iLACPGFJCKP = HHPKJHCCDDK(num);
		float gDFMJNMAEDM = HHPKJHCCDDK(Mathf.Min(num + 1, DFMBFIAJBKI - 1));
		KMEGAFIPFKC(LIIAEDJDEMG, aEHCMJNDDHA, hENEBMOODHF, num, iLACPGFJCKP, gDFMJNMAEDM);
		BKLIGMCBHMI = Vector3.zero;
		OGAHIAKJDGD = Vector3.zero;
		FGCFPPJIBDJ(LIIAEDJDEMG, NODKAHHFOJF, -1f, EMMDEDAMKJM, JOCBEAHNKPI, NEECIKLACBJ, MEJPBHFIHDH, DNKJGPCBHMH, OFFGNCMMGKF, AOBBNDPLOCO, HDLNEPOFJOE, CNNDFABFEPD, LAILNGJOMOE, out BKLIGMCBHMI, out OGAHIAKJDGD);
	}

	private bool DCFDCNPPPPB()
	{
		if (IOJPLPBMICN <= 0 && GKLDKJEPMGD <= 0)
		{
			return !DHNLDMBMANG;
		}
		return false;
	}

	private Bounds DJOCHLBDPMM(int OCIIPCELNMO, int BGBIKKOLCAH)
	{
		int num = CPFMEIHMEHA();
		if (BGBIKKOLCAH <= 0 || JHPFLJHDLCP <= 0 || num <= 0 || NNFEGIFEHCH == null)
		{
			return new Bounds(Vector3.zero, Vector3.zero);
		}
		int num2 = (OCIIPCELNMO % num + num) % num;
		Vector3 vector2;
		Vector3 vector = (vector2 = POKPGOCIFLA(num2 * JHPFLJHDLCP));
		for (int i = 0; i < BGBIKKOLCAH; i++)
		{
			int num3 = (num2 + i) % num * JHPFLJHDLCP;
			for (int j = ((i == 0) ? 1 : 0); j < JHPFLJHDLCP; j++)
			{
				Vector3 rhs = POKPGOCIFLA(num3 + j);
				vector2 = Vector3.Min(vector2, rhs);
				vector = Vector3.Max(vector, rhs);
			}
		}
		return BFBCPHJOABG(vector2, vector);
	}

	private void HOJNDOBKKGL(bool AIKDMFPCFOL)
	{
		IOJPLPBMICN = 0;
		IFDGGFAJCHH = 0;
		KGKDAAEPEIO = 0;
		BNCNBPAIGPA = false;
		DIFNBOKFDOP();
		BBGNGKBLMLB = false;
		if (AIKDMFPCFOL && (bool)CEMFPDKCEDH)
		{
			CEMFPDKCEDH.Clear(keepVertexLayout: false);
			LPCAGAMIAHI();
		}
		KNOKDOOFPDE();
	}

	private void DIFNBOKFDOP()
	{
		FJABBDNAMHP = -1;
		FCPOJPJEJOG = -1;
		CDMPOCFELFP = true;
		BBJNFOKNBGA = -1;
		KANJCONFMPH = -1;
	}

	private bool IHAJMFCKAJI(int MEOKNCLPIPD)
	{
		int num = MEOKNCLPIPD * 6;
		int num2 = NEACCAJCNFJ(num);
		if (num <= 0 || num2 <= 0)
		{
			IFDGGFAJCHH = 0;
			return false;
		}
		bool num3 = CDMPOCFELFP || NGLLJHDMPDD != FCPOJPJEJOG;
		int aMNPAHLBDFN = HPOCGHBLMMB(ref AHBFMFMJDMF, null);
		bool LNJIBHAJNFB = false;
		int num4 = Mathf.Min(Mathf.Max(0, KGKDAAEPEIO - 1), num2);
		IFDGGFAJCHH = num4 * num;
		PAGOBOPLJPP(num4, num2, num);
		if (num3)
		{
			HPAJAGADMAE(num, aMNPAHLBDFN, ref LNJIBHAJNFB);
			GPIPMMFEDDH(0, num4, MEOKNCLPIPD, num, aMNPAHLBDFN, ref LNJIBHAJNFB);
		}
		else
		{
			GHALDIAAKLI(num, aMNPAHLBDFN, ref LNJIBHAJNFB);
			if (OHHHLCLAGAG > num4)
			{
				int pMOJNBLPLPB = num4;
				int mLHMKJBOMJJ = OHHHLCLAGAG - num4;
				CNJKPMNIIJF(pMOJNBLPLPB, mLHMKJBOMJJ, num, aMNPAHLBDFN, ref LNJIBHAJNFB);
			}
			if (EOPDHFJNNGO > KLOICLHGIED)
			{
				int num5 = Mathf.Clamp(KLOICLHGIED, 0, num4);
				int num6 = Mathf.Clamp(EOPDHFJNNGO, num5, num4);
				GPIPMMFEDDH(num5, num6 - num5, MEOKNCLPIPD, num, aMNPAHLBDFN, ref LNJIBHAJNFB);
			}
		}
		if (LNJIBHAJNFB)
		{
			CDMPOCFELFP = true;
		}
		OHHHLCLAGAG = num4;
		DIECMJMCPMJ = 0;
		JEJEABBMCOK();
		return LNJIBHAJNFB;
	}

	public void DGLKEHJKDCB()
	{
		HOJNDOBKKGL(AIKDMFPCFOL: true);
		OCFNCNLDJAE();
		HPLLBKMPDBA();
		OCDLPBCDEOM = false;
	}

	private void CFMFAKDHHIK()
	{
		if (OMONGOBJJFI <= 0 || GKLDKJEPMGD < OMONGOBJJFI)
		{
			return;
		}
		if (LEIDKPDKDNO > 0 && NCFGONDLFGD > 0)
		{
			int num = HFACGGPBIBD(0);
			int num2 = Mathf.Min(NCFGONDLFGD, Mathf.Max(1, LBLLBGABIHD[num].EJCEGJFNNMH));
			LGEHNEPHIIL(num2);
			GILLAKEDDNM(num2);
			NCFGONDLFGD = Mathf.Max(0, NCFGONDLFGD - num2);
			LEIDKPDKDNO = Mathf.Max(0, LEIDKPDKDNO - 1);
			CDMPOCFELFP = true;
			LCDCOOLANPI();
			if (NCFGONDLFGD > 0)
			{
				MPIEHGKHLDL = DJOCHLBDPMM(OMBCOPDGIDF, NCFGONDLFGD);
			}
			else
			{
				BBGNGKBLMLB = false;
			}
		}
		BNCNBPAIGPA = true;
	}

	private bool HNFCAAABHGD(float NPCCFMGCDCI)
	{
		bool result = DEPIELNCIPN(NPCCFMGCDCI);
		if (GKLDKJEPMGD <= 0)
		{
			return result;
		}
		int num = 0;
		for (int i = 0; i < GKLDKJEPMGD; i++)
		{
			int num2 = HFACGGPBIBD(i);
			if (!(LBLLBGABIHD[num2].HENEBMOODHF + duration <= NPCCFMGCDCI))
			{
				break;
			}
			num++;
		}
		if (num <= 0)
		{
			return result;
		}
		GKLDKJEPMGD = Mathf.Max(0, GKLDKJEPMGD - num);
		LEIDKPDKDNO = Mathf.Max(0, LEIDKPDKDNO - num);
		if (LEIDKPDKDNO > 0 && NCFGONDLFGD > 0)
		{
			int num3 = MICBEICOJDA(LEIDKPDKDNO);
			if (NCFGONDLFGD > num3)
			{
				int cCFNJIAIHMB = NCFGONDLFGD - num3;
				LGEHNEPHIIL(cCFNJIAIHMB);
				GILLAKEDDNM(cCFNJIAIHMB);
				NCFGONDLFGD = num3;
				MPIEHGKHLDL = DJOCHLBDPMM(OMBCOPDGIDF, NCFGONDLFGD);
				CDMPOCFELFP = true;
				LCDCOOLANPI();
			}
		}
		else if (LEIDKPDKDNO <= 0 && NCFGONDLFGD > 0)
		{
			LGEHNEPHIIL(NCFGONDLFGD);
			GILLAKEDDNM(NCFGONDLFGD);
			NCFGONDLFGD = 0;
			BBGNGKBLMLB = false;
			CDMPOCFELFP = true;
			LCDCOOLANPI();
		}
		if (GKLDKJEPMGD == 0)
		{
			DEJOEJJBFJA = false;
			DHNLDMBMANG = false;
			GCBEEGFALHN = false;
			BODLLFPJCOM = -1;
			BNCNBPAIGPA = true;
			return true;
		}
		BNCNBPAIGPA = true;
		return true;
	}

	private void LateUpdate()
	{
		BNNFECIHIHC(Time.deltaTime);
	}

	private float FJHGHBEDNIJ()
	{
		if (DFMBFIAJBKI >= 2)
		{
			return KFMNJDMPGPP();
		}
		int num = NCFGONDLFGD + DMNKPKCPAIM;
		if (num > 0 && FHAKIMNDEOI != null)
		{
			return FHAKIMNDEOI[MAGBFABNBPB(num - 1)].AEHCMJNDDHA;
		}
		return KFMNJDMPGPP();
	}

	private int MPEFINICMDC(int OKAAJMBIOJH)
	{
		int num = DDHOKFBBLFI();
		if (num <= 0)
		{
			return 0;
		}
		int ePCMFJADIGC = ((JHPFLJHDLCP > 0) ? (CAAFOPIHLGK / JHPFLJHDLCP) : 0);
		int jKHEIMMJJIC = KIHDNOOIMLG(2, OKAAJMBIOJH, ePCMFJADIGC);
		int aEHCINFDPCC = Mathf.Max(2, IBKGEDMOEMO() / Mathf.Max(1, JHPFLJHDLCP));
		return Mathf.Min(DFOKFILIHHJ((FHAKIMNDEOI != null) ? FHAKIMNDEOI.Length : 0, jKHEIMMJJIC, aEHCINFDPCC), num);
	}

	private static float MOKKGMABFIJ(float ACCGGGPIHAM, float FMDHHEJLPML, float EPCMFJADIGC)
	{
		return Mathf.Min(ACCGGGPIHAM, Mathf.Min(FMDHHEJLPML, EPCMFJADIGC));
	}

	private int JMALBJKGOBP()
	{
		return GKLDKJEPMGD + (ECCHJOHAGBC() ? 1 : 0);
	}

	private void GOJKENLLHFK()
	{
		BODLLFPJCOM = -1;
		GKLDKJEPMGD = 0;
		DFMBFIAJBKI = 0;
		KGKDAAEPEIO = 0;
		NCFGONDLFGD = 0;
		DMNKPKCPAIM = 0;
		LEIDKPDKDNO = 0;
		BBJNFOKNBGA = -1;
		KANJCONFMPH = -1;
		MEKBCNDEDFP = 0f;
		IOJPLPBMICN = 0;
		IFDGGFAJCHH = 0;
		DEJOEJJBFJA = false;
		DHNLDMBMANG = false;
		GCBEEGFALHN = false;
		JPJHODPPBEM = 0f;
		FHLCCPIIAHA = 0f;
		OFCNMILAKCO = 0f;
		ANBDGDMODKN = Vector3.forward;
		if ((bool)KMJIHGABOMM)
		{
			IOLOCJEIMLL HOCIPHHIENE = new IOLOCJEIMLL(KMJIHGABOMM.position, KMJIHGABOMM.rotation, KMJIHGABOMM.lossyScale);
			IFPOBBFCPJI = (KHJMECKLPGG(in HOCIPHHIENE) ? HOCIPHHIENE : new IOLOCJEIMLL(Vector3.zero, Quaternion.identity, Vector3.one));
		}
		else
		{
			IFPOBBFCPJI = new IOLOCJEIMLL(Vector3.zero, Quaternion.identity, Vector3.one);
		}
		BNCNBPAIGPA = true;
		DDKPFBBNNLA = false;
		GNOEGICMGED = 0;
		DIFNBOKFDOP();
		if (LBLLBGABIHD != null)
		{
			for (int i = 0; i < LBLLBGABIHD.Length; i++)
			{
				LBLLBGABIHD[i].LOILLEENKPO = false;
			}
			HOGNGOEEACM();
		}
	}

	private void NFKNLALONBF(int CBAIANIPBFD, bool OGDEBIIGABN = false)
	{
		int num = MMHIKFPPMGA();
		CBAIANIPBFD = Mathf.Clamp(CBAIANIPBFD, JHPFLJHDLCP * 2, num);
		int num2 = CAAFOPIHLGK;
		if (NNFEGIFEHCH == null || CAAFOPIHLGK < CBAIANIPBFD)
		{
			int aEHCINFDPCC = ((NNFEGIFEHCH == null) ? IBKGEDMOEMO() : 0);
			num2 = Mathf.Min(DFOKFILIHHJ(CAAFOPIHLGK, CBAIANIPBFD, aEHCINFDPCC), num);
		}
		else if (OGDEBIIGABN)
		{
			int num3 = GOFBOGPKCNP(CBAIANIPBFD);
			if (num3 < CAAFOPIHLGK)
			{
				num2 = num3;
			}
		}
		int num4 = NDBHAEDLGEM(num2);
		bool flag = num2 != CAAFOPIHLGK;
		bool flag2 = num4 != NGLLJHDMPDD;
		bool flag3 = num2 > CAAFOPIHLGK;
		bool flag4 = num4 > NGLLJHDMPDD;
		bool flag5 = CAAFOPIHLGK > 0 || NGLLJHDMPDD > 0;
		if (!flag && !flag2 && !DOOICGBCBKA)
		{
			return;
		}
		if (flag5 && (flag3 | flag4))
		{
			GNOEGICMGED++;
		}
		if (flag)
		{
			Vector3[] nNFEGIFEHCH = NNFEGIFEHCH;
			Color32[] bKOGCMLCLLO = BKOGCMLCLLO;
			Vector2[] fGAPNOLOBOG = FGAPNOLOBOG;
			NNFEGIFEHCH = new Vector3[num2];
			BKOGCMLCLLO = new Color32[num2];
			FGAPNOLOBOG = new Vector2[num2];
			if (nNFEGIFEHCH != null)
			{
				int length = Mathf.Min(nNFEGIFEHCH.Length, num2);
				Array.Copy(nNFEGIFEHCH, NNFEGIFEHCH, length);
				Array.Copy(bKOGCMLCLLO, BKOGCMLCLLO, length);
				Array.Copy(fGAPNOLOBOG, FGAPNOLOBOG, length);
			}
			CAAFOPIHLGK = num2;
			DOOICGBCBKA = true;
		}
		if (flag2)
		{
			ushort[] oAACDOFAPIP = OAACDOFAPIP;
			OAACDOFAPIP = new ushort[num4];
			if (oAACDOFAPIP != null)
			{
				int length2 = Mathf.Min(oAACDOFAPIP.Length, num4);
				Array.Copy(oAACDOFAPIP, OAACDOFAPIP, length2);
			}
			NGLLJHDMPDD = num4;
			DOOICGBCBKA = true;
		}
		if (flag | flag2)
		{
			BKLLDCDBEFF = true;
			DIFNBOKFDOP();
		}
		if (DOOICGBCBKA)
		{
			DOOICGBCBKA = false;
			CDMPOCFELFP = true;
		}
	}

	private Color32 CCMPEGLMFMM(float CCKPAPGIHFI, float JKHCGLOIDEM)
	{
		if (!LLDGNNCPBAB)
		{
			return new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
		}
		Color white = Color.white;
		if (colorOverLifetimeEnabled)
		{
			white *= colorOverLifetime.Evaluate(Mathf.Clamp01(CCKPAPGIHFI));
		}
		if (colorOverTrailEnabled)
		{
			white *= colorOverTrail.Evaluate(Mathf.Clamp01(JKHCGLOIDEM));
		}
		return white;
	}

	public void PADJHECFOCO()
	{
		MGIDDDMAKHK();
		PLCHPLJCKKK();
		AJFOPBEKJPA = true;
		KNOKDOOFPDE();
	}

	private void DMJBKNHPLIF()
	{
		LLMKKDFCAMB();
		HJEGINLNLMN();
		if (Application.isPlaying)
		{
			if (OCDLPBCDEOM)
			{
				return;
			}
		}
		else if (OCDLPBCDEOM && !DKBIMPLNOHF())
		{
			return;
		}
		DGFDDKNNCHL();
		GOJKENLLHFK();
		OCDLPBCDEOM = true;
	}

	private int AKJHJAALDOJ()
	{
		return OMONGOBJJFI + 2;
	}

	private void POIIONNCCHJ()
	{
		if (OAACDOFAPIP != null)
		{
			Array.Clear(OAACDOFAPIP, 0, OAACDOFAPIP.Length);
		}
	}

	private void EHFKACMHJND()
	{
		if ((bool)CEMFPDKCEDH)
		{
			if (Application.isPlaying)
			{
				UnityEngine.Object.Destroy(CEMFPDKCEDH);
			}
			else
			{
				UnityEngine.Object.DestroyImmediate(CEMFPDKCEDH);
			}
		}
		if ((bool)ONDBOGJOMBI)
		{
			if (Application.isPlaying)
			{
				UnityEngine.Object.Destroy(ONDBOGJOMBI);
			}
			else
			{
				UnityEngine.Object.DestroyImmediate(ONDBOGJOMBI);
			}
		}
		CEMFPDKCEDH = null;
		BIEBFNGBLIG = null;
		CCBEAOLAHEG = null;
		ONDBOGJOMBI = null;
		LPCAGAMIAHI();
		DIFNBOKFDOP();
	}

	private void HNAKBFAEEJF(int MNCKHEPPCMB)
	{
		if (LEIDKPDKDNO > MNCKHEPPCMB)
		{
			int value = MICBEICOJDA(MNCKHEPPCMB);
			value = Mathf.Clamp(value, 0, NCFGONDLFGD);
			for (int i = MNCKHEPPCMB; i < LEIDKPDKDNO; i++)
			{
				int num = LGGENADBGGA(i);
				PIGJCNAGHKO pIGJCNAGHKO = LBLLBGABIHD[num];
				pIGJCNAGHKO.EJCEGJFNNMH = 0;
				LBLLBGABIHD[num] = pIGJCNAGHKO;
			}
			NCFGONDLFGD = value;
			LEIDKPDKDNO = MNCKHEPPCMB;
			BBJNFOKNBGA = -1;
			KANJCONFMPH = -1;
			CDMPOCFELFP = true;
			LCDCOOLANPI();
			EBCEIPHGCBC(Mathf.Max(0, NCFGONDLFGD - 1), CPFMEIHMEHA());
			if (NCFGONDLFGD > 0)
			{
				MPIEHGKHLDL = DJOCHLBDPMM(OMBCOPDGIDF, NCFGONDLFGD);
			}
			else
			{
				BBGNGKBLMLB = false;
			}
		}
	}

	private void FPICPLIOBNF(bool PBDPBCFEENI, bool MNLPFCMGBNE, bool JKMJOHIAIDK, int AMNPAHLBDFN, float MEJPBHFIHDH, float DNKJGPCBHMH, float OFFGNCMMGKF, int AOBBNDPLOCO, float HDLNEPOFJOE, CFHLOGLFHNM LAILNGJOMOE, ref bool OFJPAECNDKA, ref bool PFKKCBAOPIM)
	{
		if (!PBDPBCFEENI && !MNLPFCMGBNE && !JKMJOHIAIDK)
		{
			return;
		}
		int b = CPFMEIHMEHA();
		int num = Mathf.Min(KGKDAAEPEIO, b);
		float cNNDFABFEPD = ((JHPFLJHDLCP > 0) ? (1f / (float)JHPFLJHDLCP) : 0f);
		for (int i = 0; i < num; i++)
		{
			int num2 = MAGBFABNBPB(i);
			FGCFPPJIBDJ(num2, 0, -1f, EMMDEDAMKJM: false, PBDPBCFEENI, MNLPFCMGBNE | JKMJOHIAIDK, MEJPBHFIHDH, DNKJGPCBHMH, OFFGNCMMGKF, AOBBNDPLOCO, HDLNEPOFJOE, cNNDFABFEPD, LAILNGJOMOE, out var _, out var _);
			if (FHAKIMNDEOI != null && num2 >= 0 && num2 < FHAKIMNDEOI.Length)
			{
				FHAKIMNDEOI[num2].HLKAHLLCDJF = AMNPAHLBDFN;
			}
		}
		OFJPAECNDKA |= PBDPBCFEENI;
		PFKKCBAOPIM |= MNLPFCMGBNE | JKMJOHIAIDK;
	}

	private int ICEGMGEBGHI(int JNNMKINBNEJ)
	{
		int num = (ABIFNFEAIOP ? JHPFLJHDLCP : (JHPFLJHDLCP - 1));
		if (num <= 0 || JNNMKINBNEJ < 2)
		{
			return 0;
		}
		return Mathf.Max(0, (JNNMKINBNEJ - 1) * num * 6);
	}

	private void OnDestroy()
	{
		BHAEOCEKPLG();
	}

	private void IBOAILHKKMA(int JFDBEBMJNEE, Vector2 GOKNMDIDKNB)
	{
		FGAPNOLOBOG[JFDBEBMJNEE] = GOKNMDIDKNB;
	}

	private float AONOGGLBNGE(CFHLOGLFHNM LAILNGJOMOE, int JPHGFHPBIEM, float PLLPMOEFALO, float MEJPBHFIHDH, float DNKJGPCBHMH, float OFFGNCMMGKF, int AOBBNDPLOCO, float HDLNEPOFJOE, Vector3 OEKBDIEELED, float ILACPGFJCKP, float GDFMJNMAEDM)
	{
		switch (LAILNGJOMOE)
		{
		case CFHLOGLFHNM.Stretch:
			return (PLLPMOEFALO - MEJPBHFIHDH) / DNKJGPCBHMH;
		case CFHLOGLFHNM.Tile:
			return (PLLPMOEFALO - MEJPBHFIHDH) / OFFGNCMMGKF;
		case CFHLOGLFHNM.DistributePerSegment:
		case CFHLOGLFHNM.RepeatPerSegment:
			if (JPHGFHPBIEM >= 0 && JPHGFHPBIEM < AOBBNDPLOCO)
			{
				float num = Mathf.Max(GDFMJNMAEDM - ILACPGFJCKP, 0.0001f);
				float num2 = Mathf.Clamp01((PLLPMOEFALO - ILACPGFJCKP) / num);
				if (LAILNGJOMOE == CFHLOGLFHNM.DistributePerSegment)
				{
					return ((float)JPHGFHPBIEM + num2) * HDLNEPOFJOE;
				}
				return (float)JPHGFHPBIEM + num2;
			}
			return (PLLPMOEFALO - MEJPBHFIHDH) / DNKJGPCBHMH;
		case CFHLOGLFHNM.Static:
			return OEKBDIEELED.magnitude / OFFGNCMMGKF;
		default:
			return 0f;
		}
	}

	private void NJPPBCJBHCG()
	{
		if ((bool)CEMFPDKCEDH)
		{
			bool bNCNBPAIGPA = BNCNBPAIGPA;
			DFMBFIAJBKI = JMALBJKGOBP();
			if (DFMBFIAJBKI < 2 && NCFGONDLFGD + DMNKPKCPAIM < 2)
			{
				HOJNDOBKKGL();
				return;
			}
			int mEOKNCLPIPD = (ABIFNFEAIOP ? JHPFLJHDLCP : (JHPFLJHDLCP - 1));
			int num = Mathf.Max(NCFGONDLFGD + DMNKPKCPAIM, ODPLHHKGDNP());
			int cBAIANIPBFD = num * JHPFLJHDLCP;
			EOMEIKNCBIK(cBAIANIPBFD);
			NFKNLALONBF(cBAIANIPBFD);
			float num2 = ALLEHMGOCFK();
			float dNKJGPCBHMH = Mathf.Max(FJHGHBEDNIJ() - num2, 0.0001f);
			float oFFGNCMMGKF = Mathf.Max(tileLength, 0.0001f);
			int num3 = DFMBFIAJBKI - 1;
			float hDLNEPOFJOE = ((num3 > 0) ? (1f / (float)num3) : 1f);
			float cNNDFABFEPD = ((JHPFLJHDLCP > 0) ? (1f / (float)JHPFLJHDLCP) : 0f);
			CFHLOGLFHNM lAILNGJOMOE = textureMode;
			FHKEOAMDEHG(num, mEOKNCLPIPD, num2, dNKJGPCBHMH, oFFGNCMMGKF, num3, hDLNEPOFJOE, cNNDFABFEPD, lAILNGJOMOE, bNCNBPAIGPA);
		}
	}

	private Vector3 ELGFKPKONDM(int NODKAHHFOJF, int PLBJLNMMDCI)
	{
		if (APLLJPLACLI(NODKAHHFOJF))
		{
			return PDEFPOKLEKK[PLBJLNMMDCI];
		}
		int num = LGGENADBGGA(NODKAHHFOJF);
		return PNHOKGLFNOF[num * JHPFLJHDLCP + PLBJLNMMDCI];
	}

	private void PAGOBOPLJPP(int MLHMKJBOMJJ, int LABMDEOGLAC, int OGIMDNHHNHN)
	{
	}

	private int IBKGEDMOEMO()
	{
		int b = MMHIKFPPMGA();
		return Mathf.Min(256, b);
	}

	private void NOFGGMBHJHD(float PHLIBECGKMO, IOLOCJEIMLL HOCIPHHIENE, bool MBLLFHNFMFI)
	{
		if (JHPFLJHDLCP < 2)
		{
			HOJNDOBKKGL();
			return;
		}
		MEKBCNDEDFP += Mathf.Max(0f, PHLIBECGKMO);
		Vector3 aNBDGDMODKN = BOJMJGEAMHN(HOCIPHHIENE.LLKOLAIIBDB);
		if (DEJOEJJBFJA && GKLDKJEPMGD > 0)
		{
			Vector3 vector = HOCIPHHIENE.OPADFCOKLIM - IFPOBBFCPJI.OPADFCOKLIM;
			if (vector.sqrMagnitude > 9.999999E-09f)
			{
				aNBDGDMODKN = vector.normalized;
			}
			else if (ANBDGDMODKN.sqrMagnitude > 0.0001f)
			{
				aNBDGDMODKN = ANBDGDMODKN;
			}
		}
		ALDBMAAHAGG(HOCIPHHIENE, MEKBCNDEDFP);
		IFPOBBFCPJI = HOCIPHHIENE;
		JPJHODPPBEM = MEKBCNDEDFP;
		ANBDGDMODKN = aNBDGDMODKN;
		BNCNBPAIGPA = true;
		bool flag = HNFCAAABHGD(MEKBCNDEDFP);
		bool flag2 = POOLELIHFHN(HOCIPHHIENE);
		if (MBLLFHNFMFI)
		{
			CAIKCCKGMDN(flag | flag2);
			KNOKDOOFPDE();
		}
	}

	private void KCGDGLOFDEE(int JFDBEBMJNEE, Color32 DEMILDDLMBN)
	{
		BKOGCMLCLLO[JFDBEBMJNEE] = DEMILDDLMBN;
	}

	private void KMEGAFIPFKC(int LIIAEDJDEMG, float AEHCMJNDDHA, float HENEBMOODHF, int NEHFBAAFJCP, float ILACPGFJCKP, float GDFMJNMAEDM)
	{
		FHAKIMNDEOI[LIIAEDJDEMG].AEHCMJNDDHA = AEHCMJNDDHA;
		FHAKIMNDEOI[LIIAEDJDEMG].HENEBMOODHF = HENEBMOODHF;
		FHAKIMNDEOI[LIIAEDJDEMG].NEHFBAAFJCP = NEHFBAAFJCP;
		FHAKIMNDEOI[LIIAEDJDEMG].ILACPGFJCKP = ILACPGFJCKP;
		FHAKIMNDEOI[LIIAEDJDEMG].GDFMJNMAEDM = GDFMJNMAEDM;
	}

	private void GILLAKEDDNM(int CCFNJIAIHMB)
	{
		int oGIMDNHHNHN = (ABIFNFEAIOP ? JHPFLJHDLCP : (JHPFLJHDLCP - 1)) * 6;
		int num = NEACCAJCNFJ(oGIMDNHHNHN);
		if (num > 0)
		{
			DIECMJMCPMJ += Mathf.Min(CCFNJIAIHMB, num);
			DJGNGOECBMB = (DJGNGOECBMB + CCFNJIAIHMB) % num;
		}
	}

	private void GPIPMMFEDDH(int PMOJNBLPLPB, int MLHMKJBOMJJ, int MEOKNCLPIPD, int OGIMDNHHNHN, int AMNPAHLBDFN, ref bool LNJIBHAJNFB)
	{
		int num = NEACCAJCNFJ(OGIMDNHHNHN);
		if (MLHMKJBOMJJ <= 0 || num <= 0)
		{
			return;
		}
		int num2 = Mathf.Min(PMOJNBLPLPB + MLHMKJBOMJJ, Mathf.Max(0, KGKDAAEPEIO - 1));
		for (int i = Mathf.Max(0, PMOJNBLPLPB); i < num2; i++)
		{
			int num3 = MAGBFABNBPB(i);
			int num4 = MAGBFABNBPB(i + 1);
			int num5 = (DJGNGOECBMB + i) % num;
			if (!OHIICNHABLL[num5].LOILLEENKPO || OHIICNHABLL[num5].ELODNJKNOPP != num3 || OHIICNHABLL[num5].EFOGFHDOPCH != num4)
			{
				AFNJAKPDHPA(num5, num3, num4, MEOKNCLPIPD, OGIMDNHHNHN);
				OHIICNHABLL[num5].LOILLEENKPO = true;
				OHIICNHABLL[num5].ELODNJKNOPP = num3;
				OHIICNHABLL[num5].EFOGFHDOPCH = num4;
				OHIICNHABLL[num5].AMNPAHLBDFN = AMNPAHLBDFN;
				LNJIBHAJNFB = true;
			}
		}
	}

	private void ICLIEKKKNNB()
	{
		OCDLPBCDEOM = false;
		NKALIDNKAIK();
	}

	private void LKBLANNIFDA()
	{
		ONDBOGJOMBI = new GameObject(name + "Trail");
		ONDBOGJOMBI.hideFlags = HideFlags.DontSave | HideFlags.NotEditable;
		if (!Application.isPlaying)
		{
			ONDBOGJOMBI.hideFlags |= HideFlags.HideInHierarchy;
		}
		BIEBFNGBLIG = ONDBOGJOMBI.AddComponent<MeshFilter>();
		CCBEAOLAHEG = ONDBOGJOMBI.AddComponent<MeshRenderer>();
		ONDBOGJOMBI.layer = gameObject.layer;
		CEMFPDKCEDH = new Mesh
		{
			name = "GFTrail Mesh"
		};
		CEMFPDKCEDH.MarkDynamic();
		LPCAGAMIAHI();
		DIFNBOKFDOP();
		BIEBFNGBLIG.sharedMesh = CEMFPDKCEDH;
		JLCJICMNIFI();
	}

	private float AILEIJEACEF(int NODKAHHFOJF)
	{
		if (APLLJPLACLI(NODKAHHFOJF))
		{
			return OFCNMILAKCO;
		}
		return LBLLBGABIHD[LGGENADBGGA(NODKAHHFOJF)].HENEBMOODHF;
	}

	private void NGNGJNIOECE()
	{
		if (!ONDBOGJOMBI || !CEMFPDKCEDH || !BIEBFNGBLIG || !CCBEAOLAHEG)
		{
			BHAEOCEKPLG();
			LKBLANNIFDA();
		}
		else if (BIEBFNGBLIG.sharedMesh != CEMFPDKCEDH)
		{
			BIEBFNGBLIG.sharedMesh = CEMFPDKCEDH;
		}
		if ((bool)CCBEAOLAHEG && CCBEAOLAHEG.sharedMaterial != material)
		{
			JLCJICMNIFI();
		}
	}

	private void DNDKKIPJCCE(int HLLOEMOIAJM, int ICHNJCHAPFB, int EPPCMFEOLON, out Vector3[] LEDGANDDBIK, out Vector2[] PNCAECFDNNB, out Color32[] DNOGEFHEBJK)
	{
		int num = Mathf.Max(0, EPPCMFEOLON) * Mathf.Max(0, JHPFLJHDLCP);
		LEDGANDDBIK = new Vector3[num];
		PNCAECFDNNB = new Vector2[num];
		DNOGEFHEBJK = new Color32[num];
		if (NNFEGIFEHCH != null && ICHNJCHAPFB > 0 && JHPFLJHDLCP > 0)
		{
			for (int i = 0; i < EPPCMFEOLON; i++)
			{
				int sourceIndex = (HLLOEMOIAJM + i) % ICHNJCHAPFB * JHPFLJHDLCP;
				int destinationIndex = i * JHPFLJHDLCP;
				Array.Copy(NNFEGIFEHCH, sourceIndex, LEDGANDDBIK, destinationIndex, JHPFLJHDLCP);
				Array.Copy(FGAPNOLOBOG, sourceIndex, PNCAECFDNNB, destinationIndex, JHPFLJHDLCP);
				Array.Copy(BKOGCMLCLLO, sourceIndex, DNOGEFHEBJK, destinationIndex, JHPFLJHDLCP);
			}
		}
	}

	private void LLMKKDFCAMB()
	{
		duration = KFJNJCBMKDB(duration, 0.5f, 0.01f, float.MaxValue);
		tileLength = KFJNJCBMKDB(tileLength, 1f, 0.0001f, float.MaxValue);
		minVertexDistance = KFJNJCBMKDB(minVertexDistance, 0.3f, 0.001f, float.MaxValue);
		maxVertexDistance = KFJNJCBMKDB(maxVertexDistance, 5f, minVertexDistance, float.MaxValue);
		maxSampleInterval = KFJNJCBMKDB(maxSampleInterval, 0.05f, 0.01f, float.MaxValue);
		minCornerAngle = KFJNJCBMKDB(minCornerAngle, 30f, 0f, 180f);
		maxSubdivisionsPerFrame = Mathf.Max(1, maxSubdivisionsPerFrame);
		maxAnchorPoints = Mathf.Clamp(maxAnchorPoints, 8, 256);
	}

	private float KIAFPAADIAM(float HENEBMOODHF)
	{
		if (duration <= 0.0001f)
		{
			return 1f;
		}
		return Mathf.Clamp01((MEKBCNDEDFP - HENEBMOODHF) / duration);
	}

	private int GLMKLCAHAPO(int KPIJGLEMDJB)
	{
		int num = (ABIFNFEAIOP ? JHPFLJHDLCP : (JHPFLJHDLCP - 1));
		if (num <= 0 || KPIJGLEMDJB < 2)
		{
			return 0;
		}
		int value = (KPIJGLEMDJB - 1) * num * 6;
		int max = NKDCPMDNCGC();
		return Mathf.Clamp(value, 0, max);
	}

	private void FBDIAGPAINN(int KPIJGLEMDJB)
	{
		int num = ((FHAKIMNDEOI != null) ? FHAKIMNDEOI.Length : 0);
		if (num <= 0)
		{
			CMGILEMIMGL(KPIJGLEMDJB);
			return;
		}
		int b = DDHOKFBBLFI();
		KPIJGLEMDJB = Mathf.Clamp(KPIJGLEMDJB, 2, Mathf.Max(2, b));
		if (KPIJGLEMDJB > num)
		{
			DJCLGBPAEGE[] fHAKIMNDEOI = FHAKIMNDEOI;
			MMFEAADPJPO[] oHIICNHABLL = OHIICNHABLL;
			int oMBCOPDGIDF = OMBCOPDGIDF;
			FHAKIMNDEOI = new DJCLGBPAEGE[KPIJGLEMDJB];
			OHIICNHABLL = new MMFEAADPJPO[KPIJGLEMDJB];
			int num2 = Mathf.Min(NCFGONDLFGD + DMNKPKCPAIM, num, KPIJGLEMDJB);
			DNDKKIPJCCE(oMBCOPDGIDF, num, num2, out var LEDGANDDBIK, out var PNCAECFDNNB, out var DNOGEFHEBJK);
			for (int i = 0; i < num2; i++)
			{
				int num3 = (oMBCOPDGIDF + i) % num;
				int num4 = i;
				FHAKIMNDEOI[num4] = fHAKIMNDEOI[num3];
				OHIICNHABLL[num4] = oHIICNHABLL[num3];
				DLFFIOCMGLC(LEDGANDDBIK, PNCAECFDNNB, DNOGEFHEBJK, i, num4);
			}
			OMBCOPDGIDF = 0;
			DJGNGOECBMB = 0;
			OBKOKLFGHIN = 0;
			HDGCKHAEOGB = 0;
			AHBFMFMJDMF = 0;
			DIECMJMCPMJ = 0;
			OHHHLCLAGAG = 0;
			JEJEABBMCOK();
			CDMPOCFELFP = true;
			BKLLDCDBEFF = true;
			LCDCOOLANPI();
			for (int j = 0; j < KPIJGLEMDJB; j++)
			{
				OHIICNHABLL[j].ELODNJKNOPP = -1;
				OHIICNHABLL[j].EFOGFHDOPCH = -1;
			}
		}
	}

	private int NEACCAJCNFJ(int OGIMDNHHNHN)
	{
		if (OGIMDNHHNHN <= 0 || NGLLJHDMPDD <= 0 || OHIICNHABLL == null)
		{
			return 0;
		}
		return Mathf.Min(OHIICNHABLL.Length, NGLLJHDMPDD / OGIMDNHHNHN);
	}

	private void CNJKPMNIIJF(int PMOJNBLPLPB, int MLHMKJBOMJJ, int OGIMDNHHNHN, int AMNPAHLBDFN, ref bool LNJIBHAJNFB)
	{
		int num = NEACCAJCNFJ(OGIMDNHHNHN);
		if (MLHMKJBOMJJ > 0 && num > 0)
		{
			int num2 = PMOJNBLPLPB + MLHMKJBOMJJ;
			for (int i = Mathf.Max(0, PMOJNBLPLPB); i < num2; i++)
			{
				int pOAAELKFHKN = (DJGNGOECBMB + i) % num;
				DLGIMPKIIPA(pOAAELKFHKN, OGIMDNHHNHN, AMNPAHLBDFN, ref LNJIBHAJNFB);
			}
		}
	}

	private int MMHIKFPPMGA()
	{
		return DDHOKFBBLFI() * JHPFLJHDLCP;
	}

	private void LHGOCEGGIPE(int ELODNJKNOPP, int EFOGFHDOPCH)
	{
		if (ELODNJKNOPP != EFOGFHDOPCH && NNFEGIFEHCH != null && JHPFLJHDLCP > 0)
		{
			int sourceIndex = ELODNJKNOPP * JHPFLJHDLCP;
			int destinationIndex = EFOGFHDOPCH * JHPFLJHDLCP;
			Array.Copy(NNFEGIFEHCH, sourceIndex, NNFEGIFEHCH, destinationIndex, JHPFLJHDLCP);
			Array.Copy(FGAPNOLOBOG, sourceIndex, FGAPNOLOBOG, destinationIndex, JHPFLJHDLCP);
			Array.Copy(BKOGCMLCLLO, sourceIndex, BKOGCMLCLLO, destinationIndex, JHPFLJHDLCP);
		}
	}

	private void OCFNCNLDJAE()
	{
		NNFEGIFEHCH = null;
		BKOGCMLCLLO = null;
		FGAPNOLOBOG = null;
		OAACDOFAPIP = null;
		CAAFOPIHLGK = 0;
		NGLLJHDMPDD = 0;
		BNCNBPAIGPA = true;
		DIFNBOKFDOP();
	}

	private static void EBIJGEKLBGJ(ref Bounds IEELGIJIDAL, ref bool LOILLEENKPO, Bounds FAGMGGJEEDO)
	{
		if (!LOILLEENKPO)
		{
			IEELGIJIDAL = FAGMGGJEEDO;
			LOILLEENKPO = true;
		}
		else
		{
			IEELGIJIDAL.Encapsulate(FAGMGGJEEDO);
		}
	}

	private int CPFMEIHMEHA()
	{
		if (JHPFLJHDLCP <= 0)
		{
			return 0;
		}
		int num = DDHOKFBBLFI();
		return MOKKGMABFIJ((FHAKIMNDEOI != null) ? FHAKIMNDEOI.Length : num, num, CAAFOPIHLGK / JHPFLJHDLCP);
	}

	private int EIIKHMKONGJ(int JNNMKINBNEJ)
	{
		if (JNNMKINBNEJ <= 0)
		{
			return 0;
		}
		return Mathf.Max(2, JNNMKINBNEJ - 2);
	}

	private static int MOKKGMABFIJ(int ACCGGGPIHAM, int FMDHHEJLPML, int EPCMFJADIGC)
	{
		return Mathf.Min(ACCGGGPIHAM, Mathf.Min(FMDHHEJLPML, EPCMFJADIGC));
	}

	private void FHKEOAMDEHG(int OKAAJMBIOJH, int MEOKNCLPIPD, float MEJPBHFIHDH, float DNKJGPCBHMH, float OFFGNCMMGKF, int AOBBNDPLOCO, float HDLNEPOFJOE, float CNNDFABFEPD, CFHLOGLFHNM LAILNGJOMOE, bool CELGLKCJDGN)
	{
		CDHCNLNNHFA(OKAAJMBIOJH);
		bool flag = CELGLKCJDGN && LAILNGJOMOE != CFHLOGLFHNM.Static;
		bool flag2 = LLDGNNCPBAB;
		bool flag3 = LLDGNNCPBAB;
		bool flag4 = !flag3 && DDKPFBBNNLA;
		bool LDJFNPIHGCB = false;
		bool OFJPAECNDKA = false;
		bool PFKKCBAOPIM = false;
		int aMNPAHLBDFN = HPOCGHBLMMB(ref HDGCKHAEOGB, null);
		HBICPDDOHHM(aMNPAHLBDFN, ref LDJFNPIHGCB, ref OFJPAECNDKA, ref PFKKCBAOPIM);
		OBECHHFNFDP(aMNPAHLBDFN, MEJPBHFIHDH, DNKJGPCBHMH, OFFGNCMMGKF, AOBBNDPLOCO, HDLNEPOFJOE, CNNDFABFEPD, LAILNGJOMOE, ref LDJFNPIHGCB, ref OFJPAECNDKA, ref PFKKCBAOPIM);
		OHDPAKPCJMO(aMNPAHLBDFN, MEJPBHFIHDH, DNKJGPCBHMH, OFFGNCMMGKF, AOBBNDPLOCO, HDLNEPOFJOE, CNNDFABFEPD, LAILNGJOMOE, ref LDJFNPIHGCB, ref OFJPAECNDKA, ref PFKKCBAOPIM);
		KGKDAAEPEIO = NCFGONDLFGD + DMNKPKCPAIM;
		if (flag | flag2 | flag4)
		{
			FPICPLIOBNF(flag, flag2, flag4, aMNPAHLBDFN, MEJPBHFIHDH, DNKJGPCBHMH, OFFGNCMMGKF, AOBBNDPLOCO, HDLNEPOFJOE, LAILNGJOMOE, ref OFJPAECNDKA, ref PFKKCBAOPIM);
		}
		IOJPLPBMICN = KGKDAAEPEIO * JHPFLJHDLCP;
		if (KGKDAAEPEIO < 2 || IOJPLPBMICN < JHPFLJHDLCP * 2)
		{
			HOJNDOBKKGL();
			return;
		}
		IHAJMFCKAJI(MEOKNCLPIPD);
		if (LDJFNPIHGCB)
		{
			CEMFPDKCEDH.SetVertices(NNFEGIFEHCH, 0, CAAFOPIHLGK);
		}
		if (OFJPAECNDKA)
		{
			CEMFPDKCEDH.SetUVs(0, FGAPNOLOBOG, 0, CAAFOPIHLGK);
		}
		if (PFKKCBAOPIM)
		{
			CEMFPDKCEDH.SetColors(BKOGCMLCLLO, 0, CAAFOPIHLGK);
		}
		DDKPFBBNNLA = flag3;
		if (CDMPOCFELFP || IFDGGFAJCHH != FJABBDNAMHP || NGLLJHDMPDD != FCPOJPJEJOG)
		{
			CEMFPDKCEDH.SetTriangles(OAACDOFAPIP, 0, NGLLJHDMPDD, 0, calculateBounds: false);
			FJABBDNAMHP = IFDGGFAJCHH;
			FCPOJPJEJOG = NGLLJHDMPDD;
			CDMPOCFELFP = false;
		}
		if (BBGNGKBLMLB || DMNKPKCPAIM > 0)
		{
			Bounds bounds = (BBGNGKBLMLB ? MPIEHGKHLDL : NMOPNIMOCPK);
			if (BBGNGKBLMLB && DMNKPKCPAIM > 0)
			{
				bounds.Encapsulate(NMOPNIMOCPK);
			}
			CEMFPDKCEDH.bounds = bounds;
		}
		BNCNBPAIGPA = false;
		KNOKDOOFPDE();
	}

	private void LPCAGAMIAHI()
	{
	}

	private static IOLOCJEIMLL KADAJCLAECF(IOLOCJEIMLL FEJNILNCPEL, IOLOCJEIMLL BHPNAHLMIHE, float GIANBBJADPH)
	{
		Quaternion b = BHPNAHLMIHE.LLKOLAIIBDB;
		if (Quaternion.Dot(FEJNILNCPEL.LLKOLAIIBDB, b) < 0f)
		{
			b = new Quaternion(0f - b.x, 0f - b.y, 0f - b.z, 0f - b.w);
		}
		return new IOLOCJEIMLL(Vector3.LerpUnclamped(FEJNILNCPEL.OPADFCOKLIM, BHPNAHLMIHE.OPADFCOKLIM, GIANBBJADPH), Quaternion.SlerpUnclamped(FEJNILNCPEL.LLKOLAIIBDB, b, GIANBBJADPH), Vector3.LerpUnclamped(FEJNILNCPEL.NLEPJEHDPIN, BHPNAHLMIHE.NLEPJEHDPIN, GIANBBJADPH));
	}

	private bool DKBIMPLNOHF()
	{
		int num = ((pathPoints != null) ? pathPoints.Length : 0);
		bool flag = closedLoop && num >= 3;
		if (num != JHPFLJHDLCP || ABIFNFEAIOP != flag)
		{
			return true;
		}
		if (LBLLBGABIHD == null || LBLLBGABIHD.Length != OMONGOBJJFI)
		{
			return true;
		}
		if (PNHOKGLFNOF == null || PNHOKGLFNOF.Length != OMONGOBJJFI * num)
		{
			return true;
		}
		if (PDEFPOKLEKK == null || PDEFPOKLEKK.Length != num)
		{
			return true;
		}
		return false;
	}

	private static float KIHDNOOIMLG(float ACCGGGPIHAM, float FMDHHEJLPML, float EPCMFJADIGC)
	{
		return Mathf.Max(ACCGGGPIHAM, Mathf.Max(FMDHHEJLPML, EPCMFJADIGC));
	}

	private void BHAEOCEKPLG()
	{
		OCFNCNLDJAE();
		EHFKACMHJND();
		OCDLPBCDEOM = false;
	}

	private void JLCJICMNIFI()
	{
		if ((bool)CCBEAOLAHEG)
		{
			CCBEAOLAHEG.sharedMaterial = material;
			CCBEAOLAHEG.shadowCastingMode = ShadowCastingMode.Off;
		}
	}

	private void DLFFIOCMGLC(Vector3[] LEDGANDDBIK, Vector2[] PNCAECFDNNB, Color32[] DNOGEFHEBJK, int HDAFAIMIHNH, int EFOGFHDOPCH)
	{
		if (LEDGANDDBIK != null && NNFEGIFEHCH != null && JHPFLJHDLCP > 0)
		{
			int sourceIndex = HDAFAIMIHNH * JHPFLJHDLCP;
			int destinationIndex = EFOGFHDOPCH * JHPFLJHDLCP;
			Array.Copy(LEDGANDDBIK, sourceIndex, NNFEGIFEHCH, destinationIndex, JHPFLJHDLCP);
			Array.Copy(PNCAECFDNNB, sourceIndex, FGAPNOLOBOG, destinationIndex, JHPFLJHDLCP);
			Array.Copy(DNOGEFHEBJK, sourceIndex, BKOGCMLCLLO, destinationIndex, JHPFLJHDLCP);
		}
	}

	private void DGFDDKNNCHL()
	{
		JHPFLJHDLCP = pathPoints.Length;
		ABIFNFEAIOP = ILJAGGEBBPE;
		LJJAOIOBHKD = 1f / (float)Mathf.Max(1, JHPFLJHDLCP - 1);
		OMONGOBJJFI = OMHGGKJJFMP();
		LBLLBGABIHD = new PIGJCNAGHKO[OMONGOBJJFI];
		PNHOKGLFNOF = new Vector3[OMONGOBJJFI * JHPFLJHDLCP];
		PDEFPOKLEKK = new Vector3[JHPFLJHDLCP];
		FJJBPHDANNO = IBKGEDMOEMO();
		DOOICGBCBKA = true;
		LCDCOOLANPI();
		BNCNBPAIGPA = true;
		DIFNBOKFDOP();
	}

	private static bool KHJMECKLPGG(Quaternion IMBDBDFDNLH)
	{
		if (KHJMECKLPGG(IMBDBDFDNLH.x) && KHJMECKLPGG(IMBDBDFDNLH.y) && KHJMECKLPGG(IMBDBDFDNLH.z))
		{
			return KHJMECKLPGG(IMBDBDFDNLH.w);
		}
		return false;
	}

	private float ALLEHMGOCFK()
	{
		if (NCFGONDLFGD > 0)
		{
			return FHAKIMNDEOI[OMBCOPDGIDF].AEHCMJNDDHA;
		}
		if (GKLDKJEPMGD > 0)
		{
			return LBLLBGABIHD[HFACGGPBIBD(0)].AEHCMJNDDHA;
		}
		return 0f;
	}
}
