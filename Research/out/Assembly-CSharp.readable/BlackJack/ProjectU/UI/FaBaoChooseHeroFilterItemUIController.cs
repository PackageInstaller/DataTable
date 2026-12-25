using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class FaBaoChooseHeroFilterItemUIController : UIControllerBase
{
	public Action<CareerType> EventOnClick;

	public CareerType careerType;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_itemBtn;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_itemBtn", OnItemBtnClick);
	}

	public override void Clear()
	{
		base.Clear();
		EventOnClick = null;
	}

	public void Refresh(bool p1)
	{
		m_rootStateCtrl.SetToUIStateExtra(p1 ? "Select" : "Common", p2: true, p3: false);
	}

	private void OnItemBtnClick(UIControllerBase p1)
	{
		if (EventOnClick != null)
		{
			EventOnClick(careerType);
		}
	}
}
