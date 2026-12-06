using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace DarkSpace;

public sealed class DarKovDitherStencilMaskFeature : ScriptableRendererFeature
{
	[Serializable]
	public sealed class Settings
	{
		public bool enable;

		public RenderPassEvent opaquePassEvent = RenderPassEvent.BeforeRenderingOpaques;

		[Range(1f, 255f)]
		public int group01StencilBit = 16;

		[Range(1f, 255f)]
		public int group23StencilBit = 32;

		public bool enableAreaDebug;

		[Range(0f, 4f)]
		public int debugAreaIndex;

		[Range(0.5f, 8f)]
		public float debugLineWidthPixels = 2f;
	}

	public struct LNJNGEKCCCF
	{
		public bool AFFJPPPMDLD;

		public Vector2 HGDMGONCBIF;

		public Vector2 FLONPJCKBHB;

		public Vector2 LHPACEFHPCB;
	}

	private struct LLCFFLNCMNB
	{
		public bool AFFJPPPMDLD;

		public Vector2 HGDMGONCBIF;

		public Vector2 LHPACEFHPCB;

		public float AMKGOJBJIKL;
	}

	private abstract class PBLPDBHNCJI : ScriptableRenderPass
	{
		protected static readonly int DJPMMGJLPLI = Shader.PropertyToID("_DitherFadeCenterPixels");

		protected static readonly int KAOEPOLGMLL = Shader.PropertyToID("_DitherFadeInnerRadiusPixels");

		protected static readonly int HGFKABHLLFO = Shader.PropertyToID("_DitherFadeOuterRadiusPixels");

		protected static readonly int PGIHOCIIEEG = Shader.PropertyToID("_DitherFadeDebugColor");

		protected static readonly int MKGCLINICAL = Shader.PropertyToID("_DitherFadeDebugLineWidthPixels");

		protected RenderTargetIdentifier OAKPLHAKBLC;

		protected RenderTargetIdentifier DDKBKPGMPMJ;

		protected DFBFPIPEODI.IOGMJKPENJG AOKHNOKFMIC;

		public override void Configure(CommandBuffer FJIJPJEHALB, RenderTextureDescriptor DMJNMCJOIGK)
		{
			ConfigureTarget(OAKPLHAKBLC, DDKBKPGMPMJ);
			ConfigureClear(ClearFlag.None, Color.black);
		}

		protected static bool KHJMECKLPGG(Vector2 IMBDBDFDNLH)
		{
			if (KHJMECKLPGG(IMBDBDFDNLH.x))
			{
				return KHJMECKLPGG(IMBDBDFDNLH.y);
			}
			return false;
		}

		protected static bool KHJMECKLPGG(float IMBDBDFDNLH)
		{
			if (!float.IsNaN(IMBDBDFDNLH))
			{
				return !float.IsInfinity(IMBDBDFDNLH);
			}
			return false;
		}

		protected static void OPOFDDDMODC(MaterialPropertyBlock POAAELKFHKN, LLCFFLNCMNB LJCDACMECBD)
		{
			POAAELKFHKN.Clear();
			POAAELKFHKN.SetVector(DJPMMGJLPLI, new Vector4(LJCDACMECBD.HGDMGONCBIF.x, LJCDACMECBD.HGDMGONCBIF.y, 0f, 0f));
			POAAELKFHKN.SetVector(KAOEPOLGMLL, new Vector4(LJCDACMECBD.LHPACEFHPCB.x * LJCDACMECBD.AMKGOJBJIKL, LJCDACMECBD.LHPACEFHPCB.y * LJCDACMECBD.AMKGOJBJIKL, 0f, 0f));
			POAAELKFHKN.SetVector(HGFKABHLLFO, new Vector4(LJCDACMECBD.LHPACEFHPCB.x, LJCDACMECBD.LHPACEFHPCB.y, 0f, 0f));
		}

		protected static bool DGOAHLFKHBM(DFBFPIPEODI.IOGMJKPENJG MJCKAFAFJCH, int HCBMFFJGLCJ, int DFMNOEMKJHK, out Rect POKKCPOOJMK)
		{
			Rect bFLFAKGJMIP = MJCKAFAFJCH.BFLFAKGJMIP;
			Rect rect = ((MJCKAFAFJCH.NLCOEKOMBIN > 0 && MJCKAFAFJCH.CAJCBBGEAAG > 0) ? new Rect(0f, 0f, MJCKAFAFJCH.NLCOEKOMBIN, MJCKAFAFJCH.CAJCBBGEAAG) : bFLFAKGJMIP);
			if (HCBMFFJGLCJ <= 0 || DFMNOEMKJHK <= 0 || rect.width <= 0f || rect.height <= 0f || bFLFAKGJMIP.width <= 0f || bFLFAKGJMIP.height <= 0f)
			{
				POKKCPOOJMK = Rect.zero;
				return false;
			}
			float num = (float)HCBMFFJGLCJ / rect.width;
			float num2 = (float)DFMNOEMKJHK / rect.height;
			POKKCPOOJMK = new Rect((bFLFAKGJMIP.x - rect.x) * num, (bFLFAKGJMIP.y - rect.y) * num2, bFLFAKGJMIP.width * num, bFLFAKGJMIP.height * num2);
			if (KHJMECKLPGG(POKKCPOOJMK.x) && KHJMECKLPGG(POKKCPOOJMK.y) && KHJMECKLPGG(POKKCPOOJMK.width) && KHJMECKLPGG(POKKCPOOJMK.height) && POKKCPOOJMK.width > 0f)
			{
				return POKKCPOOJMK.height > 0f;
			}
			return false;
		}

		protected static bool DIHGKIPBKJC(Rect POKKCPOOJMK, AEPBCEIOEAI.JIILCACAPAD FHPEIBHNCNJ, out LLCFFLNCMNB LJCDACMECBD)
		{
			LJCDACMECBD = default;
			if (!FHPEIBHNCNJ.AFFJPPPMDLD)
			{
				return false;
			}
			Vector2 vector = new Vector2(POKKCPOOJMK.x + FHPEIBHNCNJ.AFHEICMMMNH.x * POKKCPOOJMK.width, POKKCPOOJMK.y + FHPEIBHNCNJ.AFHEICMMMNH.y * POKKCPOOJMK.height);
			Vector2 vector2 = new Vector2(FHPEIBHNCNJ.EMMLLMCKAIC.x * POKKCPOOJMK.width, FHPEIBHNCNJ.EMMLLMCKAIC.y * POKKCPOOJMK.height);
			if (!KHJMECKLPGG(vector) || !KHJMECKLPGG(vector2) || vector2.x <= 0.0001f || vector2.y <= 0.0001f)
			{
				return false;
			}
			LJCDACMECBD = new LLCFFLNCMNB
			{
				AFFJPPPMDLD = true,
				HGDMGONCBIF = vector,
				LHPACEFHPCB = vector2,
				AMKGOJBJIKL = Mathf.Clamp01(FHPEIBHNCNJ.AMKGOJBJIKL)
			};
			return true;
		}

		protected static bool BIFGKHAADKH(LLCFFLNCMNB LJCDACMECBD, Rect POKKCPOOJMK, out Rect EFGCBPCBEPL)
		{
			Vector2 vector = LJCDACMECBD.HGDMGONCBIF - LJCDACMECBD.LHPACEFHPCB - Vector2.one * 2f;
			Vector2 vector2 = LJCDACMECBD.HGDMGONCBIF + LJCDACMECBD.LHPACEFHPCB + Vector2.one * 2f;
			vector.x = Mathf.Clamp(vector.x, POKKCPOOJMK.xMin, POKKCPOOJMK.xMax);
			vector.y = Mathf.Clamp(vector.y, POKKCPOOJMK.yMin, POKKCPOOJMK.yMax);
			vector2.x = Mathf.Clamp(vector2.x, POKKCPOOJMK.xMin, POKKCPOOJMK.xMax);
			vector2.y = Mathf.Clamp(vector2.y, POKKCPOOJMK.yMin, POKKCPOOJMK.yMax);
			if (vector.x >= vector2.x || vector.y >= vector2.y)
			{
				EFGCBPCBEPL = Rect.zero;
				return false;
			}
			float xmin = Mathf.Floor(vector.x);
			float ymin = Mathf.Floor(vector.y);
			float xmax = Mathf.Ceil(vector2.x);
			float ymax = Mathf.Ceil(vector2.y);
			EFGCBPCBEPL = Rect.MinMaxRect(xmin, ymin, xmax, ymax);
			if (EFGCBPCBEPL.width > 0f)
			{
				return EFGCBPCBEPL.height > 0f;
			}
			return false;
		}
	}

	private sealed class BMCLBNLIMEF : PBLPDBHNCJI
	{
		private static readonly int JMBBKHLGNJC = Shader.PropertyToID("_DitherOverallFade");

		private readonly DarKovDitherStencilMaskFeature DNCPDCJEAIG;

		private readonly MaterialPropertyBlock LAOAOIJMHON = new MaterialPropertyBlock();

		private Material APJIAODODGM;

		private Material NAHDIHFHLDG;

		public override void Execute(ScriptableRenderContext LBAGFFMFJLC, ref RenderingData GJCEDKMLBNI)
		{
			DFBFPIPEODI dFBFPIPEODI = (DFBFPIPEODI.IIIIEDEGGIB ? DFBFPIPEODI.IMEHFOJFKKB : null);
			Camera camera = GJCEDKMLBNI.cameraData.camera;
			if (dFBFPIPEODI == null || AOKHNOKFMIC == null || camera == null || !dFBFPIPEODI.CEDHNIFHMFA(DNCPDCJEAIG, camera) || !DNCPDCJEAIG.ELDHINGOKJM(APJIAODODGM) || !DNCPDCJEAIG.ELDHINGOKJM(NAHDIHFHLDG))
			{
				return;
			}
			RenderTextureDescriptor cameraTargetDescriptor = GJCEDKMLBNI.cameraData.cameraTargetDescriptor;
			int hCBMFFJGLCJ = Mathf.Max(1, cameraTargetDescriptor.width);
			int dFMNOEMKJHK = Mathf.Max(1, cameraTargetDescriptor.height);
			if (!PBLPDBHNCJI.DGOAHLFKHBM(AOKHNOKFMIC, hCBMFFJGLCJ, dFMNOEMKJHK, out var POKKCPOOJMK))
			{
				dFBFPIPEODI.IBFCOIIGPMD("StencilLifecycleInvalid", "The active Camera target raster viewport is invalid.", camera);
				dFBFPIPEODI.HMAPHAIBCOJ(AOKHNOKFMIC.JCAJPCFPADE, 0, 0, 0);
				return;
			}
			CommandBuffer commandBuffer = CommandBufferPool.Get("DarKovDither.MaskPass");
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			num += IFGLOALKJAM(commandBuffer, POKKCPOOJMK, 0, APJIAODODGM);
			num += IFGLOALKJAM(commandBuffer, POKKCPOOJMK, 1, APJIAODODGM);
			num += IFGLOALKJAM(commandBuffer, POKKCPOOJMK, 2, NAHDIHFHLDG);
			num += IFGLOALKJAM(commandBuffer, POKKCPOOJMK, 3, NAHDIHFHLDG);
			for (int i = 0; i < AOKHNOKFMIC.NFKNKDOGBHB.Count; i++)
			{
				DFBFPIPEODI.HBPJILMBODP hBPJILMBODP = AOKHNOKFMIC.NFKNKDOGBHB.get_Item(i);
				if (!(hBPJILMBODP.AOLFOMDJIEE == null) && hBPJILMBODP.AOLFOMDJIEE.enabled && hBPJILMBODP.AOLFOMDJIEE.gameObject.activeInHierarchy)
				{
					Material material = ((hBPJILMBODP.OLCEAJBHLEC == ((DNCPDCJEAIG.settings != null) ? DNCPDCJEAIG.settings.group23StencilBit : 32)) ? NAHDIHFHLDG : APJIAODODGM);
					commandBuffer.SetGlobalFloat(JMBBKHLGNJC, Mathf.Clamp01(hBPJILMBODP.IAKHIFGELJH));
					int num4 = 0;
					for (int j = 0; j < hBPJILMBODP.AAOBCHFABCN; j++)
					{
						commandBuffer.DrawRenderer(hBPJILMBODP.AOLFOMDJIEE, material, j, 1);
						num4++;
					}
					if (num4 > 0)
					{
						num2++;
						num3 += num4;
					}
				}
			}
			commandBuffer.SetGlobalFloat(JMBBKHLGNJC, 0f);
			LBAGFFMFJLC.ExecuteCommandBuffer(commandBuffer);
			CommandBufferPool.Release(commandBuffer);
			DIEEMPACFEJ(num, num2, num3);
			dFBFPIPEODI.HMAPHAIBCOJ(AOKHNOKFMIC.JCAJPCFPADE, num, num2, num3);
		}

		private int IFGLOALKJAM(CommandBuffer FJIJPJEHALB, Rect POKKCPOOJMK, int HBEALIHDADG, Material GBHHJDCNCLH)
		{
			if (!PBLPDBHNCJI.DIHGKIPBKJC(POKKCPOOJMK, AOKHNOKFMIC.BJDAOKGEDCI[HBEALIHDADG], out var LJCDACMECBD))
			{
				return 0;
			}
			if (!PBLPDBHNCJI.BIFGKHAADKH(LJCDACMECBD, POKKCPOOJMK, out var EFGCBPCBEPL))
			{
				return 0;
			}
			PBLPDBHNCJI.OPOFDDDMODC(LAOAOIJMHON, LJCDACMECBD);
			FJIJPJEHALB.EnableScissorRect(EFGCBPCBEPL);
			FJIJPJEHALB.DrawProcedural(Matrix4x4.identity, GBHHJDCNCLH, 0, MeshTopology.Triangles, 3, 1, LAOAOIJMHON);
			FJIJPJEHALB.DisableScissorRect();
			return 1;
		}

		public void NKNEIOMHCII(RenderTargetIdentifier DMIPLIAOLLE, RenderTargetIdentifier MIPNNKLNAMF, Material PAGGKNCCNMK, Material BNECLIOGICC, DFBFPIPEODI.IOGMJKPENJG MJCKAFAFJCH)
		{
			OAKPLHAKBLC = DMIPLIAOLLE;
			DDKBKPGMPMJ = MIPNNKLNAMF;
			APJIAODODGM = PAGGKNCCNMK;
			NAHDIHFHLDG = BNECLIOGICC;
			AOKHNOKFMIC = MJCKAFAFJCH;
		}

		public BMCLBNLIMEF(DarKovDitherStencilMaskFeature AGFOOEIJDHF)
		{
			DNCPDCJEAIG = AGFOOEIJDHF;
		}
	}

	private sealed class MJFFGAHOGND : PBLPDBHNCJI
	{
		private static readonly Color[] GBNBGBDCCAC = new Color[4]
		{
			new Color(1f, 0.15f, 0.15f, 0.8f),
			new Color(0.15f, 1f, 0.25f, 0.8f),
			new Color(0.2f, 0.45f, 1f, 0.8f),
			new Color(1f, 0.8f, 0.1f, 0.8f)
		};

		private readonly DarKovDitherStencilMaskFeature DNCPDCJEAIG;

		private readonly MaterialPropertyBlock LAOAOIJMHON = new MaterialPropertyBlock();

		private Material JFHODMIFPNM;

		private int LGAFDGLBHMI;

		private float FEDDDCIMHHK;

		public override void Execute(ScriptableRenderContext LBAGFFMFJLC, ref RenderingData GJCEDKMLBNI)
		{
			if (AOKHNOKFMIC == null || !DNCPDCJEAIG.ELDHINGOKJM(JFHODMIFPNM))
			{
				return;
			}
			RenderTextureDescriptor cameraTargetDescriptor = GJCEDKMLBNI.cameraData.cameraTargetDescriptor;
			int hCBMFFJGLCJ = Mathf.Max(1, cameraTargetDescriptor.width);
			int dFMNOEMKJHK = Mathf.Max(1, cameraTargetDescriptor.height);
			if (!PBLPDBHNCJI.DGOAHLFKHBM(AOKHNOKFMIC, hCBMFFJGLCJ, dFMNOEMKJHK, out var POKKCPOOJMK))
			{
				return;
			}
			CommandBuffer commandBuffer = CommandBufferPool.Get("DarKovDither.AreaDebug");
			int num = 0;
			for (int i = 0; i < 4; i++)
			{
				if ((LGAFDGLBHMI == 0 || LGAFDGLBHMI == i + 1) && PBLPDBHNCJI.DIHGKIPBKJC(POKKCPOOJMK, AOKHNOKFMIC.BJDAOKGEDCI[i], out var LJCDACMECBD) && PBLPDBHNCJI.BIFGKHAADKH(LJCDACMECBD, POKKCPOOJMK, out var EFGCBPCBEPL))
				{
					PBLPDBHNCJI.OPOFDDDMODC(LAOAOIJMHON, LJCDACMECBD);
					LAOAOIJMHON.SetColor(PBLPDBHNCJI.PGIHOCIIEEG, GBNBGBDCCAC[i]);
					LAOAOIJMHON.SetFloat(PBLPDBHNCJI.MKGCLINICAL, FEDDDCIMHHK);
					commandBuffer.EnableScissorRect(EFGCBPCBEPL);
					commandBuffer.DrawProcedural(Matrix4x4.identity, JFHODMIFPNM, 2, MeshTopology.Triangles, 3, 1, LAOAOIJMHON);
					commandBuffer.DisableScissorRect();
					PIEPEOMHIME(i + 1, LJCDACMECBD);
					num++;
				}
			}
			LBAGFFMFJLC.ExecuteCommandBuffer(commandBuffer);
			CommandBufferPool.Release(commandBuffer);
			LastAreaDebugDrawCount = num;
		}

		public MJFFGAHOGND(DarKovDitherStencilMaskFeature AGFOOEIJDHF)
		{
			DNCPDCJEAIG = AGFOOEIJDHF;
		}

		public void NKNEIOMHCII(RenderTargetIdentifier DMIPLIAOLLE, RenderTargetIdentifier MIPNNKLNAMF, Material GBHHJDCNCLH, DFBFPIPEODI.IOGMJKPENJG MJCKAFAFJCH, int HBEALIHDADG, float AILKGMJMCAD)
		{
			OAKPLHAKBLC = DMIPLIAOLLE;
			DDKBKPGMPMJ = MIPNNKLNAMF;
			JFHODMIFPNM = GBHHJDCNCLH;
			AOKHNOKFMIC = MJCKAFAFJCH;
			LGAFDGLBHMI = Mathf.Clamp(HBEALIHDADG, 0, 4);
			FEDDDCIMHHK = Mathf.Max(0.5f, AILKGMJMCAD);
		}
	}

	private const string MaskShaderPath = "Assets/ShaderLab/GF2URP/environment/DarKovDitherStencilMask.shader";

	private const string MaskShaderName = "Hidden/GF2/DarKovDitherStencilMask";

	private const string ErrorShaderName = "Hidden/InternalErrorShader";

	private const int RequiredShaderPassCount = 3;

	public Settings settings = new Settings();

	private Shader _maskShader;

	private Material _group01Material;

	private Material _group23Material;

	private Material _debugMaterial;

	private BMCLBNLIMEF _maskPass;

	private MJFFGAHOGND _debugPass;

	private static readonly LNJNGEKCCCF[] LastAreaObservations = new LNJNGEKCCCF[4];

	[CompilerGenerated]
	private static int KNHMIBEIPAH__BackingField;

	[CompilerGenerated]
	private static int MOJKIILOLMA__BackingField;

	[CompilerGenerated]
	private static int HABJBNFJBAK__BackingField;

	[CompilerGenerated]
	private static int DKNIONLLLAM__BackingField;

	[CompilerGenerated]
	private static int HKLCLMDPOCL__BackingField;

	[CompilerGenerated]
	private static bool LEIJEEKEPIF__BackingField;

	[CompilerGenerated]
	private static int HPBNJBPDGHG__BackingField;

	public static int LastCircleDrawCount
	{
		[CompilerGenerated]
		get
		{
			return KNHMIBEIPAH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KNHMIBEIPAH__BackingField = value;
		}
	}

	public static int LastOverallRendererDrawCount
	{
		[CompilerGenerated]
		get
		{
			return MOJKIILOLMA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MOJKIILOLMA__BackingField = value;
		}
	}

	public static int LastOverallSubmeshDrawCount
	{
		[CompilerGenerated]
		get
		{
			return HABJBNFJBAK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HABJBNFJBAK__BackingField = value;
		}
	}

	public static int LastTotalMaskDrawCount
	{
		[CompilerGenerated]
		get
		{
			return DKNIONLLLAM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DKNIONLLLAM__BackingField = value;
		}
	}

	public static int LastOpaqueMaskDrawCount
	{
		get
		{
			//IL_0002: Expected Obj, but got I4
			return ((Array)3).Length;
		}
	}

	public static int LastAreaDebugDrawCount
	{
		[CompilerGenerated]
		get
		{
			return HKLCLMDPOCL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HKLCLMDPOCL__BackingField = value;
		}
	}

	public static bool LastAreaDebugEnabled
	{
		[CompilerGenerated]
		get
		{
			return LEIJEEKEPIF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LEIJEEKEPIF__BackingField = value;
		}
	}

	public static int LastAreaDebugSelection
	{
		[CompilerGenerated]
		get
		{
			return HPBNJBPDGHG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HPBNJBPDGHG__BackingField = value;
		}
	}

	private static bool IsAreaDebugAvailable
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public static bool HKLJPGLJPKN(Camera NBKOHMKKJII, out DarKovDitherStencilMaskFeature JCBPLPAGNLE, out string FBLHNGMBNDD)
	{
		JCBPLPAGNLE = null;
		FBLHNGMBNDD = "<unavailable>";
		UniversalRenderPipelineAsset universalRenderPipelineAsset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
		if (universalRenderPipelineAsset == null)
		{
			universalRenderPipelineAsset = GraphicsSettings.renderPipelineAsset as UniversalRenderPipelineAsset;
		}
		if (universalRenderPipelineAsset == null || NBKOHMKKJII == null)
		{
			return false;
		}
		UniversalAdditionalCameraData component = NBKOHMKKJII.GetComponent<UniversalAdditionalCameraData>();
		int index = ((component != null) ? component.GetRenderer() : (-1));
		ScriptableRenderer scriptableRenderer = ((component != null) ? component.scriptableRenderer : universalRenderPipelineAsset.scriptableRenderer);
		ScriptableRendererData rendererData = universalRenderPipelineAsset.GetRendererData(index);
		FBLHNGMBNDD = ((rendererData != null) ? rendererData.name : "<null>");
		if (rendererData == null || scriptableRenderer == null || scriptableRenderer.rendererFeatures == null)
		{
			return false;
		}
		List<ScriptableRendererFeature> rendererFeatures = scriptableRenderer.rendererFeatures;
		for (int i = 0; i < rendererFeatures.Count; i++)
		{
			JCBPLPAGNLE = rendererFeatures.get_Item(i) as DarKovDitherStencilMaskFeature;
			if (JCBPLPAGNLE != null)
			{
				return true;
			}
		}
		return false;
	}

	private static void ENPJHGECKHN(Material GBHHJDCNCLH, int KLNMOMLKAIA)
	{
		int value = Mathf.Clamp(KLNMOMLKAIA, 1, 255);
		GBHHJDCNCLH.SetInt("_DitherFadeStencilRef", value);
		GBHHJDCNCLH.SetInt("_DitherFadeStencilWriteMask", value);
	}

	public override void Create()
	{
		if (settings == null)
		{
			settings = new Settings();
		}
		_maskPass = new BMCLBNLIMEF(this)
		{
			renderPassEvent = settings.opaquePassEvent
		};
		_debugPass = new MJFFGAHOGND(this)
		{
			renderPassEvent = RenderPassEvent.BeforeRenderingPostProcessing
		};
	}

	public static bool DMHGNMMOILF(out DarKovDitherStencilMaskFeature JCBPLPAGNLE)
	{
		JCBPLPAGNLE = null;
		UniversalRenderPipelineAsset universalRenderPipelineAsset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
		if (universalRenderPipelineAsset == null)
		{
			universalRenderPipelineAsset = GraphicsSettings.renderPipelineAsset as UniversalRenderPipelineAsset;
		}
		if (universalRenderPipelineAsset == null || universalRenderPipelineAsset.scriptableRenderer == null || universalRenderPipelineAsset.scriptableRenderer.rendererFeatures == null)
		{
			return false;
		}
		List<ScriptableRendererFeature> rendererFeatures = universalRenderPipelineAsset.scriptableRenderer.rendererFeatures;
		for (int i = 0; i < rendererFeatures.Count; i++)
		{
			JCBPLPAGNLE = rendererFeatures.get_Item(i) as DarKovDitherStencilMaskFeature;
			if (JCBPLPAGNLE != null)
			{
				return true;
			}
		}
		return false;
	}

	private static void PIEPEOMHIME(int HAFHGKGKKKO, LLCFFLNCMNB LJCDACMECBD)
	{
		int num = HAFHGKGKKKO - 1;
		if (num >= 0 && num < LastAreaObservations.Length)
		{
			LastAreaObservations[num] = new LNJNGEKCCCF
			{
				AFFJPPPMDLD = LJCDACMECBD.AFFJPPPMDLD,
				HGDMGONCBIF = LJCDACMECBD.HGDMGONCBIF,
				FLONPJCKBHB = LJCDACMECBD.LHPACEFHPCB * LJCDACMECBD.AMKGOJBJIKL,
				LHPACEFHPCB = LJCDACMECBD.LHPACEFHPCB
			};
		}
	}

	public void CFHCKMNIMIC(bool ECACABAAFDJ, int HAFHGKGKKKO = 0)
	{
		if (settings == null)
		{
			settings = new Settings();
		}
		settings.enableAreaDebug = false;
		settings.debugAreaIndex = 0;
		if (!settings.enable)
		{
			KCNKPIGLDPK();
			SetActive(active: false);
		}
		else
		{
			IAIKMFGAGHD();
			SetActive(active: true);
		}
	}

	private static void JGKGDADMFCD()
	{
		LastCircleDrawCount = 0;
		LastOverallRendererDrawCount = 0;
		LastOverallSubmeshDrawCount = 0;
		LastTotalMaskDrawCount = 0;
	}

	private static bool HBKFNGNHKHI(Material GBHHJDCNCLH)
	{
		if (GBHHJDCNCLH != null && GBHHJDCNCLH.shader != null)
		{
			return GBHHJDCNCLH.shader.name != "Hidden/InternalErrorShader";
		}
		return false;
	}

	private void KCNKPIGLDPK()
	{
		MOIGCCBIKOO();
		IAIKMFGAGHD();
		if (_maskShader != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(_maskShader);
		}
		_maskShader = null;
	}

	private bool IEBKIEICIKH(bool NGINJFDOCHC, bool OGICGCKPJHJ, out string AJLHBJPOONA, out string DIGAPNDCMDI)
	{
		AJLHBJPOONA = null;
		DIGAPNDCMDI = null;
		if (!FAEBMOKFFGH(_maskShader))
		{
			KCNKPIGLDPK();
			_maskShader = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Shader>("Assets/ShaderLab/GF2URP/environment/DarKovDitherStencilMask.shader");
		}
		if (_maskShader == null)
		{
			AJLHBJPOONA = "MaskShaderUnavailable";
			DIGAPNDCMDI = "The DarKov mask Shader could not be loaded. path=Assets/ShaderLab/GF2URP/environment/DarKovDitherStencilMask.shader, name=Hidden/GF2/DarKovDitherStencilMask.";
			return false;
		}
		if (_maskShader.name != "Hidden/GF2/DarKovDitherStencilMask" || !_maskShader.isSupported)
		{
			AJLHBJPOONA = "MaskShaderInvalid";
			DIGAPNDCMDI = "The loaded DarKov mask Shader is invalid. path=Assets/ShaderLab/GF2URP/environment/DarKovDitherStencilMask.shader, name=" + _maskShader.name + ", supported=" + _maskShader.isSupported + ".";
			return false;
		}
		if (NGINJFDOCHC && (!ELDHINGOKJM(_group01Material) || !ELDHINGOKJM(_group23Material)))
		{
			MOIGCCBIKOO();
			_group01Material = CoreUtils.CreateEngineMaterial(_maskShader);
			_group23Material = CoreUtils.CreateEngineMaterial(_maskShader);
			if (_group01Material != null)
			{
				ENPJHGECKHN(_group01Material, settings.group01StencilBit);
			}
			if (_group23Material != null)
			{
				ENPJHGECKHN(_group23Material, settings.group23StencilBit);
			}
		}
		if (OGICGCKPJHJ && !ELDHINGOKJM(_debugMaterial))
		{
			IAIKMFGAGHD();
			_debugMaterial = CoreUtils.CreateEngineMaterial(_maskShader);
		}
		Material material = (NGINJFDOCHC ? _group01Material : _debugMaterial);
		if (!ELDHINGOKJM(material))
		{
			AJLHBJPOONA = "MaskMaterialUnavailable";
			DIGAPNDCMDI = "The DarKov mask Material could not be created from Assets/ShaderLab/GF2URP/environment/DarKovDitherStencilMask.shader.";
			return false;
		}
		if (material.passCount < 3)
		{
			AJLHBJPOONA = "MaskShaderPassInvalid";
			DIGAPNDCMDI = "The DarKov mask Shader pass count is invalid. path=Assets/ShaderLab/GF2URP/environment/DarKovDitherStencilMask.shader, passCount=" + material.passCount + ", required=" + 3 + ".";
			return false;
		}
		return true;
	}

	private static void DIEEMPACFEJ(int FJGKKOOOIHJ, int PNBHNFDLNIB, int DAMIHLJNNBK)
	{
		LastCircleDrawCount = FJGKKOOOIHJ;
		LastOverallRendererDrawCount = PNBHNFDLNIB;
		LastOverallSubmeshDrawCount = DAMIHLJNNBK;
		LastTotalMaskDrawCount = FJGKKOOOIHJ + DAMIHLJNNBK;
	}

	public void ICGIODECPKP(bool ECACABAAFDJ)
	{
		if (settings == null)
		{
			settings = new Settings();
		}
		settings.enable = ECACABAAFDJ;
		if (!ECACABAAFDJ)
		{
			JGKGDADMFCD();
			NDLGPLFMGCI(DOPNDNCHIAB: false, 0);
			KCNKPIGLDPK();
			SetActive(active: false);
		}
		else
		{
			SetActive(active: true);
		}
	}

	private static void NDLGPLFMGCI(bool DOPNDNCHIAB, int LFINFBDFFJP)
	{
		LastAreaDebugDrawCount = 0;
		LastAreaDebugEnabled = DOPNDNCHIAB;
		LastAreaDebugSelection = Mathf.Clamp(LFINFBDFFJP, 0, 4);
		for (int i = 0; i < LastAreaObservations.Length; i++)
		{
			LastAreaObservations[i] = default;
		}
	}

	public static bool BMJGGPFCCPF(int HAFHGKGKKKO, out LNJNGEKCCCF NHPKFHGLKPI)
	{
		int num = HAFHGKGKKKO - 1;
		if (num < 0 || num >= LastAreaObservations.Length)
		{
			NHPKFHGLKPI = default;
			return false;
		}
		NHPKFHGLKPI = LastAreaObservations[num];
		return NHPKFHGLKPI.AFFJPPPMDLD;
	}

	private void MOIGCCBIKOO()
	{
		CoreUtils.Destroy(_group01Material);
		CoreUtils.Destroy(_group23Material);
		_group01Material = null;
		_group23Material = null;
	}

	private void OnDisable()
	{
		JGKGDADMFCD();
		NDLGPLFMGCI(DOPNDNCHIAB: false, 0);
		KCNKPIGLDPK();
	}

	private void IAIKMFGAGHD()
	{
		CoreUtils.Destroy(_debugMaterial);
		_debugMaterial = null;
	}

	private bool ELDHINGOKJM(Material GBHHJDCNCLH)
	{
		if (HBKFNGNHKHI(GBHHJDCNCLH))
		{
			return GBHHJDCNCLH.shader == _maskShader;
		}
		return false;
	}

	private static bool FAEBMOKFFGH(Shader MGCLDCEJCGD)
	{
		if (MGCLDCEJCGD != null)
		{
			return MGCLDCEJCGD.name != "Hidden/InternalErrorShader";
		}
		return false;
	}

	public override void AddRenderPasses(ScriptableRenderer PIKMELFJMGI, ref RenderingData GJCEDKMLBNI)
	{
		if (GJCEDKMLBNI.cameraData.renderType != CameraRenderType.Base)
		{
			return;
		}
		Camera camera = GJCEDKMLBNI.cameraData.camera;
		if (camera == null || camera != AEPBCEIOEAI.EIAFEBKMFFJ)
		{
			return;
		}
		DFBFPIPEODI dFBFPIPEODI = (DFBFPIPEODI.IIIIEDEGGIB ? DFBFPIPEODI.IMEHFOJFKKB : null);
		bool flag = settings != null && settings.enable;
		bool flag2 = settings != null && IsAreaDebugAvailable && settings.enableAreaDebug;
		if ((!flag && !flag2) || dFBFPIPEODI == null)
		{
			return;
		}
		if (!dFBFPIPEODI.CEDHNIFHMFA(this, camera))
		{
			dFBFPIPEODI.EAAOGEBCGMN(camera);
		}
		if (!dFBFPIPEODI.CEDHNIFHMFA(this, camera) || !dFBFPIPEODI.LMFGJOBGGJM(this, camera, out var MJCKAFAFJCH))
		{
			return;
		}
		if (_maskPass == null || _debugPass == null)
		{
			Create();
		}
		string AJLHBJPOONA = null;
		string DIGAPNDCMDI = null;
		if (_maskPass == null || _debugPass == null || !IEBKIEICIKH(flag, flag2, out AJLHBJPOONA, out DIGAPNDCMDI))
		{
			dFBFPIPEODI.IBFCOIIGPMD(AJLHBJPOONA ?? "MaskResourceUnavailable", DIGAPNDCMDI ?? "The active RendererFeature could not initialize the DarKov mask resources.", camera);
			return;
		}
		JGKGDADMFCD();
		NDLGPLFMGCI(flag2, (settings != null) ? settings.debugAreaIndex : 0);
		if (flag)
		{
			_maskPass.renderPassEvent = settings.opaquePassEvent;
			_maskPass.NKNEIOMHCII(PIKMELFJMGI.cameraColorTarget, PIKMELFJMGI.cameraDepthTarget, _group01Material, _group23Material, MJCKAFAFJCH);
			dFBFPIPEODI.PLLCNGODHDL(MJCKAFAFJCH.JCAJPCFPADE);
			PIKMELFJMGI.EnqueuePass(_maskPass);
		}
		if (flag2)
		{
			_debugPass.NKNEIOMHCII(PIKMELFJMGI.cameraColorTarget, PIKMELFJMGI.cameraDepthTarget, _debugMaterial, MJCKAFAFJCH, settings.debugAreaIndex, settings.debugLineWidthPixels);
			PIKMELFJMGI.EnqueuePass(_debugPass);
		}
	}
}
