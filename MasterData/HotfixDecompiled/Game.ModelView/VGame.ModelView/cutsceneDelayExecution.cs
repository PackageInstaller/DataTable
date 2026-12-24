namespace VGame.ModelView
{
	public class cutsceneDelayExecution
	{
		public Action<ET.Scene, AGlobalScriptBase> _cutsceneDelayCallback;

		public ET.Scene _cacheScene;

		public AGlobalScriptBase _cacheNode;
	}
}
