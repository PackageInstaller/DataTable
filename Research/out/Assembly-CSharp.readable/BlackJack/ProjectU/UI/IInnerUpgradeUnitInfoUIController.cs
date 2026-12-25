using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public interface IInnerUpgradeUnitInfoUIController
{
	void UpdateView(int p1, ConfigDataInnerPowerUnitInfo p2, bool p3 = true, int p4 = 0);

	void Close();
}
