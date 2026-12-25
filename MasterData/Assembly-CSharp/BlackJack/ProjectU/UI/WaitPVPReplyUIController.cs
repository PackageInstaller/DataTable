using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class WaitPVPReplyUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Detail/ButtonGroup/CancelButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_cancelButton;

	[AutoBind("./Detail/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	public event Action EventOnCancel;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_cancelButton.onClick.AddListener(OnCancelButtonClick);
	}

	public UIProcess CreateUIProcess(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(UserSummary p1, BattleType p2)
	{
	}

	private void OnCancelButtonClick()
	{
		if (EventOnCancel != null)
		{
			EventOnCancel();
		}
	}
}
