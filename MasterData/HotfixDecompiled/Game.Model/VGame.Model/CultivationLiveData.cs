namespace VGame.Model
{
	public class CultivationLiveData : IScheduleDetailData
	{
		public string Name;

		public cfg.Cultivation.ELiveRandomType RandomType;

		public int RemainingDays;

		public Dictionary<int, int> RequiredSpecialities;

		public string LiveIcon;

		public EnumCultivateLiveOriginType OriginType;

		public cfg.Cultivation.ECharacterScheduleType ScheduleType => (cfg.Cultivation.ECharacterScheduleType)2;

		public int ScheduleSubType { get; set; }

		public int ScheduleID { get; set; }

		public int Pressure { get; set; }

		public List<CultivationScheduleRewardData> RewardList { get; set; }

		public List<ItemData> PreviewCards { get; set; }
	}
}
