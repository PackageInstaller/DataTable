namespace UnityEngine.Rendering.Universal.Internal;

public class StreakRenderFeature : ScriptableRendererFeature
{
	private StreakRenderPass m_StreakRenderPass;

	private static string streakShaderName = "Hidden/Universal Render Pipeline/Streak";

	public Shader streakShader;

	public override void Create()
	{
		m_StreakRenderPass = new StreakRenderPass();
		m_StreakRenderPass.Material = CoreUtils.CreateEngineMaterial(streakShader);
		m_StreakRenderPass.renderPassEvent = RenderPassEvent.BeforeRenderingPostProcessing;
	}

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
		Streak component = VolumeManager.instance.stack.GetComponent<Streak>();
		if (component != null && (bool)m_StreakRenderPass.Material && component.IsActive())
		{
			m_StreakRenderPass.Settings = component;
			renderer.EnqueuePass(m_StreakRenderPass);
		}
	}
}
