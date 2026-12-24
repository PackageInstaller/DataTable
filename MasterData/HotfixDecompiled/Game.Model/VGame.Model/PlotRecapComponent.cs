namespace VGame.Model
{
	[ComponentOf(typeof(CrossDomainComponent))]
	[SystemDomainCrossComponent(new ESystemDomainType[]
	{
		ESystemDomainType.Cultivation,
		ESystemDomainType.Dormitory,
		ESystemDomainType.Scenario
	})]
	public class PlotRecapComponent : Entity, IAwake
	{
		public const string Module = "PlotRecap";

		public Dictionary<int, StoryTreeGraph> StoryTreeCache;

		public List<CultivationCycleScriptDetailData> CycleScripts;

		public List<CultivationStoryScriptDetailData> StoryScripts;

		public Dictionary<int, HashSet<int>> UnlockedStoryIdsCache;

		public Dictionary<int, HashSet<int>> ReadNodesCache;

		public EOssPlotRecapEnterChannel PendingOssEnterChannel;

		public EOssPlotRecapEnterChannel CurrentOssEnterChannel;
	}
}
