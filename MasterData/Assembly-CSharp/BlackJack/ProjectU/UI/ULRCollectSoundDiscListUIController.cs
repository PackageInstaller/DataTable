using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class ULRCollectSoundDiscListUIController : UIControllerBase
{
	private GameObjectPool<UIRCollectSoundDiscItemUIController> m_pool = new GameObjectPool<UIRCollectSoundDiscItemUIController>();

	[AutoBind("./Root/DisicRollView", AutoBindAttribute.InitState.NotInit, false)]
	public RollScrollView m_rollScrollView;

	[AutoBind("./Root/Prefabs/DisicGroup", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_discObj;

	public event Action<int> EventOnBoxItemClick;

	public event Action<int> EventOnBoxItemSelect;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<UIRCollectSoundDiscItemUIController>(m_discObj);
		m_pool.Setup(m_discObj, m_rollScrollView.gameObject);
	}

	public void UpdatePanel(bool _1, int _1)
	{
		m_pool.Deactive();
		m_rollScrollView.Clear();
		List<int> list = new List<int>(ConfigDataLoader.Instance.GetAllConfigDataULRBoxInfo().Keys);
		foreach (int item in list)
		{
			bool _2 = false;
			UIRCollectSoundDiscItemUIController uIRCollectSoundDiscItemUIController = m_pool.Allocate(out _2);
			if (_2)
			{
				uIRCollectSoundDiscItemUIController.Init();
				uIRCollectSoundDiscItemUIController.EventOnBoxItemClick += OnDiscItemClick;
				uIRCollectSoundDiscItemUIController.EventOnBoxItemSelect += OnDiscItemSelect;
			}
			uIRCollectSoundDiscItemUIController.UpdateItem(item);
			m_rollScrollView.m_listRollItems.Add(uIRCollectSoundDiscItemUIController);
		}
		if (_1)
		{
			int b = list.IndexOf(_1);
			m_rollScrollView.Initlize(Mathf.Max(0, b));
		}
	}

	public bool IsBoxItemSelect(int _1)
	{
		foreach (RollScrollItem listRollItem in m_rollScrollView.m_listRollItems)
		{
			UIRCollectSoundDiscItemUIController uIRCollectSoundDiscItemUIController = listRollItem as UIRCollectSoundDiscItemUIController;
			if (uIRCollectSoundDiscItemUIController != null && uIRCollectSoundDiscItemUIController.BoxId == _1 && uIRCollectSoundDiscItemUIController.IsSelected)
			{
				return true;
			}
		}
		return false;
	}

	public void SetBoxItemCenter(int _1)
	{
		foreach (RollScrollItem listRollItem in m_rollScrollView.m_listRollItems)
		{
			UIRCollectSoundDiscItemUIController uIRCollectSoundDiscItemUIController = listRollItem as UIRCollectSoundDiscItemUIController;
			if (uIRCollectSoundDiscItemUIController != null && uIRCollectSoundDiscItemUIController.BoxId == _1)
			{
				m_rollScrollView.SetTargetItemIndex(listRollItem);
			}
		}
	}

	private void OnDiscItemClick(int _1)
	{
		if (EventOnBoxItemClick != null)
		{
			EventOnBoxItemClick(_1);
		}
	}

	private void OnDiscItemSelect(int _1)
	{
		if (EventOnBoxItemSelect != null)
		{
			EventOnBoxItemSelect(_1);
		}
	}
}
