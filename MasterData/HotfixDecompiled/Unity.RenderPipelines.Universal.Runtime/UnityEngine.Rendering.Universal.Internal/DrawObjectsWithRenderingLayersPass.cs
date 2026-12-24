namespace UnityEngine.Rendering.Universal.Internal
{
	internal class DrawObjectsWithRenderingLayersPass : DrawObjectsPass
	{
		private RTHandle[] m_ColorTargetIndentifiers;

		private RTHandle m_DepthTargetIndentifiers;

		public DrawObjectsWithRenderingLayersPass(URPProfileId profilerTag, bool opaque, RenderPassEvent evt, RenderQueueRange renderQueueRange, LayerMask layerMask, StencilState stencilState, int stencilReference)
			: base(profilerTag, opaque, evt, renderQueueRange, layerMask, stencilState, stencilReference)
		{
			m_ColorTargetIndentifiers = new RTHandle[2];
		}

		public void Setup(RTHandle colorAttachment, RTHandle renderingLayersTexture, RTHandle depthAttachment)
		{
			if (WrappersManagerImpl.IsPatched(2574))
			{
				WrappersManagerImpl.GetPatch(2574).__Gen_Wrap_282(this, colorAttachment, renderingLayersTexture, depthAttachment);
				return;
			}
			if (colorAttachment == null)
			{
				throw new ArgumentException("Color attachment can not be null", "colorAttachment");
			}
			if (renderingLayersTexture == null)
			{
				throw new ArgumentException("Rendering layers attachment can not be null", "renderingLayersTexture");
			}
			if (depthAttachment == null)
			{
				throw new ArgumentException("Depth attachment can not be null", "depthAttachment");
			}
			m_ColorTargetIndentifiers[0] = colorAttachment;
			m_ColorTargetIndentifiers[1] = renderingLayersTexture;
			m_DepthTargetIndentifiers = depthAttachment;
		}

		public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
		{
			if (WrappersManagerImpl.IsPatched(2955))
			{
				WrappersManagerImpl.GetPatch(2955).__Gen_Wrap_467(this, cmd, cameraTextureDescriptor);
			}
			else
			{
				ConfigureTarget(m_ColorTargetIndentifiers, m_DepthTargetIndentifiers);
			}
		}

		protected override void OnExecute(CommandBuffer cmd)
		{
			if (WrappersManagerImpl.IsPatched(2956))
			{
				WrappersManagerImpl.GetPatch(2956).__Gen_Wrap_38(this, cmd);
			}
			else
			{
				CoreUtils.SetKeyword(cmd, "_WRITE_RENDERING_LAYERS", state: true);
			}
		}

		public void <>iFixBaseProxy_Configure(CommandBuffer P0, RenderTextureDescriptor P1)
		{
			base.Configure(P0, P1);
		}

		public void <>iFixBaseProxy_OnExecute(CommandBuffer P0)
		{
			base.OnExecute(P0);
		}
	}
}
