namespace Cfg.Cultivation
{
	public enum EScheduleStageType
	{
		[OriginalName("EScheduleStageType_EMPTY_PLACEHOLDER")]
		EmptyPlaceholder = 0,
		[OriginalName("EScheduleStageType_ScheduleStart")]
		ScheduleStart = 1,
		[OriginalName("EScheduleStageType_DayEntry")]
		DayEntry = 10,
		[OriginalName("EScheduleStageType_DayArrangement")]
		DayArrangement = 20,
		[OriginalName("EScheduleStageType_DayWatchBefore")]
		DayWatchBefore = 25,
		[OriginalName("EScheduleStageType_ScheduleWatch")]
		ScheduleWatch = 30,
		[OriginalName("EScheduleStageType_Investigate")]
		Investigate = 31,
		[OriginalName("EScheduleStageType_Assist")]
		Assist = 33,
		[OriginalName("EScheduleStageType_DayExit")]
		DayExit = 40,
		[OriginalName("EScheduleStageType_DayNightSwitch")]
		DayNightSwitch = 50,
		[OriginalName("EScheduleStageType_DaySettlement")]
		DaySettlement = 60,
		[OriginalName("EScheduleStageType_NightEntry")]
		NightEntry = 70,
		[OriginalName("EScheduleStageType_NightValidate")]
		NightValidate = 80,
		[OriginalName("EScheduleStageType_NightArrangement")]
		NightArrangement = 90,
		[OriginalName("EScheduleStageType_NightHealing")]
		NightHealing = 91,
		[OriginalName("EScheduleStageType_NightMatchPrepare")]
		NightMatchPrepare = 95,
		[OriginalName("EScheduleStageType_NightMatching")]
		NightMatching = 96,
		[OriginalName("EScheduleStageType_NightMatchSettlement")]
		NightMatchSettlement = 97,
		[OriginalName("EScheduleStageType_NightMatchAfter")]
		NightMatchAfter = 98,
		[OriginalName("EScheduleStageType_OverPressure")]
		OverPressure = 100,
		[OriginalName("EScheduleStageType_NightMeeting")]
		NightMeeting = 105,
		[OriginalName("EScheduleStageType_NightExit")]
		NightExit = 110,
		[OriginalName("EScheduleStageType_NightSettlement")]
		NightSettlement = 120,
		[OriginalName("EScheduleStageType_MatchPrepare")]
		MatchPrepare = 500,
		[OriginalName("EScheduleStageType_Matching")]
		Matching = 510,
		[OriginalName("EScheduleStageType_MatchSettlement")]
		MatchSettlement = 520,
		[OriginalName("EScheduleStageType_MatchAfter")]
		MatchAfter = 530,
		[OriginalName("EScheduleStageType_WeekBefore")]
		WeekBefore = 600,
		[OriginalName("EScheduleStageType_DancePerformance")]
		DancePerformance = 970,
		[OriginalName("EScheduleStageType_ScriptEnd")]
		ScriptEnd = 980,
		[OriginalName("EScheduleStageType_ScriptSettlement")]
		ScriptSettlement = 990,
		[OriginalName("EScheduleStageType_None")]
		None = -1
	}
}
