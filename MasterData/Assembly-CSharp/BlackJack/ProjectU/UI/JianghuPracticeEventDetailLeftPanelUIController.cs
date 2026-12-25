using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class JianghuPracticeEventDetailLeftPanelUIController : UIControllerBase
{
	private JianghuPracticeEventHeroListUICtrl m_heroListCtrl;

	private JianghuPracticeEditEventHeroGroupCtrl m_heroGroupCtrl;

	[AutoBind("./HeroListPanel/HeroGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_heroGroup;

	[AutoBind("./HeroListPanel", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_heroPanel;

	public event Action<List<int>> EventOnActorIconClicked;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_heroListCtrl = GameObjectUtility.AddControllerToGameObject<JianghuPracticeEventHeroListUICtrl>(m_heroPanel);
		m_heroGroupCtrl = GameObjectUtility.AddControllerToGameObject<JianghuPracticeEditEventHeroGroupCtrl>(m_heroGroup);
		m_heroListCtrl.actionAfterActorClick += (List<int> p1) =>
		{
			if (EventOnActorIconClicked != null)
			{
				EventOnActorIconClicked(p1);
			}
		};
	}

	public void UpdateView(ConfigDataCliqueChallengeEventInfo p1, JianghuPracticeDataModel p2)
	{
		m_heroListCtrl.RefreshList(m_heroGroupCtrl, p2, p1, p2.ProvideAllOccupiedActorsByType(p1.CliqueType, p1.ID));
		m_heroGroupCtrl.InitSlots(new List<int>(), p1.FormationCount);
	}

	public List<int> GetCurSelectedHeroIds()
	{
		return m_heroGroupCtrl.GetCurActorIdGroup();
	}

	public void UnRegisterEvent()
	{
		m_heroListCtrl.UnRegisterListener();
	}
}
