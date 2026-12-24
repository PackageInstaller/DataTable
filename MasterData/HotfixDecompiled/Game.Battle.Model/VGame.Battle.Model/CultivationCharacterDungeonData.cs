namespace VGame.Battle.Model
{
	public class CultivationCharacterDungeonData
	{
		public cfg.ip_character.IPCharacterEnum CharacterIP;

		public bool LeftTeam;

		public int? UncooperativeDays;

		public List<CultivationStatusDungeonData> Statuses;

		public Dictionary<int, cfg.Cultivation.ERelationGradeType> RelationToCharacters;
	}
}
