namespace VGame.Model
{
	public class CultivationOptionalLogicStoryData : ICultivationLogicStoryData
	{
		public int InstanceID { get; set; }

		public int LogicID { get; set; }

		public bool Expanded { get; set; }

		public bool Completed { get; set; }

		public List<cfg.ip_character.IPCharacterEnum> Characters { get; set; }

		public List<CultivationUnitStoryData> Stories { get; set; }
	}
}
