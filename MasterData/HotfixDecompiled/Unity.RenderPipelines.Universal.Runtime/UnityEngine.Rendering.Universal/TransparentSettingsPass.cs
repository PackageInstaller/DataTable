namespace UnityEngine.Rendering.Universal
{
	internal class TransparentSettingsPass : ScriptableRenderPass
	{
		private bool m_shouldReceiveShadows;

		private const string m_ProfilerTag = "Transparent Settings Pass";

		private static readonly ProfilingSampler m_ProfilingSampler = new ProfilingSampler("Transparent Settings Pass");

		public TransparentSettingsPass(RenderPassEvent evt, bool shadowReceiveSupported)
		{
			profilingSampler = new ProfilingSampler("TransparentSettingsPass");
			renderPassEvent = evt;
			m_shouldReceiveShadows = shadowReceiveSupported;
		}

		public bool Setup(ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(2072))
			{
				return WrappersManagerImpl.GetPatch(2072).__Gen_Wrap_672(this, ref renderingData);
			}
			return !m_shouldReceiveShadows;
		}

		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(2073))
			{
				WrappersManagerImpl.GetPatch(2073).__Gen_Wrap_33(this, context, ref renderingData);
			}
			else
			{
				ExecutePass(renderingData.commandBuffer, m_shouldReceiveShadows);
			}
		}

		public static void ExecutePass(CommandBuffer cmd, bool shouldReceiveShadows)
		{
			if (WrappersManagerImpl.IsPatched(2074))
			{
				WrappersManagerImpl.GetPatch(2074).__Gen_Wrap_30(cmd, shouldReceiveShadows);
				return;
			}
			using (new ProfilingScope(cmd, m_ProfilingSampler))
			{
				CoreUtils.SetKeyword(cmd, "_MAIN_LIGHT_SHADOWS", shouldReceiveShadows);
				CoreUtils.SetKeyword(cmd, "_MAIN_LIGHT_SHADOWS_CASCADE", shouldReceiveShadows);
				CoreUtils.SetKeyword(cmd, "_ADDITIONAL_LIGHT_SHADOWS", shouldReceiveShadows);
			}
		}
	}
}
