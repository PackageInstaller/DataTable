using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public interface IInnerUpgradeItemUIController
{
	void CloseUnitInfo();

	void OpenUnitInfo(int p1 = 0);

	void GetActiveEffects(List<UIPlayingEffectInfo> p1, bool p2 = true);

	void GetOpenEffects(List<UIPlayingEffectInfo> p1, bool p2 = true);
}
