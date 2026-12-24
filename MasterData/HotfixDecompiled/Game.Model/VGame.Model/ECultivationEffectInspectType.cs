namespace VGame.Model
{
	[Flags]
	public enum ECultivationEffectInspectType
	{
		None = 0,
		ScheduleRewardBonus = 1,
		SchedulePressureBonus = 2,
		LiveExtraCondition = 4,
		NightChatPressureBonus = 8
	}
}
