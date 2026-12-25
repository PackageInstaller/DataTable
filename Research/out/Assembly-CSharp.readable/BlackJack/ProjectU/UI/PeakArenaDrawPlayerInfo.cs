using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class PeakArenaDrawPlayerInfo
{
	public string name;

	public string userId;

	public int level;

	public long headIcon;

	public long battleShowIcon;

	public bool isWin;

	public int damage;

	public void Set(FormationPlayerInfo p1, BattleRecord p2, int p3)
	{
		userId = p1.UserId;
		headIcon = p1.HeadIcon;
		battleShowIcon = p1.BattleShowIcon;
		level = p1.Level;
		name = p1.Name;
		isWin = p2._0024hfb(userId);
		damage = p3;
	}
}
