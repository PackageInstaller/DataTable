namespace VGame.Model
{
	public struct Evt_PlayLogicStory(LogicStartArgs logicArgs, List<int> preloadCharacterIds)
	{
		public LogicStartArgs LogicArgs = logicArgs;

		public EStoryPlayMode PlayMode = (EStoryPlayMode)(0);

		public EStoryDisposeMode DisposeMode = (EStoryDisposeMode)(0);

		public string LoadingPanelName = null;

		public object[] LoadingParams = null;

		public System.Action LoadingShowedCallback = null;

		public List<cfg.story.CStoryLogicParam> OverrideStories = null;

		public Func<ETTask> PrepareTask = null;

		public List<int> PreloadCharacterIds = preloadCharacterIds;
	}
}
