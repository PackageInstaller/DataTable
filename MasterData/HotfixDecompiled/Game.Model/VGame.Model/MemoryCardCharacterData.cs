namespace VGame.Model
{
	public class MemoryCardCharacterData
	{
		public cfg.ip_character.IPCharacterEnum IP { get; set; }

		public bool IsLeader { get; set; }

		public int StarLevel { get; set; }

		public Dictionary<int, int> Attributes { get; set; }

		public List<BattleCharacterData> BattleCharacters { get; set; }
	}
}
