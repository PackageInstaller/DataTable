namespace VGame.Model
{
	[ComponentOf(typeof(SystemDomainComponent))]
	[SystemDomainMainComponent(ESystemDomainType.Scenario)]
	public class ScenarioComponent : Entity, IAwake, IReset
	{
		public const string Module = "Scenario";

		public const string StartupCacheKey = "Scenario_StartupData";

		public List<CultivationCycleScriptDetailData> CycleScripts;

		public List<CultivationStoryScriptDetailData> StoryScripts;

		public List<CultivationCycleScriptDetailData> GrandSlamScripts;

		public CultivationStartupData StartupData;

		public int SkipConsumePhysical;

		public ScenarioCommissionData CommissionData = new ScenarioCommissionData();

		public bool ScriptInfoLoaded;

		public List<ETTask<bool>> ScriptInfoReqWaiters;
	}
}
