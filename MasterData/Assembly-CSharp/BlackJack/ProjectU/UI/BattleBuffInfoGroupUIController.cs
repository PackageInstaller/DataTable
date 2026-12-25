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

	private void OnReturnBtnClick(GameObject p1)
	{
		m_mainUIState.SetToUIStateExtra("Close");
		if (eventOnReturnBtnClick != null)
		{
			eventOnReturnBtnClick();
		}
	}

	private void OnPoolObjInit(GameObjectPool.PoolObjHolder p1)
	{
		BattleBuffInfoUIController p2 = GameObjectUtility.AddControllerToGameObject<BattleBuffInfoUIController>(p1.obj);
		p1.AddComponent(p2);
	}

	public void ShowBuffList(List<Buf> p1, bool p2)
	{
		m_pool.ReleaseAll();
		for (int i = 0; i < p1.Count; i++)
		{
			m_pool.FetchComponent<BattleBuffInfoUIController>().SetBuffInfo(p1.get_Item(i));
		}
		gameObject.SetActiveSafely(p2: true);
		m_mainUIState.SetToUIStateExtra("Show");
		Vector2 zero = Vector2.zero;
		if (p2)
		{
			m_transformParent.SetToUIStateExtra("Down", p2: true);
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
			m_transformParent.SetToUIStateExtra("Up", p2: true);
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
