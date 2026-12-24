namespace VGame.Model
{
	public class CultivationStageLogicStoryData : ICultivationLogicStoryData
	{
		public bool IsScheduleWatch;

		public cfg.Cultivation.ECharacterScheduleType ScheduleType;

		public int InstanceID { get; set; }

		public int LogicID { get; set; }

		public bool Expanded { get; set; }

		public bool Completed { get; set; }

		public List<cfg.ip_character.IPCharacterEnum> Characters { get; set; }

		public List<CultivationUnitStoryData> Stories { get; set; }
	}
}
