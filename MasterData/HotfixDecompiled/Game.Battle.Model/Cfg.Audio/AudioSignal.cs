namespace Cfg.Audio
{
	public enum AudioSignal
	{
		[OriginalName("AudioSignal_Null")]
		Null = 0,
		[OriginalName("AudioSignal_interface1_on")]
		Interface1On = 100001,
		[OriginalName("AudioSignal_interface1_off")]
		Interface1Off = 100002,
		[OriginalName("AudioSignal_interface2_on")]
		Interface2On = 100003,
		[OriginalName("AudioSignal_interface2_off")]
		Interface2Off = 100004,
		[OriginalName("AudioSignal_system_on")]
		SystemOn = 100005,
		[OriginalName("AudioSignal_system_off")]
		SystemOff = 100006,
		[OriginalName("AudioSignal_Loading_on")]
		LoadingOn = 100007,
		[OriginalName("AudioSignal_Loading_off")]
		LoadingOff = 100008,
		[OriginalName("AudioSignal_PreBattleExplosionUI_on")]
		PreBattleExplosionUiOn = 100009,
		[OriginalName("AudioSignal_PreBattleFightUI_on")]
		PreBattleFightUiOn = 100010,
		[OriginalName("AudioSignal_PVESurfaceWorldUI_on")]
		PvesurfaceWorldUiOn = 100011,
		[OriginalName("AudioSignal_PVEOtherWorldUI_on")]
		PveotherWorldUiOn = 100012,
		[OriginalName("AudioSignal_PVPSelectCharacter_on")]
		PvpselectCharacterOn = 100013,
		[OriginalName("AudioSignal_PVPSelectCard_on")]
		PvpselectCardOn = 100014,
		[OriginalName("AudioSignal_PVPMainUI_on")]
		PvpmainUiOn = 100015,
		[OriginalName("AudioSignal_PVPMatch_on")]
		PvpmatchOn = 100016,
		[OriginalName("AudioSignal_PVPMatch_off")]
		PvpmatchOff = 100017,
		[OriginalName("AudioSignal_MainInterfaceDay_on")]
		MainInterfaceDayOn = 100018,
		[OriginalName("AudioSignal_MainInterfaceNight_on")]
		MainInterfaceNightOn = 100019,
		[OriginalName("AudioSignal_Register_on")]
		RegisterOn = 100020,
		[OriginalName("AudioSignal_Load_on")]
		LoadOn = 100021,
		[OriginalName("AudioSignal_PrologueBattleErrorExit_on")]
		PrologueBattleErrorExitOn = 100022,
		[OriginalName("AudioSignal_SystemErrorLoading_on")]
		SystemErrorLoadingOn = 100023,
		[OriginalName("AudioSignal_DailyCultivateStart_on")]
		DailyCultivateStartOn = 100024,
		[OriginalName("AudioSignal_DaytimeCultivateEnd_on")]
		DaytimeCultivateEndOn = 100025,
		[OriginalName("AudioSignal_NightCultivateEnd_on")]
		NightCultivateEndOn = 100026,
		[OriginalName("AudioSignal_WeeklyBattleStart_on")]
		WeeklyBattleStartOn = 100027,
		[OriginalName("AudioSignal_NightlyBattleStart_on")]
		NightlyBattleStartOn = 100028,
		[OriginalName("AudioSignal_ScheduleStart_on")]
		ScheduleStartOn = 300001,
		[OriginalName("AudioSignal_ScheduleStart_off")]
		ScheduleStartOff = 300002,
		[OriginalName("AudioSignal_DayEntry_on")]
		DayEntryOn = 300003,
		[OriginalName("AudioSignal_DayEntry_off")]
		DayEntryOff = 300004,
		[OriginalName("AudioSignal_DayArrangement_on")]
		DayArrangementOn = 300005,
		[OriginalName("AudioSignal_DayArrangement_off")]
		DayArrangementOff = 300006,
		[OriginalName("AudioSignal_ScheduleWatch_on")]
		ScheduleWatchOn = 300007,
		[OriginalName("AudioSignal_ScheduleWatch_off")]
		ScheduleWatchOff = 300008,
		[OriginalName("AudioSignal_Investigate_on")]
		InvestigateOn = 300009,
		[OriginalName("AudioSignal_Investigate_off")]
		InvestigateOff = 300010,
		[OriginalName("AudioSignal_DayExit_on")]
		DayExitOn = 300011,
		[OriginalName("AudioSignal_DayExit_off")]
		DayExitOff = 300012,
		[OriginalName("AudioSignal_DayNightSwitch_on")]
		DayNightSwitchOn = 300013,
		[OriginalName("AudioSignal_DayNightSwitch_off")]
		DayNightSwitchOff = 300014,
		[OriginalName("AudioSignal_DaySettlement_on")]
		DaySettlementOn = 300015,
		[OriginalName("AudioSignal_DaySettlement_off")]
		DaySettlementOff = 300016,
		[OriginalName("AudioSignal_NightEntry_on")]
		NightEntryOn = 300017,
		[OriginalName("AudioSignal_NightEntry_off")]
		NightEntryOff = 300018,
		[OriginalName("AudioSignal_NightValidate_on")]
		NightValidateOn = 300019,
		[OriginalName("AudioSignal_NightValidate_off")]
		NightValidateOff = 300020,
		[OriginalName("AudioSignal_NightArrangement_on")]
		NightArrangementOn = 300021,
		[OriginalName("AudioSignal_NightArrangement_off")]
		NightArrangementOff = 300022,
		[OriginalName("AudioSignal_OverPressure_on")]
		OverPressureOn = 300023,
		[OriginalName("AudioSignal_OverPressure_off")]
		OverPressureOff = 300024,
		[OriginalName("AudioSignal_NightExit_on")]
		NightExitOn = 300025,
		[OriginalName("AudioSignal_NightExit_off")]
		NightExitOff = 300026,
		[OriginalName("AudioSignal_NightSettlement_on")]
		NightSettlementOn = 300027,
		[OriginalName("AudioSignal_NightSettlement_off")]
		NightSettlementOff = 300028,
		[OriginalName("AudioSignal_MatchPrepare_on")]
		MatchPrepareOn = 300029,
		[OriginalName("AudioSignal_MatchPrepare_off")]
		MatchPrepareOff = 300030,
		[OriginalName("AudioSignal_Matching_on")]
		MatchingOn = 300031,
		[OriginalName("AudioSignal_Matching_off")]
		MatchingOff = 300032,
		[OriginalName("AudioSignal_MatchSettlement_on")]
		MatchSettlementOn = 300033,
		[OriginalName("AudioSignal_MatchSettlement_off")]
		MatchSettlementOff = 300034,
		[OriginalName("AudioSignal_MatchAfter_on")]
		MatchAfterOn = 300035,
		[OriginalName("AudioSignal_MatchAfter_off")]
		MatchAfterOff = 300036,
		[OriginalName("AudioSignal_ScriptEnd_on")]
		ScriptEndOn = 300037,
		[OriginalName("AudioSignal_ScriptEnd_off")]
		ScriptEndOff = 300038,
		[OriginalName("AudioSignal_ScriptSettlement_on")]
		ScriptSettlementOn = 300039,
		[OriginalName("AudioSignal_ScriptSettlement_off")]
		ScriptSettlementOff = 300040,
		[OriginalName("AudioSignal_BattlePreRoomShort_on")]
		BattlePreRoomShortOn = 500001,
		[OriginalName("AudioSignal_BattlePreRoomLong_on")]
		BattlePreRoomLongOn = 500002,
		[OriginalName("AudioSignal_BattleStart_on")]
		BattleStartOn = 500003,
		[OriginalName("AudioSignal_BattleRound_on")]
		BattleRoundOn = 500004,
		[OriginalName("AudioSignal_BattleRound_off")]
		BattleRoundOff = 500005,
		[OriginalName("AudioSignal_BattleExplosionPlayer_on")]
		BattleExplosionPlayerOn = 500006,
		[OriginalName("AudioSignal_BattleExplosionEnemy_on")]
		BattleExplosionEnemyOn = 500007,
		[OriginalName("AudioSignal_BattleSettlementBrutal_on")]
		BattleSettlementBrutalOn = 500008,
		[OriginalName("AudioSignal_BattleSettlementPeace_on")]
		BattleSettlementPeaceOn = 500009,
		[OriginalName("AudioSignal_BattleSettle_on")]
		BattleSettleOn = 500010,
		[OriginalName("AudioSignal_BattleFinsh_on")]
		BattleFinshOn = 500011,
		[OriginalName("AudioSignal_BattleRound2_on")]
		BattleRound2On = 500012,
		[OriginalName("AudioSignal_BattleRound3_on")]
		BattleRound3On = 500013,
		[OriginalName("AudioSignal_TrialPlaySettlementSuccess_on")]
		TrialPlaySettlementSuccessOn = 500014,
		[OriginalName("AudioSignal_TrialPlaySettlementFailure_on")]
		TrialPlaySettlementFailureOn = 500015,
		[OriginalName("AudioSignal_ArrangementPreBattle_on")]
		ArrangementPreBattleOn = 500016,
		[OriginalName("AudioSignal_ArrangementPreBattle_off")]
		ArrangementPreBattleOff = 500017,
		[OriginalName("AudioSignal_DayArrangementDepart_on")]
		DayArrangementDepartOn = 500018,
		[OriginalName("AudioSignal_CultivateLive01_on")]
		CultivateLive01On = 500019,
		[OriginalName("AudioSignal_CultivateLive02_on")]
		CultivateLive02On = 500020,
		[OriginalName("AudioSignal_CultivateLive03_on")]
		CultivateLive03On = 500021,
		[OriginalName("AudioSignal_CultivateTrain01_on")]
		CultivateTrain01On = 500022,
		[OriginalName("AudioSignal_CultivateTrain02_on")]
		CultivateTrain02On = 500023,
		[OriginalName("AudioSignal_CultivateTrain03_on")]
		CultivateTrain03On = 500024,
		[OriginalName("AudioSignal_CultivateTrain04_on")]
		CultivateTrain04On = 500025,
		[OriginalName("AudioSignal_CultivateTrain05_on")]
		CultivateTrain05On = 500026,
		[OriginalName("AudioSignal_CultivateRest01_on")]
		CultivateRest01On = 500027,
		[OriginalName("AudioSignal_CultivateHeal01_on")]
		CultivateHeal01On = 500028,
		[OriginalName("AudioSignal_CultivateHeal03_on")]
		CultivateHeal03On = 500029,
		[OriginalName("AudioSignal_CultivateHeal04_on")]
		CultivateHeal04On = 500030,
		[OriginalName("AudioSignal_CultivateStress01_on")]
		CultivateStress01On = 500031,
		[OriginalName("AudioSignal_CardNorm_on")]
		CardNormOn = 500032,
		[OriginalName("AudioSignal_PreInterface_on")]
		PreInterfaceOn = 600001,
		[OriginalName("AudioSignal_Interface_on")]
		InterfaceOn = 600002,
		[OriginalName("AudioSignal_WeatherSunny_on")]
		WeatherSunnyOn = 700001,
		[OriginalName("AudioSignal_WeatherRainy_on")]
		WeatherRainyOn = 700002,
		[OriginalName("AudioSignal_AmbWeatherSunny_on")]
		AmbWeatherSunnyOn = 700003,
		[OriginalName("AudioSignal_AmbWeatherRainy_on")]
		AmbWeatherRainyOn = 700004,
		[OriginalName("AudioSignal_AmbTimeDay_on")]
		AmbTimeDayOn = 700005,
		[OriginalName("AudioSignal_AmbTimeNight_on")]
		AmbTimeNightOn = 700006
	}
}
