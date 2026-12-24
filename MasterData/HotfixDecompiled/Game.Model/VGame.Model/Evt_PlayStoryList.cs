namespace VGame.Model
{
	public struct Evt_PlayStoryList(LogicStartArgs logicArgs, List<PlayStoryData> storyList, List<int> preloadCharacterIds)
	{
		public LogicStartArgs LogicArgs = logicArgs;

		public List<PlayStoryData> StoryList = storyList;

		public EStoryPlayMode PlayMode = (EStoryPlayMode)(0);

		public EStoryDisposeMode DisposeMode = (EStoryDisposeMode)(0);

		public string LoadingPanelName = null;

		public object[] LoadingParams = null;

		public System.Action LoadingShowedCallback = null;

		public Func<ETTask> PrepareTask = null;

		public List<int> PreloadCharacterIds = preloadCharacterIds;
	}
}
