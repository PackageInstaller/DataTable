using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

internal class SoulAbyssLevelPassInfoController : UIControllerBase
{
	private SoulAbyssReinforceInfoCtrl m_reinforceInfoCtrl;

	private UIItemList<AbyssChallengeLevelPassIconInfo> m_heroImgItems = new UIItemList<AbyssChallengeLevelPassIconInfo>();

	public Action<int> ActionOnPassHeroIconClick;

	[AutoBind("./YuanxiTip", AutoBindAttribute.InitState.Inactive, true)]
	private GameObject m_reinforceGo;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_state;

	[AutoBind("./RectRoll/ViewPort/Content", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_heroImgItemsRoot;

	[AutoBind("./RectRoll/ViewPort/Content/ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_heroImgItem;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_heroImgItems.Create(m_heroImgItemsRoot, m_heroImgItemsRoot.transform, m_heroImgItem, 5);
		if (m_reinforceGo != null)
		{
			m_reinforceInfoCtrl = m_reinforceGo.AddPrefabController<SoulAbyssReinforceInfoCtrl>();
		}
	}

	public void Show(AbysslChallengeLevelCompletedInfo p1, bool p2 = false)
	{
		List<CharSimpleInfo> p3 = (p2 ? p1.OldCompletedCharSimpleInfos.get_Item(p1.RankIndex) : p1.CompletedCharSimpleInfos);
		List<PlayerTeamBattleFormationInfo.ReInforceItem> p4 = (p2 ? p1.OldReInforceSkills.get_Item(p1.RankIndex) : p1.ReInforceSkills);
		Show(p3, p4);
	}

	public void Show(List<CharSimpleInfo> p1, List<PlayerTeamBattleFormationInfo.ReInforceItem> p2)
	{
		m_state.SetToUIStateExtra("Show");
		m_heroImgItems.ClearItem();
		foreach (CharSimpleInfo item in p1)
		{
			AbyssChallengeLevelPassIconInfo abyssChallengeLevelPassIconInfo = m_heroImgItems.CreateItem();
			abyssChallengeLevelPassIconInfo.SetItemInfo(item.CharId);
			abyssChallengeLevelPassIconInfo.ActionOnPassHeroIconClick = OnHeroIconClick;
		}
		if (m_reinforceInfoCtrl != null)
		{
			if (!p2.IsNullOrEmpty())
			{
				m_reinforceInfoCtrl.Show(p2);
			}
			else
			{
				m_reinforceInfoCtrl.Hide();
			}
		}
	}

	public void Hide()
	{
		UIStateDesc currentUIState = m_state.GetCurrentUIState();
		if (currentUIState != null && currentUIState.StateName == "Show")
		{
			m_state.SetToUIStateExtra("Close");
		}
		if (m_reinforceInfoCtrl != null)
		{
			m_reinforceInfoCtrl.Hide();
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

	private void OnHeroIconClick(int p1)
	{
		if (ActionOnPassHeroIconClick != null)
		{
			ActionOnPassHeroIconClick(p1);
		}
	}
}
