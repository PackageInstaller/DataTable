namespace VGame.FunctionView
{
	[Event(SceneType.Client)]
	public class ClearStoryCharacterCache : AEvent<Evt_ClearStoryCharacterCache>
	{
		protected override void Run(Scene scene, Evt_ClearStoryCharacterCache argv)
		{
			Log.LogInfo((string)("Evt_ClearStoryCharacterCache "));
			DialogueUtil.ClearObjCache(((argv.bClearTemplate ? ((byte)1) : ((byte)0))) != 0);
		}
	}
}
