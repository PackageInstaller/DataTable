namespace VGame.YIUI.DungeonPrep
{
	public sealed class DungeonFlowContext
	{
		public int ScriptID;

		public bool IsMatchCommission;

		public bool ReturnToLobbyOnBack;

		internal bool IsDeparting;

		internal int DepartureVersion;

		public List<ReflectionBagData> BagList;

		public DungeonPrepData Data;

		public List<IPCharacterData> StoryTeam;

		public HashSet<Item_PrgTabBase.ETabSeq> ConfirmedTabs = new HashSet<Item_PrgTabBase.ETabSeq>();

		public DungeonGuideFlow GuideFlow;
	}
}
