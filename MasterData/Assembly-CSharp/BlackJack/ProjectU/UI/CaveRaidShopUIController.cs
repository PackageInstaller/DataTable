using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CaveRaidShopUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/ItemGroup/ItemListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	private GameObjectPool m_pool;

	[AutoBind("./Detail/LeaveButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_leaveBtn;

	[AutoBind("./BGButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_closeBtn;

	public Action actionOnCloseBtnClicked;

	public Action actionOnLeaveBtnClicked;

	public Action<ItemInfoWithWeight, int> actionOnItemClicked;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_pool.Init(OnItemInit);
		m_closeBtn.onClick.AddListener(OnCloseBtnClicked);
		m_leaveBtn.onClick.AddListener(OnLeaveBtnClicked);
	}

	public void UpdateView(MountainEventInfo _1, List<int> _1)
	{
		ConfigDataMountainShopEventInfo configDataMountainShopEventInfo = ConfigDataLoader.Instance.GetConfigDataMountainShopEventInfo(_1.EventId);
		m_pool.ReleaseAll();
		for (int i = 0; i < _1.ShopItemIndexes.Count; i++)
		{
			CaveRaidShopItemUIController caveRaidShopItemUIController = m_pool.FetchComponent<CaveRaidShopItemUIController>();
			int num = _1.ShopItemIndexes.get_Item(i);
			ItemInfoWithWeight valueSafely = configDataMountainShopEventInfo.Items.GetValueSafely(num);
			caveRaidShopItemUIController.UpdateView(valueSafely, num);
			caveRaidShopItemUIController.SetState(_1.Contains(num) ? CaveRaidShopItemUIController.EState.SoldOut : CaveRaidShopItemUIController.EState.Normal);
		}
	}

	public void PlayShow()
	{
		m_mainStateCtrl.SetToUIStateExtra("Show");
	}

	public void PlayClose(Action _1)
	{
		m_mainStateCtrl.SetToUIStateExtra("Close", _1: false, _1: true, delegate
		{
			if (_1 != null)
			{
				_1();
			}
		});
	}

	private void OnItemInit(GameObjectPool.PoolObjHolder _1)
	{
		CaveRaidShopItemUIController caveRaidShopItemUIController = GameObjectUtility.AddControllerToGameObject<CaveRaidShopItemUIController>(_1.obj);
		caveRaidShopItemUIController.actionOnClicked = OnItemClicked;
		_1.AddComponent(caveRaidShopItemUIController);
	}

	private void OnLeaveBtnClicked()
	{
		if (actionOnLeaveBtnClicked != null)
		{
			actionOnLeaveBtnClicked();
		}
	}

	private void OnCloseBtnClicked()
	{
		if (actionOnCloseBtnClicked != null)
		{
			actionOnCloseBtnClicked();
		}
	}

	private void OnItemClicked(ItemInfoWithWeight _1, int _1)
	{
		if (actionOnItemClicked != null)
		{
			actionOnItemClicked(_1, _1);
		}
	}
}
