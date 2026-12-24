namespace VGame.YIUI.AssistCard
{
	public class AssistCardPanelOpenArgs
	{
		public List<int> CardIds;

		public AssistCardPanelMode Mode;

		public List<Item_AssistCardData> SelectedCards;

		public Action<List<Item_AssistCardData>> OnComplete;
	}
}
