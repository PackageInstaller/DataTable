namespace VGame.Model
{
	[ComponentOf(typeof(CultivationComponent))]
	[SystemDomainSubComponent(ESystemDomainComponentLifetime.Scoped)]
	public class CultivationScheduleComponent : Entity, IAwake, IReset
	{
		public const int GlobalInteractPosition = -1;

		public cfg.ip_character.IPCharacterEnum ScheduleWatchingCharacterIP;

		public bool HasAnyAssistCharacters;

		public int InvestigateFlag;

		public EnumCultivateMercenaryStatus RequestAssistFlag;

		public cfg.ip_character.IPCharacterEnum NightHealingCharacterIP;

		public cfg.ip_character.IPCharacterEnum LiveGuestCharacterIP;

		public bool HasNightMeetingFlag;

		public bool NightMeetingFlag;

		public int LiveLimitCount;

		public IndexedList<List<IScheduleDetailData>> Schedules;

		public CultivationScheduleWatchResultData ScheduleWatchResult;

		public CultivationDaySettlementResultData DaySettlementResult;

		public CultivationNightHealingResultData NightHealingResult;

		public CultivationInteractData InteractData;

		public CultivationNightBattleData NightBattleData;

		public int SelectedNightBattleInstanceID;

		public List<INightScheduleDetailData> NightSchedules;

		public int CurrentNightArrangeType;

		public int CurrentNightArrangeID;

		public bool ScriptEndWaitStory;
	}
}
