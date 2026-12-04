#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using Model;
using ProtoObject;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class StoreProductItemBase : AUIItemView
{
	[SerializeField]
	protected UIButton btnProduct;

	protected ModelShop _modelShop;

	protected ModelItem _modelItem;

	protected int _productId;

	protected int _shopId;

	protected ProductList _productTbData;

	protected Product _productDate;

	private bool _isSelectScroll;

	protected override void OnOpen()
	{
		base.OnOpen();
		if (_modelShop == null)
		{
			_modelShop = ModelFacade4Lobby.GetModel<ModelShop>();
		}
		if (_modelItem == null)
		{
			_modelItem = ModelFacade4All.GetModel<ModelItem>();
		}
		if (btnProduct == null)
		{
			btnProduct = GetComponent<UIButton>();
		}
		btnProduct.onClick.AddListener(OnClickCell);
	}

	protected override void OnClose()
	{
		base.OnClose();
		btnProduct.onClick.RemoveListener(OnClickCell);
	}

	public virtual void SetData(int productId)
	{
		_productId = productId;
		_productTbData = PbConfigManager.GetTables().TbProductList.Get(_productId);
		if (_productTbData == null)
		{
			CSnapLogInstance.Error("这个商品在配表中找不到：" + IntToStringCache.ToStringCached(_productId));
			return;
		}
		_shopId = _productTbData.ShopId;
		if (!_modelShop.TryGetProductData(_shopId, _productId, out _productDate))
		{
			CSnapLogInstance.Error("这个商品没有后端数据：" + IntToStringCache.ToStringCached(_productId));
		}
		else
		{
			OnRefreshUI();
		}
	}

	protected virtual void OnRefreshUI()
	{
	}

	protected virtual void OnClickCell()
	{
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
			if (!_modelShop.TryGetProductData(productList.ShopId, _productId, out var data))
			{
				return;
			}
			string reasonStr;
			if (productList.Time > 0 && productList.Time - (int)data.Times <= 0)
			{
				using (Dictionary<int, int>.Enumerator enumerator = productList.ItemId.GetEnumerator())
				{
					if (enumerator.MoveNext())
					{
						KeyValuePair<int, int> current = enumerator.Current;
						int type = PbConfigManager.GetTables().TbItemsBase.Get(current.Key).Type;
						if (type == 106 || type == 105)
						{
							if (_modelShop.ChackProductBuy(_productId, out reasonStr))
							{
								_modelShop.ShowStorePurchaseWindow(_productId);
							}
						}
						else
						{
							ModelFacade4All.GetModel<ModelItem>()?.ShowItemUsePanel(current.Key, current.Value);
						}
					}
					return;
				}
			}
			if (_modelShop.ChackProductBuy(_productId, out reasonStr))
			{
				_modelShop.ShowStorePurchaseWindow(_productId);
			}
		}
	}
}
