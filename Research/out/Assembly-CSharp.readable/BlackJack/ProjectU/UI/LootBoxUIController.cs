using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class LootBoxUIController : UIControllerBase
{
	public Action actionOnReturnBtnClicked;

	[AutoBind("./QuitBtn", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_returnBtn;

	[AutoBind("./MainRoot/LootBox/ItemListGroup/List", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObjectPool m_pool;

	[AutoBind("./MainRoot", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_stateCtrl;

	public override void BindFields()
	{
		base.BindFields();
		m_pool.Init(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath), OnItemInit);
		SetButtonClickListener("m_returnBtn", OnReturnBtnClicked);
	}

	private void OnItemInit(GameObjectPool.PoolObjHolder p1)
	{
		p1.AddComponent(GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(p1.obj));
	}

	public void UpdateView(List<ItemInfo> p1)
	{
		m_stateCtrl.SetToUIStateExtra("Open", p2: false, p3: false);
		m_pool.ReleaseAll();
		if (p1 != null)
		{
			for (int i = 0; i < p1.Count; i++)
			{
				CommonItemIconUIController commonItemIconUIController = m_pool.FetchComponent<CommonItemIconUIController>();
				commonItemIconUIController.SetItemInfo(p1.get_Item(i), p1.get_Item(i).Count > 0);
				commonItemIconUIController.RegisterDefaultItemClick();
			}
		}
	}

	public void UpdateView(List<BagItem> p1)
	{
		m_stateCtrl.SetToUIStateExtra("Open", p2: false, p3: false);
		m_pool.ReleaseAll();
		if (p1 != null)
		{
			for (int i = 0; i < p1.Count; i++)
			{
				CommonItemIconUIController commonItemIconUIController = m_pool.FetchComponent<CommonItemIconUIController>();
				commonItemIconUIController.SetItemInfo(p1.get_Item(i), p1.get_Item(i).m_count > 0);
				commonItemIconUIController.RegisterDefaultItemClick();
			}
		}
	}

	private void OnReturnBtnClicked(UIControllerBase p1)
	{
		m_stateCtrl.SetToUIStateExtra("Close", p2: false, p3: false, OnCloseAnimFinished);
	}

	private void OnCloseAnimFinished(bool p1)
	{
		if (actionOnReturnBtnClicked != null)
		{
			actionOnReturnBtnClicked();
		}
	}
}
