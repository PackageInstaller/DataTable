namespace VGame.Model
{
	public class CultivationCalendarDateData
	{
		public int ScheduleID;

		public cfg.Cultivation.EScheduleType ScheduleType;

		public int WeekCount;

		public int DayCount;

		public int WeatherID;

		public int FestivalID;

		public int DiaryTextID;

		public List<CultivationMatchConditionData> MatchConditions;

		public CultivationScheduleHistoryData ScheduleHistory;
	}
}
