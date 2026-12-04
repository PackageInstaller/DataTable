#define LOG_PUBLISH
using System.Collections;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.Setting;
using Model;
using ProtoObject;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class StoreProductCellBase : AUISelectLoopCell
{
	public enum LanguageID
	{
		CanBuy = 473,
		SoldOut = 219,
		UnLockTime = 474,
		RemoveTime = 8251,
		Inventory = 225,
		DailyInventory = 8672,
		WeeklyInventory = 8670,
		MonthlyInventory = 8671
	}

	protected enum UIState
	{
		Lock,
		Time
	}

	[SerializeField]
	protected UIButton btnProduct;

	protected ModelShop _modelShop;

	protected ModelItem _modelItem;

	protected int _productId;

	protected int _shopId;

	protected ProductList _productTbData;

	protected Product _productData;

	private bool _isSelectScroll;

	private uint _timerId;

	protected UIState _state;

	protected const string StoreItemGolden_In = "StoreItemGolden_In";

	protected const string StoreItemGolden_Out = "StoreItemGolden_Out";

	public override void OnInitCell()
	{
		base.OnInitCell();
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
		Signals.Get<ProductDataRefreshSignal>().AddListener(OnProductRefresh);
	}

	public override void OnReleaseCell()
	{
		base.OnReleaseCell();
		btnProduct.onClick.RemoveListener(OnClickCell);
		Signals.Get<ProductDataRefreshSignal>().RemoveListener(OnProductRefresh);
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		base.OnUpdateCell(dataList, index);
		_productId = (int)dataList.get_Item(index);
		_productTbData = PbConfigManager.GetTables().TbProductList.Get(_productId);
		if (_productTbData == null)
		{
			CSnapLogInstance.Error("这个商品在配表中找不到：" + IntToStringCache.ToStringCached(_productId));
			return;
		}
		_shopId = _productTbData.ShopId;
		if (!_modelShop.TryGetProductData(_shopId, _productId, out _productData))
		{
			CSnapLogInstance.Error("这个商品没有后端数据：" + IntToStringCache.ToStringCached(_productId));
			return;
		}
		RefreshUI();
		if (_selectHandler != null)
		{
			OnSelected(IsSelect);
		}
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
		_timerId = MonoSingleton<TimerManager>.Instance.AddTimer(OnRefreshTime, 0f, -1, 1f);
	}

	public override void OnRecycleCell()
	{
		base.OnRecycleCell();
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
	}

	private void OnProductRefresh(int id)
	{
		if (_productId == id)
		{
			if (!_modelShop.TryGetProductData(_shopId, _productId, out _productData))
			{
				CSnapLogInstance.Error("这个商品没有后端数据：" + IntToStringCache.ToStringCached(_productId));
			}
			else
			{
				RefreshUI();
			}
		}
	}

	protected virtual void OnRefreshTime()
	{
	}

	protected virtual void RefreshUI()
	{
	}

	protected virtual void OnClickCell()
	{
	}

	public override void OnSelected(bool isSelect)
	{
		base.OnSelected(isSelect);
		_isSelectScroll = true;
	}

	protected string GetItemName(ItemsBase itemData, int num)
	{
		LocalizationManager.Instance.TryGetLanguage((ulong)itemData.Name, out var value);
		if (num > 1)
		{
			return $"{value}×{num}";
		}
		return value ?? "";
	}

	protected string GetItemInventory()
	{
		if (_productTbData.Time <= 0)
		{
			return string.Empty;
		}
		int value = _productTbData.Time - (int)_productData.Times;
		ulong num = 0uL;
		num = _productTbData.Refresh switch
		{
			2 => Util.EnumValue(LanguageID.DailyInventory), 
			3 => Util.EnumValue(LanguageID.WeeklyInventory), 
			4 => Util.EnumValue(LanguageID.MonthlyInventory), 
			_ => Util.EnumValue(LanguageID.Inventory), 
		};
		LocalizationManager.Instance.TryGetLanguage(num, out var value2);
		return value2 + IntToStringCache.ToStringCached(value);
	}

	protected string GetDiscountStr(int discount)
	{
		if (RuntimeSetting<LocalizationSetting>.inst.languageType.Equals("zh_cn"))
		{
			if (discount % 10 == 0)
			{
				return IntToStringCache.ToStringCached(discount / 10);
			}
			return IntToStringCache.ToStringCached(discount);
		}
		return "";
	}
}
