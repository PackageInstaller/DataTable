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

	public void ShowMainUI(bool _1)
	{
		m_showTypeState.SetToUIStateExtra(_1 ? "Show" : "Show1");
	}

	public void CloseUI(bool _1, Action _1 = null)
	{
		m_showTypeState.SetToUIStateExtra(_1 ? "Close" : "Close1", _1: false, _1: true, (bool flag) =>
		{
			if (flag && _1 != null)
			{
				_1();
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
