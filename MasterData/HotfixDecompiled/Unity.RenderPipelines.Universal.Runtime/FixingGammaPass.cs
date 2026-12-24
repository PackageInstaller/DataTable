public class FixingGammaPass : ScriptableRenderPass
{
	private static Material m_BlitMaterial;

	private static readonly ProfilingSampler s_ProfilingSampler = new ProfilingSampler("Fixing Gamma Pass");

	private static readonly Vector4 s_BlitScaleBias = new Vector4(1f, 1f, 0f, 0f);

	private static readonly int s_BlitScaleBiasId = Shader.PropertyToID("_BlitScaleBias");

	private readonly RenderPassEvent m_DefaultEvent;

	private bool _enableLinear2Srgb = true;

	public static Material BlitMaterial
	{
		get
		{
			if (WrappersManagerImpl.IsPatched(112))
			{
				return WrappersManagerImpl.GetPatch(112).__Gen_Wrap_28();
			}
			if (m_BlitMaterial == null)
			{
				m_BlitMaterial = new Material(Shader.Find("Hidden/Universal/CoreBlit"));
			}
			return m_BlitMaterial;
		}
	}

	public FixingGammaPass(RenderPassEvent _event)
	{
		m_DefaultEvent = _event;
		renderPassEvent = _event;
	}

	public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData)
	{
		if (WrappersManagerImpl.IsPatched(113))
		{
			WrappersManagerImpl.GetPatch(113).__Gen_Wrap_29(this, cmd, ref renderingData);
		}
		else
		{
			renderPassEvent = ((renderingData.cameraData.renderType != CameraRenderType.Overlay) ? m_DefaultEvent : RenderPassEvent.BeforeRendering);
		}
	}

	public void Dispose()
	{
		if (WrappersManagerImpl.IsPatched(115))
		{
			WrappersManagerImpl.GetPatch(115).__Gen_Wrap_1(this);
		}
	}

	public void EnableLinearToSRGB(bool enable)
	{
		if (WrappersManagerImpl.IsPatched(116))
		{
			WrappersManagerImpl.GetPatch(116).__Gen_Wrap_30(this, enable);
		}
		else
		{
			_enableLinear2Srgb = enable;
		}
	}

	public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
	{
		if (WrappersManagerImpl.IsPatched(117))
		{
			WrappersManagerImpl.GetPatch(117).__Gen_Wrap_33(this, context, ref renderingData);
			return;
		}
		if (BlitMaterial == null)
		{
			UnityEngine.Debug.LogWarning("FixingGammaPass材质为空");
			return;
		}
		ref CameraData cameraData = ref renderingData.cameraData;
		CommandBuffer commandBuffer = CommandBufferPool.Get();
		using (new ProfilingScope(commandBuffer, s_ProfilingSampler))
		{
			m_BlitMaterial.SetVector(s_BlitScaleBiasId, s_BlitScaleBias);
			if (_enableLinear2Srgb)
			{
				commandBuffer.EnableShaderKeyword("_LINEAR_TO_SRGB_CONVERSION");
			}
			ScriptableRenderer renderer = cameraData.renderer;
			RTHandle cameraColorTargetHandle = renderer.cameraColorTargetHandle;
			RTHandle cameraDepthTargetHandle = renderer.cameraDepthTargetHandle;
			if (cameraColorTargetHandle != null)
			{
				CoreUtils.SetRenderTarget(commandBuffer, cameraColorTargetHandle, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store, ClearFlag.None, Color.black);
				commandBuffer.DrawMesh(RenderingUtils.fullscreenMesh, Matrix4x4.identity, m_BlitMaterial, 0, 1);
				if (renderPassEvent >= RenderPassEvent.BeforeRenderingPrePasses && cameraDepthTargetHandle != null)
				{
					CoreUtils.SetRenderTarget(commandBuffer, cameraColorTargetHandle, RenderBufferLoadAction.Load, RenderBufferStoreAction.Store, cameraDepthTargetHandle, RenderBufferLoadAction.Load, RenderBufferStoreAction.Store, ClearFlag.None, Color.black);
				}
			}
			else
			{
				commandBuffer.DrawMesh(RenderingUtils.fullscreenMesh, Matrix4x4.identity, m_BlitMaterial, 0, 1);
			}
			commandBuffer.DisableShaderKeyword("_LINEAR_TO_SRGB_CONVERSION");
		}
		context.ExecuteCommandBuffer(commandBuffer);
		CommandBufferPool.Release(commandBuffer);
	}

	public void <>iFixBaseProxy_OnCameraSetup(CommandBuffer P0, ref RenderingData P1)
	{
		base.OnCameraSetup(P0, ref P1);
	}
}
