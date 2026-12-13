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

	public UIProcess CreateUIProcess(bool _1, bool _1 = false)
	{
		CommonUIStateController mainStateCtrl = m_mainStateCtrl;
		string text;
		if (_1)
		{
			text = (_1 ? "Show2" : "Show1");
		}
		else
		{
			text = "Close";
		}
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(mainStateCtrl, text);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void UpdateView(int _1)
	{
		m_numberTxt.SetTextSafely(_1);
	}
}
