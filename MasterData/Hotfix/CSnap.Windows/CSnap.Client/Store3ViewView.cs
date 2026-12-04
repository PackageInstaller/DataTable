#define LOG_PUBLISH
using CSnap.Core;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class Store3ViewView : StoreViewBase
{
	private MonoStore3View _monoData;

	private ComStorePriceItem _comStorePriceItem;

	private AssetShowItem _assetShowItem;

	[SerializeField]
	private ItemLabelItemView _labelItem;

	protected override void OnViewInit()
	{
		if (_monoData == null)
		{
			_monoData = gameObject.GetComponent<MonoStore3View>();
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
		if (itemsBase == null || itemsBase.Type != 105)
		{
			CSnapLogInstance.Error("商品配置错误");
			return;
		}
		RoleSkin roleSkin = PbConfigManager.GetTables().TbRoleSkin.Get(itemsBase.Param1);
		if (roleSkin == null)
		{
			CSnapLogInstance.Error("商品配置错误");
			return;
		}
		_monoData.txtSkinName.SetTBText(roleSkin.Name);
		SetQualityColor((EItemQuality)itemsBase.Quality);
		RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(roleSkin.RoleId);
		_monoData.txtSkinBeLong.SetTBText(roleBaseConfig.Name);
		_monoData.txtSkinDes.SetTBText(roleSkin.Explain);
		_monoData.imgSkinQuality.color = UIUtils.GetQualityColor((EItemQuality)productList.Quality, false);
		ResourceItem resourceItem = new ResourceItem(itemsBase.Param1, EResourceItemType.RoleSkin);
		if (_labelItem != null)
		{
			_labelItem.RefreshLabel(resourceItem.GetTag(), EItemLabelType.Complete);
		}
		if (_modelShop.TryGetProductData(productList.ShopId, newProductId, out var _))
		{
			bool flag = _modelItem.CheckHaveImportantItem(itemId);
			UIUtils.SetActive(_monoData.btnBuy.gameObject, !flag);
			UIUtils.SetActive(_comStorePriceItem.gameObject, !flag);
			UIUtils.SetActive(_monoData.goSellOut.gameObject, flag);
			if (!flag)
			{
				_comStorePriceItem.SetData(newProductId);
			}
			RefreshPerformanceBtn();
			SetAssetShow(itemId);
		}
	}

	public void SetAssetShow(int id)
	{
		FormationCamera shopSkinCameraPosData = TbFormationCamera.Instance.GetShopSkinCameraPosData();
		FormationCamera shopRoleSkinPosData = TbFormationCamera.Instance.GetShopRoleSkinPosData();
		FormationCamera shopRoleSkinPosData2 = TbFormationCamera.Instance.GetShopRoleSkinPosData();
		_assetShowItem.SetDataAll(id, shopSkinCameraPosData, shopRoleSkinPosData, TableUtils.WeaponSkinsLocationType.ShopLocation, TableUtils.WeaponSkinsLocationType.ShopRotary, shopRoleSkinPosData2);
	}

	private void RefreshPerformanceBtn()
	{
		_modelShop.GetSingleProduct(newProductId, out var itemId, out var _);
		UIUtils.SetActive(_monoData.btnGotoShow.gameObject, _modelItem.HasPropertyListByItemId(itemId));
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
		ModelFacade4All.GetModel<ModelSkin>().ShowSkinShowWindow(itemsBase.Param1, 0);
	}
}
