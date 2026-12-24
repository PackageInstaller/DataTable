namespace DebugView
{
	public class DebugViewRenderPass : ScriptableRenderPass
	{
		protected string profilerTag;

		protected FilteringSettings filteringSettings;

		protected List<ShaderTagId> tagIdList = new List<ShaderTagId>();

		protected ProfilingSampler sampler;

		protected bool isOpaque;

		protected Material material;

		protected Renderer[] renderers;

		protected List<CharMaterialController.CharacterRendererData> rendererDatas = new List<CharMaterialController.CharacterRendererData>();

		public void UpdateRenderers()
		{
			rendererDatas.Clear();
			renderers = Object.FindObjectsOfType<Renderer>();
			CharMaterialController[] array = Object.FindObjectsByType<CharMaterialController>(FindObjectsSortMode.None);
			foreach (CharMaterialController charMaterialController in array)
			{
				if (charMaterialController.CharacterRenderers != null)
				{
					CharMaterialController.CharacterRendererData[] characterRenderers = charMaterialController.CharacterRenderers;
					foreach (CharMaterialController.CharacterRendererData item in characterRenderers)
					{
						rendererDatas.Add(item);
					}
				}
			}
		}

		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
		}
	}
}
