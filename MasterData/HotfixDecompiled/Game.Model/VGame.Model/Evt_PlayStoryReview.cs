namespace VGame.Model
{
	public struct Evt_PlayStoryReview(int storyId, int storyBranchId, List<int> readNodeList, LogicStartArgs logicArgs, List<int> preloadCharacterIds)
	{
		public int StoryId = storyId;

		public int StoryBranchId = storyBranchId;

		public List<int> ReadNodeList = readNodeList;

		public LogicStartArgs LogicArgs = logicArgs;

		public string LoadingPanelName = null;

		public object[] LoadingParams = null;

		public System.Action LoadingShowedCallback = null;

		public Func<ETTask> PrepareTask = null;

		public List<int> PreloadCharacterIds = preloadCharacterIds;
	}
}
