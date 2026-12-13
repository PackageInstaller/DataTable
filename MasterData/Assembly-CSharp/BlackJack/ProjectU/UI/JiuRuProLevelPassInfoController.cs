using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class JiuRuProLevelPassInfoController : UIControllerBase
{
	private UserSummary m_userSummary;

	private UIItemList<JiuRuProLevelPassIconInfo> m_heroImgItems = new UIItemList<JiuRuProLevelPassIconInfo>();

	private PopWindowPositionAdjustComponent m_posComp;

	public Action<UserSummary, CharSimpleInfo> ActionOnPassHeroIconClick;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_state;

	[AutoBind("./AbyssTip/RectRoll/ViewPort/Content", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_heroImgItemsRoot;

	[AutoBind("./AbyssTip/RectRoll/ViewPort/Content/ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_heroImgItem;

	[AutoBind("./AbyssTip", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_panelRoot;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeButton;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_heroImgItems.Create(m_heroImgItemsRoot, m_heroImgItemsRoot.transform, m_heroImgItem, 5);
		m_posComp = m_panelRoot.GetOrAddComponent<PopWindowPositionAdjustComponent>();
		m_posComp.Init(new Vector2(1f, 0f));
		m_closeButton.onClick.RemoveListener(OnCloseButtonClick);
		m_closeButton.onClick.AddListener(OnCloseButtonClick);
	}

	public void Show(UserSummary _1, List<CharSimpleInfo> _1, GameObject _1)
	{
		m_userSummary = _1;
		m_state.SetToUIStateExtra("Show");
		m_heroImgItems.ClearItem();
		foreach (CharSimpleInfo item in _1)
		{
			JiuRuProLevelPassIconInfo jiuRuProLevelPassIconInfo = m_heroImgItems.CreateItem();
			jiuRuProLevelPassIconInfo.SetItemInfo(item);
			jiuRuProLevelPassIconInfo.ActionOnPassHeroIconClick = OnHeroIconClick;
		}
		m_posComp.AdjustPosition(_1);
	}

	public void Hide()
	{
		UIStateDesc currentUIState = m_state.GetCurrentUIState();
		if (currentUIState != null && currentUIState.StateName == "Show")
		{
			m_state.SetToUIStateExtra("Close");
		}
	}

	public bool IsShow()
	{
		UIStateDesc currentUIState = m_state.GetCurrentUIState();
		if (currentUIState != null)
		{
			return currentUIState.StateName == "Show";
		}
		return false;
	}

	private void OnHeroIconClick(CharSimpleInfo _1)
	{
		if (ActionOnPassHeroIconClick != null)
		{
			ActionOnPassHeroIconClick(m_userSummary, _1);
		}
	}

	private void OnCloseButtonClick()
	{
		Hide();
	}
}
