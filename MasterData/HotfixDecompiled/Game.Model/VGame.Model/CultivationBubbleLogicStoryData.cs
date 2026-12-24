namespace VGame.Model
{
	public class CultivationBubbleLogicStoryData : ICultivationLogicStoryData, ICultivationCharacterOwnedLogicTag, ICultivationBubbleTag
	{
		public int TextID;

		public string IconPath;

		public int EmojiID;

		public int InstanceID { get; set; }

		public int LogicID { get; set; }

		public bool Expanded { get; set; }

		public bool Completed { get; set; }

		public List<cfg.ip_character.IPCharacterEnum> Characters { get; set; }

		public List<CultivationUnitStoryData> Stories { get; set; }

		public cfg.ip_character.IPCharacterEnum Owner { get; set; }

		public cfg.Cultivation.EBubbleType BubbleType { get; set; }
	}
}
