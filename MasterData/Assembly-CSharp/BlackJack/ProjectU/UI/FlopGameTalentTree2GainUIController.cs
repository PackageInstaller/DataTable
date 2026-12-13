using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class FlopGameTalentTree2GainUIController : UIControllerBase
{
	private GameObjectPool<FlopGameTalentTree2GainItemUIController> m_pool = new GameObjectPool<FlopGameTalentTree2GainItemUIController>();

	[AutoBind("./Root/WeiNengRollView4", AutoBindAttribute.InitState.NotInit, false)]
	public RollScrollView m_rollScrollView;

	[AutoBind("./Root/WeiNengRollView4", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rollScrollViewStateCtrl;

	[AutoBind("./Root/Prefab/WeiNengItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_gainItemObj;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<FlopGameTalentTree2GainItemUIController>(m_gainItemObj);
		m_pool.Setup(m_gainItemObj, m_rollScrollView.gameObject);
	}

	public void UpdatePanel(int _1, List<int> _1)
	{
		m_pool.Deactive();
		m_rollScrollView.Clear();
		foreach (int item in _1)
		{
			bool _2 = false;
			FlopGameTalentTree2GainItemUIController flopGameTalentTree2GainItemUIController = m_pool.Allocate(out _2);
			if (_2)
			{
				flopGameTalentTree2GainItemUIController.Init();
				flopGameTalentTree2GainItemUIController.EventOnGainItemClick += OnGainItemClick;
			}
			flopGameTalentTree2GainItemUIController.UpdateItem(item, _1);
			m_rollScrollView.m_listRollItems.Add(flopGameTalentTree2GainItemUIController);
		}
		m_rollScrollView.Initlize(_1.Contains(_1) ? _1.IndexOf(_1) : 0);
	}

	private void OnGainItemClick(RollScrollItem _1)
	{
		m_rollScrollView.SetTargetItemIndex(_1);
	}
}
