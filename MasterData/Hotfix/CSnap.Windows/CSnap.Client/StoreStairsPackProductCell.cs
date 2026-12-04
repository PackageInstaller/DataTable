#define LOG_PUBLISH
using CSnap.Core;
using cfg.common;

namespace CSnap.Client;

public class StoreStairsPackProductCell : StoreProductCellBase
{
	private MonoStoreStairsPackProductCell _monoData;

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (_monoData == null)
		{
			_monoData = gameObject.GetComponent<MonoStoreStairsPackProductCell>();
		}
		UIUtils.SetActive(_monoData.goRefreshTime, flag: false);
		UIUtils.SetActive(_monoData.goDiscountShow, flag: false);
		UIUtils.SetActive(_monoData.imgDiscount.gameObject, flag: false);
	}

	protected override void RefreshUI()
	{
		base.RefreshUI();
		_modelShop.GetSingleProduct(_productId, out var itemId, out var itemCount);
		if (itemId != 0)
		{
			ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(itemId);
			if (itemsBase == null)
			{
				CSnapLogInstance.Error($"找不到ItemsBase：{itemId}");
				return;
			}
			UIUtils.SetImageAsync(_productTbData.Icon, _monoData.imgIcon);
			_monoData.txtName.SetText(GetItemName(itemsBase, itemCount));
			_monoData.txtInventory.SetText(GetItemInventory());
			_monoData.imgBg.color = UIUtils.GetQualityColor(_productTbData.Quality);
			_monoData.imgQuality.color = UIUtils.GetQualityColor(_productTbData.Quality);
			UIUtils.SetActive(_monoData.goNew, _modelShop.IsProductNew(_shopId, _productId));
			UIUtils.SetActive(_monoData.goLock, _productData.State == 1);
		}
	}

	protected override void OnClickCell()
	{
		_modelShop.Req_LookProduct(_shopId, _productId);
		UIUtils.SetActive(_monoData.goNew, flag: false);
		if (_productData.State != 1)
		{
			base.OnClickCell();
		}
	}
}
