namespace VGame.Model
{
	public class PVPIPCharacterData
	{
		public cfg.ip_character.IPCharacterEnum IP { get; set; }

		public int AttributePoint { get; set; }

		public Dictionary<int, int> Attributes { get; set; }

		public int BattleCharacterID { get; set; }

		public List<PVPBattleCharacterData> BattleCharacters { get; set; }
	}
}
