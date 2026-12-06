using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CommonFrameWork;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

[ExecuteAlways]
[DisallowMultipleComponent]
[AddComponentMenu("RF/World Text Mesh")]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class RF_WorldTextMesh : MonoBehaviour
{
	public enum PCFGJJMKGPD
	{
		VerticalPlane,
		GroundProjected
	}

	public enum EDNLMNICIBA
	{
		Stretch,
		Tiled,
		NineSliced
	}

	public enum HLNPNMADOJE
	{
		FollowLayoutRect,
		CustomRect,
		FitVisibleText
	}

	public enum JFJKLDGILLI
	{
		Single,
		HorizontalGradient,
		VerticalGradient,
		FourCornersGradient
	}

	public enum KFJGJNGGGAB
	{
		Alpha,
		Additive,
		Premultiplied,
		Multiply,
		Opaque
	}

	public enum OJDCKKMIKHM
	{
		Always,
		Never,
		Less,
		Equal,
		LEqual,
		Greater,
		NotEqual,
		GEqual
	}

	private struct HPLCPJJJBCK
	{
		public Vector3 JIHAKLJLEHM;

		public Vector3 EDMLKCMJGCP;

		public bool LOILLEENKPO;
	}

	private class KLOIBMDMOJO
	{
		public readonly List<Vector3> CAEJPILLHOL = new List<Vector3>();

		public readonly List<int> PIAHCADMAKO = new List<int>();

		public readonly List<Vector4> MDKFJJMAGIE = new List<Vector4>();

		public readonly List<Vector4> GCPAGCMHBJC = new List<Vector4>();

		public readonly List<Vector4> NIIGCJIMPPJ = new List<Vector4>();

		public readonly List<Vector4> FCMGNAGKNPB = new List<Vector4>();

		public readonly List<Color> FCCBAOGFLFI = new List<Color>();

		public readonly List<Vector3> OGNKOHDOJLK = new List<Vector3>();
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct MALNLAMIBCB
	{
		public RF_WorldTextMesh _003C_003E4__this;

		public Vector2 rectMin;

		public Vector2 rectMax;
	}

	private const string FENNKKIHKPO = "RF/World Text Mesh";

	private const string ELLNMFBCNMC = "Assets/ShaderLab/GF2URP/effect/WorldTextMesh/RF_WorldTextMesh.shader";

	[TextArea]
	public string text = "WASD MOVE";

	public TMP_FontAsset fontAsset;

	public float fontSize = 36f;

	[HideInInspector]
	public FontStyles fontStyle;

	public bool richText = true;

	[ColorUsage(true, true, 0f, 99f, -10f, 10f)]
	public Color textColor = Color.white;

	public bool enableVertexGradient;

	public TMP_ColorGradient colorPreset;

	public JFJKLDGILLI colorMode = JFJKLDGILLI.FourCornersGradient;

	[ColorUsage(true, true, 0f, 99f, -10f, 10f)]
	public Color topLeftColor = Color.white;

	[ColorUsage(true, true, 0f, 99f, -10f, 10f)]
	public Color topRightColor = Color.white;

	[ColorUsage(true, true, 0f, 99f, -10f, 10f)]
	public Color bottomLeftColor = Color.white;

	[ColorUsage(true, true, 0f, 99f, -10f, 10f)]
	public Color bottomRightColor = Color.white;

	public TextAlignmentOptions alignment = TextAlignmentOptions.Center;

	public float characterSpacing;

	public float wordSpacing;

	public float lineSpacing;

	public float paragraphSpacing;

	public bool wordWrapping;

	public TextOverflowModes overflowMode;

	public Vector2 layoutRectSize = new Vector2(500f, 200f);

	public Vector4 layoutPadding = Vector4.zero;

	public Vector2 textLocalOffset = Vector2.zero;

	[Min(0.001f)]
	public float textScaleMultiplier = 1f;

	public bool enableTextOutline = true;

	[ColorUsage(true, true, 0f, 99f, -10f, 10f)]
	public Color outlineColor = Color.black;

	[Range(0f, 1f)]
	public float outlineWidth = 0.12f;

	public bool enableUnderlay = true;

	[ColorUsage(true, true, 0f, 99f, -10f, 10f)]
	public Color underlayColor = new Color(0f, 0f, 0f, 0.5f);

	[Range(-5f, 5f)]
	public float underlayOffsetX = 1f;

	[Range(-5f, 5f)]
	public float underlayOffsetY = -1f;

	[Range(-1f, 1f)]
	public float underlayDilate;

	[Range(0f, 1f)]
	public float underlaySoftness = 0.1f;

	public bool useFontMaterialGradientScale;

	[Range(1f, 64f)]
	public float gradientScale = 1f;

	public PCFGJJMKGPD projectionMode = PCFGJJMKGPD.GroundProjected;

	public LayerMask groundMask = -1;

	public float gridCellSize = 0.35f;

	public float surfaceOffset = 0.025f;

	public float textSurfaceOffsetExtra = 0.003f;

	public float raycastHeight = 5f;

	public float maxNormalAngle = 75f;

	[Range(0f, 5f)]
	public int groundSmoothIterations = 1;

	public bool enableBackground = true;

	public Texture backgroundTexture;

	[ColorUsage(true, true, 0f, 99f, -10f, 10f)]
	public Color backgroundColor = Color.white;

	public Texture2D backgroundNormalMap;

	[Range(0f, 1f)]
	public float backgroundNormalStrength = 0.35f;

	public Vector2 backgroundNormalTiling = Vector2.one;

	public Vector2 backgroundNormalOffset = Vector2.zero;

	public bool enableBackgroundShadow;

	[ColorUsage(true, true, 0f, 99f, -10f, 10f)]
	public Color backgroundShadowColor = new Color(0f, 0f, 0f, 0.35f);

	public Vector2 backgroundShadowOffset = new Vector2(1f, -1f);

	[Range(0f, 3f)]
	public float backgroundShadowSoftness = 0.5f;

	public HLNPNMADOJE backgroundLayoutMode;

	public Vector2 backgroundLocalOffset = Vector2.zero;

	public Vector2 backgroundAnchor = new Vector2(0.5f, 0.5f);

	public Vector2 backgroundPivot = new Vector2(0.5f, 0.5f);

	public Vector2 backgroundSize = new Vector2(500f, 200f);

	public bool backgroundPreserveAspect;

	public Vector4 backgroundAutoPadding = new Vector4(24f, 24f, 12f, 12f);

	public bool borderFollowBackgroundRect = true;

	public float backgroundGridCellSize = 0.5f;

	public EDNLMNICIBA backgroundScaleMode;

	public Vector2 backgroundTiling = Vector2.one;

	public Vector2 backgroundOffset = Vector2.zero;

	public Vector4 backgroundBorderPixels = new Vector4(16f, 16f, 16f, 16f);

	public float backgroundPixelsPerUnit = 100f;

	public bool drawBackgroundNineSliceCenter = true;

	public bool enableBackgroundThickness;

	[Range(0f, 2f)]
	public float backgroundThickness = 0.1f;

	[Range(0.05f, 5f)]
	public float backgroundTriplanarSize = 0.1f;

	[Range(0f, 8f)]
	public float backgroundVolumeDensity = 1.8f;

	public float backgroundCornerRadius;

	[Range(0f, 5f)]
	public float backgroundBevelWidth = 0.1f;

	[Range(2f, 16f)]
	public int backgroundCornerSegments = 6;

	public bool enableBorder;

	public Texture borderTexture;

	[ColorUsage(true, true, 0f, 99f, -10f, 10f)]
	public Color borderColor = Color.white;

	public float borderGridCellSize = 0.5f;

	public EDNLMNICIBA borderScaleMode = EDNLMNICIBA.NineSliced;

	public Vector2 borderTiling = Vector2.one;

	public Vector2 borderOffset = Vector2.zero;

	public Vector4 borderBorderPixels = new Vector4(16f, 16f, 16f, 16f);

	public float borderPixelsPerUnit = 100f;

	public bool drawBorderCenter;

	[SerializeField]
	[HideInInspector]
	public Shader shader;

	[Range(-1f, 1f)]
	public float sdfDilate;

	public float alpha = 1f;

	public int renderQueue = -1;

	public bool zWrite;

	public CullMode cullMode = CullMode.Back;

	public KFJGJNGGGAB blendMode;

	public bool enableLighting;

	[Range(0f, 1f)]
	public float lightingInfluence = 0.35f;

	[Range(0f, 1f)]
	public float smoothness = 0.55f;

	[ColorUsage(true, true, 0f, 99f, -10f, 10f)]
	public Color specularColor = Color.white;

	public Texture2D reflectionTexture;

	[Range(0f, 2f)]
	public float reflectionStrength = 0.35f;

	public bool enableSweep;

	public Texture2D sweepTexture;

	public Vector2 sweepNoise1Tiling = new Vector2(1.5f, 4f);

	public Vector2 sweepNoise1Speed = new Vector2(-1.5f, 0f);

	public Vector2 sweepNoise2Tiling = new Vector2(0.8f, 1.2f);

	public Vector2 sweepNoise2Speed = new Vector2(0.3f, -0.2f);

	public float sweepScanlineFreq = 120f;

	public float sweepScanlineSpeed = -20f;

	[Range(0f, 360f)]
	public float sweepAngle = 25f;

	public float sweepSpeed = 1f;

	[Min(0.01f)]
	public float sweepInterval = 2f;

	[Range(0.001f, 1f)]
	public float sweepWidth = 0.25f;

	[ColorUsage(true, true, 0f, 99f, -10f, 10f)]
	public Color sweepColor = Color.white;

	[ColorUsage(true, true, 0f, 99f, -10f, 10f)]
	public Color sweepColor2 = Color.white;

	[ColorUsage(true, true, 0f, 99f, -10f, 10f)]
	public Color sweepScanlineColor = Color.white;

	public bool sweepAffectText = true;

	public bool sweepAffectSprites;

	public bool sweepAffectExtrude = true;

	public OJDCKKMIKHM zTest = OJDCKKMIKHM.LEqual;

	public bool rebuildWhenTransformChanged = true;

	[HideInInspector]
	[SerializeField]
	private string _proxyGuid;

	private const float GNGJCGKFEPK = 0f;

	private const float BNHPGCEFMMP = 7f;

	private const float JDPDPKOKMNK = 8f;

	private const float KPAEOPPKFPN = 1f;

	private const float IGKIKGFDOKC = 6f;

	private MeshFilter FJFJAOFCPHN;

	private MeshRenderer KHGBLHKHELF;

	private Mesh GFODHDLNLKL;

	private Material JFHODMIFPNM;

	private readonly List<Vector3> MFBNDOAHOLD = new List<Vector3>();

	private readonly List<int> BGDOIFLOACF = new List<int>();

	private readonly List<Vector4> GONCLIKAIPJ = new List<Vector4>();

	private readonly List<Vector4> EMOPDPJGAIB = new List<Vector4>();

	private readonly List<Vector4> FLNKIOJGBMH = new List<Vector4>();

	private readonly List<Vector4> IDKDPGCDKOK = new List<Vector4>();

	private readonly List<Color> OGKIIJPKJMO = new List<Color>();

	private readonly List<Vector3> JCDDHEABMLC = new List<Vector3>();

	private Vector3 KCHHIPIJCKM;

	private Quaternion LLJAKIIEEIL;

	private Vector3 KBJFAGABPOC;

	private bool BDFEEPIPAGE;

	private int GJKPOECNHGD = -1;

	private static readonly int LHBEFKAHPMK = Shader.PropertyToID("_FontTex");

	private static readonly int DIBOGDFDGOF = Shader.PropertyToID("_BackgroundTex");

	private static readonly int HCINBBEAFDB = Shader.PropertyToID("_BorderTex");

	private static readonly int KDFBPIDMCJJ = Shader.PropertyToID("_BackgroundNormalMap");

	private static readonly int MOFNHOBNLIK = Shader.PropertyToID("_BackgroundNormalStrength");

	private static readonly int LLKDEJDDCGA = Shader.PropertyToID("_BackgroundNormalMap_ST");

	private static readonly int ABACMHGHDDK = Shader.PropertyToID("_FaceColor");

	private static readonly int IBJMKKHIOCP = Shader.PropertyToID("_BackgroundColor");

	private static readonly int MFICNHIJKKI = Shader.PropertyToID("_BackgroundShadowColor");

	private static readonly int EPHDKCFIICB = Shader.PropertyToID("_BackgroundShadowSoftness");

	private static readonly int BMHAGHFEEPB = Shader.PropertyToID("_BackgroundTriplanarSize");

	private static readonly int IOKOIJEGNPB = Shader.PropertyToID("_BorderColor");

	private static readonly int PCEMGOJMPJL = Shader.PropertyToID("_Dilate");

	private static readonly int PCILCNBPNLL = Shader.PropertyToID("_Alpha");

	private static readonly int JMKBFHOOCOO = Shader.PropertyToID("_EnableOutline");

	private static readonly int LFOFBACDPPN = Shader.PropertyToID("_OutlineColor");

	private static readonly int PCNEMIGPCMB = Shader.PropertyToID("_OutlineWidth");

	private static readonly int OEBPDOAHKKP = Shader.PropertyToID("_GradientScale");

	private static readonly int JDAOBACOIJI = Shader.PropertyToID("_EnableUnderlay");

	private static readonly int OKKPEELCPCN = Shader.PropertyToID("_UnderlayColor");

	private static readonly int IJCEHAFDNDI = Shader.PropertyToID("_UnderlayDilate");

	private static readonly int FGILMCBIDFH = Shader.PropertyToID("_UnderlaySoftness");

	private static readonly int JCAGIDEAFPC = Shader.PropertyToID("_EnableLighting");

	private static readonly int FCIDHJDJPIL = Shader.PropertyToID("_LightingInfluence");

	private static readonly int AHMONCGOCOE = Shader.PropertyToID("_Smoothness");

	private static readonly int OFEPCMHIDHP = Shader.PropertyToID("_SpecularColor");

	private static readonly int IFJHJEFAKAB = Shader.PropertyToID("_ReflectionTex");

	private static readonly int BGOOACAGCHL = Shader.PropertyToID("_ReflectionStrength");

	private static readonly int AGIHDIHBLPI = Shader.PropertyToID("_EnableSweep");

	private static readonly int JPGKFENJPEE = Shader.PropertyToID("_SweepTex");

	private static readonly int MEDDDMJLIIB = Shader.PropertyToID("_SweepNoise1Speed");

	private static readonly int BFJKEKFNFCD = Shader.PropertyToID("_SweepNoise2_ST");

	private static readonly int DNEFHEAMBKD = Shader.PropertyToID("_SweepNoise2Speed");

	private static readonly int MJNLLHEHDDP = Shader.PropertyToID("_SweepScanline");

	private static readonly int JKMDPEHNDBM = Shader.PropertyToID("_SweepScanlineColor");

	private static readonly int CMOGMEFFBDE = Shader.PropertyToID("_SweepAngle");

	private static readonly int BFMABHPIOIB = Shader.PropertyToID("_SweepSpeed");

	private static readonly int IMGCPHGKMIE = Shader.PropertyToID("_SweepInterval");

	private static readonly int AANHAFAPKFH = Shader.PropertyToID("_SweepWidth");

	private static readonly int NFKCNFHFHFL = Shader.PropertyToID("_SweepColor");

	private static readonly int KNGLKFGJHNL = Shader.PropertyToID("_SweepColor2");

	private static readonly int EHDJIGNKKKK = Shader.PropertyToID("_SweepAffectText");

	private static readonly int MKKIMFOMMKO = Shader.PropertyToID("_SweepAffectSprites");

	private static readonly int AMBAKBOANPL = Shader.PropertyToID("_SweepAffectExtrude");

	private static readonly int ILGIANDGBID = Shader.PropertyToID("_BackgroundDepth");

	private static readonly int IEKAMBHLOPD = Shader.PropertyToID("_BackgroundVolumeDensity");

	private static readonly int LKBGOKOHIPO = Shader.PropertyToID("_ZWrite");

	private static readonly int BELOFNMBDDL = Shader.PropertyToID("_ZTest");

	private static readonly int HKHJLOPKBFJ = Shader.PropertyToID("_Cull");

	private static readonly int IDCNNBKONNO = Shader.PropertyToID("_SrcBlend");

	private static readonly int MECCFEBAKHP = Shader.PropertyToID("_DstBlend");

	private static readonly int LPKAJNMPBNH = Shader.PropertyToID("_BlendMode");

	private static readonly int HGPGJFKMCBB = Shader.PropertyToID("_CornerRadius");

	private static readonly int HOAAPLMOKKO = Shader.PropertyToID("_BevelWidth");

	private static readonly int AHPMPIBKOEL = Shader.PropertyToID("_LayoutRectSize");

	private void LateUpdate()
	{
		if (!isActiveAndEnabled)
		{
			return;
		}
		if (KHGBLHKHELF != null)
		{
			int num = HMAKPKFEMHH();
			if (GJKPOECNHGD != num)
			{
				GJKPOECNHGD = num;
				KHGBLHKHELF.sortingOrder = num;
			}
		}
		if (rebuildWhenTransformChanged)
		{
			Transform transform = base.transform;
			if (!(KCHHIPIJCKM == transform.position) || !(LLJAKIIEEIL == transform.rotation) || !(KBJFAGABPOC == transform.lossyScale))
			{
				KCHHIPIJCKM = transform.position;
				LLJAKIIEEIL = transform.rotation;
				KBJFAGABPOC = transform.lossyScale;
				NJPPBCJBHCG();
			}
		}
	}

	public void KOGHLJMGJFH(Vector2 KKBEHPNKOGD, Vector2 MKEMAJFGGCH, bool LDMHEHEFKNL = true)
	{
		backgroundNormalTiling = PNPGNJCKMDE(KKBEHPNKOGD, Vector2.one);
		backgroundNormalOffset = PNPGNJCKMDE(MKEMAJFGGCH, Vector2.zero);
		BENJEHHLLME(LDMHEHEFKNL);
	}

	public void EBANNFHGPBD(Texture AOADCNPBNJH, EDNLMNICIBA KJPKCGNIBIO, bool KDMNEBHMEGH = true)
	{
		backgroundTexture = AOADCNPBNJH;
		backgroundScaleMode = KJPKCGNIBIO;
		BENJEHHLLME(KDMNEBHMEGH);
	}

	private void BENJEHHLLME(bool KDMNEBHMEGH)
	{
		if (KDMNEBHMEGH)
		{
			FFBODONHIOJ(CKKPJGNGAEE: false);
		}
		else
		{
			OAJCAJNPDBO();
		}
	}

	public void EBANNFHGPBD(Texture AOADCNPBNJH, Color DEMILDDLMBN, bool KDMNEBHMEGH = true)
	{
		backgroundTexture = AOADCNPBNJH;
		backgroundColor = DEMILDDLMBN;
		BENJEHHLLME(KDMNEBHMEGH);
	}

	public void NHJFIEKPKNN(Vector2 MICLJJNHJEA, bool BDNGCBLHCKO = false, bool KDMNEBHMEGH = true)
	{
		backgroundLayoutMode = HLNPNMADOJE.CustomRect;
		backgroundSize = BCGNJKEFKJK(MICLJJNHJEA);
		backgroundPreserveAspect = BDNGCBLHCKO;
		if (backgroundPreserveAspect)
		{
			JMBGAIJGAKD();
		}
		BENJEHHLLME(KDMNEBHMEGH);
	}

	private static Vector2 IGADGGEKHLO(Vector2 IMBDBDFDNLH)
	{
		IMBDBDFDNLH.x = Mathf.Clamp(IMBDBDFDNLH.x, -5f, 5f);
		IMBDBDFDNLH.y = Mathf.Clamp(IMBDBDFDNLH.y, -5f, 5f);
		return IMBDBDFDNLH;
	}

	public void CLCBEFOGKPO(Texture AOADCNPBNJH, Texture2D DILHEKEBCLG, float NCMMMMHDMNN, Color DEMILDDLMBN, Vector2 HCLIOIAFFCC, Vector2 LMMIMENNBLL, bool KDMNEBHMEGH = true)
	{
		backgroundTexture = AOADCNPBNJH;
		backgroundNormalMap = DILHEKEBCLG;
		backgroundNormalStrength = Mathf.Clamp01(NCMMMMHDMNN);
		backgroundColor = DEMILDDLMBN;
		backgroundNormalTiling = PNPGNJCKMDE(HCLIOIAFFCC, Vector2.one);
		backgroundNormalOffset = PNPGNJCKMDE(LMMIMENNBLL, Vector2.zero);
		BENJEHHLLME(KDMNEBHMEGH);
	}

	public void FFBODONHIOJ()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 85;
		/*Error near IL_0004: Unknown opcode: 0xF0*/;
	}

	public void LLCBHIIPBCC(Vector2 MICLJJNHJEA, Vector2 BBLALICCPCO, bool KDMNEBHMEGH = true)
	{
		backgroundLayoutMode = HLNPNMADOJE.CustomRect;
		backgroundSize = MICLJJNHJEA;
		backgroundLocalOffset = BBLALICCPCO;
		BENJEHHLLME(KDMNEBHMEGH);
	}

	private void KMNGABNNAEK(TMP_TextInfo KDACCEAFDON, Vector2 HAGDAHKJOJI, Vector2 OEFBNFMPJCJ)
	{
		float bIGCEEPFFOO = surfaceOffset + textSurfaceOffsetExtra;
		float fKMMEDDGIDJ = textSurfaceOffsetExtra * 0.5f;
		List<KLOIBMDMOJO> list = new List<KLOIBMDMOJO>();
		List<KLOIBMDMOJO> list2 = new List<KLOIBMDMOJO>();
		Vector2 vector = (HAGDAHKJOJI + OEFBNFMPJCJ) * 0.5f;
		for (int i = 0; i < KDACCEAFDON.characterCount; i++)
		{
			TMP_CharacterInfo tMP_CharacterInfo = KDACCEAFDON.characterInfo[i];
			if (tMP_CharacterInfo.isVisible)
			{
				int materialReferenceIndex = tMP_CharacterInfo.materialReferenceIndex;
				int vertexIndex = tMP_CharacterInfo.vertexIndex;
				TMP_MeshInfo tMP_MeshInfo = KDACCEAFDON.meshInfo[materialReferenceIndex];
				Vector3 pFPJKCMKGNC = tMP_MeshInfo.vertices[vertexIndex] * textScaleMultiplier + (Vector3)vector;
				Vector3 dCHINAKJAFD = tMP_MeshInfo.vertices[vertexIndex + 1] * textScaleMultiplier + (Vector3)vector;
				Vector3 nHFMCHKINND = tMP_MeshInfo.vertices[vertexIndex + 2] * textScaleMultiplier + (Vector3)vector;
				Vector3 dGLFBLJMNOE = tMP_MeshInfo.vertices[vertexIndex + 3] * textScaleMultiplier + (Vector3)vector;
				KLOIBMDMOJO kLOIBMDMOJO = NOELDGAFHJE(pFPJKCMKGNC, dCHINAKJAFD, nHFMCHKINND, dGLFBLJMNOE, tMP_MeshInfo.uvs0[vertexIndex], tMP_MeshInfo.uvs0[vertexIndex + 1], tMP_MeshInfo.uvs0[vertexIndex + 2], tMP_MeshInfo.uvs0[vertexIndex + 3], tMP_MeshInfo.colors32[vertexIndex], tMP_MeshInfo.colors32[vertexIndex + 1], tMP_MeshInfo.colors32[vertexIndex + 2], tMP_MeshInfo.colors32[vertexIndex + 3], 1f, i, gridCellSize, bIGCEEPFFOO, HAGDAHKJOJI, OEFBNFMPJCJ);
				if (enableUnderlay)
				{
					KLOIBMDMOJO item = NAPLAMKGFDA(kLOIBMDMOJO, underlayOffsetX, underlayOffsetY, fKMMEDDGIDJ);
					list2.Add(item);
				}
				list.Add(kLOIBMDMOJO);
			}
		}
		if (enableUnderlay)
		{
			foreach (KLOIBMDMOJO item2 in list2)
			{
				KDNIJAACNHB(item2);
			}
		}
		foreach (KLOIBMDMOJO item3 in list)
		{
			KDNIJAACNHB(item3);
		}
	}

	private int HMAKPKFEMHH()
	{
		int num = 0;
		int num2 = 1;
		Transform parent = transform;
		while (parent != null)
		{
			num += parent.GetSiblingIndex() * num2;
			num2 *= 100;
			parent = parent.parent;
			if (num2 >= 100000000)
			{
				break;
			}
		}
		return num;
	}

	private void MMFGBBMAFHB()
	{
		if (string.IsNullOrEmpty(_proxyGuid))
		{
			_proxyGuid = Guid.NewGuid().ToString("N");
		}
	}

	private static Vector2 BCGNJKEFKJK(Vector2 MICLJJNHJEA)
	{
		MICLJJNHJEA = PNPGNJCKMDE(MICLJJNHJEA, new Vector2(500f, 200f));
		MICLJJNHJEA.x = Mathf.Max(0.001f, MICLJJNHJEA.x);
		MICLJJNHJEA.y = Mathf.Max(0.001f, MICLJJNHJEA.y);
		return MICLJJNHJEA;
	}

	[CompilerGenerated]
	private float LMIIBGBNMGL(Vector2 DKPHFKJDENC, bool KMNOOKPEMEK, ref MALNLAMIBCB P_2)
	{
		float num = (KMNOOKPEMEK ? DKPHFKJDENC.x : DKPHFKJDENC.y);
		if (backgroundScaleMode == EDNLMNICIBA.Tiled)
		{
			float num2 = (KMNOOKPEMEK ? backgroundTiling.x : backgroundTiling.y);
			return (KMNOOKPEMEK ? backgroundOffset.x : backgroundOffset.y) + num * num2;
		}
		return num;
	}

	private void OnDisable()
	{
		if (BDFEEPIPAGE)
		{
			HMGCLKPKLOA.GCOIBHGFMOC(_proxyGuid);
			BDFEEPIPAGE = false;
		}
	}

	private float FEFJMMEBLCL()
	{
		if (useFontMaterialGradientScale && fontAsset != null && fontAsset.material != null && fontAsset.material.HasProperty("_GradientScale"))
		{
			return Mathf.Max(1f, fontAsset.material.GetFloat("_GradientScale"));
		}
		if (useFontMaterialGradientScale && fontAsset != null)
		{
			return Mathf.Max(1f, (float)fontAsset.atlasPadding + 1f);
		}
		return Mathf.Max(1f, gradientScale);
	}

	public void IPIBIIHEAHI(Vector2 MKEMAJFGGCH, bool LDMHEHEFKNL = true)
	{
		backgroundNormalOffset = PNPGNJCKMDE(MKEMAJFGGCH, Vector2.zero);
		BENJEHHLLME(LDMHEHEFKNL);
	}

	public void KOGHLJMGJFH(Vector2 KKBEHPNKOGD, bool LDMHEHEFKNL = true)
	{
		backgroundNormalTiling = PNPGNJCKMDE(KKBEHPNKOGD, Vector2.one);
		BENJEHHLLME(LDMHEHEFKNL);
	}

	public void OAJCAJNPDBO()
	{
		MMFGBBMAFHB();
		IEIKDDPIDPJ();
		FMKGPKBPBFD();
		KMJLONAOCHM();
		JHJIKENAMHC();
		GNEFHFAHMBP();
	}

	private Vector2 DENPIJKHEBO(Vector2 BNIHIAAGNFP, Vector2 PFJOGAIDIHP)
	{
		float num = Mathf.Max(0.001f, PFJOGAIDIHP.x - BNIHIAAGNFP.x);
		float num2 = Mathf.Max(0.001f, PFJOGAIDIHP.y - BNIHIAAGNFP.y);
		return new Vector2((backgroundSize.x > 0.001f) ? backgroundSize.x : num, (backgroundSize.y > 0.001f) ? backgroundSize.y : num2);
	}

	public void KOAKFPLFLMM(Vector4 LIAJHOKAFPH, Vector2 BBLALICCPCO, bool KDMNEBHMEGH = true)
	{
		backgroundLayoutMode = HLNPNMADOJE.FitVisibleText;
		backgroundAutoPadding = LIAJHOKAFPH;
		backgroundLocalOffset = BBLALICCPCO;
		BENJEHHLLME(KDMNEBHMEGH);
	}

	public void IJIJGBMPMPL(float NMCAOBJAOHI, bool KDMNEBHMEGH = true)
	{
		backgroundShadowSoftness = Mathf.Clamp(NMCAOBJAOHI, 0f, 3f);
		BENJEHHLLME(KDMNEBHMEGH);
	}

	public void ANPGGCIAAEC(Color DEMILDDLMBN, Vector2 MKEMAJFGGCH, float NMCAOBJAOHI, bool KDMNEBHMEGH = true)
	{
		enableBackgroundShadow = true;
		backgroundShadowColor = DEMILDDLMBN;
		backgroundShadowOffset = IGADGGEKHLO(PNPGNJCKMDE(MKEMAJFGGCH, new Vector2(1f, -1f)));
		backgroundShadowSoftness = Mathf.Clamp(NMCAOBJAOHI, 0f, 3f);
		BENJEHHLLME(KDMNEBHMEGH);
	}

	private void HBMKHJPNFGG(Vector2 ALJPIMJAHJN, Vector2 LILCDODGPNH, float BIGCEEPFFOO)
	{
		Vector4 iMBDBDFDNLH = borderBorderPixels / Mathf.Max(0.1f, borderPixelsPerUnit);
		Vector4 vector = GBMDDDLFAAJ(iMBDBDFDNLH, ALJPIMJAHJN, LILCDODGPNH);
		Vector2 vector2 = new Vector2(ALJPIMJAHJN.x + vector.x, ALJPIMJAHJN.y + vector.w);
		Vector2 vector3 = new Vector2(LILCDODGPNH.x - vector.y, LILCDODGPNH.y - vector.z);
		PLKHDBDHEOK(new Vector2(ALJPIMJAHJN.x, vector3.y), new Vector2(LILCDODGPNH.x, LILCDODGPNH.y), new Vector2(0f, 0.66f), new Vector2(1f, 1f), borderColor, 2f, borderGridCellSize, BIGCEEPFFOO, ALJPIMJAHJN, LILCDODGPNH);
		PLKHDBDHEOK(new Vector2(ALJPIMJAHJN.x, ALJPIMJAHJN.y), new Vector2(LILCDODGPNH.x, vector2.y), new Vector2(0f, 0f), new Vector2(1f, 0.33f), borderColor, 2f, borderGridCellSize, BIGCEEPFFOO, ALJPIMJAHJN, LILCDODGPNH);
		PLKHDBDHEOK(new Vector2(ALJPIMJAHJN.x, vector2.y), new Vector2(vector2.x, vector3.y), new Vector2(0f, 0.33f), new Vector2(0.33f, 0.66f), borderColor, 2f, borderGridCellSize, BIGCEEPFFOO, ALJPIMJAHJN, LILCDODGPNH);
		PLKHDBDHEOK(new Vector2(vector3.x, vector2.y), new Vector2(LILCDODGPNH.x, vector3.y), new Vector2(0.66f, 0.33f), new Vector2(1f, 0.66f), borderColor, 2f, borderGridCellSize, BIGCEEPFFOO, ALJPIMJAHJN, LILCDODGPNH);
	}

	public void EBANNFHGPBD(Texture AOADCNPBNJH, EDNLMNICIBA KJPKCGNIBIO, Vector2 KKBEHPNKOGD, Vector2 MKEMAJFGGCH, bool KDMNEBHMEGH = true)
	{
		backgroundTexture = AOADCNPBNJH;
		backgroundScaleMode = KJPKCGNIBIO;
		backgroundTiling = KKBEHPNKOGD;
		backgroundOffset = MKEMAJFGGCH;
		BENJEHHLLME(KDMNEBHMEGH);
	}

	private void HOJNDOBKKGL()
	{
		if (GFODHDLNLKL != null)
		{
			GFODHDLNLKL.Clear();
		}
	}

	public void EBANNFHGPBD(Texture AOADCNPBNJH, bool KDMNEBHMEGH = true)
	{
		backgroundTexture = AOADCNPBNJH;
		BENJEHHLLME(KDMNEBHMEGH);
	}

	public void ANPGGCIAAEC(Color DEMILDDLMBN, float AIJEGINEDJP, float FFEENLBCEIF, bool KDMNEBHMEGH = true)
	{
		ANPGGCIAAEC(DEMILDDLMBN, new Vector2(AIJEGINEDJP, FFEENLBCEIF), backgroundShadowSoftness, KDMNEBHMEGH);
	}

	public void EFLJKAJNFBP(Texture2D DILHEKEBCLG, float NCMMMMHDMNN, bool LDMHEHEFKNL = true)
	{
		backgroundNormalMap = DILHEKEBCLG;
		backgroundNormalStrength = Mathf.Clamp01(NCMMMMHDMNN);
		BENJEHHLLME(LDMHEHEFKNL);
	}

	private void Awake()
	{
		MMFGBBMAFHB();
		FMKGPKBPBFD();
	}

	public void CICBKNHBIJL()
	{
		FFBODONHIOJ(CKKPJGNGAEE: true);
	}

	public void EFLJKAJNFBP(Texture2D DILHEKEBCLG, float NCMMMMHDMNN, Vector2 KKBEHPNKOGD, Vector2 MKEMAJFGGCH, bool LDMHEHEFKNL = true)
	{
		backgroundNormalMap = DILHEKEBCLG;
		backgroundNormalStrength = Mathf.Clamp01(NCMMMMHDMNN);
		backgroundNormalTiling = PNPGNJCKMDE(KKBEHPNKOGD, Vector2.one);
		backgroundNormalOffset = PNPGNJCKMDE(MKEMAJFGGCH, Vector2.zero);
		BENJEHHLLME(LDMHEHEFKNL);
	}

	public void NPKMCDDGIOF(bool IMBDBDFDNLH, bool KDMNEBHMEGH = true)
	{
		backgroundPreserveAspect = IMBDBDFDNLH;
		if (IMBDBDFDNLH)
		{
			JMBGAIJGAKD();
		}
		BENJEHHLLME(KDMNEBHMEGH);
	}

	public void HKGAMLFGGOG(Vector2 MKEMAJFGGCH, bool KDMNEBHMEGH = true)
	{
		textLocalOffset = MKEMAJFGGCH;
		BENJEHHLLME(KDMNEBHMEGH);
	}

	private void JMBGAIJGAKD()
	{
		if (!(backgroundTexture == null))
		{
			float b = (float)backgroundTexture.width / Mathf.Max(1f, backgroundTexture.height);
			backgroundSize = BCGNJKEFKJK(backgroundSize);
			backgroundSize.y = Mathf.Max(0.001f, backgroundSize.x / Mathf.Max(0.0001f, b));
		}
	}

	private void KCAIPCNPPKF()
	{
		GFODHDLNLKL.Clear();
		GFODHDLNLKL.SetVertices(MFBNDOAHOLD);
		GFODHDLNLKL.SetTriangles(BGDOIFLOACF, 0);
		GFODHDLNLKL.SetUVs(0, GONCLIKAIPJ);
		GFODHDLNLKL.SetUVs(1, EMOPDPJGAIB);
		GFODHDLNLKL.SetUVs(2, FLNKIOJGBMH);
		GFODHDLNLKL.SetUVs(3, IDKDPGCDKOK);
		GFODHDLNLKL.SetColors(OGKIIJPKJMO);
		GFODHDLNLKL.SetNormals(JCDDHEABMLC);
		GFODHDLNLKL.RecalculateBounds();
		Bounds bounds = GFODHDLNLKL.bounds;
		bounds.Expand(0.01f);
		GFODHDLNLKL.bounds = bounds;
	}

	private void PDOFEJENLAA(TMP_TextInfo KDACCEAFDON, Vector2 BNIHIAAGNFP, Vector2 PFJOGAIDIHP, Vector2 GMMNBENMCFN, Vector2 DBMBAOPLLIN, out Vector2 LGEPBKHALJL, out Vector2 PHMKHIHBDGF)
	{
		switch (backgroundLayoutMode)
		{
		case HLNPNMADOJE.CustomRect:
		{
			Vector2 vector = new Vector2(Mathf.Lerp(BNIHIAAGNFP.x, PFJOGAIDIHP.x, backgroundAnchor.x), Mathf.Lerp(BNIHIAAGNFP.y, PFJOGAIDIHP.y, backgroundAnchor.y));
			Vector2 vector2 = DENPIJKHEBO(BNIHIAAGNFP, PFJOGAIDIHP);
			LGEPBKHALJL = vector + backgroundLocalOffset - new Vector2(vector2.x * backgroundPivot.x, vector2.y * backgroundPivot.y);
			PHMKHIHBDGF = LGEPBKHALJL + vector2;
			return;
		}
		case HLNPNMADOJE.FitVisibleText:
		{
			if (KJLCJDACEDD(KDACCEAFDON, GMMNBENMCFN, DBMBAOPLLIN, out var AHODKMPDNEP, out var HIDMHKCBMGC))
			{
				LGEPBKHALJL = new Vector2(AHODKMPDNEP.x - backgroundAutoPadding.x, AHODKMPDNEP.y - backgroundAutoPadding.w) + backgroundLocalOffset;
				PHMKHIHBDGF = new Vector2(HIDMHKCBMGC.x + backgroundAutoPadding.y, HIDMHKCBMGC.y + backgroundAutoPadding.z) + backgroundLocalOffset;
				KNBEOOHLOBO(ref LGEPBKHALJL, ref PHMKHIHBDGF, 0.001f);
				return;
			}
			break;
		}
		}
		LGEPBKHALJL = BNIHIAAGNFP + backgroundLocalOffset;
		PHMKHIHBDGF = PFJOGAIDIHP + backgroundLocalOffset;
		KNBEOOHLOBO(ref LGEPBKHALJL, ref PHMKHIHBDGF, 0.001f);
	}

	private void FMKGPKBPBFD()
	{
		FJFJAOFCPHN = GetComponent<MeshFilter>();
		KHGBLHKHELF = GetComponent<MeshRenderer>();
		if (GFODHDLNLKL == null)
		{
			GFODHDLNLKL = new Mesh
			{
				name = "RF_WorldTextMesh_Runtime",
				hideFlags = HideFlags.HideAndDontSave
			};
			GFODHDLNLKL.indexFormat = IndexFormat.UInt32;
			GFODHDLNLKL.MarkDynamic();
		}
		FJFJAOFCPHN.sharedMesh = GFODHDLNLKL;
	}

	private void KNBEOOHLOBO(ref Vector2 AHODKMPDNEP, ref Vector2 HIDMHKCBMGC, float JHIKIJJLLOP)
	{
		if (HIDMHKCBMGC.x - AHODKMPDNEP.x < JHIKIJJLLOP)
		{
			float num = (AHODKMPDNEP.x + HIDMHKCBMGC.x) * 0.5f;
			AHODKMPDNEP.x = num - JHIKIJJLLOP * 0.5f;
			HIDMHKCBMGC.x = num + JHIKIJJLLOP * 0.5f;
		}
		if (HIDMHKCBMGC.y - AHODKMPDNEP.y < JHIKIJJLLOP)
		{
			float num2 = (AHODKMPDNEP.y + HIDMHKCBMGC.y) * 0.5f;
			AHODKMPDNEP.y = num2 - JHIKIJJLLOP * 0.5f;
			HIDMHKCBMGC.y = num2 + JHIKIJJLLOP * 0.5f;
		}
	}

	public void MEEHJEHFAIL(HLNPNMADOJE GDOKHMHOCKH, bool KDMNEBHMEGH = true)
	{
		backgroundLayoutMode = GDOKHMHOCKH;
		BENJEHHLLME(KDMNEBHMEGH);
	}

	public void NHJFIEKPKNN(float FGCMPAFPBJP, float KLCPEBDGJAM, bool BDNGCBLHCKO = false, bool KDMNEBHMEGH = true)
	{
		NHJFIEKPKNN(new Vector2(FGCMPAFPBJP, KLCPEBDGJAM), BDNGCBLHCKO, KDMNEBHMEGH);
	}

	private void KDNIJAACNHB(KLOIBMDMOJO GMOGFCAGFOH)
	{
		if (GMOGFCAGFOH != null && GMOGFCAGFOH.CAEJPILLHOL.Count != 0)
		{
			int count = MFBNDOAHOLD.Count;
			MFBNDOAHOLD.AddRange(GMOGFCAGFOH.CAEJPILLHOL);
			GONCLIKAIPJ.AddRange(GMOGFCAGFOH.MDKFJJMAGIE);
			EMOPDPJGAIB.AddRange(GMOGFCAGFOH.GCPAGCMHBJC);
			FLNKIOJGBMH.AddRange(GMOGFCAGFOH.NIIGCJIMPPJ);
			IDKDPGCDKOK.AddRange(GMOGFCAGFOH.FCMGNAGKNPB);
			OGKIIJPKJMO.AddRange(GMOGFCAGFOH.FCCBAOGFLFI);
			JCDDHEABMLC.AddRange(GMOGFCAGFOH.OGNKOHDOJLK);
			for (int i = 0; i < GMOGFCAGFOH.PIAHCADMAKO.Count; i++)
			{
				BGDOIFLOACF.Add(count + GMOGFCAGFOH.PIAHCADMAKO.get_Item(i));
			}
		}
	}

	private void JLDOGDMJDPO(Vector2 ALJPIMJAHJN, Vector2 LILCDODGPNH, float BIGCEEPFFOO)
	{
		Vector4 iMBDBDFDNLH = borderBorderPixels / Mathf.Max(0.1f, borderPixelsPerUnit);
		Vector4 vector = GBMDDDLFAAJ(iMBDBDFDNLH, ALJPIMJAHJN, LILCDODGPNH);
		Vector2 vector2 = new Vector2(ALJPIMJAHJN.x + vector.x, ALJPIMJAHJN.y + vector.w);
		Vector2 vector3 = new Vector2(LILCDODGPNH.x - vector.y, LILCDODGPNH.y - vector.z);
		PLKHDBDHEOK(new Vector2(ALJPIMJAHJN.x, vector3.y), new Vector2(LILCDODGPNH.x, LILCDODGPNH.y), borderOffset, borderOffset + borderTiling, borderColor, 2f, borderGridCellSize, BIGCEEPFFOO, ALJPIMJAHJN, LILCDODGPNH);
		PLKHDBDHEOK(new Vector2(ALJPIMJAHJN.x, ALJPIMJAHJN.y), new Vector2(LILCDODGPNH.x, vector2.y), borderOffset, borderOffset + borderTiling, borderColor, 2f, borderGridCellSize, BIGCEEPFFOO, ALJPIMJAHJN, LILCDODGPNH);
		PLKHDBDHEOK(new Vector2(ALJPIMJAHJN.x, vector2.y), new Vector2(vector2.x, vector3.y), borderOffset, borderOffset + borderTiling, borderColor, 2f, borderGridCellSize, BIGCEEPFFOO, ALJPIMJAHJN, LILCDODGPNH);
		PLKHDBDHEOK(new Vector2(vector3.x, vector2.y), new Vector2(LILCDODGPNH.x, vector3.y), borderOffset, borderOffset + borderTiling, borderColor, 2f, borderGridCellSize, BIGCEEPFFOO, ALJPIMJAHJN, LILCDODGPNH);
	}

	public void CLCBEFOGKPO(Texture AOADCNPBNJH, Texture2D DILHEKEBCLG, bool KDMNEBHMEGH = true)
	{
		backgroundTexture = AOADCNPBNJH;
		backgroundNormalMap = DILHEKEBCLG;
		BENJEHHLLME(KDMNEBHMEGH);
	}

	private void MLGMAIAEAEB(KLOIBMDMOJO GMOGFCAGFOH, int BJGKMFKJAGG, int IGLMCBLHGAB, int BBNJNCPKOOC)
	{
		if (!(Vector3.Angle(GMOGFCAGFOH.OGNKOHDOJLK.get_Item(BJGKMFKJAGG), GMOGFCAGFOH.OGNKOHDOJLK.get_Item(IGLMCBLHGAB)) > maxNormalAngle) && !(Vector3.Angle(GMOGFCAGFOH.OGNKOHDOJLK.get_Item(IGLMCBLHGAB), GMOGFCAGFOH.OGNKOHDOJLK.get_Item(BBNJNCPKOOC)) > maxNormalAngle) && !(Vector3.Angle(GMOGFCAGFOH.OGNKOHDOJLK.get_Item(BJGKMFKJAGG), GMOGFCAGFOH.OGNKOHDOJLK.get_Item(BBNJNCPKOOC)) > maxNormalAngle))
		{
			GMOGFCAGFOH.PIAHCADMAKO.Add(BJGKMFKJAGG);
			GMOGFCAGFOH.PIAHCADMAKO.Add(IGLMCBLHGAB);
			GMOGFCAGFOH.PIAHCADMAKO.Add(BBNJNCPKOOC);
		}
	}

	private void KCKDDIFBIHN(List<Vector2> LJOKKHADJFE, float AIGPCIFFGPA, float MNCIHFEMHCM, Color DEMILDDLMBN, float PODHPEJJGIK, Vector2 HAGDAHKJOJI, Vector2 OEFBNFMPJCJ)
	{
		MALNLAMIBCB mALNLAMIBCB = default;
		mALNLAMIBCB._003C_003E4__this = this;
		mALNLAMIBCB.rectMin = HAGDAHKJOJI;
		mALNLAMIBCB.rectMax = OEFBNFMPJCJ;
		if (LJOKKHADJFE == null || LJOKKHADJFE.Count < 2)
		{
			return;
		}
		KLOIBMDMOJO kLOIBMDMOJO = new KLOIBMDMOJO();
		int num = LJOKKHADJFE.Count;
		if ((LJOKKHADJFE.get_Item(0) - LJOKKHADJFE.get_Item(num - 1)).sqrMagnitude < 0.0001f)
		{
			num--;
		}
		for (int i = 0; i < num; i++)
		{
			Vector2 vector = LJOKKHADJFE.get_Item(i);
			Vector2 vector2 = LJOKKHADJFE.get_Item((i + 1) % num);
			HPLCPJJJBCK hPLCPJJJBCK = OBJIGPDGNJL(new Vector3(vector.x, vector.y, 0f), AIGPCIFFGPA);
			HPLCPJJJBCK hPLCPJJJBCK2 = OBJIGPDGNJL(new Vector3(vector.x, vector.y, 0f), MNCIHFEMHCM);
			HPLCPJJJBCK hPLCPJJJBCK3 = OBJIGPDGNJL(new Vector3(vector2.x, vector2.y, 0f), AIGPCIFFGPA);
			HPLCPJJJBCK hPLCPJJJBCK4 = OBJIGPDGNJL(new Vector3(vector2.x, vector2.y, 0f), MNCIHFEMHCM);
			Vector2 vector3 = IIMABJKBNFC(hPLCPJJJBCK.JIHAKLJLEHM, ref mALNLAMIBCB);
			Vector2 vector4 = IIMABJKBNFC(hPLCPJJJBCK3.JIHAKLJLEHM, ref mALNLAMIBCB);
			Vector2 vector5 = vector4 - vector3;
			bool kMNOOKPEMEK = Mathf.Abs(vector5.x) >= Mathf.Abs(vector5.y);
			float x = LMIIBGBNMGL(vector3, kMNOOKPEMEK, ref mALNLAMIBCB);
			float x2 = LMIIBGBNMGL(vector4, kMNOOKPEMEK, ref mALNLAMIBCB);
			int count = kLOIBMDMOJO.CAEJPILLHOL.Count;
			kLOIBMDMOJO.CAEJPILLHOL.Add(hPLCPJJJBCK.JIHAKLJLEHM);
			kLOIBMDMOJO.CAEJPILLHOL.Add(hPLCPJJJBCK2.JIHAKLJLEHM);
			kLOIBMDMOJO.CAEJPILLHOL.Add(hPLCPJJJBCK3.JIHAKLJLEHM);
			kLOIBMDMOJO.CAEJPILLHOL.Add(hPLCPJJJBCK4.JIHAKLJLEHM);
			kLOIBMDMOJO.MDKFJJMAGIE.Add(new Vector4(x, 1f, vector3.x, vector3.y));
			kLOIBMDMOJO.MDKFJJMAGIE.Add(new Vector4(x, 0f, vector3.x, vector3.y));
			kLOIBMDMOJO.MDKFJJMAGIE.Add(new Vector4(x2, 1f, vector4.x, vector4.y));
			kLOIBMDMOJO.MDKFJJMAGIE.Add(new Vector4(x2, 0f, vector4.x, vector4.y));
			for (int j = 0; j < 4; j++)
			{
				kLOIBMDMOJO.GCPAGCMHBJC.Add(Vector4.zero);
				kLOIBMDMOJO.NIIGCJIMPPJ.Add(new Vector4(0f, 0f, PODHPEJJGIK, 0f));
				kLOIBMDMOJO.FCMGNAGKNPB.Add(Vector4.zero);
				kLOIBMDMOJO.FCCBAOGFLFI.Add(DEMILDDLMBN);
			}
			Vector3 rhs = hPLCPJJJBCK3.JIHAKLJLEHM - hPLCPJJJBCK.JIHAKLJLEHM;
			Vector3 item = Vector3.Cross(hPLCPJJJBCK2.JIHAKLJLEHM - hPLCPJJJBCK.JIHAKLJLEHM, rhs).normalized;
			if (item.sqrMagnitude < 0.0001f)
			{
				item = Vector3.back;
			}
			kLOIBMDMOJO.OGNKOHDOJLK.Add(item);
			kLOIBMDMOJO.OGNKOHDOJLK.Add(item);
			kLOIBMDMOJO.OGNKOHDOJLK.Add(item);
			kLOIBMDMOJO.OGNKOHDOJLK.Add(item);
			kLOIBMDMOJO.PIAHCADMAKO.Add(count);
			kLOIBMDMOJO.PIAHCADMAKO.Add(count + 1);
			kLOIBMDMOJO.PIAHCADMAKO.Add(count + 2);
			kLOIBMDMOJO.PIAHCADMAKO.Add(count + 2);
			kLOIBMDMOJO.PIAHCADMAKO.Add(count + 1);
			kLOIBMDMOJO.PIAHCADMAKO.Add(count + 3);
		}
		KDNIJAACNHB(kLOIBMDMOJO);
	}

	public void ANPGGCIAAEC(Color DEMILDDLMBN, Vector2 MKEMAJFGGCH, bool KDMNEBHMEGH = true)
	{
		ANPGGCIAAEC(DEMILDDLMBN, MKEMAJFGGCH, backgroundShadowSoftness, KDMNEBHMEGH);
	}

	private void OnDestroy()
	{
		if (BDFEEPIPAGE)
		{
			HMGCLKPKLOA.GCOIBHGFMOC(_proxyGuid);
			BDFEEPIPAGE = false;
		}
		CMEMEGAHKJE(GFODHDLNLKL);
		CMEMEGAHKJE(JFHODMIFPNM);
	}

	public void APNGOKOPEDD()
	{
		FMKGPKBPBFD();
		KMJLONAOCHM();
		JHJIKENAMHC();
	}

	[CompilerGenerated]
	private Vector2 IIMABJKBNFC(Vector3 AMKCLACEABL, ref MALNLAMIBCB P_1)
	{
		return HCHEFJJFIKH(AMKCLACEABL, P_1.rectMin, P_1.rectMax);
	}

	private void IEIKDDPIDPJ()
	{
		Shader shader = HKCGPGHMHBN();
		if (shader != null && (this.shader == null || this.shader.name != "RF/World Text Mesh"))
		{
			this.shader = shader;
		}
	}

	private static void CMEMEGAHKJE(UnityEngine.Object BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ != null)
		{
			UnityEngine.Object.Destroy(BPNAMLNEDMJ);
		}
	}

	public void ANPGGCIAAEC(Color DEMILDDLMBN, float AIJEGINEDJP, float FFEENLBCEIF, float NMCAOBJAOHI, bool KDMNEBHMEGH = true)
	{
		ANPGGCIAAEC(DEMILDDLMBN, new Vector2(AIJEGINEDJP, FFEENLBCEIF), NMCAOBJAOHI, KDMNEBHMEGH);
	}

	private void PLKHDBDHEOK(Vector2 AHODKMPDNEP, Vector2 HIDMHKCBMGC, Vector2 IKGGMKDGOCF, Vector2 ANOOCBKCMPL, Color DEMILDDLMBN, float PAPJDGEPNMB, float IBAGNFOHOND, float MKEMAJFGGCH, Vector2? KKBPJFJDFHM = null, Vector2? HPBOMJDEADA = null)
	{
		Vector3 pFPJKCMKGNC = new Vector3(AHODKMPDNEP.x, AHODKMPDNEP.y, 0f);
		Vector3 dCHINAKJAFD = new Vector3(AHODKMPDNEP.x, HIDMHKCBMGC.y, 0f);
		Vector3 nHFMCHKINND = new Vector3(HIDMHKCBMGC.x, HIDMHKCBMGC.y, 0f);
		Vector3 dGLFBLJMNOE = new Vector3(HIDMHKCBMGC.x, AHODKMPDNEP.y, 0f);
		Vector2 nNCPANEGANE = new Vector2(IKGGMKDGOCF.x, IKGGMKDGOCF.y);
		Vector2 fKFMJAFNONN = new Vector2(IKGGMKDGOCF.x, ANOOCBKCMPL.y);
		Vector2 oJNHNBOHPCN = new Vector2(ANOOCBKCMPL.x, ANOOCBKCMPL.y);
		Vector2 cKFLKOMODNG = new Vector2(ANOOCBKCMPL.x, IKGGMKDGOCF.y);
		Vector2 hAGDAHKJOJI = KKBPJFJDFHM ?? AHODKMPDNEP;
		Vector2 oEFBNFMPJCJ = HPBOMJDEADA ?? HIDMHKCBMGC;
		KDNIJAACNHB(NOELDGAFHJE(pFPJKCMKGNC, dCHINAKJAFD, nHFMCHKINND, dGLFBLJMNOE, nNCPANEGANE, fKFMJAFNONN, oJNHNBOHPCN, cKFLKOMODNG, DEMILDDLMBN, DEMILDDLMBN, DEMILDDLMBN, DEMILDDLMBN, PAPJDGEPNMB, 0, IBAGNFOHOND, MKEMAJFGGCH, hAGDAHKJOJI, oEFBNFMPJCJ));
	}

	private void COPHJIDHNFM(Vector2 HAGDAHKJOJI, Vector2 OEFBNFMPJCJ)
	{
		if (enableBackgroundShadow)
		{
			NAGHPJCLJAA(HAGDAHKJOJI, OEFBNFMPJCJ);
		}
		if (enableBackgroundThickness && backgroundThickness > 0.001f)
		{
			float aIGPCIFFGPA = surfaceOffset;
			float num = surfaceOffset - backgroundThickness;
			List<Vector2> lJOKKHADJFE = CLINOJNDKFE(HAGDAHKJOJI, OEFBNFMPJCJ, backgroundCornerRadius, backgroundCornerSegments);
			LNAAMMPPDKA(HAGDAHKJOJI, OEFBNFMPJCJ, num, 7f, HCBPJENGBJG: true);
			KCKDDIFBIHN(lJOKKHADJFE, aIGPCIFFGPA, num, backgroundColor, 6f, HAGDAHKJOJI, OEFBNFMPJCJ);
		}
		LNAAMMPPDKA(HAGDAHKJOJI, OEFBNFMPJCJ, surfaceOffset, 0f, HCBPJENGBJG: false);
	}

	public void EFLJKAJNFBP(Texture2D DILHEKEBCLG, bool LDMHEHEFKNL = true)
	{
		backgroundNormalMap = DILHEKEBCLG;
		BENJEHHLLME(LDMHEHEFKNL);
	}

	private bool KJLCJDACEDD(TMP_TextInfo KDACCEAFDON, Vector2 HAGDAHKJOJI, Vector2 OEFBNFMPJCJ, out Vector2 AHODKMPDNEP, out Vector2 HIDMHKCBMGC)
	{
		AHODKMPDNEP = new Vector2(float.PositiveInfinity, float.PositiveInfinity);
		HIDMHKCBMGC = new Vector2(float.NegativeInfinity, float.NegativeInfinity);
		if (KDACCEAFDON == null || KDACCEAFDON.characterInfo == null || KDACCEAFDON.meshInfo == null)
		{
			return false;
		}
		Vector2 vector = (HAGDAHKJOJI + OEFBNFMPJCJ) * 0.5f;
		bool result = false;
		for (int i = 0; i < KDACCEAFDON.characterCount; i++)
		{
			TMP_CharacterInfo tMP_CharacterInfo = KDACCEAFDON.characterInfo[i];
			if (!tMP_CharacterInfo.isVisible)
			{
				continue;
			}
			int materialReferenceIndex = tMP_CharacterInfo.materialReferenceIndex;
			int vertexIndex = tMP_CharacterInfo.vertexIndex;
			if (materialReferenceIndex < 0 || materialReferenceIndex >= KDACCEAFDON.meshInfo.Length)
			{
				continue;
			}
			TMP_MeshInfo tMP_MeshInfo = KDACCEAFDON.meshInfo[materialReferenceIndex];
			if (tMP_MeshInfo.vertices != null && vertexIndex >= 0 && vertexIndex + 3 < tMP_MeshInfo.vertices.Length)
			{
				for (int j = 0; j < 4; j++)
				{
					Vector3 vector2 = tMP_MeshInfo.vertices[vertexIndex + j] * textScaleMultiplier + (Vector3)vector;
					AHODKMPDNEP.x = Mathf.Min(AHODKMPDNEP.x, vector2.x);
					AHODKMPDNEP.y = Mathf.Min(AHODKMPDNEP.y, vector2.y);
					HIDMHKCBMGC.x = Mathf.Max(HIDMHKCBMGC.x, vector2.x);
					HIDMHKCBMGC.y = Mathf.Max(HIDMHKCBMGC.y, vector2.y);
					result = true;
				}
			}
		}
		return result;
	}

	private void NAGHPJCLJAA(Vector2 HAGDAHKJOJI, Vector2 OEFBNFMPJCJ)
	{
		Vector2 vector = IGADGGEKHLO(PNPGNJCKMDE(backgroundShadowOffset, new Vector2(1f, -1f)));
		Vector2 vector2 = HAGDAHKJOJI + vector;
		Vector2 vector3 = OEFBNFMPJCJ + vector;
		float num = Mathf.Max(0.001f, textSurfaceOffsetExtra * 0.35f);
		float mKEMAJFGGCH = ((enableBackgroundThickness && backgroundThickness > 0.001f) ? (surfaceOffset - backgroundThickness - num) : (surfaceOffset - num));
		if (backgroundScaleMode == EDNLMNICIBA.NineSliced)
		{
			PBHBLELIGPF(vector2, vector3, backgroundTexture, backgroundBorderPixels, backgroundPixelsPerUnit, backgroundShadowColor, 8f, backgroundGridCellSize, mKEMAJFGGCH, drawBackgroundNineSliceCenter);
		}
		else if (backgroundScaleMode == EDNLMNICIBA.Tiled)
		{
			PLKHDBDHEOK(vector2, vector3, backgroundOffset, backgroundOffset + backgroundTiling, backgroundShadowColor, 8f, backgroundGridCellSize, mKEMAJFGGCH, vector2, vector3);
		}
		else
		{
			PLKHDBDHEOK(vector2, vector3, Vector2.zero, Vector2.one, backgroundShadowColor, 8f, backgroundGridCellSize, mKEMAJFGGCH, vector2, vector3);
		}
	}

	public void FEAJKOKNPNO(bool KDMNEBHMEGH = true)
	{
		if (!(backgroundTexture == null))
		{
			backgroundLayoutMode = HLNPNMADOJE.CustomRect;
			float num = Mathf.Max(0.1f, backgroundPixelsPerUnit);
			backgroundSize = new Vector2(Mathf.Max(0.001f, (float)backgroundTexture.width / num), Mathf.Max(0.001f, (float)backgroundTexture.height / num));
			BENJEHHLLME(KDMNEBHMEGH);
		}
	}

	private Shader LGJPFHACACE()
	{
		Shader shader = this.shader;
		if (shader == null || shader.name != "RF/World Text Mesh")
		{
			shader = HKCGPGHMHBN();
			if (shader != null)
			{
				this.shader = shader;
			}
		}
		if (shader == null)
		{
			Debug.LogError("[RF_WorldTextMesh] 找不到 Shader：RF/World Text Mesh。请确认 RF_WorldTextMesh.shader 已导入，且 Shader 名称没有被改掉。", this);
		}
		return shader;
	}

	public void ANPGGCIAAEC(bool DOPNDNCHIAB, bool KDMNEBHMEGH = true)
	{
		enableBackgroundShadow = DOPNDNCHIAB;
		BENJEHHLLME(KDMNEBHMEGH);
	}

	public void CLCBEFOGKPO(Texture AOADCNPBNJH, Texture2D DILHEKEBCLG, float NCMMMMHDMNN, bool KDMNEBHMEGH = true)
	{
		backgroundTexture = AOADCNPBNJH;
		backgroundNormalMap = DILHEKEBCLG;
		backgroundNormalStrength = Mathf.Clamp01(NCMMMMHDMNN);
		BENJEHHLLME(KDMNEBHMEGH);
	}

	private HPLCPJJJBCK OBJIGPDGNJL(Vector3 AMKCLACEABL, float MKEMAJFGGCH)
	{
		if (projectionMode != PCFGJJMKGPD.GroundProjected)
		{
			return new HPLCPJJJBCK
			{
				JIHAKLJLEHM = new Vector3(AMKCLACEABL.x, AMKCLACEABL.y, AMKCLACEABL.z - MKEMAJFGGCH),
				EDMLKCMJGCP = Vector3.back,
				LOILLEENKPO = true
			};
		}
		Vector3 position = new Vector3(AMKCLACEABL.x, 0f, AMKCLACEABL.y);
		Vector3 vector = transform.TransformPoint(position);
		if (Physics.Raycast(vector + Vector3.up * raycastHeight, Vector3.down, out var hitInfo, raycastHeight * 2f, groundMask, QueryTriggerInteraction.Ignore))
		{
			return new HPLCPJJJBCK
			{
				JIHAKLJLEHM = transform.InverseTransformPoint(hitInfo.point + hitInfo.normal * MKEMAJFGGCH),
				EDMLKCMJGCP = transform.InverseTransformDirection(hitInfo.normal).normalized,
				LOILLEENKPO = true
			};
		}
		return new HPLCPJJJBCK
		{
			JIHAKLJLEHM = transform.InverseTransformPoint(vector + Vector3.up * MKEMAJFGGCH),
			EDMLKCMJGCP = transform.InverseTransformDirection(Vector3.up).normalized,
			LOILLEENKPO = false
		};
	}

	public void GPAHFGCPCKK(Color EPCMFJADIGC, bool KDMNEBHMEGH = true)
	{
		textColor = EPCMFJADIGC;
		if (KDMNEBHMEGH)
		{
			NJPPBCJBHCG();
		}
	}

	private List<Vector2> CLINOJNDKFE(Vector2 AHODKMPDNEP, Vector2 HIDMHKCBMGC, float KKLLNAOJDIL, int IHFJDBBJPDI)
	{
		List<Vector2> list = new List<Vector2>();
		float a = HIDMHKCBMGC.x - AHODKMPDNEP.x;
		float b = HIDMHKCBMGC.y - AHODKMPDNEP.y;
		KKLLNAOJDIL = Mathf.Clamp(KKLLNAOJDIL, 0f, Mathf.Min(a, b) * 0.5f);
		if (KKLLNAOJDIL <= 0.0001f)
		{
			list.Add(new Vector2(AHODKMPDNEP.x, HIDMHKCBMGC.y));
			list.Add(new Vector2(HIDMHKCBMGC.x, HIDMHKCBMGC.y));
			list.Add(new Vector2(HIDMHKCBMGC.x, AHODKMPDNEP.y));
			list.Add(new Vector2(AHODKMPDNEP.x, AHODKMPDNEP.y));
			list.Add(new Vector2(AHODKMPDNEP.x, HIDMHKCBMGC.y));
			return list;
		}
		Vector2 vector = new Vector2(AHODKMPDNEP.x + KKLLNAOJDIL, HIDMHKCBMGC.y - KKLLNAOJDIL);
		Vector2 vector2 = new Vector2(HIDMHKCBMGC.x - KKLLNAOJDIL, HIDMHKCBMGC.y - KKLLNAOJDIL);
		Vector2 vector3 = new Vector2(HIDMHKCBMGC.x - KKLLNAOJDIL, AHODKMPDNEP.y + KKLLNAOJDIL);
		Vector2 vector4 = new Vector2(AHODKMPDNEP.x + KKLLNAOJDIL, AHODKMPDNEP.y + KKLLNAOJDIL);
		for (int i = 0; i <= IHFJDBBJPDI; i++)
		{
			float f = Mathf.Lerp((float)Math.PI, (float)Math.PI / 2f, (float)i / (float)IHFJDBBJPDI);
			list.Add(vector + new Vector2(Mathf.Cos(f), Mathf.Sin(f)) * KKLLNAOJDIL);
		}
		for (int j = 0; j <= IHFJDBBJPDI; j++)
		{
			float f2 = Mathf.Lerp((float)Math.PI / 2f, 0f, (float)j / (float)IHFJDBBJPDI);
			list.Add(vector2 + new Vector2(Mathf.Cos(f2), Mathf.Sin(f2)) * KKLLNAOJDIL);
		}
		for (int k = 0; k <= IHFJDBBJPDI; k++)
		{
			float f3 = Mathf.Lerp((float)Math.PI * 2f, 4.712389f, (float)k / (float)IHFJDBBJPDI);
			list.Add(vector3 + new Vector2(Mathf.Cos(f3), Mathf.Sin(f3)) * KKLLNAOJDIL);
		}
		for (int l = 0; l <= IHFJDBBJPDI; l++)
		{
			float f4 = Mathf.Lerp(4.712389f, (float)Math.PI, (float)l / (float)IHFJDBBJPDI);
			list.Add(vector4 + new Vector2(Mathf.Cos(f4), Mathf.Sin(f4)) * KKLLNAOJDIL);
		}
		list.Add(list.get_Item(0));
		return list;
	}

	private void JHJIKENAMHC()
	{
		if (!(JFHODMIFPNM == null) && !(fontAsset == null))
		{
			JFHODMIFPNM.SetTexture(LHBEFKAHPMK, fontAsset.atlasTexture);
			JFHODMIFPNM.SetTexture(DIBOGDFDGOF, (backgroundTexture != null) ? backgroundTexture : Texture2D.whiteTexture);
			JFHODMIFPNM.SetTexture(HCINBBEAFDB, (borderTexture != null) ? borderTexture : Texture2D.whiteTexture);
			JFHODMIFPNM.SetTexture(KDFBPIDMCJJ, (backgroundNormalMap != null) ? backgroundNormalMap : Texture2D.normalTexture);
			JFHODMIFPNM.SetFloat(MOFNHOBNLIK, backgroundNormalStrength);
			JFHODMIFPNM.SetVector(LLKDEJDDCGA, new Vector4(backgroundNormalTiling.x, backgroundNormalTiling.y, backgroundNormalOffset.x, backgroundNormalOffset.y));
			JFHODMIFPNM.SetColor(ABACMHGHDDK, textColor);
			JFHODMIFPNM.SetColor(IBJMKKHIOCP, backgroundColor);
			JFHODMIFPNM.SetColor(MFICNHIJKKI, backgroundShadowColor);
			JFHODMIFPNM.SetFloat(EPHDKCFIICB, backgroundShadowSoftness);
			JFHODMIFPNM.SetColor(IOKOIJEGNPB, borderColor);
			JFHODMIFPNM.SetFloat(PCEMGOJMPJL, sdfDilate);
			JFHODMIFPNM.SetFloat(PCILCNBPNLL, alpha);
			JFHODMIFPNM.SetFloat(JMKBFHOOCOO, enableTextOutline ? 1f : 0f);
			JFHODMIFPNM.SetColor(LFOFBACDPPN, outlineColor);
			JFHODMIFPNM.SetFloat(PCNEMIGPCMB, outlineWidth);
			JFHODMIFPNM.SetFloat(OEBPDOAHKKP, FEFJMMEBLCL());
			JFHODMIFPNM.SetFloat(JDAOBACOIJI, enableUnderlay ? 1f : 0f);
			JFHODMIFPNM.SetColor(OKKPEELCPCN, underlayColor);
			JFHODMIFPNM.SetFloat(IJCEHAFDNDI, underlayDilate);
			JFHODMIFPNM.SetFloat(FGILMCBIDFH, underlaySoftness);
			JFHODMIFPNM.SetFloat(JCAGIDEAFPC, enableLighting ? 1f : 0f);
			JFHODMIFPNM.SetFloat(FCIDHJDJPIL, lightingInfluence);
			JFHODMIFPNM.SetFloat(AHMONCGOCOE, smoothness);
			JFHODMIFPNM.SetColor(OFEPCMHIDHP, specularColor);
			JFHODMIFPNM.SetTexture(IFJHJEFAKAB, (reflectionTexture != null) ? reflectionTexture : Texture2D.blackTexture);
			JFHODMIFPNM.SetFloat(BGOOACAGCHL, reflectionStrength);
			JFHODMIFPNM.SetFloat(AGIHDIHBLPI, enableSweep ? 1f : 0f);
			JFHODMIFPNM.SetTexture(JPGKFENJPEE, (sweepTexture != null) ? sweepTexture : Texture2D.whiteTexture);
			JFHODMIFPNM.SetTextureScale(JPGKFENJPEE, sweepNoise1Tiling);
			JFHODMIFPNM.SetVector(MEDDDMJLIIB, new Vector4(sweepNoise1Speed.x, sweepNoise1Speed.y, 0f, 0f));
			JFHODMIFPNM.SetVector(BFJKEKFNFCD, new Vector4(sweepNoise2Tiling.x, sweepNoise2Tiling.y, 0f, 0f));
			JFHODMIFPNM.SetVector(DNEFHEAMBKD, new Vector4(sweepNoise2Speed.x, sweepNoise2Speed.y, 0f, 0f));
			JFHODMIFPNM.SetVector(MJNLLHEHDDP, new Vector4(sweepScanlineFreq, sweepScanlineSpeed, 0f, 0f));
			JFHODMIFPNM.SetColor(JKMDPEHNDBM, sweepScanlineColor);
			JFHODMIFPNM.SetFloat(CMOGMEFFBDE, sweepAngle);
			JFHODMIFPNM.SetFloat(BFMABHPIOIB, sweepSpeed);
			JFHODMIFPNM.SetFloat(IMGCPHGKMIE, sweepInterval);
			JFHODMIFPNM.SetFloat(AANHAFAPKFH, sweepWidth);
			JFHODMIFPNM.SetColor(NFKCNFHFHFL, sweepColor);
			JFHODMIFPNM.SetColor(KNGLKFGJHNL, sweepColor2);
			JFHODMIFPNM.SetFloat(EHDJIGNKKKK, sweepAffectText ? 1f : 0f);
			JFHODMIFPNM.SetFloat(MKKIMFOMMKO, sweepAffectSprites ? 1f : 0f);
			JFHODMIFPNM.SetFloat(AMBAKBOANPL, sweepAffectExtrude ? 1f : 0f);
			JFHODMIFPNM.SetFloat(ILGIANDGBID, enableBackgroundThickness ? backgroundThickness : 0f);
			JFHODMIFPNM.SetFloat(IEKAMBHLOPD, backgroundVolumeDensity);
			JFHODMIFPNM.SetFloat(BMHAGHFEEPB, backgroundTriplanarSize);
			if (renderQueue >= 0)
			{
				JFHODMIFPNM.renderQueue = renderQueue;
			}
			else
			{
				JFHODMIFPNM.renderQueue = ((blendMode == KFJGJNGGGAB.Opaque) ? 2000 : JFHODMIFPNM.shader.renderQueue);
			}
			bool flag = zWrite || blendMode == KFJGJNGGGAB.Opaque;
			JFHODMIFPNM.SetFloat(LKBGOKOHIPO, flag ? 1f : 0f);
			JFHODMIFPNM.SetFloat(BELOFNMBDDL, (float)zTest);
			JFHODMIFPNM.SetFloat(HKHJLOPKBFJ, (float)cullMode);
			int num = 5;
			int num2 = 10;
			switch (blendMode)
			{
			case KFJGJNGGGAB.Alpha:
				num = 5;
				num2 = 10;
				break;
			case KFJGJNGGGAB.Additive:
				num = 5;
				num2 = 1;
				break;
			case KFJGJNGGGAB.Premultiplied:
				num = 1;
				num2 = 10;
				break;
			case KFJGJNGGGAB.Multiply:
				num = 2;
				num2 = 10;
				break;
			case KFJGJNGGGAB.Opaque:
				num = 1;
				num2 = 0;
				break;
			}
			JFHODMIFPNM.SetFloat(IDCNNBKONNO, num);
			JFHODMIFPNM.SetFloat(MECCFEBAKHP, num2);
			JFHODMIFPNM.SetFloat(LPKAJNMPBNH, (float)blendMode);
			JFHODMIFPNM.SetFloat(HGPGJFKMCBB, backgroundCornerRadius);
			JFHODMIFPNM.SetFloat(HOAAPLMOKKO, backgroundBevelWidth);
			JFHODMIFPNM.SetVector(AHPMPIBKOEL, new Vector4(layoutRectSize.x, layoutRectSize.y, 0f, 0f));
		}
	}

	private Vector4 GBMDDDLFAAJ(Vector4 IMBDBDFDNLH, Vector2 ALJPIMJAHJN, Vector2 LILCDODGPNH)
	{
		IMBDBDFDNLH.x = Mathf.Max(0f, IMBDBDFDNLH.x);
		IMBDBDFDNLH.y = Mathf.Max(0f, IMBDBDFDNLH.y);
		IMBDBDFDNLH.z = Mathf.Max(0f, IMBDBDFDNLH.z);
		IMBDBDFDNLH.w = Mathf.Max(0f, IMBDBDFDNLH.w);
		float num = Mathf.Max(0.001f, LILCDODGPNH.x - ALJPIMJAHJN.x);
		float num2 = Mathf.Max(0.001f, LILCDODGPNH.y - ALJPIMJAHJN.y);
		float num3 = Mathf.Min(1f, num / (IMBDBDFDNLH.x + IMBDBDFDNLH.y + 0.001f));
		float num4 = Mathf.Min(1f, num2 / (IMBDBDFDNLH.z + IMBDBDFDNLH.w + 0.001f));
		return new Vector4(IMBDBDFDNLH.x * num3, IMBDBDFDNLH.y * num3, IMBDBDFDNLH.z * num4, IMBDBDFDNLH.w * num4);
	}

	private void CJKMEJJJCJC(Vector2 HAGDAHKJOJI, Vector2 OEFBNFMPJCJ)
	{
		float num = surfaceOffset + textSurfaceOffsetExtra * 0.2f;
		if (borderScaleMode == EDNLMNICIBA.NineSliced)
		{
			PBHBLELIGPF(HAGDAHKJOJI, OEFBNFMPJCJ, borderTexture, borderBorderPixels, borderPixelsPerUnit, borderColor, 2f, borderGridCellSize, num, drawBorderCenter);
		}
		else if (borderScaleMode == EDNLMNICIBA.Tiled)
		{
			JLDOGDMJDPO(HAGDAHKJOJI, OEFBNFMPJCJ, num);
		}
		else
		{
			HBMKHJPNFGG(HAGDAHKJOJI, OEFBNFMPJCJ, num);
		}
	}

	private void AJDDBKCNIFM()
	{
		if (!string.IsNullOrEmpty(_proxyGuid))
		{
			HMGCLKPKLOA.CLGIGBJFFBF(_proxyGuid);
			HMGCLKPKLOA.JFPJPPOHCPE(_proxyGuid);
			BDFEEPIPAGE = true;
		}
	}

	private Vector2 HCHEFJJFIKH(Vector3 AMKCLACEABL, Vector2 AHODKMPDNEP, Vector2 HIDMHKCBMGC)
	{
		float num = Mathf.Max(0.0001f, HIDMHKCBMGC.x - AHODKMPDNEP.x);
		float num2 = Mathf.Max(0.0001f, HIDMHKCBMGC.y - AHODKMPDNEP.y);
		return new Vector2((AMKCLACEABL.x - AHODKMPDNEP.x) / num, (AMKCLACEABL.y - AHODKMPDNEP.y) / num2);
	}

	private KLOIBMDMOJO NOELDGAFHJE(Vector3 PFPJKCMKGNC, Vector3 DCHINAKJAFD, Vector3 NHFMCHKINND, Vector3 DGLFBLJMNOE, Vector2 NNCPANEGANE, Vector2 FKFMJAFNONN, Vector2 OJNHNBOHPCN, Vector2 CKFLKOMODNG, Color32 LEFCAOMDIGA, Color32 OBBHKBGPNDH, Color32 KJCJBPMAMIA, Color32 DMEHGHPCGAL, float PODHPEJJGIK, int JPJHILMIKAG, float GNPBLFGJKDM, float BIGCEEPFFOO, Vector2 HAGDAHKJOJI, Vector2 OEFBNFMPJCJ)
	{
		KLOIBMDMOJO kLOIBMDMOJO = new KLOIBMDMOJO();
		float num = Vector3.Distance(PFPJKCMKGNC, DGLFBLJMNOE);
		float num2 = Vector3.Distance(PFPJKCMKGNC, DCHINAKJAFD);
		int num3 = ((projectionMode != PCFGJJMKGPD.GroundProjected) ? 1 : Mathf.Clamp(Mathf.CeilToInt(num / Mathf.Max(0.01f, GNPBLFGJKDM)), 1, 32));
		int num4 = ((projectionMode != PCFGJJMKGPD.GroundProjected) ? 1 : Mathf.Clamp(Mathf.CeilToInt(num2 / Mathf.Max(0.01f, GNPBLFGJKDM)), 1, 32));
		HPLCPJJJBCK[,] array = new HPLCPJJJBCK[num3 + 1, num4 + 1];
		for (int i = 0; i <= num4; i++)
		{
			float t = (float)i / (float)num4;
			for (int j = 0; j <= num3; j++)
			{
				float t2 = (float)j / (float)num3;
				Vector3 aMKCLACEABL = Vector3.Lerp(Vector3.Lerp(PFPJKCMKGNC, DGLFBLJMNOE, t2), Vector3.Lerp(DCHINAKJAFD, NHFMCHKINND, t2), t);
				array[j, i] = OBJIGPDGNJL(aMKCLACEABL, BIGCEEPFFOO);
			}
		}
		Vector2 vector = PFPJKCMKGNC;
		Vector2 vector2 = DGLFBLJMNOE - PFPJKCMKGNC;
		Vector2 vector3 = DCHINAKJAFD - PFPJKCMKGNC;
		Vector4 item = new Vector4(vector.x, vector.y, vector2.x, vector2.y);
		Vector4 item2 = new Vector4(vector3.x, vector3.y, PODHPEJJGIK, JPJHILMIKAG);
		Vector4 item3 = new Vector4(NNCPANEGANE.x, NNCPANEGANE.y, OJNHNBOHPCN.x, OJNHNBOHPCN.y);
		int num5 = num3 + 1;
		for (int k = 0; k <= num4; k++)
		{
			float num6 = (float)k / (float)num4;
			for (int l = 0; l <= num3; l++)
			{
				float num7 = (float)l / (float)num3;
				Vector2 vector4 = Vector2.Lerp(Vector2.Lerp(NNCPANEGANE, CKFLKOMODNG, num7), Vector2.Lerp(FKFMJAFNONN, OJNHNBOHPCN, num7), num6);
				Color item4 = Color.Lerp(Color.Lerp(LEFCAOMDIGA, DMEHGHPCGAL, num7), Color.Lerp(OBBHKBGPNDH, KJCJBPMAMIA, num7), num6);
				Vector3 aMKCLACEABL2 = Vector3.Lerp(Vector3.Lerp(PFPJKCMKGNC, DGLFBLJMNOE, num7), Vector3.Lerp(DCHINAKJAFD, NHFMCHKINND, num7), num6);
				Vector2 vector5 = ((OEFBNFMPJCJ.x > HAGDAHKJOJI.x && OEFBNFMPJCJ.y > HAGDAHKJOJI.y) ? HCHEFJJFIKH(aMKCLACEABL2, HAGDAHKJOJI, OEFBNFMPJCJ) : new Vector2(num7, num6));
				kLOIBMDMOJO.CAEJPILLHOL.Add(array[l, k].JIHAKLJLEHM);
				kLOIBMDMOJO.MDKFJJMAGIE.Add(new Vector4(vector4.x, vector4.y, vector5.x, vector5.y));
				kLOIBMDMOJO.GCPAGCMHBJC.Add(item);
				kLOIBMDMOJO.NIIGCJIMPPJ.Add(item2);
				kLOIBMDMOJO.FCMGNAGKNPB.Add(item3);
				kLOIBMDMOJO.FCCBAOGFLFI.Add(item4);
				kLOIBMDMOJO.OGNKOHDOJLK.Add((array[l, k].EDMLKCMJGCP.sqrMagnitude > 0.0001f) ? array[l, k].EDMLKCMJGCP.normalized : Vector3.up);
			}
		}
		for (int m = 0; m < num4; m++)
		{
			for (int n = 0; n < num3; n++)
			{
				int bJGKMFKJAGG = m * num5 + n;
				int iGLMCBLHGAB = (m + 1) * num5 + n;
				int num8 = (m + 1) * num5 + n + 1;
				int bBNJNCPKOOC = m * num5 + n + 1;
				MLGMAIAEAEB(kLOIBMDMOJO, bJGKMFKJAGG, iGLMCBLHGAB, num8);
				MLGMAIAEAEB(kLOIBMDMOJO, bJGKMFKJAGG, num8, bBNJNCPKOOC);
			}
		}
		return kLOIBMDMOJO;
	}

	private static Vector2 PNPGNJCKMDE(Vector2 IMBDBDFDNLH, Vector2 HHENFOPAKGD)
	{
		if (float.IsNaN(IMBDBDFDNLH.x) || float.IsInfinity(IMBDBDFDNLH.x) || float.IsNaN(IMBDBDFDNLH.y) || float.IsInfinity(IMBDBDFDNLH.y))
		{
			return HHENFOPAKGD;
		}
		return IMBDBDFDNLH;
	}

	public void LLCBHIIPBCC(Vector2 MICLJJNHJEA, Vector2 BFJLIJLCNDM, Vector2 MOMKFFADDKH, Vector2 BBLALICCPCO, bool KDMNEBHMEGH = true)
	{
		backgroundLayoutMode = HLNPNMADOJE.CustomRect;
		backgroundSize = MICLJJNHJEA;
		backgroundAnchor = BFJLIJLCNDM;
		backgroundPivot = MOMKFFADDKH;
		backgroundLocalOffset = BBLALICCPCO;
		BENJEHHLLME(KDMNEBHMEGH);
	}

	private void PBHBLELIGPF(Vector2 ALJPIMJAHJN, Vector2 LILCDODGPNH, Texture AJFJAIAOOCK, Vector4 GHMEGHDHKDC, float FLDHOFODJOE, Color DEMILDDLMBN, float PAPJDGEPNMB, float IBAGNFOHOND, float MKEMAJFGGCH, bool NPODFKOEKBO)
	{
		float num = ((AJFJAIAOOCK != null) ? ((float)AJFJAIAOOCK.width) : 100f);
		float num2 = ((AJFJAIAOOCK != null) ? ((float)AJFJAIAOOCK.height) : 100f);
		Vector4 iMBDBDFDNLH = new Vector4(GHMEGHDHKDC.x / num, GHMEGHDHKDC.y / num, GHMEGHDHKDC.z / num2, GHMEGHDHKDC.w / num2);
		Vector4 iMBDBDFDNLH2 = GHMEGHDHKDC / FLDHOFODJOE;
		Vector4 vector = GBMDDDLFAAJ(iMBDBDFDNLH2, ALJPIMJAHJN, LILCDODGPNH);
		Vector4 vector2 = NEPILDIFEEK(iMBDBDFDNLH);
		float x = ALJPIMJAHJN.x;
		float x2 = ALJPIMJAHJN.x + vector.x;
		float x3 = LILCDODGPNH.x - vector.y;
		float x4 = LILCDODGPNH.x;
		float y = ALJPIMJAHJN.y;
		float y2 = ALJPIMJAHJN.y + vector.w;
		float y3 = LILCDODGPNH.y - vector.z;
		float y4 = LILCDODGPNH.y;
		float x5 = 0f;
		float x6 = vector2.x;
		float x7 = 1f - vector2.y;
		float x8 = 1f;
		float y5 = 0f;
		float w = vector2.w;
		float y6 = 1f - vector2.z;
		float y7 = 1f;
		PLKHDBDHEOK(new Vector2(x, y), new Vector2(x2, y2), new Vector2(x5, y5), new Vector2(x6, w), DEMILDDLMBN, PAPJDGEPNMB, IBAGNFOHOND, MKEMAJFGGCH, ALJPIMJAHJN, LILCDODGPNH);
		PLKHDBDHEOK(new Vector2(x2, y), new Vector2(x3, y2), new Vector2(x6, y5), new Vector2(x7, w), DEMILDDLMBN, PAPJDGEPNMB, IBAGNFOHOND, MKEMAJFGGCH, ALJPIMJAHJN, LILCDODGPNH);
		PLKHDBDHEOK(new Vector2(x3, y), new Vector2(x4, y2), new Vector2(x7, y5), new Vector2(x8, w), DEMILDDLMBN, PAPJDGEPNMB, IBAGNFOHOND, MKEMAJFGGCH, ALJPIMJAHJN, LILCDODGPNH);
		PLKHDBDHEOK(new Vector2(x, y2), new Vector2(x2, y3), new Vector2(x5, w), new Vector2(x6, y6), DEMILDDLMBN, PAPJDGEPNMB, IBAGNFOHOND, MKEMAJFGGCH, ALJPIMJAHJN, LILCDODGPNH);
		if (NPODFKOEKBO)
		{
			PLKHDBDHEOK(new Vector2(x2, y2), new Vector2(x3, y3), new Vector2(x6, w), new Vector2(x7, y6), DEMILDDLMBN, PAPJDGEPNMB, IBAGNFOHOND, MKEMAJFGGCH, ALJPIMJAHJN, LILCDODGPNH);
		}
		PLKHDBDHEOK(new Vector2(x3, y2), new Vector2(x4, y3), new Vector2(x7, w), new Vector2(x8, y6), DEMILDDLMBN, PAPJDGEPNMB, IBAGNFOHOND, MKEMAJFGGCH, ALJPIMJAHJN, LILCDODGPNH);
		PLKHDBDHEOK(new Vector2(x, y3), new Vector2(x2, y4), new Vector2(x5, y6), new Vector2(x6, y7), DEMILDDLMBN, PAPJDGEPNMB, IBAGNFOHOND, MKEMAJFGGCH, ALJPIMJAHJN, LILCDODGPNH);
		PLKHDBDHEOK(new Vector2(x2, y3), new Vector2(x3, y4), new Vector2(x6, y6), new Vector2(x7, y7), DEMILDDLMBN, PAPJDGEPNMB, IBAGNFOHOND, MKEMAJFGGCH, ALJPIMJAHJN, LILCDODGPNH);
		PLKHDBDHEOK(new Vector2(x3, y3), new Vector2(x4, y4), new Vector2(x7, y6), new Vector2(x8, y7), DEMILDDLMBN, PAPJDGEPNMB, IBAGNFOHOND, MKEMAJFGGCH, ALJPIMJAHJN, LILCDODGPNH);
	}

	private void IJEBPPFIOJL()
	{
		Transform transform = base.transform;
		KCHHIPIJCKM = transform.position;
		LLJAKIIEEIL = transform.rotation;
		KBJFAGABPOC = transform.lossyScale;
	}

	public void CLCBEFOGKPO(Texture AOADCNPBNJH, Texture2D DILHEKEBCLG, float NCMMMMHDMNN, Vector2 HCLIOIAFFCC, Vector2 LMMIMENNBLL, bool KDMNEBHMEGH = true)
	{
		backgroundTexture = AOADCNPBNJH;
		backgroundNormalMap = DILHEKEBCLG;
		backgroundNormalStrength = Mathf.Clamp01(NCMMMMHDMNN);
		backgroundNormalTiling = PNPGNJCKMDE(HCLIOIAFFCC, Vector2.one);
		backgroundNormalOffset = PNPGNJCKMDE(LMMIMENNBLL, Vector2.zero);
		BENJEHHLLME(KDMNEBHMEGH);
	}

	public void CLCBEFOGKPO(Texture AOADCNPBNJH, Texture2D DILHEKEBCLG, float NCMMMMHDMNN, Color DEMILDDLMBN, bool KDMNEBHMEGH = true)
	{
		backgroundTexture = AOADCNPBNJH;
		backgroundNormalMap = DILHEKEBCLG;
		backgroundNormalStrength = Mathf.Clamp01(NCMMMMHDMNN);
		backgroundColor = DEMILDDLMBN;
		BENJEHHLLME(KDMNEBHMEGH);
	}

	private void KMJLONAOCHM()
	{
		if (KHGBLHKHELF == null)
		{
			FMKGPKBPBFD();
		}
		Shader shader = LGJPFHACACE();
		if (!(shader == null))
		{
			if (JFHODMIFPNM == null || JFHODMIFPNM.shader != shader)
			{
				CMEMEGAHKJE(JFHODMIFPNM);
				JFHODMIFPNM = new Material(shader)
				{
					name = "RF_WorldTextMesh_Material_Runtime",
					hideFlags = HideFlags.HideAndDontSave
				};
			}
			JHJIKENAMHC();
			if (KHGBLHKHELF.sharedMaterial != JFHODMIFPNM)
			{
				KHGBLHKHELF.sharedMaterial = JFHODMIFPNM;
			}
		}
	}

	public void FFBODONHIOJ(bool CKKPJGNGAEE)
	{
		MMFGBBMAFHB();
		IEIKDDPIDPJ();
		FMKGPKBPBFD();
		if (CKKPJGNGAEE)
		{
			AJDDBKCNIFM();
		}
		NJPPBCJBHCG();
		IJEBPPFIOJL();
		GNEFHFAHMBP();
	}

	public void MEGBENKDIPG(string AKMGHNEPPDE, bool KDMNEBHMEGH = true)
	{
		text = AKMGHNEPPDE;
		if (KDMNEBHMEGH)
		{
			NJPPBCJBHCG();
		}
	}

	public void NJPPBCJBHCG()
	{
		FMKGPKBPBFD();
		if (string.IsNullOrEmpty(text) || fontAsset == null)
		{
			HOJNDOBKKGL();
			return;
		}
		KMJLONAOCHM();
		Color color = topLeftColor;
		Color color2 = topRightColor;
		Color color3 = bottomLeftColor;
		Color color4 = bottomRightColor;
		switch (colorMode)
		{
		case JFJKLDGILLI.Single:
			color2 = (color3 = (color4 = color));
			break;
		case JFJKLDGILLI.HorizontalGradient:
			color3 = color;
			color4 = color2;
			break;
		case JFJKLDGILLI.VerticalGradient:
			color2 = color;
			color4 = color3;
			break;
		}
		Color fHFIGPNKCAN = (enableVertexGradient ? Color.white : Color.white);
		VertexGradient dOKLODAKENF = new VertexGradient(color, color2, color3, color4);
		Vector2 vector = new Vector2((0f - layoutRectSize.x) * 0.5f, (0f - layoutRectSize.y) * 0.5f);
		Vector2 vector2 = new Vector2(layoutRectSize.x * 0.5f, layoutRectSize.y * 0.5f);
		Vector2 vector3 = new Vector2(vector.x + layoutPadding.x, vector.y + layoutPadding.w) + textLocalOffset;
		Vector2 vector4 = new Vector2(vector2.x - layoutPadding.y, vector2.y - layoutPadding.z) + textLocalOffset;
		TMP_TextInfo tMP_TextInfo = HMGCLKPKLOA.OOHNNFNGKFI(MGFFFDOPEAO: new Vector2((layoutRectSize.x - layoutPadding.x - layoutPadding.y) / textScaleMultiplier, (layoutRectSize.y - layoutPadding.z - layoutPadding.w) / textScaleMultiplier), JJHIEGJDPCP: _proxyGuid, EFAOABPGIJN: text, MHKLKGLANFF: fontAsset, JANPGDKKKIN: fontSize, CMOOPCGNONF: fontStyle, FHFIGPNKCAN: fHFIGPNKCAN, NANKAPLKLCK: enableVertexGradient, DOKLODAKENF: dOKLODAKENF, BBKENADMBEK: alignment, IHEFGJNAOPK: overflowMode, GNEGHOPBLLC: characterSpacing, EIEJONJDDBA: wordSpacing, GHMCKNDAOBD: lineSpacing, EEMHHIDNKIA: paragraphSpacing, HALGJGIBHAA: wordWrapping, KNGDGHHAEGF: richText);
		if (tMP_TextInfo == null || tMP_TextInfo.meshInfo == null || tMP_TextInfo.characterInfo == null)
		{
			HOJNDOBKKGL();
			return;
		}
		NLHKLEHLGHN();
		PDOFEJENLAA(tMP_TextInfo, vector, vector2, vector3, vector4, out var LGEPBKHALJL, out var PHMKHIHBDGF);
		if (enableBackground)
		{
			COPHJIDHNFM(LGEPBKHALJL, PHMKHIHBDGF);
		}
		if (enableBorder)
		{
			Vector2 hAGDAHKJOJI = (borderFollowBackgroundRect ? LGEPBKHALJL : vector);
			Vector2 oEFBNFMPJCJ = (borderFollowBackgroundRect ? PHMKHIHBDGF : vector2);
			CJKMEJJJCJC(hAGDAHKJOJI, oEFBNFMPJCJ);
		}
		KMNGABNNAEK(tMP_TextInfo, vector3, vector4);
		KCAIPCNPPKF();
		JHJIKENAMHC();
	}

	private void OnEnable()
	{
		MMFGBBMAFHB();
		if (!BDFEEPIPAGE)
		{
			HMGCLKPKLOA.JFPJPPOHCPE(_proxyGuid);
			BDFEEPIPAGE = true;
		}
		FMKGPKBPBFD();
		KCHHIPIJCKM = transform.position;
		LLJAKIIEEIL = transform.rotation;
		KBJFAGABPOC = transform.lossyScale;
		NJPPBCJBHCG();
	}

	public void FAHADDBMNJD(Vector2 MKEMAJFGGCH, bool KDMNEBHMEGH = true)
	{
		backgroundLocalOffset = MKEMAJFGGCH;
		BENJEHHLLME(KDMNEBHMEGH);
	}

	private void LNAAMMPPDKA(Vector2 HAGDAHKJOJI, Vector2 OEFBNFMPJCJ, float BIGCEEPFFOO, float PODHPEJJGIK, bool HCBPJENGBJG)
	{
		int count = MFBNDOAHOLD.Count;
		int count2 = BGDOIFLOACF.Count;
		if (backgroundScaleMode == EDNLMNICIBA.NineSliced)
		{
			PBHBLELIGPF(HAGDAHKJOJI, OEFBNFMPJCJ, backgroundTexture, backgroundBorderPixels, backgroundPixelsPerUnit, backgroundColor, PODHPEJJGIK, backgroundGridCellSize, BIGCEEPFFOO, drawBackgroundNineSliceCenter);
		}
		else if (backgroundScaleMode == EDNLMNICIBA.Tiled)
		{
			PLKHDBDHEOK(HAGDAHKJOJI, OEFBNFMPJCJ, backgroundOffset, backgroundOffset + backgroundTiling, backgroundColor, PODHPEJJGIK, backgroundGridCellSize, BIGCEEPFFOO, HAGDAHKJOJI, OEFBNFMPJCJ);
		}
		else
		{
			PLKHDBDHEOK(HAGDAHKJOJI, OEFBNFMPJCJ, Vector2.zero, Vector2.one, backgroundColor, PODHPEJJGIK, backgroundGridCellSize, BIGCEEPFFOO, HAGDAHKJOJI, OEFBNFMPJCJ);
		}
		if (HCBPJENGBJG)
		{
			for (int i = count; i < MFBNDOAHOLD.Count; i++)
			{
				JCDDHEABMLC.set_Item(i, Vector3.forward);
				Vector4 value = FLNKIOJGBMH.get_Item(i);
				value.w = 1f;
				FLNKIOJGBMH.set_Item(i, value);
			}
			for (int j = count2; j < BGDOIFLOACF.Count; j += 3)
			{
				List<int> bGDOIFLOACF = BGDOIFLOACF;
				int index = j;
				List<int> bGDOIFLOACF2 = BGDOIFLOACF;
				int index2 = j + 2;
				int num = BGDOIFLOACF.get_Item(j + 2);
				int num2 = BGDOIFLOACF.get_Item(j);
				int num3;
				bGDOIFLOACF.set_Item(index, num3 = num);
				bGDOIFLOACF2.set_Item(index2, num3 = num2);
			}
		}
	}

	private void Reset()
	{
		IEIKDDPIDPJ();
		FMKGPKBPBFD();
		APNGOKOPEDD();
	}

	private Shader HKCGPGHMHBN()
	{
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Shader>("Assets/ShaderLab/GF2URP/effect/WorldTextMesh/RF_WorldTextMesh.shader");
	}

	private void OnValidate()
	{
		MMFGBBMAFHB();
		IEIKDDPIDPJ();
		gridCellSize = Mathf.Max(0.01f, gridCellSize);
		backgroundGridCellSize = Mathf.Max(0.01f, backgroundGridCellSize);
		borderGridCellSize = Mathf.Max(0.01f, borderGridCellSize);
		surfaceOffset = Mathf.Max(0f, surfaceOffset);
		raycastHeight = Mathf.Max(0.01f, raycastHeight);
		alpha = Mathf.Clamp01(alpha);
		outlineWidth = Mathf.Clamp01(outlineWidth);
		gradientScale = Mathf.Clamp(gradientScale, 1f, 64f);
		backgroundPixelsPerUnit = Mathf.Max(0.1f, backgroundPixelsPerUnit);
		backgroundSize.x = Mathf.Max(0.001f, backgroundSize.x);
		backgroundSize.y = Mathf.Max(0.001f, backgroundSize.y);
		backgroundAutoPadding.x = Mathf.Max(0f, backgroundAutoPadding.x);
		backgroundAutoPadding.y = Mathf.Max(0f, backgroundAutoPadding.y);
		backgroundAutoPadding.z = Mathf.Max(0f, backgroundAutoPadding.z);
		backgroundAutoPadding.w = Mathf.Max(0f, backgroundAutoPadding.w);
		borderPixelsPerUnit = Mathf.Max(0.1f, borderPixelsPerUnit);
		sweepInterval = Mathf.Max(0.01f, sweepInterval);
		sweepWidth = Mathf.Clamp(sweepWidth, 0.001f, 1f);
		backgroundThickness = Mathf.Max(0f, backgroundThickness);
		backgroundCornerRadius = Mathf.Max(0f, backgroundCornerRadius);
		backgroundBevelWidth = Mathf.Max(0f, backgroundBevelWidth);
		backgroundShadowOffset = IGADGGEKHLO(PNPGNJCKMDE(backgroundShadowOffset, new Vector2(1f, -1f)));
		backgroundShadowSoftness = Mathf.Clamp(backgroundShadowSoftness, 0f, 3f);
		backgroundCornerSegments = Mathf.Clamp(backgroundCornerSegments, 2, 16);
		if (isActiveAndEnabled)
		{
			NJPPBCJBHCG();
		}
	}

	private void GNEFHFAHMBP()
	{
	}

	private KLOIBMDMOJO NAPLAMKGFDA(KLOIBMDMOJO IMJEPJKHLDA, float AIJEGINEDJP, float FFEENLBCEIF, float FKMMEDDGIDJ)
	{
		KLOIBMDMOJO kLOIBMDMOJO = new KLOIBMDMOJO();
		Vector3 vector = new Vector3(AIJEGINEDJP, FFEENLBCEIF, 0f);
		for (int i = 0; i < IMJEPJKHLDA.CAEJPILLHOL.Count; i++)
		{
			Vector3 item = IMJEPJKHLDA.CAEJPILLHOL.get_Item(i) + vector;
			item -= IMJEPJKHLDA.OGNKOHDOJLK.get_Item(i) * FKMMEDDGIDJ;
			kLOIBMDMOJO.CAEJPILLHOL.Add(item);
			kLOIBMDMOJO.MDKFJJMAGIE.Add(IMJEPJKHLDA.MDKFJJMAGIE.get_Item(i));
			kLOIBMDMOJO.GCPAGCMHBJC.Add(IMJEPJKHLDA.GCPAGCMHBJC.get_Item(i));
			Vector4 item2 = IMJEPJKHLDA.NIIGCJIMPPJ.get_Item(i);
			item2.z = 3f;
			kLOIBMDMOJO.NIIGCJIMPPJ.Add(item2);
			kLOIBMDMOJO.FCMGNAGKNPB.Add(IMJEPJKHLDA.FCMGNAGKNPB.get_Item(i));
			kLOIBMDMOJO.FCCBAOGFLFI.Add(IMJEPJKHLDA.FCCBAOGFLFI.get_Item(i));
			kLOIBMDMOJO.OGNKOHDOJLK.Add(IMJEPJKHLDA.OGNKOHDOJLK.get_Item(i));
		}
		kLOIBMDMOJO.PIAHCADMAKO.AddRange(IMJEPJKHLDA.PIAHCADMAKO);
		return kLOIBMDMOJO;
	}

	private Vector4 NEPILDIFEEK(Vector4 IMBDBDFDNLH)
	{
		IMBDBDFDNLH.x = Mathf.Clamp(IMBDBDFDNLH.x, 0.001f, 0.499f);
		IMBDBDFDNLH.y = Mathf.Clamp(IMBDBDFDNLH.y, 0.001f, 0.499f);
		IMBDBDFDNLH.z = Mathf.Clamp(IMBDBDFDNLH.z, 0.001f, 0.499f);
		IMBDBDFDNLH.w = Mathf.Clamp(IMBDBDFDNLH.w, 0.001f, 0.499f);
		return IMBDBDFDNLH;
	}

	public void AIMDBNBAPLM()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 85;
		/*Error near IL_0004: Unknown opcode: 0xF0*/;
	}

	private void NLHKLEHLGHN()
	{
		MFBNDOAHOLD.Clear();
		BGDOIFLOACF.Clear();
		GONCLIKAIPJ.Clear();
		EMOPDPJGAIB.Clear();
		FLNKIOJGBMH.Clear();
		IDKDPGCDKOK.Clear();
		OGKIIJPKJMO.Clear();
		JCDDHEABMLC.Clear();
	}
}
