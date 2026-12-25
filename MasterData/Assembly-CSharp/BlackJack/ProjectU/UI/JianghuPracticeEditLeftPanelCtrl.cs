using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class JianghuPracticeEditLeftPanelCtrl : UIControllerBase
{
	private List<CliqueChallengeEventInfo> m_eventsCache;

	private JianghuPracticeEventCondPanelUICtrl m_condsCtrl;

	private JianghuPracticeEventHeroListUICtrl m_herosCtrl;

	private JianghuPracticeDataModel m_model;

	[AutoBind("./ListPanel", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_listPanel;

	[AutoBind("./HeroListPanel", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_heroListPanel;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_condsCtrl = GameObjectUtility.AddControllerToGameObject<JianghuPracticeEventCondPanelUICtrl>(m_listPanel);
		m_herosCtrl = GameObjectUtility.AddControllerToGameObject<JianghuPracticeEventHeroListUICtrl>(m_heroListPanel);
		m_herosCtrl.actionAfterActorClick += OnActorSelectionChanged;
		Singleton<EventManager>.Instance._0024Xob<ConfigDataCliqueChallengeEventInfo, JianghuPracticeEditEventHeroGroupCtrl, List<CliqueChallengeEventInfo>>(EventID.JianghuPracticeRightPanelEventChangeClicked, OnRightPanelEventChangeClickedEvent);
		Singleton<EventManager>.Instance._0024wob(EventID.JianghuPracticeRightPanelEventCancelClicked, RefreshEmpty);
	}

	public void UnRegisterListener()
	{
		Singleton<EventManager>.Instance._0024Yob(EventID.JianghuPracticeRightPanelEventCancelClicked, RefreshEmpty);
		Singleton<EventManager>.Instance._0024aOb<ConfigDataCliqueChallengeEventInfo, JianghuPracticeEditEventHeroGroupCtrl, List<CliqueChallengeEventInfo>>(EventID.JianghuPracticeRightPanelEventChangeClicked, OnRightPanelEventChangeClickedEvent);
		m_herosCtrl.UnRegisterListener();
	}

	public void UpdateDefaultView(JianghuPracticeDataModel p1)
	{
		m_condsCtrl.RefreshState("Empty");
		m_model = p1;
	}

	public void RefreshEmpty()
	{
		m_condsCtrl.RefreshState("Empty");
	}

	public void UpdateView(ConfigDataCliqueChallengeEventInfo p1, JianghuPracticeEditEventHeroGroupCtrl p2)
	{
		m_herosCtrl.RefreshList(p2, m_model, p1, m_model.GetCliqueChallengeOccupiedHeros(m_eventsCache, new List<int> { p1.ID }));
		m_condsCtrl.UpdateView(p1, m_model, m_eventsCache);
	}

	private void OnRightPanelEventChangeClickedEvent(ConfigDataCliqueChallengeEventInfo p1, JianghuPracticeEditEventHeroGroupCtrl p2, List<CliqueChallengeEventInfo> p3)
	{
		m_condsCtrl.RefreshState("Normal");
		m_eventsCache = p3;
		UpdateView(p1, p2);
	}

	private void OnActorSelectionChanged(List<int> p1)
	{
		m_condsCtrl.SwitchCondItemStatus(p1);
	}
}
