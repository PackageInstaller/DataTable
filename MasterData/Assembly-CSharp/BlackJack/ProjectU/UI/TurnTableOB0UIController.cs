using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TurnTableOB0UIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_bgBtn;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Detail/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_confirmBtn;

	[AutoBind("./Detail/ConfirmButton/IconImage/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valueTxt;

	[AutoBind("./Detail/ConfirmButton/Free", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_freeText;

	[AutoBind("./Detail/ConfirmButton/TitleOver", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleOver;

	[AutoBind("./Detail/ConfirmButton/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./Detail/RewardRuleButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_explainButton;

	[AutoBind("./Detail/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemGroup;

	public void UpdateValueText(int _1)
	{
		m_freeText.SetActiveSafely(_1 <= 0);
		m_titleText.SetActiveSafely(_1 != int.MaxValue);
		m_titleOver.SetActiveSafely(_1 == int.MaxValue);
		m_valueTxt.transform.parent.SetActiveSafely(_1 > 0 && _1 != int.MaxValue);
		m_valueTxt.text = _1.ToString();
	}

	public UIProcess CreateUIProcess(string _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_stateCtrl, _1, false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}
}
