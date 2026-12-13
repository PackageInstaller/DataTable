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

	public void Set(FormationPlayerInfo _1, BattleRecord _1, int _1)
	{
		userId = _1.UserId;
		headIcon = _1.HeadIcon;
		battleShowIcon = _1.BattleShowIcon;
		level = _1.Level;
		name = _1.Name;
		isWin = _1._0024Zeb(userId);
		damage = _1;
	}
}
