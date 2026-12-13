using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class WuDaoCupProsperityLevelUpUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./BGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBGButton;

	[AutoBind("./Detail/Root/Level/Before", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_beforeStateCtrl;

	[AutoBind("./Detail/Root/Level/After", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_afterStateCtrl;

	public UIProcess CreateUIProcess(bool _1)
	{
		if (m_mainStateCtrl == null)
		{
			return null;
		}
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdatePanel(int _1, int _1)
	{
		SetProsperityState(m_beforeStateCtrl, _1);
		SetProsperityState(m_afterStateCtrl, _1);
	}

	private void SetProsperityState(CommonUIStateController _1, int _1)
	{
		if (!(_1 == null))
		{
			int num = _1;
			if (num <= 0)
			{
				num = 1;
			}
			if (num > 6)
			{
				num = 6;
			}
			_1.SetToUIStateExtra($"Title_{num:00}", true);
		}
	}
}
