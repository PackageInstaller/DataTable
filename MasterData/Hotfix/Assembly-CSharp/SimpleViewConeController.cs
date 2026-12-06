using System;
using CommonFrameWork;
using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class SimpleViewConeController : MonoBehaviour
{
	public enum PFNBFKFEECP
	{
		Sector,
		Circle,
		Rectangle
	}

	public enum LADABLNKGFN
	{
		Mesh,
		Decal
	}

	[Tooltip("Mesh=平面网格；Decal=立体代理网格圈定像素，从深度重建表面并沿对象局部 -Y 投影。旋转对象可投向斜面、墙面或天花板；Decal 需 URP 开启 Depth Texture。")]
	[Header("渲染")]
	public LADABLNKGFN renderMode;

	[Header("形状")]
	[Tooltip("形状模式：扇形/圆形/矩形，各模式参数独立，切换不会改动其他模式参数。")]
	public PFNBFKFEECP shapeMode;

	[Tooltip("扇形外半径(米)")]
	[Min(0.01f)]
	public float radius = 5f;

	[Min(0f)]
	[Tooltip("扇形内半径(0=实心)")]
	public float innerRadius = 0.5f;

	[Range(0f, 360f)]
	[Tooltip("扇角(度): 0~359")]
	public float angle = 90f;

	[Min(0.01f)]
	[Tooltip("圆形半径(米)")]
	public float circleRadius = 5f;

	[Min(0f)]
	[Tooltip("圆形内半径(0=实心)")]
	public float circleInnerRadius = 0.5f;

	[Min(0.01f)]
	[Tooltip("矩形前向长度(米，远边距离)")]
	public float rectLength = 5f;

	[Tooltip("矩形宽度(米)")]
	[Min(0.01f)]
	public float rectWidth = 2f;

	[Min(0f)]
	[Tooltip("矩形内边距离(米)")]
	public float rectInner;

	[Tooltip("弧线采样段数(整圆段数)")]
	[HideInInspector]
	[Range(3f, 256f)]
	public int segments = 128;

	[Header("外观")]
	public Color baseColor = new Color(0f, 1f, 0f, 0.3f);

	public Color borderColor = Color.white;

	[Tooltip("边框宽度(世界单位)，与半径无关")]
	[Range(0f, 0.03f)]
	public float borderWidth = 0.03f;

	[Min(0f)]
	public float borderIntensity = 1f;

	[Tooltip("底色衰减: 2=均匀无渐变, 1=边缘渐隐")]
	[Range(1f, 2f)]
	public float borderGradient = 2f;

	[Min(0f)]
	[Tooltip("距离方向条纹密度(0=无)")]
	public float stripeDensity;

	[Header("Alert")]
	public Color alertColor = new Color(1f, 1f, 1f, 0.3f);

	[Range(1f, 10f)]
	[Tooltip("扫描强度曲线(越大扫描渐变更锐利)")]
	public float scanPower = 2f;

	[Tooltip("扫描线颜色(HDR 可提亮)")]
	[ColorUsage(true, true)]
	public Color scanLineColor = Color.white;

	[Tooltip("扫描线宽度")]
	[Range(0.001f, 0.01f)]
	public float scanLineWidth = 0.002f;

	[Header("Attack")]
	public Color attackColor = new Color(1f, 0f, 0f, 0.3f);

	[Min(1f)]
	public float attackIntensity = 1f;

	[Header("Animation")]
	public bool animateConeLerp;

	[Range(0f, 1f)]
	[Tooltip("展开系数: 0=收起 1=全开")]
	public float coneLerp = 1f;

	[Min(0.01f)]
	public float animationDuration = 0.5f;

	public AnimationCurve coneLerpCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

	[Space(2f)]
	public bool animateAlert;

	[Tooltip("扫描进度: 0=无扫描，1=进入攻击态")]
	[Range(0f, 1f)]
	public float alert;

	[Min(0.01f)]
	public float alertAnimationDuration = 0.5f;

	public AnimationCurve alertCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

	[Range(0f, 1f)]
	[Tooltip("总体透明度：统一乘到基础色、边框、扫描和攻击态的最终透明度")]
	public float additionalAlpha = 1f;

	[Header("Decal 投影")]
	[Tooltip("Decal 投影端点 A，相对当前物体局部原点；负值沿局部 -Y")]
	public float projectionMinY = -5f;

	[Tooltip("Decal 投影端点 B，相对当前物体局部原点；正值沿局部 +Y。作为最大高度兜底：射线/NavMesh 都没采到时用它")]
	public float projectionMaxY = 5f;

	[Tooltip("Decal 是否投影到角色：关闭使用 Stencil Ref 150 剔除角色，开启使用 255。场景写 0，角色写 200~210")]
	public bool affectCharacters;

	[Tooltip("贴地体积：代理体高度取中心/半程圈/外圈采样点里最高的地面 + 厚度，超出体积的物件不被投影。面板的 Projection Max Y 保持不变，作为采样失败时的最大高度兜底。Shader 与材质资产不用改。")]
	[Header("贴地")]
	public bool snapProjectionToGround = true;

	[Min(0.01f)]
	[Tooltip("体积顶端相对地面最高点保留的余量(米)，用于兜住采样之间的起伏和 z-fight")]
	public float groundThickness = 0.2f;

	[Tooltip("高度渐变淡出宽度(米)：表面越接近体积顶端越透明，避免在斜坡/障碍物边缘留下硬切边。0=关闭；建议 ≤ groundThickness，这样地面本体保持实心，只有高出地面的部分渐隐")]
	[Min(0f)]
	public float heightFadeRange = 0.2f;

	[Min(0.05f)]
	[Tooltip("代理体高度的量化步长(米)：地面起伏没跨过一格就不重建网格，形状大体保持一致")]
	public float meshHeightQuantum = 0.5f;

	[Tooltip("地面层掩码：只勾地面层，不要包含道具/角色")]
	public LayerMask groundMask = 512;

	[Min(0.05f)]
	public float raycastHeight = 50f;

	[Min(0.05f)]
	public float raycastDistance = 150f;

	public QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Ignore;

	[Tooltip("优先取 NavMesh 高度（导航面天然排除地面上的道具），取不到再走 groundMask 射线")]
	public bool useNavMesh = true;

	[Min(0.01f)]
	public float navMeshSampleDistance = 2f;

	public int navMeshAreaMask = -1;

	[Range(1f, 16f)]
	[Tooltip("每一圈的角向采样点数：先取外圈四向粗采样，平坦地面就停；不平才补齐到 1 + 2×该值 个点")]
	public int groundSampleCount = 8;

	[Tooltip("粗采样高度差小于该值(米)就认为地面够平，跳过剩余采样点")]
	[Min(0f)]
	public float flatGroundTolerance = 0.05f;

	[Tooltip("位移超过该距离(米)才重新采样地面高度")]
	[Min(0f)]
	public float rebuildMoveThreshold = 0.5f;

	[Tooltip("两次采样之间的最短间隔(秒)，进一步压低采样频率；0=不限制")]
	[Min(0f)]
	public float groundSampleInterval = 0.1f;

	[Tooltip("旋转超过该角度(度)才重新采样地面高度")]
	[Range(0f, 180f)]
	public float rebuildRotateThreshold = 10f;

	[Tooltip("编辑器非播放状态下是否实时采样地面高度")]
	public bool editorGroundPreview = true;

	[Header("参数拷贝")]
	[Tooltip("拖一个 ViewCone 材质到这里：一次性把它的参数拷进面板，拷完自动清空；之后照常调面板")]
	public Material copyFromMaterial;

	private MeshFilter BIEBFNGBLIG;

	private MeshRenderer CCBEAOLAHEG;

	private Mesh JBEPFDBLEIH;

	private Mesh PACIEMJCAJH;

	private Material KOLNEBEACFH;

	private Material EIDAENDMOPK;

	[SerializeField]
	[HideInInspector]
	private Shader viewConeShader;

	private Shader KHBLEFAHJKG;

	private float ONFGEHNOFJL;

	private bool LFPNLDPLALA;

	private float PGABNHIAHJB;

	private bool DELJLGFOKDG;

	private const string AHHFCCCBELO = "_VIEW_CONE_DECAL";

	private const string DBCLDDHOFPN = "_VIEW_CONE_RECT";

	private float IAEJANGDIID;

	private float GFMEOJDMDKF;

	private int AKFMLGCDAAP;

	private PFNBFKFEECP EMJEJJCDCFF;

	private LADABLNKGFN CLPKBFDGFPH;

	private bool KNEHFKDCGAE;

	private int FNPBMGDKEGD;

	private bool LBKEKLJCOEB;

	private LADABLNKGFN ACDFGPJOLND;

	private PFNBFKFEECP OEFKKEKLHBH;

	private float LKKEALKOOLH;

	private float AGBEENBGGPI;

	private bool OCNLGPNPDOO;

	private bool AGBFIJMEDCB;

	private int APFIGEJCELG;

	private float FPKCCDKKCBE;

	private Vector3 FMHONHDPGCO;

	private Quaternion EJAPPCNEIJC;

	private float BKMCLFOLNIJ;

	private readonly Vector3[] AEJLJCPJCBO = new Vector3[40];

	private readonly int[] DHHPGAGMMGF = new int[4];

	private int NEDNBDEHOBH;

	private const string CECMOOFIMCD = "gf_shader/vfx/ViewConeProjected";

	private const float OPACDGOFAHB = 150f;

	private const float BDEPJAGBOIO = 255f;

	private static readonly int HINBFOEMLCG = Shader.PropertyToID("_BaseColor");

	private static readonly int PGDNIDOIMGL = Shader.PropertyToID("_BorderColor");

	private static readonly int GCNNJGGHPDH = Shader.PropertyToID("_AlertColor");

	private static readonly int KALEIJGIEOI = Shader.PropertyToID("_AttackColor");

	private static readonly int OGINGEHHCFO = Shader.PropertyToID("_ConeAngle");

	private static readonly int KJGNGGLNIEL = Shader.PropertyToID("_ConeMax");

	private static readonly int FEFLCNOCKBD = Shader.PropertyToID("_ConeLerp");

	private static readonly int LBADGBLBKDI = Shader.PropertyToID("_ConeMin");

	private static readonly int DADBOJHOFHJ = Shader.PropertyToID("_AlertNum");

	private static readonly int HEBNMEJIBIL = Shader.PropertyToID("_StripeDensity");

	private static readonly int PLECOLPFOGB = Shader.PropertyToID("_BorderWidth");

	private static readonly int BBKHJFNEFBG = Shader.PropertyToID("_BorderColorIntensity");

	private static readonly int KNFBFMEJNHI = Shader.PropertyToID("_BorderGradient");

	private static readonly int OOBJABMHHAF = Shader.PropertyToID("_AttackColorIntensity");

	private static readonly int KNDOAKPKBBA = Shader.PropertyToID("_ScanPower");

	private static readonly int EBLIOPGPFPP = Shader.PropertyToID("_ScanLineColor");

	private static readonly int DPIECBNFBIB = Shader.PropertyToID("_ScanLineWidth");

	private static readonly int MMKCHNGKLLP = Shader.PropertyToID("_RectLength");

	private static readonly int FMAAJMECGMJ = Shader.PropertyToID("_RectWidth");

	private static readonly int KBAOLKBKGOH = Shader.PropertyToID("_ProjectionMinY");

	private static readonly int LOAJPCIEHBB = Shader.PropertyToID("_ProjectionMaxY");

	private static readonly int KGLINGJMOFK = Shader.PropertyToID("_HeightFadeTop");

	private static readonly int DNBKPBNDECM = Shader.PropertyToID("_HeightFadeRange");

	private static readonly int DJKHPJLNMHH = Shader.PropertyToID("_StencilRef");

	private static readonly int EJCHDDCBBAP = Shader.PropertyToID("_AdditionalAlpha");

	private static readonly int AELDPANIDNH = Shader.PropertyToID("_Cull");

	private static readonly int PNNJFNHPJLA = Shader.PropertyToID("_ZTest");

	private static readonly int CLOKFJJGKFO = Shader.PropertyToID("_StencilComp");

	public bool BFDKICDHONF
	{
		get
		{
			if (snapProjectionToGround)
			{
				return FCHFMEABIEM();
			}
			return false;
		}
	}

	public float LJDBCPGLEBL
	{
		get
		{
			float num = Mathf.Min(projectionMinY, projectionMaxY);
			float result = Mathf.Max(projectionMinY, projectionMaxY);
			if (!snapProjectionToGround || !FCHFMEABIEM() || !AGBFIJMEDCB)
			{
				return result;
			}
			return Mathf.Max(BKMCLFOLNIJ + groundThickness, num + 0.01f);
		}
	}

	private void CAFJOHMBOCO()
	{
		if (JBEPFDBLEIH != null && BIEBFNGBLIG != null && BIEBFNGBLIG.sharedMesh != JBEPFDBLEIH)
		{
			BIEBFNGBLIG.sharedMesh = JBEPFDBLEIH;
		}
		if (!(KOLNEBEACFH == null) && CCBEAOLAHEG != null && CCBEAOLAHEG.sharedMaterial != KOLNEBEACFH)
		{
			CCBEAOLAHEG.sharedMaterial = KOLNEBEACFH;
		}
	}

	private int LLNKLPLLNFL(float ABNJNGEBLOG, float PPGBDNJFNMB)
	{
		int num = 0;
		AEJLJCPJCBO[num++] = Vector3.zero;
		NEDNBDEHOBH = 0;
		if (shapeMode == PFNBFKFEECP.Rectangle)
		{
			float num2 = PPGBDNJFNMB * 0.5f;
			for (int i = 0; i <= 2; i++)
			{
				for (int j = 0; j <= 2; j++)
				{
					if (j != 1 || i != 1)
					{
						AEJLJCPJCBO[num++] = new Vector3(0f - num2 + num2 * (float)j, 0f, ABNJNGEBLOG * 0.5f * (float)i);
					}
				}
			}
			NEDNBDEHOBH = num;
			return num;
		}
		int num3 = Mathf.Clamp(groundSampleCount, 1, 16);
		bool flag = PPGBDNJFNMB >= 359.99f;
		int num4 = (flag ? num3 : Mathf.Max(1, num3 - 1));
		float num5 = (flag ? 4f : 3f);
		for (int k = 0; k < 4; k++)
		{
			int num6 = Mathf.Min(num4, Mathf.RoundToInt((float)(num4 * k) / num5));
			if (Array.IndexOf(DHHPGAGMMGF, num6, 0, NEDNBDEHOBH) < 0)
			{
				DHHPGAGMMGF[NEDNBDEHOBH++] = num6;
				AEJLJCPJCBO[num++] = BKBHNBHCBGP(ABNJNGEBLOG, PPGBDNJFNMB, num4, num6);
			}
		}
		for (int l = 0; l < 2; l++)
		{
			float kKLLNAOJDIL = ABNJNGEBLOG * ((l == 0) ? 1f : 0.5f);
			for (int m = 0; m < num3; m++)
			{
				if (l != 0 || Array.IndexOf(DHHPGAGMMGF, m, 0, NEDNBDEHOBH) < 0)
				{
					AEJLJCPJCBO[num++] = BKBHNBHCBGP(kKLLNAOJDIL, PPGBDNJFNMB, num4, m);
				}
			}
		}
		return num;
	}

	private void FMOLDPIIKAP(Material GBHHJDCNCLH)
	{
		renderMode = (GBHHJDCNCLH.IsKeywordEnabled("_VIEW_CONE_DECAL") ? LADABLNKGFN.Decal : LADABLNKGFN.Mesh);
		if (GBHHJDCNCLH.HasProperty(HINBFOEMLCG))
		{
			baseColor = GBHHJDCNCLH.GetColor(HINBFOEMLCG);
		}
		if (GBHHJDCNCLH.HasProperty(PGDNIDOIMGL))
		{
			borderColor = GBHHJDCNCLH.GetColor(PGDNIDOIMGL);
		}
		if (GBHHJDCNCLH.HasProperty(GCNNJGGHPDH))
		{
			alertColor = GBHHJDCNCLH.GetColor(GCNNJGGHPDH);
		}
		if (GBHHJDCNCLH.HasProperty(KALEIJGIEOI))
		{
			attackColor = GBHHJDCNCLH.GetColor(KALEIJGIEOI);
		}
		float num = (GBHHJDCNCLH.HasProperty(OGINGEHHCFO) ? GBHHJDCNCLH.GetFloat(OGINGEHHCFO) : angle);
		shapeMode = ((GBHHJDCNCLH.IsKeywordEnabled("_VIEW_CONE_RECT") || (GBHHJDCNCLH.HasProperty("_RectMode") && GBHHJDCNCLH.GetFloat("_RectMode") > 0.5f)) ? PFNBFKFEECP.Rectangle : ((num >= 359f) ? PFNBFKFEECP.Circle : PFNBFKFEECP.Sector));
		angle = num;
		if (GBHHJDCNCLH.HasProperty(KJGNGGLNIEL))
		{
			radius = GBHHJDCNCLH.GetFloat(KJGNGGLNIEL);
		}
		if (GBHHJDCNCLH.HasProperty(LBADGBLBKDI))
		{
			innerRadius = GBHHJDCNCLH.GetFloat(LBADGBLBKDI);
		}
		if (shapeMode == PFNBFKFEECP.Circle)
		{
			circleRadius = radius;
			circleInnerRadius = innerRadius;
		}
		else if (shapeMode == PFNBFKFEECP.Rectangle)
		{
			rectInner = innerRadius;
		}
		rectLength = (GBHHJDCNCLH.HasProperty(MMKCHNGKLLP) ? GBHHJDCNCLH.GetFloat(MMKCHNGKLLP) : 3f);
		rectWidth = (GBHHJDCNCLH.HasProperty(FMAAJMECGMJ) ? GBHHJDCNCLH.GetFloat(FMAAJMECGMJ) : 2f);
		if (GBHHJDCNCLH.HasProperty(FEFLCNOCKBD))
		{
			coneLerp = GBHHJDCNCLH.GetFloat(FEFLCNOCKBD);
		}
		if (GBHHJDCNCLH.HasProperty(DADBOJHOFHJ))
		{
			alert = GBHHJDCNCLH.GetFloat(DADBOJHOFHJ);
		}
		if (GBHHJDCNCLH.HasProperty(HEBNMEJIBIL))
		{
			stripeDensity = GBHHJDCNCLH.GetFloat(HEBNMEJIBIL);
		}
		if (GBHHJDCNCLH.HasProperty(PLECOLPFOGB))
		{
			borderWidth = GBHHJDCNCLH.GetFloat(PLECOLPFOGB);
		}
		if (GBHHJDCNCLH.HasProperty(BBKHJFNEFBG))
		{
			borderIntensity = GBHHJDCNCLH.GetFloat(BBKHJFNEFBG);
		}
		if (GBHHJDCNCLH.HasProperty(KNFBFMEJNHI))
		{
			borderGradient = GBHHJDCNCLH.GetFloat(KNFBFMEJNHI);
		}
		if (GBHHJDCNCLH.HasProperty(OOBJABMHHAF))
		{
			attackIntensity = GBHHJDCNCLH.GetFloat(OOBJABMHHAF);
		}
		if (GBHHJDCNCLH.HasProperty(KNDOAKPKBBA))
		{
			scanPower = GBHHJDCNCLH.GetFloat(KNDOAKPKBBA);
		}
		if (GBHHJDCNCLH.HasProperty(EBLIOPGPFPP))
		{
			scanLineColor = GBHHJDCNCLH.GetColor(EBLIOPGPFPP);
		}
		if (GBHHJDCNCLH.HasProperty(DPIECBNFBIB))
		{
			scanLineWidth = GBHHJDCNCLH.GetFloat(DPIECBNFBIB);
		}
		additionalAlpha = (GBHHJDCNCLH.HasProperty(EJCHDDCBBAP) ? GBHHJDCNCLH.GetFloat(EJCHDDCBBAP) : 1f);
		if (GBHHJDCNCLH.HasProperty(KBAOLKBKGOH))
		{
			projectionMinY = GBHHJDCNCLH.GetFloat(KBAOLKBKGOH);
		}
		if (GBHHJDCNCLH.HasProperty(LOAJPCIEHBB))
		{
			projectionMaxY = GBHHJDCNCLH.GetFloat(LOAJPCIEHBB);
		}
		if (GBHHJDCNCLH.HasProperty(DNBKPBNDECM))
		{
			heightFadeRange = GBHHJDCNCLH.GetFloat(DNBKPBNDECM);
		}
		if (GBHHJDCNCLH.HasProperty(DJKHPJLNMHH))
		{
			affectCharacters = GBHHJDCNCLH.GetFloat(DJKHPJLNMHH) > 150f;
		}
	}

	private void BNMELJGFOBF()
	{
		if (!snapProjectionToGround || !FCHFMEABIEM())
		{
			AGBFIJMEDCB = false;
			OCNLGPNPDOO = false;
		}
		else
		{
			if (!AABDCOAMIGM() || (OCNLGPNPDOO && Application.isPlaying && CCBEAOLAHEG != null && !CCBEAOLAHEG.isVisible))
			{
				return;
			}
			float aBNJNGEBLOG;
			if (shapeMode == PFNBFKFEECP.Rectangle)
			{
				aBNJNGEBLOG = rectLength;
			}
			else
			{
				aBNJNGEBLOG = ((shapeMode == PFNBFKFEECP.Circle) ? circleRadius : radius);
			}
			float pPGBDNJFNMB;
			if (shapeMode == PFNBFKFEECP.Rectangle)
			{
				pPGBDNJFNMB = rectWidth;
			}
			else
			{
				pPGBDNJFNMB = ((shapeMode == PFNBFKFEECP.Circle) ? 360f : angle);
			}
			bool flag = false;
			float num = 0f;
			float num2 = 0f;
			int num3 = LLNKLPLLNFL(aBNJNGEBLOG, pPGBDNJFNMB);
			int num4 = Mathf.Min(NEDNBDEHOBH, num3);
			for (int i = 0; i < num3 && (!((i >= num4) & flag) || !(num - num2 <= flatGroundTolerance)); i++)
			{
				Vector3 vector = AEJLJCPJCBO[i];
				if (!POBKGAAOEID(vector, out var IIDLNHFNHMB))
				{
					continue;
				}
				Vector3 position = transform.TransformPoint(vector);
				position.y = IIDLNHFNHMB;
				float y = transform.InverseTransformPoint(position).y;
				if (!flag)
				{
					num = y;
					num2 = y;
					flag = true;
					continue;
				}
				if (y > num)
				{
					num = y;
				}
				if (y < num2)
				{
					num2 = y;
				}
			}
			OCNLGPNPDOO = true;
			APFIGEJCELG = ELDJPPOCGGM();
			FMHONHDPGCO = transform.position;
			EJAPPCNEIJC = transform.rotation;
			FPKCCDKKCBE = Time.realtimeSinceStartup;
			if (flag)
			{
				AGBFIJMEDCB = true;
				BKMCLFOLNIJ = num;
			}
		}
	}

	private void OnDisable()
	{
		if (BIEBFNGBLIG != null && BIEBFNGBLIG.sharedMesh == JBEPFDBLEIH)
		{
			BIEBFNGBLIG.sharedMesh = PACIEMJCAJH;
		}
		if (CCBEAOLAHEG != null && CCBEAOLAHEG.sharedMaterial == KOLNEBEACFH)
		{
			CCBEAOLAHEG.sharedMaterial = EIDAENDMOPK;
		}
		if (KOLNEBEACFH != null)
		{
			PKCLDDPKFPD(KOLNEBEACFH);
			KOLNEBEACFH = null;
		}
		EIDAENDMOPK = null;
	}

	private void GMNHECEANPL()
	{
		AGBFIJMEDCB = false;
		OCNLGPNPDOO = false;
		BNMELJGFOBF();
		JGIHMEPOJJN(KOIOGLNOFPH: false);
		JHJIKENAMHC();
	}

	public void JIHJLBGNOEH(LayerMask BCDLGENOHEG)
	{
		if ((int)groundMask != (int)BCDLGENOHEG)
		{
			groundMask = BCDLGENOHEG;
			GMNHECEANPL();
		}
	}

	private void OnDrawGizmosSelected()
	{
		if (!FCHFMEABIEM() || JBEPFDBLEIH == null)
		{
			return;
		}
		Vector3[] vertices = JBEPFDBLEIH.vertices;
		int num = vertices.Length / 2;
		if (num >= 3 && vertices.Length == num * 2)
		{
			Matrix4x4 matrix = Gizmos.matrix;
			Color color = Gizmos.color;
			Gizmos.matrix = transform.localToWorldMatrix;
			Gizmos.color = new Color(0f, 1f, 1f, 0.8f);
			for (int i = 0; i < num; i++)
			{
				int num2 = (i + 1) % num;
				Gizmos.DrawLine(vertices[i], vertices[num2]);
				Gizmos.DrawLine(vertices[i + num], vertices[num2 + num]);
				Gizmos.DrawLine(vertices[i], vertices[i + num]);
			}
			Gizmos.matrix = matrix;
			Gizmos.color = color;
		}
	}

	private void NJPPBCJBHCG(float FKPNFJEFPCM, float PAPGEKOLPKK, int NDNHFOGJGDN, float KGGOFGJJEFO, float OFLOBMADDGI)
	{
		if (JBEPFDBLEIH == null)
		{
			return;
		}
		if (FCHFMEABIEM())
		{
			OFEGFAPEDCM(FKPNFJEFPCM, PAPGEKOLPKK, NDNHFOGJGDN, KGGOFGJJEFO, OFLOBMADDGI);
			return;
		}
		if (shapeMode == PFNBFKFEECP.Rectangle)
		{
			MLFMKCPOBJL(FKPNFJEFPCM, PAPGEKOLPKK);
			return;
		}
		JBEPFDBLEIH.Clear();
		if (PAPGEKOLPKK <= 0.01f)
		{
			return;
		}
		int num = Mathf.Max(1, Mathf.CeilToInt((float)NDNHFOGJGDN * PAPGEKOLPKK / 360f));
		float num2 = (0f - PAPGEKOLPKK) * 0.5f;
		Vector3[] array = new Vector3[num + 2];
		int[] array2 = new int[num * 3];
		array[0] = Vector3.zero;
		for (int i = 0; i <= num; i++)
		{
			float f = (num2 + PAPGEKOLPKK * (float)i / (float)num) * ((float)Math.PI / 180f);
			array[i + 1] = new Vector3(Mathf.Sin(f), 0f, Mathf.Cos(f)) * FKPNFJEFPCM;
			if (i != num)
			{
				int num3 = i * 3;
				array2[num3] = 0;
				array2[num3 + 1] = i + 1;
				array2[num3 + 2] = i + 2;
			}
		}
		JBEPFDBLEIH.vertices = array;
		JBEPFDBLEIH.triangles = array2;
		JBEPFDBLEIH.RecalculateBounds();
	}

	private void OACLOMHLMOA()
	{
		if (BIEBFNGBLIG == null)
		{
			BIEBFNGBLIG = GetComponent<MeshFilter>();
		}
		if (BIEBFNGBLIG == null)
		{
			Debug.LogError("SimpleViewConeController: 缺少 MeshFilter。", this);
			return;
		}
		if (JBEPFDBLEIH == null)
		{
			PACIEMJCAJH = BIEBFNGBLIG.sharedMesh;
			JBEPFDBLEIH = new Mesh
			{
				name = "SimpleViewCone (Runtime Generated)"
			};
			JBEPFDBLEIH.hideFlags = HideFlags.DontSave;
		}
		if (BIEBFNGBLIG.sharedMesh != JBEPFDBLEIH)
		{
			PACIEMJCAJH = BIEBFNGBLIG.sharedMesh;
			BIEBFNGBLIG.sharedMesh = JBEPFDBLEIH;
		}
		if (KOLNEBEACFH != null)
		{
			return;
		}
		CCBEAOLAHEG = GetComponent<MeshRenderer>();
		Material material = ((CCBEAOLAHEG != null) ? CCBEAOLAHEG.sharedMaterial : null);
		Shader shader = EEAJPHHICHB();
		if (shader == null)
		{
			Debug.LogWarning("SimpleViewConeController: 未找到 gf_shader/vfx/ViewConeProjected，网格不显示。", this);
			return;
		}
		KOLNEBEACFH = new Material(shader)
		{
			name = "SimpleViewCone (Runtime Generated)"
		};
		if (material != null)
		{
			EIDAENDMOPK = material;
		}
		KOLNEBEACFH.hideFlags = HideFlags.DontSave;
		KNEHFKDCGAE = false;
		LBKEKLJCOEB = false;
		if (CCBEAOLAHEG != null)
		{
			CCBEAOLAHEG.SetPropertyBlock(null);
			CCBEAOLAHEG.sharedMaterial = KOLNEBEACFH;
		}
	}

	private void IBMHPBHPNKK()
	{
		if (!KNEHFKDCGAE || ACDFGPJOLND != renderMode || OEFKKEKLHBH != shapeMode)
		{
			KNEHFKDCGAE = true;
			ACDFGPJOLND = renderMode;
			OEFKKEKLHBH = shapeMode;
			if (KOLNEBEACFH != null)
			{
				BDOENEBHOOK(KOLNEBEACFH, "_VIEW_CONE_DECAL", FCHFMEABIEM());
				BDOENEBHOOK(KOLNEBEACFH, "_VIEW_CONE_RECT", shapeMode == PFNBFKFEECP.Rectangle);
			}
		}
	}

	private void JHJIKENAMHC()
	{
		IBMHPBHPNKK();
		if (!(KOLNEBEACFH == null))
		{
			int num = FGNNCPKMJJA();
			if (!LBKEKLJCOEB || num != FNPBMGDKEGD)
			{
				FNPBMGDKEGD = num;
				LBKEKLJCOEB = true;
				CCHHIDDDIBH(KOLNEBEACFH);
			}
		}
	}

	private void JGIHMEPOJJN(bool KOIOGLNOFPH)
	{
		if (JBEPFDBLEIH == null)
		{
			return;
		}
		bool flag = FCHFMEABIEM();
		float num;
		float num2;
		if (shapeMode == PFNBFKFEECP.Rectangle)
		{
			num = rectLength;
			num2 = rectWidth;
		}
		else
		{
			num = ((shapeMode == PFNBFKFEECP.Circle) ? circleRadius : radius);
			num2 = ((shapeMode == PFNBFKFEECP.Circle) ? 360f : angle);
		}
		float num3 = Mathf.Min(projectionMinY, projectionMaxY);
		float num4 = Mathf.Max(projectionMinY, projectionMaxY);
		float num5 = Mathf.Max(0.05f, meshHeightQuantum);
		if (AGBFIJMEDCB)
		{
			float num6 = BKMCLFOLNIJ + groundThickness;
			num4 = Mathf.Max(num3 + 0.01f, Mathf.Ceil(num6 / num5) * num5);
		}
		if (KOIOGLNOFPH || flag != (CLPKBFDGFPH == LADABLNKGFN.Decal) || shapeMode != EMJEJJCDCFF || !(num <= IAEJANGDIID) || !(num2 <= GFMEOJDMDKF) || segments != AKFMLGCDAAP || (flag && (!(num3 >= LKKEALKOOLH) || !(num4 <= AGBEENBGGPI))) || (AGBFIJMEDCB && !(AGBEENBGGPI - num4 <= num5 * 4f)))
		{
			float num7 = num * 1.1f + 0.1f;
			float num8;
			if (shapeMode == PFNBFKFEECP.Circle)
			{
				num8 = 360f;
			}
			else
			{
				num8 = ((shapeMode == PFNBFKFEECP.Rectangle) ? (num2 * 1.1f + 0.1f) : Mathf.Min(360f, num2 * 1.1f + 1f));
			}
			float num9 = (num4 - num3) * 0.1f + 0.1f;
			float num10 = num3 - num9;
			float num11 = num4 + num9;
			NJPPBCJBHCG(num7, num8, segments, num10, num11);
			IAEJANGDIID = num7;
			GFMEOJDMDKF = num8;
			AKFMLGCDAAP = segments;
			EMJEJJCDCFF = shapeMode;
			CLPKBFDGFPH = (flag ? LADABLNKGFN.Decal : LADABLNKGFN.Mesh);
			LKKEALKOOLH = num10;
			AGBEENBGGPI = num11;
		}
	}

	private int ELDJPPOCGGM()
	{
		int num = (int)shapeMode;
		num = (num * 397) ^ groundMask.value;
		num = (num * 397) ^ groundSampleCount;
		num = (num * 397) ^ raycastHeight.GetHashCode();
		num = (num * 397) ^ raycastDistance.GetHashCode();
		num = (num * 397) ^ (int)triggerInteraction;
		num = (num * 397) ^ (useNavMesh ? 1 : 0);
		num = (num * 397) ^ navMeshAreaMask;
		num = (num * 397) ^ navMeshSampleDistance.GetHashCode();
		switch (shapeMode)
		{
		case PFNBFKFEECP.Rectangle:
			num = (num * 397) ^ rectLength.GetHashCode();
			return (num * 397) ^ rectWidth.GetHashCode();
		case PFNBFKFEECP.Circle:
			return (num * 397) ^ circleRadius.GetHashCode();
		default:
			num = (num * 397) ^ radius.GetHashCode();
			return (num * 397) ^ angle.GetHashCode();
		}
	}

	public void KOCKDDENNMG()
	{
		ONFGEHNOFJL = 0f;
		animateConeLerp = true;
	}

	public void HNMBLBGPCDA(float DPFPGBEJCDM, float MDNDFGKAIJC)
	{
		groundThickness = Mathf.Max(0.01f, DPFPGBEJCDM);
		heightFadeRange = Mathf.Max(0f, MDNDFGKAIJC);
		JHJIKENAMHC();
	}

	private void CCHHIDDDIBH(Material GBHHJDCNCLH)
	{
		GBHHJDCNCLH.SetColor(HINBFOEMLCG, baseColor);
		GBHHJDCNCLH.SetColor(PGDNIDOIMGL, borderColor);
		GBHHJDCNCLH.SetColor(GCNNJGGHPDH, alertColor);
		GBHHJDCNCLH.SetColor(KALEIJGIEOI, attackColor);
		float value = angle;
		float value2 = radius;
		float value3 = innerRadius;
		if (shapeMode == PFNBFKFEECP.Circle)
		{
			value = 360f;
			value2 = circleRadius;
			value3 = circleInnerRadius;
		}
		else if (shapeMode == PFNBFKFEECP.Rectangle)
		{
			value3 = rectInner;
		}
		GBHHJDCNCLH.SetFloat(OGINGEHHCFO, value);
		GBHHJDCNCLH.SetFloat(KJGNGGLNIEL, value2);
		GBHHJDCNCLH.SetFloat(LBADGBLBKDI, value3);
		GBHHJDCNCLH.SetFloat(MMKCHNGKLLP, rectLength);
		GBHHJDCNCLH.SetFloat(FMAAJMECGMJ, rectWidth);
		GBHHJDCNCLH.SetFloat(FEFLCNOCKBD, coneLerp);
		GBHHJDCNCLH.SetFloat(DADBOJHOFHJ, alert);
		GBHHJDCNCLH.SetFloat(HEBNMEJIBIL, stripeDensity);
		GBHHJDCNCLH.SetFloat(PLECOLPFOGB, borderWidth);
		GBHHJDCNCLH.SetFloat(BBKHJFNEFBG, borderIntensity);
		GBHHJDCNCLH.SetFloat(KNFBFMEJNHI, borderGradient);
		GBHHJDCNCLH.SetFloat(OOBJABMHHAF, attackIntensity);
		GBHHJDCNCLH.SetFloat(KNDOAKPKBBA, scanPower);
		GBHHJDCNCLH.SetColor(EBLIOPGPFPP, scanLineColor);
		GBHHJDCNCLH.SetFloat(DPIECBNFBIB, scanLineWidth);
		float num = Mathf.Min(projectionMinY, projectionMaxY);
		float num2 = Mathf.Max(projectionMinY, projectionMaxY);
		GBHHJDCNCLH.SetFloat(KBAOLKBKGOH, num);
		GBHHJDCNCLH.SetFloat(LOAJPCIEHBB, num2);
		float value4 = num2;
		float value5 = 0f;
		if (snapProjectionToGround && FCHFMEABIEM())
		{
			value4 = Mathf.Max(AGBFIJMEDCB ? (BKMCLFOLNIJ + groundThickness) : num2, num + 0.01f);
			value5 = heightFadeRange;
		}
		GBHHJDCNCLH.SetFloat(KGLINGJMOFK, value4);
		GBHHJDCNCLH.SetFloat(DNBKPBNDECM, value5);
		GBHHJDCNCLH.SetFloat(EJCHDDCBBAP, additionalAlpha);
		bool flag = FCHFMEABIEM();
		GBHHJDCNCLH.SetFloat(AELDPANIDNH, flag ? 1 : 2);
		GBHHJDCNCLH.SetFloat(PNNJFNHPJLA, flag ? 8 : 4);
		GBHHJDCNCLH.SetFloat(CLOKFJJGKFO, flag ? 5 : 8);
		GBHHJDCNCLH.SetFloat(DJKHPJLNMHH, (flag && !affectCharacters) ? 150f : 255f);
	}

	internal void FDCHEKJPFDJ()
	{
		PEKJHPNGGGM();
		OACLOMHLMOA();
		OCNLGPNPDOO = false;
		BNMELJGFOBF();
		JGIHMEPOJJN(KOIOGLNOFPH: true);
		JHJIKENAMHC();
	}

	private bool FCHFMEABIEM()
	{
		return renderMode == LADABLNKGFN.Decal;
	}

	public void OIEGKLOCACH(bool DOPNDNCHIAB)
	{
		if (snapProjectionToGround != DOPNDNCHIAB)
		{
			snapProjectionToGround = DOPNDNCHIAB;
			GMNHECEANPL();
		}
	}

	private bool AABDCOAMIGM()
	{
		if (!OCNLGPNPDOO)
		{
			return true;
		}
		if (groundSampleInterval > 0f && Time.realtimeSinceStartup - FPKCCDKKCBE < groundSampleInterval)
		{
			return false;
		}
		if (APFIGEJCELG != ELDJPPOCGGM())
		{
			return true;
		}
		if (Vector3.Distance(transform.position, FMHONHDPGCO) > rebuildMoveThreshold)
		{
			return true;
		}
		if (rebuildRotateThreshold < 180f)
		{
			return Quaternion.Angle(transform.rotation, EJAPPCNEIJC) > rebuildRotateThreshold;
		}
		return false;
	}

	private void OnEnable()
	{
		FDCHEKJPFDJ();
	}

	private void Update()
	{
		if (animateConeLerp)
		{
			if (!LFPNLDPLALA)
			{
				ONFGEHNOFJL = 0f;
			}
			if (Application.isPlaying)
			{
				ONFGEHNOFJL += Time.deltaTime;
				coneLerp = coneLerpCurve.Evaluate(Mathf.Clamp01(ONFGEHNOFJL / animationDuration));
				if (ONFGEHNOFJL >= animationDuration)
				{
					animateConeLerp = false;
				}
			}
			else
			{
				coneLerp = coneLerpCurve.Evaluate(1f);
			}
		}
		LFPNLDPLALA = animateConeLerp;
		if (animateAlert)
		{
			if (!DELJLGFOKDG)
			{
				PGABNHIAHJB = 0f;
			}
			if (Application.isPlaying)
			{
				PGABNHIAHJB += Time.deltaTime;
				alert = alertCurve.Evaluate(Mathf.Clamp01(PGABNHIAHJB / alertAnimationDuration));
				if (PGABNHIAHJB >= alertAnimationDuration)
				{
					animateAlert = false;
				}
			}
			else
			{
				alert = alertCurve.Evaluate(1f);
			}
		}
		DELJLGFOKDG = animateAlert;
		PEKJHPNGGGM();
		if (KOLNEBEACFH == null)
		{
			OACLOMHLMOA();
		}
		CAFJOHMBOCO();
		BNMELJGFOBF();
		JGIHMEPOJJN(KOIOGLNOFPH: false);
		JHJIKENAMHC();
	}

	public void AHLCGIJHFHP()
	{
		GMNHECEANPL();
	}

	private int FGNNCPKMJJA()
	{
		int num = (int)shapeMode;
		num = (num * 397) ^ (FCHFMEABIEM() ? 1 : 0);
		num = (num * 397) ^ (affectCharacters ? 1 : 0);
		num = (num * 397) ^ (snapProjectionToGround ? 1 : 0);
		num = (num * 397) ^ baseColor.GetHashCode();
		num = (num * 397) ^ borderColor.GetHashCode();
		num = (num * 397) ^ alertColor.GetHashCode();
		num = (num * 397) ^ attackColor.GetHashCode();
		num = (num * 397) ^ scanLineColor.GetHashCode();
		num = (num * 397) ^ angle.GetHashCode();
		num = (num * 397) ^ radius.GetHashCode();
		num = (num * 397) ^ innerRadius.GetHashCode();
		num = (num * 397) ^ circleRadius.GetHashCode();
		num = (num * 397) ^ circleInnerRadius.GetHashCode();
		num = (num * 397) ^ rectLength.GetHashCode();
		num = (num * 397) ^ rectWidth.GetHashCode();
		num = (num * 397) ^ rectInner.GetHashCode();
		num = (num * 397) ^ coneLerp.GetHashCode();
		num = (num * 397) ^ alert.GetHashCode();
		num = (num * 397) ^ stripeDensity.GetHashCode();
		num = (num * 397) ^ borderWidth.GetHashCode();
		num = (num * 397) ^ borderIntensity.GetHashCode();
		num = (num * 397) ^ borderGradient.GetHashCode();
		num = (num * 397) ^ attackIntensity.GetHashCode();
		num = (num * 397) ^ scanPower.GetHashCode();
		num = (num * 397) ^ scanLineWidth.GetHashCode();
		num = (num * 397) ^ projectionMinY.GetHashCode();
		num = (num * 397) ^ projectionMaxY.GetHashCode();
		num = (num * 397) ^ additionalAlpha.GetHashCode();
		num = (num * 397) ^ groundThickness.GetHashCode();
		num = (num * 397) ^ heightFadeRange.GetHashCode();
		if (AGBFIJMEDCB)
		{
			num = (num * 397) ^ BKMCLFOLNIJ.GetHashCode();
		}
		return num;
	}

	private void Reset()
	{
		int num = LayerMask.NameToLayer("Ground");
		if (num >= 0)
		{
			groundMask = 1 << num;
		}
	}

	private static Vector3 BKBHNBHCBGP(float KKLLNAOJDIL, float GHHBJEEFPKO, int IAIMKCNADCE, int JFDBEBMJNEE)
	{
		float f = ((0f - GHHBJEEFPKO) * 0.5f + GHHBJEEFPKO * (float)JFDBEBMJNEE / (float)IAIMKCNADCE) * ((float)Math.PI / 180f);
		return new Vector3(Mathf.Sin(f), 0f, Mathf.Cos(f)) * KKLLNAOJDIL;
	}

	private void OFEGFAPEDCM(float FKPNFJEFPCM, float PAPGEKOLPKK, int NDNHFOGJGDN, float KGGOFGJJEFO, float OFLOBMADDGI)
	{
		JBEPFDBLEIH.Clear();
		Vector3[] array;
		if (shapeMode == PFNBFKFEECP.Rectangle)
		{
			float num = PAPGEKOLPKK * 0.5f;
			array = new Vector3[4]
			{
				new Vector3(0f - num, 0f, 0f),
				new Vector3(0f - num, 0f, FKPNFJEFPCM),
				new Vector3(num, 0f, FKPNFJEFPCM),
				new Vector3(num, 0f, 0f)
			};
		}
		else if (shapeMode == PFNBFKFEECP.Circle || PAPGEKOLPKK > 180f)
		{
			int num2 = Mathf.Max(3, NDNHFOGJGDN);
			array = new Vector3[num2];
			for (int i = 0; i < num2; i++)
			{
				float f = (-180f + 360f * (float)i / (float)num2) * ((float)Math.PI / 180f);
				array[i] = new Vector3(Mathf.Sin(f) * FKPNFJEFPCM, 0f, Mathf.Cos(f) * FKPNFJEFPCM);
			}
		}
		else
		{
			int num3 = Mathf.Max(2, Mathf.CeilToInt((float)NDNHFOGJGDN * PAPGEKOLPKK / 360f));
			array = new Vector3[num3 + 2];
			array[0] = Vector3.zero;
			float num4 = (0f - PAPGEKOLPKK) * 0.5f;
			for (int j = 0; j <= num3; j++)
			{
				float f2 = (num4 + PAPGEKOLPKK * (float)j / (float)num3) * ((float)Math.PI / 180f);
				array[j + 1] = new Vector3(Mathf.Sin(f2) * FKPNFJEFPCM, 0f, Mathf.Cos(f2) * FKPNFJEFPCM);
			}
		}
		int num5 = array.Length;
		Vector3[] array2 = new Vector3[num5 * 2];
		float num6 = Mathf.Min(KGGOFGJJEFO, OFLOBMADDGI);
		float num7 = Mathf.Max(KGGOFGJJEFO, OFLOBMADDGI);
		for (int k = 0; k < num5; k++)
		{
			array2[k] = array[k] + Vector3.up * num6;
			array2[k + num5] = array[k] + Vector3.up * num7;
		}
		int[] array3 = new int[(num5 - 2) * 6 + num5 * 6];
		int num8 = 0;
		for (int l = 1; l < num5 - 1; l++)
		{
			array3[num8++] = num5;
			array3[num8++] = num5 + l;
			array3[num8++] = num5 + l + 1;
			array3[num8++] = 0;
			array3[num8++] = l + 1;
			array3[num8++] = l;
		}
		for (int m = 0; m < num5; m++)
		{
			int num9 = (m + 1) % num5;
			array3[num8++] = m;
			array3[num8++] = num9;
			array3[num8++] = num5 + num9;
			array3[num8++] = m;
			array3[num8++] = num5 + num9;
			array3[num8++] = num5 + m;
		}
		JBEPFDBLEIH.vertices = array2;
		JBEPFDBLEIH.triangles = array3;
		JBEPFDBLEIH.RecalculateBounds();
	}

	private void PEKJHPNGGGM()
	{
		switch (shapeMode)
		{
		case PFNBFKFEECP.Circle:
			circleRadius = Mathf.Max(0.01f, circleRadius);
			circleInnerRadius = Mathf.Clamp(circleInnerRadius, 0f, circleRadius - 0.001f);
			break;
		case PFNBFKFEECP.Rectangle:
			rectLength = Mathf.Max(0.01f, rectLength);
			rectWidth = Mathf.Max(0.01f, rectWidth);
			rectInner = Mathf.Clamp(rectInner, 0f, rectLength - 0.001f);
			break;
		default:
			radius = Mathf.Max(0.01f, radius);
			innerRadius = Mathf.Clamp(innerRadius, 0f, radius - 0.001f);
			angle = Mathf.Clamp(angle, 0f, 360f);
			break;
		}
		segments = Mathf.Clamp(segments, 3, 256);
		borderGradient = Mathf.Clamp(borderGradient, 1f, 2f);
		scanPower = Mathf.Clamp(scanPower, 1f, 10f);
		scanLineWidth = Mathf.Clamp(scanLineWidth, 0.001f, 0.01f);
		groundThickness = Mathf.Max(0.01f, groundThickness);
		heightFadeRange = Mathf.Max(0f, heightFadeRange);
		meshHeightQuantum = Mathf.Max(0.05f, meshHeightQuantum);
		groundSampleInterval = Mathf.Max(0f, groundSampleInterval);
		flatGroundTolerance = Mathf.Max(0f, flatGroundTolerance);
		raycastHeight = Mathf.Max(0.05f, raycastHeight);
		raycastDistance = Mathf.Max(0.05f, raycastDistance);
		navMeshSampleDistance = Mathf.Max(0.01f, navMeshSampleDistance);
		groundSampleCount = Mathf.Clamp(groundSampleCount, 1, 16);
		rebuildMoveThreshold = Mathf.Max(0f, rebuildMoveThreshold);
		rebuildRotateThreshold = Mathf.Clamp(rebuildRotateThreshold, 0f, 180f);
	}

	private Shader EEAJPHHICHB()
	{
		if (KHBLEFAHJKG == null)
		{
			KHBLEFAHJKG = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Shader>("Assets/ShaderLab/GF2URP/effect/gf_vfx_ViewConeProjected.shader");
		}
		return KHBLEFAHJKG;
	}

	private void OnValidate()
	{
		if (viewConeShader == null)
		{
			viewConeShader = Shader.Find("gf_shader/vfx/ViewConeProjected");
		}
		if (copyFromMaterial != null)
		{
			FMOLDPIIKAP(copyFromMaterial);
			PEKJHPNGGGM();
			copyFromMaterial = null;
		}
	}

	private static void BDOENEBHOOK(Material GBHHJDCNCLH, string KPCLALOPPDC, bool DOPNDNCHIAB)
	{
		if (DOPNDNCHIAB)
		{
			GBHHJDCNCLH.EnableKeyword(KPCLALOPPDC);
		}
		else
		{
			GBHHJDCNCLH.DisableKeyword(KPCLALOPPDC);
		}
	}

	public void MMIPLFBFILH()
	{
		PGABNHIAHJB = 0f;
		animateAlert = true;
	}

	private void PKCLDDPKFPD(UnityEngine.Object BPNAMLNEDMJ)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/<< 4)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ != /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ <= /*Error near IL_000a: Stack underflow*/)
		{
			if (4 == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0012: Stack underflow*/ > /*Error near IL_0012: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0016: Stack underflow*/ >= /*Error near IL_0012: ldloc 213 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0016: Invalid branch target*/;
		}
		if (/*Error near IL_001e: Stack underflow*/ < /*Error near IL_001e: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_001e: Read out of bounds.*/;
	}

	private void MLFMKCPOBJL(float CIDAGNCHNCJ, float HCMFGHEKMMM)
	{
		JBEPFDBLEIH.Clear();
		if (!(CIDAGNCHNCJ <= 0.01f) && !(HCMFGHEKMMM <= 0.01f))
		{
			float num = HCMFGHEKMMM * 0.5f;
			Vector3[] vertices = new Vector3[4]
			{
				new Vector3(0f - num, 0f, 0f),
				new Vector3(num, 0f, 0f),
				new Vector3(0f - num, 0f, CIDAGNCHNCJ),
				new Vector3(num, 0f, CIDAGNCHNCJ)
			};
			int[] triangles = new int[6] { 0, 2, 1, 1, 2, 3 };
			JBEPFDBLEIH.vertices = vertices;
			JBEPFDBLEIH.triangles = triangles;
			JBEPFDBLEIH.RecalculateBounds();
		}
	}

	public void KIIJDKMCEPK()
	{
		animateConeLerp = false;
	}

	private void OnDestroy()
	{
		if (KOLNEBEACFH != null)
		{
			PKCLDDPKFPD(KOLNEBEACFH);
			KOLNEBEACFH = null;
		}
		if (JBEPFDBLEIH != null)
		{
			if (BIEBFNGBLIG != null && BIEBFNGBLIG.sharedMesh == JBEPFDBLEIH)
			{
				BIEBFNGBLIG.sharedMesh = PACIEMJCAJH;
			}
			PKCLDDPKFPD(JBEPFDBLEIH);
			JBEPFDBLEIH = null;
		}
		if (KHBLEFAHJKG != null)
		{
			Singleton<AHLDGDCHIPA>.Instance?.DEAGFOOGAHP(KHBLEFAHJKG);
			KHBLEFAHJKG = null;
		}
	}

	public void FMHBECNKNJM()
	{
		animateAlert = false;
	}

	private bool POBKGAAOEID(Vector3 JHIJPAMDIEG, out float IIDLNHFNHMB)
	{
		Vector3 vector = transform.TransformPoint(JHIJPAMDIEG);
		if (useNavMesh && MLJGOCMEKNM.NKDEPGFLBOL(vector, navMeshSampleDistance, navMeshAreaMask, out var KLCPEBDGJAM))
		{
			IIDLNHFNHMB = KLCPEBDGJAM;
			return true;
		}
		if (Physics.Raycast(vector + Vector3.up * raycastHeight, Vector3.down, out var hitInfo, raycastHeight + raycastDistance, groundMask, triggerInteraction))
		{
			IIDLNHFNHMB = hitInfo.point.y;
			return true;
		}
		IIDLNHFNHMB = vector.y;
		return false;
	}
}
