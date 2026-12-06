using System.Collections.Generic;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.Scripting.APIUpdating;

namespace UnityEngine.Experimental.Rendering.Universal;

[MovedFrom("UnityEngine.Experimental.Rendering.LWRP")]
public class RenderObjectsPass : ScriptableRenderPass
{
	private RenderQueueType renderQueueType;

	private FilteringSettings m_FilteringSettings;

	private RenderObjects.CustomCameraSettings m_CameraSettings;

	private string m_ProfilerTag;

	private ProfilingSampler m_ProfilingSampler;

	private string m_CullCameraName;

	private List<ShaderTagId> m_ShaderTagIdList = new List<ShaderTagId>();

	private RenderStateBlock m_RenderStateBlock;

	private RenderTargetIdentifier[] m_lColorAttachments;

	private RenderTargetIdentifier m_lDepthAttachment;

	public Material overrideMaterial { get; set; }

	public int overrideMaterialPassIndex { get; set; }

	public void SetDetphState(bool writeEnabled, CompareFunction function = CompareFunction.Less)
	{
		m_RenderStateBlock.mask |= RenderStateMask.Depth;
		m_RenderStateBlock.depthState = new DepthState(writeEnabled, function);
	}

	public void SetStencilState(int reference, CompareFunction compareFunction, StencilOp passOp, StencilOp failOp, StencilOp zFailOp)
	{
		StencilState defaultValue = StencilState.defaultValue;
		defaultValue.enabled = true;
		defaultValue.SetCompareFunction(compareFunction);
		defaultValue.SetPassOperation(passOp);
		defaultValue.SetFailOperation(failOp);
		defaultValue.SetZFailOperation(zFailOp);
		m_RenderStateBlock.mask |= RenderStateMask.Stencil;
		m_RenderStateBlock.stencilReference = reference;
		m_RenderStateBlock.stencilState = defaultValue;
	}

	public RenderObjectsPass(string profilerTag, RenderPassEvent renderPassEvent, string[] shaderTags, RenderQueueType renderQueueType, int layerMask, RenderObjects.CustomCameraSettings cameraSettings, string cullCameraName)
	{
		m_ProfilerTag = profilerTag;
		m_ProfilingSampler = new ProfilingSampler(profilerTag);
		base.renderPassEvent = renderPassEvent;
		this.renderQueueType = renderQueueType;
		overrideMaterial = null;
		overrideMaterialPassIndex = 0;
		RenderQueueRange value = RenderQueueRange.opaque;
		switch (renderQueueType)
		{
		case RenderQueueType.Transparent:
			value = RenderQueueRange.transparent;
			break;
		case RenderQueueType.All:
			value = RenderQueueRange.all;
			break;
		}
		m_FilteringSettings = new FilteringSettings(value, layerMask);
		m_FilteringSettings.renderingLayerMask = (uint)(~(1 << ScriptableRenderPass.AdditionallightShadowRenderLayer));
		if (shaderTags != null && shaderTags.Length != 0)
		{
			foreach (string name in shaderTags)
			{
				m_ShaderTagIdList.Add(new ShaderTagId(name));
			}
		}
		else
		{
			m_ShaderTagIdList.Add(new ShaderTagId("UniversalForward"));
			m_ShaderTagIdList.Add(new ShaderTagId("LightweightForward"));
			m_ShaderTagIdList.Add(new ShaderTagId("SRPDefaultUnlit"));
		}
		m_RenderStateBlock = new RenderStateBlock(RenderStateMask.Nothing);
		m_CameraSettings = cameraSettings;
		m_CullCameraName = cullCameraName;
		m_lColorAttachments = new RenderTargetIdentifier[3]
		{
			BuiltinRenderTextureType.CameraTarget,
			0,
			0
		};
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
		bool flag = forwardRenderer.ResQuality != ResolutionQuality.Full && renderPassEvent == RenderPassEvent.AfterRenderingTransparents;
		if (forwardRenderer != null && forwardRenderer.activeCameraColorAttachmentExt.Identifier() != BuiltinRenderTextureType.CameraTarget)
		{
			m_lColorAttachments[0] = forwardRenderer.activeCameraColorAttachment.Identifier();
			m_lColorAttachments[1] = forwardRenderer.activeCameraColorAttachmentExt.Identifier();
			if (SupportMotionVector)
			{
				m_lColorAttachments[2] = forwardRenderer.activeCameraMotionVectorAttchment.Identifier();
			}
			m_lDepthAttachment = forwardRenderer.activeCameraDepthAttachment.Identifier();
			if (!flag)
			{
				ConfigureTarget(m_lColorAttachments, m_lDepthAttachment);
			}
		}
		if ((forwardRenderer != null) & flag)
		{
			ConfigureTarget(forwardRenderer.VarResColorAttachment.id, forwardRenderer.VarResDepthAttachment.id);
		}
	}

	public override void FrameCleanup(CommandBuffer cmd)
	{
		overrideCameraTarget = false;
		m_ColorAttachments[0] = BuiltinRenderTextureType.CameraTarget;
		m_ColorAttachments[1] = 0;
		if (SupportMotionVector)
		{
			m_ColorAttachments[2] = 0;
		}
		m_DepthAttachment = BuiltinRenderTextureType.CameraTarget;
	}

	private void ConfigureMobile(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
	{
		ForwardRenderer forwardRenderer = renderer as ForwardRenderer;
		_ = forwardRenderer.MSAASamples;
		DepthPassPipeline depthPassPipeline = forwardRenderer.DepthPassPipeline;
		depthStoreAction = RenderBufferStoreAction.Store;
		colorStoreAction = RenderBufferStoreAction.Store;
		if (forwardRenderer.MSAASamples > 1)
		{
			depthStoreAction = RenderBufferStoreAction.DontCare;
			if (depthPassPipeline == DepthPassPipeline.PostPass)
			{
				if (renderQueueType == RenderQueueType.Transparent)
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
				if (renderQueueType == RenderQueueType.Transparent)
				{
					ConfigureTarget(ScriptableRenderer.GetActiveColorAttachments(), ScriptableRenderer.GetActiveDepthAttachment());
				}
				break;
			}
		}
		if (renderQueueType == RenderQueueType.Opaque)
		{
			m_lColorAttachments[0] = forwardRenderer.activeCameraColorAttachment.Identifier();
			m_lColorAttachments[1] = ((forwardRenderer.activeCameraColorAttachmentExt.Identifier() != BuiltinRenderTextureType.CameraTarget) ? forwardRenderer.activeCameraColorAttachmentExt.Identifier() : ((RenderTargetIdentifier)0));
			m_lDepthAttachment = forwardRenderer.activeCameraDepthAttachment.Identifier();
			ConfigureTarget(m_lColorAttachments, m_lDepthAttachment);
		}
	}

	public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
	{
		CommandBuffer commandBuffer = CommandBufferPool.Get(m_ProfilerTag);
		ref CameraData cameraData = ref renderingData.cameraData;
		if (cameraData.closeAdditionalLightShadowForCharacter && cameraData.validAdditionalLightShadow)
		{
			commandBuffer.DisableShaderKeyword(ShaderKeywordStrings.AdditionalLightShadows);
		}
		CullingResults cullResults = renderingData.cullResults;
		SortingCriteria sortingCriteria = ((renderQueueType == RenderQueueType.Transparent) ? SortingCriteria.CommonTransparent : renderingData.cameraData.defaultOpaqueSortFlags);
		DrawingSettings drawingSettings = CreateDrawingSettings(m_ShaderTagIdList, ref renderingData, sortingCriteria);
		drawingSettings.overrideMaterial = overrideMaterial;
		drawingSettings.overrideMaterialPassIndex = overrideMaterialPassIndex;
		Camera camera = cameraData.camera;
		Rect pixelRect = renderingData.cameraData.pixelRect;
		float aspect = pixelRect.width / pixelRect.height;
		using (new ProfilingScope(commandBuffer, m_ProfilingSampler))
		{
			context.ExecuteCommandBuffer(commandBuffer);
			commandBuffer.Clear();
			if (m_CameraSettings.overrideCamera)
			{
				Matrix4x4 proj = Matrix4x4.Perspective(m_CameraSettings.cameraFieldOfView, aspect, camera.nearClipPlane, camera.farClipPlane);
				Matrix4x4 worldToCameraMatrix = camera.worldToCameraMatrix;
				Vector4 column = worldToCameraMatrix.GetColumn(3);
				worldToCameraMatrix.SetColumn(3, column + m_CameraSettings.offset);
				commandBuffer.SetViewProjectionMatrices(worldToCameraMatrix, proj);
				context.ExecuteCommandBuffer(commandBuffer);
			}
			if (SupportMotionVector)
			{
				if (renderQueueType == RenderQueueType.Opaque)
				{
					drawingSettings.perObjectData |= PerObjectData.MotionVectors;
					Shader.EnableKeyword(ShaderKeywordStrings.MotionVector);
				}
				else
				{
					Shader.DisableKeyword(ShaderKeywordStrings.MotionVector);
				}
			}
			context.DrawRenderers(cullResults, ref drawingSettings, ref m_FilteringSettings, ref m_RenderStateBlock);
			if (m_CameraSettings.overrideCamera && m_CameraSettings.restoreCamera)
			{
				commandBuffer.Clear();
				commandBuffer.SetViewProjectionMatrices(cameraData.viewMatrix, cameraData.projectionMatrix);
			}
		}
		if (cameraData.closeAdditionalLightShadowForCharacter && cameraData.validAdditionalLightShadow)
		{
			commandBuffer.EnableShaderKeyword(ShaderKeywordStrings.AdditionalLightShadows);
		}
		BeforeExecuteCommandBuffer(commandBuffer);
		context.ExecuteCommandBuffer(commandBuffer);
		CommandBufferPool.Release(commandBuffer);
	}

	public virtual void BeforeExecuteCommandBuffer(CommandBuffer cmd)
	{
	}
}
