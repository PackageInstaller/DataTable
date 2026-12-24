namespace VGame.Model
{
	public interface ICultivationLogicStoryData
	{
		int InstanceID { get; set; }

		int LogicID { get; set; }

		bool Expanded { get; set; }

		bool Completed { get; set; }

		List<cfg.ip_character.IPCharacterEnum> Characters { get; set; }

		List<CultivationUnitStoryData> Stories { get; set; }
	}
}
