namespace VGame.Model
{
	public class CommissionOccupiedData
	{
		public List<int> OccupiedAssistCardIds { get; set; } = new List<int>();

		public List<long> OccupiedMemoryCardIds { get; set; } = new List<long>();

		public int OccupiedChessBagId { get; set; }

		public List<int> OccupiedChessCardIds { get; set; } = new List<int>();

		public List<cfg.ip_character.IPCharacterEnum> OccupiedCharacterIpIds { get; set; } = new List<cfg.ip_character.IPCharacterEnum>();
	}
}
