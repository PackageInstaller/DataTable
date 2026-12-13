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

	public void UpdatePanel(int _1, List<int> _1)
	{
		m_pool.Deactive();
		m_rollScrollView.Clear();
		foreach (int item in _1)
		{
			bool _2 = false;
			FlopGameTalentTree2LevelItemUIController flopGameTalentTree2LevelItemUIController = m_pool.Allocate(out _2);
			if (_2)
			{
				flopGameTalentTree2LevelItemUIController.Init();
				flopGameTalentTree2LevelItemUIController.EventOnLevelItemClick += OnLevelItemClick;
				flopGameTalentTree2LevelItemUIController.EventOnLevelRewardButtonClick += OnLevelItemReardButtonClick;
			}
			flopGameTalentTree2LevelItemUIController.UpdateItem(item);
			m_rollScrollView.m_listRollItems.Add(flopGameTalentTree2LevelItemUIController);
		}
		m_rollScrollView.Initlize(_1.Contains(_1) ? _1.IndexOf(_1) : (_1.Count - 1));
	}

	private void OnLevelItemReardButtonClick(int _1, GameObject _1)
	{
		if (EventOnLevelRewardButtonClick != null)
		{
			EventOnLevelRewardButtonClick(_1, _1);
		}
	}

	private void OnLevelItemClick(RollScrollItem _1)
	{
		m_rollScrollView.SetTargetItemIndex(_1);
	}
}
