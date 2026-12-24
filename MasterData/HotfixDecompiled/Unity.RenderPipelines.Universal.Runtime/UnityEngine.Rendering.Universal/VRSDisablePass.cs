namespace UnityEngine.Rendering.Universal
{
	public class VRSDisablePass : ScriptableRenderPass
	{
		private readonly string m_Tag = "VRSDisablePass";

		public VRSDisablePass()
		{
			profilingSampler = new ProfilingSampler(m_Tag);
			renderPassEvent = RenderPassEvent.BeforeRenderingTransparents;
		}

		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(2079))
			{
				WrappersManagerImpl.GetPatch(2079).__Gen_Wrap_33(this, context, ref renderingData);
			}
			else if (VRSRenderFeature.IsVRSSupported() && renderingData.cameraData.cameraType == CameraType.Game)
			{
				CommandBuffer commandBuffer = CommandBufferPool.Get(m_Tag);
				commandBuffer.SetGlobalVariableRateShading(VariableRateShadingMode.kVRSMode1x1);
				context.ExecuteCommandBuffer(commandBuffer);
				CommandBufferPool.Release(commandBuffer);
			}
		}

		public void Dispose()
		{
			if (WrappersManagerImpl.IsPatched(2082))
			{
				WrappersManagerImpl.GetPatch(2082).__Gen_Wrap_1(this);
			}
		}

		public void Cleanup()
		{
			if (WrappersManagerImpl.IsPatched(2083))
			{
				WrappersManagerImpl.GetPatch(2083).__Gen_Wrap_1(this);
			}
		}
	}
}
