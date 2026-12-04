#define LOG_PUBLISH
using System.Collections;
using System.Collections.Generic;
using CSnap.Core;
using Model;
using ProtoObject;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class LaunchActivityStoreItem : AUISelectLoopCell
{
	private MonoLaunchActivityStoreItem monoData;

	private ModelShop _modelShop;

	private ModelItem _modelItem;

	private int _productId;

	protected Product _productData;

	private ComItem comItem;

	private MonoSimpleStorePriceShowItem priceItem;

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (monoData == null)
		{
			monoData = GetComponent<MonoLaunchActivityStoreItem>();
		}
		if (_modelShop == null)
		{
			_modelShop = ModelFacade4Lobby.GetModel<ModelShop>();
		}
		if (_modelItem == null)
		{
			_modelItem = ModelFacade4All.GetModel<ModelItem>();
		}
		comItem = monoData.transIcon.GetChild(0).GetComponent<ComItem>();
		priceItem = monoData.transPrice.GetChild(0).GetComponent<MonoSimpleStorePriceShowItem>();
	}

	public override void UpdateCell(IList dataList, int index, bool playUpdateAnim)
	{
		base.UpdateCell(dataList, index, playUpdateAnim);
		_productId = (int)dataList.get_Item(index);
		RefreshUI();
	}

	private void RefreshUI()
	{
		_modelShop.GetSingleProduct(_productId, out var itemId, out var itemCount);
		ProductList productList = PbConfigManager.GetTables().TbProductList.Get(_productId);
		if (productList == null)
		{
			return;
		}
		int shopId = productList.ShopId;
		if (_modelShop.TryGetProductData(shopId, _productId, out _productData) && itemId != 0)
		{
			ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(itemId);
			if (itemsBase == null)
			{
				Debug.LogError($"找不到ItemsBase：{itemId}");
				return;
			}
			bool flag = _productData.Times >= productList.Time;
			UIUtils.SetActive(monoData.goSoldOut, flag);
			LocalizationManager.Instance.TryGetLanguage(225uL, out var value);
			monoData.txtStock.text = $"{value}{productList.Time - _productData.Times}";
			comItem.ShowItemView(itemsBase, itemCount);
			monoData.txtName.SetTBText(itemsBase.Name);
			RefreshPriceItem(priceItem, productList.PriceCount[0][0], productList.PriceCount[0][1]);
		}
	}

	private void RefreshPriceItem(MonoSimpleStorePriceShowItem monoItemData, int costId, int costNum)
	{
		monoItemData.goLine.SetActive(value: false);
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(costId);
		UIUtils.SetActive(monoItemData.imgCurrency.gameObject, flag: true);
		UIUtils.SetImageAsync(itemsBase.Icon, monoItemData.imgCurrency, small: true);
		monoItemData.txtCurrencyNum.SetText(UIUtils.GetTextCost(costId, costNum, "ff3c00"));
		UIUtils.SetActive(monoItemData.txtOriginNum.gameObject, flag: false);
	}

	public override void OnClick()
	{
		base.OnClick();
		if (_productId == 0)
		{
			CSnapLogInstance.Error("为设置商品id");
			return;
		}
		ProductList productList = PbConfigManager.GetTables().TbProductList.Get(_productId);
		if (productList == null)
		{
			CSnapLogInstance.Error("这个商品查询不到" + _productId);
		}
		else
		{
			if (!_modelShop.TryGetProductData(productList.ShopId, _productId, out var _))
			{
				return;
			}
			if (!_modelShop.ChackProductBuy(_productId, out var _))
			{
				using (Dictionary<int, int>.Enumerator enumerator = productList.ItemId.GetEnumerator())
				{
					if (enumerator.MoveNext())
					{
						KeyValuePair<int, int> current = enumerator.Current;
						ModelFacade4All.GetModel<ModelItem>()?.ShowItemUsePanel(current.Key, current.Value);
					}
					return;
				}
			}
			_modelShop.ShowStorePurchaseWindow(_productId);
		}
	}
}
