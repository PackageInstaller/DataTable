namespace VGame.ModelView
{
	[ComponentOf(null)]
	public class SceneLoaderComponent : Entity, IAwake, IDestroy
	{
		public Dictionary<string, SceneInfo> scenes { get; set; } = new Dictionary<string, SceneInfo>();

		public GameObject CurrentScene { get; set; }

		public PrefabLightmapData PrefabLightmapData { get; set; }

		public int CurrentSceneStateId { get; set; } = -1;

		public int CurrentSceneWeatherId { get; set; } = -1;
	}
}
