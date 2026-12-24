namespace UnityEngine.Rendering.Universal
{
	internal class PixelPerfectBackgroundPass : ScriptableRenderPass
	{
		private static readonly ProfilingSampler m_ProfilingScope = new ProfilingSampler("Pixel Perfect Background Pass");

		public PixelPerfectBackgroundPass(RenderPassEvent evt)
		{
			renderPassEvent = evt;
		}

		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(612))
			{
				WrappersManagerImpl.GetPatch(612).__Gen_Wrap_33(this, context, ref renderingData);
				return;
			}
			CommandBuffer commandBuffer = renderingData.commandBuffer;
			using (new ProfilingScope(commandBuffer, m_ProfilingScope))
			{
				CoreUtils.SetRenderTarget(commandBuffer, BuiltinRenderTextureType.CameraTarget, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store, ClearFlag.Color, Color.black);
			}
		}
	}
}
