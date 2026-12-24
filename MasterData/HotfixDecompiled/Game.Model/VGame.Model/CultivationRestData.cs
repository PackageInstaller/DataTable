namespace VGame.Model
{
	public class CultivationRestData : IScheduleDetailData
	{
		public cfg.Cultivation.ECharacterScheduleType ScheduleType => (cfg.Cultivation.ECharacterScheduleType)8;

		public int ScheduleSubType => ((CultivationRestData)(this)).ScheduleID;

		public int ScheduleID { get; set; }

		public int Pressure { get; set; }

		public List<CultivationScheduleRewardData> RewardList { get; set; }
	}
}
