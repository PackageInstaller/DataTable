#define LOG_PUBLISH
using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using Model;
using cfg.common;

namespace CSnap.Client;

public class ActivityValentineStorePanelController : ActivityPanelBase
{
	private MonoActivityValentineStorePanelController monoData;

	private ModelShop _modelShop;

	private int _shopId;

	private ActivityMouldBase _titleItem;

	private List<ActivityValentineStoreCell> _storeItemList = new List<ActivityValentineStoreCell>();

	private const ShopUIStyle StoreUIStyle = ShopUIStyle.Bp;

	protected override void OnOpen()
	{
		base.OnOpen();
		if (_modelShop == null)
		{
			_modelShop = ModelFacade4Lobby.GetModel<ModelShop>();
		}
		if (_titleItem == null)
		{
			_titleItem = monoData.ActivityMouldComTitleItem.GetComponent<ActivityMouldBase>();
		}
		if (_storeItemList.Count == 0)
		{
			_storeItemList.Add(monoData.ActivityValentineStoreCell1.GetComponent<ActivityValentineStoreCell>());
			_storeItemList.Add(monoData.ActivityValentineStoreCell2.GetComponent<ActivityValentineStoreCell>());
			_storeItemList.Add(monoData.ActivityValentineStoreCell3.GetComponent<ActivityValentineStoreCell>());
		}
		_titleItem.MouldInit();
		RefreshUI();
	}

	protected override void OnClose()
	{
		base.OnClose();
		_titleItem.MouldDispose();
	}

	protected override void __RefreshId(int id)
	{
		_actId = id;
		RefreshUI();
	}

	private void RefreshUI()
	{
		_titleItem.SetActId(_actId);
		_shopId = _modelShop.GetActivityShopId(_actId, ShopUIStyle.Bp);
		if (_shopId > 0)
		{
			RefreshStore();
		}
		else
		{
			CSnapLogInstance.Error("活动商店查找不到");
		}
	}

	private void RefreshStore()
	{
		if (!_modelShop.TryGetProductList(_shopId, out var data))
		{
			return;
		}
		if (_storeItemList.Count != data.Count)
		{
			CSnapLogInstance.Error("配置错误，商品数量和预留格子不相等");
		}
		data.Sort(ProductListSort);
		if (data.Count <= 0)
		{
			return;
		}
		int key = data.get_Item(data.Count - 1);
		ProductList productList = PbConfigManager.GetTables().TbProductList.Get(key);
		if (productList != null)
		{
			List<int> list = new List<int>();
			foreach (KeyValuePair<int, int> item in productList.ItemId)
			{
				list.Add(item.Key);
			}
			if (list.Count > 0)
			{
				list.Sort(ModelActivity.ValentineActItemSort);
				int key2 = list.First();
				ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(key2);
				if (itemsBase != null)
				{
					monoData.txtRoleName.SetTBText(itemsBase.Name);
				}
			}
		}
		for (int i = 0; i < data.Count && _storeItemList.Count > i; i++)
		{
			_storeItemList.get_Item(i).SetData(data.get_Item(i));
		}
	}

	public int ProductListSort(int a, int b)
	{
		ProductList productList = PbConfigManager.GetTables().TbProductList.Get(a);
		ProductList productList2 = PbConfigManager.GetTables().TbProductList.Get(b);
		if (productList == null || productList2 == null)
		{
			CSnapLogInstance.Error($"商品数据查询不到，a:{a}  b:{b}");
			return b - a;
		}
		if (productList.Order != productList2.Order)
		{
			return productList2.Order - productList.Order;
		}
		return b - a;
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoActivityValentineStorePanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
