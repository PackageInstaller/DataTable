namespace cfg.Cultivation
{
	public enum EScheduleStageType
	{
		ScheduleStart = 1,
		DayEntry = 10,
		DayArrangement = 20,
		DayWatchBefore = 25,
		ScheduleWatch = 30,
		Investigate = 31,
		Assist = 33,
		DayExit = 40,
		DayNightSwitch = 50,
		DaySettlement = 60,
		NightEntry = 70,
		NightValidate = 80,
		NightArrangement = 90,
		NightHealing = 91,
		NightMatchPrepare = 95,
		NightMatching = 96,
		NightMatchSettlement = 97,
		NightMatchAfter = 98,
		OverPressure = 100,
		NightMeeting = 105,
		NightExit = 110,
		NightSettlement = 120,
		MatchPrepare = 500,
		Matching = 510,
		MatchSettlement = 520,
		MatchAfter = 530,
		WeekBefore = 600,
		DancePerformance = 970,
		ScriptEnd = 980,
		ScriptSettlement = 990,
		None = -1
	}
}
