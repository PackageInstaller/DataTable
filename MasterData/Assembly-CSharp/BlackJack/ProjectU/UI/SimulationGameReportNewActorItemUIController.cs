using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SimulationGameReportNewActorItemUIController : UIControllerBase
{
	[AutoBind("./HeadIconImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_headIconImage;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_text;

	public void UpdateItem(int p1)
	{
		ConfigDataSimulationGameActorInfo configDataSimulationGameActorInfo = ConfigDataLoader.Instance.GetConfigDataSimulationGameActorInfo(p1);
		if (configDataSimulationGameActorInfo != null)
		{
			m_headIconImage.SetSpriteSafely(UIUtility.GetPlayerSmallHeadIconImageName(configDataSimulationGameActorInfo.CharId));
			m_text.SetTextSafely(configDataSimulationGameActorInfo.Name ?? "");
		}
	}
}
