using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.Rendering.Universal.Internal;

public class TransparentPostVFXRendererFeature : ScriptableRendererFeature
{
	private class DrawVFXObjectsPass : ScriptableRenderPass
	{
		private FilteringSettings m_FilteringSettings;

		private RenderStateBlock m_RenderStateBlock;

		private List<ShaderTagId> m_ShaderTagIdList = new List<ShaderTagId>();

		private string m_ProfilerTag;

		private ProfilingSampler m_ProfilingSampler;

		private bool m_IsOpaque;

		private RenderTargetIdentifier[] m_lColorAttachments;

		private RenderTargetIdentifier m_lDepthAttachment;

		private Material m_Mat;

		private Material m_CopyDepthMat;

		private ResolutionQuality m_ResQuality;

		public DrawVFXObjectsPass(string profilerTag, List<string> shaderTags, bool opaque, RenderPassEvent evt, RenderQueueRange renderQueueRange, LayerMask layerMask, StencilState stencilState, int stencilReference)
		{
			m_ProfilerTag = profilerTag;
			m_ProfilingSampler = new ProfilingSampler(profilerTag);
			foreach (string shaderTag in shaderTags)
			{
				m_ShaderTagIdList.Add(new ShaderTagId(shaderTag));
			}
			renderPassEvent = evt;
			m_FilteringSettings = new FilteringSettings(renderQueueRange, layerMask);
			m_RenderStateBlock = new RenderStateBlock(RenderStateMask.Nothing);
			m_IsOpaque = opaque;
			if (stencilState.enabled)
			{
				m_RenderStateBlock.stencilReference = stencilReference;
				m_RenderStateBlock.mask = RenderStateMask.Stencil;
				m_RenderStateBlock.stencilState = stencilState;
			}
			m_lColorAttachments = new RenderTargetIdentifier[8]
			{
				BuiltinRenderTextureType.CameraTarget,
				0,
				0,
				0,
				0,
				0,
				0,
				0
			};
		}

		private void ConfigureMobile(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
		{
			ForwardRenderer forwardRenderer = renderer as ForwardRenderer;
			_ = forwardRenderer.MSAASamples;
			DepthPassPipeline depthPassPipeline = forwardRenderer.DepthPassPipeline;
			depthStoreAction = RenderBufferStoreAction.Store;
			colorStoreAction = RenderBufferStoreAction.Store;
			bool flag = m_IsOpaque;
			if (forwardRenderer.MSAASamples > 1)
			{
				depthStoreAction = RenderBufferStoreAction.DontCare;
				if (depthPassPipeline == DepthPassPipeline.PostPass)
				{
					if (!m_IsOpaque)
					{
						ConfigureTarget(ScriptableRenderer.GetActiveColorAttachments(), ScriptableRenderer.GetActiveDepthAttachment());
					}
					else if (!forwardRenderer.MultiRenderTarget)
					{
						depthStoreAction = RenderBufferStoreAction.Store;
					}
				}
			}
			else
			{
				switch (depthPassPipeline)
				{
				case DepthPassPipeline.RegularPass:
					depthStoreAction = RenderBufferStoreAction.DontCare;
					break;
				case DepthPassPipeline.PostPass:
					if (!m_IsOpaque)
					{
						if (!forwardRenderer.NeedStencilInTransparentPass)
						{
							ConfigureTarget(ScriptableRenderer.GetActiveColorAttachments(), ScriptableRenderer.GetActiveDepthAttachment());
						}
						else
						{
							flag = true;
						}
					}
					break;
				}
			}
			if (flag)
			{
				m_lColorAttachments[0] = forwardRenderer.activeCameraColorAttachment.Identifier();
				m_lColorAttachments[1] = ((forwardRenderer.activeCameraColorAttachmentExt.Identifier() != BuiltinRenderTextureType.CameraTarget) ? forwardRenderer.activeCameraColorAttachmentExt.Identifier() : ((RenderTargetIdentifier)0));
				m_lDepthAttachment = forwardRenderer.activeCameraDepthAttachment.Identifier();
				ConfigureTarget(m_lColorAttachments, m_lDepthAttachment);
			}
		}

		public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
		{
			ForwardRenderer forwardRenderer = renderer as ForwardRenderer;
			if (forwardRenderer.RenderType != CameraRenderType.Base)
			{
				return;
			}
			if (forwardRenderer.MobilePlatform)
			{
				ConfigureMobile(cmd, cameraTextureDescriptor);
				return;
			}
			bool flag = m_ResQuality != ResolutionQuality.Full;
			if (forwardRenderer != null)
			{
				m_lDepthAttachment = forwardRenderer.activeCameraDepthAttachment.Identifier();
				m_lColorAttachments[0] = forwardRenderer.activeCameraColorAttachment.Identifier();
			}
			if (forwardRenderer != null && forwardRenderer.activeCameraColorAttachmentExt.Identifier() != BuiltinRenderTextureType.CameraTarget)
			{
				m_lColorAttachments[1] = forwardRenderer.activeCameraColorAttachmentExt.Identifier();
				if (SupportMotionVector)
				{
					m_lColorAttachments[2] = forwardRenderer.activeCameraMotionVectorAttchment.Identifier();
				}
			}
			if (!flag || m_IsOpaque)
			{
				ConfigureTarget(m_lColorAttachments, m_lDepthAttachment);
			}
		}

		public void SetResolutionParams(Material mat, Material copyDepthMat, ResolutionQuality resQuality)
		{
			m_Mat = mat;
			m_CopyDepthMat = copyDepthMat;
			m_ResQuality = resQuality;
		}

		public override void FrameCleanup(CommandBuffer cmd)
		{
			overrideCameraTarget = false;
			m_lColorAttachments[0] = BuiltinRenderTextureType.CameraTarget;
			for (int i = 1; i < m_lColorAttachments.Length; i++)
			{
				m_lColorAttachments[i] = 0;
			}
			m_lDepthAttachment = BuiltinRenderTextureType.CameraTarget;
			m_ColorAttachments[0] = BuiltinRenderTextureType.CameraTarget;
			m_ColorAttachments[1] = 0;
			m_DepthAttachment = BuiltinRenderTextureType.CameraTarget;
			ConfigureClear(ClearFlag.None, Color.black);
		}

		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			CommandBuffer commandBuffer = CommandBufferPool.Get(m_ProfilerTag);
			using (new ProfilingScope(commandBuffer, m_ProfilingSampler))
			{
				context.ExecuteCommandBuffer(commandBuffer);
				commandBuffer.Clear();
				SortingCriteria sortingCriteria = (m_IsOpaque ? renderingData.cameraData.defaultOpaqueSortFlags : SortingCriteria.CommonTransparent);
				DrawingSettings drawingSettings = CreateDrawingSettings(m_ShaderTagIdList, ref renderingData, sortingCriteria);
				if (SupportMotionVector && m_IsOpaque)
				{
					drawingSettings.perObjectData |= PerObjectData.MotionVectors;
					drawingSettings.enableDynamicBatching = renderingData.supportsDynamicBatching;
					drawingSettings.enableInstancing = true;
				}
				context.DrawRenderers(renderingData.cullResults, ref drawingSettings, ref m_FilteringSettings, ref m_RenderStateBlock);
			}
			context.ExecuteCommandBuffer(commandBuffer);
			CommandBufferPool.Release(commandBuffer);
		}
	}

	[Serializable]
	public class Settings
	{
		[HideInInspector]
		public bool m_GrabScreen = true;

		[HideInInspector]
		public string m_GrabScreenDestinationTexture = "_VFXGrabScreenTexture";

		[NonSerialized]
		public RenderPassEvent GrabScreenPassEvent = (RenderPassEvent)525;

		[HideInInspector]
		public Downsampling downsamplingMethod;

		public List<string> m_ShaderTagList = new List<string> { "TransparentPostVFX" };
	}

	public class FxRadialBlurCounter : RendererCounter
	{
		public void DebugGUI()
		{
		}

		public FxRadialBlurCounter()
		{
			//IL_0003: Invalid comparison between Unknown and Obj
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((object)/*Error near IL_0005: Stack underflow*/ == null)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		}
	}

	private static FxRadialBlurCounter radialBlurRendererCounter;

	public Settings m_Settings;

	private CopyColorPass m_GrabScreenPass;

	private RenderTargetHandle m_ColorTexture;

	private DrawVFXObjectsPass m_RenderTransparentPostVFXPass;

	private const string samplingShader = "Hidden/Universal Render Pipeline/Sampling";

	private Material m_SamplingMaterial;

	private LayerMask m_TransparentLayerMask = -1;

	private int m_StencilReference;

	public static FxRadialBlurCounter RadialBlurRendererCounter
	{
		get
		{
			if (radialBlurRendererCounter == null)
			{
				radialBlurRendererCounter = new FxRadialBlurCounter();
			}
			return radialBlurRendererCounter;
		}
	}

	public override void Create()
	{
		RenderQueueRange renderQueueRange = new RenderQueueRange(3000, 5000);
		StencilStateData stencilStateData = new StencilStateData();
		StencilState defaultValue = StencilState.defaultValue;
		defaultValue.enabled = stencilStateData.overrideStencilState;
		defaultValue.SetCompareFunction(stencilStateData.stencilCompareFunction);
		defaultValue.SetPassOperation(stencilStateData.passOperation);
		defaultValue.SetFailOperation(stencilStateData.failOperation);
		defaultValue.SetZFailOperation(stencilStateData.zFailOperation);
		m_SamplingMaterial = null;
		m_GrabScreenPass = null;
		m_RenderTransparentPostVFXPass = new DrawVFXObjectsPass("Render Transparent Post VFX Pass", m_Settings.m_ShaderTagList, opaque: false, m_Settings.GrabScreenPassEvent + 1, renderQueueRange, m_TransparentLayerMask, defaultValue, m_StencilReference);
		m_ColorTexture.Init(m_Settings.m_GrabScreenDestinationTexture);
	}

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
		if (!RadialBlurRendererCounter.Enable)
		{
			return;
		}
		if (m_Settings.m_GrabScreen && renderer is ForwardRenderer forwardRenderer)
		{
			if (m_GrabScreenPass == null)
			{
				m_SamplingMaterial = CoreUtils.CreateEngineMaterial(forwardRenderer.m_ForwardRendererData?.shaders.samplingPS);
				if (m_SamplingMaterial == null)
				{
					return;
				}
				m_GrabScreenPass = new CopyColorPass(m_Settings.GrabScreenPassEvent, m_SamplingMaterial);
			}
			m_GrabScreenPass.Setup(forwardRenderer.activeCameraColorAttachment, m_ColorTexture, m_Settings.downsamplingMethod);
			renderer.EnqueuePass(m_GrabScreenPass);
		}
		renderer.EnqueuePass(m_RenderTransparentPostVFXPass);
	}
}
