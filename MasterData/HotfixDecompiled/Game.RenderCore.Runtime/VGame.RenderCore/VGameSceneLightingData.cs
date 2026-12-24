namespace VGame.RenderCore
{
	[Serializable]
	public class VGameSceneLightingData
	{
		[SerializeField]
		private Renderer[] _sceneRenderers;

		[SerializeField]
		private Terrain[] _sceneTerrains;

		[SerializeField]
		private VGameSceneDynamicRenderer[] _dynamicRendererData;

		[SerializeField]
		private VGameSceneLightBakingOutputInfo[] _lightBakingOutputs;

		[SerializeField]
		internal VGameSceneLightmapData SceneLightmapData = new VGameSceneLightmapData();

		[SerializeField]
		internal LightProbes SceneLightProbes;

		[SerializeField]
		internal VGameSceneAmbinetData AmbinetData;

		[SerializeField]
		private bool _isCollected;

		public bool IsCollectd => _isCollected;

		internal ReadOnlySpan<Renderer> GetRenderers()
		{
			return _sceneRenderers.AsSpan();
		}

		internal ReadOnlySpan<Terrain> GetTerrains()
		{
			return _sceneTerrains.AsSpan();
		}

		internal Span<VGameSceneDynamicRenderer> GetDynamicRendererData()
		{
			return _dynamicRendererData.AsSpan();
		}

		internal ReadOnlySpan<VGameSceneLightBakingOutputInfo> GetLightBakingOutputs()
		{
			return _lightBakingOutputs.AsSpan();
		}
	}
}
