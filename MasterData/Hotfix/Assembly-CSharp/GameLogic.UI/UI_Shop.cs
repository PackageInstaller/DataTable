using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.GameModules.PlayerModule.DataCache;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UI_Shop : UIBase
{
	private static readonly string TITLE_BG_PATH = "Shop";

	public static readonly byte PAGE_ID_PROP = 0;

	public static readonly byte PAGE_ID_CRYSTAL = 1;

	public static readonly byte PAGE_ID_SKIN = 2;

	public static readonly byte PAGE_ID_FRIENDSHIP = 3;

	private static readonly byte _MAX_COIN_NUM = 3;

	private static readonly byte _MAX_TOP_BTN_NUM = 3;

	[Header("商品列表")]
	public UICtrl_ShopNormalItemList shopNormalItemList;

	[Header("顶部货币")]
	public UIGrid grid_topMoney;

	public GameObject[] arrObj_topCoin = new GameObject[_MAX_COIN_NUM];

	public UINode_Coin[] uiNode_coinIcon = new UINode_Coin[_MAX_COIN_NUM];

	public UILabel[] arrLabel_coinNum = new UILabel[_MAX_COIN_NUM];

	[Header("底部选择按钮")]
	public DEffect_Toggle toggle_bottom;

	[Header("顶部选择按钮")]
	public DEffect_Toggle toggle_top;

	public UI2DSprite sprite_topBg;

	public UIGrid grid_topBtns;

	public GameObject[] uiObj_topBtns = new GameObject[_MAX_TOP_BTN_NUM];

	public UILabel[] label_topNameSelect = new UILabel[_MAX_TOP_BTN_NUM];

	public UILabel[] label_topNameUnselect = new UILabel[_MAX_TOP_BTN_NUM];

	[Header("标题底图")]
	public UITexture uiTexture_title;

	public Transform[] arrTrans_redPoint;

	public Transform baseType_redPoint;

	public Transform playType_redPoint;

	private Ctrl_Shop _ctrlShop;

	private int _prePageIndex;

	private int _jumpPageIndex;

	private List<CSV_shopType> _currShopTypeList = new List<CSV_shopType>();

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	protected override void setupDelegateCmd()
	{
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Shop__RefreshInfoAfterBuy>(callback_refreshAfterBuy);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_Shop_FreeShopRed>(RefreshTopBtnRed);
		Singleton<SignalManager>.Get().Subscribe<Signal_Shop__SwitchPage>(callback_switchPage);
		Singleton<SignalManager>.Get().Subscribe<Signal_Item__Change>(CallBack_updateCoin);
		Singleton<SignalManager>.Get().Subscribe<Signal_Shop__RefreshExpireInfo>(CallBack_updateExpire);
		_ctrlShop = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Shop>();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Shop__RefreshInfoAfterBuy>(callback_refreshAfterBuy);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Shop__SwitchPage>(callback_switchPage);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_Shop_FreeShopRed>(RefreshTopBtnRed);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Item__Change>(CallBack_updateCoin);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Shop__RefreshExpireInfo>(CallBack_updateExpire);
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrlShop.RP_RequestShopData();
		toggle_bottom.SwitchTo(0, () =>
		{
			SwitchShopType(ShopType.Base);
		}, noSlideAnim: true);
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		SetTitle();
	}

	public void CB_ClickBaseBtn()
	{
		toggle_bottom.SwitchTo(0, () =>
		{
			SwitchShopType(ShopType.Base);
		});
	}

	public void CB_ClickPlayBtn()
	{
		toggle_bottom.SwitchTo(1, () =>
		{
			SwitchShopType(ShopType.Play);
		});
	}

	public void CB_ClickSelectBtn1()
	{
		toggle_top.SwitchTo(0, () =>
		{
			SwitchPageAnim(0);
		});
	}

	public void CB_ClickSelectBtn2()
	{
		toggle_top.SwitchTo(1, () =>
		{
			SwitchPageAnim(1);
		});
	}

	public void CB_ClickSelectBtn3()
	{
		toggle_top.SwitchTo(2, () =>
		{
			SwitchPageAnim(2);
		});
	}

	public void CallBack_updateCoin(int itemId)
	{
		if (_prePageIndex < _currShopTypeList.Count)
		{
			int id = _currShopTypeList.get_Item(_prePageIndex).id;
			RefreshTopBtn(id);
		}
	}

	public void CallBack_updateExpire()
	{
		int id = _currShopTypeList.get_Item(_prePageIndex).id;
		List<CSV_shop> shopData = _ctrlShop.GetShopData(id);
		Dictionary<int, int> shopHistoryBought = _ctrlShop.GetShopHistoryBought(id);
		SortShopItemList(shopData, shopHistoryBought);
		shopNormalItemList.InitLoopList(shopData, shopHistoryBought, playAnim: false);
	}

	private void SwitchShopType(ShopType type)
	{
		_currShopTypeList = _ctrlShop.GetShopTypeList(type);
		InitTopBtns();
		RefreshTopBtnRed();
		SelectDefaultPage();
	}

	private void SetTitle()
	{
		CSV_shopType cSV_shopType = _currShopTypeList.get_Item(_prePageIndex);
		if (cSV_shopType != null)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
			Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke(GLMisc.StringText(cSV_shopType.title), PrefabName);
		}
		else
		{
			uiTexture_title.mainTexture = null;
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UIOverlay_Title });
		}
	}

	private void InitTopBtns()
	{
		GLMisc.SetActive(uiObj_topBtns, in_enable: false);
		for (int i = 0; i < _currShopTypeList.Count; i++)
		{
			if (i < _MAX_TOP_BTN_NUM)
			{
				CSV_shopType cSV_shopType = _currShopTypeList.get_Item(i);
				GLMisc.SetText(label_topNameSelect[i], GLMisc.StringText(cSV_shopType.name));
				GLMisc.SetText(label_topNameUnselect[i], GLMisc.StringText(cSV_shopType.name));
				GLMisc.SetActive(uiObj_topBtns[i], in_enable: true);
			}
		}
		sprite_topBg.width = 250 * _currShopTypeList.Count;
		grid_topBtns.Reposition();
		toggle_top.ResetSliderPos();
	}

	private void RefreshTopBtnRed()
	{
		for (int i = 0; i < _currShopTypeList.Count; i++)
		{
			if (i < _MAX_TOP_BTN_NUM)
			{
				CSV_shopType cSV_shopType = _currShopTypeList.get_Item(i);
				RefreshRedPoint(i, cSV_shopType.id);
			}
		}
		RefreshTypeRedPoint();
	}

	private void SelectDefaultPage()
	{
		_prePageIndex = 0;
		if (_jumpPageIndex != 0)
		{
			_prePageIndex = _jumpPageIndex;
			_jumpPageIndex = 0;
		}
		toggle_top.SwitchTo(_prePageIndex, () =>
		{
			SwitchPageAnim(_prePageIndex);
		}, noSlideAnim: true);
	}

	private void callback_refreshAfterBuy()
	{
		SwitchPageAnim(_prePageIndex);
	}

	private void callback_switchPage(int type, int page)
	{
		_jumpPageIndex = page - 1;
		toggle_bottom.SwitchTo(type - 1, () =>
		{
			SwitchShopType((ShopType)type);
		}, noSlideAnim: true);
	}

	private void RefreshRedPoint(int index, int shopId)
	{
		if (arrTrans_redPoint == null || arrTrans_redPoint.Length <= index)
		{
			return;
		}
		List<CSV_shop> shopData = _ctrlShop.GetShopData(shopId);
		bool active = false;
		foreach (CSV_shop item in shopData)
		{
			if (Singleton<RedManager>.Get().CheckShopFreeItemCanBuy(item))
			{
				active = true;
				break;
			}
		}
		GLMisc.SetRedPoint(arrTrans_redPoint[index], active);
	}

	private void RefreshTypeRedPoint()
	{
		List<CSV_shopType> shopTypeList = _ctrlShop.GetShopTypeList(ShopType.Base);
		bool active = false;
		foreach (CSV_shopType item in shopTypeList)
		{
			if (Singleton<RedManager>.Get().CheckHaveFreeShopItem(item.id))
			{
				active = true;
			}
		}
		GLMisc.SetRedPoint(baseType_redPoint, active);
		List<CSV_shopType> shopTypeList2 = _ctrlShop.GetShopTypeList(ShopType.Play);
		active = false;
		foreach (CSV_shopType item2 in shopTypeList2)
		{
			if (Singleton<RedManager>.Get().CheckHaveFreeShopItem(item2.id))
			{
				active = true;
			}
		}
		GLMisc.SetRedPoint(playType_redPoint, active);
	}

	private void SwitchPageAnim(int index)
	{
		if (index >= 0 && index < _currShopTypeList.Count)
		{
			_prePageIndex = index;
			int id = _currShopTypeList.get_Item(index).id;
			List<CSV_shop> shopData = _ctrlShop.GetShopData(id);
			Dictionary<int, int> shopHistoryBought = _ctrlShop.GetShopHistoryBought(id);
			RefreshTopBtn(id);
			SortShopItemList(shopData, shopHistoryBought);
			RefreshShopItemList(shopData, shopHistoryBought);
			SetTitle();
		}
	}

	private void RefreshTopBtn(int shopId)
	{
		List<int> shopPayItemType = _ctrlShop.GetShopPayItemType(shopId);
		if (shopPayItemType.Count == 0)
		{
			GLMisc.SetActive(arrObj_topCoin, in_enable: false);
			return;
		}
		for (int i = 0; i < _MAX_COIN_NUM; i++)
		{
			GLMisc.SetActive(arrObj_topCoin[i], i < shopPayItemType.Count);
			if (i < shopPayItemType.Count)
			{
				GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(shopPayItemType.get_Item(i));
				if (data != null)
				{
					uiNode_coinIcon[i].RefreshCoin(data.ID);
					int itemNumber = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(shopPayItemType.get_Item(i));
					GLMisc.SetText(arrLabel_coinNum[i], GLMisc.DealItemNum(itemNumber));
				}
			}
		}
		grid_topMoney.Reposition();
	}

	private void SortShopItemList(List<CSV_shop> listData, Dictionary<int, int> listHistory)
	{
		int playerLevel = Singleton<PlayerManager>.Get().Master.Level;
		listData.Sort((CSV_shop x, CSV_shop y) =>
		{
			int sortValue = GetSortValue(x, listHistory.ContainsKey(x.id) ? listHistory.get_Item(x.id) : 0, playerLevel);
			int sortValue2 = GetSortValue(y, listHistory.ContainsKey(y.id) ? listHistory.get_Item(y.id) : 0, playerLevel);
			return (sortValue == sortValue2) ? ((x.show_order == y.show_order) ? (x.id - y.id) : (x.show_order - y.show_order)) : (sortValue - sortValue2);
		});
	}

	private int GetSortValue(CSV_shop csvData, int boughtCount, int playerLevel)
	{
		int num = 0;
		if (playerLevel < csvData.limitInt)
		{
			num += 100;
		}
		if (csvData.terms_count != 0 && csvData.terms_count <= boughtCount)
		{
			num += 1000;
		}
		return num;
	}

	private void RefreshShopItemList(List<CSV_shop> listData, Dictionary<int, int> listHistory)
	{
		shopNormalItemList.InitLoopList(listData, listHistory);
	}
}
