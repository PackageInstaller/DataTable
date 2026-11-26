using System.Collections.Generic;

namespace Lens.Gameplay.UI;

public class TempNestCoopTeamInfo
{
	public int teamId;

	public int levelId;

	public List<int> playerIdList = new List<int> { 1, 2, 3 };

	public int leaderPlayerId = 1;
}
