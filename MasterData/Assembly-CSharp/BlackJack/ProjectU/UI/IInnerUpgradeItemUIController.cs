using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public interface IInnerUpgradeItemUIController
{
	void CloseUnitInfo();

	void OpenUnitInfo(int _1 = 0);

	void GetActiveEffects(List<UIPlayingEffectInfo> _1, bool _1 = true);

	void GetOpenEffects(List<UIPlayingEffectInfo> _1, bool _1 = true);
}
