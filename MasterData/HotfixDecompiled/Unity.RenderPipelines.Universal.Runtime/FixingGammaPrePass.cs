public class FixingGammaPrePass : ScriptableRenderPass
{
	private static readonly int s_BlitTextureId = Shader.PropertyToID("_BlitTexture");

	public FixingGammaPrePass(RenderPassEvent _event)
	{
		renderPassEvent = _event;
	}

	public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
	{
		if (WrappersManagerImpl.IsPatched(122))
		{
			WrappersManagerImpl.GetPatch(122).__Gen_Wrap_33(this, context, ref renderingData);
			return;
		}
		ref CameraData cameraData = ref renderingData.cameraData;
		CommandBuffer commandBuffer = CommandBufferPool.Get();
		if (FixingGammaPass.BlitMaterial != null)
		{
			FixingGammaPass.BlitMaterial.SetTexture(s_BlitTextureId, cameraData.renderer.GetCameraColorBackBuffer(commandBuffer));
		}
		context.ExecuteCommandBuffer(commandBuffer);
		CommandBufferPool.Release(commandBuffer);
	}
}
