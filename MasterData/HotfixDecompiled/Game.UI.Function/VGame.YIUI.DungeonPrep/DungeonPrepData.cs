namespace VGame.YIUI.DungeonPrep
{
	public sealed class DungeonPrepData
	{
		public List<IPCharacterData> Characters;

		public List<MemoryCardBriefData> MemoryCards;

		public ReflectionBagData ChessBag;

		public List<ReflectionBagCardData> ChessCards;

		public List<Item_AssistCardData> AssistCards;

		public List<Item_AssistCardData> SkillAssistCards;

		public int Difficulty;

		public int TeamID;
	}
}
