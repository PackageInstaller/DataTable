#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using Model;
using cfg.common;
using com.csnap.framework.asset;

namespace CSnap.Client;

public class StoreBoxPageView : StoreViewBase
{
	private enum StreakLanguageID
	{
		Default = 2252,
		DoubleKill = 18032,
		QuadraKill = 18087
	}

	private MonoStoreBoxPageView monoData;

	private List<RewardData> _showItemList = new List<RewardData>();

	private ComStorePriceItem _comStorePriceItem;

	private string _subTag;

	private int currentIndex;

	protected override void OnViewInit()
	{
		if (monoData == null)
		{
			monoData = gameObject.GetComponent<MonoStoreBoxPageView>();
		}
		if (_comStorePriceItem == null)
		{
			_comStorePriceItem = monoData.transComStorePriceItem.GetComponent<ComStorePriceItem>();
		}
		currentIndex = 0;
		monoData.btnBuy.onClick.AddListener(OnBtnBuyClick);
		Signals.Get<RoleDetailWeaponStreakKillChanged>().AddListener(RefreshCurWeaponKillDesc);
	}

	protected override void OnViewDispose()
	{
		monoData.scrollList.Clear();
		currentIndex = 0;
		monoData.btnBuy.onClick.RemoveListener(OnBtnBuyClick);
		Signals.Get<RoleDetailWeaponStreakKillChanged>().RemoveListener(RefreshCurWeaponKillDesc);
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
		monoData.scrollList.UpdateScrollView(_productList, num);
		monoData.scrollList.SetSelectChangeCallback(OnSelectChangeCallback);
		monoData.scrollList.SetScrollTo(num);
		OnSelectChangeCallback(-1, num);
	}

	private void OnSelectChangeCallback(int oldIndex, int newIndex)
	{
		if (newIndex < 0)
		{
			return;
		}
		_ = 0;
		newProductId = _productList.get_Item(newIndex);
		ProductList productList = PbConfigManager.GetTables().TbProductList.Get(newProductId);
		monoData.txtSkinName.SetTBText(productList.ProductName);
		_modelShop.GetSingleProduct(newProductId, out var itemId, out var _);
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(itemId);
		if (itemsBase == null || itemsBase.Type != 124)
		{
			CSnapLogInstance.Error("商品配置错误");
			return;
		}
		monoData.txtSkinDes.SetTBText(productList.ProductDesc);
		monoData.imgSkinQuality.color = UIUtils.GetQualityColor(itemsBase.Quality);
		_showItemList.Clear();
		int[][] itemsShow = itemsBase.ItemsShow;
		foreach (int[] array in itemsShow)
		{
			_showItemList.Add(new RewardData((uint)array[0], array[1]));
		}
		if (!_modelShop.TryGetProductData(productList.ShopId, newProductId, out var data))
		{
			return;
		}
		bool flag = productList.Time > 0 && productList.Time - (int)data.Times <= 0;
		UIUtils.SetActive(monoData.btnBuy.gameObject, !flag);
		UIUtils.SetActive(_comStorePriceItem.gameObject, !flag);
		UIUtils.SetActive(monoData.goProductDiscountItem.gameObject, !flag);
		UIUtils.SetActive(monoData.goSellOut.gameObject, flag);
		if (!flag)
		{
			_comStorePriceItem.SetData(newProductId);
			int productDiscount = _modelShop.GetProductDiscount(data);
			UIUtils.SetActive(monoData.goProductDiscountItem.gameObject, productDiscount != 100);
			if (productDiscount != 100)
			{
				monoData.txtDiscount.SetText("-" + IntToStringCache.ToStringCached(100 - productDiscount) + "%");
			}
		}
		currentIndex = 0;
		monoData.scrollRewardList.Clear();
		monoData.scrollRewardList.UpdateScrollView(_showItemList, currentIndex);
		monoData.scrollRewardList.SetSelectChangeCallback(OnSelectItemChangeCallback);
		monoData.scrollRewardList.SetScrollTo(currentIndex);
		OnSelectItemChangeCallback(-1, currentIndex);
	}

	private void OnSelectItemChangeCallback(int oldIndex, int newIndex)
	{
		monoData.goSkinKillDesc.SetActive(value: false);
		currentIndex = newIndex;
		int id = (int)_showItemList.get_Item(currentIndex).id;
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(id);
		if (itemsBase == null)
		{
			CSnapLogInstance.Error($"这个展示道具在道具表中找不到：newProductId:{newProductId} newItemId:{id}");
			return;
		}
		SetQualityColor((EItemQuality)itemsBase.Quality);
		if (itemsBase.Type == 105)
		{
			RefreshRole(id, currentIndex);
		}
		else if (itemsBase.Type == 106)
		{
			RefreshWeapon(id, currentIndex);
		}
	}

	private void RefreshWeapon(int weaponSkinItemId, int newIndex)
	{
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(weaponSkinItemId);
		WeaponSkin weaponSkin = PbConfigManager.GetTables().TbWeaponSkin.Get(itemsBase.Param1);
		if (weaponSkin == null)
		{
			CSnapLogInstance.Error("商品配置错误");
			return;
		}
		if (AssetManagerSetting.LoadSetting().IsUseSubpackage() && string.IsNullOrEmpty(_subTag))
		{
			currentIndex = 0;
		}
		FormationCamera skinWeaponCameraData = TbFormationCamera.Instance.GetSkinWeaponCameraData();
		RoleDetailsGoController.Instance.SetCameraPos(skinWeaponCameraData, 0f);
		RoleDetailsGoController.Instance.UpdateWeaponPos(1);
		RoleDetailsGoController.Instance.SetWeaponOffsetPointType(2);
		RoleDetailsGoController.Instance.RefreshWeaponInfo(weaponSkin.WeaponId, weaponSkin.Id, isShowEffect: true, playKillEffect: true);
	}

	private void RefreshCurWeaponKillDesc(int streakState)
	{
		monoData.goSkinKillDesc.SetActive(value: true);
		switch (streakState)
		{
		case 0:
			monoData.txtKillDesc.SetText(Util.EnumValue(StreakLanguageID.Default));
			break;
		case 1:
			monoData.txtKillDesc.SetText(Util.EnumValue(StreakLanguageID.DoubleKill));
			break;
		case 2:
			monoData.txtKillDesc.SetText(Util.EnumValue(StreakLanguageID.QuadraKill));
			break;
		}
	}

	private void RefreshRole(int roleSkinItemId, int newIndex)
	{
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(roleSkinItemId);
		RoleSkin roleSkin = PbConfigManager.GetTables().TbRoleSkin.Get(itemsBase.Param1);
		if (roleSkin == null)
		{
			CSnapLogInstance.Error("商品配置错误");
			return;
		}
		FormationCamera jumpRoleSkinCameraData = TbFormationCamera.Instance.GetJumpRoleSkinCameraData();
		RoleDetailsGoController.Instance.SetCameraPos(jumpRoleSkinCameraData, 0f);
		FormationCamera jumpRoleSkinRolePosData = TbFormationCamera.Instance.GetJumpRoleSkinRolePosData();
		RoleDetailsGoController.Instance.UpdateRolePos(jumpRoleSkinRolePosData);
		RoleDetailsGoController.Instance.ChangeRoleSkin(roleSkin.RoleId, roleSkin.Id);
		RoleDetailsGoController.Instance.PlayRoleTimeline();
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

	private void OnAssetsTagCompletedSignal(string tagName)
	{
		OnSelectItemChangeCallback(-1, currentIndex);
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		if (monoData == null)
		{
			monoData = gameObject.GetComponent<MonoStoreBoxPageView>();
		}
		monoData.SubpackageProgress.OnOpen();
	}

	protected override void OnClose()
	{
		base.OnClose();
		monoData.SubpackageProgress.OnClose();
	}
}
