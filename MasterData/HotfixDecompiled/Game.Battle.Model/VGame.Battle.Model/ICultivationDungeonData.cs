namespace VGame.Battle.Model
{
	public interface ICultivationDungeonData : ISystemAdditionalDungeonData
	{
		int MatchRegionTextID { get; }

		int MatchNameTextID { get; }

		bool IsAllMatchConditionAchieved { get; }

		Dictionary<int, CultivationCharacterDungeonData> Characters { get; set; }
	}
}
