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

	public void UpdatePanel(int _1)
	{
		ConfigDataFengShenTrainingInstructionInfo configDataFengShenTrainingInstructionInfo = ConfigDataLoader.Instance.GetConfigDataFengShenTrainingInstructionInfo(_1);
		m_titleText.SetTextSafely(configDataFengShenTrainingInstructionInfo.Name);
	}

	public void ShowOrClosePanel(bool _1, bool _1)
	{
		m_stateController.SetToUIStateExtra(_1 ? "Show" : "Close", _1);
	}

	public bool IsShowing()
	{
		return m_stateController.CheckCurrentUIStatePlaying("Show");
	}
}
