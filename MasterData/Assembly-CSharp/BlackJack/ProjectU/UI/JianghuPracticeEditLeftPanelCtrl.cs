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
		Singleton<EventManager>.Instance._0024oNb<ConfigDataCliqueChallengeEventInfo, JianghuPracticeEditEventHeroGroupCtrl, List<CliqueChallengeEventInfo>>(EventID.JianghuPracticeRightPanelEventChangeClicked, OnRightPanelEventChangeClickedEvent);
		Singleton<EventManager>.Instance._0024MNb(EventID.JianghuPracticeRightPanelEventCancelClicked, RefreshEmpty);
	}

	public void UnRegisterListener()
	{
		Singleton<EventManager>.Instance._0024pNb(EventID.JianghuPracticeRightPanelEventCancelClicked, RefreshEmpty);
		Singleton<EventManager>.Instance._0024QNb<ConfigDataCliqueChallengeEventInfo, JianghuPracticeEditEventHeroGroupCtrl, List<CliqueChallengeEventInfo>>(EventID.JianghuPracticeRightPanelEventChangeClicked, OnRightPanelEventChangeClickedEvent);
		m_herosCtrl.UnRegisterListener();
	}

	public void UpdateDefaultView(JianghuPracticeDataModel _1)
	{
		m_condsCtrl.RefreshState("Empty");
		m_model = _1;
	}

	public void RefreshEmpty()
	{
		m_condsCtrl.RefreshState("Empty");
	}

	public void UpdateView(ConfigDataCliqueChallengeEventInfo _1, JianghuPracticeEditEventHeroGroupCtrl _1)
	{
		m_herosCtrl.RefreshList(_1, m_model, _1, m_model.GetCliqueChallengeOccupiedHeros(m_eventsCache, new List<int> { _1.ID }));
		m_condsCtrl.UpdateView(_1, m_model, m_eventsCache);
	}

	private void OnRightPanelEventChangeClickedEvent(ConfigDataCliqueChallengeEventInfo _1, JianghuPracticeEditEventHeroGroupCtrl _1, List<CliqueChallengeEventInfo> _1)
	{
		m_condsCtrl.RefreshState("Normal");
		m_eventsCache = _1;
		UpdateView(_1, _1);
	}

	private void OnActorSelectionChanged(List<int> _1)
	{
		m_condsCtrl.SwitchCondItemStatus(_1);
	}
}
