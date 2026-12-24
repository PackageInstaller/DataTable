namespace VGame.YIUI.DungeonPrep
{
	public sealed class RecordViewOpenArgs
	{
		public Action<List<MemoryCardBriefData>> OnCardsChanged;

		public bool Editable;

		public List<RecordSlotRule> SlotRules;

		public List<MemoryCardBriefData> Cards;
	}
}
