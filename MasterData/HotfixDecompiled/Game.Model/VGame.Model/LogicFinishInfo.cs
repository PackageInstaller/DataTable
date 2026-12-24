namespace VGame.Model
{
	public struct LogicFinishInfo(int logicId, Dictionary<int, StoryFinishInfo> storyFinishInfos, string branchId = null)
	{
		public int LogicId = logicId;

		public Dictionary<int, StoryFinishInfo> StoryFinishInfos = storyFinishInfos;

		public string BranchId = branchId;
	}
}
