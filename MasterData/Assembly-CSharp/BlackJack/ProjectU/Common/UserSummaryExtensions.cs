namespace BlackJack.ProjectU.Common;

public static class UserSummaryExtensions
{
	public static FormationPlayerInfo _0024sEb(this UserSummary p1)
	{
		return new FormationPlayerInfo
		{
			HeadIcon = p1.HeadIcon,
			Level = p1.Level,
			Name = p1.Name,
			UserId = p1.UserId,
			EquipTitleId = p1.EquipTitleId,
			BattleShowIcon = p1.BattleShowIcon
		};
	}
}
