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

	public void Set(PlayerTeamBattleFormationInfo p1, BattleRecord p2, int p3)
	{
		FormationPlayerInfo playerInfo = p1.m_playerInfo;
		userId = playerInfo.UserId;
		headIcon = playerInfo.HeadIcon;
		battleShowIcon = playerInfo.BattleShowIcon;
		level = playerInfo.Level;
		name = playerInfo.Name;
		isWin = p2._0024hfb(userId);
		winCount = p3;
	}
}
