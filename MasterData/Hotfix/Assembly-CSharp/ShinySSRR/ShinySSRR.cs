using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.Rendering.Universal.Internal;

namespace ShinySSRR;

public class ShinySSRR : ScriptableRendererFeature
{
	private class IBKHAHHAGLN : ScriptableRenderPass
	{
		private enum IHDLKCPDOFE
		{
			CopyExact,
			SSRSurf,
			Resolve,
			BlurHoriz,
			BlurVert,
			Debug,
			Combine,
			CombineWithCompare,
			GBuffPass,
			Copy,
			TemporalAccum,
			DebugDepth,
			DebugNormals,
			CopyDepth
		}

		private const string CNLOFONHCNA = "Shiny_SSRR";

		private const float EDKLBJNELMG = 0.618034f;

		private ScriptableRenderer PIKMELFJMGI;

		private static Material MJCPDMJCNDG;

		private Texture HBENEIKMMMG;

		private ShinyScreenSpaceRaytracedReflections JLGHAFBMMJN;

		private ShinySSRR KJDKCLCEFKO;

		private readonly Plane[] OLEKNNBDPEF = new Plane[6];

		private const int IKDCEIMLKFL = 5;

		private int[] NJHNCGNAKJG;

		private readonly Dictionary<Camera, RenderTexture> MJFJNKFDIOH = new Dictionary<Camera, RenderTexture>();

		private Texture2D FBCBBJFOEBK;

		private Texture2D MPHIBBPGAMN;

		private Color[] FCCBAOGFLFI;

		private static Mesh DMAPOEMPADD;

		private Mesh MFBMBMOPMMC
		{
			get
			{
				if (DMAPOEMPADD != null)
				{
					return DMAPOEMPADD;
				}
				float y = 1f;
				float y2 = 0f;
				DMAPOEMPADD = new Mesh();
				DMAPOEMPADD.SetVertices(new List<Vector3>
				{
					new Vector3(-1f, -1f, 0f),
					new Vector3(-1f, 1f, 0f),
					new Vector3(1f, -1f, 0f),
					new Vector3(1f, 1f, 0f)
				});
				DMAPOEMPADD.SetUVs(0, new List<Vector2>
				{
					new Vector2(0f, y2),
					new Vector2(0f, y),
					new Vector2(1f, y2),
					new Vector2(1f, y)
				});
				DMAPOEMPADD.SetIndices(new int[6] { 0, 1, 2, 2, 1, 3 }, MeshTopology.Triangles, 0, calculateBounds: false);
				DMAPOEMPADD.UploadMeshData(markNoLongerReadable: true);
				return DMAPOEMPADD;
			}
		}

		public override void Execute(ScriptableRenderContext LBAGFFMFJLC, ref RenderingData GJCEDKMLBNI)
		{
			Camera camera = GJCEDKMLBNI.cameraData.camera;
			if (camera.cameraType == CameraType.SceneView)
			{
				if (!JLGHAFBMMJN.showInSceneView.value)
				{
					return;
				}
			}
			else if (camera.cameraType != CameraType.Game)
			{
				return;
			}
			RenderTextureDescriptor cameraTargetDescriptor = GJCEDKMLBNI.cameraData.cameraTargetDescriptor;
			cameraTargetDescriptor.colorFormat = ((!JLGHAFBMMJN.lowPrecision.value) ? RenderTextureFormat.ARGBHalf : RenderTextureFormat.ARGB32);
			cameraTargetDescriptor.width /= JLGHAFBMMJN.downsampling.value;
			cameraTargetDescriptor.height /= JLGHAFBMMJN.downsampling.value;
			cameraTargetDescriptor.msaaSamples = 1;
			float num = 0.618034f;
			if (JLGHAFBMMJN.animatedJitter.value)
			{
				num *= (float)(Time.frameCount % 480);
			}
			Shader.SetGlobalVector(NBFCLHDDBNA.ADJLBDOHBGA, new Vector4(cameraTargetDescriptor.width, cameraTargetDescriptor.height, num, JLGHAFBMMJN.depthBias.value));
			CommandBuffer commandBuffer = null;
			RenderTargetIdentifier cameraColorTarget = PIKMELFJMGI.cameraColorTarget;
			bool flag = true;
			int count = ShinyReflections.instances.Count;
			bool flag2 = KJDKCLCEFKO.useDeferred && !JLGHAFBMMJN.skipDeferredPass.value;
			if (flag2)
			{
				flag = JLGHAFBMMJN.useReflectionsScripts.value;
				commandBuffer = CommandBufferPool.Get("Shiny_SSRR");
				ONAOKNFGKMI(commandBuffer, cameraTargetDescriptor);
				MJCPDMJCNDG.SetMatrix(NBFCLHDDBNA.IMCIICBODOB, camera.worldToCameraMatrix);
				commandBuffer.GetTemporaryRT(NBFCLHDDBNA.FDHEGPILCEK, cameraTargetDescriptor, FilterMode.Point);
				if ((count > 0) & flag)
				{
					commandBuffer.SetRenderTarget(NBFCLHDDBNA.FDHEGPILCEK);
					commandBuffer.ClearRenderTarget(clearDepth: true, clearColor: false, new Color(0f, 0f, 0f, 0f));
				}
				IJMMAGGNAPI(commandBuffer, cameraColorTarget, NBFCLHDDBNA.FDHEGPILCEK, IHDLKCPDOFE.GBuffPass);
			}
			if (count == 0 && !flag2)
			{
				return;
			}
			if ((count > 0) & flag)
			{
				bool flag3 = !flag2;
				GeometryUtility.CalculateFrustumPlanes(camera, OLEKNNBDPEF);
				for (int i = 0; i < count; i++)
				{
					ShinyReflections shinyReflections = ShinyReflections.instances.get_Item(i);
					if (shinyReflections == null)
					{
						continue;
					}
					int count2 = shinyReflections.ssrRenderers.Count;
					for (int j = 0; j < count2; j++)
					{
						ShinyReflections.EHMOMHCJCAE eHMOMHCJCAE = shinyReflections.ssrRenderers.get_Item(j);
						if (ShinyReflections.needUpdateMaterials)
						{
							eHMOMHCJCAE.PHEIOHCLKNJ(MJCPDMJCNDG);
							eHMOMHCJCAE.IAJIFEOJJJG(shinyReflections, JLGHAFBMMJN);
						}
						Renderer pIKMELFJMGI = eHMOMHCJCAE.PIKMELFJMGI;
						if (pIKMELFJMGI == null || !pIKMELFJMGI.isVisible)
						{
							continue;
						}
						if (pIKMELFJMGI.isPartOfStaticBatch)
						{
							if (eHMOMHCJCAE.BEGLFDCKGCF)
							{
								if (!GeometryUtility.TestPlanesAABB(OLEKNNBDPEF, eHMOMHCJCAE.ODGFEJMAAND))
								{
									continue;
								}
							}
							else if (eHMOMHCJCAE.KILFPECINGN != null && !GeometryUtility.TestPlanesAABB(OLEKNNBDPEF, eHMOMHCJCAE.KILFPECINGN.bounds))
							{
								continue;
							}
						}
						else if (!GeometryUtility.TestPlanesAABB(OLEKNNBDPEF, pIKMELFJMGI.bounds))
						{
							continue;
						}
						if (!eHMOMHCJCAE.GMGOIDMFEID)
						{
							eHMOMHCJCAE.LPGHBBNLIFA(MJCPDMJCNDG);
							eHMOMHCJCAE.IAJIFEOJJJG(shinyReflections, JLGHAFBMMJN);
						}
						if (eHMOMHCJCAE.CCBHILFOGIJ)
						{
							continue;
						}
						if (flag3)
						{
							flag3 = false;
							commandBuffer = CommandBufferPool.Get("Shiny_SSRR");
							ONAOKNFGKMI(commandBuffer, cameraTargetDescriptor);
							commandBuffer.GetTemporaryRT(NBFCLHDDBNA.FDHEGPILCEK, cameraTargetDescriptor, FilterMode.Point);
							commandBuffer.SetRenderTarget(NBFCLHDDBNA.FDHEGPILCEK, 0, CubemapFace.Unknown, -1);
							commandBuffer.ClearRenderTarget(clearDepth: true, clearColor: true, new Color(0f, 0f, 0f, 0f));
						}
						for (int k = 0; k < eHMOMHCJCAE.EHCDBDADGOM.Length; k++)
						{
							if (shinyReflections.subMeshMask <= 0 || ((1 << k) & shinyReflections.subMeshMask) != 0)
							{
								Material material = eHMOMHCJCAE.EHCDBDADGOM[k];
								commandBuffer.DrawRenderer(pIKMELFJMGI, material, k, 1);
							}
						}
					}
				}
				ShinyReflections.needUpdateMaterials = false;
				if (flag3)
				{
					return;
				}
			}
			RenderTextureDescriptor desc = cameraTargetDescriptor;
			desc.depthBufferBits = 0;
			commandBuffer.GetTemporaryRT(NBFCLHDDBNA.HPDAAPNEIMF, desc);
			IJMMAGGNAPI(commandBuffer, cameraColorTarget, NBFCLHDDBNA.HPDAAPNEIMF, IHDLKCPDOFE.Resolve);
			RenderTargetIdentifier renderTargetIdentifier = NBFCLHDDBNA.HPDAAPNEIMF;
			RenderTargetIdentifier iMJEPJKHLDA = renderTargetIdentifier;
			int value = JLGHAFBMMJN.blurDownsampling.value;
			desc.width /= value;
			desc.height /= value;
			for (int l = 0; l < 5; l++)
			{
				desc.width = Mathf.Max(2, desc.width / 2);
				desc.height = Mathf.Max(2, desc.height / 2);
				commandBuffer.GetTemporaryRT(NJHNCGNAKJG[l], desc, FilterMode.Bilinear);
				commandBuffer.GetTemporaryRT(NBFCLHDDBNA.LNJDFONPLCC, desc, FilterMode.Bilinear);
				IJMMAGGNAPI(commandBuffer, renderTargetIdentifier, NBFCLHDDBNA.LNJDFONPLCC, IHDLKCPDOFE.BlurHoriz);
				IJMMAGGNAPI(commandBuffer, NBFCLHDDBNA.LNJDFONPLCC, NJHNCGNAKJG[l], IHDLKCPDOFE.BlurVert);
				commandBuffer.ReleaseTemporaryRT(NBFCLHDDBNA.LNJDFONPLCC);
				renderTargetIdentifier = NJHNCGNAKJG[l];
			}
			IJMMAGGNAPI(commandBuffer, iMJEPJKHLDA, cameraColorTarget, JLGHAFBMMJN.outputMode.value switch
			{
				NGOBGFLOOHF.Final => IHDLKCPDOFE.Combine, 
				NGOBGFLOOHF.SideBySideComparison => IHDLKCPDOFE.CombineWithCompare, 
				NGOBGFLOOHF.DebugDepth => IHDLKCPDOFE.DebugDepth, 
				NGOBGFLOOHF.DebugDeferredNormals => IHDLKCPDOFE.DebugNormals, 
				_ => IHDLKCPDOFE.Debug, 
			});
			if (JLGHAFBMMJN.stopNaN.value)
			{
				RenderTextureDescriptor cameraTargetDescriptor2 = GJCEDKMLBNI.cameraData.cameraTargetDescriptor;
				cameraTargetDescriptor2.depthBufferBits = 0;
				cameraTargetDescriptor2.msaaSamples = 1;
				commandBuffer.GetTemporaryRT(NBFCLHDDBNA.PMACFFHBGEH, cameraTargetDescriptor2);
				IJMMAGGNAPI(commandBuffer, cameraColorTarget, NBFCLHDDBNA.PMACFFHBGEH, IHDLKCPDOFE.CopyExact);
				IJMMAGGNAPI(commandBuffer, NBFCLHDDBNA.PMACFFHBGEH, cameraColorTarget, IHDLKCPDOFE.CopyExact);
			}
			for (int m = 0; m < NJHNCGNAKJG.Length; m++)
			{
				commandBuffer.ReleaseTemporaryRT(NJHNCGNAKJG[m]);
			}
			commandBuffer.ReleaseTemporaryRT(NBFCLHDDBNA.HPDAAPNEIMF);
			commandBuffer.ReleaseTemporaryRT(NBFCLHDDBNA.FDHEGPILCEK);
			commandBuffer.ReleaseTemporaryRT(NBFCLHDDBNA.KGOACBLDAFH);
			LBAGFFMFJLC.ExecuteCommandBuffer(commandBuffer);
			CommandBufferPool.Release(commandBuffer);
		}

		public bool NKNEIOMHCII(ScriptableRenderer PIKMELFJMGI, ShinySSRR KJDKCLCEFKO)
		{
			JLGHAFBMMJN = VolumeManager.instance.stack.GetComponent<ShinyScreenSpaceRaytracedReflections>();
			if (JLGHAFBMMJN == null || !JLGHAFBMMJN.IsActive())
			{
				return false;
			}
			this.KJDKCLCEFKO = KJDKCLCEFKO;
			this.PIKMELFJMGI = PIKMELFJMGI;
			renderPassEvent = KJDKCLCEFKO.renderPassEvent;
			if (MJCPDMJCNDG == null || MJCPDMJCNDG.shader.name == "Hidden/InternalErrorShader")
			{
				string text = "Assets/ShaderLab/ShinySSRR/SSR.shader";
				Shader shader = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Shader>(text);
				if (shader == null)
				{
					Debug.LogError("着色器未找到: " + text);
				}
				else
				{
					MJCPDMJCNDG = CoreUtils.CreateEngineMaterial(shader);
				}
			}
			if (HBENEIKMMMG == null)
			{
				HBENEIKMMMG = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Texture>("Assets/ArtsResource/Scene/Common/ShinySSRR/blueNoiseSSR64.png");
			}
			MJCPDMJCNDG.SetTexture(NBFCLHDDBNA.EHHCALEAEBD, HBENEIKMMMG);
			MJCPDMJCNDG.SetVector(NBFCLHDDBNA.BDICAGCBKPI, new Vector4(JLGHAFBMMJN.jitter.value, JLGHAFBMMJN.contactHardening.value + 0.0001f, JLGHAFBMMJN.reflectionsMultiplier.value, 0f));
			MJCPDMJCNDG.SetVector(NBFCLHDDBNA.HHGIACEHPAF, new Vector4(JLGHAFBMMJN.separationPos.value, JLGHAFBMMJN.reflectionsMinIntensity.value, JLGHAFBMMJN.reflectionsMaxIntensity.value, JLGHAFBMMJN.specularSoftenPower.value));
			MJCPDMJCNDG.SetVector(NBFCLHDDBNA.KOECOJPMEFL, new Vector4(JLGHAFBMMJN.blurStrength.value.x, JLGHAFBMMJN.blurStrength.value.y, JLGHAFBMMJN.vignetteSize.value, JLGHAFBMMJN.vignettePower.value));
			MJCPDMJCNDG.SetVector(NBFCLHDDBNA.DKECMJPNMBI, new Vector4(JLGHAFBMMJN.thicknessFine.value * JLGHAFBMMJN.thickness.value, JLGHAFBMMJN.smoothnessThreshold.value, 0f, 0f));
			if (JLGHAFBMMJN.specularControl.value)
			{
				MJCPDMJCNDG.EnableKeyword("SSR_DENOISE");
			}
			else
			{
				MJCPDMJCNDG.DisableKeyword("SSR_DENOISE");
			}
			MJCPDMJCNDG.SetFloat(NBFCLHDDBNA.KPADAJBAEDM, JLGHAFBMMJN.minimumBlur.value);
			MJCPDMJCNDG.SetInt(NBFCLHDDBNA.JIBDLLJJBMB, JLGHAFBMMJN.stencilValue.value);
			MJCPDMJCNDG.SetInt(NBFCLHDDBNA.FCMLKAIIGIH, (int)(JLGHAFBMMJN.stencilCheck.value ? JLGHAFBMMJN.stencilCompareFunction.value : CompareFunction.Always));
			if (KJDKCLCEFKO.useDeferred)
			{
				if (JLGHAFBMMJN.jitter.value > 0f)
				{
					MJCPDMJCNDG.EnableKeyword("SSR_JITTER");
				}
				else
				{
					MJCPDMJCNDG.DisableKeyword("SSR_JITTER");
				}
				if (JLGHAFBMMJN.refineThickness.value)
				{
					MJCPDMJCNDG.EnableKeyword("SSR_THICKNESS_FINE");
				}
				else
				{
					MJCPDMJCNDG.DisableKeyword("SSR_THICKNESS_FINE");
				}
				MJCPDMJCNDG.SetVector(NBFCLHDDBNA.BGGNIDLJNPG, new Vector4(JLGHAFBMMJN.thickness.value, JLGHAFBMMJN.sampleCount.value, JLGHAFBMMJN.binarySearchIterations.value, JLGHAFBMMJN.maxRayLength.value));
				MJCPDMJCNDG.SetVector(NBFCLHDDBNA.GOPBOOBKABH, new Vector4(0f, JLGHAFBMMJN.fresnel.value, JLGHAFBMMJN.fuzzyness.value + 1f, JLGHAFBMMJN.decay.value));
			}
			if (JLGHAFBMMJN.reflectionsWorkflow == HKNMMLBEFLE.MetallicAndSmoothness)
			{
				MJCPDMJCNDG.EnableKeyword("SSR_METALLIC_WORKFLOW");
				MAIGNKANDGO();
			}
			else
			{
				MJCPDMJCNDG.DisableKeyword("SSR_METALLIC_WORKFLOW");
			}
			if (NJHNCGNAKJG == null || NJHNCGNAKJG.Length != 5)
			{
				NJHNCGNAKJG = new int[5];
				for (int i = 0; i < NJHNCGNAKJG.Length; i++)
				{
					NJHNCGNAKJG[i] = Shader.PropertyToID("_BlurRTMip" + i);
				}
			}
			return true;
		}

		public void BHAEOCEKPLG()
		{
			CoreUtils.Destroy(MJCPDMJCNDG);
			if (MJFJNKFDIOH != null)
			{
				foreach (RenderTexture value in MJFJNKFDIOH.Values)
				{
					if (value != null)
					{
						value.Release();
						Object.DestroyImmediate(value);
					}
				}
				MJFJNKFDIOH.Clear();
			}
			CoreUtils.Destroy(FBCBBJFOEBK);
			CoreUtils.Destroy(MPHIBBPGAMN);
		}

		private void IJMMAGGNAPI(CommandBuffer FJIJPJEHALB, RenderTargetIdentifier IMJEPJKHLDA, RenderTargetIdentifier DCPJCKFKKAP, IHDLKCPDOFE IFNKOGPEFBM)
		{
			FJIJPJEHALB.SetRenderTarget(DCPJCKFKKAP, 0, CubemapFace.Unknown, -1);
			FJIJPJEHALB.SetGlobalTexture(NBFCLHDDBNA.JHGOKJEMDHG, IMJEPJKHLDA);
			FJIJPJEHALB.DrawMesh(MFBMBMOPMMC, Matrix4x4.identity, MJCPDMJCNDG, 0, (int)IFNKOGPEFBM);
		}

		private void IJMMAGGNAPI(CommandBuffer FJIJPJEHALB, RenderTargetIdentifier DCPJCKFKKAP, IHDLKCPDOFE IFNKOGPEFBM)
		{
			FJIJPJEHALB.SetRenderTarget(DCPJCKFKKAP, 0, CubemapFace.Unknown, -1);
			FJIJPJEHALB.DrawMesh(MFBMBMOPMMC, Matrix4x4.identity, MJCPDMJCNDG, 0, (int)IFNKOGPEFBM);
		}

		public override void FrameCleanup(CommandBuffer FJIJPJEHALB)
		{
		}

		private void KGMHPAJMLNE(ref Texture2D AJFJAIAOOCK, AnimationCurve PGOKBCDFBNF, ref float DBBEOHILJBE)
		{
			if (FCCBAOGFLFI == null || FCCBAOGFLFI.Length != 256)
			{
				FCCBAOGFLFI = new Color[256];
				DBBEOHILJBE = -1f;
			}
			if (AJFJAIAOOCK == null)
			{
				AJFJAIAOOCK = new Texture2D(256, 1, TextureFormat.RHalf, mipChain: false, linear: true);
				DBBEOHILJBE = -1f;
			}
			float num = PGOKBCDFBNF.Evaluate(0f) + PGOKBCDFBNF.Evaluate(0.5f) + PGOKBCDFBNF.Evaluate(1f) + 1f;
			if (num != DBBEOHILJBE)
			{
				DBBEOHILJBE = num;
				for (int i = 0; i < 256; i++)
				{
					float time = (float)i / 255f;
					float r = PGOKBCDFBNF.Evaluate(time);
					FCCBAOGFLFI[i].r = r;
				}
				AJFJAIAOOCK.SetPixels(FCCBAOGFLFI);
				AJFJAIAOOCK.Apply();
			}
		}

		private void MAIGNKANDGO()
		{
			KGMHPAJMLNE(ref FBCBBJFOEBK, JLGHAFBMMJN.reflectionsIntensityCurve.value, ref ShinyScreenSpaceRaytracedReflections.metallicGradientCachedId);
			KGMHPAJMLNE(ref MPHIBBPGAMN, JLGHAFBMMJN.reflectionsSmoothnessCurve.value, ref ShinyScreenSpaceRaytracedReflections.smoothnessGradientCachedId);
			Shader.SetGlobalTexture(NBFCLHDDBNA.MIFILLDDKGA, FBCBBJFOEBK);
			Shader.SetGlobalTexture(NBFCLHDDBNA.HPHEJIBCHLF, MPHIBBPGAMN);
		}

		public override void Configure(CommandBuffer FJIJPJEHALB, RenderTextureDescriptor DMJNMCJOIGK)
		{
		}

		private void ONAOKNFGKMI(CommandBuffer FJIJPJEHALB, RenderTextureDescriptor CKDEHPPKOEB)
		{
			CKDEHPPKOEB.colorFormat = RenderTextureFormat.RHalf;
			CKDEHPPKOEB.sRGB = false;
			FJIJPJEHALB.GetTemporaryRT(NBFCLHDDBNA.KGOACBLDAFH, CKDEHPPKOEB, FilterMode.Point);
			IJMMAGGNAPI(FJIJPJEHALB, NBFCLHDDBNA.KGOACBLDAFH, IHDLKCPDOFE.CopyDepth);
		}
	}

	public RenderPassEvent renderPassEvent = RenderPassEvent.AfterRenderingTransparents;

	[Tooltip("Use deferred g-buffers (requires deferred rendering in URP 12 or later)")]
	public bool useDeferred;

	[Tooltip("Allows Shiny to be executed even if camera has Post Processing option disabled.")]
	public bool ignorePostProcessingOption = true;

	private IBKHAHHAGLN renderPass;

	private CopyDepthPass copyDepthPass;

	public static bool installed;

	public static bool isDeferredActive;

	public static bool isEnabled = true;

	private RenderTargetHandle cameraDepthTexture;

	public void OOBMAFNFHCM()
	{
		ShinyReflections.needUpdateMaterials = true;
	}

	public override void Create()
	{
		if (renderPass == null)
		{
			renderPass = new IBKHAHHAGLN();
		}
		cameraDepthTexture.Init("_CameraDepthTexture");
	}

	public override void AddRenderPasses(ScriptableRenderer PIKMELFJMGI, ref RenderingData GJCEDKMLBNI)
	{
		installed = true;
		if (!isEnabled)
		{
			return;
		}
		isDeferredActive = useDeferred;
		if (renderPass.NKNEIOMHCII(PIKMELFJMGI, this))
		{
			ForwardRenderer forwardRenderer = PIKMELFJMGI as ForwardRenderer;
			if (copyDepthPass == null && forwardRenderer.CopyDepthMaterial != null)
			{
				copyDepthPass = new CopyDepthPass(RenderPassEvent.AfterRenderingTransparents, forwardRenderer.CopyDepthMaterial);
			}
			copyDepthPass.Setup(forwardRenderer.activeCameraDepthAttachment, cameraDepthTexture);
			PIKMELFJMGI.EnqueuePass(copyDepthPass);
			PIKMELFJMGI.EnqueuePass(renderPass);
		}
	}

	private void OnDisable()
	{
		installed = false;
		if (renderPass != null)
		{
			renderPass.BHAEOCEKPLG();
		}
	}
}
