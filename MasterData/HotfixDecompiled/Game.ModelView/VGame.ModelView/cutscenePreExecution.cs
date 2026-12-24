namespace VGame.ModelView
{
	public class cutscenePreExecution
	{
		public Action<ET.Scene, ICutsceneNode, bool, ICutsceneNode> _cutscenePreExecutionCallback;

		public ET.Scene _cacheScene;

		public ICutsceneNode _cacheNode;

		public bool _cacheUnloadSceneFlag;
	}
}
