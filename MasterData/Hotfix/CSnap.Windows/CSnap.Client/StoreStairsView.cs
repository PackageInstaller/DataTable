#define LOG_PUBLISH
using CSnap.Core;
using cfg.common;

namespace CSnap.Client;

public class StoreStairsView : StoreViewBase
{
	private MonoStoreStairsView _monoData;

	protected override void OnViewInit()
	{
		if (_monoData == null)
		{
			_monoData = gameObject.GetComponent<MonoStoreStairsView>();
		}
		Signals.Get<ResetStoreWindowBgSignal>().Dispatch();
	}

	protected override void OnViewDispose()
	{
	}

	protected override void OnRefreshUI()
	{
		base.OnRefreshUI();
		RefreshShop();
	}

	private void RefreshShop()
	{
		GetProductList();
		_monoData.scrollList.UpdateScrollView(_productList);
	}

	public int StairsProductListSort(int a, int b)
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
		return a - b;
	}
}
