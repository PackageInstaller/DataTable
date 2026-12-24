namespace VGame.Model
{
	public class CultivationTrainingData : IScheduleDetailData
	{
		public EnumCultivateTrainOriginType OriginType;

		public cfg.Cultivation.ECharacterScheduleType ScheduleType => (cfg.Cultivation.ECharacterScheduleType)(4);

		public int ScheduleSubType { get; set; }

		public int ScheduleID { get; set; }

		public int Pressure { get; set; }

		public List<CultivationScheduleRewardData> RewardList { get; set; }
	}
}
