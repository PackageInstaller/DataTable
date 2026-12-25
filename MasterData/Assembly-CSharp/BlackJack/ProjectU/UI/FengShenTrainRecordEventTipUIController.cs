using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FengShenTrainRecordEventTipUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateController;

	[AutoBind("./Detail/EventGroup1/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./Detail/ClickButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	public void UpdatePanel(int p1)
	{
		ConfigDataFengShenTrainingInstructionInfo configDataFengShenTrainingInstructionInfo = ConfigDataLoader.Instance.GetConfigDataFengShenTrainingInstructionInfo(p1);
		m_titleText.SetTextSafely(configDataFengShenTrainingInstructionInfo.Name);
	}

	public void ShowOrClosePanel(bool p1, bool p2)
	{
		m_stateController.SetToUIStateExtra(p1 ? "Show" : "Close", p2);
	}

	public bool IsShowing()
	{
		return m_stateController.CheckCurrentUIStatePlaying("Show");
	}
}
