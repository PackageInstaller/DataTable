using System;
using System.Collections.Generic;
using System.Diagnostics;
using Unity.Collections;
using UnityEngine.Scripting.APIUpdating;

namespace UnityEngine.Rendering.Universal;

[MovedFrom("UnityEngine.Rendering.LWRP")]
public abstract class ScriptableRenderer : IDisposable
{
	public class RenderingFeatures
	{
		public bool cameraStacking { get; set; }

		public RenderingFeatures()
		{
			//IL_0003: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0005: Stack underflow*/ < 7)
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

	public class ShaderTimeExt
	{
		public static float timeScale = 1f;

		public static float pausedTime = 0f;

		public static bool isPaused = false;

		public ShaderTimeExt()
		{
			//IL_0003: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0005: Stack underflow*/ < 7)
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

	protected static class RenderPassBlock
	{
		public static readonly int BeforeRendering = 0;

		public static readonly int MainRenderingOpaque = 1;

		public static readonly int MainRenderingTransparent = 2;

		public static readonly int AfterRendering = MainRenderingTransparent + 1;
	}

	private const int k_RenderPassBlockCount = 4;

	protected List<ScriptableRenderPass> m_ActiveRenderPassQueue = new List<ScriptableRenderPass>(32);

	private List<ScriptableRendererFeature> m_RendererFeatures = new List<ScriptableRendererFeature>(10);

	private RenderTargetIdentifier m_CameraColorTarget;

	private RenderTargetIdentifier m_CameraDepthTarget;

	protected bool m_FirstTimeCameraColorTargetIsBound = true;

	protected bool m_FirstTimeCameraDepthTargetIsBound = true;

	private bool m_FirstTimeOverlayCameraDepthTargetIsBound = true;

	private bool m_XRRenderTargetNeedsClear;

	protected bool m_MultiRenderTarget;

	protected bool m_MultiRenderSubpass;

	protected bool m_MobilePlatform;

	private const string k_SetCameraRenderStateTag = "Clear Render State";

	private const string k_SetRenderTarget = "Set RenderTarget";

	private const string k_ReleaseResourcesTag = "Release Resources";

	protected string m_RendererName;

	protected int m_MSAASamples;

	protected DepthResolveMode m_DepthResolveMode;

	protected DepthPassPipeline m_DepthPassPipeline;

	protected RenderTextureFormat m_MRTFormat;

	protected bool m_RequiresDepthPrepass;

	private static RenderTargetIdentifier[] m_ActiveColorAttachments = new RenderTargetIdentifier[8] { 0, 0, 0, 0, 0, 0, 0, 0 };

	private static RenderTargetIdentifier m_ActiveDepthAttachment;

	private ProfilingSampler m_ProfilingSampler;

	private static RenderTargetBinding[] m_ActiveRenderTargetBindings = new RenderTargetBinding[3]
	{
		new RenderTargetBinding
		{
			colorLoadActions = new RenderBufferLoadAction[1] { RenderBufferLoadAction.Clear },
			colorStoreActions = new RenderBufferStoreAction[1]
		},
		new RenderTargetBinding
		{
			colorLoadActions = new RenderBufferLoadAction[2]
			{
				RenderBufferLoadAction.Clear,
				RenderBufferLoadAction.Clear
			},
			colorStoreActions = new RenderBufferStoreAction[2]
		},
		new RenderTargetBinding
		{
			colorLoadActions = new RenderBufferLoadAction[3]
			{
				RenderBufferLoadAction.Clear,
				RenderBufferLoadAction.Clear,
				RenderBufferLoadAction.Clear
			},
			colorStoreActions = new RenderBufferStoreAction[3]
		}
	};

	private static bool m_InsideStereoRenderBlock;

	private static RenderTargetIdentifier[][] m_TrimmedColorAttachmentCopies = new RenderTargetIdentifier[9][]
	{
		new RenderTargetIdentifier[0],
		new RenderTargetIdentifier[1] { 0 },
		new RenderTargetIdentifier[2] { 0, 0 },
		new RenderTargetIdentifier[3] { 0, 0, 0 },
		new RenderTargetIdentifier[4] { 0, 0, 0, 0 },
		new RenderTargetIdentifier[5] { 0, 0, 0, 0, 0 },
		new RenderTargetIdentifier[6] { 0, 0, 0, 0, 0, 0 },
		new RenderTargetIdentifier[7] { 0, 0, 0, 0, 0, 0, 0 },
		new RenderTargetIdentifier[8] { 0, 0, 0, 0, 0, 0, 0, 0 }
	};

	public RenderTargetIdentifier cameraColorTarget => m_CameraColorTarget;

	public RenderTargetIdentifier cameraDepthTarget => m_CameraDepthTarget;

	public List<ScriptableRendererFeature> rendererFeatures => m_RendererFeatures;

	protected List<ScriptableRenderPass> activeRenderPassQueue => m_ActiveRenderPassQueue;

	public bool MultiRenderTarget
	{
		get
		{
			return m_MultiRenderTarget;
		}
		set
		{
			m_MultiRenderTarget = value;
		}
	}

	public bool MultiRenderSubpass
	{
		get
		{
			return m_MultiRenderSubpass;
		}
		set
		{
			m_MultiRenderSubpass = value;
		}
	}

	public string RendererName
	{
		get
		{
			return m_RendererName;
		}
		set
		{
			m_RendererName = value;
		}
	}

	public DepthResolveMode depethResolveMode
	{
		get
		{
			return m_DepthResolveMode;
		}
		set
		{
			m_DepthResolveMode = value;
		}
	}

	public bool MobilePlatform => m_MobilePlatform;

	public int MSAASamples => m_MSAASamples;

	public DepthPassPipeline DepthPassPipeline => m_DepthPassPipeline;

	public RenderTextureFormat MRTFORMAT
	{
		get
		{
			return m_MRTFormat;
		}
		set
		{
			m_MRTFormat = value;
		}
	}

	public RenderingFeatures supportedRenderingFeatures { get; set; } = new RenderingFeatures();

	private void SetShaderTimeValues(float time, float deltaTime, float smoothDeltaTime, CommandBuffer cmd = null)
	{
		if (ShaderTimeExt.isPaused)
		{
			time = ShaderTimeExt.pausedTime;
			deltaTime = 0f;
			smoothDeltaTime = 0f;
		}
		time *= ShaderTimeExt.timeScale;
		float f = time / 8f;
		float f2 = time / 4f;
		float f3 = time / 2f;
		Vector4 value = time * new Vector4(0.05f, 1f, 2f, 3f);
		Vector4 value2 = new Vector4(Mathf.Sin(f), Mathf.Sin(f2), Mathf.Sin(f3), Mathf.Sin(time));
		Vector4 value3 = new Vector4(Mathf.Cos(f), Mathf.Cos(f2), Mathf.Cos(f3), Mathf.Cos(time));
		Vector4 value4 = new Vector4(deltaTime, 1f / deltaTime, smoothDeltaTime, 1f / smoothDeltaTime);
		Vector4 value5 = new Vector4(time, Mathf.Sin(time), Mathf.Cos(time), 0f);
		if (cmd == null)
		{
			Shader.SetGlobalVector(UniversalRenderPipeline.PerFrameBuffer._Time, value);
			Shader.SetGlobalVector(UniversalRenderPipeline.PerFrameBuffer._SinTime, value2);
			Shader.SetGlobalVector(UniversalRenderPipeline.PerFrameBuffer._CosTime, value3);
			Shader.SetGlobalVector(UniversalRenderPipeline.PerFrameBuffer.unity_DeltaTime, value4);
			Shader.SetGlobalVector(UniversalRenderPipeline.PerFrameBuffer._TimeParameters, value5);
		}
		else
		{
			cmd.SetGlobalVector(UniversalRenderPipeline.PerFrameBuffer._Time, value);
			cmd.SetGlobalVector(UniversalRenderPipeline.PerFrameBuffer._SinTime, value2);
			cmd.SetGlobalVector(UniversalRenderPipeline.PerFrameBuffer._CosTime, value3);
			cmd.SetGlobalVector(UniversalRenderPipeline.PerFrameBuffer.unity_DeltaTime, value4);
			cmd.SetGlobalVector(UniversalRenderPipeline.PerFrameBuffer._TimeParameters, value5);
		}
	}

	internal static void ConfigureActiveTarget(RenderTargetIdentifier colorAttachment, RenderTargetIdentifier depthAttachment)
	{
		m_ActiveColorAttachments[0] = colorAttachment;
		for (int i = 1; i < m_ActiveColorAttachments.Length; i++)
		{
			m_ActiveColorAttachments[i] = 0;
		}
		m_ActiveDepthAttachment = depthAttachment;
	}

	public static RenderTargetIdentifier[] GetActiveColorAttachments()
	{
		return m_ActiveColorAttachments;
	}

	public static RenderTargetIdentifier GetActiveDepthAttachment()
	{
		return m_ActiveDepthAttachment;
	}

	public ScriptableRenderer(ScriptableRendererData data)
	{
		foreach (ScriptableRendererFeature rendererFeature in data.rendererFeatures)
		{
			if (!(rendererFeature == null))
			{
				rendererFeature.Create();
				m_RendererFeatures.Add(rendererFeature);
			}
		}
		m_RendererName = data.name;
		Clear(CameraRenderType.Base);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
	}

	public void ConfigureCameraTarget(RenderTargetIdentifier colorTarget, RenderTargetIdentifier depthTarget)
	{
		m_CameraColorTarget = colorTarget;
		m_CameraDepthTarget = depthTarget;
	}

	public abstract void Setup(ScriptableRenderContext context, ref RenderingData renderingData);

	public virtual void SetupLights(ScriptableRenderContext context, ref RenderingData renderingData)
	{
	}

	public virtual void SetupCullingParameters(ref ScriptableCullingParameters cullingParameters, ref CameraData cameraData)
	{
	}

	public virtual void FinishRendering(CommandBuffer cmd)
	{
	}

	public void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
	{
		ref CameraData cameraData = ref renderingData.cameraData;
		Camera camera = cameraData.camera;
		CommandBuffer commandBuffer = CommandBufferPool.Get("Clear Render State");
		SetCameraRenderState(commandBuffer, cameraData);
		context.ExecuteCommandBuffer(commandBuffer);
		commandBuffer.Clear();
		SortStable(m_ActiveRenderPassQueue);
		float time = Time.time;
		float deltaTime = Time.deltaTime;
		float smoothDeltaTime = Time.smoothDeltaTime;
		SetShaderTimeValues(time, deltaTime, smoothDeltaTime);
		NativeArray<RenderPassEvent> blockEventLimits = new NativeArray<RenderPassEvent>(4, Allocator.Temp);
		blockEventLimits.set_Item(RenderPassBlock.BeforeRendering, RenderPassEvent.BeforeRenderingPrepasses);
		blockEventLimits.set_Item(RenderPassBlock.MainRenderingOpaque, RenderPassEvent.AfterRenderingOpaques);
		blockEventLimits.set_Item(RenderPassBlock.MainRenderingTransparent, RenderPassEvent.AfterRenderingTransparents);
		blockEventLimits.set_Item(RenderPassBlock.AfterRendering, (RenderPassEvent)int.MaxValue);
		NativeArray<int> blockRanges = new NativeArray<int>(blockEventLimits.Length + 1, Allocator.Temp);
		FillBlockRanges(blockEventLimits, blockRanges);
		blockEventLimits.Dispose();
		SetupLights(context, ref renderingData);
		ExecuteBlock(RenderPassBlock.BeforeRendering, blockRanges, context, ref renderingData);
		for (int i = 0; i < renderingData.cameraData.numberOfXRPasses; i++)
		{
			bool isStereoEnabled = renderingData.cameraData.isStereoEnabled;
			context.SetupCameraProperties(camera, isStereoEnabled, i);
			if (cameraData.renderType == CameraRenderType.Overlay)
			{
				commandBuffer.SetViewProjectionMatrices(cameraData.viewMatrix, cameraData.projectionMatrix);
			}
			SetShaderTimeValues(time, deltaTime, smoothDeltaTime, commandBuffer);
			context.ExecuteCommandBuffer(commandBuffer);
			commandBuffer.Clear();
			if (isStereoEnabled)
			{
				BeginXRRendering(context, camera, i);
			}
			ExecuteBlock(RenderPassBlock.MainRenderingOpaque, blockRanges, context, ref renderingData, i);
			ExecuteBlock(RenderPassBlock.MainRenderingTransparent, blockRanges, context, ref renderingData, i);
			ExecuteBlock(RenderPassBlock.AfterRendering, blockRanges, context, ref renderingData, i);
			if (isStereoEnabled)
			{
				EndXRRendering(context, in renderingData, i);
			}
		}
		InternalFinishRendering(context, renderingData.lastCamera);
		blockRanges.Dispose();
		CommandBufferPool.Release(commandBuffer);
	}

	public void EnqueuePass(ScriptableRenderPass pass)
	{
		m_ActiveRenderPassQueue.Add(pass);
	}

	public void EnableRenderFeatureByGroupId(int groupId, bool active)
	{
		for (int i = 0; i < m_RendererFeatures.Count; i++)
		{
			ScriptableRendererFeature scriptableRendererFeature = m_RendererFeatures.get_Item(i);
			if (scriptableRendererFeature.groupId == groupId)
			{
				scriptableRendererFeature.SetActive(active);
			}
		}
	}

	[Obsolete("Use GetCameraClearFlag(ref CameraData cameraData) instead")]
	protected static ClearFlag GetCameraClearFlag(CameraClearFlags cameraClearFlags)
	{
		if (Application.isMobilePlatform)
		{
			return ClearFlag.All;
		}
		if ((cameraClearFlags == CameraClearFlags.Skybox && RenderSettings.skybox != null) || cameraClearFlags == CameraClearFlags.Nothing)
		{
			return ClearFlag.Depth;
		}
		return ClearFlag.All;
	}

	protected static ClearFlag GetCameraClearFlag(ref CameraData cameraData)
	{
		CameraClearFlags clearFlags = cameraData.camera.clearFlags;
		if (cameraData.renderType == CameraRenderType.Overlay)
		{
			if (!cameraData.clearDepth)
			{
				return ClearFlag.None;
			}
			return ClearFlag.Depth;
		}
		if (cameraData.renderType == CameraRenderType.CustomUILinear || cameraData.renderType == CameraRenderType.CustomUIGamma)
		{
			if (!cameraData.isUIClearColor)
			{
				if (!cameraData.clearDepth)
				{
					return ClearFlag.None;
				}
				return ClearFlag.Depth;
			}
			return ClearFlag.All;
		}
		if (Application.isMobilePlatform)
		{
			return ClearFlag.All;
		}
		if ((clearFlags == CameraClearFlags.Skybox && RenderSettings.skybox != null) || clearFlags == CameraClearFlags.Nothing)
		{
			return ClearFlag.Depth;
		}
		return ClearFlag.All;
	}

	private void SetCameraRenderState(CommandBuffer cmd, CameraData cameraData)
	{
		cmd.DisableShaderKeyword(ShaderKeywordStrings.MainLightShadows);
		cmd.DisableShaderKeyword(ShaderKeywordStrings.MainLightShadowCascades);
		cmd.DisableShaderKeyword(ShaderKeywordStrings.AdditionalLightsVertex);
		cmd.DisableShaderKeyword(ShaderKeywordStrings.AdditionalLightsPixel);
		cmd.DisableShaderKeyword(ShaderKeywordStrings.AdditionalLightShadows);
		cmd.DisableShaderKeyword(ShaderKeywordStrings.SoftShadows);
		cmd.DisableShaderKeyword(ShaderKeywordStrings.MixedLightingSubtractive);
		cmd.DisableShaderKeyword(ShaderKeywordStrings.MixedLightingShadowMask);
		cmd.DisableShaderKeyword(ShaderKeywordStrings.LinearToSRGBConversion);
		if (MultiRenderTarget && !cameraData.isSceneViewCamera)
		{
			cmd.EnableShaderKeyword(ShaderKeywordStrings.MultiRenderTarget);
		}
		else
		{
			cmd.DisableShaderKeyword(ShaderKeywordStrings.MultiRenderTarget);
		}
		if (MultiRenderSubpass)
		{
			cmd.EnableShaderKeyword(ShaderKeywordStrings.MultiRenderSubpass);
		}
		else
		{
			cmd.DisableShaderKeyword(ShaderKeywordStrings.MultiRenderSubpass);
		}
		cmd.SetGlobalFloat(ShaderGlobalString.propID_EnableDistortion, 0f);
		cmd.SetGlobalVector(ShaderGlobalString.propID_OutlineParams, Vector4.zero);
	}

	internal void Clear(CameraRenderType cameraType)
	{
		m_ActiveColorAttachments[0] = BuiltinRenderTextureType.CameraTarget;
		for (int i = 1; i < m_ActiveColorAttachments.Length; i++)
		{
			m_ActiveColorAttachments[i] = 0;
		}
		m_ActiveDepthAttachment = BuiltinRenderTextureType.CameraTarget;
		m_InsideStereoRenderBlock = false;
		m_FirstTimeCameraColorTargetIsBound = cameraType == CameraRenderType.Base;
		m_FirstTimeCameraDepthTargetIsBound = cameraType == CameraRenderType.Base;
		m_FirstTimeOverlayCameraDepthTargetIsBound = true;
		m_ActiveRenderPassQueue.Clear();
		m_CameraColorTarget = BuiltinRenderTextureType.CameraTarget;
		m_CameraDepthTarget = BuiltinRenderTextureType.CameraTarget;
	}

	protected virtual void ExecuteBlock(int blockIndex, NativeArray<int> blockRanges, ScriptableRenderContext context, ref RenderingData renderingData, int eyeIndex = 0, bool submit = false)
	{
		int num = blockRanges.get_Item(blockIndex + 1);
		for (int i = blockRanges.get_Item(blockIndex); i < num; i++)
		{
			ScriptableRenderPass renderPass = m_ActiveRenderPassQueue.get_Item(i);
			ExecuteRenderPass(context, renderPass, ref renderingData, eyeIndex);
		}
		if (submit)
		{
			context.Submit();
		}
	}

	public void ExecuteRenderPass(ScriptableRenderContext context, ScriptableRenderPass renderPass, ref RenderingData renderingData, int eyeIndex)
	{
		ref CameraData cameraData = ref renderingData.cameraData;
		Camera camera = cameraData.camera;
		bool flag = false;
		CommandBuffer commandBuffer = CommandBufferPool.Get("Set RenderTarget");
		renderPass.renderer = this;
		renderPass.Configure(commandBuffer, cameraData.cameraTargetDescriptor);
		renderPass.eyeIndex = eyeIndex;
		ClearFlag cameraClearFlag = GetCameraClearFlag(ref cameraData);
		if (RenderingUtils.IsMRT(renderPass.colorAttachments))
		{
			bool flag2 = false;
			bool flag3 = false;
			Color clearColor = renderPass.clearColor;
			if (RenderingUtils.IndexOf(renderPass.colorAttachments, m_CameraColorTarget) != -1 && m_FirstTimeCameraColorTargetIsBound)
			{
				m_FirstTimeCameraColorTargetIsBound = false;
				flag2 = true;
				if (cameraData.camera.clearFlags == CameraClearFlags.Color)
				{
					clearColor = CoreUtils.ConvertSRGBToActiveColorSpace(camera.backgroundColor);
				}
			}
			if (renderPass.depthAttachment == m_CameraDepthTarget && m_FirstTimeCameraDepthTargetIsBound)
			{
				m_FirstTimeCameraDepthTargetIsBound = false;
				flag3 = (cameraClearFlag & ClearFlag.Depth) != 0;
			}
			ClearFlag clearFlag = ClearFlag.None;
			clearFlag |= (flag3 ? ClearFlag.Depth : (renderPass.clearFlag & ClearFlag.Depth));
			clearFlag |= (flag2 ? ClearFlag.Color : (renderPass.clearFlag & ClearFlag.Color));
			if (!RenderingUtils.SequenceEqual(renderPass.colorAttachments, m_ActiveColorAttachments) || renderPass.depthAttachment != m_ActiveDepthAttachment || clearFlag != ClearFlag.None)
			{
				int num = RenderingUtils.LastValid(renderPass.colorAttachments);
				if (num >= 0)
				{
					int num2 = num + 1;
					RenderTargetIdentifier[] array = m_TrimmedColorAttachmentCopies[num2];
					for (int i = 0; i < num2; i++)
					{
						array[i] = renderPass.colorAttachments[i];
					}
					SetRenderTarget(commandBuffer, array, renderPass.depthAttachment, clearFlag, clearColor, renderPass);
				}
			}
		}
		else
		{
			RenderTargetIdentifier colorAttachment = renderPass.colorAttachment;
			RenderTargetIdentifier depthAttachment = renderPass.depthAttachment;
			if (!renderPass.overrideCameraTarget)
			{
				colorAttachment = m_CameraColorTarget;
				depthAttachment = m_CameraDepthTarget;
			}
			ClearFlag clearFlag2 = ClearFlag.None;
			Color clearColor2;
			if (colorAttachment == m_CameraColorTarget && (m_FirstTimeCameraColorTargetIsBound || (cameraData.isXRMultipass && m_XRRenderTargetNeedsClear)))
			{
				m_FirstTimeCameraColorTargetIsBound = false;
				clearFlag2 |= cameraClearFlag & ClearFlag.Color;
				clearColor2 = CoreUtils.ConvertSRGBToActiveColorSpace(camera.backgroundColor);
				flag = true;
				if (m_FirstTimeCameraDepthTargetIsBound || (cameraData.isXRMultipass && m_XRRenderTargetNeedsClear))
				{
					m_FirstTimeCameraDepthTargetIsBound = false;
					clearFlag2 |= cameraClearFlag & ClearFlag.Depth;
				}
				m_XRRenderTargetNeedsClear = false;
			}
			else
			{
				clearFlag2 |= renderPass.clearFlag & ClearFlag.Color;
				clearColor2 = renderPass.clearColor;
			}
			if (m_CameraDepthTarget != BuiltinRenderTextureType.CameraTarget && (depthAttachment == m_CameraDepthTarget || colorAttachment == m_CameraDepthTarget) && m_FirstTimeCameraDepthTargetIsBound)
			{
				m_FirstTimeCameraDepthTargetIsBound = false;
				clearFlag2 |= cameraClearFlag & ClearFlag.Depth;
			}
			else if ((cameraData.renderType == CameraRenderType.CustomUILinear || cameraData.renderType == CameraRenderType.CustomUIGamma || cameraData.renderType == CameraRenderType.Overlay) && m_FirstTimeOverlayCameraDepthTargetIsBound)
			{
				clearFlag2 |= cameraClearFlag & ClearFlag.Depth;
				clearFlag2 |= cameraClearFlag & ClearFlag.Color;
				m_FirstTimeOverlayCameraDepthTargetIsBound = false;
			}
			else
			{
				clearFlag2 |= renderPass.clearFlag & ClearFlag.Depth;
			}
			if (colorAttachment != m_ActiveColorAttachments[0] || depthAttachment != m_ActiveDepthAttachment || clearFlag2 != ClearFlag.None)
			{
				SetRenderTarget(commandBuffer, colorAttachment, depthAttachment, clearFlag2, clearColor2, renderPass);
			}
		}
		context.ExecuteCommandBuffer(commandBuffer);
		CommandBufferPool.Release(commandBuffer);
		if (flag && cameraData.isStereoEnabled)
		{
			context.StartMultiEye(camera, eyeIndex);
			XRUtils.DrawOcclusionMesh(commandBuffer, camera);
		}
		renderPass.Execute(context, ref renderingData);
	}

	private void BeginXRRendering(ScriptableRenderContext context, Camera camera, int eyeIndex)
	{
		context.StartMultiEye(camera, eyeIndex);
		m_InsideStereoRenderBlock = true;
		m_XRRenderTargetNeedsClear = true;
	}

	private void EndXRRendering(ScriptableRenderContext context, in RenderingData renderingData, int eyeIndex)
	{
		Camera camera = renderingData.cameraData.camera;
		context.StopMultiEye(camera);
		bool isFinalPass = renderingData.lastCamera && eyeIndex == renderingData.cameraData.numberOfXRPasses - 1;
		context.StereoEndRender(camera, eyeIndex, isFinalPass);
		m_InsideStereoRenderBlock = false;
	}

	public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier colorAttachment, RenderTargetIdentifier depthAttachment, ClearFlag clearFlag, Color clearColor, ScriptableRenderPass pass)
	{
		m_ActiveColorAttachments[0] = colorAttachment;
		for (int i = 1; i < m_ActiveColorAttachments.Length; i++)
		{
			m_ActiveColorAttachments[i] = 0;
		}
		m_ActiveDepthAttachment = depthAttachment;
		RenderBufferLoadAction colorLoadAction = (((clearFlag & ClearFlag.Color) != 0) ? RenderBufferLoadAction.DontCare : RenderBufferLoadAction.Load);
		RenderBufferLoadAction depthLoadAction = (((clearFlag & ClearFlag.Depth) != 0) ? RenderBufferLoadAction.DontCare : RenderBufferLoadAction.Load);
		SetRenderTarget(cmd, colorAttachment, colorLoadAction, pass.colorStoreAction, depthAttachment, depthLoadAction, pass.depthStoreAction, clearFlag, clearColor, clearFlag);
	}

	private static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier colorAttachment, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderTargetIdentifier depthAttachment, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, ClearFlag clearFlags, Color clearColor, ClearFlag finalClearFlag)
	{
		if (depthAttachment == BuiltinRenderTextureType.CameraTarget && colorAttachment != BuiltinRenderTextureType.CameraTarget)
		{
			bool flag = (clearFlags & ClearFlag.Depth) != 0;
			CoreUtils.SetRenderTarget(cmd, colorAttachment, flag ? depthLoadAction : colorLoadAction, flag ? depthStoreAction : colorStoreAction, finalClearFlag, clearColor);
		}
		else
		{
			CoreUtils.SetRenderTarget(cmd, colorAttachment, colorLoadAction, colorStoreAction, depthAttachment, depthLoadAction, depthStoreAction, finalClearFlag, clearColor);
		}
	}

	public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier[] colorAttachments, RenderTargetIdentifier depthAttachment, ClearFlag clearFlag, Color clearColor, ScriptableRenderPass pass)
	{
		m_ActiveColorAttachments = colorAttachments;
		m_ActiveDepthAttachment = depthAttachment;
		RenderTargetBinding renderTargetBinding = m_ActiveRenderTargetBindings[colorAttachments.Length - 1];
		RenderBufferLoadAction renderBufferLoadAction = (((clearFlag & ClearFlag.Color) != 0) ? RenderBufferLoadAction.DontCare : RenderBufferLoadAction.Load);
		for (int i = 0; i < m_ActiveColorAttachments.Length; i++)
		{
			renderTargetBinding.colorLoadActions[i] = renderBufferLoadAction;
			renderTargetBinding.colorStoreActions[i] = pass.colorStoreAction;
		}
		renderTargetBinding.colorRenderTargets = m_ActiveColorAttachments;
		RenderBufferLoadAction depthLoadAction = (((clearFlag & ClearFlag.Depth) != 0) ? RenderBufferLoadAction.DontCare : RenderBufferLoadAction.Load);
		renderTargetBinding.depthRenderTarget = m_ActiveDepthAttachment;
		renderTargetBinding.depthLoadAction = depthLoadAction;
		renderTargetBinding.depthStoreAction = pass.depthStoreAction;
		CoreUtils.SetRenderTarget(cmd, renderTargetBinding, clearFlag, clearColor);
	}

	[Conditional("UNITY_EDITOR")]
	private void DrawGizmos(ScriptableRenderContext context, Camera camera, GizmoSubset gizmoSubset)
	{
	}

	private void FillBlockRanges(NativeArray<RenderPassEvent> blockEventLimits, NativeArray<int> blockRanges)
	{
		int index = 0;
		int i = 0;
		blockRanges.set_Item(index++, 0);
		for (int j = 0; j < blockEventLimits.Length - 1; j++)
		{
			for (; i < m_ActiveRenderPassQueue.Count && m_ActiveRenderPassQueue.get_Item(i).renderPassEvent < blockEventLimits.get_Item(j); i++)
			{
			}
			blockRanges.set_Item(index++, i);
		}
		blockRanges.set_Item(index, m_ActiveRenderPassQueue.Count);
	}

	private void InternalFinishRendering(ScriptableRenderContext context, bool isLastCamera)
	{
		CommandBuffer commandBuffer = CommandBufferPool.Get("Release Resources");
		for (int i = 0; i < m_ActiveRenderPassQueue.Count; i++)
		{
			m_ActiveRenderPassQueue.get_Item(i).FrameCleanup(commandBuffer);
		}
		if (isLastCamera)
		{
			for (int j = 0; j < m_ActiveRenderPassQueue.Count; j++)
			{
				m_ActiveRenderPassQueue.get_Item(j).OnFinishCameraStackRendering(commandBuffer);
			}
			FinishRendering(commandBuffer);
		}
		context.ExecuteCommandBuffer(commandBuffer);
		CommandBufferPool.Release(commandBuffer);
	}

	internal static void SortStable(List<ScriptableRenderPass> list)
	{
		for (int i = 1; i < list.Count; i++)
		{
			ScriptableRenderPass scriptableRenderPass = list.get_Item(i);
			int num = i - 1;
			while (num >= 0 && scriptableRenderPass < list.get_Item(num))
			{
				list.set_Item(num + 1, list.get_Item(num));
				num--;
			}
			list.set_Item(num + 1, scriptableRenderPass);
		}
	}
}
