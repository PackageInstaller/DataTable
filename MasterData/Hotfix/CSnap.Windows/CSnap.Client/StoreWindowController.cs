#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class StoreWindowController : AWindowController
{
	private const string ShopSuggestContentPath = "Store1View";

	private const string ShopNormalContentPath = "Store2View";

	private const string ShopRoleSkinContentPath = "Store3View";

	private const string ShopWeaponSkinContentPath = "StoreWeaponSkinView";

	private const string ShopStairsContentPath = "Store1View";

	private const string StoreVIPCardContentPath = "StoreVIPCardView";

	private const string StoreRechargeViewPath = "StoreRechargeView";

	private const string StoreGrowthFundViewPath = "StoreGrowthFundView";

	private const string StoreBoxViewPath = "StoreBoxPageView";

	private const string StorePackViewPath = "StorePackView";

	private const string StoreLotteryViewPath = "StoreLotteryView";

	private const string StoreSkinSetViewPath = "StoreSkinSetView";

	private const string StoreEmptyViewPath = "StoreEmptyView";

	private MonoStoreWindowController monoData;

	private ModelShop _modelShop;

	private StoreViewBase _curShopView;

	private List<CommonTabData> _shopFirstTab = new List<CommonTabData>();

	private List<int> _secMenu;

	private int _fstShopId;

	private int _curShopId;

	private StoreParameterData _data;

	private const string ComBgPath = "Assets/GameRes/UI/Lobby/Image/Image2048/Store/Icon_Shop_Buy_Bg.png";

	private const string Ani_StoreWindowController_BG_Alpha_In = "Ani_StoreWindowController_BG_Alpha_In";

	private const string Ani_StoreWindowController_BG_Alpha_Out = "Ani_StoreWindowController_BG_Alpha_Out";

	private StoreWindowBgState _bgState;

	private GameObject _bgPrefab;

	private string _bgPrefabName;

	protected override void OnOpen()
	{
		RoleDetailsGoController.Instance.ClearAll();
		if (_modelShop == null)
		{
			_modelShop = ModelFacade4Lobby.GetModel<ModelShop>();
		}
		if (Data != null)
		{
			_data = (StoreParameterData)Data;
			RefreshCurShopType(_data.shopId);
			if (_curShopView != null)
			{
				_curShopView.RefreshActiveOpen();
			}
		}
		OnResetStoreWindowBgSignal();
		Signals.Get<ShopJumpWindowSignal>().AddListener(OnShopJumpWindowSignal);
		Signals.Get<ChangeStoreWindowBgSignal>().AddListener(OnChangeStoreWindowBgSignal);
		Signals.Get<ChangeStoreWindowBgAnimSignal>().AddListener(OnChangeStoreWindowBgAnimSignal);
		Signals.Get<ResetStoreWindowBgSignal>().AddListener(OnResetStoreWindowBgSignal);
		Signals.Get<RefreshStoreModelSignal>().AddListener(OnRefreshStoreModelSignal);
		Signals.Get<UpdateStoreWindowSignal>().AddListener(OnUpdateStoreWindowSignal);
		Signals.Get<SetLobbyTimeTxtSignal>().Dispatch(arg1: false);
	}

	protected override void OnClose()
	{
		Signals.Get<UpdateMatchTeamSignal>().Dispatch();
		if (_curShopView != null)
		{
			_curShopView.ViewDispose();
		}
		ClearBgPrefab();
		Signals.Get<ShopJumpWindowSignal>().RemoveListener(OnShopJumpWindowSignal);
		Signals.Get<ChangeStoreWindowBgSignal>().RemoveListener(OnChangeStoreWindowBgSignal);
		Signals.Get<ChangeStoreWindowBgAnimSignal>().RemoveListener(OnChangeStoreWindowBgAnimSignal);
		Signals.Get<ResetStoreWindowBgSignal>().RemoveListener(OnResetStoreWindowBgSignal);
		Signals.Get<RefreshStoreModelSignal>().RemoveListener(OnRefreshStoreModelSignal);
		Signals.Get<UpdateStoreWindowSignal>().RemoveListener(OnUpdateStoreWindowSignal);
		LookShop(_fstShopId);
	}

	protected override void OnReset()
	{
		if (_curShopView != null)
		{
			_curShopView.ViewInit();
		}
		RefreshFstTab();
	}

	private void RefreshCurShopType(int shopId)
	{
		if (shopId < 1)
		{
			_fstShopId = 0;
			return;
		}
		ShopList shopList = PbConfigManager.GetTables().TbShopList.Get(shopId);
		if (shopList != null)
		{
			_fstShopId = shopList.SupShopId;
			_curShopId = shopId;
			if (_fstShopId <= 0)
			{
				_fstShopId = shopId;
			}
		}
	}

	private void RefreshFstTab()
	{
		_shopFirstTab.Clear();
		List<int> shopList = CollectionPool<List<int>, int>.Get();
		_modelShop.GetFirstShopTab(ref shopList);
		int num = 0;
		if (_fstShopId != 0)
		{
			for (int i = 0; i < shopList.Count; i++)
			{
				if (_fstShopId == shopList.get_Item(i))
				{
					num = i;
					break;
				}
			}
		}
		for (int j = 0; j < shopList.Count; j++)
		{
			ShopList shopList2 = PbConfigManager.GetTables().TbShopList.Get(shopList.get_Item(j));
			if (shopList2 != null)
			{
				CommonTabData commonTabData = new CommonTabData(shopList.get_Item(j), (ulong)shopList2.ShopDec, shopList2.TabIcon, shopList2.Id);
				commonTabData.SetTabRedDot("MAIN_SHOP/PAGE", shopList.get_Item(j));
				_shopFirstTab.Add(commonTabData);
			}
		}
		CollectionPool<List<int>, int>.Release(shopList);
		monoData.scrollLeftTab.SetSelectChangeCallback(null);
		monoData.scrollLeftTab.UpdateScrollView(_shopFirstTab, num);
		monoData.scrollLeftTab.SetSelectChangeCallback(SelectLeftTabChangeCallback);
		monoData.scrollLeftTab.SetScrollTo(num);
		SelectLeftTabChangeCallback(-1, num);
	}

	private void RefreshTopMenu()
	{
		_secMenu = _modelShop.GetSecShopMenu(_fstShopId);
		if (_secMenu.Count == 0)
		{
			UIUtils.SetActive(monoData.goTopTab, flag: false);
			if (_curShopId > 0)
			{
				LookShop(_curShopId);
			}
			_curShopId = _fstShopId;
			RefreshShowShopView();
			return;
		}
		UIUtils.SetActive(monoData.goTopTab, flag: true);
		int num = 0;
		if (_curShopId != 0)
		{
			for (int i = 0; i < _secMenu.Count; i++)
			{
				if (_curShopId == _secMenu.get_Item(i))
				{
					num = i;
					break;
				}
			}
		}
		List<CommonTabData> list = new List<CommonTabData>();
		for (int j = 0; j < _secMenu.Count; j++)
		{
			ShopList shopList = PbConfigManager.GetTables().TbShopList.Get(_secMenu.get_Item(j));
			CommonTabData commonTabData = new CommonTabData(j, (ulong)shopList.ShopDec, shopList.TabIcon);
			commonTabData.SetTabRedDot("MAIN_SHOP/PAGE", _secMenu.get_Item(j));
			list.Add(commonTabData);
		}
		monoData.scrollTopTab.SetSelectChangeCallback(null);
		monoData.scrollTopTab.UpdateScrollView(list, num);
		monoData.scrollTopTab.SetSelectChangeCallback(SelectTopTabChangeCallback);
		monoData.scrollTopTab.SetScrollTo(num);
		SelectTopTabChangeCallback(-1, num);
	}

	private void RefreshShowShopView()
	{
		ShopUIStyle shopUIStyle = ShopUIStyle.Empty;
		if (ShopShowCheck(_curShopId))
		{
			ShopList shopList = PbConfigManager.GetTables().TbShopList.Get(_curShopId);
			monoData.ComTitleBar.SetResourceBarId(shopList.ResourceId);
			if (!Enum.IsDefined(typeof(ShopUIStyle), shopList.UIStyle))
			{
				int uIStyle = shopList.UIStyle;
				CSnapLogInstance.Error("致命错误，商店出现了新的类型" + uIStyle);
				return;
			}
			shopUIStyle = (ShopUIStyle)shopList.UIStyle;
		}
		else
		{
			shopUIStyle = ShopUIStyle.Empty;
		}
		if (_curShopView == null || _curShopView.type != shopUIStyle)
		{
			ClearShowShowView(_curShopView);
			_curShopView = GetShowShopView(shopUIStyle);
			if (_curShopView != null)
			{
				_curShopView.ViewInit();
				_curShopView.SetShopUIStyle(shopUIStyle);
			}
		}
		else
		{
			_curShopView.PlayFadeInAnim();
		}
		_data.shopId = _curShopId;
		_curShopView.SetShopData(_data);
		_data.productId = -1;
		_curShopView.RefreshUI();
	}

	private bool ShopShowCheck(int shopId)
	{
		int uIStyle = PbConfigManager.GetTables().TbShopList.Get(shopId).UIStyle;
		if ((uint)(uIStyle - 1) <= 3u || uIStyle == 5001)
		{
			_modelShop.TryGetProductList(shopId, out var data);
			if (data.Count == 0)
			{
				return false;
			}
		}
		return true;
	}

	private void LookShop(int shopId)
	{
		if (shopId != 0)
		{
			_modelShop.Req_LookProduct(shopId, 0);
		}
	}

	private StoreViewBase GetShowShopView(ShopUIStyle type)
	{
		string empty = string.Empty;
		switch (type)
		{
		case ShopUIStyle.Empty:
			empty = "StoreEmptyView";
			break;
		case ShopUIStyle.Suggest:
			empty = "Store1View";
			break;
		case ShopUIStyle.Normal:
			empty = "Store2View";
			break;
		case ShopUIStyle.RoleSkin:
			empty = "Store3View";
			break;
		case ShopUIStyle.WeaponSkin:
			empty = "StoreWeaponSkinView";
			break;
		case ShopUIStyle.Stairs:
			empty = "Store1View";
			break;
		case ShopUIStyle.VIPCard:
			empty = "StoreVIPCardView";
			break;
		case ShopUIStyle.Recharge:
			empty = "StoreRechargeView";
			break;
		case ShopUIStyle.Fund:
			empty = "StoreGrowthFundView";
			break;
		case ShopUIStyle.BoxShow:
			empty = "StoreBoxPageView";
			break;
		case ShopUIStyle.Pack:
			empty = "StorePackView";
			break;
		case ShopUIStyle.Lottery:
			empty = "StoreLotteryView";
			break;
		case ShopUIStyle.SkinSet:
			empty = "StoreSkinSetView";
			break;
		default:
			CSnapLogInstance.Error("!!错误，商店出现了新的类型" + type);
			empty = "Store2View";
			break;
		}
		GameObject gameObject = AssetFacade4Lobby.InstantiateGameObject(empty, monoData.goContentMain.transform);
		_curShopView = gameObject.GetComponent<StoreViewBase>();
		return _curShopView;
	}

	private void ClearShowShowView(StoreViewBase view)
	{
		if (view != null)
		{
			view.ViewDispose();
			AssetFacade4Lobby.DestroyGameObject(view.gameObject);
		}
	}

	private void SelectLeftTabChangeCallback(int oldIndex, int newIndex)
	{
		if (newIndex >= 0)
		{
			_fstShopId = _shopFirstTab.get_Item(newIndex).index;
			RefreshTopMenu();
		}
	}

	private void SelectTopTabChangeCallback(int oldIndex, int newIndex)
	{
		if (newIndex >= 0)
		{
			if (_curShopId > 0)
			{
				LookShop(_curShopId);
			}
			_curShopId = _secMenu.get_Item(newIndex);
			RefreshShowShopView();
		}
	}

	private void OnShopJumpWindowSignal(int shopId, int productId)
	{
		_data.shopId = shopId;
		_data.productId = productId;
		RefreshCurShopType(shopId);
		RefreshFstTab();
	}

	private void OnRefreshStoreModelSignal()
	{
		if (_curShopView != null)
		{
			_curShopView.RefreshUI();
		}
	}

	private void OnUpdateStoreWindowSignal()
	{
		RefreshFstTab();
	}

	private void OnResetStoreWindowBgSignal()
	{
		OnChangeStoreWindowBgSignal(StoreWindowBgState.Common, null);
	}

	private void OnChangeStoreWindowBgSignal(StoreWindowBgState state, string strParam)
	{
		OnChangeStoreWindowBgAnimSignal(state, strParam, isAnim: false);
	}

	private void OnChangeStoreWindowBgAnimSignal(StoreWindowBgState state, string strParam, bool isAnim)
	{
		switch (_bgState)
		{
		case StoreWindowBgState.Common:
		case StoreWindowBgState.CustomBg:
			if (isAnim)
			{
				monoData.rawimgBg.GetComponent<Animation>().Play("Ani_StoreWindowController_BG_Alpha_Out");
			}
			else
			{
				monoData.rawimgBg.GetComponent<CanvasGroup>().alpha = 0f;
			}
			break;
		case StoreWindowBgState.BgPrefab:
			ClearBgPrefab();
			break;
		}
		_bgState = state;
		switch (state)
		{
		case StoreWindowBgState.Common:
			UIUtils.SetImageAsync("Assets/GameRes/UI/Lobby/Image/Image2048/Store/Icon_Shop_Buy_Bg.png", monoData.rawimgBg);
			if (isAnim)
			{
				monoData.rawimgBg.GetComponent<Animation>().Play("Ani_StoreWindowController_BG_Alpha_In");
			}
			else
			{
				monoData.rawimgBg.GetComponent<CanvasGroup>().alpha = 1f;
			}
			break;
		case StoreWindowBgState.CustomBg:
			UIUtils.SetImageAsync(strParam, monoData.rawimgBg);
			if (isAnim)
			{
				monoData.rawimgBg.GetComponent<Animation>().Play("Ani_StoreWindowController_BG_Alpha_In");
			}
			else
			{
				monoData.rawimgBg.GetComponent<CanvasGroup>().alpha = 1f;
			}
			break;
		case StoreWindowBgState.BgPrefab:
			RefreshBgPrefab(strParam);
			break;
		}
	}

	private void RefreshBgPrefab(string bgPrefabName)
	{
		if (!(_bgPrefabName == bgPrefabName))
		{
			ClearBgPrefab();
			_bgPrefabName = bgPrefabName;
			_bgPrefab = AssetFacade4Lobby.InstantiateGameObject(_bgPrefabName, monoData.transBgPrefab);
		}
	}

	private void ClearBgPrefab()
	{
		if (_bgPrefab != null)
		{
			AssetFacade4Lobby.DestroyGameObject(_bgPrefab);
			_bgPrefab = null;
		}
		_bgPrefabName = string.Empty;
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoStoreWindowController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
