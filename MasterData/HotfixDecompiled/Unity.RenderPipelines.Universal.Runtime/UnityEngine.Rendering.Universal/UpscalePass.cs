namespace UnityEngine.Rendering.Universal
{
	internal class UpscalePass : ScriptableRenderPass
	{
		private static readonly ProfilingSampler m_ProfilingScope = new ProfilingSampler("Upscale Pass");

		private RTHandle m_Source;

		private RTHandle m_UpscaleHandle;

		private static Material m_BlitMaterial;

		public UpscalePass(RenderPassEvent evt, Material blitMaterial)
		{
			renderPassEvent = evt;
			m_BlitMaterial = blitMaterial;
		}

		public void Setup(RTHandle colorTargetHandle, int width, int height, FilterMode mode, ref RenderingData renderingData, out RTHandle upscaleHandle)
		{
			if (WrappersManagerImpl.IsPatched(729))
			{
				WrappersManagerImpl.GetPatch(729).__Gen_Wrap_298(this, colorTargetHandle, width, height, mode, ref renderingData, out upscaleHandle);
				return;
			}
			m_Source = colorTargetHandle;
			RenderTextureDescriptor descriptor = renderingData.cameraData.cameraTargetDescriptor;
			descriptor.width = width;
			descriptor.height = height;
			descriptor.depthBufferBits = 0;
			RenderingUtils.ReAllocateIfNeeded(ref m_UpscaleHandle, in descriptor, mode, TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_UpscaleTexture");
			upscaleHandle = m_UpscaleHandle;
		}

		public void Dispose()
		{
			if (WrappersManagerImpl.IsPatched(730))
			{
				WrappersManagerImpl.GetPatch(730).__Gen_Wrap_1(this);
			}
			else
			{
				m_UpscaleHandle?.Release();
			}
		}

		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(731))
			{
				WrappersManagerImpl.GetPatch(731).__Gen_Wrap_33(this, context, ref renderingData);
				return;
			}
			CommandBuffer commandBuffer = renderingData.commandBuffer;
			using (new ProfilingScope(commandBuffer, m_ProfilingScope))
			{
				CoreUtils.SetRenderTarget(commandBuffer, m_UpscaleHandle, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store, ClearFlag.None, Color.clear);
				Blit(commandBuffer, m_Source, m_UpscaleHandle, m_BlitMaterial);
			}
		}
	}
}
