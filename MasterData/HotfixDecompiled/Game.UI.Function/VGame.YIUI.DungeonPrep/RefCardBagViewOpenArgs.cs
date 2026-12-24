namespace VGame.YIUI.DungeonPrep
{
	public sealed class RefCardBagViewOpenArgs
	{
		public Action<ReflectionBagData, List<ReflectionBagCardData>> OnCardsChanged;

		public bool Editable;

		public ReflectionBagData Bag;

		public List<ReflectionBagCardData> SelectedCards;

		public List<ReflectionBagData> BagList;

		public int MaxPoint;
	}
}
