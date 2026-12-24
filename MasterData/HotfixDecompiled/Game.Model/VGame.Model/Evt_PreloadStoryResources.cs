namespace VGame.Model
{
	public struct Evt_PreloadStoryResources
	{
		public List<LogicStartArgs> LogicArgsList;

		public string LoadingPanelName;

		public List<List<StoryCharacterData>> StoryCharacterDatas;

		public List<List<int>> StoryIdsList;
	}
}
