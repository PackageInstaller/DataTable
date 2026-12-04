#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using Model;
using ProtoObject;
using UnityEngine;
using cfg;
using cfg.common;

namespace CSnap.Client;

public class StorePurchasePanelController : APanelController
{
	protected enum TreasureChestTag
	{
		None,
		Little,
		Lots,
		Huge
	}

	private enum LanguageID
	{
		CurBuyCount = 507,
		Tips = 711,
		buyTipsContent = 600,
		UnLockTime = 8251,
		NotArrived = 165014,
		CanBuy = 473,
		SoldOut = 219,
		RemoveTime = UnLockTime
	}

	private MonoStorePurchasePanelController monoData;

	private ModelItem _modelItem;

	private ModelShop _modelShop;

	private int _productId;

	private Product _productData;

	private ProductList _tbProductInfo;

	private QuantitySelectorItem _quantitySelectorItem;

	private int _curProductItemId;

	private int _curProductItemNum;

	private int _sltCount;

	private ItemsBase _tbItemBase;

	private ComResourceBtnItemView _resourceItem;

	private uint _timerId;

	private int taShopId;

	private int taItemId;

	protected override void OnOpen()
	{
		if (_modelItem == null)
		{
			_modelItem = ModelFacade4All.GetModel<ModelItem>();
		}
		if (_modelShop == null)
		{
			_modelShop = ModelFacade4Lobby.GetModel<ModelShop>();
		}
		if (_resourceItem == null)
		{
			_resourceItem = monoData.transResource.GetComponent<ComResourceBtnItemView>();
		}
		if (_quantitySelectorItem == null)
		{
			_quantitySelectorItem = monoData.QuantitySelectorItem.GetComponent<QuantitySelectorItem>();
		}
		UIUtils.SetActive(monoData.goTimeTag, flag: false);
		if (Data != null)
		{
			StoreParameterData storeParameterData = Data as StoreParameterData;
			_productId = storeParameterData.productId;
		}
		_quantitySelectorItem.OnValueChanged = OnValueChanged;
		if (_productId > 0)
		{
			RefreshUI(_productId);
		}
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
		_timerId = MonoSingleton<TimerManager>.Instance.AddTimer(OnRefreshTime, 0f, -1, 1f);
		Signals.Get<RefreshStoreRechargeRebateUISignal>().AddListener(PuchaSuccessAction);
	}

	private void PuchaSuccessAction()
	{
		if (_productId > 0)
		{
			RefreshUI(_productId);
		}
	}

	protected override void OnClose()
	{
		_quantitySelectorItem.OnValueChanged = null;
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
		Signals.Get<RefreshStoreRechargeRebateUISignal>().RemoveListener(PuchaSuccessAction);
	}

	private void RefreshUI(int productId)
	{
		_productId = productId;
		_tbProductInfo = PbConfigManager.GetTables().TbProductList.Get(_productId);
		if (_tbProductInfo == null)
		{
			CSnapLogInstance.Error($"Error, TbProductList can't found the key:{_productId} !");
			return;
		}
		_modelShop.TryGetProductData(_tbProductInfo.ShopId, _productId, out _productData);
		_modelShop.GetSingleProduct(_productId, out _curProductItemId, out _curProductItemNum);
		_tbItemBase = PbConfigManager.GetTables().TbItemsBase.Get(_curProductItemId);
		if (_tbItemBase == null)
		{
			CSnapLogInstance.Error($"Error, ItemsBase can't found the key:{_curProductItemId} !");
			return;
		}
		_modelShop.TryGetProductData(_tbProductInfo.ShopId, _productId, out var _);
		RefreshLeft();
		RefreshItemDesc();
		RefreshFunction();
		RefreshResource();
	}

	private void RefreshItemIcon()
	{
		ShopList shopList = PbConfigManager.GetTables().TbShopList.Get(_tbProductInfo.ShopId);
		if (shopList == null)
		{
			return;
		}
		ShopUIStyle uIStyle = (ShopUIStyle)shopList.UIStyle;
		UIUtils.SetActive(monoData.rawimgRawimgBox.gameObject, flag: false);
		UIUtils.SetActive(monoData.imgItem.gameObject, flag: false);
		switch (uIStyle)
		{
		case ShopUIStyle.WeaponSkin:
		{
			cfg.common.WeaponSkin weaponSkin = PbConfigManager.GetTables().TbWeaponSkin.Get(_tbItemBase.Param1);
			if (weaponSkin == null)
			{
				CSnapLogInstance.Error("商品配置错误");
				break;
			}
			UIUtils.SetActive(monoData.rawimgRawimgBox.gameObject, flag: true);
			UIUtils.SetImageAsync(weaponSkin.SIcon, monoData.rawimgRawimgBox);
			monoData.rawimgRawimgBox.SetNativeSize();
			break;
		}
		case ShopUIStyle.Pack:
		{
			int parentProductData = _modelShop.GetParentProductData(_productId);
			if (parentProductData > 0)
			{
				UIUtils.SetImageAsync(PbConfigManager.GetTables().TbProductList.Get(parentProductData).Icon, monoData.rawimgRawimgBox);
				UIUtils.SetActive(monoData.rawimgRawimgBox.gameObject, flag: true);
				monoData.rawimgRawimgBox.SetNativeSize();
			}
			else
			{
				UIUtils.SetActive(monoData.rawimgRawimgBox.gameObject, flag: true);
				UIUtils.SetImageAsync(_tbProductInfo.Icon, monoData.rawimgRawimgBox);
				monoData.rawimgRawimgBox.SetNativeSize();
			}
			break;
		}
		case ShopUIStyle.RoleSkin:
			UIUtils.SetActive(monoData.rawimgRawimgBox.gameObject, flag: true);
			UIUtils.SetImageAsync(_tbProductInfo.Icon, monoData.rawimgRawimgBox);
			monoData.rawimgRawimgBox.SetNativeSize();
			break;
		default:
			UIUtils.SetActive(monoData.imgItem.gameObject, flag: true);
			UIUtils.SetImageAsync(_tbItemBase.Icon, monoData.imgItem);
			break;
		}
	}

	private void RefreshLeft()
	{
		RefreshItemIcon();
		Color32 color = monoData.imgQualityLine.color;
		Color32 qualityColor = UIUtils.GetQualityColor((EItemQuality)_tbProductInfo.Quality, false);
		qualityColor.a = color.a;
		monoData.imgQualityLine.color = qualityColor;
		UIUtils.SetActive(monoData.goNum, _tbProductInfo.Time > 0);
		if (_tbProductInfo.Time > 0)
		{
			monoData.txtPackNum.SetText(UIUtils.Number2String(_tbProductInfo.Time - (int)_productData.Times));
		}
		if (PbConfigManager.GetTables().TbItemType.Get(_tbItemBase.Type).NumShow == 1)
		{
			UIUtils.SetActive(monoData.txtOwner.gameObject, flag: true);
			LocalizationManager.Instance.TryGetLanguage(8023uL, out var value);
			long itemCount = _modelItem.GetItemCount(_curProductItemId);
			monoData.txtOwner.SetText(value + UIUtils.Number2String(itemCount));
		}
		else
		{
			UIUtils.SetActive(monoData.txtOwner.gameObject, flag: false);
		}
		_modelShop.TryGetProductData(_tbProductInfo.ShopId, _productId, out var _);
		UIUtils.SetActive(monoData.goProductDiscountItem, flag: false);
		RefreshStateAndTime();
	}

	private void RefreshItemDesc()
	{
		if (_tbProductInfo.ProductName > 0 || _tbProductInfo.ItemId.Count > 1)
		{
			monoData.txtItemName.SetTBText(_tbProductInfo.ProductName);
			monoData.txtItemDes.SetTBText(_tbProductInfo.ProductDesc);
		}
		else
		{
			LocalizationManager.Instance.TryGetLanguage((ulong)_tbItemBase.Name, out var value);
			monoData.txtItemName.SetText(value + "×" + IntToStringCache.ToStringCached(_curProductItemNum));
			monoData.txtItemDes.SetTBText(_tbItemBase.Explain);
		}
	}

	private void RefreshResource()
	{
		_resourceItem.ClearItem();
		List<int> list = _modelShop.ResourceSort(ConvertToFirstElementList(_tbProductInfo.PriceCount));
		for (int i = 0; i < list.Count; i++)
		{
			_resourceItem.SetItemId(list.get_Item(i), isShowAddBtn: true);
		}
		_resourceItem.Apply();
	}

	private void RefreshFunction()
	{
		UIUtils.SetActive(monoData.goItemList, flag: false);
		UIUtils.SetActive(monoData.goQuantitySelectorItem, flag: false);
		if (_tbItemBase.ItemsShow.Length != 0 || _tbProductInfo.ItemId.Count > 1)
		{
			UIUtils.SetActive(monoData.goItemList, flag: true);
			monoData.scrollChestItem.Clear();
			List<RewardData> list = new List<RewardData>();
			if (_tbProductInfo.ItemId.Count > 1)
			{
				foreach (KeyValuePair<int, int> item2 in _tbProductInfo.ItemId)
				{
					list.Add(new RewardData
					{
						id = (uint)item2.Key,
						count = item2.Value
					});
				}
			}
			else if (_tbItemBase.ItemsShow.Length != 0)
			{
				for (int i = 0; i < _tbItemBase.ItemsShow.Length; i++)
				{
					int[] array = _tbItemBase.ItemsShow[i];
					list.Add(new RewardData
					{
						id = (uint)array[0],
						count = array[1]
					});
				}
			}
			monoData.scrollChestItem.UpdateScrollView(list);
		}
		int num = 0;
		int num2 = 0;
		num2 = ((_tbProductInfo.Time != 0) ? (_tbProductInfo.Time - (int)_productData.Times) : 99);
		if (num2 > 1 && _tbProductInfo.BuyTime != 0)
		{
			num = ((num2 > _tbProductInfo.BuyTime) ? _tbProductInfo.BuyTime : num2);
		}
		else
		{
			num = num2;
		}
		if (num > 1)
		{
			UIUtils.SetActive(monoData.goQuantitySelectorItem.gameObject, flag: true);
			List<int> list2 = new List<int>();
			list2.Add(1);
			for (int j = 0; j < _tbProductInfo.PriceCount.Length; j++)
			{
				_modelShop.GetProductDiscountItemCoust(_productId, j, out var itemId, out var num3);
				int item = (int)_modelItem.GetItemCount(itemId) / num3;
				list2.Add(item);
			}
			_quantitySelectorItem.ForceMaxLimit = num;
			_quantitySelectorItem.SetData(1, list2);
		}
		else
		{
			_sltCount = 1;
			SetPriceBtnItem();
		}
	}

	private void OnRefreshTime()
	{
		RefreshStateAndTime();
	}

	private void RefreshStateAndTime()
	{
		ProductcCountdownState productCountdown = _modelShop.GetProductCountdown(_productId, out var time);
		UIUtils.SetActive(monoData.listPriceBtn.gameObject, productCountdown != ProductcCountdownState.NotArrived);
		UIUtils.SetActive(monoData.goNotArrivedBtn, productCountdown == ProductcCountdownState.NotArrived);
		switch (productCountdown)
		{
		case ProductcCountdownState.NotArrived:
		{
			UIUtils.SetActive(monoData.goTimeTag.gameObject, flag: true);
			UIUtils.SetActive(monoData.goBtnDeco, flag: false);
			_modelShop.SetTagImage(ProductcCountdownState.NotArrived, monoData.imgTimeTag, isSmall: false);
			LocalizationManager.Instance.TryGetLanguage(Util.EnumValue(LanguageID.UnLockTime), out var value2);
			value2 = string.Format(value2, UIUtils.TimeSpan2String(TimeSpan.FromMilliseconds(time)));
			monoData.txtTimeTag.SetText(value2);
			break;
		}
		case ProductcCountdownState.DisCountEnd:
		case ProductcCountdownState.Refresh:
			UIUtils.SetActive(monoData.goTimeTag, flag: true);
			_modelShop.SetTagImage(productCountdown, monoData.imgTimeTag, isSmall: true);
			monoData.txtTimeTag.SetText(UIUtils.TimeSpan2String(TimeSpan.FromMilliseconds(time)));
			break;
		case ProductcCountdownState.End:
		{
			UIUtils.SetActive(monoData.goTimeTag, flag: true);
			_modelShop.SetTagImage(ProductcCountdownState.End, monoData.imgTimeTag, isSmall: true);
			LocalizationManager.Instance.TryGetLanguage(Util.EnumValue(LanguageID.UnLockTime), out var value);
			value = string.Format(value, UIUtils.TimeSpan2String(TimeSpan.FromMilliseconds(time)));
			monoData.txtTimeTag.SetText(value);
			break;
		}
		case ProductcCountdownState.Ended:
			Signals.Get<ShopDataRefreshSignal>().Dispatch();
			break;
		default:
			UIUtils.SetActive(monoData.goTimeTag, flag: false);
			break;
		}
	}

	private void OnValueChanged(int res)
	{
		_sltCount = res;
		SetPriceBtnItem();
	}

	private void SetPriceBtnItem()
	{
		monoData.listPriceBtn.IdleAll();
		if (_tbProductInfo == null)
		{
			return;
		}
		if (_tbProductInfo.RechargeId > 0)
		{
			if (_sltCount != 1)
			{
				int id = _tbProductInfo.Id;
				CSnapLogInstance.Error("致命异常！！！！！付费商品的数量不允许不为一!!!!!" + id);
				id = _tbProductInfo.Id;
				CSnapLogInstance.Error("致命异常！！！！！付费商品的数量不允许不为一!!!!!" + id);
				id = _tbProductInfo.Id;
				CSnapLogInstance.Error("致命异常！！！！！付费商品的数量不允许不为一!!!!!" + id);
				_sltCount = 1;
			}
			StorePurchasePriceBtnItem component = monoData.listPriceBtn.AddListItem().GetComponent<StorePurchasePriceBtnItem>();
			component.SetDataOfPay(_productId, _tbProductInfo.RechargeId, _sltCount);
			component.SetOnClickCallBack((int _) =>
			{
				OnBtnPayClick(_tbProductInfo.RechargeId);
			});
		}
		for (int num = 0; num < _tbProductInfo.PriceCount.Length; num++)
		{
			StorePurchasePriceBtnItem component2 = monoData.listPriceBtn.AddListItem().GetComponent<StorePurchasePriceBtnItem>();
			component2.SetData(_productId, num, _sltCount);
			component2.SetOnClickCallBack(OnBtnOpenClick);
		}
		UIUtils.SetActive(monoData.goBtnDeco, monoData.listPriceBtn.GetItemCount() == 1);
	}

	private void OnBtnOpenClick(int index)
	{
		_modelShop.GetProductDiscountItemCoust(_productId, index, out var itemId, out var num);
		num *= _sltCount;
		if (!_modelItem.CheckIsEnoughTryExChange(itemId, num))
		{
			return;
		}
		bool flag = false;
		int num2 = 0;
		_ = string.Empty;
		RoleInfo role;
		if (_tbItemBase.Type == 105)
		{
			cfg.common.RoleSkin roleSkin = PbConfigManager.GetTables().TbRoleSkin.Get(_tbItemBase.Param1);
			if (roleSkin == null)
			{
				return;
			}
			num2 = roleSkin.RoleId;
			flag = !ModelFacade4All.GetModel<ModelRole>().TryGetRole(num2, out role);
		}
		else if (_tbItemBase.Type == 106)
		{
			num2 = ModelFacade4All.GetModel<ModelSkin>().GetRoleIDByWeaponSkin(_tbItemBase.Param1);
			if (num2 <= 0)
			{
				return;
			}
			flag = !ModelFacade4All.GetModel<ModelRole>().TryGetRole(num2, out role);
		}
		if (flag)
		{
			LocalizationManager.Instance.TryGetLanguage(Util.EnumValue(LanguageID.buyTipsContent), out var value);
			RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(num2);
			LocalizationManager.Instance.TryGetLanguage((ulong)roleBaseConfig.Name.Value, out var value2);
			LocalizationManager.Instance.TryGetLanguage((ulong)_tbItemBase.Name, out var value3);
			value = string.Format(value, value2, value3);
			LocalizationManager.Instance.TryGetLanguage(Util.EnumValue(LanguageID.Tips), out var value4);
			MonoSingleton<UIViewManager>.Instance.ShowMessageBox(value, value4, 0, () =>
			{
				ModelFacade4Lobby.GetModel<ModelShop>().Req_BuyProduct(_tbProductInfo.ShopId, _productId, _sltCount, index);
				CloseUI();
			});
		}
		else
		{
			ModelFacade4Lobby.GetModel<ModelShop>().Req_BuyProduct(_tbProductInfo.ShopId, _productId, _sltCount, index);
			CloseUI();
		}
	}

	private void OnBtnPayClick(int payId)
	{
		if (_sltCount != 1)
		{
			int id = _tbProductInfo.Id;
			CSnapLogInstance.Error("致命异常！！！！！付费商品的数量不允许不为一!!!!!" + id);
			id = _tbProductInfo.Id;
			CSnapLogInstance.Error("致命异常！！！！！付费商品的数量不允许不为一!!!!!" + id);
			id = _tbProductInfo.Id;
			CSnapLogInstance.Error("致命异常！！！！！付费商品的数量不允许不为一!!!!!" + id);
			_sltCount = 1;
		}
		bool flag = false;
		int num = 0;
		_ = string.Empty;
		RoleInfo role;
		if (_tbItemBase.Type == 105)
		{
			cfg.common.RoleSkin roleSkin = PbConfigManager.GetTables().TbRoleSkin.Get(_tbItemBase.Param1);
			if (roleSkin == null)
			{
				return;
			}
			num = roleSkin.RoleId;
			flag = !ModelFacade4All.GetModel<ModelRole>().TryGetRole(num, out role);
		}
		else if (_tbItemBase.Type == 106)
		{
			num = ModelFacade4All.GetModel<ModelSkin>().GetRoleIDByWeaponSkin(_tbItemBase.Param1);
			if (num <= 0)
			{
				return;
			}
			flag = !ModelFacade4All.GetModel<ModelRole>().TryGetRole(num, out role);
		}
		if (flag)
		{
			LocalizationManager.Instance.TryGetLanguage(Util.EnumValue(LanguageID.buyTipsContent), out var value);
			RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(num);
			LocalizationManager.Instance.TryGetLanguage((ulong)roleBaseConfig.Name.Value, out var value2);
			LocalizationManager.Instance.TryGetLanguage((ulong)_tbItemBase.Name, out var value3);
			value = string.Format(value, value2, value3);
			LocalizationManager.Instance.TryGetLanguage(Util.EnumValue(LanguageID.Tips), out var value4);
			MonoSingleton<UIViewManager>.Instance.ShowMessageBox(value, value4, 0, () =>
			{
				ModelFacade4All.GetModel<ModelPay>().Pay(payId);
				CloseUI();
			});
		}
		else
		{
			ModelFacade4All.GetModel<ModelPay>().Pay(payId);
			CloseUI();
		}
	}

	private void OnItemClick()
	{
		if (_tbItemBase.Type != 105 && _tbItemBase.Type != 106)
		{
			return;
		}
		UISkinData uISkinData = new UISkinData();
		uISkinData.skinId = _tbItemBase.Param1;
		Tables tables = PbConfigManager.GetTables();
		if (_tbItemBase.Type == 105)
		{
			uISkinData.uiType = 0;
			cfg.common.RoleSkin roleSkin = tables.TbRoleSkin.Get(_tbItemBase.Param1);
			uISkinData.roleId = roleSkin.RoleId;
		}
		else if (_tbItemBase.Type == 106)
		{
			uISkinData.uiType = 1;
			int weaponId = tables.TbWeaponSkin.Get(_tbItemBase.Param1).WeaponId;
			foreach (RoleBaseConfig data in tables.TbRoleBase.DataList)
			{
				if (data.InitEquip.get_Item(0) == weaponId)
				{
					uISkinData.roleId = data.Id;
					break;
				}
			}
		}
		uISkinData.entry = 1;
		MonoSingleton<UIViewManager>.Instance.OpenScreen("SkinOtherJumpWindowController", uISkinData);
	}

	public List<int> ConvertToFirstElementList(int[][] array)
	{
		if (array == null || array.Length == 0)
		{
			return new List<int>();
		}
		List<int> list = new List<int>(array.Length);
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] != null && array[i].Length != 0)
			{
				list.Add(array[i][0]);
			}
		}
		return list;
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoStorePurchasePanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
