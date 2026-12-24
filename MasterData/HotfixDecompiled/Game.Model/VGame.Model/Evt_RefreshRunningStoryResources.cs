namespace VGame.Model
{
	public struct Evt_RefreshRunningStoryResources(int logicID, List<int> preloadCharacterIds)
	{
		public int LogicID = logicID;

		public string LoadingPanelName = null;

		public List<int> PreloadCharacterIds = preloadCharacterIds;
	}
}
