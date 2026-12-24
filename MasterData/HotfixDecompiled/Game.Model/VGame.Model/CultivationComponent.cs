namespace VGame.Model
{
	[ComponentOf(typeof(SystemDomainComponent))]
	[SystemDomainMainComponent(ESystemDomainType.Cultivation)]
	public class CultivationComponent : Entity, IAwake, IReset
	{
		public const string Module = "Cultivation";

		public Dictionary<int, Type> StageBindings;

		public Dictionary<int, Type> TeamCheckerBindings;

		public Dictionary<int, Type> CharacterCheckerBindings;

		public int ScriptID;

		public cfg.Cultivation.EScriptType ScriptType;

		public EnumCultivateScriptState ScriptState;

		public int ScriptDifficulty;

		public int ScheduleID;

		public cfg.Cultivation.EScheduleType ScheduleType;

		public cfg.Cultivation.EScheduleStageType ScheduleStage;

		public int ScheduleIndex;

		public int ScheduleCount;

		public int TeamID;

		public List<CultivationCharacterBriefData> Characters;

		public CultivationRatingData Rating;

		public bool OpenWithNotEnoughEnergy;

		public int Fans;

		public int Points;

		public int CurrentScriptStartCount;

		public ICultivationScheduleStage CurrentStage;

		public cfg.Cultivation.EScheduleStageType SwitchingTargetStage;

		public Dictionary<int, List<CultivationEndingData>> ScriptEndings;

		public CultivationInheritSourceData InheritSource;
	}
}
