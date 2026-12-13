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

	private void OnItemInit(GameObjectPool.PoolObjHolder _1)
	{
		_1.AddComponent(GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(_1.obj));
	}

	public void UpdateView(List<ItemInfo> _1)
	{
		m_stateCtrl.SetToUIStateExtra("Open", false, false);
		m_pool.ReleaseAll();
		if (_1 != null)
		{
			for (int i = 0; i < _1.Count; i++)
			{
				CommonItemIconUIController commonItemIconUIController = m_pool.FetchComponent<CommonItemIconUIController>();
				commonItemIconUIController.SetItemInfo(_1.get_Item(i), _1.get_Item(i).Count > 0);
				commonItemIconUIController.RegisterDefaultItemClick();
			}
		}
	}

	public void UpdateView(List<BagItem> _1)
	{
		m_stateCtrl.SetToUIStateExtra("Open", false, false);
		m_pool.ReleaseAll();
		if (_1 != null)
		{
			for (int i = 0; i < _1.Count; i++)
			{
				CommonItemIconUIController commonItemIconUIController = m_pool.FetchComponent<CommonItemIconUIController>();
				commonItemIconUIController.SetItemInfo(_1.get_Item(i), _1.get_Item(i).m_count > 0);
				commonItemIconUIController.RegisterDefaultItemClick();
			}
		}
	}

	private void OnReturnBtnClicked(UIControllerBase _1)
	{
		m_stateCtrl.SetToUIStateExtra("Close", _1: false, _1: false, OnCloseAnimFinished);
	}

	private void OnCloseAnimFinished(bool _1)
	{
		if (actionOnReturnBtnClicked != null)
		{
			actionOnReturnBtnClicked();
		}
	}
}
