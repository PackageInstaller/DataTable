using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class FlopGameTalentTree2LevelUIController : UIControllerBase
{
	private GameObjectPool<FlopGameTalentTree2LevelItemUIController> m_pool = new GameObjectPool<FlopGameTalentTree2LevelItemUIController>();

	[AutoBind("./Root/SuShiRollView3", AutoBindAttribute.InitState.NotInit, false)]
	public RollScrollView m_rollScrollView;

	[AutoBind("./Root/SuShiRollView3", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rollScrollViewStateCtrl;

	[AutoBind("./Root/Prefab/SuShiItem1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_levelItemObj;

	public event Action<int, GameObject> EventOnLevelRewardButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<FlopGameTalentTree2LevelItemUIController>(m_levelItemObj);
		m_pool.Setup(m_levelItemObj, m_rollScrollView.gameObject);
	}

	public void UpdatePanel(int p1, List<int> p2)
	{
		m_pool.Deactive();
		m_rollScrollView.Clear();
		foreach (int item in p2)
		{
			bool p3 = false;
			FlopGameTalentTree2LevelItemUIController flopGameTalentTree2LevelItemUIController = m_pool.Allocate(out p3);
			if (p3)
			{
				flopGameTalentTree2LevelItemUIController.Init();
				flopGameTalentTree2LevelItemUIController.EventOnLevelItemClick += OnLevelItemClick;
				flopGameTalentTree2LevelItemUIController.EventOnLevelRewardButtonClick += OnLevelItemReardButtonClick;
			}
			flopGameTalentTree2LevelItemUIController.UpdateItem(item);
			m_rollScrollView.m_listRollItems.Add(flopGameTalentTree2LevelItemUIController);
		}
		m_rollScrollView.Initlize(p2.Contains(p1) ? p2.IndexOf(p1) : (p2.Count - 1));
	}

	private void OnLevelItemReardButtonClick(int p1, GameObject p2)
	{
		if (EventOnLevelRewardButtonClick != null)
		{
			EventOnLevelRewardButtonClick(p1, p2);
		}
	}

	private void OnLevelItemClick(RollScrollItem p1)
	{
		m_rollScrollView.SetTargetItemIndex(p1);
	}
}
