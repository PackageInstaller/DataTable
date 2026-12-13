using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class StoreExchangePanel : StoreNormalPanel<StoreExchangeWareItem, StoreExchangeItemData>, IStore
{
	private StoreId m_storeId;

	private List<StoreExchangeItemData> m_sortedItems;

	public Action<StoreExchangeItemData> BuyOperation;

	[AutoBind("./ItemListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemRoot;

	[AutoBind("./ItemListScrollView/Viewport/Content/Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemProto;

	[AutoBind("./BGImages/WheelGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Animator m_tweenAnimator;

	[AutoBind("./ItemListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scrollrc;

	public StoreId GetStoreID()
	{
		return StoreId.StoreId_HomeExchangeStore;
	}

	public int GoodsCount()
	{
		if (m_sortedItems == null)
		{
			return 0;
		}
		return m_sortedItems.Count;
	}

	public bool HasValidGoods(int _1, ref string _1)
	{
		return GoodsCount() > 0;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		CreateeGeer(new Animator[1] { m_tweenAnimator }, m_scrollrc);
		Create(null, null, m_itemRoot, m_itemRoot, m_itemProto, 1, 5, OnItemCreated);
	}

	public override void OnRefresh()
	{
		UpdateContent(m_storeId);
	}

	public void UpdateContent(StoreId _1)
	{
		m_storeId = _1;
		FixedStore storeInfo = PlayerContext.GamePlayer._0024nOD((int)_1);
		List<StoreExchangeItemData> list = (from fixedStoreItem in storeInfo._0024Hib()
			where storeInfo._0024iib(fixedStoreItem, 1, out var _)
			select new StoreExchangeItemData
			{
				materialItemInfos = fixedStoreItem._0024PHb(),
				goodsItemInfo = fixedStoreItem._0024kHb(),
				currentExchangeTimes = fixedStoreItem._0024rHb(),
				maxLimitExchangeTimes = fixedStoreItem._0024RHb(),
				refreshType = fixedStoreItem.RefreshType,
				lockedType = fixedStoreItem.LockType,
				lockParam1 = fixedStoreItem._0024Aib(),
				lockLevel = fixedStoreItem._0024bib(),
				satisfy = getSatify(fixedStoreItem),
				itemfix = fixedStoreItem
			}).ToList();
		list.Sort((StoreExchangeItemData storeExchangeItemData, StoreExchangeItemData storeExchangeItemData2) =>
		{
			int num = storeExchangeItemData.itemfix.Cfg.UISort - storeExchangeItemData2.itemfix.Cfg.UISort;
			if (num != 0)
			{
				return num;
			}
			int num2 = storeExchangeItemData.lockedType - storeExchangeItemData2.lockedType;
			if (num2 != 0)
			{
				return num2;
			}
			if (storeExchangeItemData.lockedType == StoreItemUnlockType.StoreItemUnlockType_None)
			{
				return storeExchangeItemData.goodsItemInfo.ItemId - storeExchangeItemData2.goodsItemInfo.ItemId;
			}
			int num3 = storeExchangeItemData.lockParam1 - storeExchangeItemData2.lockParam1;
			if (num3 != 0)
			{
				return num3;
			}
			num3 = storeExchangeItemData.lockLevel - storeExchangeItemData2.lockLevel;
			return (num3 != 0) ? num3 : (storeExchangeItemData.goodsItemInfo.ItemId - storeExchangeItemData2.goodsItemInfo.ItemId);
		});
		m_sortedItems = list;
		FillContent(m_sortedItems);
	}

	private bool getSatify(FixedStoreItem _1)
	{
		foreach (ItemInfo item in _1._0024PHb())
		{
			if (item.ItemType == ItemType.ItemType_Currency)
			{
				if (PlayerContext.GamePlayer._0024BeD((CurrencyType)item.ItemId) < item.Count)
				{
					return false;
				}
			}
			else if (PlayerContext.GamePlayer._0024MOd(item.ItemId, item.ItemType) < item.Count)
			{
				return false;
			}
		}
		return true;
	}

	private void OnItemCreated(GameObject _1, bool _1)
	{
		if (!_1)
		{
			return;
		}
		GameObjectUtility.AddControllerToGameObject<StoreExchangeWareItem>(_1).OnBuyOperation = (StoreExchangeItemData obj) =>
		{
			if (BuyOperation != null)
			{
				BuyOperation(obj);
			}
		};
	}
}
