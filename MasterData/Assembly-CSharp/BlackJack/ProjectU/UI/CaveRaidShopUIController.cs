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

	public void UpdateView(MountainEventInfo p1, List<int> p2)
	{
		ConfigDataMountainShopEventInfo configDataMountainShopEventInfo = ConfigDataLoader.Instance.GetConfigDataMountainShopEventInfo(p1.EventId);
		m_pool.ReleaseAll();
		for (int i = 0; i < p1.ShopItemIndexes.Count; i++)
		{
			CaveRaidShopItemUIController caveRaidShopItemUIController = m_pool.FetchComponent<CaveRaidShopItemUIController>();
			int num = p1.ShopItemIndexes.get_Item(i);
			ItemInfoWithWeight valueSafely = configDataMountainShopEventInfo.Items.GetValueSafely(num);
			caveRaidShopItemUIController.UpdateView(valueSafely, num);
			caveRaidShopItemUIController.SetState(p2.Contains(num) ? CaveRaidShopItemUIController.EState.SoldOut : CaveRaidShopItemUIController.EState.Normal);
		}
	}

	public void PlayShow()
	{
		m_mainStateCtrl.SetToUIStateExtra("Show");
	}

	public void PlayClose(Action p1)
	{
		m_mainStateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			if (p1 != null)
			{
				p1();
			}
		});
	}

	private void OnItemInit(GameObjectPool.PoolObjHolder p1)
	{
		CaveRaidShopItemUIController caveRaidShopItemUIController = GameObjectUtility.AddControllerToGameObject<CaveRaidShopItemUIController>(p1.obj);
		caveRaidShopItemUIController.actionOnClicked = OnItemClicked;
		p1.AddComponent(caveRaidShopItemUIController);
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

	private void OnItemClicked(ItemInfoWithWeight p1, int p2)
	{
		if (actionOnItemClicked != null)
		{
			actionOnItemClicked(p1, p2);
		}
	}
}
