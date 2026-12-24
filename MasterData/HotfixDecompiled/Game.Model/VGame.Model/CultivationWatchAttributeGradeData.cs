namespace VGame.Model
{
	public class CultivationWatchAttributeGradeData : ICultivationWatchItemData
	{
		public cfg.ip_character.IPCharacterEnum IP;

		public int StoryCharacterID;

		public cfg.Cultivation.EAttributeType AttributeType;

		public cfg.Cultivation.EAttributeGradeType PrevGradeType;

		public cfg.Cultivation.EAttributeGradeType NextGradeType;

		public ECultivationWatchItemType Type => (ECultivationWatchItemType)(1);

		public bool GreatSuccess { get; set; }
	}
}
