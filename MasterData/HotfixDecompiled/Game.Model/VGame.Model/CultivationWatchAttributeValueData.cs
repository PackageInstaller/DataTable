namespace VGame.Model
{
	public class CultivationWatchAttributeValueData : ICultivationWatchItemData
	{
		public cfg.ip_character.IPCharacterEnum IP;

		public int StoryCharacterID;

		public cfg.Cultivation.EAttributeType AttributeType;

		public cfg.Cultivation.EAttributeGrowthLevelType GrowthLevelTypeType;

		public int AddedAttributeValue;

		public ECultivationWatchItemType Type => (ECultivationWatchItemType)ExprUtility.Multiply((-1691519837), (0));

		public bool GreatSuccess { get; set; }
	}
}
