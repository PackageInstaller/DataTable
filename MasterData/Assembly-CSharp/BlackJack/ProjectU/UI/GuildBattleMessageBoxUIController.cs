using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildBattleMessageBoxUIController : UIControllerBase
{
	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBtn;

	[AutoBind("./Detail/TextGroup/Toggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_Toggle;

	[AutoBind("./Detail/TextGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_contentTxt;

	[AutoBind("./Detail/TextGroup/GetGroup", AutoBindAttribute.InitState.Active, false)]
	public Transform m_sweepGroup;

	[AutoBind("./Detail/TextGroup/GetGroup/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_sweepImg;

	[AutoBind("./Detail/TextGroup/GetGroup/QuantityText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_sweepCoinTxt;

	[AutoBind("./Detail/ButtonGroup/CancelButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_cancelBtn;

	[AutoBind("./Detail/ButtonGroup/SkipButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_okBtn;

	public bool IsToggleOn { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_Toggle.onValueChanged.AddListener(OnToggleValueChanged);
	}

	public UIProcess GetUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void RefreshView(int _1, string _1, bool _1)
	{
		if (_1)
		{
			m_Toggle.isOn = false;
		}
		m_contentTxt.text = _1;
		ConfigDataGuildBattlePveLevelInfo configDataGuildBattlePveLevelInfo = ConfigDataLoader.Instance.GetConfigDataGuildBattlePveLevelInfo(_1);
		m_sweepImg.sprite = AssetUtility.GetSprite(GuildBattleUtil.GetSweepCoinIconPath());
		m_sweepCoinTxt.text = configDataGuildBattlePveLevelInfo.SuccessAddSweepCount.ToString();
	}

	private void OnToggleValueChanged(bool _1)
	{
		IsToggleOn = _1;
	}
}
