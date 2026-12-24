namespace VGame.YIUI.DungeonPrep
{
	public sealed class AssistSkillViewOpenArgs
	{
		public Action<List<Item_AssistCardData>> OnCardsChanged;

		public bool Editable;

		public List<Item_AssistCardData> Cards;

		public System.Action OnFixedCardClick;
	}
}
