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
using HttpProto;
using UnityEngine;

namespace GameLogic.UI;

public class UI_ActivityCharacterShopSup : UIBase
{
	private static readonly string TITLE_BG_PATH = "Shop";

	private static readonly byte _MAX_COIN_NUM = 3;

	[Header("商品列表")]
	public UICtrl_ActivityShopItemList shopItemList;

	[Header("顶部货币")]
	public UIGrid grid_topMoney;

	public Component_Coin[] component_Coins = new Component_Coin[_MAX_COIN_NUM];

	private int[] _coinIds = new int[_MAX_COIN_NUM];

	private Ctrl_ActivityCharacterShopSup _ctrlShop;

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
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ActivityCharacterSup_Shop_RefreshShopInfo>(CallBack_RefreshShopInfo);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ActivityCharacterSup_Shop_RefreshInfoAfterBuy>(Callback_RefreshAfterBuy);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ActivityCharacterSup_Shop_RefreshCoinInfo>(CallBack_UpdateCoin);
		_ctrlShop = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityCharacterShopSup>();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ActivityCharacterSup_Shop_RefreshShopInfo>(CallBack_RefreshShopInfo);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ActivityCharacterSup_Shop_RefreshInfoAfterBuy>(Callback_RefreshAfterBuy);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ActivityCharacterSup_Shop_RefreshCoinInfo>(CallBack_UpdateCoin);
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke(GLMisc.StringText("UI_Shop"), PrefabName);
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrlShop.RP_RequestShopData();
	}

	public void CB_ClickCoin1()
	{
		if (_coinIds.Length >= 1)
		{
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(_coinIds[0]);
			if (data != null)
			{
				CommonUI.ShowCommonItemTips(data);
			}
		}
	}

	public void CB_ClickCoin2()
	{
		if (_coinIds.Length >= 2)
		{
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(_coinIds[1]);
			if (data != null)
			{
				CommonUI.ShowCommonItemTips(data);
			}
		}
	}

	public void CB_ClickCoin3()
	{
		if (_coinIds.Length >= 3)
		{
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(_coinIds[2]);
			if (data != null)
			{
				CommonUI.ShowCommonItemTips(data);
			}
		}
	}

	private void CallBack_RefreshShopInfo(CSV_shopType shopType, CommonActivityData activityData)
	{
		if (shopType != null && activityData != null)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
			Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke(GLMisc.StringText(shopType.title), PrefabName);
		}
		else
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UIOverlay_Title });
		}
	}

	private void CallBack_UpdateCoin(List<int> listCoin)
	{
		if (listCoin != null)
		{
			for (int i = 0; i < _MAX_COIN_NUM; i++)
			{
				if (i < listCoin.Count)
				{
					GLMisc.SetActive(component_Coins[i], in_enable: true);
					component_Coins[i].SetItemId(listCoin.get_Item(i));
				}
				else
				{
					GLMisc.SetActive(component_Coins[i], in_enable: false);
				}
			}
			grid_topMoney.Reposition();
		}
		else
		{
			MonoBehaviour[] mo_obj = component_Coins;
			GLMisc.SetActive(mo_obj, in_enable: false);
		}
	}

	private void Callback_RefreshAfterBuy(List<CSV_shop> listShop, Dictionary<int, ProtoData_history> distHistory)
	{
		SortShopItemList(ref listShop, distHistory);
		RefreshShopItemList(listShop, distHistory);
	}

	private void SortShopItemList(ref List<CSV_shop> listData, Dictionary<int, ProtoData_history> distHistory)
	{
		int playerLevel = Singleton<PlayerManager>.Get().Master.Level;
		listData.Sort((CSV_shop x, CSV_shop y) =>
		{
			int sortValue = GetSortValue(x, distHistory.ContainsKey(x.id) ? distHistory.get_Item(x.id).num : 0, playerLevel);
			int sortValue2 = GetSortValue(y, distHistory.ContainsKey(y.id) ? distHistory.get_Item(y.id).num : 0, playerLevel);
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

	private void RefreshShopItemList(List<CSV_shop> listData, Dictionary<int, ProtoData_history> distHistory)
	{
		shopItemList.InitLoopList(listData, distHistory);
	}
}
