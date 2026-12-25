using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class PlayerCardHeroSettingItemUI : UIControllerBase
{
	public CharacterShowSwitchType m_characterShowSwitchType;

	public bool m_isShow;

	[AutoBind("./OpenToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_openToggle;

	[AutoBind("./CloseToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeToggle;

	public event Action<PlayerCardHeroSettingItemUI, bool> EventOnToggleClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_openToggle.OnClick.AddListener(() =>
		{
			if (EventOnToggleClick != null)
			{
				EventOnToggleClick(this, arg2: true);
			}
		});
		m_closeToggle.OnClick.AddListener(() =>
		{
			if (EventOnToggleClick != null)
			{
				EventOnToggleClick(this, arg2: false);
			}
		});
	}

	public void SetShowSwitchType(CharacterShowSwitchType p1)
	{
		m_characterShowSwitchType = p1;
	}

	public void SetIsShow(bool p1)
	{
		m_openToggle.GetComponent<CommonUIStateController>().SetToUIStateExtra(p1 ? "Select" : "Unselect");
		m_closeToggle.GetComponent<CommonUIStateController>().SetToUIStateExtra((!p1) ? "Select" : "Unselect");
		m_isShow = p1;
	}

	public void RefreshShowUIBySwitchSetting()
	{
		bool isShow = GameStaticVar.gamePlayer._0024aKD(m_characterShowSwitchType);
		SetIsShow(isShow);
	}
}
