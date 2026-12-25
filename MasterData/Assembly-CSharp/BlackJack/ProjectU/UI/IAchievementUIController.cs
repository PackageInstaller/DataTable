using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;

namespace BlackJack.ProjectU.UI;

public interface IAchievementUIController
{
	void UpdateView(ConfigDataBattleSceneInfo p1, List<int> p2 = null, bool p3 = true, bool p4 = false, BattleType p5 = BattleType.BattleType_None, BattleResultDataCollection p6 = null);

	void SkipPlay();
}
