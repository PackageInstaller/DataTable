using System;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

[DisallowMultipleComponent]
[RequireComponent(typeof(ParticleSystem), typeof(ParticleSystemRenderer))]
[AddComponentMenu("Rendering/FX Particle Screen Space Outline")]
[ExecuteAlways]
public sealed class FxParticleScreenSpaceOutline : MonoBehaviour, ADONOKEGLCA
{
	public enum EBECBHGOPFJ
	{
		Additive,
		Alpha
	}

	public enum HFGEEAFEIDH
	{
		OuterOutline,
		Inside,
		Outside
	}

	public const string ShaderPath = "Assets/ShaderLab/GF2URP/effect/gf_vfx_particle_screen_space_outline.shader";

	private const string CECMOOFIMCD = "gf_shader/vfx/gf_vfx_particle_screen_space_outline";

	[Tooltip("留空使用父节点；只收集 MeshRenderer/SkinnedMeshRenderer，粒子自己不会成为 Mask。")]
	[Header("目标")]
	public Transform targetRoot;

	public bool includeChildren = true;

	[Range(0f, 64f)]
	public float outlineWidth = 6f;

	[Header("屏幕 Mask")]
	public HFGEEAFEIDH maskMode;

	[Tooltip("噪声扭曲屏幕 Mask 的 XY 幅度，单位为渲染像素。X 向右，Y 向上；0 不扭曲。")]
	public Vector2 maskDistortion = new Vector2(4f, 10f);

	[Tooltip("外描边模式下保留未扭曲的基础外圈，避免轮廓完全随噪声断开。")]
	[Range(0f, 1f)]
	public float baseOutline = 1f;

	[Header("通用噪声扭曲")]
	[Tooltip("留空使用内置程序噪声；指定贴图使用 RG 控制 XY 扭曲，建议 Repeat。")]
	public Texture2D noiseTexture;

	public Vector2 noiseTiling = new Vector2(3f, 3f);

	public Vector2 noiseSpeed = new Vector2(0f, -0.4f);

	[Range(0f, 1f)]
	[Tooltip("主贴图/溶解的 UV 扭曲幅度；与屏幕 Mask 的像素扭曲独立。")]
	public float textureDistortion = 0.05f;

	[ColorUsage(true, true)]
	[Header("颜色")]
	public Color color = new Color(0.15f, 0.65f, 1f, 1f);

	[Min(0f)]
	public float intensity = 3f;

	[Range(0f, 1f)]
	public float opacity = 1f;

	public EBECBHGOPFJ blend;

	[Tooltip("可选粒子纹理，使用粒子 UV；留空为白色。最终乘以粒子自身颜色和 Alpha。")]
	public Texture2D mainTexture;

	public Vector2 mainTiling = Vector2.one;

	public Vector2 mainOffset;

	public Vector2 mainSpeed;

	public bool alphaFromRed;

	[Tooltip("可选局部 Mask，使用原始粒子 UV 的 R 通道；不是目标的屏幕 Mask。")]
	public Texture2D particleMask;

	[Header("溶解")]
	public Texture2D dissolveTexture;

	[Range(0f, 1f)]
	public float dissolve;

	[Range(0.001f, 0.5f)]
	public float dissolveSoftness = 0.1f;

	[Tooltip("仅控制粒子几何边缘淡出，不改变角色外轮廓。Quad 粒子推荐开启。")]
	public bool softParticleShape;

	public bool breathing;

	[Min(0f)]
	public float breathingFrequency = 1f;

	[Range(0f, 1f)]
	public float breathingMin = 0.4f;

	[Header("高级")]
	[Tooltip("默认 Always，避免粒子面片被描边目标挡住。需要场景遮挡时改为 LessEqual。")]
	public CompareFunction depthTest = CompareFunction.Always;

	public CompareFunction stencilCompare = CompareFunction.Always;

	[Range(0f, 255f)]
	public int stencilRef;

	[Range(0f, 255f)]
	public int stencilReadMask = 255;

	[Range(0f, 255f)]
	public int stencilWriteMask;

	public StencilOp stencilPass;

	public StencilOp stencilFail;

	public StencilOp stencilZFail;

	[Tooltip("可选目标 Mask 材质；留空沿用系统规则。")]
	public Material maskMaterial;

	public bool showInSceneView = true;

	private ParticleSystemRenderer DMAJBEAMCEE;

	private Material KOLNEBEACFH;

	private Material EIDAENDMOPK;

	private Shader KHBLEFAHJKG;

	private bool ONMBECJIJJI;

	private bool ONIMDJJKNOG;

	private bool MNBAKADLMJK;

	private bool OJJDBHANNLK = true;

	private bool PICODANAFLL = true;

	private ScreenSpaceOutlineMaskRequest FAMFIJKJMEL;

	private ScreenSpaceOutlineMaskData DNJGMOKADGJ;

	private readonly List<Renderer> FCCLKAPJDNH = new List<Renderer>();

	private readonly List<Renderer> OLHOLPKHIEI = new List<Renderer>();

	private Renderer[] AGCOLGFBPJB = new Renderer[0];

	private readonly List<ParticleSystemVertexStream> DLPEKLEKNFA = new List<ParticleSystemVertexStream>();

	private static readonly List<ParticleSystemVertexStream> BBHHMFJNHDO = new List<ParticleSystemVertexStream>
	{
		ParticleSystemVertexStream.Position,
		ParticleSystemVertexStream.Color,
		ParticleSystemVertexStream.UV
	};

	private static readonly int JHGOKJEMDHG = Shader.PropertyToID("_FxOutlineMainTex");

	private static readonly int BEJFBEHONLK = Shader.PropertyToID("_FxOutlineMainST");

	private static readonly int LILKNIKIEAG = Shader.PropertyToID("_FxOutlineMainSpeed");

	private static readonly int JIKLMAHOHKK = Shader.PropertyToID("_FxOutlineParticleMask");

	private static readonly int AOCMDPLFJGI = Shader.PropertyToID("_FxOutlineDissolveTex");

	private static readonly int AODBKJMDIKK = Shader.PropertyToID("_FxOutlineDissolve");

	private static readonly int EHHCALEAEBD = Shader.PropertyToID("_FxOutlineNoiseTex");

	private static readonly int HFMEINEPBBE = Shader.PropertyToID("_FxOutlineShape");

	private static readonly int OBOGOIOPDBO = Shader.PropertyToID("_FxOutlineFlow");

	private static readonly int NNJELAHPNIH = Shader.PropertyToID("_FxOutlineOptions");

	private static readonly int JINLECPNJJO = Shader.PropertyToID("_FxOutlineColor");

	private static readonly int ENKLEGEENHB = Shader.PropertyToID("_FxOutlineBreath");

	private static readonly int MFNJLLMMPKE = Shader.PropertyToID("_FxOutlineDstBlend");

	private static readonly int MBCDEJAFMNN = Shader.PropertyToID("_FxOutlineZTest");

	private static readonly int EHGKBLNHMDL = Shader.PropertyToID("_FxOutlineStencil");

	private static readonly int JEEHCDHOBMG = Shader.PropertyToID("_FxOutlineStencilComp");

	private static readonly int LIBICANJCFP = Shader.PropertyToID("_FxOutlineStencilReadMask");

	private static readonly int FAGBFCHPAEH = Shader.PropertyToID("_FxOutlineStencilWriteMask");

	private static readonly int BPIEJIOCMBL = Shader.PropertyToID("_FxOutlineStencilPass");

	private static readonly int BABHEPFKKGE = Shader.PropertyToID("_FxOutlineStencilFail");

	private static readonly int GFIPEFGLPAP = Shader.PropertyToID("_FxOutlineStencilZFail");

	public int HDHPJINHOMO
	{
		get
		{
			if (FAMFIJKJMEL == null || FAMFIJKJMEL.targets == null)
			{
				return 0;
			}
			return FAMFIJKJMEL.targets.Length;
		}
	}

	public bool ECNOFLNIMJG => KOLNEBEACFH;

	private void CFPAHMOOPGL()
	{
		CoreUtils.Destroy(KOLNEBEACFH);
		KOLNEBEACFH = null;
		if (ONMBECJIJJI && (bool)KHBLEFAHJKG)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(KHBLEFAHJKG);
		}
		KHBLEFAHJKG = null;
		ONMBECJIJJI = false;
	}

	public void NALCFJFKBIF()
	{
		maskMode = HFGEEAFEIDH.OuterOutline;
		outlineWidth = 6f;
		maskDistortion = new Vector2(4f, 10f);
		baseOutline = 1f;
		noiseTexture = null;
		noiseTiling = new Vector2(3f, 3f);
		noiseSpeed = new Vector2(0f, -0.4f);
		textureDistortion = 0.05f;
		color = new Color(0.15f, 0.65f, 1f, 1f);
		intensity = 3f;
		opacity = 1f;
		blend = EBECBHGOPFJ.Additive;
		mainTexture = (particleMask = (dissolveTexture = null));
		mainTiling = Vector2.one;
		mainOffset = (mainSpeed = Vector2.zero);
		alphaFromRed = (softParticleShape = (breathing = false));
		dissolve = 0f;
		dissolveSoftness = 0.1f;
		breathingFrequency = 1f;
		breathingMin = 0.4f;
		depthTest = CompareFunction.Always;
		GLKEMCDIAIM();
	}

	private void OnDestroy()
	{
		FAMFIJKJMEL?.Unregister();
		IJODHDGHPAH();
		CFPAHMOOPGL();
	}

	private unsafe void OnTransformParentChanged()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = (ushort)(nint)((IntPtr[])/*Error near IL_0004: Stack underflow*/)[*(int*)(nint)/*Error near IL_0003: Stack underflow*/];
		/*Error near IL_0005: Invalid branch target*/;
	}

	private void Update()
	{
		if (PICODANAFLL)
		{
			ADCJCFGNOOG();
		}
		if (OJJDBHANNLK)
		{
			GLKEMCDIAIM();
		}
	}

	private void OnDisable()
	{
		FAMFIJKJMEL?.Unregister();
		IJODHDGHPAH();
	}

	private void MMHNLIMLPMI()
	{
		if (!ONIMDJJKNOG)
		{
			EIDAENDMOPK = DMAJBEAMCEE.sharedMaterial;
			DMAJBEAMCEE.GetActiveVertexStreams(DLPEKLEKNFA);
			MNBAKADLMJK = DMAJBEAMCEE.enableGPUInstancing;
			DMAJBEAMCEE.enableGPUInstancing = false;
			DMAJBEAMCEE.SetActiveVertexStreams(BBHHMFJNHDO);
			DMAJBEAMCEE.sharedMaterial = KOLNEBEACFH;
			ONIMDJJKNOG = true;
		}
	}

	private void PDBAJBHJDCD(ScreenSpaceOutlineMaskData DMLAAAJAFLL)
	{
		if ((bool)KOLNEBEACFH)
		{
			bool num = DNJGMOKADGJ.isValid == DMLAAAJAFLL.isValid && DNJGMOKADGJ.atlas == DMLAAAJAFLL.atlas && DNJGMOKADGJ.rect == DMLAAAJAFLL.rect && DNJGMOKADGJ.baseChannel == DMLAAAJAFLL.baseChannel && DNJGMOKADGJ.expandedChannel == DMLAAAJAFLL.expandedChannel && DNJGMOKADGJ.atlasSize == DMLAAAJAFLL.atlasSize && DNJGMOKADGJ.screenSize == DMLAAAJAFLL.screenSize && DNJGMOKADGJ.viewport == DMLAAAJAFLL.viewport;
			DNJGMOKADGJ = DMLAAAJAFLL;
			if (!num)
			{
				DMLAAAJAFLL.ApplyTo(KOLNEBEACFH);
			}
		}
	}

	private bool KMJLONAOCHM()
	{
		if ((bool)KOLNEBEACFH)
		{
			return true;
		}
		if (Application.isPlaying)
		{
			KHBLEFAHJKG = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Shader>("Assets/ShaderLab/GF2URP/effect/gf_vfx_particle_screen_space_outline.shader");
			ONMBECJIJJI = KHBLEFAHJKG;
		}
		if (!KHBLEFAHJKG || !KHBLEFAHJKG.isSupported)
		{
			Debug.LogError("FxParticleScreenSpaceOutline: shader is missing or unsupported: Assets/ShaderLab/GF2URP/effect/gf_vfx_particle_screen_space_outline.shader", this);
			return false;
		}
		KOLNEBEACFH = new Material(KHBLEFAHJKG)
		{
			name = "FX Particle Screen Space Outline (Instance)",
			hideFlags = HideFlags.HideAndDontSave
		};
		DNJGMOKADGJ = default;
		DNJGMOKADGJ.ApplyTo(KOLNEBEACFH);
		return true;
	}

	private void FDJBNFOCFGA(Transform IIHMKDNGOAA)
	{
		if (!IIHMKDNGOAA)
		{
			return;
		}
		OLHOLPKHIEI.Clear();
		if (includeChildren)
		{
			IIHMKDNGOAA.GetComponentsInChildren(includeInactive: true, OLHOLPKHIEI);
		}
		else
		{
			IIHMKDNGOAA.GetComponents(OLHOLPKHIEI);
		}
		foreach (Renderer item in OLHOLPKHIEI)
		{
			if (item is MeshRenderer || item is SkinnedMeshRenderer)
			{
				FCCLKAPJDNH.Add(item);
			}
		}
	}

	public void ADCJCFGNOOG()
	{
		PICODANAFLL = false;
		FCCLKAPJDNH.Clear();
		FDJBNFOCFGA(targetRoot ? targetRoot : transform.parent);
		if (FAMFIJKJMEL != null)
		{
			if (AGCOLGFBPJB == null || AGCOLGFBPJB.Length != FCCLKAPJDNH.Count)
			{
				AGCOLGFBPJB = new Renderer[FCCLKAPJDNH.Count];
			}
			FCCLKAPJDNH.CopyTo(AGCOLGFBPJB);
			FAMFIJKJMEL.targets = AGCOLGFBPJB;
			PDBAJBHJDCD(default);
		}
	}

	public void LBKFNFPEPCH(Transform IIHMKDNGOAA)
	{
		if (!(targetRoot == IIHMKDNGOAA))
		{
			targetRoot = IIHMKDNGOAA;
			ADCJCFGNOOG();
		}
	}

	private void OnEnable()
	{
		DMAJBEAMCEE = GetComponent<ParticleSystemRenderer>();
		if (KMJLONAOCHM())
		{
			if (FAMFIJKJMEL == null)
			{
				FAMFIJKJMEL = new ScreenSpaceOutlineMaskRequest(this, PDBAJBHJDCD)
				{
					consumer = DMAJBEAMCEE
				};
			}
			MMHNLIMLPMI();
			if (PICODANAFLL)
			{
				ADCJCFGNOOG();
			}
			GLKEMCDIAIM();
			FAMFIJKJMEL.Register();
		}
	}

	public void GDIBHDCKNEP(GameObject FPGEFLMBLHH)
	{
		LBKFNFPEPCH(FPGEFLMBLHH ? FPGEFLMBLHH.transform : null);
	}

	private void OnValidate()
	{
		OJJDBHANNLK = (PICODANAFLL = true);
	}

	public void GLKEMCDIAIM()
	{
		OJJDBHANNLK = false;
		outlineWidth = Mathf.Clamp(outlineWidth, 0f, 64f);
		if (FAMFIJKJMEL != null)
		{
			FAMFIJKJMEL.width = ((maskMode == HFGEEAFEIDH.OuterOutline) ? outlineWidth : 0f);
			FAMFIJKJMEL.maskMaterial = maskMaterial;
			FAMFIJKJMEL.showInSceneView = showInSceneView;
		}
		if ((bool)KOLNEBEACFH)
		{
			KOLNEBEACFH.SetTexture(JHGOKJEMDHG, mainTexture ? mainTexture : Texture2D.whiteTexture);
			KOLNEBEACFH.SetVector(BEJFBEHONLK, new Vector4(mainTiling.x, mainTiling.y, mainOffset.x, mainOffset.y));
			KOLNEBEACFH.SetVector(LILKNIKIEAG, new Vector4(mainSpeed.x, mainSpeed.y, textureDistortion, alphaFromRed ? 1 : 0));
			KOLNEBEACFH.SetTexture(JIKLMAHOHKK, particleMask ? particleMask : Texture2D.whiteTexture);
			KOLNEBEACFH.SetTexture(AOCMDPLFJGI, dissolveTexture ? dissolveTexture : Texture2D.whiteTexture);
			KOLNEBEACFH.SetVector(AODBKJMDIKK, new Vector4(dissolveTexture ? 1 : 0, Mathf.Clamp01(dissolve), Mathf.Max(0.001f, dissolveSoftness), (float)maskMode));
			KOLNEBEACFH.SetTexture(EHHCALEAEBD, noiseTexture ? noiseTexture : Texture2D.grayTexture);
			KOLNEBEACFH.SetVector(HFMEINEPBBE, new Vector4(Mathf.Clamp(maskDistortion.x, -256f, 256f), Mathf.Clamp(maskDistortion.y, -256f, 256f), particleMask ? 1 : 0, Mathf.Clamp01(baseOutline)));
			KOLNEBEACFH.SetVector(OBOGOIOPDBO, new Vector4(noiseTiling.x, noiseTiling.y, noiseSpeed.x, noiseSpeed.y));
			KOLNEBEACFH.SetVector(NNJELAHPNIH, new Vector4(noiseTexture ? 1 : 0, softParticleShape ? 1 : 0, Mathf.Max(0f, intensity), Mathf.Clamp01(opacity)));
			KOLNEBEACFH.SetColor(JINLECPNJJO, color);
			KOLNEBEACFH.SetVector(ENKLEGEENHB, new Vector4(breathing ? 1 : 0, Mathf.Max(0f, breathingFrequency), Mathf.Clamp01(breathingMin), 0f));
			KOLNEBEACFH.SetInt(MFNJLLMMPKE, (blend == EBECBHGOPFJ.Additive) ? 1 : 10);
			KOLNEBEACFH.SetInt(MBCDEJAFMNN, (int)depthTest);
			KOLNEBEACFH.SetInt(EHGKBLNHMDL, Mathf.Clamp(stencilRef, 0, 255));
			KOLNEBEACFH.SetInt(JEEHCDHOBMG, (int)stencilCompare);
			KOLNEBEACFH.SetInt(LIBICANJCFP, Mathf.Clamp(stencilReadMask, 0, 255));
			KOLNEBEACFH.SetInt(FAGBFCHPAEH, Mathf.Clamp(stencilWriteMask, 0, 255));
			KOLNEBEACFH.SetInt(BPIEJIOCMBL, (int)stencilPass);
			KOLNEBEACFH.SetInt(BABHEPFKKGE, (int)stencilFail);
			KOLNEBEACFH.SetInt(GFIPEFGLPAP, (int)stencilZFail);
		}
	}

	private unsafe void OnTransformChildrenChanged()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = (ushort)(nint)((IntPtr[])/*Error near IL_0004: Stack underflow*/)[*(int*)(nint)/*Error near IL_0003: Stack underflow*/];
		/*Error near IL_0005: Invalid branch target*/;
	}

	private void IJODHDGHPAH()
	{
		if (!ONIMDJJKNOG)
		{
			return;
		}
		if ((bool)DMAJBEAMCEE)
		{
			if (DMAJBEAMCEE.sharedMaterial == KOLNEBEACFH)
			{
				DMAJBEAMCEE.sharedMaterial = EIDAENDMOPK;
			}
			DMAJBEAMCEE.SetActiveVertexStreams(DLPEKLEKNFA);
			DMAJBEAMCEE.enableGPUInstancing = MNBAKADLMJK;
		}
		EIDAENDMOPK = null;
		ONIMDJJKNOG = false;
	}
}
