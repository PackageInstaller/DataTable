namespace VGame.Model
{
	public class CultivationStartupData
	{
		public int ScriptID { get; set; }

		public List<MemoryCardBriefData> MemoryCards { get; set; }

		public int ChessBagID { get; set; }

		public List<ReflectionBagCardData> ChessCards { get; set; }

		public List<IPCharacterData> Characters { get; set; }

		public List<Item_AssistCardData> AssistCards { get; set; }

		public int Difficulty { get; set; }
	}
}
