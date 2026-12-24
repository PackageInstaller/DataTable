namespace UnityEngine.Rendering.Universal
{
	public class VRSEnablePass : ScriptableRenderPass
	{
		private readonly string m_Tag = "VRSEnablePass";

		private VariableRateShadingMode m_Mode = VariableRateShadingMode.kVRSMode1x1;

		public VRSEnablePass()
		{
			profilingSampler = new ProfilingSampler(m_Tag);
			renderPassEvent = RenderPassEvent.BeforeRendering;
		}

		public void SetMode(VariableRateShadingMode mode)
		{
			if (WrappersManagerImpl.IsPatched(2084))
			{
				WrappersManagerImpl.GetPatch(2084).__Gen_Wrap_676(this, mode);
			}
			else
			{
				m_Mode = mode;
			}
		}

		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(2085))
			{
				WrappersManagerImpl.GetPatch(2085).__Gen_Wrap_33(this, context, ref renderingData);
			}
			else if (!VRSRenderFeature.IsVRSSupported())
			{
				VRSRenderFeature.RestoreSRPBatcher();
			}
			else if (renderingData.cameraData.cameraType == CameraType.Game)
			{
				GraphicsSettings.useScriptableRenderPipelineBatching = false;
				CommandBuffer commandBuffer = CommandBufferPool.Get(m_Tag);
				commandBuffer.SetGlobalVariableRateShading(m_Mode);
				context.ExecuteCommandBuffer(commandBuffer);
				CommandBufferPool.Release(commandBuffer);
			}
		}

		public void Dispose()
		{
			if (WrappersManagerImpl.IsPatched(2087))
			{
				WrappersManagerImpl.GetPatch(2087).__Gen_Wrap_1(this);
			}
		}

		public void Cleanup()
		{
			if (WrappersManagerImpl.IsPatched(2088))
			{
				WrappersManagerImpl.GetPatch(2088).__Gen_Wrap_1(this);
			}
		}
	}
}
