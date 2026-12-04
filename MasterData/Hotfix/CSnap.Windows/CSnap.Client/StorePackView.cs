#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using Model;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class StorePackView : StoreViewBase
{
	private MonoStorePackView _monoData;

	private List<RewardData> _showItemList = new List<RewardData>();

	private List<int> _childProductList = new List<int>();

	private ComStorePriceItem _comStorePriceItem;

	private int currentIndex;

	private bool _IsExpand;

	private AssetShowItem _assetShowItem;

	[SerializeField]
	private ItemLabelItemView _labelItem;

	private string Ani_StorePackView_Open_In = "Ani_StorePackView_Open_In";

	private string Ani_StorePackView_Open_Out = "Ani_StorePackView_Open_Out";

	protected override void OnViewInit()
	{
		if (_monoData == null)
		{
			_monoData = gameObject.GetComponent<MonoStorePackView>();
		}
		if (_assetShowItem == null)
		{
			_assetShowItem = _monoData.AssetShowItem.GetComponent<AssetShowItem>();
		}
		if (_comStorePriceItem == null)
		{
			_comStorePriceItem = _monoData.transComStorePriceItem.GetComponent<ComStorePriceItem>();
		}
		_monoData.btnBuy.onClick.AddListener(OnBtnBuyClick);
		_monoData.btnExpand.onClick.AddListener(OnBtnExpandClick);
		_monoData.btnFold.onClick.AddListener(OnBtnFoldClick);
		_monoData.btnGotoShow.onClick.AddListener(OnBtnGotoShowClick);
		_monoData.btnBuySingle.onClick.AddListener(OnSingleBuyBtnClick);
		Signals.Get<RefreshStoreRechargeRebateUISignal>().AddListener(OnRefreshUI);
		UIUtils.SetActive(_monoData.btnExpand.gameObject, flag: false);
		UIUtils.SetActive(_monoData.btnFold.gameObject, flag: false);
	}

	protected override void OnViewDispose()
	{
		_monoData.scrollList.Clear();
		_monoData.btnBuy.onClick.RemoveListener(OnBtnBuyClick);
		_monoData.btnExpand.onClick.RemoveListener(OnBtnExpandClick);
		_monoData.btnFold.onClick.RemoveListener(OnBtnFoldClick);
		_monoData.btnGotoShow.onClick.RemoveListener(OnBtnGotoShowClick);
		_monoData.btnBuySingle.onClick.RemoveListener(OnSingleBuyBtnClick);
		Signals.Get<RefreshStoreRechargeRebateUISignal>().RemoveListener(OnRefreshUI);
	}

	protected override void SetWindowBg()
	{
		Signals.Get<ChangeStoreWindowBgSignal>().Dispatch(StoreWindowBgState.None, string.Empty);
		FormationCamera skinCameraData = TbFormationCamera.Instance.GetSkinCameraData();
		RoleDetailsGoController.Instance.SetCameraPos(skinCameraData, 0f);
	}

	protected override void OnProductRefresh(int productId)
	{
		RefreshShop(isInit: false);
	}

	protected override void OnRefreshUI()
	{
		base.OnRefreshUI();
		GetProductList();
		RefreshShop(isInit: true);
	}

	private void RefreshShop(bool isInit)
	{
		int num = 0;
		List<int> list = new List<int>();
		for (int i = 0; i < _productList.Count; i++)
		{
			ProductList productList = PbConfigManager.GetTables().TbProductList.Get(_productList.get_Item(i));
			if (productList.Suitpackage.Count <= 0)
			{
				continue;
			}
			foreach (int item in productList.Suitpackage)
			{
				list.Add(item);
			}
		}
		foreach (int item2 in list)
		{
			_productList.Remove(item2);
		}
		for (int j = 0; j < _productList.Count; j++)
		{
			if (newProductId == _productList.get_Item(j))
			{
				num = j;
				break;
			}
		}
		if (!isInit)
		{
			_monoData.scrollList.UpdateScrollView(_productList);
			_monoData.scrollList.SetScrollTo(num);
			OnSelectChangeCallback(num, num);
		}
		else
		{
			_monoData.scrollList.UpdateScrollView(_productList, num);
			_monoData.scrollList.SetSelectChangeCallback(OnSelectChangeCallback);
			_monoData.scrollList.SetScrollTo(num);
			OnSelectChangeCallback(-1, num);
		}
	}

	private void OnSelectChangeCallback(int oldIndex, int newIndex)
	{
		if (newIndex < 0)
		{
			return;
		}
		if (oldIndex >= 0)
		{
			currentIndex = 0;
		}
		newProductId = _productList.get_Item(newIndex);
		ProductList productList = PbConfigManager.GetTables().TbProductList.Get(newProductId);
		_monoData.txtSubTiltle.SetTBText(productList.ProductName);
		_modelShop.GetSingleProduct(newProductId, out var itemId, out var _);
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(itemId);
		_showItemList.Clear();
		_childProductList.Clear();
		int[][] itemsShow = itemsBase.ItemsShow;
		foreach (int[] array in itemsShow)
		{
			_showItemList.Add(new RewardData((uint)array[0], array[1]));
		}
		_showItemList.Sort(UIUtils.CommonRewardItemSort);
		if (_showItemList.Count == 0)
		{
			foreach (KeyValuePair<int, int> item in productList.ItemId)
			{
				_showItemList.Add(new RewardData((uint)item.Key, item.Value));
			}
			foreach (int item2 in productList.Suitpackage)
			{
				_childProductList.Add(item2);
			}
		}
		if (!_modelShop.TryGetProductData(productList.ShopId, newProductId, out var data))
		{
			return;
		}
		bool flag = false;
		if (productList.ItemId.Count > 1)
		{
			flag = _modelShop.CheckAutoFixProductBuy(newProductId, out var notGetCount);
			if (notGetCount >= 1)
			{
				UIUtils.SetActive(_monoData.btnBuySingle.gameObject, flag: true);
			}
			else
			{
				UIUtils.SetActive(_monoData.btnBuySingle.gameObject, flag: false);
			}
		}
		else
		{
			flag = _modelShop.ChackProductBuy(newProductId, out var _);
			UIUtils.SetActive(_monoData.btnBuySingle.gameObject, flag: false);
		}
		if (!flag)
		{
			UIUtils.SetActive(_monoData.btnBuy.gameObject, flag: false);
			UIUtils.SetActive(_comStorePriceItem.gameObject, flag: false);
			UIUtils.SetActive(_monoData.goProductDiscountItem.gameObject, flag: false);
			UIUtils.SetActive(_monoData.goSellOut.gameObject, flag: true);
			_monoData.txtEnter.SetTBText(219);
			UIUtils.SetActive(_monoData.goSave.gameObject, flag: false);
		}
		else
		{
			UIUtils.SetActive(_monoData.btnBuy.gameObject, flag: true);
			UIUtils.SetActive(_comStorePriceItem.gameObject, flag: true);
			UIUtils.SetActive(_monoData.goSellOut.gameObject, flag: false);
			int productDiscount = _modelShop.GetProductDiscount(data);
			UIUtils.SetActive(_monoData.goProductDiscountItem.gameObject, productDiscount != 100);
			UIUtils.SetActive(_monoData.goSave.gameObject, productDiscount != 100);
			if (productDiscount != 100)
			{
				_monoData.txtDiscount.SetText("-" + IntToStringCache.ToStringCached(100 - productDiscount) + "%");
			}
		}
		RefreshBuyBtn();
		_monoData.scrollRewardList.Clear();
		_monoData.scrollRewardList.UpdateScrollView(_showItemList, currentIndex);
		_monoData.scrollRewardList.SetSelectChangeCallback(OnSelectItemChangeCallback);
		_monoData.scrollRewardList.SetScrollTo(currentIndex);
		OnSelectItemChangeCallback(-1, currentIndex);
		if (productList.Suitpackage.Count > 0)
		{
			for (int j = 0; j < _monoData.scrollRewardList.DataCount; j++)
			{
				if (j >= _childProductList.Count)
				{
					StoreBoxShowItemCell storeBoxShowItemCell = _monoData.scrollRewardList.GetItem(j) as StoreBoxShowItemCell;
					if (storeBoxShowItemCell != null)
					{
						storeBoxShowItemCell.SetIsFree(isFree: true);
					}
				}
			}
		}
		if (_IsExpand)
		{
			RefrshExpand(isExpand: false);
			RefreshShop(isInit: false);
		}
	}

	private void OnSelectItemChangeCallback(int oldIndex, int newIndex)
	{
		currentIndex = newIndex;
		RewardData rewardData = _showItemList.get_Item(currentIndex);
		int id = (int)rewardData.id;
		RefreshSingleBtn();
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(id);
		if (itemsBase == null)
		{
			CSnapLogInstance.Error($"这个展示道具在道具表中找不到：newProductId:{newProductId} newItemId:{id} ");
			return;
		}
		if (rewardData.count > 1)
		{
			LocalizationManager.Instance.TryGetLanguage((ulong)itemsBase.Name, out var value);
			_monoData.txtTitle.text = $"{value}×{rewardData.count}";
		}
		else
		{
			_monoData.txtTitle.SetTBText(itemsBase.Name);
		}
		_monoData.imgSkinQuality.color = UIUtils.GetQualityColor(itemsBase.Quality);
		SetDataByShop(id);
		SetQualityColor((EItemQuality)itemsBase.Quality);
		ResourceItem resourceItem = null;
		switch (itemsBase.Type)
		{
		case 105:
		{
			RoleSkin roleSkin = PbConfigManager.GetTables().TbRoleSkin.Get(itemsBase.Param1);
			UIUtils.SetActive(_monoData.btnGotoShow.gameObject, _modelItem.HasPerformaceListByItemId(id));
			RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(roleSkin.RoleId);
			UIUtils.SetActive(_monoData.txtRoleName.gameObject, flag: true);
			_monoData.txtRoleName.SetTBText(roleBaseConfig.Name);
			_monoData.txtTitle.text = GetSubTitle(_monoData.txtTitle.text);
			resourceItem = new ResourceItem(itemsBase.Param1, EResourceItemType.RoleSkin);
			if (_labelItem != null)
			{
				_labelItem.RefreshLabel(resourceItem.GetTag(), EItemLabelType.Complete);
			}
			break;
		}
		case 106:
		{
			WeaponSkin weaponSkin = PbConfigManager.GetTables().TbWeaponSkin.Get(itemsBase.Param1);
			UIUtils.SetActive(_monoData.btnGotoShow.gameObject, _modelItem.HasPerformaceListByItemId(id));
			WeaponBase weaponBase = PbConfigManager.GetTables().TbWeaponBase.Get(weaponSkin.WeaponId);
			UIUtils.SetActive(_monoData.txtRoleName.gameObject, flag: true);
			_monoData.txtRoleName.SetTBText(weaponBase.Name);
			_monoData.txtTitle.text = GetSubTitle(_monoData.txtTitle.text);
			_monoData.txtRoleName.SetTBText(weaponBase.Name);
			resourceItem = new ResourceItem(itemsBase.Param1, EResourceItemType.WeaponSkin);
			if (_labelItem != null)
			{
				_labelItem.RefreshLabel(resourceItem.GetTag(), EItemLabelType.Complete);
			}
			break;
		}
		case 130:
			resourceItem = new ResourceItem(itemsBase.Param1, EResourceItemType.TrailingEffect);
			if (_labelItem != null)
			{
				_labelItem.RefreshLabel(resourceItem.GetTag(), EItemLabelType.Complete);
			}
			break;
		case 102:
		case 103:
		case 120:
		case 121:
		case 126:
		case 127:
		case 128:
		case 129:
			resourceItem = new ResourceItem(itemsBase.Param1, EResourceItemType.Decoration);
			if (_labelItem != null)
			{
				_labelItem.RefreshLabel(resourceItem.GetTag(), EItemLabelType.Complete);
			}
			UIUtils.SetActive(_monoData.txtRoleName.gameObject, flag: false);
			UIUtils.SetActive(_monoData.btnGotoShow.gameObject, flag: false);
			break;
		default:
			UIUtils.SetActive(_monoData.btnGotoShow.gameObject, flag: false);
			UIUtils.SetActive(_monoData.txtRoleName.gameObject, flag: false);
			break;
		}
	}

	private string GetSubTitle(string str)
	{
		int num = str.IndexOf('：');
		if (num >= 0 && num + 1 < str.Length)
		{
			return str.Substring(num + 1);
		}
		return str;
	}

	private void RefrshExpand(bool isExpand)
	{
		_IsExpand = isExpand;
		if (isExpand)
		{
			Signals.Get<ChangeStoreWindowBgAnimSignal>().Dispatch(StoreWindowBgState.Common, string.Empty, arg3: true);
			_monoData.scrollList.transform.SetParent(_monoData.transExpand, worldPositionStays: false);
			LayoutRebuilder.ForceRebuildLayoutImmediate(_monoData.transExpand.GetComponent<RectTransform>());
			Anim.Play(Ani_StorePackView_Open_In);
		}
		else
		{
			Signals.Get<ChangeStoreWindowBgAnimSignal>().Dispatch(StoreWindowBgState.None, string.Empty, arg3: true);
			_monoData.scrollList.transform.SetParent(_monoData.transFold, worldPositionStays: false);
			LayoutRebuilder.ForceRebuildLayoutImmediate(_monoData.transFold.GetComponent<RectTransform>());
			Anim.Play(Ani_StorePackView_Open_Out);
		}
		_monoData.scrollList.InitScrollView();
	}

	private void RefreshSingleBtn()
	{
		if (currentIndex >= _childProductList.Count)
		{
			if (_childProductList.Count > 0)
			{
				_monoData.btnBuySingle.isGrey = true;
				_monoData.btnBuySingle.interactable = false;
				_monoData.txtGrey.gameObject.SetActive(value: true);
				_monoData.txtSingle.gameObject.SetActive(value: false);
				_monoData.goSingleCost.SetActive(value: false);
				_monoData.txtGrey.SetText(53305uL);
			}
			else
			{
				UIUtils.SetActive(_monoData.btnBuySingle.gameObject, flag: false);
			}
			return;
		}
		ProductList productList = PbConfigManager.GetTables().TbProductList.Get(newProductId);
		if (!CheckProduckIsLaunch(productList))
		{
			_monoData.btnBuySingle.isGrey = true;
			return;
		}
		if (productList.Suitpackage.Count <= 0)
		{
			UIUtils.SetActive(_monoData.btnBuySingle.gameObject, flag: false);
			return;
		}
		_monoData.btnBuySingle.isGrey = false;
		_monoData.btnBuySingle.interactable = true;
		UIUtils.SetActive(_monoData.btnBuySingle.gameObject, flag: true);
		int key = _childProductList.get_Item(currentIndex);
		ProductList productList2 = PbConfigManager.GetTables().TbProductList.Get(key);
		_modelShop.CheckAutoFixProductBuy(newProductId, out var notGetCount);
		_monoData.txtGrey.gameObject.SetActive(value: false);
		_monoData.txtSingle.gameObject.SetActive(value: true);
		_monoData.goSingleCost.SetActive(value: true);
		if (notGetCount <= 1)
		{
			_monoData.btnBuySingle.isGrey = true;
			UIUtils.SetActive(_monoData.btnBuySingle.gameObject, flag: false);
			_monoData.btnBuySingle.interactable = false;
		}
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(productList2.PriceCount[0][0]);
		_monoData.txtSingleCost.SetText(UIUtils.GetTextCost(itemsBase.Id, productList2.PriceCount[0][1]));
		UIUtils.SetImageAsync(itemsBase.Icon, _monoData.imgIcon01);
	}

	private void RefreshBuyBtn()
	{
		ProductList productList = PbConfigManager.GetTables().TbProductList.Get(newProductId);
		if (!CheckProduckIsLaunch(productList))
		{
			UIUtils.SetActive(_monoData.goSellOut.gameObject, flag: true);
			UIUtils.SetActive(_monoData.btnBuy.gameObject, flag: false);
			_monoData.txtEnter.SetTBText(165014);
			return;
		}
		UIUtils.SetActive(_monoData.btnBuy.gameObject, !_monoData.goSellOut.gameObject.activeInHierarchy);
		if (productList.RechargeId > 0)
		{
			Recharge recharge = PbConfigManager.GetTables().TbRecharge.Get(productList.RechargeId);
			string localCurrencySymbol = UIUtils.GetLocalCurrencySymbol();
			if (recharge != null)
			{
				_monoData.txtBuyCost.SetText(localCurrencySymbol + " " + recharge.PayPriceUs);
				UIUtils.SetActive(_monoData.imgIcon02.gameObject, flag: false);
			}
		}
		else
		{
			ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(productList.PriceCount[0][0]);
			UIUtils.SetActive(_monoData.imgIcon02.gameObject, flag: true);
			UIUtils.SetImageAsync(itemsBase.Icon, _monoData.imgIcon02);
			float autoFixProductPrice = _modelShop.GetAutoFixProductPrice(newProductId);
			_monoData.txtBuyCost.SetText(UIUtils.GetTextCost(itemsBase.Id, (int)autoFixProductPrice));
			int num = (int)_modelShop.GetAutoFixProductPrice(newProductId, isSavePrice: true);
			string text = string.Format(UIUtils.GetLanguageText(8297) + "<color=#25f1ce>{0}</color>{1}", num, UIUtils.GetLanguageText(itemsBase.Name));
			_monoData.txtSave.SetText(text);
		}
	}

	private bool CheckProduckIsLaunch(ProductList productData)
	{
		long serverTimeStampMs = Util.GetServerTimeStampMs();
		long num = Util.TBConvertToUnixTimestampMs(productData.ListeningEndTime, productData.IsLocalTime);
		long num2 = Util.TBConvertToUnixTimestampMs(productData.ListeningStartTime, productData.IsLocalTime);
		if (serverTimeStampMs > num)
		{
			return false;
		}
		if (serverTimeStampMs < num2)
		{
			return false;
		}
		return true;
	}

	public void SetDataByShop(int id)
	{
		FormationCamera skinCameraData = TbFormationCamera.Instance.GetSkinCameraData();
		FormationCamera storePackRolePosData = TbFormationCamera.Instance.GetStorePackRolePosData();
		FormationCamera lotteryTrailingPosData = TbFormationCamera.Instance.GetLotteryTrailingPosData();
		_assetShowItem.SetDataAll(id, skinCameraData, storePackRolePosData, TableUtils.WeaponSkinsLocationType.ShopgiftLocation, TableUtils.WeaponSkinsLocationType.BPShopgiftRotary, lotteryTrailingPosData);
	}

	private void OnBtnBuyClick()
	{
		if (!CheckAllProductIsGet())
		{
			if (newProductId == 0)
			{
				CSnapLogInstance.Error("未设置商品id");
			}
			else
			{
				_modelShop.ShowStorePurchasePanelController(newProductId);
			}
		}
	}

	private bool CheckAllProductIsGet()
	{
		foreach (int product in _modelShop.GetProductList(newProductId))
		{
			if (!_modelShop.CheckItemIsGet(product))
			{
				return false;
			}
		}
		return true;
	}

	private void OnSingleBuyBtnClick()
	{
		if (!CheckAllProductIsGet() && currentIndex <= _childProductList.Count && currentIndex != -1)
		{
			int productId = _childProductList.get_Item(currentIndex);
			_modelShop.ShowStorePurchasePanelController(productId);
		}
	}

	private void OnBtnFoldClick()
	{
		RefrshExpand(isExpand: false);
		RefreshShop(isInit: false);
	}

	private void OnBtnExpandClick()
	{
		RefrshExpand(isExpand: true);
		RefreshShop(isInit: false);
	}

	private void OnBtnGotoShowClick()
	{
		int id = (int)_showItemList.get_Item(currentIndex).id;
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(id);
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
