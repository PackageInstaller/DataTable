using System;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class VisionOcclusionFeature : ScriptableRendererFeature
{
	[Serializable]
	public class Settings
	{
		[Range(4f, 32f)]
		[Header("RayMarch (Occlusion)")]
		public int MaxSteps = 16;

		[Range(0.0001f, 0.02f)]
		public float Epsilon = 0.0001f;

		[Range(0f, 5f)]
		public float JitterStrength = 1.5f;

		public bool EnableTemporal;

		[Range(0f, 0.5f)]
		public float HistoryBlend = 0.02f;

		[Range(0f, 0.5f)]
		public float HistoryClipMean = 0.08f;

		[Range(0f, 5f)]
		[HideInInspector]
		public float AlwaysRadiusJitter = 0.15f;

		[Range(0.1f, 5f)]
		[HideInInspector]
		public float AlwaysRadiusFalloff = 0.35f;

		[HideInInspector]
		[Range(0.01f, 10f)]
		public float SpotRadiusFalloff = 0.4f;

		[HideInInspector]
		[Range(0.01f, 1f)]
		public float SpotAngleFalloff = 0.06f;

		[Range(0f, 32f)]
		public float ViewShapeFeatherPixels = 8f;

		[Range(0f, 5f)]
		public float ViewShapeJunctionSmoothness;

		[Range(0f, 3f)]
		public float OcclusionEdgeFalloff = 0.08f;

		[Range(0.25f, 8f)]
		public float OcclusionEdgeHardness = 4f;

		[Range(0f, 20f)]
		public float HeightAlwaysVisibleFull = 4.4f;

		[Range(0f, 5f)]
		public float HeightAlwaysVisibleFeather = 4.4f;

		[Range(0.05f, 4f)]
		public float HeightAlwaysVisibleCurve = 0.4f;

		[Range(0f, 16f)]
		public float Softness = 16f;

		[Range(0.1f, 1.5f)]
		[Header("Render Resolution")]
		public float RTScale = 0.15f;

		[Header("Screen Space RT Limit")]
		public bool EnableMaxScreenSpaceRTSize = true;

		[Range(64f, 4096f)]
		public int MaxScreenSpaceRTSize = 512;

		[Header("Visual")]
		public Color FogColor = new Color(0.45f, 0.48f, 0.5f, 1f);

		[Range(0f, 2f)]
		public float FogStrength = 1f;

		[HideInInspector]
		[Range(0f, 1f)]
		public float DimStrength = 0.75f;

		[Header("GameView Occluder Debug")]
		public bool EnableOccluderDebugOverlay;

		public Color OccluderDebugFillColor = new Color(0f, 0.75f, 1f, 0.25f);

		[Header("Blur")]
		public bool EnableSpatialBlur = true;

		[Range(0f, 10f)]
		public float BlurRadius = 1.57f;

		[Range(0.1f, 5f)]
		public float BlurSigma = 1.55f;

		[Range(0f, 0.2f)]
		[Header("Vision Surface Bias")]
		public float VisionSurfaceBias = 0.05f;

		[Header("Render Pass")]
		public RenderPassEvent PassEvent = RenderPassEvent.AfterRenderingTransparents;

		[Header("Debug")]
		public FKOCDCCPHAG DebugMode;
	}

	public class MJCPCGIDJCO
	{
		public Texture FAFNPIONEHO;

		public Vector3 OCJLGOIBFNE;

		public Vector2 EGFGMHOGHHP;

		public Texture2D ABMHDAJPEBC;

		public Texture2D OHIFEPNBLJP;

		public readonly Vector4[] KOMOPPALEIA = new Vector4[4];

		public int IBJLKEFPOCH;

		public int KAACDCOIKBJ;

		public void NIJCKENBIHJ()
		{
			FAFNPIONEHO = null;
			OCJLGOIBFNE = Vector3.zero;
			EGFGMHOGHHP = Vector2.zero;
			ABMHDAJPEBC = null;
			OHIFEPNBLJP = null;
			Array.Clear(KOMOPPALEIA, 0, KOMOPPALEIA.Length);
			IBJLKEFPOCH = 0;
			KAACDCOIKBJ = 0;
		}
	}

	public enum FKOCDCCPHAG
	{
		Final,
		HeightReveal
	}

	private class IIHMONCKEND : ScriptableRenderPass
	{
		private Material PKOCOFNEEPE;

		private RenderTargetIdentifier IIOIDJFHIDG;

		private Settings JLGHAFBMMJN;

		private MJCPCGIDJCO OODGHJHLMFL;

		private RenderTexture CPOEBFPOKOL;

		private RenderTexture DJMLPEKFPOP;

		private RenderTexture ONLHLFBFJIP;

		private RenderTexture BCPEJICOKDO;

		private bool ICDIJLKJHGE = true;

		private Matrix4x4 ANEDDPGCGBD;

		private float JBHBHEMFLLP = -1f;

		private int GAOEACOABMD = -1;

		private int OOAFKPHDPKL = -1;

		private float AKCHEEFCGLD = 1f;

		private bool NIIAMAKMBED;

		private float CPBIOJCDCDH;

		private float MBKMNNOCAMA;

		private float DBKKEEJFMPB;

		private float FIGIAACEBLB;

		private float NELHDCBFMJK;

		private Vector2 AMPEHNKAJEG;

		private Vector2 LAMIMJDJNCC;

		private Vector4 DBEBBAOIJEM;

		private int GLPLPALNGPF = int.MinValue;

		private readonly int JDKOLNGKEMF = Shader.PropertyToID("_TempOccOnly");

		private static readonly int MMKAICCAFNE = Shader.PropertyToID("_SDFTex");

		private static readonly int CGGIOENCLAN = Shader.PropertyToID("_SDFCenterWS");

		private static readonly int AKHIGGJDJHJ = Shader.PropertyToID("_SDFAreaSize");

		private static readonly int KEINNMNHEDP = Shader.PropertyToID("_SDFWorldScale");

		private static readonly int EAONGGINLKI = Shader.PropertyToID("_SDFTexelWorldSize");

		private static readonly int ENGIGAHNDCL = Shader.PropertyToID("_OcclusionEps");

		private static readonly int MDMOBBFJODJ = Shader.PropertyToID("_MinStep");

		private static readonly int FHIEJAKBJNE = Shader.PropertyToID("_MaxSteps");

		private static readonly int MPEIALKIJLJ = Shader.PropertyToID("_Softness");

		private static readonly int GEMLCFEMMOD = Shader.PropertyToID("_HistoryTex");

		private static readonly int FCBOAOELFAH = Shader.PropertyToID("_PrevVP");

		private static readonly int IFHJEBECECA = Shader.PropertyToID("_LowResTexelSize");

		private static readonly int OBIMIAGEPEG = Shader.PropertyToID("_FrameIndex");

		private static readonly int DOIJKGAFHED = Shader.PropertyToID("_BlueNoiseTex");

		private static readonly int DNKKAHFIDED = Shader.PropertyToID("_JitterStrength");

		private static readonly int KNJDJFFALGP = Shader.PropertyToID("_HistoryBlend");

		private static readonly int DLMNDGLPAJG = Shader.PropertyToID("_HistoryClipMean");

		private static readonly int BMIFDIFECOK = Shader.PropertyToID("_HistoryValid");

		private static readonly int NJAEMHDIBMF = Shader.PropertyToID("_AlwaysRadius");

		private static readonly int PHGBJFMNDLG = Shader.PropertyToID("_SpotRadius");

		private static readonly int FDKHCANLCKD = Shader.PropertyToID("_SpotAngleDeg");

		private static readonly int JGOMKDDAGNE = Shader.PropertyToID("_PlayerPosWS");

		private static readonly int DNAIBMNHFOG = Shader.PropertyToID("_PlayerForwardWS");

		private static readonly int PFLBOMNJAAN = Shader.PropertyToID("_PlayerGroundPlane");

		private static readonly int EPOIBHMNFBK = Shader.PropertyToID("_ViewShapeFeatherPixels");

		private static readonly int DKEFAHAOHAH = Shader.PropertyToID("_ViewShapeJunctionSmoothness");

		private static readonly int ODBCIAANLFF = Shader.PropertyToID("_OcclusionEdgeFalloff");

		private static readonly int DEJDCDGIADH = Shader.PropertyToID("_OcclusionEdgeHardness");

		private static readonly int ONFICLAGBKL = Shader.PropertyToID("_HeightAlwaysVisibleFull");

		private static readonly int BPMNFFKICLG = Shader.PropertyToID("_HeightAlwaysVisibleFeather");

		private static readonly int EHIMJOEKJDD = Shader.PropertyToID("_HeightAlwaysVisibleCurve");

		private static readonly int KPKLFPFKCBI = Shader.PropertyToID("_ExtraVisionSources");

		private static readonly int AMMEHNBPKKB = Shader.PropertyToID("_ExtraVisionSourceCount");

		private static readonly int FDFFKLDEPJI = Shader.PropertyToID("_SpotLightCookieTex");

		private static readonly int PHALJMKFDJA = Shader.PropertyToID("_BlueNoiseTex_TexelSize");

		private static readonly int LIGGHMHJGCC = Shader.PropertyToID("_InverseVP");

		private static readonly int KDEFIPDPHBA = Shader.PropertyToID("_LowResScale");

		private static readonly int MNPDMHIIAGM = Shader.PropertyToID("_DimStrength");

		private static readonly int ALANMABBBMH = Shader.PropertyToID("_VisionSurfaceBias");

		private static readonly int PCKLPKHIGPH = Shader.PropertyToID("_VisionDebugMode");

		private bool PJPOPAHALPG(float NLDFNLJKJHG, float BKJFIEKPAEH, float KGGMHHMGPLO, float FEHMAEODAJG, float GJEIGJDEICP, Vector2 LMFIEOAPFCM, Vector2 NBLIMBOILEO, Vector4 NEBJBEBLLOD, int DFNGLKIOJEH)
		{
			if (!NIIAMAKMBED)
			{
				return false;
			}
			bool flag = NEBJBEBLLOD.y >= 0.5f;
			bool flag2 = DBEBBAOIJEM.y >= 0.5f;
			if (Mathf.Approximately(CPBIOJCDCDH, NLDFNLJKJHG) && Mathf.Approximately(MBKMNNOCAMA, BKJFIEKPAEH) && Mathf.Approximately(DBKKEEJFMPB, KGGMHHMGPLO) && Mathf.Approximately(FIGIAACEBLB, FEHMAEODAJG) && Mathf.Approximately(NELHDCBFMJK, GJEIGJDEICP) && Mathf.Approximately(AMPEHNKAJEG.x, LMFIEOAPFCM.x) && Mathf.Approximately(AMPEHNKAJEG.y, LMFIEOAPFCM.y) && Mathf.Approximately(LAMIMJDJNCC.x, NBLIMBOILEO.x) && Mathf.Approximately(LAMIMJDJNCC.y, NBLIMBOILEO.y) && GLPLPALNGPF == DFNGLKIOJEH && flag == flag2)
			{
				if (flag)
				{
					return Mathf.Approximately(DBEBBAOIJEM.x, NEBJBEBLLOD.x);
				}
				return true;
			}
			return false;
		}

		private static float DMHBAGBNKLN(float NLDFNLJKJHG, float BKJFIEKPAEH, float KGGMHHMGPLO, float KEPJMFDLKDN)
		{
			if (!KHJMECKLPGG(NLDFNLJKJHG) || !KHJMECKLPGG(BKJFIEKPAEH) || !KHJMECKLPGG(KGGMHHMGPLO) || !KHJMECKLPGG(KEPJMFDLKDN) || KEPJMFDLKDN <= 0f || NLDFNLJKJHG <= 0f || BKJFIEKPAEH <= NLDFNLJKJHG || KGGMHHMGPLO <= 0f || KGGMHHMGPLO >= 359f)
			{
				return 0f;
			}
			float b = BKJFIEKPAEH - NLDFNLJKJHG;
			return Mathf.Min(KEPJMFDLKDN, Mathf.Min(NLDFNLJKJHG, b));
		}

		private static bool PLFNCBNIBIC(out Vector2 LMFIEOAPFCM, out Vector2 NBLIMBOILEO)
		{
			Vector4 globalVector = Shader.GetGlobalVector(JGOMKDDAGNE);
			Vector4 globalVector2 = Shader.GetGlobalVector(DNAIBMNHFOG);
			LMFIEOAPFCM = new Vector2(globalVector.x, globalVector.z);
			NBLIMBOILEO = new Vector2(globalVector2.x, globalVector2.z);
			if (!KHJMECKLPGG(LMFIEOAPFCM.x) || !KHJMECKLPGG(LMFIEOAPFCM.y) || !KHJMECKLPGG(NBLIMBOILEO.x) || !KHJMECKLPGG(NBLIMBOILEO.y))
			{
				return false;
			}
			float sqrMagnitude = NBLIMBOILEO.sqrMagnitude;
			if (sqrMagnitude <= 1E-08f)
			{
				NBLIMBOILEO = Vector2.zero;
				return true;
			}
			NBLIMBOILEO /= Mathf.Sqrt(sqrMagnitude);
			return true;
		}

		public override void Configure(CommandBuffer FJIJPJEHALB, RenderTextureDescriptor DMJNMCJOIGK)
		{
			int FGCMPAFPBJP = Mathf.Max(1, Mathf.RoundToInt((float)DMJNMCJOIGK.width * JLGHAFBMMJN.RTScale));
			int KLCPEBDGJAM = Mathf.Max(1, Mathf.RoundToInt((float)DMJNMCJOIGK.height * JLGHAFBMMJN.RTScale));
			IHKFNKMAIMI(ref FGCMPAFPBJP, ref KLCPEBDGJAM, JLGHAFBMMJN);
			float a = (float)FGCMPAFPBJP / (float)Mathf.Max(1, DMJNMCJOIGK.width);
			float b = (float)KLCPEBDGJAM / (float)Mathf.Max(1, DMJNMCJOIGK.height);
			AKCHEEFCGLD = Mathf.Min(a, b);
			RenderTextureDescriptor desc = DMJNMCJOIGK;
			desc.width = FGCMPAFPBJP;
			desc.height = KLCPEBDGJAM;
			desc.depthBufferBits = 0;
			desc.msaaSamples = 1;
			desc.bindMS = false;
			desc.colorFormat = RenderTextureFormat.RHalf;
			desc.sRGB = false;
			desc.useMipMap = false;
			desc.autoGenerateMips = false;
			if (DJMLPEKFPOP == null || DJMLPEKFPOP.width != desc.width || DJMLPEKFPOP.height != desc.height)
			{
				DHPAKKJBBDH();
				DJMLPEKFPOP = new RenderTexture(desc);
				DJMLPEKFPOP.Create();
			}
			if (JLGHAFBMMJN.EnableTemporal)
			{
				if (CPOEBFPOKOL == null || CPOEBFPOKOL.width != desc.width || CPOEBFPOKOL.height != desc.height)
				{
					BEEPOOMDFIN();
					CPOEBFPOKOL = new RenderTexture(desc)
					{
						name = "VisionVisibilityHistory"
					};
					CPOEBFPOKOL.Create();
					KANLGOMGDGH();
				}
			}
			else
			{
				BEEPOOMDFIN();
			}
			if (JLGHAFBMMJN.EnableSpatialBlur)
			{
				if (ONLHLFBFJIP == null || BCPEJICOKDO == null || ONLHLFBFJIP.width != desc.width || ONLHLFBFJIP.height != desc.height || BCPEJICOKDO.width != desc.width || BCPEJICOKDO.height != desc.height)
				{
					FAJOOFJBOHA();
					ONLHLFBFJIP = new RenderTexture(desc)
					{
						name = "VisionVisibilityBlurTemp"
					};
					ONLHLFBFJIP.Create();
					BCPEJICOKDO = new RenderTexture(desc)
					{
						name = "VisionVisibilityBlurred"
					};
					BCPEJICOKDO.Create();
				}
			}
			else
			{
				FAJOOFJBOHA();
			}
			if (PKOCOFNEEPE != null)
			{
				PKOCOFNEEPE.SetVector(IFHJEBECECA, new Vector2(1f / (float)desc.width, 1f / (float)desc.height));
				PKOCOFNEEPE.SetFloat(KDEFIPDPHBA, AKCHEEFCGLD);
			}
		}

		private void BEEPOOMDFIN()
		{
			if (CPOEBFPOKOL != null)
			{
				CPOEBFPOKOL.Release();
				UnityEngine.Object.DestroyImmediate(CPOEBFPOKOL);
				CPOEBFPOKOL = null;
			}
			KANLGOMGDGH();
		}

		private static bool KHJMECKLPGG(float IMBDBDFDNLH)
		{
			if (!float.IsNaN(IMBDBDFDNLH))
			{
				return !float.IsInfinity(IMBDBDFDNLH);
			}
			return false;
		}

		private void JLCLHFKLGHN(CommandBuffer FJIJPJEHALB, Texture FMLEMOGGEMA)
		{
			FJIJPJEHALB.SetGlobalTexture(GlobalVisionVisibilityTex, FMLEMOGGEMA);
			Shader.SetGlobalTexture(GlobalVisionVisibilityTex, FMLEMOGGEMA);
			Vector4 value = ((FMLEMOGGEMA != null) ? new Vector4(1f / (float)Mathf.Max(1, FMLEMOGGEMA.width), 1f / (float)Mathf.Max(1, FMLEMOGGEMA.height), FMLEMOGGEMA.width, FMLEMOGGEMA.height) : Vector4.zero);
			FJIJPJEHALB.SetGlobalVector(GlobalVisionVisibilityTexelSize, value);
			Shader.SetGlobalVector(GlobalVisionVisibilityTexelSize, value);
			FJIJPJEHALB.SetGlobalTexture(GlobalVisionFogMaskTex, (Texture)null);
			FJIJPJEHALB.SetGlobalColor(GlobalVisionFogColor, JLGHAFBMMJN.FogColor);
			FJIJPJEHALB.SetGlobalFloat(GlobalVisionFogStrength, Mathf.Max(0f, JLGHAFBMMJN.FogStrength));
			FJIJPJEHALB.SetGlobalInt(GlobalVisionDebugMode, (int)JLGHAFBMMJN.DebugMode);
			FJIJPJEHALB.SetGlobalFloat(GlobalHeightAlwaysVisibleFull, JLGHAFBMMJN.HeightAlwaysVisibleFull);
			FJIJPJEHALB.SetGlobalFloat(GlobalHeightAlwaysVisibleFeather, Mathf.Max(0f, JLGHAFBMMJN.HeightAlwaysVisibleFeather));
			FJIJPJEHALB.SetGlobalFloat(GlobalHeightAlwaysVisibleCurve, (JLGHAFBMMJN.HeightAlwaysVisibleCurve > 0f) ? JLGHAFBMMJN.HeightAlwaysVisibleCurve : 0.4f);
			bool enableOccluderDebugOverlay = JLGHAFBMMJN.EnableOccluderDebugOverlay;
			Texture texture = ((enableOccluderDebugOverlay && OODGHJHLMFL != null) ? OODGHJHLMFL.FAFNPIONEHO : null);
			Vector3 vector = ((enableOccluderDebugOverlay && OODGHJHLMFL != null) ? OODGHJHLMFL.OCJLGOIBFNE : Vector3.zero);
			Vector2 vector2 = ((enableOccluderDebugOverlay && OODGHJHLMFL != null) ? OODGHJHLMFL.EGFGMHOGHHP : Vector2.zero);
			FJIJPJEHALB.SetGlobalTexture(GlobalVisionSDFTex, texture);
			FJIJPJEHALB.SetGlobalVector(GlobalVisionSDFCenterWS, new Vector4(vector.x, 0f, vector.z, 0f));
			FJIJPJEHALB.SetGlobalVector(GlobalVisionSDFAreaSize, new Vector4(vector2.x, vector2.y, 0f, 0f));
			float value2 = 0f;
			if (texture != null && vector2.x > 0f && vector2.y > 0f)
			{
				value2 = Mathf.Min(vector2.x, vector2.y) * 0.70710677f;
			}
			FJIJPJEHALB.SetGlobalFloat(GlobalVisionSDFWorldScale, value2);
			FJIJPJEHALB.SetGlobalVector(GlobalVisionOccluderDebugParams, new Vector4(enableOccluderDebugOverlay ? 1f : 0f, 0f, 0f, 0f));
			FJIJPJEHALB.SetGlobalColor(GlobalVisionOccluderDebugFillColor, JLGHAFBMMJN.OccluderDebugFillColor);
		}

		private static void IHKFNKMAIMI(ref int FGCMPAFPBJP, ref int KLCPEBDGJAM, Settings JLGHAFBMMJN)
		{
			FGCMPAFPBJP = Mathf.Max(1, FGCMPAFPBJP);
			KLCPEBDGJAM = Mathf.Max(1, KLCPEBDGJAM);
			if (JLGHAFBMMJN != null && JLGHAFBMMJN.EnableMaxScreenSpaceRTSize)
			{
				int num = Mathf.Max(1, JLGHAFBMMJN.MaxScreenSpaceRTSize);
				int num2 = Mathf.Max(FGCMPAFPBJP, KLCPEBDGJAM);
				if (num2 > num)
				{
					float num3 = (float)num / (float)num2;
					FGCMPAFPBJP = Mathf.Max(1, Mathf.RoundToInt((float)FGCMPAFPBJP * num3));
					KLCPEBDGJAM = Mathf.Max(1, Mathf.RoundToInt((float)KLCPEBDGJAM * num3));
				}
			}
		}

		private void FAJOOFJBOHA()
		{
			if (ONLHLFBFJIP != null)
			{
				ONLHLFBFJIP.Release();
				UnityEngine.Object.DestroyImmediate(ONLHLFBFJIP);
				ONLHLFBFJIP = null;
			}
			if (BCPEJICOKDO != null)
			{
				BCPEJICOKDO.Release();
				UnityEngine.Object.DestroyImmediate(BCPEJICOKDO);
				BCPEJICOKDO = null;
			}
		}

		public void DHPAKKJBBDH()
		{
			if (DJMLPEKFPOP != null)
			{
				DJMLPEKFPOP.Release();
				UnityEngine.Object.DestroyImmediate(DJMLPEKFPOP);
				DJMLPEKFPOP = null;
			}
			BEEPOOMDFIN();
			FAJOOFJBOHA();
		}

		public void NKNEIOMHCII(Material DJJEAPHOLIM, RenderTargetIdentifier IKFIGPANENK, Settings JLGHAFBMMJN, MJCPCGIDJCO OODGHJHLMFL)
		{
			PKOCOFNEEPE = DJJEAPHOLIM;
			IIOIDJFHIDG = IKFIGPANENK;
			this.JLGHAFBMMJN = JLGHAFBMMJN;
			this.OODGHJHLMFL = OODGHJHLMFL;
			if (!(PKOCOFNEEPE == null))
			{
				if ((bool)OODGHJHLMFL.FAFNPIONEHO)
				{
					Texture fAFNPIONEHO = OODGHJHLMFL.FAFNPIONEHO;
					Vector2 eGFGMHOGHHP = OODGHJHLMFL.EGFGMHOGHHP;
					Vector3 oCJLGOIBFNE = OODGHJHLMFL.OCJLGOIBFNE;
					PKOCOFNEEPE.SetTexture(MMKAICCAFNE, fAFNPIONEHO);
					PKOCOFNEEPE.SetVector(CGGIOENCLAN, new Vector4(oCJLGOIBFNE.x, 0f, oCJLGOIBFNE.z, 0f));
					PKOCOFNEEPE.SetVector(AKHIGGJDJHJ, new Vector4(eGFGMHOGHHP.x, eGFGMHOGHHP.y, 0f, 0f));
					float num = Mathf.Min(eGFGMHOGHHP.x, eGFGMHOGHHP.y);
					PKOCOFNEEPE.SetFloat(KEINNMNHEDP, num * 0.70710677f);
					float num2 = eGFGMHOGHHP.x / (float)Mathf.Max(1, fAFNPIONEHO.width);
					float num3 = eGFGMHOGHHP.y / (float)Mathf.Max(1, fAFNPIONEHO.height);
					PKOCOFNEEPE.SetVector(EAONGGINLKI, new Vector4(num2, num3, fAFNPIONEHO.width, fAFNPIONEHO.height));
					float num4 = Mathf.Min(num2, num3);
					float num5 = Mathf.Max(JLGHAFBMMJN.Epsilon, num4 * 0.8f);
					float value = num5 * 0.5f;
					PKOCOFNEEPE.SetFloat(ENGIGAHNDCL, num5);
					PKOCOFNEEPE.SetFloat(MDMOBBFJODJ, value);
				}
				else
				{
					PKOCOFNEEPE.SetTexture(MMKAICCAFNE, null);
				}
				PKOCOFNEEPE.SetInt(FHIEJAKBJNE, JLGHAFBMMJN.MaxSteps);
				PKOCOFNEEPE.SetFloat(MPEIALKIJLJ, JLGHAFBMMJN.Softness);
				PKOCOFNEEPE.SetVectorArray(KPKLFPFKCBI, OODGHJHLMFL.KOMOPPALEIA);
				PKOCOFNEEPE.SetInt(AMMEHNBPKKB, Mathf.Clamp(OODGHJHLMFL.IBJLKEFPOCH, 0, 4));
				if (OODGHJHLMFL.ABMHDAJPEBC != null)
				{
					PKOCOFNEEPE.SetTexture(DOIJKGAFHED, OODGHJHLMFL.ABMHDAJPEBC);
					PKOCOFNEEPE.SetVector(PHALJMKFDJA, new Vector4(1f / (float)OODGHJHLMFL.ABMHDAJPEBC.width, 1f / (float)OODGHJHLMFL.ABMHDAJPEBC.height, OODGHJHLMFL.ABMHDAJPEBC.width, OODGHJHLMFL.ABMHDAJPEBC.height));
				}
			}
		}

		private void KANLGOMGDGH()
		{
			ICDIJLKJHGE = true;
			JBHBHEMFLLP = -1f;
			GAOEACOABMD = -1;
			OOAFKPHDPKL = -1;
			GLPLPALNGPF = int.MinValue;
			NIIAMAKMBED = false;
		}

		private void BMODJCGAEBB()
		{
			if (!(PKOCOFNEEPE == null))
			{
				if (JLGHAFBMMJN.DebugMode == FKOCDCCPHAG.Final)
				{
					PKOCOFNEEPE.DisableKeyword("_VISION_DEBUG");
				}
				else
				{
					PKOCOFNEEPE.EnableKeyword("_VISION_DEBUG");
				}
				PKOCOFNEEPE.SetInt(PCKLPKHIGPH, (int)JLGHAFBMMJN.DebugMode);
			}
		}

		public override void Execute(ScriptableRenderContext LBAGFFMFJLC, ref RenderingData GJCEDKMLBNI)
		{
			bool enableTemporal = JLGHAFBMMJN.EnableTemporal;
			if (!(PKOCOFNEEPE == null) && !(DJMLPEKFPOP == null) && (!enableTemporal || !(CPOEBFPOKOL == null)) && (!JLGHAFBMMJN.EnableSpatialBlur || (!(ONLHLFBFJIP == null) && !(BCPEJICOKDO == null))) && !(PKOCOFNEEPE.shader == null) && !(PKOCOFNEEPE.shader.name == "Hidden/InternalErrorShader"))
			{
				float globalFloat = Shader.GetGlobalFloat(NJAEMHDIBMF);
				float globalFloat2 = Shader.GetGlobalFloat(PHGBJFMNDLG);
				float globalFloat3 = Shader.GetGlobalFloat(FDKHCANLCKD);
				float num = Mathf.Max(0f, JLGHAFBMMJN.ViewShapeFeatherPixels);
				float num2 = DMHBAGBNKLN(globalFloat, globalFloat2, globalFloat3, JLGHAFBMMJN.ViewShapeJunctionSmoothness);
				Vector4 globalVector = Shader.GetGlobalVector(PFLBOMNJAAN);
				bool flag = PLFNCBNIBIC(out var LMFIEOAPFCM, out var NBLIMBOILEO);
				int kAACDCOIKBJ = OODGHJHLMFL.KAACDCOIKBJ;
				bool flag2 = !enableTemporal || ICDIJLKJHGE || GAOEACOABMD != DJMLPEKFPOP.width || OOAFKPHDPKL != DJMLPEKFPOP.height || !Mathf.Approximately(JBHBHEMFLLP, AKCHEEFCGLD) || !flag || !PJPOPAHALPG(globalFloat, globalFloat2, globalFloat3, num, num2, LMFIEOAPFCM, NBLIMBOILEO, globalVector, kAACDCOIKBJ);
				CommandBuffer commandBuffer = CommandBufferPool.Get("VisionOcclusion");
				Camera camera = GJCEDKMLBNI.cameraData.camera;
				Matrix4x4 aNEDDPGCGBD = GL.GetGPUProjectionMatrix(camera.projectionMatrix, renderIntoTexture: true) * camera.worldToCameraMatrix;
				PKOCOFNEEPE.SetMatrix(LIGGHMHJGCC, aNEDDPGCGBD.inverse);
				PKOCOFNEEPE.SetFloat(DNKKAHFIDED, JLGHAFBMMJN.JitterStrength);
				PKOCOFNEEPE.SetFloat(BMIFDIFECOK, flag2 ? 0f : 1f);
				PKOCOFNEEPE.SetFloat(EPOIBHMNFBK, num);
				PKOCOFNEEPE.SetFloat(DKEFAHAOHAH, num2);
				PKOCOFNEEPE.SetFloat(MNPDMHIIAGM, JLGHAFBMMJN.DimStrength);
				PKOCOFNEEPE.SetFloat(ODBCIAANLFF, JLGHAFBMMJN.OcclusionEdgeFalloff);
				PKOCOFNEEPE.SetFloat(DEJDCDGIADH, JLGHAFBMMJN.OcclusionEdgeHardness);
				PKOCOFNEEPE.SetFloat(ONFICLAGBKL, JLGHAFBMMJN.HeightAlwaysVisibleFull);
				PKOCOFNEEPE.SetFloat(BPMNFFKICLG, Mathf.Max(0f, JLGHAFBMMJN.HeightAlwaysVisibleFeather));
				PKOCOFNEEPE.SetFloat(EHIMJOEKJDD, (JLGHAFBMMJN.HeightAlwaysVisibleCurve > 0f) ? JLGHAFBMMJN.HeightAlwaysVisibleCurve : 0.4f);
				PKOCOFNEEPE.SetTexture(FDFFKLDEPJI, OODGHJHLMFL.OHIFEPNBLJP);
				PKOCOFNEEPE.SetFloat(ALANMABBBMH, JLGHAFBMMJN.VisionSurfaceBias);
				BMODJCGAEBB();
				MJGOOLHFKMI();
				if (enableTemporal)
				{
					PKOCOFNEEPE.SetMatrix(FCBOAOELFAH, ANEDDPGCGBD);
					PKOCOFNEEPE.SetFloat(KNJDJFFALGP, JLGHAFBMMJN.HistoryBlend);
					PKOCOFNEEPE.SetFloat(DLMNDGLPAJG, JLGHAFBMMJN.HistoryClipMean);
					PKOCOFNEEPE.SetInt(OBIMIAGEPEG, Time.frameCount);
					commandBuffer.GetTemporaryRT(JDKOLNGKEMF, DJMLPEKFPOP.descriptor);
					commandBuffer.Blit(null, JDKOLNGKEMF, PKOCOFNEEPE, 0);
					commandBuffer.SetGlobalTexture(GEMLCFEMMOD, new RenderTargetIdentifier(CPOEBFPOKOL));
					commandBuffer.Blit(JDKOLNGKEMF, DJMLPEKFPOP, PKOCOFNEEPE, 1);
					commandBuffer.Blit(DJMLPEKFPOP, CPOEBFPOKOL);
				}
				else
				{
					commandBuffer.Blit(null, DJMLPEKFPOP, PKOCOFNEEPE, 0);
				}
				Texture fMLEMOGGEMA = DJMLPEKFPOP;
				if (JLGHAFBMMJN.EnableSpatialBlur)
				{
					PKOCOFNEEPE.SetFloat("_BlurRadius", JLGHAFBMMJN.BlurRadius);
					PKOCOFNEEPE.SetFloat("_BlurSigma", JLGHAFBMMJN.BlurSigma);
					commandBuffer.Blit(DJMLPEKFPOP, ONLHLFBFJIP, PKOCOFNEEPE, 3);
					commandBuffer.Blit(ONLHLFBFJIP, BCPEJICOKDO, PKOCOFNEEPE, 4);
					fMLEMOGGEMA = BCPEJICOKDO;
				}
				JLCLHFKLGHN(commandBuffer, fMLEMOGGEMA);
				if (enableTemporal)
				{
					ANEDDPGCGBD = aNEDDPGCGBD;
					GAOEACOABMD = DJMLPEKFPOP.width;
					OOAFKPHDPKL = DJMLPEKFPOP.height;
					JBHBHEMFLLP = AKCHEEFCGLD;
					CPBIOJCDCDH = globalFloat;
					MBKMNNOCAMA = globalFloat2;
					DBKKEEJFMPB = globalFloat3;
					FIGIAACEBLB = num;
					NELHDCBFMJK = num2;
					AMPEHNKAJEG = LMFIEOAPFCM;
					LAMIMJDJNCC = NBLIMBOILEO;
					DBEBBAOIJEM = globalVector;
					GLPLPALNGPF = kAACDCOIKBJ;
					NIIAMAKMBED = flag;
					ICDIJLKJHGE = false;
					commandBuffer.ReleaseTemporaryRT(JDKOLNGKEMF);
				}
				LBAGFFMFJLC.ExecuteCommandBuffer(commandBuffer);
				CommandBufferPool.Release(commandBuffer);
			}
		}

		public override void FrameCleanup(CommandBuffer FJIJPJEHALB)
		{
		}

		private void MJGOOLHFKMI()
		{
			if (!(PKOCOFNEEPE == null))
			{
				if (JLGHAFBMMJN.EnableTemporal)
				{
					PKOCOFNEEPE.EnableKeyword("_VISION_TEMPORAL");
				}
				else
				{
					PKOCOFNEEPE.DisableKeyword("_VISION_TEMPORAL");
				}
			}
		}
	}

	public const int ExtraVisionSourceCapacity = 4;

	private const string ShaderPath = "Assets/ShaderLab/GF2URP/FogOfWar/VisionOcclusion.shader";

	private const string ShaderName = "Hidden/VisionOcclusion";

	private const string TemporalKeyword = "_VISION_TEMPORAL";

	private const float FullCircleSpotAngleDeg = 359f;

	private const int RequiredShaderPassCount = 5;

	public MJCPCGIDJCO runtimeData = new MJCPCGIDJCO();

	public Settings settings = new Settings();

	private static readonly int GlobalVisionVisibilityTex = Shader.PropertyToID("_VisionVisibilityTex");

	private static readonly int GlobalVisionVisibilityTexelSize = Shader.PropertyToID("_VisionVisibilityTex_TexelSize");

	private static readonly int GlobalVisionFogMaskTex = Shader.PropertyToID("_VisionFogMaskTex");

	private static readonly int GlobalVisionFogColor = Shader.PropertyToID("_VisionFogColor");

	private static readonly int GlobalVisionFogStrength = Shader.PropertyToID("_VisionFogStrength");

	private static readonly int GlobalVisionSDFTex = Shader.PropertyToID("_VisionSDFTex");

	private static readonly int GlobalVisionSDFCenterWS = Shader.PropertyToID("_VisionSDFCenterWS");

	private static readonly int GlobalVisionSDFAreaSize = Shader.PropertyToID("_VisionSDFAreaSize");

	private static readonly int GlobalVisionSDFWorldScale = Shader.PropertyToID("_VisionSDFWorldScale");

	private static readonly int GlobalVisionOccluderDebugParams = Shader.PropertyToID("_VisionOccluderDebugParams");

	private static readonly int GlobalVisionOccluderDebugFillColor = Shader.PropertyToID("_VisionOccluderDebugFillColor");

	private static readonly int GlobalVisionDebugMode = Shader.PropertyToID("_VisionDebugMode");

	private static readonly int GlobalHeightAlwaysVisibleFull = Shader.PropertyToID("_HeightAlwaysVisibleFull");

	private static readonly int GlobalHeightAlwaysVisibleFeather = Shader.PropertyToID("_HeightAlwaysVisibleFeather");

	private static readonly int GlobalHeightAlwaysVisibleCurve = Shader.PropertyToID("_HeightAlwaysVisibleCurve");

	private IIHMONCKEND _pass;

	private Shader _autoShader;

	private Material _autoMat;

	private bool _loggedShaderInfo;

	private bool _loggedInvalidPassCount;

	private bool ELDHINGOKJM()
	{
		if (_autoMat != null && _autoMat.shader != null)
		{
			return _autoMat.shader.name != "Hidden/InternalErrorShader";
		}
		return false;
	}

	private void KMJLONAOCHM()
	{
		if (!ELDHINGOKJM())
		{
			if (_autoMat != null)
			{
				UnityEngine.Object.Destroy(_autoMat);
				_autoMat = null;
			}
			if (_autoShader == null)
			{
				_autoShader = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Shader>("Assets/ShaderLab/GF2URP/FogOfWar/VisionOcclusion.shader");
			}
			if (_autoShader == null)
			{
				LoggerHelper.Error("[VisionOcclusionFeature] Shader asset not found: Assets/ShaderLab/GF2URP/FogOfWar/VisionOcclusion.shader (Hidden/VisionOcclusion)");
				return;
			}
			_autoMat = new Material(_autoShader)
			{
				name = "VisionOcclusion_AutoMat",
				hideFlags = HideFlags.HideAndDontSave
			};
			_loggedShaderInfo = false;
			_loggedInvalidPassCount = false;
			HGMMKJAJMKD();
		}
	}

	public void MCGIACGGMJJ()
	{
		Shader.SetGlobalTexture(GlobalVisionVisibilityTex, null);
		Shader.SetGlobalVector(GlobalVisionVisibilityTexelSize, Vector4.zero);
		Shader.SetGlobalTexture(GlobalVisionFogMaskTex, null);
		Shader.SetGlobalColor(GlobalVisionFogColor, Color.clear);
		Shader.SetGlobalFloat(GlobalVisionFogStrength, 0f);
		Shader.SetGlobalTexture(GlobalVisionSDFTex, null);
		Shader.SetGlobalVector(GlobalVisionSDFCenterWS, Vector4.zero);
		Shader.SetGlobalVector(GlobalVisionSDFAreaSize, Vector4.zero);
		Shader.SetGlobalFloat(GlobalVisionSDFWorldScale, 0f);
		Shader.SetGlobalVector(GlobalVisionOccluderDebugParams, Vector4.zero);
		Shader.SetGlobalColor(GlobalVisionOccluderDebugFillColor, Color.clear);
		Shader.SetGlobalInt(GlobalVisionDebugMode, 0);
		Shader.SetGlobalFloat(GlobalHeightAlwaysVisibleFull, 0f);
		Shader.SetGlobalFloat(GlobalHeightAlwaysVisibleFeather, 0f);
		Shader.SetGlobalFloat(GlobalHeightAlwaysVisibleCurve, 0f);
	}

	private void HGMMKJAJMKD()
	{
		if (!_loggedShaderInfo && !(_autoShader == null) && !(_autoMat == null))
		{
			_loggedShaderInfo = true;
			if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Fog))
			{
				LoggerHelper.Info(string.Format("[VisionOcclusionFeature] Shader loaded. path={0}, name={1}, supported={2}, passCount={3}", "Assets/ShaderLab/GF2URP/FogOfWar/VisionOcclusion.shader", _autoShader.name, _autoShader.isSupported, _autoMat.passCount));
			}
		}
	}

	public override void Create()
	{
		if (_pass == null)
		{
			_pass = new IIHMONCKEND();
		}
		_pass.renderPassEvent = settings.PassEvent;
	}

	private void GHBLNMKICMI()
	{
		if (_autoMat != null)
		{
			UnityEngine.Object.Destroy(_autoMat);
			_autoMat = null;
		}
		if (_autoShader != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(_autoShader);
			_autoShader = null;
		}
		_loggedShaderInfo = false;
		_loggedInvalidPassCount = false;
	}

	private bool FCNDNHOAKIC()
	{
		if (_autoMat == null)
		{
			return false;
		}
		if (_autoMat.passCount >= 5)
		{
			return true;
		}
		if (!_loggedInvalidPassCount)
		{
			_loggedInvalidPassCount = true;
			LoggerHelper.Error(string.Format("[VisionOcclusionFeature] Shader pass count is invalid. path={0}, name={1}, supported={2}, passCount={3}, required={4}. Vision occlusion pass is skipped.", "Assets/ShaderLab/GF2URP/FogOfWar/VisionOcclusion.shader", _autoShader?.name, _autoShader?.isSupported, _autoMat.passCount, 5));
		}
		return false;
	}

	public override void AddRenderPasses(ScriptableRenderer PIKMELFJMGI, ref RenderingData GJCEDKMLBNI)
	{
		KMJLONAOCHM();
		if (ELDHINGOKJM() && FCNDNHOAKIC())
		{
			CameraData cameraData = GJCEDKMLBNI.cameraData;
			if (UniversalRenderPipeline.IsGameCamera(cameraData.camera) && cameraData.renderType == CameraRenderType.Base)
			{
				RenderTargetIdentifier iKFIGPANENK = (PIKMELFJMGI as ForwardRenderer).FetchColor0Target().Identifier();
				_pass.renderPassEvent = settings.PassEvent;
				_pass.NKNEIOMHCII(_autoMat, iKFIGPANENK, settings, runtimeData);
				PIKMELFJMGI.EnqueuePass(_pass);
			}
		}
	}

	private void OnDisable()
	{
		MCGIACGGMJJ();
		if (_pass != null)
		{
			_pass.DHPAKKJBBDH();
		}
		GHBLNMKICMI();
	}
}
