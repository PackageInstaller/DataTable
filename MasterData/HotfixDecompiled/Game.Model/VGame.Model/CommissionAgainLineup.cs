namespace VGame.Model
{
	public class CommissionAgainLineup
	{
		public int ScriptId { get; set; }

		public int Difficulty { get; set; }

		public List<int> AssistCardIds { get; set; } = new List<int>();

		public List<long> MemoryCardIds { get; set; } = new List<long>();

		public List<cfg.ip_character.IPCharacterEnum> CharacterIpIds { get; set; } = new List<cfg.ip_character.IPCharacterEnum>();

		public int ChessBagId { get; set; }

		public List<int> ChessCardIds { get; set; } = new List<int>();
	}
}
