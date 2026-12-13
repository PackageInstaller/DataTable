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

	public void Show(AbysslChallengeLevelCompletedInfo _1, bool _1 = false)
	{
		List<CharSimpleInfo> list = (_1 ? _1.OldCompletedCharSimpleInfos.get_Item(_1.RankIndex) : _1.CompletedCharSimpleInfos);
		List<PlayerTeamBattleFormationInfo.ReInforceItem> list2 = (_1 ? _1.OldReInforceSkills.get_Item(_1.RankIndex) : _1.ReInforceSkills);
		Show(list, list2);
	}

	public void Show(List<CharSimpleInfo> _1, List<PlayerTeamBattleFormationInfo.ReInforceItem> _1)
	{
		m_state.SetToUIStateExtra("Show");
		m_heroImgItems.ClearItem();
		foreach (CharSimpleInfo item in _1)
		{
			AbyssChallengeLevelPassIconInfo abyssChallengeLevelPassIconInfo = m_heroImgItems.CreateItem();
			abyssChallengeLevelPassIconInfo.SetItemInfo(item.CharId);
			abyssChallengeLevelPassIconInfo.ActionOnPassHeroIconClick = OnHeroIconClick;
		}
		if (m_reinforceInfoCtrl != null)
		{
			if (!_1.IsNullOrEmpty())
			{
				m_reinforceInfoCtrl.Show(_1);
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

	private void OnHeroIconClick(int _1)
	{
		if (ActionOnPassHeroIconClick != null)
		{
			ActionOnPassHeroIconClick(_1);
		}
	}
}
