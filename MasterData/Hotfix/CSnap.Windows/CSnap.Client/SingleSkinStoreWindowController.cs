#define LOG_PUBLISH
using System;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using Model;
using ProtoObject;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class SingleSkinStoreWindowController : AWindowController
{
	private enum LanguageID
	{
		UnLockTime = 603,
		CurBuyCount = 507,
		Tips = 711,
		buyTipsContent = 600,
		NotArrived = 165014
	}

	private enum SkinUIState
	{
		Role,
		Weapon
	}

	private enum BtnUIState
	{
		None,
		NotArrived,
		Normal,
		Sellout
	}

	private enum StreakKillLanguageID
	{
		Default = 2252,
		DoubleKill = 18032,
		QuadraKill = 18087
	}

	private MonoSingleSkinStoreWindowController monoData;

	protected ModelShop _modelShop;

	protected ModelItem _modelItem;

	[SerializeField]
	private ItemLabelItemView _labelItem;

	[SerializeField]
	private SkinQualityItemView _qualityItem;

	private int _productId;

	private int _itemId;

	private int _itemCount;

	private ProductList _tbProductList;

	private Product _productData;

	private ItemsBase _tbItemBase;

	private AssetShowItem _assetShowItem;

	private int _sltCount = 1;

	private uint _timerId;

	private SkinUIState _skinUIState;

	private BtnUIState _btnUIState;

	protected override void OnOpen()
	{
		if (_modelShop == null)
		{
			_modelShop = ModelFacade4Lobby.GetModel<ModelShop>();
		}
		if (_modelItem == null)
		{
			_modelItem = ModelFacade4All.GetModel<ModelItem>();
		}
		if (_assetShowItem == null)
		{
			_assetShowItem = monoData.AssetShowItem.GetComponent<AssetShowItem>();
		}
		if (Data != null)
		{
			StoreParameterData storeParameterData = Data as StoreParameterData;
			_productId = storeParameterData.productId;
		}
		monoData.goSkinKillDesc.SetActive(value: false);
		_btnUIState = BtnUIState.None;
		monoData.ComTitleBar.SetReturnCallBack(() =>
		{
			_productId = 0;
			CloseUI();
		});
		Signals.Get<ProductDataRefreshSignal>().AddListener(OnProductRefresh);
		Signals.Get<RoleDetailWeaponStreakKillChanged>().AddListener(RefreshCurWeaponKillDesc);
	}

	protected override void OnReset()
	{
		if (_productId <= 0)
		{
			return;
		}
		_tbProductList = PbConfigManager.GetTables().TbProductList.Get(_productId);
		if (_modelShop.TryGetProductData(_tbProductList.ShopId, _productId, out _productData))
		{
			_modelShop.GetSingleProduct(_productId, out _itemId, out _itemCount);
			_tbItemBase = PbConfigManager.GetTables().TbItemsBase.Get(_itemId);
			RefreshUI(_productId);
			if (_timerId != 0)
			{
				MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
				_timerId = 0u;
			}
			_timerId = MonoSingleton<TimerManager>.Instance.AddTimer(OnRefreshTime, 0f, -1, 1f);
		}
	}

	protected override void OnClose()
	{
		Signals.Get<ProductDataRefreshSignal>().RemoveListener(OnProductRefresh);
		Signals.Get<RoleDetailWeaponStreakKillChanged>().RemoveListener(RefreshCurWeaponKillDesc);
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
	}

	private void RefreshCurWeaponKillDesc(int streakState)
	{
		monoData.goSkinKillDesc.SetActive(value: true);
		switch (streakState)
		{
		case 0:
			monoData.txtSkinKillDes.SetText(Util.EnumValue(StreakKillLanguageID.Default));
			break;
		case 1:
			monoData.txtSkinKillDes.SetText(Util.EnumValue(StreakKillLanguageID.DoubleKill));
			break;
		case 2:
			monoData.txtSkinKillDes.SetText(Util.EnumValue(StreakKillLanguageID.QuadraKill));
			break;
		}
	}

	private void RefreshUI(int productId)
	{
		_productId = productId;
		FormationCamera formationCamera = null;
		if (_tbItemBase.Type == 105)
		{
			RefreshRole();
			formationCamera = TbFormationCamera.Instance.GetJumpRoleSkinCameraData();
		}
		else if (_tbItemBase.Type == 106 || _tbItemBase.Type == 110)
		{
			RefreshWeapon();
			formationCamera = TbFormationCamera.Instance.GetJumpWeaponSkinCameraData();
		}
		RefreshPerformanceBtn();
		monoData.ComTitleBar.ClearResourceBar();
		for (int i = 0; i < _tbProductList.PriceCount.Length; i++)
		{
			int[] array = _tbProductList.PriceCount[i];
			monoData.ComTitleBar.SetResBarItemId(array[0]);
		}
		monoData.ComTitleBar.ResBarApply();
		if (formationCamera == null)
		{
			formationCamera = TbFormationCamera.Instance.GetJumpRoleSkinCameraData();
		}
		FormationCamera jumpRoleSkinRolePosData = TbFormationCamera.Instance.GetJumpRoleSkinRolePosData();
		_assetShowItem.SetDataAll(_tbItemBase.Id, formationCamera, jumpRoleSkinRolePosData, TableUtils.WeaponSkinsLocationType.ThirdLocation, TableUtils.WeaponSkinsLocationType.ThirdRotary, formationCamera);
	}

	private void RefreshRole()
	{
		if (_tbItemBase == null || _tbItemBase.Type != 105)
		{
			CSnapLogInstance.Error("商品配置错误");
			return;
		}
		cfg.common.RoleSkin roleSkin = PbConfigManager.GetTables().TbRoleSkin.Get(_tbItemBase.Param1);
		if (roleSkin == null)
		{
			CSnapLogInstance.Error("商品配置错误");
			return;
		}
		RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(roleSkin.RoleId);
		monoData.txtSkinName.SetTBText(roleSkin.Name);
		monoData.txtRoleName.SetTBText(roleBaseConfig.Name);
		monoData.txtSkinDes.SetTBText(roleSkin.Explain);
		SetQualityColor((EItemQuality)_tbProductList.Quality);
		ResourceItem resourceItem = new ResourceItem(_tbItemBase.Id);
		if (_labelItem != null)
		{
			_labelItem.RefreshLabel(resourceItem.GetTag(), EItemLabelType.Complete);
		}
		if (_qualityItem != null)
		{
			_qualityItem.SetQuality(_tbProductList.Quality);
		}
	}

	private void RefreshWeapon()
	{
		if (_tbItemBase != null)
		{
			int type = _tbItemBase.Type;
			if (type == 106 || type == 110)
			{
				cfg.common.WeaponSkin weaponSkin = PbConfigManager.GetTables().TbWeaponSkin.Get(_tbItemBase.Param1);
				if (weaponSkin == null)
				{
					CSnapLogInstance.Error("商品配置错误");
					return;
				}
				WeaponBase weaponBase = PbConfigManager.GetTables().TbWeaponBase.Get(weaponSkin.WeaponId);
				monoData.txtRoleName.SetTBText(weaponBase.Name);
				monoData.txtSkinDes.SetTBText(weaponSkin.Explain);
				monoData.txtSkinName.SetTBText(weaponSkin.Name);
				SetQualityColor((EItemQuality)_tbProductList.Quality);
				ResourceItem resourceItem = new ResourceItem(_tbItemBase.Id);
				if (_labelItem != null)
				{
					_labelItem.RefreshLabel(resourceItem.GetTag(), EItemLabelType.Complete);
				}
				if (_qualityItem != null)
				{
					_qualityItem.SetQuality(_tbProductList.Quality);
				}
				return;
			}
		}
		CSnapLogInstance.Error("商品配置错误");
	}

	private void OnRefreshTime()
	{
		RefreshBtnState();
	}

	private void RefreshBtnState()
	{
		if (_modelShop.GetProductCountdown(_productId, out var time) == ProductcCountdownState.NotArrived)
		{
			LocalizationManager.Instance.TryGetLanguage(Util.EnumValue(LanguageID.UnLockTime), out var value);
			value = string.Format(value, UIUtils.TimeSpan2String(TimeSpan.FromMilliseconds(time)));
			monoData.txtNotArrived.SetText(value);
			RefreshBtn(BtnUIState.NotArrived);
		}
		else if (_tbProductList.Time > 0 && _tbProductList.Time - (int)_productData.Times <= 0)
		{
			RefreshBtn(BtnUIState.Sellout);
		}
		else
		{
			RefreshBtn(BtnUIState.Normal);
		}
	}

	private void RefreshBtn(BtnUIState state)
	{
		if (state == _btnUIState)
		{
			return;
		}
		_btnUIState = state;
		UIUtils.SetActive(monoData.goProductDiscountItem.gameObject, flag: false);
		UIUtils.SetActive(monoData.listPriceBtn.gameObject, flag: false);
		UIUtils.SetActive(monoData.goSellOut.gameObject, flag: false);
		UIUtils.SetActive(monoData.goNotArrivedBtn.gameObject, flag: false);
		switch (state)
		{
		case BtnUIState.NotArrived:
			UIUtils.SetActive(monoData.goNotArrivedBtn.gameObject, flag: true);
			break;
		case BtnUIState.Normal:
		{
			int productDiscount = _modelShop.GetProductDiscount(_productData);
			if (productDiscount != 100)
			{
				monoData.txtDiscount.SetText("-" + IntToStringCache.ToStringCached(100 - productDiscount) + "%");
			}
			UIUtils.SetActive(monoData.listPriceBtn.gameObject, flag: true);
			SetPriceBtnItem();
			break;
		}
		case BtnUIState.Sellout:
			UIUtils.SetActive(monoData.goSellOut.gameObject, flag: true);
			break;
		}
	}

	private void SetPriceBtnItem()
	{
		monoData.listPriceBtn.IdleAll();
		if (_tbProductList.RechargeId > 0)
		{
			StorePurchasePriceBtnItem component = monoData.listPriceBtn.AddListItem().GetComponent<StorePurchasePriceBtnItem>();
			component.SetDataOfPay(_productId, _tbProductList.RechargeId);
			component.SetOnClickCallBack((int _) =>
			{
				OnBtnPayClick(_tbProductList.RechargeId);
			});
		}
		for (int num = 0; num < _tbProductList.PriceCount.Length; num++)
		{
			StorePurchasePriceBtnItem component2 = monoData.listPriceBtn.AddListItem().GetComponent<StorePurchasePriceBtnItem>();
			component2.SetData(_productId, num);
			component2.SetOnClickCallBack(OnBtnBuyClick);
		}
	}

	protected virtual void OnProductRefresh(int productId)
	{
		if (productId == _productId)
		{
			RefreshUI(_productId);
		}
	}

	private void RefreshPerformanceBtn()
	{
		UIUtils.SetActive(monoData.btnGotoShow.gameObject, _modelItem.HasPropertyListByItemId(_itemId));
	}

	protected void SetQualityColor(EItemQuality eQuality)
	{
		ModelFacade4Lobby.GetModel<ModelLobby>().SwitchScenePrefabVideoByVideoId(E_LobbyScene_Type.Lobby, eQuality switch
		{
			EItemQuality.Blue => 18, 
			EItemQuality.Purple => 17, 
			EItemQuality.Golden => 16, 
			_ => 18, 
		});
	}

	private void OnBtnPayClick(int payId)
	{
		bool flag = false;
		int num = 0;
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
			});
		}
		else
		{
			ModelFacade4All.GetModel<ModelPay>().Pay(payId);
		}
	}

	private void OnBtnBuyClick(int index)
	{
		_modelShop.GetProductDiscountItemCoust(_productId, index, out var itemId, out var num);
		num *= _sltCount;
		if (!_modelItem.CheckIsEnoughTryExChange(itemId, num))
		{
			return;
		}
		bool flag = false;
		int num2 = 0;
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
				ModelFacade4Lobby.GetModel<ModelShop>().Req_BuyProduct(_tbProductList.ShopId, _productId, _sltCount, index);
			});
		}
		else
		{
			ModelFacade4Lobby.GetModel<ModelShop>().Req_BuyProduct(_tbProductList.ShopId, _productId, _sltCount, index);
		}
	}

	private void OnBtnGotoShowClick()
	{
		int num = 0;
		if (_tbItemBase.Type == 105)
		{
			num = 0;
		}
		else
		{
			if (_tbItemBase.Type != 106)
			{
				return;
			}
			num = 1;
		}
		ModelFacade4All.GetModel<ModelSkin>().ShowSkinShowWindow(_tbItemBase.Param1, num);
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoSingleSkinStoreWindowController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnGotoShow.onClick.AddListener(OnBtnGotoShowClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnGotoShow.onClick.RemoveListener(OnBtnGotoShowClick);
	}
}
