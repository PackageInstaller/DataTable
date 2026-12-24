namespace VGame.Model
{
	public interface IScheduleDetailData
	{
		cfg.Cultivation.ECharacterScheduleType ScheduleType { get; }

		int ScheduleSubType { get; }

		int ScheduleID { get; }

		int Pressure { get; set; }

		List<CultivationScheduleRewardData> RewardList { get; set; }
	}
}
