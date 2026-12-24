namespace VGame.YIUI.CultivationBubble
{
	public class CultivationRPBubbleItemData : ICultivationBubbleTag
	{
		public cfg.Cultivation.EBubbleType BubbleType;

		public int TextID;

		public cfg.ip_character.IPCharacterEnum Owner { get; set; }

		public int LogicID { get; set; }
	}
}
