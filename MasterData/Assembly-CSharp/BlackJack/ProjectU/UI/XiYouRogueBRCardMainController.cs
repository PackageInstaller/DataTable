using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class XiYouRogueBRCardMainController : UIControllerBase
{
	public Action ActionOnCloseBtnClick;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_showTypeState;

	[AutoBind("./Root/SkipButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_skipBtn;

	[AutoBind("./Root/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBtn;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_backBtn.AddClickListener(OnCloseBtnClick);
		m_skipBtn.AddClickListener(OnCloseBtnClick);
	}

	public void ShowMainUI(bool p1)
	{
		m_showTypeState.SetToUIStateExtra(p1 ? "Show" : "Show1");
	}

	public void CloseUI(bool p1, Action p2 = null)
	{
		m_showTypeState.SetToUIStateExtra(p1 ? "Close" : "Close1", p2: false, p3: true, (bool flag) =>
		{
			if (flag && p2 != null)
			{
				p2();
			}
		});
	}

	private void OnCloseBtnClick()
	{
		if (ActionOnCloseBtnClick != null)
		{
			ActionOnCloseBtnClick();
		}
	}
}
