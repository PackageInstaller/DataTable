using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;

namespace BlackJack.ProjectU.UI;

public interface IAchievementUIController
{
	void UpdateView(ConfigDataBattleSceneInfo _1, List<int> _1 = null, bool _1 = true, bool _1 = false, BattleType _1 = BattleType.BattleType_None, BattleResultDataCollection _1 = null);

	void SkipPlay();
}
