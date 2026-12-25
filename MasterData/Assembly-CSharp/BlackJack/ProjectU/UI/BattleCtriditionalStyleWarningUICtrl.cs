using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleCtriditionalStyleWarningUICtrl : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/TitleText/TextShu", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_numberTxt;

	public UIProcess CreateUIProcess(bool p1, bool p2 = false)
	{
		CommonUIStateController mainStateCtrl = m_mainStateCtrl;
		string p3;
		if (p1)
		{
			p3 = (p2 ? "Show2" : "Show1");
		}
		else
		{
			p3 = "Close";
		}
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(mainStateCtrl, p3);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void UpdateView(int p1)
	{
		m_numberTxt.SetTextSafely(p1);
	}
}
