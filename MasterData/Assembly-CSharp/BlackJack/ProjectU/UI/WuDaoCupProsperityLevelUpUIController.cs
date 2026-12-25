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

	public UIProcess CreateUIProcess(bool p1)
	{
		if (m_mainStateCtrl == null)
		{
			return null;
		}
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdatePanel(int p1, int p2)
	{
		SetProsperityState(m_beforeStateCtrl, p1);
		SetProsperityState(m_afterStateCtrl, p2);
	}

	private void SetProsperityState(CommonUIStateController p1, int p2)
	{
		if (!(p1 == null))
		{
			int num = p2;
			if (num <= 0)
			{
				num = 1;
			}
			if (num > 6)
			{
				num = 6;
			}
			p1.SetToUIStateExtra($"Title_{num:00}", p2: true);
		}
	}
}
