namespace VGame.Model
{
	[ComponentOf(typeof(SystemDomainComponent))]
	[SystemDomainMainComponent(ESystemDomainType.GloryMemory)]
	public class GloryMemoryComponent : Entity, IAwake, IReset
	{
		public const string Module = "GloryMemory";

		public List<GloryMemoryTeamBriefData> TeamBriefList;

		public Dictionary<int, GloryMemoryTeamDetailData> TeamDetailDict;

		public Dictionary<int, List<GloryMemoryChapterProgressData>> BackgroundStoryDict;

		public TeamSaveData EditingCellBoxSaveData;

		public int EditingCoreBoxTeamId;

		public int EditingCoreBoxSlotId;

		public List<int> UnsaveTeamIdList;

		public bool HasSavedGloryMemory;
	}
}
