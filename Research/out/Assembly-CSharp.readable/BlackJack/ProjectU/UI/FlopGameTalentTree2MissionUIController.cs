using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class FlopGameTalentTree2MissionUIController : UIControllerBase
{
	private GameObjectPool<FlopGameTalentTree2MissionItemUIController> m_pool = new GameObjectPool<FlopGameTalentTree2MissionItemUIController>();

	[AutoBind("./Root/ShiLianRollView2", AutoBindAttribute.InitState.NotInit, false)]
	public RollScrollView m_rollScrollView;

	[AutoBind("./Root/ShiLianRollView2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rollScrollViewStateCtrl;

	[AutoBind("./Root/Prefab/ShiLianItem1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_missionItemObj;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<FlopGameTalentTree2MissionItemUIController>(m_missionItemObj);
		m_pool.Setup(m_missionItemObj, m_rollScrollView.gameObject);
	}

	public void UpdatePanel(int p1, List<int> p2)
	{
		m_pool.Deactive();
		m_rollScrollView.Clear();
		foreach (int item in p2)
		{
			bool p3 = false;
			FlopGameTalentTree2MissionItemUIController flopGameTalentTree2MissionItemUIController = m_pool.Allocate(out p3);
			if (p3)
			{
				flopGameTalentTree2MissionItemUIController.Init();
				flopGameTalentTree2MissionItemUIController.EventOnMissionItemClick += OnMissionItemClick;
			}
			flopGameTalentTree2MissionItemUIController.UpdateItem(item);
			m_rollScrollView.m_listRollItems.Add(flopGameTalentTree2MissionItemUIController);
		}
		m_rollScrollView.Initlize(p2.Contains(p1) ? p2.IndexOf(p1) : 0);
	}

	private void OnMissionItemClick(RollScrollItem p1)
	{
		m_rollScrollView.SetTargetItemIndex(p1);
	}
}
