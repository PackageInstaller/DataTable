namespace VGame.Model
{
	public struct LogicStartArgs(int logicID = 0, ESystemType systemType = ESystemType.Unknown, int startIndex = 0, int instanceID = 0, Action<StoryFinishInfo> onStoryFinish = null, Action<LogicFinishInfo> onStoryLogicFinish = null, Action<StoryFinishInfo> onStoryCmdNodesFinish = null, Action<LogicFinishInfo> onAllCmdNodesFinish = null, Dictionary<int, Dictionary<string, object>> storyBlackBoardParams = null, bool isPhoneStory = false, System.Action firstStoryLoadFinish = null)
	{
		public int InstanceID = instanceID;

		public int LogicID = logicID;

		public ESystemType SystemType = systemType;

		public int StartIndex = startIndex;

		public System.Action FirstStoryLoadFinish = firstStoryLoadFinish;

		public Action<LogicFinishInfo> OnStoryLogicFinish = onStoryLogicFinish;

		public Action<LogicFinishInfo> OnAllCmdNodesFinish = onAllCmdNodesFinish;

		public Action<StoryFinishInfo> OnStoryFinish = onStoryFinish;

		public Action<StoryFinishInfo> OnStoryCmdNodesFinish = onStoryCmdNodesFinish;

		public Dictionary<int, Dictionary<string, object>> StoryBlackBoardParams = storyBlackBoardParams;

		public bool IsPhoneStory = isPhoneStory;

		public bool IsGMPlayback = (byte)(0) != 0;

		public StoryReviewSession ReviewSession = null;

		public Func<bool> CanStart = null;
	}
}
