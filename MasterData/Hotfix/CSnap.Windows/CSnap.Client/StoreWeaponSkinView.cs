#define LOG_PUBLISH
using CSnap.Core;
using CSnap.Gameplay;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class StoreWeaponSkinView : StoreViewBase
{
	private MonoStoreWeaponSkinView _monoData;

	private ComStorePriceItem _comStorePriceItem;

	private AssetShowItem _assetShowItem;

	[SerializeField]
	private ItemLabelItemView _labelItem;

	protected override void OnViewInit()
	{
		if (_monoData == null)
		{
			_monoData = gameObject.GetComponent<MonoStoreWeaponSkinView>();
		}
		if (_comStorePriceItem == null)
		{
			_comStorePriceItem = _monoData.transComStorePriceItem.GetComponent<ComStorePriceItem>();
		}
		if (_assetShowItem == null)
		{
			_assetShowItem = _monoData.AssetShowItem.GetComponent<AssetShowItem>();
		}
		_monoData.btnBuy.onClick.AddListener(OnBtnBuyClick);
		_monoData.btnGotoShow.onClick.AddListener(OnBtnGotoShowClick);
	}

	protected override void OnViewDispose()
	{
		_monoData.scrollList.Clear();
		_monoData.btnBuy.onClick.RemoveListener(OnBtnBuyClick);
		_monoData.btnGotoShow.onClick.RemoveListener(OnBtnGotoShowClick);
	}

	protected override void OnRefreshUI()
	{
		base.OnRefreshUI();
		RefreshShop();
	}

	protected override void SetWindowBg()
	{
		Signals.Get<ChangeStoreWindowBgSignal>().Dispatch(StoreWindowBgState.None, string.Empty);
	}

	private void RefreshShop()
	{
		GetProductList();
		int num = 0;
		for (int i = 0; i < _productList.Count; i++)
		{
			if (newProductId == _productList.get_Item(i))
			{
				num = i;
				break;
			}
		}
		_monoData.scrollList.UpdateScrollView(_productList, num);
		_monoData.scrollList.SetSelectChangeCallback(OnSelectChangeCallback);
		_monoData.scrollList.SetScrollTo(num);
		OnSelectChangeCallback(-1, num);
	}

	private void OnSelectChangeCallback(int oldIndex, int newIndex)
	{
		if (newIndex < 0)
		{
			return;
		}
		newProductId = _productList.get_Item(newIndex);
		ProductList productList = PbConfigManager.GetTables().TbProductList.Get(newProductId);
		_modelShop.GetSingleProduct(newProductId, out var itemId, out var _);
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(itemId);
		if (itemsBase == null || itemsBase.Type != 106)
		{
			CSnapLogInstance.Error("商品配置错误");
			return;
		}
		SetQualityColor((EItemQuality)itemsBase.Quality);
		WeaponSkin weaponSkin = PbConfigManager.GetTables().TbWeaponSkin.Get(itemsBase.Param1);
		if (weaponSkin == null)
		{
			CSnapLogInstance.Error("商品配置错误");
			return;
		}
		WeaponBase weaponBase = PbConfigManager.GetTables().TbWeaponBase.Get(weaponSkin.WeaponId);
		_monoData.txtSkinName.SetTBText(weaponSkin.Name);
		_monoData.txtSkinBeLong.SetTBText(weaponBase.Name);
		_monoData.txtSkinDes.SetTBText(weaponSkin.Explain);
		_monoData.imgSkinQuality.color = UIUtils.GetQualityColor((EItemQuality)productList.Quality, false);
		ResourceItem resourceItem = new ResourceItem(itemsBase.Param1, EResourceItemType.WeaponSkin);
		if (_labelItem != null)
		{
			_labelItem.RefreshLabel(resourceItem.GetTag(), EItemLabelType.Complete);
		}
		if (!_modelShop.TryGetProductData(productList.ShopId, newProductId, out var data))
		{
			return;
		}
		bool flag = _modelItem.CheckHaveImportantItem(itemId);
		UIUtils.SetActive(_monoData.btnBuy.gameObject, !flag);
		UIUtils.SetActive(_comStorePriceItem.gameObject, !flag);
		UIUtils.SetActive(_monoData.goProductDiscountItem.gameObject, !flag);
		UIUtils.SetActive(_monoData.goSellOut.gameObject, flag);
		if (!flag)
		{
			_comStorePriceItem.SetData(newProductId);
			int productDiscount = _modelShop.GetProductDiscount(data);
			UIUtils.SetActive(_monoData.goProductDiscountItem.gameObject, productDiscount != 100);
			if (productDiscount != 100)
			{
				_monoData.txtDiscount.SetText("-" + IntToStringCache.ToStringCached(100 - productDiscount) + "%");
			}
		}
		RefreshPerformanceBtn();
		SetAssetShow(itemId);
	}

	private void RefreshPerformanceBtn()
	{
		_modelShop.GetSingleProduct(newProductId, out var itemId, out var _);
		UIUtils.SetActive(_monoData.btnGotoShow.gameObject, _modelItem.HasPropertyListByItemId(itemId));
	}

	public void SetAssetShow(int id)
	{
		FormationCamera shopWeaponSkinPosData = TbFormationCamera.Instance.GetShopWeaponSkinPosData();
		FormationCamera bPPreviewRoleData = TbFormationCamera.Instance.GetBPPreviewRoleData();
		FormationCamera lotteryTrailingPosData = TbFormationCamera.Instance.GetLotteryTrailingPosData();
		_assetShowItem.SetDataAll(id, shopWeaponSkinPosData, bPPreviewRoleData, TableUtils.WeaponSkinsLocationType.ShopLocation, TableUtils.WeaponSkinsLocationType.ShopRotary, lotteryTrailingPosData);
	}

	private void OnBtnBuyClick()
	{
		if (newProductId == 0)
		{
			CSnapLogInstance.Error("为设置商品id");
		}
		else
		{
			_modelShop.ShowStorePurchasePanelController(newProductId);
		}
	}

	private void OnBtnGotoShowClick()
	{
		_modelShop.GetSingleProduct(newProductId, out var itemId, out var _);
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(itemId);
		int num = 0;
		if (itemsBase.Type == 105)
		{
			num = 0;
		}
		else
		{
			if (itemsBase.Type != 106)
			{
				return;
			}
			num = 1;
		}
		ModelFacade4All.GetModel<ModelSkin>().ShowSkinShowWindow(itemsBase.Param1, num);
	}
}
