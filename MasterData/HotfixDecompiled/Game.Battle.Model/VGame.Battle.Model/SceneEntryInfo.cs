namespace VGame.Battle.Model
{
	public class SceneEntryInfo
	{
		public SceneType SceneType { get; }

		public ISceneEntry ISceneEntry { get; }

		public SceneEntryInfo(SceneType sceneType, ISceneEntry sceneEntry)
		{
			SceneType = sceneType;
			ISceneEntry = sceneEntry;
		}
	}
}
