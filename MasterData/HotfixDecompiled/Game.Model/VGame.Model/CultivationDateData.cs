namespace VGame.Model
{
	public class CultivationDateData : IScheduleDetailData
	{
		public cfg.Cultivation.ECharacterScheduleType ScheduleType => (cfg.Cultivation.ECharacterScheduleType)16;

		public int ScheduleSubType => ((CultivationDateData)(this)).ScheduleID;

		public int ScheduleID { get; set; }

		public int Pressure { get; set; }

		public List<CultivationScheduleRewardData> RewardList { get; set; }
	}
}
