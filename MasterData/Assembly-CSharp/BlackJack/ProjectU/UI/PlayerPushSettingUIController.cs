using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class PlayerPushSettingUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Detail", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_detailCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_bgCloseBtn;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Detail/PushGroup/GetButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_pushBtn;

	[AutoBind("./Detail/PushGroup/GetButton/Reward", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_pushReward;

	[AutoBind("./Detail/PushedGroup/RewardButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rewardBtn;

	[AutoBind("./Detail/PushedGroup/RewardButton", AutoBindAttribute.InitState.NotInit, false)]
	public UIGraphicGrayComponent m_greyComponent;

	[AutoBind("./Detail/PushedGroup/OkButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_okBtn;

	public UIProcess CreateUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_stateCtrl, "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(bool _1, bool _1)
	{
		if (!_1)
		{
			m_detailCtrl.SetToUIStateExtra("Push");
		}
		else if (_1 && !_1)
		{
			m_detailCtrl.SetToUIStateExtra("Pushed");
		}
		else if (_1)
		{
			m_detailCtrl.SetToUIStateExtra("GotGroup");
		}
		m_pushReward.SetActiveSafely(!_1);
	}
}
