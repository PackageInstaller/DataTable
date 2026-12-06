using Unity.Collections;

namespace UnityEngine.Rendering.Universal;

public class TAASetupPass : ScriptableRenderPass
{
	private string m_ProfilerTag;

	private ProfilingSampler m_ProfilingSampler;

	private bool m_IsOpaque;

	private bool motionVectorInitialized;

	private Matrix4x4 lastViewProjMatrix;

	private static readonly int previousViewProjectionMatrixID = Shader.PropertyToID("_PrevViewProjMatrix");

	private RenderTargetIdentifier[] m_lColorAttachments;

	private RenderTargetIdentifier m_lDepthAttachment;

	public TAASetupPass(string profilerTag, bool opaque, RenderPassEvent renderPassEvent)
	{
		m_ProfilerTag = profilerTag;
		m_ProfilingSampler = new ProfilingSampler(profilerTag);
		base.renderPassEvent = renderPassEvent;
		m_IsOpaque = opaque;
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

	public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
	{
		ForwardRenderer forwardRenderer = renderer as ForwardRenderer;
		if (forwardRenderer.RenderType != CameraRenderType.Base)
		{
			return;
		}
		if (forwardRenderer != null)
		{
			m_lDepthAttachment = forwardRenderer.activeCameraDepthAttachment.Identifier();
		}
		if (forwardRenderer != null && forwardRenderer.activeCameraColorAttachmentExt.Identifier() != BuiltinRenderTextureType.CameraTarget)
		{
			m_lColorAttachments[0] = forwardRenderer.activeCameraColorAttachment.Identifier();
			m_lColorAttachments[1] = forwardRenderer.activeCameraColorAttachmentExt.Identifier();
			if (SupportMotionVector)
			{
				m_lColorAttachments[2] = forwardRenderer.activeCameraMotionVectorAttchment.Identifier();
			}
			if (m_IsOpaque)
			{
				ConfigureTarget(m_lColorAttachments, m_lDepthAttachment);
			}
		}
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

	private void BeginExecuteMRSP(ScriptableRenderContext context, CommandBuffer cmd, ref CameraData cameraData)
	{
		int num = 1;
		NativeArray<int> colors;
		if (renderer.MultiRenderTarget && cameraData.renderType == CameraRenderType.Base)
		{
			num++;
			if (SupportMotionVector && m_IsOpaque)
			{
				num++;
			}
			colors = new NativeArray<int>(num, Allocator.Temp);
			colors.set_Item(0, 1);
			colors.set_Item(1, 2);
			if (SupportMotionVector && m_IsOpaque)
			{
				colors.set_Item(2, 3);
			}
			if (m_IsOpaque)
			{
				context.BeginSubPass(colors);
			}
			else
			{
				int length = 2;
				NativeArray<int> inputs = new NativeArray<int>(length, Allocator.Temp);
				inputs.set_Item(0, 1);
				inputs.set_Item(1, 2);
				context.BeginSubPass(colors, inputs);
				inputs.Dispose();
			}
		}
		else
		{
			colors = new NativeArray<int>(num, Allocator.Temp);
			colors.set_Item(0, 1);
			context.BeginSubPass(colors);
		}
		colors.Dispose();
		RenderTextureDescriptor cameraTargetDescriptor = cameraData.cameraTargetDescriptor;
		cmd.SetViewport(new Rect(0f, 0f, cameraTargetDescriptor.width, cameraTargetDescriptor.height));
	}

	private void EndExecuteMRSP(ScriptableRenderContext context, ref CameraData cameraData)
	{
		if (m_IsOpaque && cameraData.camera.clearFlags == CameraClearFlags.Skybox && RenderSettings.skybox != null && cameraData.renderType != CameraRenderType.Overlay && cameraData.renderType != CameraRenderType.CustomUILinear)
		{
			context.DrawSkybox(cameraData.camera);
		}
		context.EndSubPass();
	}

	public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
	{
		CommandBuffer commandBuffer = CommandBufferPool.Get(m_ProfilerTag);
		ref CameraData cameraData = ref renderingData.cameraData;
		if ((MRSPBits & MultiRenderSubPassBits.Begin) != 0)
		{
			BeginExecuteMRSP(context, commandBuffer, ref cameraData);
		}
		using (new ProfilingScope(commandBuffer, m_ProfilingSampler))
		{
			context.ExecuteCommandBuffer(commandBuffer);
			commandBuffer.Clear();
			if (m_IsOpaque)
			{
				Matrix4x4 gPUProjectionMatrix = GL.GetGPUProjectionMatrix(cameraData.camera.projectionMatrix, renderIntoTexture: true);
				if ((MRSPBits & MultiRenderSubPassBits.Processsing) != 0)
				{
					commandBuffer.SetGlobalFloat("_USE_MRSP", 1f);
				}
				else
				{
					commandBuffer.SetGlobalFloat("_USE_MRSP", 0f);
				}
				Matrix4x4 viewMatrix = renderingData.cameraData.viewMatrix;
				if (!motionVectorInitialized)
				{
					motionVectorInitialized = true;
					lastViewProjMatrix = gPUProjectionMatrix * viewMatrix;
				}
				commandBuffer.SetGlobalMatrix(previousViewProjectionMatrixID, lastViewProjMatrix);
				lastViewProjMatrix = gPUProjectionMatrix * viewMatrix;
				commandBuffer.SetGlobalVector("_TAAOffsets", TemporalAntiAliasing.taaOffsets);
			}
			commandBuffer.SetViewProjectionMatrices(cameraData.camera.worldToCameraMatrix, TemporalAntiAliasing.jitteredProjectMatrix);
			context.ExecuteCommandBuffer(commandBuffer);
			if (m_IsOpaque)
			{
				if (SupportMotionVector)
				{
					cameraData.camera.depthTextureMode = DepthTextureMode.Depth | DepthTextureMode.MotionVectors;
					commandBuffer.EnableShaderKeyword(ShaderKeywordStrings.MotionVector);
				}
				else
				{
					commandBuffer.DisableShaderKeyword(ShaderKeywordStrings.MotionVector);
				}
			}
		}
		context.ExecuteCommandBuffer(commandBuffer);
		CommandBufferPool.Release(commandBuffer);
		if ((MRSPBits & MultiRenderSubPassBits.End) != 0)
		{
			EndExecuteMRSP(context, ref cameraData);
		}
	}
}
