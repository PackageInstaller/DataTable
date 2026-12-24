namespace VGame.ModelView
{
	public class SceneInfo
	{
		public int SceneId;

		public string ResKey;

		public int ReferenceCount { get; set; }

		public GameObject SceneGo { get; set; }

		public GameObject AudioRootGo { get; set; }

		public Dictionary<string, int> Reasons { get; } = new Dictionary<string, int>();

		public SceneInfo(string resKey, GameObject sceneGo, int sceneId)
		{
			ResKey = resKey;
			SceneId = sceneId;
			((SceneInfo)(this)).ReferenceCount = (0);
			((SceneInfo)(this)).SceneGo = (GameObject)(sceneGo);
		}
	}
}
