using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HomeXianSetUIController : UIControllerBase
{
	private StateToggleGroup m_toggleGroup = new StateToggleGroup();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_backButton;

	[AutoBind("./ButtonGroup/Button1", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleStateBtnUIController m_button1;

	[AutoBind("./ButtonGroup/Button2", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleStateBtnUIController m_button2;

	[AutoBind("./ButtonGroup/Button3", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleStateBtnUIController m_button3;

	[AutoBind("./ButtonGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text1;

	[AutoBind("./ButtonGroup/Text2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text2;

	[AutoBind("./ButtonGroup/Text3", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text3;

	public UIProcess CreateUIProcess(bool _1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void ShowPanel()
	{
		m_toggleGroup._0024SSb(LocalUserConfig.Instance.Data.m_homeSettingIndex, true, false);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_toggleGroup.actionOnSelectionChanged = ActionOnModeChanged;
		m_toggleGroup._0024USb(m_button1);
		m_button1._0024xSb(0);
		m_toggleGroup._0024USb(m_button2);
		m_button2._0024xSb(1);
		m_toggleGroup._0024USb(m_button3);
		m_button3._0024xSb(2);
	}

	private void ActionOnModeChanged(ToggleStateBtnUIController _1)
	{
		int homeSettingIndex = (int)_1._0024XSb();
		LocalUserConfig.Instance.Data.m_homeSettingIndex = homeSettingIndex;
		LocalUserConfig.Instance.Save();
	}
}
