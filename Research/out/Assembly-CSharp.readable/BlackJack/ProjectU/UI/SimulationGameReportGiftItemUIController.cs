using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SimulationGameReportGiftItemUIController : UIControllerBase
{
	[AutoBind("./HeadIconImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_headIconImage;

	[AutoBind("./ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_valueText;

	[AutoBind("./DialogText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_dialogText;

	public void UpdateItem(int p1, int p2)
	{
		ConfigDataSimulationGameGiftHeadInfo configDataSimulationGameGiftHeadInfo = ConfigDataLoader.Instance.GetConfigDataSimulationGameGiftHeadInfo(p1);
		if (m_headIconImage != null && configDataSimulationGameGiftHeadInfo != null && configDataSimulationGameGiftHeadInfo.HeadIcon != "")
		{
			m_headIconImage.sprite = AssetUtility.GetSprite(configDataSimulationGameGiftHeadInfo.HeadIcon);
		}
		m_valueText.SetTextSafely($"{p2}");
		if (configDataSimulationGameGiftHeadInfo != null)
		{
			m_dialogText.SetTextSafely(configDataSimulationGameGiftHeadInfo.SayInfo);
		}
	}
}
