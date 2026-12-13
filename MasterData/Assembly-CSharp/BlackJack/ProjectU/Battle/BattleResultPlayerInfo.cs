using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public class BattleResultPlayerInfo
{
	public string name;

	public string userId;

	public int level;

	public long headIcon;

	public long battleShowIcon;

	public bool isWin;

	public int winCount;

	public void Set(PlayerTeamBattleFormationInfo _1, BattleRecord _1, int _1)
	{
		FormationPlayerInfo playerInfo = _1.m_playerInfo;
		userId = playerInfo.UserId;
		headIcon = playerInfo.HeadIcon;
		battleShowIcon = playerInfo.BattleShowIcon;
		level = playerInfo.Level;
		name = playerInfo.Name;
		isWin = _1._0024Zeb(userId);
		winCount = _1;
	}
}
