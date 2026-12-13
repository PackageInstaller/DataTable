namespace BlackJack.ProjectU.Common;

public static class UserSummaryExtensions
{
	public static FormationPlayerInfo _0024leb(this UserSummary _1)
	{
		return new FormationPlayerInfo
		{
			HeadIcon = _1.HeadIcon,
			Level = _1.Level,
			Name = _1.Name,
			UserId = _1.UserId,
			EquipTitleId = _1.EquipTitleId,
			BattleShowIcon = _1.BattleShowIcon
		};
	}
}
