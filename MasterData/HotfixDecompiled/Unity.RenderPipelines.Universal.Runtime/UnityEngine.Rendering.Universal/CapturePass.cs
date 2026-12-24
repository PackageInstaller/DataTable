namespace UnityEngine.Rendering.Universal
{
	internal class CapturePass : ScriptableRenderPass
	{
		private RTHandle m_CameraColorHandle;

		private const string m_ProfilerTag = "Capture Pass";

		private static readonly ProfilingSampler m_ProfilingSampler = new ProfilingSampler("Capture Pass");

		public CapturePass(RenderPassEvent evt)
		{
			profilingSampler = new ProfilingSampler("CapturePass");
			renderPassEvent = evt;
		}

		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(1883))
			{
				WrappersManagerImpl.GetPatch(1883).__Gen_Wrap_33(this, context, ref renderingData);
				return;
			}
			CommandBuffer commandBuffer = renderingData.commandBuffer;
			m_CameraColorHandle = renderingData.cameraData.renderer.GetCameraColorBackBuffer(commandBuffer);
			using (new ProfilingScope(commandBuffer, m_ProfilingSampler))
			{
				RenderTargetIdentifier nameID = m_CameraColorHandle.nameID;
				IEnumerator<Action<RenderTargetIdentifier, CommandBuffer>> captureActions = renderingData.cameraData.captureActions;
				captureActions.Reset();
				while (captureActions.MoveNext())
				{
					captureActions.Current(nameID, renderingData.commandBuffer);
				}
			}
		}
	}
}
