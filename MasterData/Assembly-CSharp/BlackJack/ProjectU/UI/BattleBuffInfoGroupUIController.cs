using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class BattleBuffInfoGroupUIController : UIControllerBase
{
	private enum EWidget
	{
		Pool,
		ReturnBtn
	}

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private GameObjectInventory m_inventory;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainUIState;

	[AutoBind("./TransformParent", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_transformParent;

	[AutoBind("./TransformParent/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	private RectTransform m_content;

	private GameObjectPool m_pool;

	public event Action eventOnReturnBtnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_pool = m_inventory.GetComponent<GameObjectPool>(0);
		m_pool.Init(OnPoolObjInit);
		EventTriggerListener.Get(m_inventory.Get(1)).onClick = OnReturnBtnClick;
	}

	private void OnReturnBtnClick(GameObject _1)
	{
		m_mainUIState.SetToUIStateExtra("Close");
		if (eventOnReturnBtnClick != null)
		{
			eventOnReturnBtnClick();
		}
	}

	private void OnPoolObjInit(GameObjectPool.PoolObjHolder _1)
	{
		BattleBuffInfoUIController battleBuffInfoUIController = GameObjectUtility.AddControllerToGameObject<BattleBuffInfoUIController>(_1.obj);
		_1.AddComponent(battleBuffInfoUIController);
	}

	public void ShowBuffList(List<Buf> _1, bool _1)
	{
		m_pool.ReleaseAll();
		for (int i = 0; i < _1.Count; i++)
		{
			m_pool.FetchComponent<BattleBuffInfoUIController>().SetBuffInfo(_1.get_Item(i));
		}
		gameObject.SetActiveSafely(_1: true);
		m_mainUIState.SetToUIStateExtra("Show");
		Vector2 zero = Vector2.zero;
		if (_1)
		{
			m_transformParent.SetToUIStateExtra("Down", true);
			zero.y = 0f;
			m_content.pivot = zero;
			zero = m_content.anchorMin;
			zero.y = 0f;
			m_content.anchorMin = zero;
			zero = m_content.anchorMax;
			zero.y = 0f;
			m_content.anchorMax = zero;
		}
		else
		{
			m_transformParent.SetToUIStateExtra("Up", true);
			zero.y = 1f;
			m_content.pivot = zero;
			zero = m_content.anchorMin;
			zero.y = 1f;
			m_content.anchorMin = zero;
			zero = m_content.anchorMax;
			zero.y = 1f;
			m_content.anchorMax = zero;
		}
	}
}
