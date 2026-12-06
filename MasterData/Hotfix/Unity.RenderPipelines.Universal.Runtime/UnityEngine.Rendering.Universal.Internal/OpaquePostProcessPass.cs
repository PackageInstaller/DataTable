using System;
using System.Runtime.CompilerServices;
using UnityEngine.Experimental.Rendering;

namespace UnityEngine.Rendering.Universal.Internal;

public class OpaquePostProcessPass : ScriptableRenderPass
{
	private enum ShaderPasses
	{
		AO,
		BlurHorizontal,
		BlurVertical,
		BlurFinal
	}

	private class MaterialLibrary
	{
		public readonly Material lightShaft;

		public readonly Material screenSpaceAmbientOcclusion;

		public readonly Material opaquePS;

		public readonly Material gaussianDepthOfField;

		public readonly Material bokehDepthOfField;

		public readonly ComputeShader groundTruthAmbientOcclusion;

		public readonly Material fogOfWar;

		public readonly Material darKovFogOfWar;

		public MaterialLibrary(PostProcessData data)
		{
			opaquePS = Load(data.shaders.opaquePS);
			if ((bool)opaquePS)
			{
				screenSpaceAmbientOcclusion = Load(data.shaders.screenSpaceAmbientOcclusionPS);
				gaussianDepthOfField = Load(data.shaders.gaussianDepthOfFieldPS);
				bokehDepthOfField = Load(data.shaders.bokehDepthOfFieldPS);
				groundTruthAmbientOcclusion = data.shaders.groundTruthAmbientOcclusionCS;
				fogOfWar = Load(data.shaders.fogOfWar);
				darKovFogOfWar = Load(data.shaders.darKovFogOfWar);
			}
		}

		private Material Load(Shader shader)
		{
			if (shader == null)
			{
				Debug.LogWarningFormat("Missing shader. " + GetType().DeclaringType.Name + " render pass will not execute. Check for missing reference in the renderer resources.");
				return null;
			}
			if (!shader.isSupported)
			{
				return null;
			}
			return CoreUtils.CreateEngineMaterial(shader);
		}

		internal void Cleanup()
		{
			CoreUtils.Destroy(opaquePS);
			CoreUtils.Destroy(screenSpaceAmbientOcclusion);
			CoreUtils.Destroy(gaussianDepthOfField);
			CoreUtils.Destroy(bokehDepthOfField);
			OutlineAndFresnel.ResetMatParams();
		}
	}

	private static class ShaderConstants
	{
		public static readonly int _TempOpaqueTarget = Shader.PropertyToID("_TempOpaqueTarget");

		public static readonly int _FullscreenProjMat = Shader.PropertyToID("_FullscreenProjMat");

		public static readonly int s_BaseMapID = Shader.PropertyToID("_BaseMap");

		public static readonly int s_ScaleBiasID = Shader.PropertyToID("_ScaleBiasRt");

		public static readonly int s_SSAOParamsID = Shader.PropertyToID("_SSAOParams");

		public static readonly int s_SSAOTexture1ID = Shader.PropertyToID("_SSAO_OcclusionTexture1");

		public static readonly int s_SSAOTexture2ID = Shader.PropertyToID("_SSAO_OcclusionTexture2");

		public static readonly int s_SSAOTexture3ID = Shader.PropertyToID("_SSAO_OcclusionTexture3");

		public static readonly int _ScreenSpaceOcclusionTexture = Shader.PropertyToID("_ScreenSpaceOcclusionTexture");

		public static readonly int _GTAOHalfResDepth = Shader.PropertyToID("_GTAOHalfResDepth");

		public static readonly int _GTAOBufferID = Shader.PropertyToID("_GTAOBuffer");

		public static readonly int _GTAOHorizontalBlurBufferID = Shader.PropertyToID("_GTAO_Blur_H");

		public static readonly int _GTAOVerticalBlurBufferID = Shader.PropertyToID("_GTAO_Blur_V");

		public static readonly int _GTAOTextureID = Shader.PropertyToID("_GTAOTexture");

		public static readonly int _GTAORWTextureID = Shader.PropertyToID("_RW_GTAOTexture");

		public static readonly int _GTAORWBlurTextureID = Shader.PropertyToID("_RW_BlurTexture");

		public static readonly int _GTAORWFinalAOTextureID = Shader.PropertyToID("_RW_FinalAOTexture");

		public static readonly int _GTAODepthTextureID = Shader.PropertyToID("_DepthTexture");

		public static readonly int _GTAOLowResDepthTextureID = Shader.PropertyToID("_LowResDepthTexture");

		public static readonly int _GTAOSampleRadiusID = Shader.PropertyToID("_SampleRadius");

		public static readonly int _GTAODistributionPowerID = Shader.PropertyToID("_DistributionPower");

		public static readonly int _GTAOFalloffRangeID = Shader.PropertyToID("_FalloffRange");

		public static readonly int _GTAOHightFogFalloff = Shader.PropertyToID("_HeightFogFalloff");

		public static readonly int _GTAOTextureSizeID = Shader.PropertyToID("_TextureSize");

		public static readonly int _GTAOFrameIndexID = Shader.PropertyToID("_FrameIndex");

		public static readonly int _GTAOIntensityID = Shader.PropertyToID("_AOIntensity");

		public static readonly int _GTAODownsamplingFactorID = Shader.PropertyToID("_DownsamplingFactor");

		public static readonly int _GTAODepthTextureSizeID = Shader.PropertyToID("_DepthTextureSize");

		public static readonly int _GTAODownsampleDepthTextureID = Shader.PropertyToID("_RWDownsampleDepth");

		public static readonly int _GTAOBufferSize = Shader.PropertyToID("_AOBufferSize");

		public static readonly int _GTAOInputTexture = Shader.PropertyToID("AOInputTexture");

		public static readonly int _GTAOOutTexture = Shader.PropertyToID("OutTexture");

		public static readonly int _GTAOFinalTexture = Shader.PropertyToID("GTAOFinalTexture");

		public static readonly int _SceneDirOutlineDir = Shader.PropertyToID("_SceneDirOutlineDir");

		public static readonly int _UseSoble = Shader.PropertyToID("_UseSoble");

		public static readonly int _FresnelColor = Shader.PropertyToID("_FresnelColor");

		public static readonly int _FresnelParam = Shader.PropertyToID("_FresnelParam");

		public static readonly int _OutlineParamChar = Shader.PropertyToID("_OutlineParamChar");

		public static readonly int _OutlineUnderRimColors = Shader.PropertyToID("_OutlineUnderRimColors");

		public static readonly int _OutlineParamCharTex = Shader.PropertyToID("_OutlineParamCharTex");

		public static readonly int _SelfShadowColor = Shader.PropertyToID("_SelfShadowColor");

		public static readonly int _SelfShadowOffset = Shader.PropertyToID("_SelfShadowOffset");

		public static readonly int _CameraColorTexture = Shader.PropertyToID("_CameraColorTexture");

		public static readonly int _CameraColorTextureExt = Shader.PropertyToID("_CameraColorTextureExt");

		public static readonly int _CameraDepthTexture = Shader.PropertyToID("_CameraDepthTexture");

		public static readonly int _ViewProjInv = Shader.PropertyToID("_ViewProjInv");

		public static readonly int _ScanK = Shader.PropertyToID("_ScanK");

		public static readonly int _ScanD = Shader.PropertyToID("_ScanD");

		public static readonly int _ScanWidth = Shader.PropertyToID("_ScanWidth");

		public static readonly int _ScanSpeed = Shader.PropertyToID("_ScanSpeed");

		public static readonly int _ScanDistance = Shader.PropertyToID("_ScanDistance");

		public static readonly int _SceneCanBreakCoverColor = Shader.PropertyToID("_SceneCanBreakCoverColor");

		public static readonly int _SceneSolidCoverColor = Shader.PropertyToID("_SceneSolidCoverColor");

		public static readonly int _SceneEnvColor = Shader.PropertyToID("_SceneEnvColor");

		public static readonly int _SceneScanLineColor = Shader.PropertyToID("_SceneScanLineColor");

		public static readonly int _SceneShadows = Shader.PropertyToID("_SceneShadows");

		public static readonly int _SceneMidtones = Shader.PropertyToID("_SceneMidtones");

		public static readonly int _SceneHighlights = Shader.PropertyToID("_SceneHighlights");

		public static readonly int _SceneShaHiLimits = Shader.PropertyToID("_SceneShaHiLimits");

		public static readonly int _FullCoCTexture = Shader.PropertyToID("_FullCoCTexture");

		public static readonly int _HalfCoCTexture = Shader.PropertyToID("_HalfCoCTexture");

		public static readonly int _DofTexture = Shader.PropertyToID("_DofTexture");

		public static readonly int _CoCParams = Shader.PropertyToID("_CoCParams");

		public static readonly int _BokehKernel = Shader.PropertyToID("_BokehKernel");

		public static readonly int _PongTexture = Shader.PropertyToID("_PongTexture");

		public static readonly int _PingTexture = Shader.PropertyToID("_PingTexture");

		public static readonly int _ColorTexture = Shader.PropertyToID("_ColorTexture");

		public static readonly int _GFFogParams = Shader.PropertyToID("_GFFogParams");

		public static readonly int _GFFogColor = Shader.PropertyToID("_GFFogColor");
	}

	private RenderTextureDescriptor m_Descriptor;

	private RenderTargetHandle m_ColorSource;

	private RenderTargetHandle m_ColorDestination;

	private RenderTargetHandle m_DepthSource;

	private RenderTargetHandle m_ColorSourceExt;

	private const string k_RenderOpaquePostProcessingTag = "Render Opaque PostProcessing Effects Pass";

	private MaterialLibrary m_Materials;

	private PostProcessData m_Data;

	private OutlineAndFresnel m_OutlineAndFresnel;

	private SceneScanLine m_SceneScanLine;

	private ExponentialHeightFog m_ExponentialHeightFog;

	private DepthOfField m_DepthOfField;

	private ScreenSpaceAmbientOcclusion m_SSAO;

	private GroundTruthAmbientOcclusion m_GTAO;

	private SceneShadowsMidtonesHighlights m_SceneSMH;

	private FogOfWar m_FogOfWar;

	private DarKovFogOfWar m_DarKovFogOfWar;

	private Vector4[] m_BokehKernel;

	private int m_BokehHash;

	private RenderTargetIdentifier[] m_MRT2;

	private GraphicsFormat m_GtaoTextureFormat;

	private readonly GraphicsFormat m_DefaultHDRFormat;

	private readonly GraphicsFormat m_GaussianCoCFormat;

	private bool m_IsEnableGTAO;

	private int frameIndex;

	public OpaquePostProcessPass(RenderPassEvent evt, PostProcessData data, Material blitMaterial = null)
	{
		renderPassEvent = evt;
		m_Data = data;
		m_Materials = new MaterialLibrary(data);
		if (SystemInfo.IsFormatSupported(GraphicsFormat.B10G11R11_UFloatPack32, FormatUsage.Blend))
		{
			m_DefaultHDRFormat = GraphicsFormat.B10G11R11_UFloatPack32;
		}
		else
		{
			m_DefaultHDRFormat = ((QualitySettings.activeColorSpace == ColorSpace.Linear) ? GraphicsFormat.R8G8B8A8_SRGB : GraphicsFormat.R8G8B8A8_UNorm);
		}
		if (SystemInfo.IsFormatSupported(GraphicsFormat.R16_UNorm, FormatUsage.Blend))
		{
			m_GaussianCoCFormat = GraphicsFormat.R16_UNorm;
		}
		else if (SystemInfo.IsFormatSupported(GraphicsFormat.R16_SFloat, FormatUsage.Blend))
		{
			m_GaussianCoCFormat = GraphicsFormat.R16_SFloat;
		}
		else
		{
			m_GaussianCoCFormat = GraphicsFormat.R8_UNorm;
		}
		m_MRT2 = new RenderTargetIdentifier[2];
		if (SystemInfo.IsFormatSupported(GraphicsFormat.R16G16B16A16_SFloat, FormatUsage.LoadStore))
		{
			m_GtaoTextureFormat = GraphicsFormat.R16G16B16A16_SFloat;
		}
		else
		{
			m_GtaoTextureFormat = GraphicsFormat.R32G32B32A32_SFloat;
		}
		m_IsEnableGTAO = false;
		if (SystemInfo.IsFormatSupported(GraphicsFormat.R8_UNorm, FormatUsage.LoadStore) && SystemInfo.IsFormatSupported(GraphicsFormat.R8G8B8A8_UNorm, FormatUsage.LoadStore))
		{
			m_IsEnableGTAO = true;
		}
		FogOfWarRenderPass.InitMaskTex();
	}

	public void Cleanup()
	{
		m_Materials.Cleanup();
		OutlineAndFresnel.ResetMatParams();
	}

	public bool Setup(in RenderTextureDescriptor baseDescriptor, in RenderTargetHandle colorSourceAndDestination, in RenderTargetHandle depthSource, in RenderTargetHandle colorSourceExt)
	{
		if (m_Materials.opaquePS == null)
		{
			return false;
		}
		m_Descriptor = baseDescriptor;
		m_ColorSource = colorSourceAndDestination;
		m_ColorDestination = colorSourceAndDestination;
		m_DepthSource = depthSource;
		m_ColorSourceExt = colorSourceExt;
		return true;
	}

	public bool CanRunOnTile()
	{
		return false;
	}

	public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
	{
		VolumeStack stack = VolumeManager.instance.stack;
		m_OutlineAndFresnel = stack.GetComponent<OutlineAndFresnel>();
		m_SceneScanLine = stack.GetComponent<SceneScanLine>();
		m_ExponentialHeightFog = stack.GetComponent<ExponentialHeightFog>();
		m_DepthOfField = stack.GetComponent<DepthOfField>();
		m_SSAO = stack.GetComponent<ScreenSpaceAmbientOcclusion>();
		m_GTAO = stack.GetComponent<GroundTruthAmbientOcclusion>();
		m_SceneSMH = stack.GetComponent<SceneShadowsMidtonesHighlights>();
		m_FogOfWar = stack.GetComponent<FogOfWar>();
		m_DarKovFogOfWar = stack.GetComponent<DarKovFogOfWar>();
		if (!CanRunOnTile())
		{
			Render(context, ref renderingData);
		}
	}

	private RenderTextureDescriptor GetStereoCompatibleDescriptor()
	{
		return GetStereoCompatibleDescriptor(m_Descriptor.width, m_Descriptor.height, m_Descriptor.graphicsFormat, m_Descriptor.depthBufferBits);
	}

	private RenderTextureDescriptor GetStereoCompatibleDescriptor(int width, int height, GraphicsFormat format, int depthBufferBits = 0)
	{
		RenderTextureDescriptor descriptor = m_Descriptor;
		descriptor.depthBufferBits = depthBufferBits;
		descriptor.msaaSamples = 1;
		descriptor.width = width;
		descriptor.height = height;
		descriptor.graphicsFormat = format;
		return descriptor;
	}

	private bool RequireSRGBConversionBlitToBackBuffer(CameraData cameraData)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if (checked(/*Error near IL_0002: Stack underflow*/ - 3) == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0009: Stack underflow*/ < /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}

	private void Render(ScriptableRenderContext context, ref RenderingData renderingData)
	{
		CommandBuffer commandBuffer = CommandBufferPool.Get("Render Opaque PostProcessing Effects Pass");
		ref CameraData cameraData = ref renderingData.cameraData;
		int source = m_ColorSource.id;
		_ = m_ColorDestination.id;
		RenderTextureDescriptor descriptor = m_Descriptor;
		descriptor.depthBufferBits = 0;
		descriptor.msaaSamples = 1;
		commandBuffer.GetTemporaryRT(ShaderConstants._TempOpaqueTarget, descriptor, FilterMode.Bilinear);
		if (!m_DepthOfField.IsActive() || m_DepthOfField.renderAfterTransparent.value || cameraData.isSceneViewCamera)
		{
			commandBuffer.Blit(GetSource(), ShaderConstants._TempOpaqueTarget);
		}
		commandBuffer.SetGlobalMatrix(ShaderConstants._FullscreenProjMat, GL.GetGPUProjectionMatrix(Matrix4x4.identity, renderIntoTexture: true));
		using (new ProfilingScope(commandBuffer, ProfilingSampler.Get(URPProfileId.OpauePostProcess)))
		{
			m_Materials.opaquePS.shaderKeywords = null;
			if (m_FogOfWar.IsActive() && !cameraData.isSceneViewCamera)
			{
				using (new ProfilingScope(commandBuffer, ProfilingSampler.Get(URPProfileId.FogOfWar)))
				{
					FogOfWarRenderPass.SetupFogOfWarMask(commandBuffer, m_FogOfWar, m_Materials.fogOfWar);
				}
			}
			m_Materials.opaquePS.DisableKeyword(ShaderKeywordStrings.SSAO);
			SetupScreenSpaceAmbientOcclusion(cameraData.camera, commandBuffer, GetSource(), m_Materials.opaquePS);
			if (m_GTAO.IsActive() && m_IsEnableGTAO && renderingData.cameraData.camera.cameraType == CameraType.Game && renderingData.cameraData.renderType == CameraRenderType.Base)
			{
				SetupGroundTruthAmbientOcclusion(commandBuffer, cameraData, GetSource(), m_Materials.opaquePS);
			}
			if (m_OutlineAndFresnel.IsActive())
			{
				SetupOutlineAndFresnel(m_Materials.opaquePS, cameraData.camera.fieldOfView);
				m_Materials.opaquePS.EnableKeyword(ShaderKeywordStrings.OutlineAndFresnel);
			}
			else
			{
				m_Materials.opaquePS.DisableKeyword(ShaderKeywordStrings.OutlineAndFresnel);
			}
			if (m_SceneScanLine.IsActive())
			{
				SetupSceneScanLine(m_Materials.opaquePS, cameraData.camera);
			}
			SetupLinearFog(m_ExponentialHeightFog, m_Materials.opaquePS, cameraData.camera, commandBuffer);
			SetupExponentialHeightFog(m_ExponentialHeightFog, m_Materials.opaquePS, cameraData.camera, commandBuffer);
			if (renderer.MultiRenderTarget)
			{
				commandBuffer.SetGlobalTexture(ShaderConstants._CameraColorTextureExt, cameraData.isSceneViewCamera ? ((RenderTargetIdentifier)Texture2D.whiteTexture) : m_ColorSourceExt.Identifier());
			}
			if (m_DepthSource != RenderTargetHandle.CameraTarget)
			{
				commandBuffer.SetGlobalTexture(ShaderConstants._CameraDepthTexture, m_DepthSource.Identifier());
			}
			int num = m_ColorDestination.id;
			if (m_DepthOfField.IsActive() && !m_DepthOfField.renderAfterTransparent.value && !cameraData.isSceneViewCamera)
			{
				commandBuffer.SetGlobalTexture(ShaderConstants._CameraColorTexture, GetSource());
				num = ShaderConstants._TempOpaqueTarget;
			}
			else
			{
				commandBuffer.SetGlobalTexture(ShaderConstants._CameraColorTexture, ShaderConstants._TempOpaqueTarget);
			}
			commandBuffer.SetRenderTarget(num, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store);
			commandBuffer.SetViewProjectionMatrices(Matrix4x4.identity, Matrix4x4.identity);
			commandBuffer.DrawMesh(RenderingUtils.fullscreenMesh, Matrix4x4.identity, m_Materials.opaquePS, 0, 0);
			if (m_DepthOfField.IsActive() && !m_DepthOfField.renderAfterTransparent.value && !cameraData.isSceneViewCamera)
			{
				URPProfileId marker = ((m_DepthOfField.mode.value == DepthOfFieldMode.Gaussian) ? URPProfileId.GaussianDepthOfField : URPProfileId.BokehDepthOfField);
				using (new ProfilingScope(commandBuffer, ProfilingSampler.Get(marker)))
				{
					DoDepthOfField(cameraData.camera, commandBuffer, num, m_ColorDestination.id, cameraData.pixelRect);
				}
			}
			commandBuffer.SetViewProjectionMatrices(cameraData.camera.worldToCameraMatrix, cameraData.camera.projectionMatrix);
			if (m_SSAO.IsActive())
			{
				commandBuffer.ReleaseTemporaryRT(ShaderConstants.s_SSAOTexture1ID);
				commandBuffer.ReleaseTemporaryRT(ShaderConstants.s_SSAOTexture2ID);
				commandBuffer.ReleaseTemporaryRT(ShaderConstants.s_SSAOTexture3ID);
			}
			if (m_GTAO.IsActive())
			{
				commandBuffer.ReleaseTemporaryRT(ShaderConstants._GTAOVerticalBlurBufferID);
			}
			commandBuffer.ReleaseTemporaryRT(ShaderConstants._TempOpaqueTarget);
		}
		context.ExecuteCommandBuffer(commandBuffer);
		CommandBufferPool.Release(commandBuffer);
		int GetSource()
		{
			return source;
		}
	}

	private BuiltinRenderTextureType BlitDstDiscardContent(CommandBuffer cmd, RenderTargetIdentifier rt)
	{
		//IL_0008: Invalid comparison between Unknown and F4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((float)/*Error near IL_000a: Stack underflow*/ < 2.2594198E-09f)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000c: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000c: Invalid branch target*/;
	}

	private void SetupOutlineAndFresnel(Material material, float fov)
	{
		if (m_OutlineAndFresnel.enableSceneFresnel.value)
		{
			Shader.SetGlobalVector(ShaderConstants._SceneDirOutlineDir, m_OutlineAndFresnel.fresnelDirection.value.normalized);
			material.SetFloat(ShaderConstants._UseSoble, m_OutlineAndFresnel.useSoble.value ? 1 : 0);
			material.SetColor(ShaderConstants._FresnelColor, m_OutlineAndFresnel.fresnelColor.value);
			material.SetVector(ShaderConstants._FresnelParam, new Vector4(m_OutlineAndFresnel.fresnelThick.value, 10f, m_OutlineAndFresnel.fresnelBias.value, m_OutlineAndFresnel.fresnelThreshhold.value));
		}
		else
		{
			material.SetVector(ShaderConstants._FresnelParam, new Vector4(0f, 0f, 0f, 0f));
		}
		material.SetVector(ShaderConstants._OutlineParamChar, new Vector4(0f, 0f, 0f, 0f));
	}

	private void SetupSceneScanLine(Material material, Camera camera)
	{
		if (m_SceneScanLine.IsActive())
		{
			Matrix4x4 worldToCameraMatrix = camera.worldToCameraMatrix;
			Matrix4x4 matrix4x = GL.GetGPUProjectionMatrix(camera.projectionMatrix, renderIntoTexture: false) * worldToCameraMatrix;
			material.SetMatrix(ShaderConstants._ViewProjInv, matrix4x.inverse);
			material.SetFloat(ShaderConstants._ScanK, m_SceneScanLine.m_ScanK.value);
			material.SetFloat(ShaderConstants._ScanD, m_SceneScanLine.m_ScanD.value);
			material.SetFloat(ShaderConstants._ScanWidth, m_SceneScanLine.m_LineWight.value);
			material.SetFloat(ShaderConstants._ScanSpeed, m_SceneScanLine.m_Speed.value);
			material.SetFloat(ShaderConstants._ScanDistance, m_SceneScanLine.m_LineScanDistance.value);
			material.SetColor(ShaderConstants._SceneCanBreakCoverColor, m_SceneScanLine.m_SceneCanBreakCoverColor.value);
			material.SetColor(ShaderConstants._SceneSolidCoverColor, m_SceneScanLine.m_SceneSolidCoverColor.value);
			material.SetColor(ShaderConstants._SceneEnvColor, m_SceneScanLine.m_SceneEnvColor.value);
			material.SetColor(ShaderConstants._SceneScanLineColor, m_SceneScanLine.m_SceneScanLineColor.value);
			material.EnableKeyword(ShaderKeywordStrings.EnableSceneScanLine);
		}
	}

	private void SetupLinearFog(ExponentialHeightFog exponentialHeightFog, Material material, Camera camera, CommandBuffer cmd)
	{
		if (exponentialHeightFog.IsActive() && exponentialHeightFog.LinearFogEnabled.value)
		{
			Vector4 value = new Vector4(0f, 1f, 1f / (m_ExponentialHeightFog.LinearFogEnd.value - m_ExponentialHeightFog.LinearFogStart.value), (0f - m_ExponentialHeightFog.LinearFogStart.value) / (m_ExponentialHeightFog.LinearFogEnd.value - m_ExponentialHeightFog.LinearFogStart.value));
			value = new Vector4(0f, m_ExponentialHeightFog.LinearFogEnabled.value ? 1f : 0f, value.z, value.w);
			cmd.SetGlobalVector(ShaderConstants._GFFogParams, value);
			cmd.SetGlobalVector(ShaderConstants._GFFogColor, m_ExponentialHeightFog.LinearFogColor.value.linear);
			cmd.EnableShaderKeyword(ShaderKeywordStrings.LinearFog);
		}
		else
		{
			cmd.SetGlobalVector(ShaderConstants._GFFogParams, new Vector4(0f, 1f, -1f, -100000f));
			cmd.SetGlobalColor(ShaderConstants._GFFogColor, Color.white);
			cmd.DisableShaderKeyword(ShaderKeywordStrings.LinearFog);
		}
	}

	private void SetupExponentialHeightFog(ExponentialHeightFog exponentialHeightFog, Material material, Camera camera, CommandBuffer cmd)
	{
		if (exponentialHeightFog.IsActive() && exponentialHeightFog.ExponentialHeightFogEnabled.value)
		{
			exponentialHeightFog.CaculateExponentialHeightFog(camera.transform.position.y, cmd);
			Matrix4x4 worldToCameraMatrix = camera.worldToCameraMatrix;
			Matrix4x4 matrix4x = GL.GetGPUProjectionMatrix(camera.projectionMatrix, renderIntoTexture: false) * worldToCameraMatrix;
			material.SetMatrix(ShaderConstants._ViewProjInv, matrix4x.inverse);
			cmd.EnableShaderKeyword(ShaderKeywordStrings.ExponentialHeightFogOpaquePost);
		}
		else
		{
			cmd.DisableShaderKeyword(ShaderKeywordStrings.ExponentialHeightFogOpaquePost);
		}
	}

	private void DoDepthOfField(Camera camera, CommandBuffer cmd, int source, int destination, Rect pixelRect)
	{
		if (m_DepthOfField.mode.value == DepthOfFieldMode.Gaussian)
		{
			DoGaussianDepthOfField(camera, cmd, source, destination, pixelRect);
		}
		else if (m_DepthOfField.mode.value == DepthOfFieldMode.Bokeh)
		{
			DoBokehDepthOfField(cmd, source, destination, pixelRect);
		}
	}

	private void DoGaussianDepthOfField(Camera camera, CommandBuffer cmd, int source, int destination, Rect pixelRect)
	{
		Material gaussianDepthOfField = m_Materials.gaussianDepthOfField;
		int num = m_Descriptor.width / 2;
		int height = m_Descriptor.height / 2;
		float value = m_DepthOfField.gaussianStart.value;
		float y = Mathf.Max(value, m_DepthOfField.gaussianEnd.value);
		float a = m_DepthOfField.gaussianMaxRadius.value * ((float)num / 1080f);
		a = Mathf.Min(a, 5f);
		CoreUtils.SetKeyword(gaussianDepthOfField, ShaderKeywordStrings.HighQualitySampling, m_DepthOfField.highQualitySampling.value);
		gaussianDepthOfField.SetVector(ShaderConstants._CoCParams, new Vector3(value, y, a));
		cmd.GetTemporaryRT(ShaderConstants._FullCoCTexture, GetStereoCompatibleDescriptor(m_Descriptor.width, m_Descriptor.height, m_GaussianCoCFormat), FilterMode.Bilinear);
		cmd.GetTemporaryRT(ShaderConstants._HalfCoCTexture, GetStereoCompatibleDescriptor(num, height, m_GaussianCoCFormat), FilterMode.Bilinear);
		cmd.GetTemporaryRT(ShaderConstants._PingTexture, GetStereoCompatibleDescriptor(num, height, m_DefaultHDRFormat), FilterMode.Bilinear);
		cmd.GetTemporaryRT(ShaderConstants._PongTexture, GetStereoCompatibleDescriptor(num, height, m_DefaultHDRFormat), FilterMode.Bilinear);
		cmd.Blit(source, ShaderConstants._FullCoCTexture, gaussianDepthOfField, 0);
		m_MRT2[0] = ShaderConstants._HalfCoCTexture;
		m_MRT2[1] = ShaderConstants._PingTexture;
		cmd.SetViewProjectionMatrices(Matrix4x4.identity, Matrix4x4.identity);
		cmd.SetViewport(pixelRect);
		cmd.SetGlobalTexture(ShaderConstants._ColorTexture, source);
		cmd.SetGlobalTexture(ShaderConstants._FullCoCTexture, ShaderConstants._FullCoCTexture);
		cmd.SetRenderTarget(m_MRT2, ShaderConstants._HalfCoCTexture, 0, CubemapFace.Unknown, -1);
		cmd.DrawMesh(RenderingUtils.fullscreenMesh, Matrix4x4.identity, gaussianDepthOfField, 0, 1);
		cmd.SetViewProjectionMatrices(camera.worldToCameraMatrix, camera.projectionMatrix);
		cmd.SetGlobalTexture(ShaderConstants._HalfCoCTexture, ShaderConstants._HalfCoCTexture);
		cmd.Blit(ShaderConstants._PingTexture, ShaderConstants._PongTexture, gaussianDepthOfField, 2);
		cmd.Blit(ShaderConstants._PongTexture, BlitDstDiscardContent(cmd, ShaderConstants._PingTexture), gaussianDepthOfField, 3);
		cmd.SetGlobalTexture(ShaderConstants._ColorTexture, ShaderConstants._PingTexture);
		cmd.SetGlobalTexture(ShaderConstants._FullCoCTexture, ShaderConstants._FullCoCTexture);
		cmd.Blit(source, BlitDstDiscardContent(cmd, destination), gaussianDepthOfField, 4);
		cmd.ReleaseTemporaryRT(ShaderConstants._FullCoCTexture);
		cmd.ReleaseTemporaryRT(ShaderConstants._HalfCoCTexture);
		cmd.ReleaseTemporaryRT(ShaderConstants._PingTexture);
		cmd.ReleaseTemporaryRT(ShaderConstants._PongTexture);
	}

	private void PrepareBokehKernel()
	{
		if (m_BokehKernel == null)
		{
			m_BokehKernel = new Vector4[42];
		}
		int num = 0;
		float num2 = m_DepthOfField.bladeCount.value;
		float p = 1f - m_DepthOfField.bladeCurvature.value;
		float num3 = m_DepthOfField.bladeRotation.value * ((float)Math.PI / 180f);
		for (int i = 1; i < 4; i++)
		{
			float num4 = 1f / 7f;
			float num5 = ((float)i + num4) / (3f + num4);
			int num6 = i * 7;
			for (int j = 0; j < num6; j++)
			{
				float num7 = (float)Math.PI * 2f * (float)j / (float)num6;
				float num8 = Mathf.Cos((float)Math.PI / num2);
				float num9 = Mathf.Cos(num7 - (float)Math.PI * 2f / num2 * Mathf.Floor((num2 * num7 + (float)Math.PI) / ((float)Math.PI * 2f)));
				float num10 = num5 * Mathf.Pow(num8 / num9, p);
				float x = num10 * Mathf.Cos(num7 - num3);
				float y = num10 * Mathf.Sin(num7 - num3);
				m_BokehKernel[num] = new Vector4(x, y);
				num++;
			}
		}
	}

	[MethodImpl((MethodImplOptions)256)]
	private static float GetMaxBokehRadiusInPixels(float viewportHeight)
	{
		/*Error: ldloc 253 (out-of-bounds)*/;
		/*Error near IL_0002: Unknown opcode: 0xF5*/;
	}

	private void DoBokehDepthOfField(CommandBuffer cmd, int source, int destination, Rect pixelRect)
	{
		Material bokehDepthOfField = m_Materials.bokehDepthOfField;
		int num = m_Descriptor.width / 2;
		int num2 = m_Descriptor.height / 2;
		float num3 = m_DepthOfField.focalLength.value / 1000f;
		float num4 = m_DepthOfField.focalLength.value / m_DepthOfField.aperture.value;
		float value = m_DepthOfField.focusDistance.value;
		float y = num4 * num3 / (value - num3);
		float maxBokehRadiusInPixels = GetMaxBokehRadiusInPixels(m_Descriptor.height);
		float w = 1f / ((float)num / (float)num2);
		cmd.SetGlobalVector(ShaderConstants._CoCParams, new Vector4(value, y, maxBokehRadiusInPixels, w));
		int hashCode = m_DepthOfField.GetHashCode();
		if (hashCode != m_BokehHash)
		{
			m_BokehHash = hashCode;
			PrepareBokehKernel();
		}
		cmd.SetGlobalVectorArray(ShaderConstants._BokehKernel, m_BokehKernel);
		cmd.GetTemporaryRT(ShaderConstants._FullCoCTexture, GetStereoCompatibleDescriptor(m_Descriptor.width, m_Descriptor.height, GraphicsFormat.R8_UNorm), FilterMode.Bilinear);
		cmd.GetTemporaryRT(ShaderConstants._PingTexture, GetStereoCompatibleDescriptor(num, num2, GraphicsFormat.R16G16B16A16_SFloat), FilterMode.Bilinear);
		cmd.GetTemporaryRT(ShaderConstants._PongTexture, GetStereoCompatibleDescriptor(num, num2, GraphicsFormat.R16G16B16A16_SFloat), FilterMode.Bilinear);
		cmd.Blit(source, ShaderConstants._FullCoCTexture, bokehDepthOfField, 0);
		cmd.SetGlobalTexture(ShaderConstants._FullCoCTexture, ShaderConstants._FullCoCTexture);
		cmd.Blit(source, ShaderConstants._PingTexture, bokehDepthOfField, 1);
		cmd.Blit(ShaderConstants._PingTexture, ShaderConstants._PongTexture, bokehDepthOfField, 2);
		cmd.Blit(ShaderConstants._PongTexture, BlitDstDiscardContent(cmd, ShaderConstants._PingTexture), bokehDepthOfField, 3);
		cmd.SetGlobalTexture(ShaderConstants._DofTexture, ShaderConstants._PingTexture);
		cmd.Blit(source, BlitDstDiscardContent(cmd, destination), bokehDepthOfField, 4);
		cmd.ReleaseTemporaryRT(ShaderConstants._FullCoCTexture);
		cmd.ReleaseTemporaryRT(ShaderConstants._PingTexture);
		cmd.ReleaseTemporaryRT(ShaderConstants._PongTexture);
	}

	private void SetupScreenSpaceAmbientOcclusion(Camera camera, CommandBuffer cmd, int source, Material material)
	{
		if (m_SSAO.IsActive())
		{
			material.EnableKeyword(ShaderKeywordStrings.SSAO);
			using (new ProfilingScope(cmd, ProfilingSampler.Get(URPProfileId.SSAO)))
			{
				int num = 1;
				float num2 = -1f;
				Vector4 value = ((num2 < 0f) ? new Vector4(num2, 1f, -1f, 1f) : new Vector4(num2, 0f, 1f, 1f));
				cmd.SetGlobalVector(ShaderConstants.s_ScaleBiasID, value);
				Vector4 value2 = new Vector4(m_SSAO.intensity.value, m_SSAO.radius.value, 1f / (float)num, m_SSAO.sampleCount.value);
				Material screenSpaceAmbientOcclusion = m_Materials.screenSpaceAmbientOcclusion;
				screenSpaceAmbientOcclusion.SetVector(ShaderConstants.s_SSAOParamsID, value2);
				RenderTextureDescriptor descriptor = m_Descriptor;
				descriptor.msaaSamples = 1;
				descriptor.depthBufferBits = 0;
				descriptor.width /= num;
				descriptor.height /= num;
				descriptor.colorFormat = RenderTextureFormat.ARGB32;
				cmd.GetTemporaryRT(ShaderConstants.s_SSAOTexture1ID, descriptor, FilterMode.Bilinear);
				cmd.GetTemporaryRT(ShaderConstants.s_SSAOTexture2ID, descriptor, FilterMode.Bilinear);
				cmd.GetTemporaryRT(ShaderConstants.s_SSAOTexture3ID, descriptor, FilterMode.Bilinear);
				RenderInternal(cmd, ShaderConstants.s_SSAOTexture1ID, screenSpaceAmbientOcclusion, ShaderPasses.AO);
				RenderAndSetBaseMap(cmd, ShaderConstants.s_SSAOTexture1ID, ShaderConstants.s_SSAOTexture2ID, screenSpaceAmbientOcclusion, ShaderPasses.BlurHorizontal);
				RenderAndSetBaseMap(cmd, ShaderConstants.s_SSAOTexture2ID, ShaderConstants.s_SSAOTexture3ID, screenSpaceAmbientOcclusion, ShaderPasses.BlurVertical);
				RenderAndSetBaseMap(cmd, ShaderConstants.s_SSAOTexture3ID, ShaderConstants.s_SSAOTexture2ID, screenSpaceAmbientOcclusion, ShaderPasses.BlurFinal);
				cmd.SetGlobalTexture(ShaderConstants._ScreenSpaceOcclusionTexture, ShaderConstants.s_SSAOTexture2ID);
			}
		}
	}

	private void RenderInternal(CommandBuffer cmd, RenderTargetIdentifier target, Material material, ShaderPasses pass)
	{
		cmd.SetRenderTarget(target, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store, target, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.DontCare);
		cmd.DrawMesh(RenderingUtils.fullscreenMesh, Matrix4x4.identity, material, 0, (int)pass);
	}

	private void RenderAndSetBaseMap(CommandBuffer cmd, RenderTargetIdentifier baseMap, RenderTargetIdentifier target, Material material, ShaderPasses pass)
	{
		cmd.SetGlobalTexture(ShaderConstants.s_BaseMapID, baseMap);
		RenderInternal(cmd, target, material, pass);
	}

	private void EnsureRenderTexture(ref RenderTexture rt, RenderTextureDescriptor descriptor)
	{
		if (rt != null && (rt.width != descriptor.width || rt.height != descriptor.height))
		{
			RenderTexture.ReleaseTemporary(rt);
			rt = null;
		}
		if (rt == null)
		{
			rt = RenderTexture.GetTemporary(descriptor);
			if (!rt.IsCreated())
			{
				rt.Create();
			}
		}
	}

	private void SetupGroundTruthAmbientOcclusion(CommandBuffer cmd, CameraData cameraData, int source, Material material)
	{
		ComputeShader groundTruthAmbientOcclusion = m_Materials.groundTruthAmbientOcclusion;
		string name = "GTAOMain";
		string name2 = "BlurHorizontalMain";
		string name3 = "BlurVerticalMain";
		if (groundTruthAmbientOcclusion.HasKernel(name) && groundTruthAmbientOcclusion.HasKernel(name2) && groundTruthAmbientOcclusion.HasKernel(name3))
		{
			int kernelIndex = groundTruthAmbientOcclusion.FindKernel(name);
			int kernelIndex2 = groundTruthAmbientOcclusion.FindKernel(name2);
			int kernelIndex3 = groundTruthAmbientOcclusion.FindKernel(name3);
			material.EnableKeyword(ShaderKeywordStrings.SSAO);
			using (new ProfilingScope(cmd, ProfilingSampler.Get(URPProfileId.GTAO)))
			{
				RenderTextureDescriptor descriptor = m_Descriptor;
				int value = m_GTAO.downSamplingFactor.value;
				Vector2Int vector2Int = new Vector2Int(m_Descriptor.width, m_Descriptor.height);
				Vector2Int vector2Int2 = new Vector2Int(Mathf.CeilToInt((float)descriptor.width / (float)value), Mathf.CeilToInt((float)descriptor.height / (float)value));
				descriptor.depthBufferBits = 0;
				descriptor.msaaSamples = 1;
				descriptor.enableRandomWrite = true;
				descriptor.graphicsFormat = GraphicsFormat.R8_UNorm;
				cmd.GetTemporaryRT(ShaderConstants._GTAOVerticalBlurBufferID, descriptor);
				descriptor.graphicsFormat = GraphicsFormat.R8G8B8A8_UNorm;
				descriptor.height = vector2Int2.y;
				cmd.GetTemporaryRT(ShaderConstants._GTAOHorizontalBlurBufferID, descriptor);
				descriptor.width = vector2Int2.x;
				cmd.GetTemporaryRT(ShaderConstants._GTAOBufferID, descriptor);
				uint x = 0u;
				uint y = 0u;
				uint z = 0u;
				frameIndex++;
				cmd.SetComputeIntParam(groundTruthAmbientOcclusion, ShaderConstants._GTAOFrameIndexID, frameIndex % 64);
				groundTruthAmbientOcclusion.GetKernelThreadGroupSizes(kernelIndex, out x, out y, out z);
				cmd.SetComputeIntParam(groundTruthAmbientOcclusion, ShaderConstants._GTAODownsamplingFactorID, value);
				cmd.SetComputeVectorParam(groundTruthAmbientOcclusion, ShaderConstants._GTAOTextureSizeID, new Vector4(vector2Int.x, vector2Int.y, 1f / (float)vector2Int.x, 1f / (float)vector2Int.y));
				cmd.SetComputeFloatParam(groundTruthAmbientOcclusion, ShaderConstants._GTAOSampleRadiusID, m_GTAO.radius.value);
				cmd.SetComputeFloatParam(groundTruthAmbientOcclusion, ShaderConstants._GTAODistributionPowerID, m_GTAO.distributionPower.value);
				cmd.SetComputeFloatParam(groundTruthAmbientOcclusion, ShaderConstants._GTAOFalloffRangeID, m_GTAO.falloffRange.value);
				cmd.SetComputeVectorParam(groundTruthAmbientOcclusion, ShaderConstants._GTAOHightFogFalloff, new Vector4(m_GTAO.hightFogFalloff.value.x, m_GTAO.hightFogFalloff.value.y, 0f, 0f));
				cmd.SetComputeTextureParam(groundTruthAmbientOcclusion, kernelIndex, ShaderConstants._CameraColorTextureExt, cameraData.isSceneViewCamera ? ((RenderTargetIdentifier)Texture2D.whiteTexture) : m_ColorSourceExt.Identifier());
				cmd.SetComputeTextureParam(groundTruthAmbientOcclusion, kernelIndex, ShaderConstants._GTAODepthTextureID, m_DepthSource.Identifier());
				cmd.SetComputeTextureParam(groundTruthAmbientOcclusion, kernelIndex, ShaderConstants._GTAORWTextureID, ShaderConstants._GTAOBufferID);
				cmd.DispatchCompute(groundTruthAmbientOcclusion, kernelIndex, Mathf.CeilToInt((float)vector2Int2.x / (float)x), Mathf.CeilToInt((float)vector2Int2.y / (float)y), 1);
				groundTruthAmbientOcclusion.GetKernelThreadGroupSizes(kernelIndex2, out x, out y, out z);
				cmd.SetComputeTextureParam(groundTruthAmbientOcclusion, kernelIndex2, ShaderConstants._GTAODepthTextureID, m_DepthSource.Identifier());
				cmd.SetComputeTextureParam(groundTruthAmbientOcclusion, kernelIndex2, ShaderConstants._GTAOTextureID, ShaderConstants._GTAOBufferID);
				cmd.SetComputeTextureParam(groundTruthAmbientOcclusion, kernelIndex2, ShaderConstants._GTAORWBlurTextureID, ShaderConstants._GTAOHorizontalBlurBufferID);
				cmd.DispatchCompute(groundTruthAmbientOcclusion, kernelIndex2, Mathf.CeilToInt((float)vector2Int.x / (float)x), Mathf.CeilToInt((float)vector2Int2.y / (float)y), 1);
				groundTruthAmbientOcclusion.GetKernelThreadGroupSizes(kernelIndex3, out x, out y, out z);
				cmd.SetComputeTextureParam(groundTruthAmbientOcclusion, kernelIndex3, ShaderConstants._GTAODepthTextureID, m_DepthSource.Identifier());
				cmd.SetComputeTextureParam(groundTruthAmbientOcclusion, kernelIndex3, ShaderConstants._GTAOTextureID, ShaderConstants._GTAOHorizontalBlurBufferID);
				cmd.SetComputeTextureParam(groundTruthAmbientOcclusion, kernelIndex3, ShaderConstants._GTAORWFinalAOTextureID, ShaderConstants._GTAOVerticalBlurBufferID);
				cmd.DispatchCompute(groundTruthAmbientOcclusion, kernelIndex3, Mathf.CeilToInt((float)vector2Int.x / (float)x), Mathf.CeilToInt((float)vector2Int.y / (float)y), 1);
				cmd.SetGlobalTexture(ShaderConstants._ScreenSpaceOcclusionTexture, ShaderConstants._GTAOVerticalBlurBufferID);
				cmd.SetGlobalFloat(ShaderConstants._GTAOIntensityID, m_GTAO.intensity.value);
				cmd.ReleaseTemporaryRT(ShaderConstants._GTAOBufferID);
				cmd.ReleaseTemporaryRT(ShaderConstants._GTAOHorizontalBlurBufferID);
			}
			GL.GetGPUProjectionMatrix(cameraData.camera.projectionMatrix, renderIntoTexture: true);
		}
	}
}
