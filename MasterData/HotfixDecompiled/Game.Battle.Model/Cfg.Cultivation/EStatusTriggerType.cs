namespace Cfg.Cultivation
{
	public enum EStatusTriggerType
	{
		[OriginalName("EStatusTriggerType_EMPTY_PLACEHOLDER")]
		EmptyPlaceholder,
		[OriginalName("EStatusTriggerType_OnStage")]
		OnStage,
		[OriginalName("EStatusTriggerType_OnPressureChanged")]
		OnPressureChanged,
		[OriginalName("EStatusTriggerType_OnTeammateRelationChanged")]
		OnTeammateRelationChanged,
		[OriginalName("EStatusTriggerType_OnTeamLeaderRelationChanged")]
		OnTeamLeaderRelationChanged,
		[OriginalName("EStatusTriggerType_OnStatusAcquired")]
		OnStatusAcquired,
		[OriginalName("EStatusTriggerType_OnTeamStatusChanged")]
		OnTeamStatusChanged,
		[OriginalName("EStatusTriggerType_OnScheduleResult")]
		OnScheduleResult,
		[OriginalName("EStatusTriggerType_OnBattleResult")]
		OnBattleResult,
		[OriginalName("EStatusTriggerType_OnStoryComplete")]
		OnStoryComplete
	}
}
