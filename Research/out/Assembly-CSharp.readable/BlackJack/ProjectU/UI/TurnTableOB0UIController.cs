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

	public void UpdateValueText(int p1)
	{
		m_freeText.SetActiveSafely(p1 <= 0);
		m_titleText.SetActiveSafely(p1 != int.MaxValue);
		m_titleOver.SetActiveSafely(p1 == int.MaxValue);
		m_valueTxt.transform.parent.SetActiveSafely(p1 > 0 && p1 != int.MaxValue);
		m_valueTxt.text = p1.ToString();
	}

	public UIProcess CreateUIProcess(string p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_stateCtrl, p1, p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}
}
