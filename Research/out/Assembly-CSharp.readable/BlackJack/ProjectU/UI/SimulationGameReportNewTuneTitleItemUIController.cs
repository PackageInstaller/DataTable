using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SimulationGameReportNewTuneTitleItemUIController : UIControllerBase
{
	[AutoBind("./ItemIcon", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_itemIcon;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_text;

	public void UpdateItem(int p1)
	{
		ConfigDataSimulationGameTuneTitleInfo configDataSimulationGameTuneTitleInfo = ConfigDataLoader.Instance.GetConfigDataSimulationGameTuneTitleInfo(p1);
		if (configDataSimulationGameTuneTitleInfo != null)
		{
			if (m_itemIcon != null && configDataSimulationGameTuneTitleInfo.Icon != "")
			{
				m_itemIcon.sprite = AssetUtility.GetSprite(configDataSimulationGameTuneTitleInfo.Icon);
			}
			if (m_text != null)
			{
				m_text.SetTextSafely(configDataSimulationGameTuneTitleInfo.Name);
			}
		}
	}
}
