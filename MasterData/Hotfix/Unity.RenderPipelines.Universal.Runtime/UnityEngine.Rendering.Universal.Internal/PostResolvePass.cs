using System;

namespace UnityEngine.Rendering.Universal.Internal;

public class PostResolvePass : ScriptableRenderPass
{
	private RenderTargetHandle m_ColorSource;

	private RenderTargetHandle m_ColorDestination;

	private RenderTargetHandle m_DepthSource;

	private RenderTargetHandle m_DepthDestination;

	private RenderTargetHandle m_ColorSourceExt;

	private RenderTargetIdentifier[] m_ColorDestinations;

	private RenderTargetHandle m_DepthDestinationTmp;

	protected Material m_ResolveMaterial;

	private Material m_FogOfWarMat;

	private FogOfWar m_FogOfWar;

	private Material m_DarKovFogOfWarMat;

	private DarKovFogOfWar m_DarKovFogOfWar;

	protected string m_ProfilerTag;

	public static readonly int _CameraDepthTargetID = Shader.PropertyToID("_CameraDepthTarget");

	public static readonly int _CameraDepthTextureID = Shader.PropertyToID("_CameraDepthTexture");

	public static readonly int _CameraColorTextureID = Shader.PropertyToID("_CameraColorTexture");

	public PostResolvePass(RenderPassEvent evt, Material resolveMaterial, Material fogofWarMaterial, Material darKovFogOfWarMat)
	{
		m_ResolveMaterial = resolveMaterial;
		renderPassEvent = evt;
		m_ProfilerTag = ProfilerTag();
		m_ColorDestinations = new RenderTargetIdentifier[2] { 0, 0 };
		m_DepthDestinationTmp.Init("_DepthTemp");
		FogOfWarRenderPass.InitMaskTex();
		m_FogOfWarMat = fogofWarMaterial;
		m_DarKovFogOfWarMat = darKovFogOfWarMat;
	}

	public virtual string ProfilerTag()
	{
		return "Post Resolve Pass";
	}

	public void Setup(in RenderTargetHandle colorSource, in RenderTargetHandle colorDestination, in RenderTargetHandle depthSource, in RenderTargetHandle depthDestination, in RenderTargetHandle colorSourceExt)
	{
		m_ColorSource = colorSource;
		m_ColorDestination = colorDestination;
		m_DepthSource = depthSource;
		m_DepthDestination = depthDestination;
		m_ColorSourceExt = colorSourceExt;
	}

	public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
	{
		RenderTextureDescriptor renderTextureDescriptor = cameraTextureDescriptor;
		renderTextureDescriptor.colorFormat = RenderTextureFormat.Depth;
		renderTextureDescriptor.depthBufferBits = cameraTextureDescriptor.depthBufferBits;
		renderTextureDescriptor.msaaSamples = 1;
		if (renderer is ForwardRenderer forwardRenderer && (forwardRenderer.NeedStencilInTransparentPass || (forwardRenderer.MSAASamples > 1 && !forwardRenderer.MultiRenderTarget)))
		{
			cmd.GetTemporaryRT(m_DepthDestination.id, renderTextureDescriptor, FilterMode.Point);
		}
		clearFlag = ClearFlag.None;
		RenderTextureDescriptor desc = cameraTextureDescriptor;
		desc.msaaSamples = 1;
		desc.depthBufferBits = 0;
		cmd.GetTemporaryRT(m_ColorDestination.id, desc, FilterMode.Bilinear);
		RenderTextureDescriptor desc2 = renderTextureDescriptor;
		desc2.memoryless = RenderTextureMemoryless.Depth;
		cmd.GetTemporaryRT(m_DepthDestinationTmp.id, desc2, FilterMode.Point);
		isClearColor = false;
		isClearDepth = true;
	}

	public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
	{
		if (m_ResolveMaterial == null)
		{
			Debug.LogErrorFormat("Missing {0}. {1} render pass will not execute. Check for missing reference in the renderer resources.", m_ResolveMaterial, GetType().Name);
			return;
		}
		CommandBuffer commandBuffer = CommandBufferPool.Get(m_ProfilerTag);
		CameraData cameraData = renderingData.cameraData;
		m_FogOfWar = VolumeManager.instance.stack.GetComponent<FogOfWar>();
		if (m_FogOfWar.IsActive() && !cameraData.isSceneViewCamera)
		{
			using (new ProfilingScope(commandBuffer, ProfilingSampler.Get(URPProfileId.FogOfWar)))
			{
				FogOfWarRenderPass.SetupFogOfWarMask(commandBuffer, m_FogOfWar, m_FogOfWarMat);
			}
		}
		bool multiRenderTarget = renderer.MultiRenderTarget;
		commandBuffer.SetViewProjectionMatrices(Matrix4x4.identity, Matrix4x4.identity);
		commandBuffer.SetGlobalTexture(m_DepthSource.id, m_DepthSource.Identifier());
		int mSAASamples = renderer.MSAASamples;
		if (mSAASamples > 1 && !multiRenderTarget)
		{
			commandBuffer.DisableShaderKeyword(ShaderKeywordStrings.DepthNoMsaa);
			if (mSAASamples == 4)
			{
				commandBuffer.DisableShaderKeyword(ShaderKeywordStrings.DepthMsaa2);
				commandBuffer.EnableShaderKeyword(ShaderKeywordStrings.DepthMsaa4);
			}
			else
			{
				commandBuffer.EnableShaderKeyword(ShaderKeywordStrings.DepthMsaa2);
				commandBuffer.DisableShaderKeyword(ShaderKeywordStrings.DepthMsaa4);
			}
			colorStoreAction = RenderBufferStoreAction.Store;
			depthStoreAction = RenderBufferStoreAction.Store;
			ScriptableRenderer.SetRenderTarget(commandBuffer, m_DepthDestination.Identifier(), BuiltinRenderTextureType.CameraTarget, ClearFlag.All, Color.black, this);
			commandBuffer.DrawMesh(RenderingUtils.fullscreenMesh, Matrix4x4.identity, m_ResolveMaterial, 0, 0);
		}
		colorStoreAction = RenderBufferStoreAction.Store;
		depthStoreAction = RenderBufferStoreAction.DontCare;
		RenderTargetIdentifier renderTargetIdentifier = RenderTargetHandle.CameraTarget.Identifier();
		if (mSAASamples > 1)
		{
			if (multiRenderTarget)
			{
				commandBuffer.SetGlobalTexture(_CameraDepthTargetID, m_ColorSourceExt.Identifier());
				commandBuffer.SetGlobalTexture(_CameraDepthTextureID, m_ColorSourceExt.Identifier());
			}
			else
			{
				commandBuffer.SetGlobalTexture(_CameraDepthTargetID, m_DepthDestination.Identifier());
			}
			renderTargetIdentifier = m_DepthDestinationTmp.Identifier();
		}
		else
		{
			commandBuffer.SetGlobalTexture(_CameraDepthTargetID, m_DepthSource.Identifier());
			if (renderer is ForwardRenderer { NeedStencilInTransparentPass: false })
			{
				commandBuffer.SetGlobalTexture(_CameraDepthTextureID, m_DepthSource.Identifier());
				renderTargetIdentifier = m_DepthDestinationTmp.Identifier();
			}
			else
			{
				depthStoreAction = RenderBufferStoreAction.Store;
				renderTargetIdentifier = m_DepthDestination.Identifier();
			}
		}
		commandBuffer.SetGlobalTexture(m_ColorSource.id, m_ColorSource.Identifier());
		m_ColorDestinations[0] = m_ColorDestination.Identifier();
		ScriptableRenderer.SetRenderTarget(commandBuffer, m_ColorDestination.Identifier(), renderTargetIdentifier, ClearFlag.All, Color.black, this);
		commandBuffer.DrawMesh(RenderingUtils.fullscreenMesh, Matrix4x4.identity, m_ResolveMaterial, 0, 1);
		commandBuffer.SetViewProjectionMatrices(renderingData.cameraData.camera.worldToCameraMatrix, cameraData.camera.projectionMatrix);
		commandBuffer.SetGlobalTexture(_CameraColorTextureID, m_ColorSource.Identifier());
		context.ExecuteCommandBuffer(commandBuffer);
		CommandBufferPool.Release(commandBuffer);
	}

	public override void FrameCleanup(CommandBuffer cmd)
	{
		if (cmd == null)
		{
			throw new ArgumentNullException("cmd");
		}
		m_ColorDestinations[0] = 0;
		m_ColorDestinations[1] = 0;
		cmd.ReleaseTemporaryRT(m_ColorDestination.id);
		cmd.ReleaseTemporaryRT(m_DepthDestination.id);
		cmd.ReleaseTemporaryRT(m_DepthDestinationTmp.id);
	}
}
