using System;
using System.Collections.Generic;
using Unity.Collections;
using UnityEngine.Experimental.GlobalIllumination;
using UnityEngine.Experimental.Rendering;

namespace UnityEngine.Rendering.Universal;

public sealed class UniversalRenderPipeline : RenderPipeline
{
	internal static class PerFrameBuffer
	{
		public static int _GlossyEnvironmentColor;

		public static int _SubtractiveShadowColor;

		public static int _Time;

		public static int _SinTime;

		public static int _CosTime;

		public static int unity_DeltaTime;

		public static int _TimeParameters;
	}

	internal static class PerCameraBuffer
	{
		public static int _InvCameraViewProj;

		public static int _ScaledScreenParams;

		public static int _ScreenParams;

		public static int _WorldSpaceCameraPos;
	}

	public const string k_ShaderTagName = "UniversalPipeline";

	private const string k_RenderCameraTag = "Render Camera";

	private static ProfilingSampler _CameraProfilingSampler = new ProfilingSampler("Render Camera");

	private const int k_MaxVisibleAdditionalLightsSSBO = 256;

	private const int k_MaxVisibleAdditionalLightsUBO = 32;

	public static bool EnableBaseCameraRender = true;

	private static int m_shadowSupport = -1;

	private static List<Vector4> m_ShadowBiasData = new List<Vector4>();

	private static readonly CameraDataComparer s_CameraDataComparer = new CameraDataComparer();

	private static Lightmapping.RequestLightsDelegate lightsDelegate = (Light[] requests, NativeArray<LightDataGI> lightsOutput) =>
	{
		LightDataGI value = default;
		for (int i = 0; i < requests.Length; i++)
		{
			Light light = requests[i];
			value.InitNoBake(light.GetInstanceID());
			lightsOutput.set_Item(i, value);
		}
		Debug.LogWarning("Realtime GI is not supported in Universal Pipeline.");
	};

	public static float maxShadowBias => 10f;

	public static float minRenderScale => 0.1f;

	public static float maxRenderScale => 2f;

	public static int maxPerObjectLights
	{
		get
		{
			if (SystemInfo.graphicsDeviceType != GraphicsDeviceType.OpenGLES2)
			{
				return 8;
			}
			return 4;
		}
	}

	public static int maxVisibleAdditionalLights
	{
		get
		{
			if (RenderingUtils.useStructuredBuffer)
			{
				return 256;
			}
			GraphicsDeviceType graphicsDeviceType = SystemInfo.graphicsDeviceType;
			if (graphicsDeviceType == GraphicsDeviceType.Direct3D11 || graphicsDeviceType == GraphicsDeviceType.Direct3D12 || graphicsDeviceType == GraphicsDeviceType.Switch)
			{
				return 256;
			}
			return 32;
		}
	}

	public static int maxVisibleAdditionalLightWithCookies => 4;

	internal static int maxScriptableRenderers => 16;

	public static UniversalRenderPipelineAsset asset => GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;

	public UniversalRenderPipeline(UniversalRenderPipelineAsset asset)
	{
		SetSupportedRenderingFeatures();
		PerFrameBuffer._GlossyEnvironmentColor = Shader.PropertyToID("_GlossyEnvironmentColor");
		PerFrameBuffer._SubtractiveShadowColor = Shader.PropertyToID("_SubtractiveShadowColor");
		PerFrameBuffer._Time = Shader.PropertyToID("_Time");
		PerFrameBuffer._SinTime = Shader.PropertyToID("_SinTime");
		PerFrameBuffer._CosTime = Shader.PropertyToID("_CosTime");
		PerFrameBuffer.unity_DeltaTime = Shader.PropertyToID("unity_DeltaTime");
		PerFrameBuffer._TimeParameters = Shader.PropertyToID("_TimeParameters");
		PerCameraBuffer._InvCameraViewProj = Shader.PropertyToID("_InvCameraViewProj");
		PerCameraBuffer._ScreenParams = Shader.PropertyToID("_ScreenParams");
		PerCameraBuffer._ScaledScreenParams = Shader.PropertyToID("_ScaledScreenParams");
		PerCameraBuffer._WorldSpaceCameraPos = Shader.PropertyToID("_WorldSpaceCameraPos");
		if (QualitySettings.antiAliasing != asset.msaaSampleCount)
		{
			QualitySettings.antiAliasing = asset.msaaSampleCount;
		}
		Shader.globalRenderPipeline = "UniversalPipeline,LightweightPipeline";
		Lightmapping.SetDelegate(lightsDelegate);
		CameraCaptureBridge.enabled = true;
		RenderingUtils.ClearSystemInfoCache();
	}

	protected override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
		Shader.globalRenderPipeline = "";
		SupportedRenderingFeatures.active = new SupportedRenderingFeatures();
		ShaderData.instance.Dispose();
		Lightmapping.ResetDelegate();
		CameraCaptureBridge.enabled = false;
	}

	protected override void Render(ScriptableRenderContext renderContext, Camera[] cameras)
	{
		RenderPipeline.BeginFrameRendering(renderContext, cameras);
		GraphicsSettings.lightsUseLinearIntensity = QualitySettings.activeColorSpace == ColorSpace.Linear;
		GraphicsSettings.useScriptableRenderPipelineBatching = asset.useSRPBatcher;
		SetupPerFrameShaderConstants();
		SortCameras(cameras);
		bool flag = false;
		Camera[] array = cameras;
		foreach (Camera camera in array)
		{
			if (camera.enabled && camera.TryGetComponent<UniversalAdditionalCameraData>(out var component))
			{
				flag = component.renderType == CameraRenderType.CustomUIGamma;
				if (flag)
				{
					break;
				}
			}
		}
		CommandBuffer commandBuffer = CommandBufferPool.Get("CreateVirtualBackbuffer");
		if (flag)
		{
			RenderTextureDescriptor renderTextureDescriptor = new RenderTextureDescriptor(Screen.width, Screen.height, GraphicsFormat.R8G8B8A8_UNorm, 0, 0);
			renderTextureDescriptor.sRGB = false;
			RenderTextureDescriptor desc = renderTextureDescriptor;
			commandBuffer.GetTemporaryRT(desc: new RenderTextureDescriptor(Screen.width, Screen.height, RenderTextureFormat.Depth, asset.depthBufferBits), nameID: RenderTargetHandle.VirtualDepthCameraTarget.id);
			commandBuffer.GetTemporaryRT(RenderTargetHandle.VirtualColorCameraTarget.id, desc);
			renderContext.ExecuteCommandBuffer(commandBuffer);
		}
		bool flag2 = false;
		bool flag3 = false;
		array = cameras;
		foreach (Camera camera2 in array)
		{
			if (!IsGameCamera(camera2))
			{
				continue;
			}
			camera2.TryGetComponent<UniversalAdditionalCameraData>(out var component2);
			if (!(component2 != null))
			{
				continue;
			}
			if (component2.renderType == CameraRenderType.Base && camera2.targetTexture == null)
			{
				flag3 = true;
			}
			else if (component2.renderType == CameraRenderType.CustomUILinear || component2.renderType == CameraRenderType.CustomUIGamma)
			{
				if (!component2.clearDepth)
				{
					flag2 = true;
				}
				break;
			}
		}
		flag2 &= flag3;
		bool isClearUIColor = !flag3 || !EnableBaseCameraRender;
		foreach (Camera camera3 in cameras)
		{
			if (IsGameCamera(camera3))
			{
				camera3.TryGetComponent<UniversalAdditionalCameraData>(out var component3);
				if (component3 != null && (component3.renderType == CameraRenderType.CustomUILinear || component3.renderType == CameraRenderType.CustomUIGamma))
				{
					RenderPipeline.BeginCameraRendering(renderContext, camera3);
					RenderSingleCamera(renderContext, camera3, flag, flag2, isClearUIColor);
					RenderPipeline.EndCameraRendering(renderContext, camera3);
					isClearUIColor = false;
				}
				else if (EnableBaseCameraRender || !camera3.CompareTag("MainCamera"))
				{
					RenderCameraStack(renderContext, camera3, flag, flag2);
				}
			}
			else
			{
				RenderPipeline.BeginCameraRendering(renderContext, camera3);
				UpdateVolumeFramework(camera3, null);
				RenderSingleCamera(renderContext, camera3);
				RenderPipeline.EndCameraRendering(renderContext, camera3);
			}
		}
		commandBuffer.Clear();
		commandBuffer.ReleaseTemporaryRT(RenderTargetHandle.VirtualColorCameraTarget.id);
		commandBuffer.ReleaseTemporaryRT(RenderTargetHandle.VirtualDepthCameraTarget.id);
		renderContext.ExecuteCommandBuffer(commandBuffer);
		CommandBufferPool.Release(commandBuffer);
		RenderPipeline.EndFrameRendering(renderContext, cameras);
	}

	public static void RenderSingleCamera(ScriptableRenderContext context, Camera camera, bool needUseVirtualbackbuffer = false, bool isResolveBaseCameraDepth = false, bool isClearUIColor = false)
	{
		UniversalAdditionalCameraData component = null;
		if (IsGameCamera(camera))
		{
			camera.gameObject.TryGetComponent<UniversalAdditionalCameraData>(out component);
		}
		InitializeCameraData(camera, component, out var cameraData);
		if (cameraData.renderType == CameraRenderType.CustomUILinear || cameraData.renderType == CameraRenderType.CustomUIGamma)
		{
			if (isResolveBaseCameraDepth)
			{
				cameraData.clearDepth = false;
			}
			if (isClearUIColor)
			{
				cameraData.isUIClearColor = true;
			}
		}
		RenderSingleCamera(context, cameraData, lastCamera: true, cameraData.postProcessEnabled, needUseVirtualbackbuffer);
	}

	private static void RenderSingleCamera(ScriptableRenderContext context, CameraData cameraData, bool lastCamera, bool anyPostProcessingEnabled, bool needUseVirtualbackbuffer = false)
	{
		Camera camera = cameraData.camera;
		ScriptableRenderer renderer = cameraData.renderer;
		if (renderer == null)
		{
			Debug.LogWarning($"Trying to render {camera.name} with an invalid renderer. Camera rendering will be skipped.");
		}
		else
		{
			if (!camera.TryGetCullingParameters(IsStereoEnabled(camera), out var cullingParameters))
			{
				return;
			}
			SetupPerCameraShaderConstants(in cameraData);
			ProfilingSampler profilingSampler = ((asset.debugLevel >= PipelineDebugLevel.Profiling) ? new ProfilingSampler(camera.name) : _CameraProfilingSampler);
			CommandBuffer commandBuffer = CommandBufferPool.Get(profilingSampler.name);
			using (new ProfilingScope(commandBuffer, profilingSampler))
			{
				renderer.Clear(cameraData.renderType);
				renderer.SetupCullingParameters(ref cullingParameters, ref cameraData);
				context.ExecuteCommandBuffer(commandBuffer);
				commandBuffer.Clear();
				CullingResults cullResults = context.Cull(ref cullingParameters);
				InitializeRenderingData(asset, ref cameraData, ref cullResults, lastCamera, anyPostProcessingEnabled, needUseVirtualbackbuffer, out var renderingData);
				using (new ProfilingScope(commandBuffer, ProfilingSampler.Get(URPProfileId.RenderSetup)))
				{
					renderer.Setup(context, ref renderingData);
				}
				using (new ProfilingScope(commandBuffer, ProfilingSampler.Get(URPProfileId.RenderExecute)))
				{
					renderer.Execute(context, ref renderingData);
				}
			}
			context.ExecuteCommandBuffer(commandBuffer);
			CommandBufferPool.Release(commandBuffer);
			context.Submit();
		}
	}

	private static void RenderCameraStack(ScriptableRenderContext context, Camera baseCamera, bool needUseVirtualbackbuffer, bool requiresDepthTextureForSucceedingOperation = true)
	{
		baseCamera.TryGetComponent<UniversalAdditionalCameraData>(out var component);
		if (component != null && component.renderType == CameraRenderType.Overlay)
		{
			return;
		}
		ScriptableRenderer scriptableRenderer = component?.scriptableRenderer;
		List<Camera> list = ((scriptableRenderer == null || !scriptableRenderer.supportedRenderingFeatures.cameraStacking) ? null : component?.cameraStack);
		bool flag = component != null && component.renderPostProcessing;
		flag &= SystemInfo.graphicsDeviceType != GraphicsDeviceType.OpenGLES2;
		int num = -1;
		if (list != null && list.Count > 0)
		{
			if (!IsMultiPassStereoEnabled(baseCamera))
			{
				Type type = component?.scriptableRenderer.GetType();
				for (int i = 0; i < list.Count; i++)
				{
					Camera camera = list.get_Item(i);
					if (camera != null && camera.isActiveAndEnabled)
					{
						camera.TryGetComponent<UniversalAdditionalCameraData>(out var component2);
						if (component2 == null || component2.renderType != CameraRenderType.Overlay)
						{
							Debug.LogWarning($"Stack can only contain Overlay cameras. {camera.name} will skip rendering.");
							continue;
						}
						if (component2?.scriptableRenderer.GetType() != type)
						{
							Debug.LogWarning($"Only cameras with the same renderer type as the base camera can be stacked. {camera.name} will skip rendering");
							continue;
						}
						flag |= component2.renderPostProcessing;
						num = i;
					}
				}
			}
			else
			{
				Debug.LogWarning("Multi pass stereo mode doesn't support Camera Stacking. Overlay cameras will skip rendering.");
			}
		}
		bool flag2 = num == -1;
		RenderPipeline.BeginCameraRendering(context, baseCamera);
		UpdateVolumeFramework(baseCamera, component);
		InitializeCameraData(baseCamera, component, out var cameraData);
		cameraData.requiresDepthTextureForSucceedingOperation = requiresDepthTextureForSucceedingOperation;
		RenderSingleCamera(context, cameraData, flag2, flag, needUseVirtualbackbuffer);
		RenderPipeline.EndCameraRendering(context, baseCamera);
		if (flag2)
		{
			return;
		}
		for (int j = 0; j < list.Count; j++)
		{
			Camera camera2 = list.get_Item(j);
			if (camera2.isActiveAndEnabled)
			{
				camera2.TryGetComponent<UniversalAdditionalCameraData>(out var component3);
				if (component3 != null)
				{
					CameraData cameraData2 = cameraData;
					flag2 = j == num;
					RenderPipeline.BeginCameraRendering(context, camera2);
					InitializeAdditionalCameraData(camera2, component3, ref cameraData2);
					RenderSingleCamera(context, cameraData2, flag2, flag);
					RenderPipeline.EndCameraRendering(context, camera2);
				}
			}
		}
	}

	private static void UpdateVolumeFramework(Camera camera, UniversalAdditionalCameraData additionalCameraData)
	{
		LayerMask layerMask = 1;
		Transform transform = camera.transform;
		if (additionalCameraData != null)
		{
			layerMask = additionalCameraData.volumeLayerMask;
			transform = ((additionalCameraData.volumeTrigger != null) ? additionalCameraData.volumeTrigger : transform);
		}
		else if (camera.cameraType == CameraType.SceneView)
		{
			Camera main = Camera.main;
			UniversalAdditionalCameraData component = null;
			if (main != null && main.TryGetComponent<UniversalAdditionalCameraData>(out component))
			{
				layerMask = component.volumeLayerMask;
			}
			transform = ((component != null && component.volumeTrigger != null) ? component.volumeTrigger : transform);
		}
		VolumeManager.instance.Update(transform, layerMask);
	}

	private static bool CheckOpaquePostProcessForDepth(in CameraData cameraData)
	{
		VolumeStack stack = VolumeManager.instance.stack;
		if (stack.GetComponent<ExponentialHeightFog>().IsActive() || stack.GetComponent<ExponentialHeightFog>().LinearFogEnabled.value)
		{
			return true;
		}
		if (stack.GetComponent<OutlineAndFresnel>().IsActive())
		{
			return true;
		}
		if (stack.GetComponent<SceneScanLine>().IsActive())
		{
			return true;
		}
		if (stack.GetComponent<OpaqueDepthOfField>().IsActive())
		{
			return true;
		}
		if (stack.GetComponent<GroundTruthAmbientOcclusion>().IsActive())
		{
			return true;
		}
		return false;
	}

	private static bool CheckPostProcessForDepth(in CameraData cameraData, bool mobileTarget)
	{
		if (cameraData.antialiasing == AntialiasingMode.SubpixelMorphologicalAntiAliasing && cameraData.smaaEdgeDetection == SMAAEdgeDection.Depth)
		{
			return true;
		}
		VolumeStack stack = VolumeManager.instance.stack;
		if (stack.GetComponent<DepthOfField>().IsActive())
		{
			return true;
		}
		if (stack.GetComponent<CloudShadow>().IsActive())
		{
			return true;
		}
		if (stack.GetComponent<Sharpen>().IsActive())
		{
			return true;
		}
		if (stack.GetComponent<SunFlares>().IsActive())
		{
			return true;
		}
		if (stack.GetComponent<MotionBlur>().IsActive())
		{
			return true;
		}
		if (stack.GetComponent<EdgeDetect>().IsActive() && stack.GetComponent<EdgeDetect>().IsRequireDepth())
		{
			return true;
		}
		if (stack.GetComponent<TemporalAntiAliasing>().IsActive() && !mobileTarget)
		{
			return true;
		}
		if (stack.GetComponent<ScanLineEx>().IsActive())
		{
			return true;
		}
		return false;
	}

	private static void SetSupportedRenderingFeatures()
	{
	}

	private static void InitializeCameraData(Camera camera, UniversalAdditionalCameraData additionalCameraData, out CameraData cameraData)
	{
		cameraData = default;
		InitializeStackedCameraData(camera, additionalCameraData, ref cameraData);
		InitializeAdditionalCameraData(camera, additionalCameraData, ref cameraData);
	}

	private static void InitializeStackedCameraData(Camera baseCamera, UniversalAdditionalCameraData baseAdditionalCameraData, ref CameraData cameraData)
	{
		UniversalRenderPipelineAsset universalRenderPipelineAsset = asset;
		cameraData.targetTexture = baseCamera.targetTexture;
		cameraData.isStereoEnabled = IsStereoEnabled(baseCamera);
		cameraData.isSceneViewCamera = baseCamera.cameraType == CameraType.SceneView;
		cameraData.isUIClearColor = false;
		cameraData.numberOfXRPasses = 1;
		cameraData.isXRMultipass = false;
		if (cameraData.isSceneViewCamera)
		{
			cameraData.volumeLayerMask = 1;
			cameraData.volumeTrigger = null;
			cameraData.isStopNaNEnabled = false;
			cameraData.isDitheringEnabled = false;
			cameraData.antialiasing = AntialiasingMode.None;
			cameraData.smaaQuality = SMAAQuality.Low;
			cameraData.smaaEdgeDetection = SMAAEdgeDection.Color;
			cameraData.fxaaQuality = FXAAQuality.Low;
			cameraData.hasHSR = SystemInfo.hasHiddenSurfaceRemovalOnGPU;
			cameraData.enableSGSR = false;
			cameraData.isNeedAlpha = false;
			cameraData.closeAdditionalLightShadowForCharacter = false;
		}
		else if (baseAdditionalCameraData != null)
		{
			cameraData.volumeLayerMask = baseAdditionalCameraData.volumeLayerMask;
			cameraData.volumeTrigger = ((baseAdditionalCameraData.volumeTrigger == null) ? baseCamera.transform : baseAdditionalCameraData.volumeTrigger);
			cameraData.isStopNaNEnabled = baseAdditionalCameraData.stopNaN && SystemInfo.graphicsShaderLevel >= 35;
			cameraData.isDitheringEnabled = baseAdditionalCameraData.dithering;
			cameraData.antialiasing = baseAdditionalCameraData.antialiasing;
			cameraData.smaaQuality = baseAdditionalCameraData.smaaQuality;
			cameraData.smaaEdgeDetection = baseAdditionalCameraData.smaaEdgeDection;
			cameraData.fxaaQuality = baseAdditionalCameraData.fxaaQuality;
			cameraData.hasHSR = baseAdditionalCameraData.hasHSR;
			cameraData.isNeedAlpha = baseAdditionalCameraData.needAlpha;
			cameraData.depthPassPipeline = (DepthPassPipeline)baseAdditionalCameraData.depthPipelineSetting;
			cameraData.enableSGSR = baseAdditionalCameraData.enableSGSR;
			cameraData.closeAdditionalLightShadowForCharacter = baseAdditionalCameraData.CloseAdditionalLightShadowForCharacter;
		}
		else
		{
			cameraData.volumeLayerMask = 1;
			cameraData.volumeTrigger = null;
			cameraData.isStopNaNEnabled = false;
			cameraData.isDitheringEnabled = false;
			cameraData.antialiasing = AntialiasingMode.None;
			cameraData.smaaQuality = SMAAQuality.Low;
			cameraData.fxaaQuality = FXAAQuality.Low;
			cameraData.hasHSR = SystemInfo.hasHiddenSurfaceRemovalOnGPU;
			cameraData.isNeedAlpha = false;
			cameraData.enableSGSR = false;
			cameraData.closeAdditionalLightShadowForCharacter = false;
		}
		cameraData.validAdditionalLightShadow = false;
		int msaaSamples = 1;
		if (baseCamera.allowMSAA && universalRenderPipelineAsset.msaaSampleCount > 1)
		{
			msaaSamples = ((baseCamera.targetTexture != null) ? baseCamera.targetTexture.antiAliasing : universalRenderPipelineAsset.msaaSampleCount);
		}
		cameraData.isHdrEnabled = baseCamera.allowHDR && universalRenderPipelineAsset.supportsHDR;
		Rect rect = baseCamera.rect;
		cameraData.pixelRect = baseCamera.pixelRect;
		cameraData.pixelWidth = baseCamera.pixelWidth;
		cameraData.pixelHeight = baseCamera.pixelHeight;
		cameraData.aspectRatio = (float)cameraData.pixelWidth / (float)cameraData.pixelHeight;
		cameraData.isDefaultViewport = !(Math.Abs(rect.x) > 0f) && !(Math.Abs(rect.y) > 0f) && !(Math.Abs(rect.width) < 1f) && !(Math.Abs(rect.height) < 1f);
		float num = (XRGraphics.enabled ? XRGraphics.eyeTextureResolutionScale : universalRenderPipelineAsset.renderScale);
		cameraData.renderScale = ((Mathf.Abs(1f - num) < 0.05f) ? 1f : num);
		SortingCriteria sortingCriteria = SortingCriteria.CommonOpaque;
		SortingCriteria sortingCriteria2 = SortingCriteria.SortingLayer | SortingCriteria.RenderQueue | SortingCriteria.OptimizeStateChanges | SortingCriteria.CanvasOrder;
		bool hasHSR = cameraData.hasHSR;
		bool flag = ((baseCamera.opaqueSortMode == OpaqueSortMode.Default) & hasHSR) || baseCamera.opaqueSortMode == OpaqueSortMode.NoDistanceSort;
		cameraData.defaultOpaqueSortFlags = (flag ? sortingCriteria2 : sortingCriteria);
		cameraData.captureActions = CameraCaptureBridge.GetCaptureActions(baseCamera);
		bool needsAlpha = cameraData.isNeedAlpha || Graphics.preserveFramebufferAlpha;
		cameraData.cameraTargetDescriptor = CreateRenderTextureDescriptor(baseCamera, cameraData.renderScale, cameraData.isStereoEnabled, cameraData.isHdrEnabled, msaaSamples, needsAlpha, universalRenderPipelineAsset.depthBufferBits, cameraData.isSceneViewCamera);
	}

	private static void InitializeAdditionalCameraData(Camera camera, UniversalAdditionalCameraData additionalCameraData, ref CameraData cameraData)
	{
		UniversalRenderPipelineAsset universalRenderPipelineAsset = asset;
		cameraData.camera = camera;
		bool flag = universalRenderPipelineAsset.supportsMainLightShadows || universalRenderPipelineAsset.supportsAdditionalLightShadows;
		cameraData.maxShadowDistance = Mathf.Min(universalRenderPipelineAsset.shadowDistance, camera.farClipPlane);
		cameraData.maxShadowDistance = ((flag && cameraData.maxShadowDistance >= camera.nearClipPlane) ? cameraData.maxShadowDistance : 0f);
		cameraData.viewMatrix = camera.worldToCameraMatrix;
		cameraData.projectionMatrix = ((!camera.orthographic && !cameraData.isStereoEnabled && cameraData.pixelRect != camera.pixelRect) ? Matrix4x4.Perspective(camera.fieldOfView, cameraData.aspectRatio, camera.nearClipPlane, camera.farClipPlane) : camera.projectionMatrix);
		if (cameraData.isSceneViewCamera)
		{
			cameraData.renderType = CameraRenderType.Base;
			cameraData.clearDepth = true;
			cameraData.postProcessEnabled = CoreUtils.ArePostProcessesEnabled(camera);
			cameraData.opaqueDepthOnlyEnabled = false;
			cameraData.requiresDepthTexture = universalRenderPipelineAsset.supportsCameraDepthTexture;
			cameraData.requiresOpaqueTexture = universalRenderPipelineAsset.supportsCameraOpaqueTexture;
			cameraData.renderer = asset.scriptableRenderer;
			cameraData.requiresDepthPrepass = false;
		}
		else if (additionalCameraData != null)
		{
			cameraData.renderType = additionalCameraData.renderType;
			cameraData.clearDepth = additionalCameraData.renderType == CameraRenderType.Base || additionalCameraData.clearDepth;
			cameraData.postProcessEnabled = additionalCameraData.renderPostProcessing;
			cameraData.opaqueDepthOnlyEnabled = additionalCameraData.opaqueDepthOnlyEnable;
			cameraData.maxShadowDistance = (additionalCameraData.renderShadows ? cameraData.maxShadowDistance : 0f);
			cameraData.requiresDepthTexture = additionalCameraData.requiresDepthTexture;
			cameraData.requiresOpaqueTexture = additionalCameraData.requiresColorTexture;
			cameraData.renderer = additionalCameraData.scriptableRenderer;
			cameraData.resolutionQuality = additionalCameraData.resolutionQuality;
		}
		else
		{
			cameraData.renderType = CameraRenderType.Base;
			cameraData.clearDepth = true;
			cameraData.postProcessEnabled = false;
			cameraData.opaqueDepthOnlyEnabled = false;
			cameraData.requiresDepthTexture = universalRenderPipelineAsset.supportsCameraDepthTexture;
			cameraData.requiresOpaqueTexture = universalRenderPipelineAsset.supportsCameraOpaqueTexture;
			cameraData.renderer = asset.scriptableRenderer;
			cameraData.requiresDepthPrepass = false;
		}
		if (cameraData.renderType == CameraRenderType.Overlay || cameraData.renderType == CameraRenderType.CustomUILinear || cameraData.renderType == CameraRenderType.CustomUIGamma)
		{
			cameraData.requiresDepthTexture = false;
			cameraData.requiresOpaqueTexture = false;
		}
		cameraData.requiresDepthTextureForSucceedingOperation = false;
		cameraData.postProcessEnabled &= SystemInfo.graphicsDeviceType != GraphicsDeviceType.OpenGLES2;
		if (cameraData.postProcessEnabled && cameraData.renderType == CameraRenderType.Base)
		{
			cameraData.requiresDepthTextureForOpaquePostFX = cameraData.isSceneViewCamera || CheckOpaquePostProcessForDepth(in cameraData);
			cameraData.requiresDepthTextureForPostFX = cameraData.isSceneViewCamera || CheckPostProcessForDepth(in cameraData, cameraData.renderer.MobilePlatform);
		}
		else
		{
			cameraData.requiresDepthTextureForOpaquePostFX = false;
			cameraData.requiresDepthTextureForPostFX = false;
		}
	}

	private static void InitializeRenderingData(UniversalRenderPipelineAsset settings, ref CameraData cameraData, ref CullingResults cullResults, bool lastCamera, bool anyPostProcessingEnabled, bool needUseVirtualBackbuffer, out RenderingData renderingData)
	{
		NativeArray<VisibleLight> visibleLights = cullResults.visibleLights;
		int mainLightIndex = GetMainLightIndex(settings, visibleLights);
		bool mainLightCastShadows = false;
		bool flag = false;
		if (cameraData.maxShadowDistance > 0f)
		{
			mainLightCastShadows = mainLightIndex != -1 && visibleLights.get_Item(mainLightIndex).light != null && visibleLights.get_Item(mainLightIndex).light.shadows != LightShadows.None;
			if (settings.additionalLightsRenderingMode == LightRenderingMode.PerPixel)
			{
				for (int i = 0; i < visibleLights.Length; i++)
				{
					if (i != mainLightIndex)
					{
						Light light = visibleLights.get_Item(i).light;
						if (visibleLights.get_Item(i).lightType == LightType.Spot && light != null && light.shadows != LightShadows.None)
						{
							flag = true;
							break;
						}
					}
				}
			}
		}
		renderingData.useVirtualBackbuffer = needUseVirtualBackbuffer && cameraData.targetTexture == null;
		renderingData.cullResults = cullResults;
		renderingData.cameraData = cameraData;
		InitializeLightData(settings, visibleLights, mainLightIndex, out renderingData.lightData);
		InitializeShadowData(settings, visibleLights, mainLightCastShadows, flag && !renderingData.lightData.shadeAdditionalLightsPerVertex, out renderingData.shadowData);
		InitializePostProcessingData(settings, out renderingData.postProcessingData);
		renderingData.supportsDynamicBatching = settings.supportsDynamicBatching;
		renderingData.perObjectData = GetPerObjectLightFlags(renderingData.lightData.additionalLightsCount);
		renderingData.lastCamera = lastCamera;
		renderingData.anyPostProcessingEnabled = anyPostProcessingEnabled;
		renderingData.killAlphaInFinalBlit = false;
	}

	private static bool Supportshadow()
	{
		if (m_shadowSupport == -1)
		{
			m_shadowSupport = (SystemInfo.supportsShadows ? 1 : 0);
		}
		return m_shadowSupport == 1;
	}

	private static void InitializeShadowData(UniversalRenderPipelineAsset settings, NativeArray<VisibleLight> visibleLights, bool mainLightCastShadows, bool additionalLightsCastShadows, out ShadowData shadowData)
	{
		m_ShadowBiasData.Clear();
		for (int i = 0; i < visibleLights.Length; i++)
		{
			Light light = visibleLights.get_Item(i).light;
			UniversalAdditionalLightData component = null;
			if (light != null)
			{
				light.gameObject.TryGetComponent<UniversalAdditionalLightData>(out component);
			}
			if ((bool)component && !component.usePipelineSettings)
			{
				m_ShadowBiasData.Add(new Vector4(light.shadowBias, light.shadowNormalBias, 0f, 0f));
			}
			else
			{
				m_ShadowBiasData.Add(new Vector4(settings.shadowDepthBias, settings.shadowNormalBias, 0f, 0f));
			}
		}
		shadowData.bias = m_ShadowBiasData;
		shadowData.supportsMainLightShadows = (Supportshadow() && settings.supportsMainLightShadows) & mainLightCastShadows;
		shadowData.requiresScreenSpaceShadowResolve = false;
		shadowData.mainLightShadowCascadesCount = settings.shadowCascadeOption switch
		{
			ShadowCascadesOption.FourCascades => 4, 
			ShadowCascadesOption.TwoCascades => 2, 
			_ => 1, 
		};
		shadowData.mainLightShadowmapWidth = settings.mainLightShadowmapResolution;
		shadowData.mainLightShadowmapHeight = settings.mainLightShadowmapResolution;
		switch (shadowData.mainLightShadowCascadesCount)
		{
		case 1:
			shadowData.mainLightShadowCascadesSplit = new Vector3(1f, 0f, 0f);
			break;
		case 2:
			shadowData.mainLightShadowCascadesSplit = new Vector3(settings.cascade2Split, 1f, 0f);
			break;
		default:
			shadowData.mainLightShadowCascadesSplit = settings.cascade4Split;
			break;
		}
		shadowData.supportsAdditionalLightShadows = (Supportshadow() && settings.supportsAdditionalLightShadows) & additionalLightsCastShadows;
		shadowData.additionalLightsShadowmapWidth = (shadowData.additionalLightsShadowmapHeight = settings.additionalLightsShadowmapResolution);
		shadowData.supportsSoftShadows = settings.supportsSoftShadows && (shadowData.supportsMainLightShadows || shadowData.supportsAdditionalLightShadows);
		shadowData.shadowmapDepthBufferBits = 16;
	}

	private static void InitializePostProcessingData(UniversalRenderPipelineAsset settings, out PostProcessingData postProcessingData)
	{
		postProcessingData.gradingMode = (settings.supportsHDR ? settings.colorGradingMode : ColorGradingMode.LowDynamicRange);
		postProcessingData.lutSize = settings.colorGradingLutSize;
	}

	private static void InitializeLightData(UniversalRenderPipelineAsset settings, NativeArray<VisibleLight> visibleLights, int mainLightIndex, out LightData lightData)
	{
		int val = maxPerObjectLights;
		int val2 = maxVisibleAdditionalLights;
		lightData.mainLightIndex = mainLightIndex;
		if (settings.additionalLightsRenderingMode != LightRenderingMode.Disabled)
		{
			lightData.additionalLightsCount = Math.Min((mainLightIndex != -1) ? (visibleLights.Length - 1) : visibleLights.Length, val2);
			lightData.maxPerObjectAdditionalLightsCount = Math.Min(settings.maxAdditionalLightsCount, val);
		}
		else
		{
			lightData.additionalLightsCount = 0;
			lightData.maxPerObjectAdditionalLightsCount = 0;
		}
		lightData.shadeAdditionalLightsPerVertex = settings.additionalLightsRenderingMode == LightRenderingMode.PerVertex;
		lightData.visibleLights = visibleLights;
		lightData.supportsMixedLighting = settings.supportsMixedLighting;
	}

	private static PerObjectData GetPerObjectLightFlags(int additionalLightsCount)
	{
		PerObjectData perObjectData = PerObjectData.LightProbe | PerObjectData.ReflectionProbes | PerObjectData.Lightmaps | PerObjectData.LightData | PerObjectData.OcclusionProbe | PerObjectData.ShadowMask;
		if (additionalLightsCount > 0)
		{
			perObjectData |= PerObjectData.LightData;
			if (!RenderingUtils.useStructuredBuffer)
			{
				perObjectData |= PerObjectData.LightIndices;
			}
		}
		return perObjectData;
	}

	private static int GetMainLightIndex(UniversalRenderPipelineAsset settings, NativeArray<VisibleLight> visibleLights)
	{
		int length = visibleLights.Length;
		if (length == 0 || settings.mainLightRenderingMode != LightRenderingMode.PerPixel)
		{
			return -1;
		}
		Light sun = RenderSettings.sun;
		int result = -1;
		float num = 0f;
		for (int i = 0; i < length; i++)
		{
			VisibleLight visibleLight = visibleLights.get_Item(i);
			Light light = visibleLight.light;
			if (light == null)
			{
				break;
			}
			if (light == sun)
			{
				return i;
			}
			if (visibleLight.lightType == LightType.Directional && light.intensity > num)
			{
				num = light.intensity;
				result = i;
			}
		}
		return result;
	}

	private static void SetupPerFrameShaderConstants()
	{
		SphericalHarmonicsL2 ambientProbe = RenderSettings.ambientProbe;
		Color color = CoreUtils.ConvertLinearToActiveColorSpace(new Color(ambientProbe.get_Item(0, 0), ambientProbe.get_Item(1, 0), ambientProbe.get_Item(2, 0)) * RenderSettings.reflectionIntensity);
		Shader.SetGlobalVector(PerFrameBuffer._GlossyEnvironmentColor, color);
		Shader.SetGlobalVector(PerFrameBuffer._SubtractiveShadowColor, CoreUtils.ConvertSRGBToActiveColorSpace(RenderSettings.subtractiveShadowColor));
	}

	private static void SetupPerCameraShaderConstants(in CameraData cameraData)
	{
		Camera camera = cameraData.camera;
		Rect pixelRect = cameraData.pixelRect;
		float num = pixelRect.width * cameraData.renderScale;
		float num2 = pixelRect.height * cameraData.renderScale;
		Shader.SetGlobalVector(PerCameraBuffer._ScaledScreenParams, new Vector4(num, num2, 1f + 1f / num, 1f + 1f / num2));
		Shader.SetGlobalVector(PerCameraBuffer._WorldSpaceCameraPos, camera.transform.position);
		float num3 = pixelRect.width;
		float num4 = pixelRect.height;
		Shader.SetGlobalVector(PerCameraBuffer._ScreenParams, new Vector4(num3, num4, 1f + 1f / num3, 1f + 1f / num4));
		Matrix4x4 gPUProjectionMatrix = GL.GetGPUProjectionMatrix(camera.projectionMatrix, renderIntoTexture: false);
		Matrix4x4 worldToCameraMatrix = camera.worldToCameraMatrix;
		Matrix4x4 value = Matrix4x4.Inverse(gPUProjectionMatrix * worldToCameraMatrix);
		Shader.SetGlobalMatrix(PerCameraBuffer._InvCameraViewProj, value);
	}

	public static bool IsGameCamera(Camera camera)
	{
		if (camera == null)
		{
			throw new ArgumentNullException("camera");
		}
		if (camera.cameraType != CameraType.Game)
		{
			return camera.cameraType == CameraType.VR;
		}
		return true;
	}

	public static bool IsStereoEnabled(Camera camera)
	{
		if (camera == null)
		{
			throw new ArgumentNullException("camera");
		}
		bool flag = IsGameCamera(camera);
		bool flag2 = true;
		return ((XRGraphics.enabled & flag) && camera.stereoTargetEye == StereoTargetEyeMask.Both) & flag2;
	}

	private static bool IsMultiPassStereoEnabled(Camera camera)
	{
		if (camera == null)
		{
			throw new ArgumentNullException("camera");
		}
		return false;
	}

	private int CamDepComparer(Camera lhs, Camera rhs)
	{
		int num = (int)lhs.depth;
		int num2 = (int)rhs.depth;
		if (num < num2)
		{
			return -1;
		}
		if (num > num2)
		{
			return 1;
		}
		return 0;
	}

	private void SortCameras(Camera[] cameras)
	{
		if (cameras.Length > 1)
		{
			Array.Sort(cameras, CamDepComparer);
		}
	}

	private static RenderTextureDescriptor CreateRenderTextureDescriptor(Camera camera, float renderScale, bool isStereoEnabled, bool isHdrEnabled, int msaaSamples, bool needsAlpha, int depthBufferBits, bool isSceneViewCamera)
	{
		RenderTextureFormat renderTextureFormat = RenderTextureFormat.Default;
		RenderTextureDescriptor result;
		if (isStereoEnabled)
		{
			result = XRGraphics.eyeTextureDesc;
			renderTextureFormat = result.colorFormat;
		}
		else if (camera.targetTexture == null)
		{
			result = new RenderTextureDescriptor(camera.pixelWidth, camera.pixelHeight);
			result.width = (int)((float)result.width * renderScale);
			result.height = (int)((float)result.height * renderScale);
		}
		else
		{
			result = camera.targetTexture.descriptor;
		}
		if (camera.targetTexture != null)
		{
			if (!isSceneViewCamera)
			{
				result.colorFormat = camera.targetTexture.descriptor.colorFormat;
			}
			else
			{
				result.colorFormat = RenderTextureFormat.DefaultHDR;
			}
			if (camera.targetTexture.descriptor.depthBufferBits > 0)
			{
				result.depthBufferBits = camera.targetTexture.descriptor.depthBufferBits;
			}
			else
			{
				result.depthBufferBits = 16;
			}
			result.msaaSamples = camera.targetTexture.descriptor.msaaSamples;
			result.sRGB = camera.targetTexture.descriptor.sRGB;
		}
		else
		{
			RenderTextureFormat renderTextureFormat2 = ((!needsAlpha && RenderingUtils.SupportsRenderTextureFormat(RenderTextureFormat.ARGBHalf)) ? RenderTextureFormat.ARGBHalf : RenderTextureFormat.DefaultHDR);
			result.colorFormat = (isHdrEnabled ? renderTextureFormat2 : renderTextureFormat);
			result.depthBufferBits = depthBufferBits;
			result.msaaSamples = msaaSamples;
			result.sRGB = QualitySettings.activeColorSpace == ColorSpace.Linear;
		}
		result.enableRandomWrite = false;
		result.bindMS = false;
		result.useDynamicScale = camera.allowDynamicResolution;
		return result;
	}
}
