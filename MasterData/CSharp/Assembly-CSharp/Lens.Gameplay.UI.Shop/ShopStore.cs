using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Extensions;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.StatisticPoint;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.VersionCheck;
using Gameplay.UI.Manager.Reward;
using Lens.Framework;
using Lens.Framework.Utility;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.UI.BattlePass;
using Lens.Gameplay.UI.Home;
using Lens.Gameplay.UI.ShopContent;
using Lens.Gameplay.UI.Util;
using MJUnionSDK;
using Newtonsoft.Json;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI.Shop;

public class ShopStore : BaseStore
{
	private class MallReddotCache
	{
		public uint goodsId;

		public uint status;

		public ulong cycleTime;
	}

	public enum StaticPointShopType
	{
		NotExist,
		NoneMall,
		Mall,
		MonthlyCard,
		Passport
	}

	public enum StaticPointActType
	{
		NotExist,
		EnterMall,
		ChangeTab,
		ClickGift
	}

	public enum MallRewardsSourceType
	{
		Default,
		Web
	}

	public readonly List<string> ShowMallCutinPage = new List<string> { "PageCommonFashionBuy", "pageHomeFurnitureShop" };

	private const string ENTRUST_MULTICOOP_SHOPENDTIME = "ENTRUST_MULTICOOP_SHOPENDTIME";

	private const string EntrustMultiCoopShopKey = "EntrustMultiCoopShop";

	private bool m_isBrowsedEntrustShop;

	public static bool GlobalGmPay = Application.isEditor;

	private double _mNextGetMallSDKTime;

	private double _mNextGetNoneMallSDKTime;

	private readonly int _mDetailTime = 20;

	private List<MallReddotCache> m_diamondRedTipList = new List<MallReddotCache>();

	private List<MallReddotCache> m_payRedTipList = new List<MallReddotCache>();

	private List<MallReddotCache> m_diamondRedTipRefreshPool = new List<MallReddotCache>();

	private List<MallReddotCache> m_payRedTipRefreshPool = new List<MallReddotCache>();

	private List<string> m_reddotTree = new List<string>();

	private Dictionary<int, MJSDKProductInfo> m_SDKProductInfoList = new Dictionary<int, MJSDKProductInfo>();

	private bool m_isInitFullSDKData;

	private int m_initFullTimer = -1;

	private HashSet<uint> m_shopGoodsTipSet = new HashSet<uint>();

	private List<string> m_shopReddotTree = new List<string>();

	private double _mMallActType2Time;

	private double _mNoneMallActType2Time;

	private List<int> m_mainTabIds = new List<int>();

	private Dictionary<int, int> m_mainTabChosenSubTabIds = new Dictionary<int, int>();

	private int m_mainTabNow;

	private Dictionary<int, List<PlayerMallGoods>> m_goodsList = new Dictionary<int, List<PlayerMallGoods>>();

	private NovicePackInfo m_novicePackInfo;

	public const int DormShopId = 701;

	private int m_reqBuyShopId;

	private int m_reqBuyGoodsId;

	private Dictionary<int, ShopInfo> m_shopInfoDic = new Dictionary<int, ShopInfo>();

	private Dictionary<int, List<PlayerMallGoods>> m_purchaseGoodsList = new Dictionary<int, List<PlayerMallGoods>>();

	private Dictionary<int, ulong> m_rechargeDiamondItemList = new Dictionary<int, ulong>();

	private Action m_shopPurchaseCallback;

	private Action m_noneShopPurchaseCallback;

	private string m_noneShopProductName = "";

	private List<Rewards> _mSaveWebPopUpRewardsList = new List<Rewards>();

	private List<uint> _mSavePurchaseSDKIdList = new List<uint>();

	public static readonly int RecommendGroupId = 1;

	private static readonly Dictionary<DataConst.ShopRecommendType, string> Type2ModuleName = new Dictionary<DataConst.ShopRecommendType, string>
	{
		[DataConst.ShopRecommendType.MonthlyCard] = "ModuleShopRecommendMonthlyCard",
		[DataConst.ShopRecommendType.BattlePass] = "ModuleShopRecommendBattlePass",
		[DataConst.ShopRecommendType.GiftPack] = "ModuleShopRecommendGiftPack",
		[DataConst.ShopRecommendType.Furniture] = "ModuleShopRecommendFurniture",
		[DataConst.ShopRecommendType.HomeSuit] = "ModuleShopRecommendHomeSuit",
		[DataConst.ShopRecommendType.PetDress] = "ModuleShopRecommendPetDress",
		[DataConst.ShopRecommendType.HeroFashion] = "ModuleShopRecommendHeroFashion",
		[DataConst.ShopRecommendType.PlayerFashion] = "ModuleShopRecommendPlayerFashion",
		[DataConst.ShopRecommendType.PetDressSpecial] = "ModuleShopRecommendPetDressSpecial",
		[DataConst.ShopRecommendType.VehicleSpecial] = "ModuleShopRecommendVehicleDressSpecial"
	};

	private static readonly Dictionary<DataConst.ShopRecommendType, string> Type2Func_CheckShow = new Dictionary<DataConst.ShopRecommendType, string>
	{
		[DataConst.ShopRecommendType.MonthlyCard] = "CheckShowRecommendMonthlyCard",
		[DataConst.ShopRecommendType.BattlePass] = "CheckShowRecommendBattlePass",
		[DataConst.ShopRecommendType.GiftPack] = "CheckShowRecommendGiftPack",
		[DataConst.ShopRecommendType.Furniture] = "CheckShowRecommendFurniture",
		[DataConst.ShopRecommendType.HomeSuit] = "CheckShowRecommendHomeSuit",
		[DataConst.ShopRecommendType.PetDress] = "CheckShowRecommendPetDress",
		[DataConst.ShopRecommendType.HeroFashion] = "CheckShowRecommendHeroFashion",
		[DataConst.ShopRecommendType.PlayerFashion] = "CheckShowRecommendPlayerFashion",
		[DataConst.ShopRecommendType.PetDressSpecial] = "CheckShowRecommendPetDressSpecial",
		[DataConst.ShopRecommendType.VehicleSpecial] = "CheckShowRecommendVehicleSpecial"
	};

	private static readonly Dictionary<DataConst.ShopRecommendType, string> Type2Func_SoldOut = new Dictionary<DataConst.ShopRecommendType, string>
	{
		[DataConst.ShopRecommendType.MonthlyCard] = "CheckSoldOutRecommendMonthlyCard",
		[DataConst.ShopRecommendType.BattlePass] = "CheckSoldOutRecommendBattlePass",
		[DataConst.ShopRecommendType.GiftPack] = "CheckSoldOutRecommendGiftPack",
		[DataConst.ShopRecommendType.Furniture] = "CheckSoldOutRecommendFurniture",
		[DataConst.ShopRecommendType.HomeSuit] = "CheckSoldOutRecommendHomeSuit",
		[DataConst.ShopRecommendType.PetDress] = "CheckSoldOutRecommendPetDress",
		[DataConst.ShopRecommendType.HeroFashion] = "CheckSoldOutRecommendHeroFashion",
		[DataConst.ShopRecommendType.PlayerFashion] = "CheckSoldOutRecommendPlayerFashion",
		[DataConst.ShopRecommendType.PetDressSpecial] = "CheckSoldOutRecommendPetDressSpecial",
		[DataConst.ShopRecommendType.VehicleSpecial] = "CheckSoldOutRecommendVehicleSpecial"
	};

	protected const int _homeShopType = 6;

	private const double NonMallShopTimerResyncDriftSeconds = 2.0;

	private const float NonMallShopRefreshDelaySeconds = 1.5f;

	private static bool s_nonMallShopTimerListenerRegistered;

	private double m_lastNonMallShopTimerServerTime;

	private double m_lastNonMallShopTimerClientTime;

	private int m_latestNonMallAlarm;

	private int m_latestNonMallAlarmShopId;

	private LuaTable m_LTimerMgr = LuaShitManager.GetTable("L_TimerManager");

	private int m_latestAlarm;

	private int m_latestAlarmShopId;

	private int m_shopTimerId = -1;

	private int m_timerId = -1;

	private bool m_isMallFirstReq;

	private List<int> m_mallSys = new List<int>();

	public bool IsBrowsedEntrustShop
	{
		get
		{
			m_isBrowsedEntrustShop = GameUtil.GetLocalBoolValue("EntrustMultiCoopShop");
			return m_isBrowsedEntrustShop;
		}
		set
		{
			m_isBrowsedEntrustShop = value;
			GameUtil.SetLocalBoolValue("EntrustMultiCoopShop", m_isBrowsedEntrustShop);
		}
	}

	public IReadOnlyList<int> MainTabIds => m_mainTabIds;

	public bool m_enterMall { get; set; }

	public bool IsInSpecialShop { get; private set; }

	public bool m_shopModelLoaded { get; set; }

	public NovicePackInfo NovicePackInfo => m_novicePackInfo;

	public int m_currentRecommendId { get; set; }

	public ulong m_latestShopOpenAlarmTime { get; set; }

	public void HandleGetGoodsList(SCPlayerMallGetDiamondGoodsList rsp)
	{
		HandleShopInfo(rsp);
		SetLatestRefreshAlarm(rsp.diamondGoodsLists, (int)rsp.diamondShopId);
		EventAdapter<EShopEvent>.instance.DispatchEvent(EShopEvent.ScGetGoodsList, VarList.Get().AddInt((int)rsp.diamondShopId));
		MarkTabReddotStatus((int)rsp.diamondShopId);
	}

	public void HandleBuyGoods(SCPlayerMallBuyDiamondGoods rsp)
	{
		EventAdapter<EShopEvent>.instance.DispatchEvent(EShopEvent.BuyGoodsMove);
		CommonShowRewards(rsp.diamondRewards);
		List<PlayerMallGoods> goodsList = new List<PlayerMallGoods> { rsp.diamondGoods };
		SetLatestRefreshAlarm(goodsList, (int)rsp.diamondShopId);
		RefreshGoodsAfterBought(rsp, () =>
		{
			EventAdapter<EShopEvent>.instance.DispatchEvent(EShopEvent.BuyGoods, VarList.Get().AddInt((int)rsp.diamondShopId).AddInt((int)rsp.diamondGoods.goodsId));
		});
	}

	public void HandleBuyPayGoodsInDiamond(SCPlayerMallBuyPayGoods rsp)
	{
		EventAdapter<EShopEvent>.instance.DispatchEvent(EShopEvent.BuyGoodsMove);
		CommonShowRewards(rsp.payRewards);
		RefreshPurchaseGoodsAfterDiamondBought(rsp, () =>
		{
			EventAdapter<EShopEvent>.instance.DispatchEvent(EShopEvent.BuyPurchaseGoods, VarList.Get().AddInt((int)rsp.payShopId).AddInt((int)rsp.payGoods.goodsId));
		});
		TrySetGainDisapperTypeReddotDisapper((int)rsp.payGoods.goodsId);
	}

	public void CommonShowRewards(Rewards rewards)
	{
		if (rewards != null && rewards.rewards.Count > 0)
		{
			List<WorldRewardData> list = new List<WorldRewardData>();
			WorldHelper.GetRewardData(rewards, list);
			if (list.Count != 0)
			{
				AzurWorld.RewardManager.ShowReward(rewards, 3, fromShop: true, sort: true, needCombine: true);
			}
		}
	}

	public void CommonShowRewards(List<Rewards> rewards, Action callback = null)
	{
		if (rewards == null || rewards.Count <= 0)
		{
			return;
		}
		int src = 0;
		List<Protocal.Cs.CommonItem> list = new List<Protocal.Cs.CommonItem>();
		foreach (Rewards reward in rewards)
		{
			foreach (Protocal.Cs.CommonItem reward2 in reward.rewards)
			{
				list.Add(reward2);
			}
			src = (int)reward.src;
		}
		AzurWorld.RewardManager.ShowRewardSort(list, src, 3, isOne: false, new InteractType
		{
			fromShop = true
		}, needCombine: true);
		callback?.Invoke();
	}

	public bool ShowSingleDressUpObtainDialog(int itemType, int itemId, Action onClose = null, bool _isShowGo = true)
	{
		string text = "";
		string text2 = "";
		string text3 = "";
		DataConst.ResType resType = DataConst.ResType.petSkin;
		Action action = null;
		Action action2 = null;
		bool flag = false;
		string wearGrayText = null;
		bool isDynamicPortrait = false;
		bool showGo = _isShowGo;
		switch (itemType)
		{
		case 37:
		{
			TDPetSkin data6 = TDBaseTable<TDPetSkinTable, TDPetSkin, int>.GetData(itemId);
			TDPet data7 = TDBaseTable<TDPetTable, TDPet, int>.GetData(data6.kiboId);
			if (AzurWorld.petMgr.GetPetItemByConfigId(data6.kiboId) == null)
			{
				wearGrayText = TDWordsTable.GetValue("ui_mallshop_get_popup_notkibo_desc");
			}
			text = data6.name.value;
			text2 = data7.name.value;
			text3 = ((data6.skinGetBg.Length != 0) ? data6.skinGetBg[0] : "");
			resType = DataConst.ResType.petSkin;
			action = () =>
			{
				PageCommonFashionBuy page = UIManager.GetPage<PageCommonFashionBuy>("PageCommonFashionBuy");
				if (page != null)
				{
					page.m_closeCallback = null;
				}
				if (AzurWorld.petMgr.CheckPetClothingBlocked(itemId))
				{
					UIManager.Close("PageDressUpObtain");
				}
				else
				{
					UIManager.Close("PageCommonFashionBuy");
					AzurWorld.petMgr.JumpToWearPetSkin(itemId, autoSelectSkin: true, () =>
					{
						UIManager.Close("PageDressUpObtain");
					});
				}
			};
			action2 = () =>
			{
			};
			break;
		}
		case 39:
		{
			TDHeroClothing heroClothCfg = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(itemId);
			TDHero data5 = TDBaseTable<TDHeroTable, TDHero, int>.GetData(heroClothCfg.hero);
			if (!LuaShitManager.L_HeroStore.DoFunc<int, bool>("getHasHero", heroClothCfg.hero))
			{
				wearGrayText = TDWordsTable.GetValue("ui_mallshop_get_popup_nothero_desc");
			}
			text = heroClothCfg.name.value;
			text2 = data5.name.value;
			if (heroClothCfg.illustrationSpine != null && heroClothCfg.illustrationSpine.Length != 0)
			{
				text3 = heroClothCfg.illustrationSpine.SafeGetDataSlient(0);
				isDynamicPortrait = true;
			}
			else
			{
				text3 = heroClothCfg.illustration.SafeGetDataSlient(0);
				isDynamicPortrait = false;
			}
			resType = DataConst.ResType.heroCloth;
			action = () =>
			{
				PageCommonFashionBuy page = UIManager.GetPage<PageCommonFashionBuy>("PageCommonFashionBuy");
				if (page != null)
				{
					page.m_closeCallback = null;
				}
				if (GameUtil.CheckClothingBlocked())
				{
					UIManager.Close("PageDressUpObtain");
				}
				else if (page != null)
				{
					UIManager.Close("PageCommonFashionBuy", null, () =>
					{
						OpenHeroClothing(heroClothCfg.hero, itemId, onClose);
					});
				}
				else
				{
					OpenHeroClothing(heroClothCfg.hero, itemId, onClose);
				}
			};
			action2 = () =>
			{
			};
			break;
		}
		case 34:
		{
			_ = AzurWorld.playerMgr.myPlayerData.baseInfoData.sex;
			TDClothingItem data2 = TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetData(itemId);
			text = ((data2.nameF.value == data2.nameM.value) ? data2.nameF.value : string.Format(TDWordsTable.Get("ui_clothing_get_name"), data2.nameF.value, data2.nameM.value));
			text2 = data2.typeDesc.value;
			text3 = ((data2.clothingGetBg.Length != 0) ? data2.clothingGetBg[0] : "");
			resType = DataConst.ResType.cloth;
			action = () =>
			{
				PageCommonFashionBuy page = UIManager.GetPage<PageCommonFashionBuy>("PageCommonFashionBuy");
				if (page != null)
				{
					page.m_closeCallback = null;
				}
				if (GameUtil.CheckClothingBlocked())
				{
					UIManager.Close("PageDressUpObtain");
				}
				else
				{
					UIManager.Open("pageCustomClothes", new PageCustomClothesParams
					{
						clothingId = itemId,
						onClose = () =>
						{
							UIManager.Close("PageCommonFashionBuy");
							UIManager.Close("PageDressUpObtain");
						}
					}, (bool result) =>
					{
					});
				}
			};
			action2 = () =>
			{
			};
			break;
		}
		case 40:
		{
			TDHomeDormItem data3 = TDBaseTable<TDHomeDormItemTable, TDHomeDormItem, int>.GetData(itemId);
			TDHero data4 = TDBaseTable<TDHeroTable, TDHero, int>.GetData(data3.heroId);
			if (!LuaShitManager.L_HeroStore.DoFunc<int, bool>("getHasHero", data3.heroId))
			{
				wearGrayText = TDWordsTable.GetValue("ui_mallshop_get_popup_nothero_desc");
			}
			text = data3.name.value;
			text2 = data4.name.value;
			text3 = data3.dormItemGetBg[0];
			resType = DataConst.ResType.homeDormItem;
			action2 = () =>
			{
			};
			flag = true;
			showGo = false;
			break;
		}
		case 41:
		{
			TDVehicle data = TDBaseTable<TDVehicleTable, TDVehicle, int>.GetData(itemId);
			text = data.name.value;
			text2 = data.shopdesc.value;
			text3 = data.vehicleGetBg[0];
			resType = DataConst.ResType.vehicle;
			action = () =>
			{
				PageCommonFashionBuy page = UIManager.GetPage<PageCommonFashionBuy>("PageCommonFashionBuy");
				if (page != null)
				{
					page.m_closeCallback = null;
				}
				UIUtil.OpenPageMountEditRoulette(EMountType.Vehicle);
				UIManager.Close("PageDressUpObtain");
			};
			action2 = () =>
			{
			};
			break;
		}
		default:
			return false;
		}
		if (VersionCheckHelper.IsInLineReviewState())
		{
			showGo = false;
		}
		PageDressUpObtainOptions pageDressUpObtainOptions = PageDressUpObtainOptions.Get();
		string itemName = text;
		string tagText = text2;
		string imagePath = text3;
		DataConst.ResType resType2 = resType;
		int itemId2 = itemId;
		Action onClickGo = action;
		bool useFullImage = flag;
		PageDressUpObtainOptions options = pageDressUpObtainOptions.Init(itemName, tagText, imagePath, resType2, itemId2, onClickGo, action2, onClose, showShare: false, showGo, canGo: true, wearGrayText, useFullImage, isDynamicPortrait);
		UIManager.Open("PageDressUpObtain", options);
		return true;
	}

	private void OpenHeroClothing(int heroId, int clothingId, Action onClose)
	{
		PageHeroClothingOptions clothingOptions = new PageHeroClothingOptions
		{
			heroId = heroId,
			clothingId = clothingId
		};
		UIManager.Open("pageHeroClothing", clothingOptions, (bool success) =>
		{
			if (success)
			{
				clothingOptions.onClose = onClose;
				if (UIManager.GetPage<PageDressUpObtain>("PageDressUpObtain")?.options is PageDressUpObtainOptions pageDressUpObtainOptions)
				{
					pageDressUpObtainOptions.onClose = null;
				}
				UIManager.Close("PageDressUpObtain");
			}
		});
	}

	public void ShowDressUpObtainDialog(List<WorldRewardData> dressUpRewards)
	{
		foreach (WorldRewardData dressUpReward in dressUpRewards)
		{
			ShowSingleDressUpObtainDialog(dressUpReward.itemType, dressUpReward.itemId);
		}
	}

	public void CommonShowRewards(List<SCPlayerMallBuyDiamondGoods> rewardsData)
	{
		List<Rewards> list = new List<Rewards>();
		foreach (SCPlayerMallBuyDiamondGoods rewardsDatum in rewardsData)
		{
			list.Add(rewardsDatum.diamondRewards);
		}
		CommonShowRewards(list);
	}

	public void CheckShowBattlePassBuyTips(List<uint> sdkIdList)
	{
		int intVal = TDMallGameTable.GetData("BATTLEPASS_PURCHASE_SDK_ID_ADV").intVal;
		int intVal2 = TDMallGameTable.GetData("BATTLEPASS_PURCHASE_SDK_ID_UP").intVal;
		int intVal3 = TDMallGameTable.GetData("BATTLEPASS_PURCHASE_SDK_ID_LUXURY").intVal;
		if (sdkIdList.IndexOf((uint)intVal2) != -1 || sdkIdList.IndexOf((uint)intVal3) != -1)
		{
			WorldAdapter.ShowFlyMsg("tips_battlepass_purchased_02", isWordsKey: true);
		}
		else if (sdkIdList.IndexOf((uint)intVal) != -1)
		{
			WorldAdapter.ShowFlyMsg("tips_battlepass_purchased_01", isWordsKey: true);
		}
	}

	public void BattlePassShowRewards(RechargePopupData rsp)
	{
		uint purchaseSdkId = rsp.purchaseSdkId;
		int intVal = TDMallGameTable.GetData("BATTLEPASS_PURCHASE_SDK_ID_ADV").intVal;
		int intVal2 = TDMallGameTable.GetData("BATTLEPASS_PURCHASE_SDK_ID_UP").intVal;
		int intVal3 = TDMallGameTable.GetData("BATTLEPASS_PURCHASE_SDK_ID_LUXURY").intVal;
		if (purchaseSdkId == intVal)
		{
			WorldAdapter.ShowFlyMsg("tips_battlepass_purchased_01", isWordsKey: true);
		}
		else if (purchaseSdkId == intVal2 || purchaseSdkId == intVal3)
		{
			WorldAdapter.ShowFlyMsg("tips_battlepass_purchased_02", isWordsKey: true);
		}
		Rewards rewards = rsp.battlepassData.rewards;
		if (UIManager.GetPage("pageBattlePassMain") is PageBattlePassMain pageBattlePassMain && pageBattlePassMain.IsDelayShowBuyPremiumProRewardsInfo())
		{
			pageBattlePassMain.SetDelayShowCacheRewards(rewards);
		}
		else
		{
			CommonShowRewards(rewards);
		}
	}

	public void ReqGetGoodsList(int shopId)
	{
		CSPlayerMallGetDiamondGoodsList cSPlayerMallGetDiamondGoodsList = new CSPlayerMallGetDiamondGoodsList();
		cSPlayerMallGetDiamondGoodsList.diamondShopId = (uint)shopId;
		NetManager.SendMessage(CSProtoIDType.CSProtoPlayerMallGetDiamondGoodsList, cSPlayerMallGetDiamondGoodsList, null, isMask: false);
	}

	public void GetSingleShopGoodsList(int shopId)
	{
		TDMallShop shop = GetShop(shopId);
		if (shop.goodsList.Count > 0)
		{
			ReqGetGoodsList(shopId);
		}
		if (shop.goodsListPurchase.Count > 0)
		{
			ReqGetPurchaseShopGoodsList(shopId);
		}
		ReqSetReddotStatus();
	}

	public void ReqGetAllShopGoodsList()
	{
		foreach (int allShopGroupId in TDMallShopGroupTable.GetAllShopGroupIds())
		{
			foreach (int shop in TDBaseTable<TDMallShopGroupTable, TDMallShopGroup, int>.GetData(allShopGroupId, showErrorTips: false).shopList)
			{
				GetSingleShopGoodsList(shop);
			}
		}
	}

	public void ShopBuyGoodsRequest(int shopId, int goodsId, int buyCount, Action callback = null)
	{
		ReqBuyGoods(shopId, goodsId, buyCount, callback);
	}

	public void ReqBuyGoods(int shopId, int goodsId, int buyCount, Action callback = null)
	{
		CSPlayerMallBuyDiamondGoods cSPlayerMallBuyDiamondGoods = new CSPlayerMallBuyDiamondGoods();
		cSPlayerMallBuyDiamondGoods.diamondShopId = (uint)shopId;
		cSPlayerMallBuyDiamondGoods.diamondGoodsId = (uint)goodsId;
		cSPlayerMallBuyDiamondGoods.buyCount = (uint)buyCount;
		NetManager.SendMessage(CSProtoIDType.CSProtoPlayerMallBuyDiamondGoods, cSPlayerMallBuyDiamondGoods, (int errorCode, object rspData) =>
		{
			if (errorCode == 0)
			{
				callback?.Invoke();
			}
		});
	}

	public void ReqPopupRewards()
	{
		StoreManager.GetStore<MonthCardStore>().m_MonthCardGE.OnRechargePopupRequested();
		ProtoNullRsp data = new ProtoNullRsp();
		NetManager.SendMessage(CSProtoIDType.CSProtoGetRechargePopupData, data, null, isMask: false);
	}

	public void ChangeSubTabId(int subTabId)
	{
		m_mainTabChosenSubTabIds.set_Item(m_mainTabNow, subTabId);
		if (IsShopMall(subTabId))
		{
			GetSingleShopGoodsList(subTabId);
			return;
		}
		ReqListShopArrayItems(new uint[1] { (uint)subTabId });
	}

	public void SetMainTabIdNow(int mainTabId)
	{
		m_mainTabNow = mainTabId;
		EventAdapter<EShopEvent>.instance.DispatchEvent(EShopEvent.ChangeMainTab, VarList.Get().AddInt(mainTabId));
		EventAdapter<EShopEvent>.instance.DispatchEvent(EShopEvent.ChangeTabMove);
	}

	public (int mainTabId, int subTabId) GetShopIdMallTab(int shopId)
	{
		List<int> allShopGroupIds = TDMallShopGroupTable.GetAllShopGroupIds();
		foreach (int item in allShopGroupIds)
		{
			foreach (int shop in TDBaseTable<TDMallShopGroupTable, TDMallShopGroup, int>.GetData(item).shopList)
			{
				if (shop == shopId)
				{
					return (mainTabId: item, subTabId: shopId);
				}
			}
		}
		return (mainTabId: allShopGroupIds.get_Item(0), subTabId: 1);
	}

	public bool JumpToMallByCheckUIStatus(int shopId)
	{
		if (!IsShopCanEnter(shopId))
		{
			return false;
		}
		if (!m_enterMall)
		{
			OpenMallStore(shopId);
			return true;
		}
		Page page = UIManager.GetPage("PageShopUI");
		(int mainTabId, int subTabId) shopIdMallTab = GetShopIdMallTab(shopId);
		int item = shopIdMallTab.mainTabId;
		int item2 = shopIdMallTab.subTabId;
		ShopUIOptions options = ClassManager.Get<ShopUIOptions>().Init(item, item2);
		if (page != null && !IsJumpNeedShowCutinPage())
		{
			JumpToMallStore(shopId);
			UIManager.CloseAllAbovePage("PageShopUI");
		}
		else
		{
			UIManager.Open("PageShopUI", options);
		}
		return true;
	}

	public bool IsJumpNeedShowCutinPage()
	{
		foreach (string item in ShowMallCutinPage)
		{
			if (UIManager.GetPage(item) != null)
			{
				return true;
			}
		}
		return false;
	}

	public bool OpenMallStoreByGoodsId(int goodsId)
	{
		if (OpenDormGoodsPage(goodsId))
		{
			return true;
		}
		int shopIdByGoodsId = TDMallShopTable.GetShopIdByGoodsId(goodsId);
		OpenMallStore(shopIdByGoodsId);
		return true;
	}

	public bool OpenMallStoreByGoodsIdThenBuy(int goodsId)
	{
		int shopIdByGoodsId = TDMallShopTable.GetShopIdByGoodsId(goodsId);
		if (!IsShopCanEnter(shopIdByGoodsId))
		{
			return false;
		}
		if (OpenFashionBuyPreviewPage(goodsId))
		{
			return true;
		}
		if (OpenDormGoodsPage(goodsId, () =>
		{
			OpenBuyTipModel(goodsId);
		}))
		{
			return true;
		}
		OpenMallStoreWithCB(shopIdByGoodsId, () =>
		{
			OpenBuyTipModel(goodsId);
		});
		return true;
	}

	public bool OpenMallStore(int shopId)
	{
		if (!IsShopCanEnter(shopId))
		{
			return false;
		}
		(int mainTabId, int subTabId) shopIdMallTab = GetShopIdMallTab(shopId);
		int item = shopIdMallTab.mainTabId;
		int item2 = shopIdMallTab.subTabId;
		ShopUIOptions options = ClassManager.Get<ShopUIOptions>().Init(item, item2);
		UIManager.Open("PageShopUI", options);
		return true;
	}

	public bool OpenNoneMallStore(int mainTabId, int sumTabId)
	{
		ShopUIOptions options = ClassManager.Get<ShopUIOptions>().Init(mainTabId, sumTabId);
		UIManager.Open("PageShopUI", options);
		return true;
	}

	public void OpenMallStoreWithCB(int shopId, Action callback)
	{
		(int mainTabId, int subTabId) shopIdMallTab = GetShopIdMallTab(shopId);
		int item = shopIdMallTab.mainTabId;
		int item2 = shopIdMallTab.subTabId;
		ShopUIOptions options = ClassManager.Get<ShopUIOptions>().Init(item, item2);
		UIManager.Open("PageShopUI", options);
		callback?.Invoke();
	}

	public void JumpToMallStore(int shopId)
	{
		var (mainTabId, sumTabId) = GetShopIdMallTab(shopId);
		JumpToOtherMainTab(mainTabId, sumTabId);
	}

	public void JumpToOtherMainTab(int mainTabId, int sumTabId)
	{
		EventAdapter<EShopEvent>.instance.DispatchEvent(EShopEvent.InsideTabChange, VarList.Get().AddInt(mainTabId).AddInt(sumTabId));
	}

	public bool OpenFashionBuyPreviewPage(int goodsId, Action callback = null)
	{
		if (UIManager.IsPageHidden("PageCommonFashionBuy"))
		{
			UIManager.Close("PageCommonFashionBuy");
		}
		TDMallPayGoods mallPayGoodsConfig = GetMallPayGoodsConfig(goodsId);
		if (mallPayGoodsConfig == null)
		{
			return false;
		}
		foreach (RewardData rewardData in RewardUtil.GetRewardDataList(mallPayGoodsConfig.item))
		{
			if (rewardData.itemType == 37 || rewardData.itemType == 39 || rewardData.itemType == 34 || rewardData.itemType == 41)
			{
				CommonUIOptions<int, Action> commonUIOptions = ClassManager.Get<CommonUIOptions<int, Action>>();
				commonUIOptions.value1 = goodsId;
				commonUIOptions.value2 = callback;
				UIManager.Open<PageCommonFashionBuy>(commonUIOptions);
				return true;
			}
		}
		return false;
	}

	public bool OpenDormGoodsPage(int goodsId, Action callback = null)
	{
		TDMallPayGoods mallPayGoodsConfig = GetMallPayGoodsConfig(goodsId);
		if (mallPayGoodsConfig == null)
		{
			return false;
		}
		foreach (RewardData rewardData in RewardUtil.GetRewardDataList(mallPayGoodsConfig.item))
		{
			if (rewardData.itemType == 40)
			{
				if (!AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(4411))
				{
					return true;
				}
				int shopId = TDMallShopTable.GetShopIdByGoodsId(goodsId);
				ReqGetPurchaseShopGoodsList(shopId, () =>
				{
					LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
					luaOptions.Set("shopID", shopId);
					luaOptions.Set("goodsId", goodsId);
					UIManager.Open<PageHomeFurnitureShop>(luaOptions);
				});
				callback?.Invoke();
				return true;
			}
		}
		return false;
	}

	public void OpenBuyTipModel(int goodsId, bool purchaseByDiamond = false)
	{
		int shopIdByGoodsId = TDMallShopTable.GetShopIdByGoodsId(goodsId);
		bool flag = IsGoodsThePurchaseGoods(goodsId);
		bool soldOutMask = !GetGoodsHaveAnyStockNum(shopIdByGoodsId, goodsId);
		bool lockActive = !GetGoodsUnLock(shopIdByGoodsId, goodsId);
		if (flag)
		{
			OpenCurrencyBuyTipModel(goodsId, soldOutMask, lockActive, purchaseByDiamond);
		}
		else
		{
			OpenCommonBuyTipModel(goodsId, soldOutMask, lockActive);
		}
	}

	public void OpenCommonBuyTipModel(int goodsId, bool soldOutMask = false, bool lockActive = false)
	{
		int shopIdByGoodsId = TDMallShopTable.GetShopIdByGoodsId(goodsId);
		ulong goodsEndtime = GetGoodsEndtime(goodsId);
		ulong goodsResetTime = GetGoodsResetTime(goodsId);
		int goodsStockNum = GetGoodsStockNum(shopIdByGoodsId, goodsId);
		ShopBuyTipOptions options = ClassManager.Get<ShopBuyTipOptions>().Init(goodsId, 1, shopIdByGoodsId, isPurchase: false, isNoneMallGoods: false, soldOutMask, lockActive, goodsStockNum, goodsEndtime, goodsResetTime);
		UIManager.Open("PageMallBuyTip", options);
	}

	public void OpenCurrencyBuyTipModel(int goodsId, bool soldOutMask = false, bool lockActive = false, bool purchaseByDiamond = false)
	{
		TDMallPayGoods data = TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(goodsId);
		int shopIdByGoodsId = TDMallShopTable.GetShopIdByGoodsId(goodsId);
		int goodsId2 = ((data.originalPriceGoodsId > 0) ? data.originalPriceGoodsId : goodsId);
		ulong goodsEndtime = GetGoodsEndtime(goodsId2);
		ulong goodsResetTime = GetGoodsResetTime(goodsId);
		int goodsStockNum = GetGoodsStockNum(shopIdByGoodsId, goodsId);
		ShopBuyTipOptions options = ClassManager.Get<ShopBuyTipOptions>().Init(goodsId, 1, shopIdByGoodsId, isPurchase: true, isNoneMallGoods: false, soldOutMask, lockActive, goodsStockNum, goodsEndtime, goodsResetTime, null, !purchaseByDiamond);
		List<RewardData> rewardDataList = RewardUtil.GetRewardDataList(data.item);
		bool flag = false;
		foreach (RewardData item in rewardDataList)
		{
			if (item.itemType == 37 || item.itemType == 39 || item.itemType == 34 || item.itemType == 40 || item.itemType == 41)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			UIManager.Open("PageFashionShopBuyTip", options);
		}
		else
		{
			UIManager.Open("PageMallBuyTip", options);
		}
	}

	public void ReqGetNovicePackReward(uint day)
	{
		CSUint32 cSUint = new CSUint32();
		cSUint.u32 = day;
		NetManager.SendMessage(CSProtoIDType.CSProtoMallGetNovicePackReward, cSUint, null, isMask: false);
	}

	public bool IsEnoughTiedDiamond(int consumeNum, Action closeCallback = null)
	{
		if (AzurWorld.playerMgr.myPlayerData.GetCurrencyNum(901) < consumeNum)
		{
			bool needJump = false;
			PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
			ItemManager.ItemConfigData itemConfig = AzurWorld.ItemMgr.getItemConfig(10, 901);
			pageCommonTipParams.txtContent = TDWordsTable.Get("notice_goto_recharge", itemConfig.name);
			pageCommonTipParams.confirmCallback = () =>
			{
				needJump = true;
			};
			pageCommonTipParams.pageClosedCallback = () =>
			{
				if (needJump)
				{
					closeCallback?.Invoke();
					AzurWorld.JumpMgr.JumpToCs(10066);
				}
			};
			GameUtil.ShowCommonTip(pageCommonTipParams);
			return false;
		}
		return true;
	}

	public void ChangePayToFreeDiamond(int consumeNum, Action callback = null)
	{
		long currencyNum = AzurWorld.playerMgr.myPlayerData.GetCurrencyNum(1);
		long num = consumeNum - currencyNum;
		CSUint32 cSUint = ProtoFactory.Get<CSUint32>();
		cSUint.u32 = (uint)num;
		NetManager.SendMessage(CSProtoIDType.CSProtoMallExchangeDiamond, cSUint, (int errCode, object rspData) =>
		{
			if (errCode == 0)
			{
				callback?.Invoke();
			}
		});
	}

	public void RegistEntrustShopReddot(int endTime)
	{
		int localIntVal = GameUtil.GetLocalIntVal("ENTRUST_MULTICOOP_SHOPENDTIME");
		if (endTime != localIntVal)
		{
			GameUtil.SetLocalValue("ENTRUST_MULTICOOP_SHOPENDTIME", endTime);
			IsBrowsedEntrustShop = false;
		}
		AzurWorld.RedDotMgr.RegistRedDotWithPrefix("EntrustMultiCoopShop_ShopEnter", CheckEntrustShopReddot, isRefresh: true);
	}

	private bool CheckEntrustShopReddot(RedDotNode node)
	{
		return !IsBrowsedEntrustShop;
	}

	public void SetEntrustShopBrowsed()
	{
		IsBrowsedEntrustShop = true;
		AzurWorld.RedDotMgr.RefreshRedDot("EntrustMultiCoopShop_ShopEnter");
	}

	public bool GetEntrustShopReddotState()
	{
		return AzurWorld.RedDotMgr.GetRedDotState("EntrustMultiCoopShop_ShopEnter", isRefresh: true);
	}

	public void OpenNoneMallBuyTipModel(int goodsId, int slotId = 1)
	{
		int shopIdByGoodsId = TDShopTable.GetShopIdByGoodsId(goodsId);
		OpenNoneMallBuyTipModel(shopIdByGoodsId, goodsId, slotId);
	}

	public void OpenNoneMallBuyTipModel(int shopId, int goodsId, int slotId, List<int> resBarItemTplIdList = null, bool isNumSlider = false)
	{
		bool soldOutMask = GetShopItemStatus(shopId, goodsId) == 2;
		bool shopItemLockActive = GetShopItemLockActive(shopId, goodsId);
		ulong shopItemEndTime = GetShopItemEndTime(shopId, goodsId);
		ulong shopItemDeadTime = GetShopItemDeadTime(shopId, goodsId);
		int shopItemStockNum = GetShopItemStockNum(shopId, goodsId);
		ShopBuyTipOptions options = ClassManager.Get<ShopBuyTipOptions>().Init(goodsId, slotId, shopId, isPurchase: false, isNoneMallGoods: true, soldOutMask, shopItemLockActive, shopItemStockNum, shopItemEndTime, shopItemDeadTime, resBarItemTplIdList, payByCash: false, isNumSlider);
		UIManager.Open("PageMallBuyTip", options);
	}

	public void ReqBuyNoneMallShopItem(int shopId, int goodsId, int slotId, int times, int sign, Action callback = null)
	{
		CSShopBuyItems cSShopBuyItems = new CSShopBuyItems();
		cSShopBuyItems.shopId = (uint)shopId;
		ShopBuyItem shopBuyItem = new ShopBuyItem();
		shopBuyItem.slotId = (uint)slotId;
		shopBuyItem.goodsId = (uint)goodsId;
		shopBuyItem.times = (uint)times;
		cSShopBuyItems.items.Add(shopBuyItem);
		cSShopBuyItems.sign = (uint)sign;
		m_reqBuyShopId = shopId;
		m_reqBuyGoodsId = goodsId;
		NetManager.SendMessage(CSProtoIDType.CSProtoShopBuyItems, cSShopBuyItems, (int errorCode, object rspData) =>
		{
			switch (errorCode)
			{
			case 14300:
				GameUtil.ShowCommonTip(new PageCommonTipParams
				{
					txtTitle = TDWordsTable.GetValue("ui_goods_01"),
					txtContent = TDWordsTable.GetValue("ui_goods_02"),
					confirmCallback = () =>
					{
						callback?.Invoke();
					}
				});
				break;
			case 0:
			{
				SCShopBuyItems sCShopBuyItems = rspData as SCShopBuyItems;
				List<WorldRewardData> list = new List<WorldRewardData>();
				if (sCShopBuyItems.rewards != null)
				{
					foreach (Rewards reward in sCShopBuyItems.rewards)
					{
						WorldHelper.GetRewardData(reward, list);
					}
				}
				if (list.Count > 0)
				{
					int shopGroupIdByShopId = TDMallShopGroupTable.GetShopGroupIdByShopId(shopId);
					if (shopGroupIdByShopId > 0 && TDBaseTable<TDMallShopGroupTable, TDMallShopGroup, int>.GetData(shopGroupIdByShopId).shopType != 5)
					{
						CommonShowRewards(sCShopBuyItems.rewards);
					}
					else
					{
						WorldAdapter.ShowCommonRewardsWithShowType(list, 3, null, needCombine: false, showPetEggAsNormalReward: true);
					}
				}
				EventAdapter<EShopEvent>.instance.DispatchEvent(EShopEvent.BuyGoodsMove);
				callback?.Invoke();
				break;
			}
			}
		}, isMask: false);
	}

	public void ReqListShopItems(int shopId, Action callback = null)
	{
	}

	public void ReqListShopArrayItems(uint[] shopIds, Action callback = null)
	{
		CSListShopItemsArray cSListShopItemsArray = new CSListShopItemsArray();
		cSListShopItemsArray.shopIds = shopIds;
		NetManager.SendMessage(CSProtoIDType.CSProtoListShopArrayItems, cSListShopItemsArray, (int errorCode, object obj) =>
		{
			if (errorCode <= 0)
			{
				if (obj is SCListShopItemsArray sCListShopItemsArray)
				{
					foreach (ShopInfo info in sCListShopItemsArray.infos)
					{
						SyncListShopItems(info);
					}
				}
				callback?.Invoke();
			}
		}, isMask: false);
	}

	public void SyncListShopItems(ShopInfo info)
	{
		if (info != null)
		{
			m_shopInfoDic.set_Item((int)info.shopId, info);
			SetLatestNonMallRefreshAlarm((int)info.shopId);
			EventAdapter<EShopEvent>.instance.DispatchEvent(EShopEvent.ScGetListShopItems, VarList.Get().AddInt((int)info.shopId));
		}
	}

	public void HandleBuyNoneMallShopItem(SCShopInfoSync data)
	{
		int shopId = (int)data.shopId;
		foreach (ShopItem shopItem in data.shopInfo.shopItems)
		{
			ShopItem singleShopItemBySlotId = GetSingleShopItemBySlotId(shopId, shopItem.slotId);
			if (singleShopItemBySlotId != null)
			{
				singleShopItemBySlotId.buyTimes = shopItem.buyTimes;
				singleShopItemBySlotId.deadTime = shopItem.deadTime;
				singleShopItemBySlotId.beginTime = shopItem.beginTime;
				singleShopItemBySlotId.endTime = shopItem.endTime;
				EventAdapter<EShopEvent>.instance.DispatchEvent(EShopEvent.BuyGoods, VarList.Get().AddInt(shopId).AddInt((int)singleShopItemBySlotId.goodsId));
			}
		}
		SetLatestNonMallRefreshAlarm(shopId);
	}

	public TDMallPayGoods GetMallPayGoodsConfig(int goodsId)
	{
		return TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(goodsId);
	}

	private void ReqCreatePayOrder(int shopId, int goodsId, int buycount = 1)
	{
		CSPlayerMallCreatePayOrder cSPlayerMallCreatePayOrder = new CSPlayerMallCreatePayOrder();
		cSPlayerMallCreatePayOrder.payShopId = (uint)shopId;
		cSPlayerMallCreatePayOrder.payGoodsId = (uint)goodsId;
		cSPlayerMallCreatePayOrder.buyCount = (uint)buycount;
		TDPurchaseSdk data = TDBaseTable<TDPurchaseSdkTable, TDPurchaseSdk, int>.GetData(TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(goodsId).purchaseSdkID);
		MJSDKProductInfo goodsSDKProductInfo = GetGoodsSDKProductInfo(goodsId);
		cSPlayerMallCreatePayOrder.productId = ((goodsSDKProductInfo != null) ? goodsSDKProductInfo.productId : data.itemId);
		long num = goodsSDKProductInfo?.price ?? 0;
		cSPlayerMallCreatePayOrder.amount = (num * cSPlayerMallCreatePayOrder.buyCount).ToString();
		NetManager.ShowNetMask("PlayerMallCreatePayOrder");
		NetManager.SendMessage(CSProtoIDType.CSProtoPlayerMallCreatePayOrder, cSPlayerMallCreatePayOrder, (int errorCode, object rspData) =>
		{
			if (errorCode != 0)
			{
				NetManager.HideNetMask("PlayerMallCreatePayOrder");
			}
		}, isMask: false);
	}

	public void ReqPayPurchaseGoodsByDiamond(int shopId, int goodsId, int buyCount = 1, Action callback = null)
	{
		CSPlayerMallBuyPayGoods cSPlayerMallBuyPayGoods = new CSPlayerMallBuyPayGoods();
		cSPlayerMallBuyPayGoods.payShopId = (uint)shopId;
		cSPlayerMallBuyPayGoods.payGoodsId = (uint)goodsId;
		cSPlayerMallBuyPayGoods.buyCount = (uint)buyCount;
		NetManager.SendMessage(CSProtoIDType.CSProtoPlayerMallBuyPayGoods, cSPlayerMallBuyPayGoods, (int errorCode, object rspData) =>
		{
			if (errorCode == 0)
			{
				callback?.Invoke();
			}
		});
	}

	private void ReqNonMallPayOrderRequest(int purchaseSdkId, int buyCount = 1)
	{
		CSNonMallCreatePayOrder cSNonMallCreatePayOrder = new CSNonMallCreatePayOrder();
		cSNonMallCreatePayOrder.purchaseSdkId = (uint)purchaseSdkId;
		cSNonMallCreatePayOrder.buyCount = (uint)buyCount;
		TDPurchaseSdk data = TDBaseTable<TDPurchaseSdkTable, TDPurchaseSdk, int>.GetData(purchaseSdkId);
		MJSDKProductInfo nonMallGoodsSDKProductInfo = GetNonMallGoodsSDKProductInfo(purchaseSdkId);
		cSNonMallCreatePayOrder.productId = ((nonMallGoodsSDKProductInfo != null) ? nonMallGoodsSDKProductInfo.productId : data.itemId);
		long num = nonMallGoodsSDKProductInfo?.price ?? 0;
		cSNonMallCreatePayOrder.amount = (num * cSNonMallCreatePayOrder.buyCount).ToString();
		NetManager.ShowNetMask("PlayerNoneMallCreatePayOrder");
		NetManager.SendMessage(CSProtoIDType.CSProtoNonMallCreatePayOrder, cSNonMallCreatePayOrder, (int errorCode, object rspData) =>
		{
			if (errorCode != 0)
			{
				NetManager.HideNetMask("PlayerNoneMallCreatePayOrder");
			}
		}, isMask: false);
	}

	public void ReqGetPurchaseShopGoodsList(int shopId, Action callback = null)
	{
		CSPlayerMallGetPayGoodsList cSPlayerMallGetPayGoodsList = new CSPlayerMallGetPayGoodsList();
		cSPlayerMallGetPayGoodsList.payShopId = (uint)shopId;
		cSPlayerMallGetPayGoodsList.payGoodsId = 0u;
		NetManager.SendMessage(CSProtoIDType.CSProtoPlayerMallGetPayGoodsList, cSPlayerMallGetPayGoodsList, (int errorCode, object rspData) =>
		{
			if (errorCode == 0)
			{
				callback?.Invoke();
			}
		}, isMask: false);
	}

	public void ReqGetPurchaseGoodsInfo(int payGoodsId)
	{
		int shopIdByGoodsId = TDMallShopTable.GetShopIdByGoodsId(payGoodsId);
		if (shopIdByGoodsId != 0)
		{
			CSPlayerMallGetPayGoodsList cSPlayerMallGetPayGoodsList = new CSPlayerMallGetPayGoodsList();
			cSPlayerMallGetPayGoodsList.payShopId = (uint)shopIdByGoodsId;
			cSPlayerMallGetPayGoodsList.payGoodsId = (uint)payGoodsId;
			NetManager.SendMessage(CSProtoIDType.CSProtoPlayerMallGetPayGoodsList, cSPlayerMallGetPayGoodsList, null, isMask: false);
		}
	}

	public void ReqGetRechargeDiamondInfo()
	{
		ProtoNullRsp data = new ProtoNullRsp();
		NetManager.SendMessage(CSProtoIDType.CSProtoPlayerMallGetRechargeDiamond, data, null, isMask: false);
	}

	public void BuyPurchaseGoods(int shopId, int goodsId, int buycount = 1, Action sucCallback = null, Action failCallBack = null)
	{
		m_shopPurchaseCallback = sucCallback;
		ReqCreatePayOrder(shopId, goodsId, buycount);
	}

	public void BuyNoneMallPurchaseGoods(int purchaseSdkId, string productName, int buycount = 1, Action sucCallback = null, Action failCallBack = null)
	{
		m_noneShopPurchaseCallback = sucCallback;
		m_noneShopProductName = productName;
		ReqNonMallPayOrderRequest(purchaseSdkId, buycount);
	}

	public void GMTestCreatePayOrderAndPay(int shopId, int goodsId, Action callback = null)
	{
	}

	public void ReqSetReddotStatus()
	{
		if (m_diamondRedTipRefreshPool.Count == 0 && m_payRedTipRefreshPool.Count == 0)
		{
			return;
		}
		MallReddotInfo mallReddotInfo = new MallReddotInfo();
		foreach (MallReddotCache item in m_diamondRedTipRefreshPool)
		{
			MallGoodsReddot mallGoodsReddot = new MallGoodsReddot();
			mallGoodsReddot.goodsId = item.goodsId;
			mallGoodsReddot.status = item.status;
			mallReddotInfo.diamondReddots.Add(mallGoodsReddot);
		}
		foreach (MallReddotCache item2 in m_payRedTipRefreshPool)
		{
			MallGoodsReddot mallGoodsReddot2 = new MallGoodsReddot();
			mallGoodsReddot2.goodsId = item2.goodsId;
			mallGoodsReddot2.status = item2.status;
			mallReddotInfo.payReddots.Add(mallGoodsReddot2);
		}
		NetManager.SendMessage(CSProtoIDType.CSProtoMallReddotSet, mallReddotInfo, (int errorCode, object msgData) =>
		{
			if (errorCode == 0)
			{
				m_diamondRedTipRefreshPool.Clear();
				m_payRedTipRefreshPool.Clear();
			}
		}, isMask: false);
	}

	public void ReqReddotStatus()
	{
		MallReddotInfo data = new MallReddotInfo();
		NetManager.SendMessage(CSProtoIDType.CSProtoMallReddotSet, data);
	}

	public void HandleMallReddotInfo(MallReddotInfo rsp)
	{
		if (rsp == null)
		{
			return;
		}
		if (rsp != null && rsp.diamondReddots != null)
		{
			m_diamondRedTipList.Clear();
			foreach (MallGoodsReddot diamondReddot in rsp.diamondReddots)
			{
				MallReddotCache mallReddotCache = new MallReddotCache();
				mallReddotCache.goodsId = diamondReddot.goodsId;
				mallReddotCache.status = diamondReddot.status;
				mallReddotCache.cycleTime = diamondReddot.cycleTime;
				int num = CalculateReddotRightStatus((int)mallReddotCache.goodsId, (int)mallReddotCache.status, mallReddotCache.cycleTime);
				if (num != (int)diamondReddot.status)
				{
					mallReddotCache.status = (uint)num;
					m_diamondRedTipRefreshPool.Add(mallReddotCache);
				}
				m_diamondRedTipList.Add(mallReddotCache);
			}
		}
		if (rsp != null && rsp.payReddots != null)
		{
			m_payRedTipList.Clear();
			foreach (MallGoodsReddot payReddot in rsp.payReddots)
			{
				MallReddotCache mallReddotCache2 = new MallReddotCache();
				mallReddotCache2.goodsId = payReddot.goodsId;
				mallReddotCache2.status = payReddot.status;
				mallReddotCache2.cycleTime = payReddot.cycleTime;
				int num2 = CalculateReddotRightStatus((int)mallReddotCache2.goodsId, (int)mallReddotCache2.status, mallReddotCache2.cycleTime);
				if (num2 != (int)payReddot.status)
				{
					mallReddotCache2.status = (uint)num2;
					m_payRedTipRefreshPool.Add(mallReddotCache2);
				}
				m_payRedTipList.Add(mallReddotCache2);
			}
		}
		MarkTabReddotStatus();
		EventAdapter<EShopEvent>.instance.DispatchEvent(EShopEvent.ScMallReddotSet);
		AzurWorld.RedDotMgr.MarkDirty("ShopDormGoodsNew");
	}

	public void MarkTabReddotStatus()
	{
		foreach (string item in m_reddotTree)
		{
			AzurWorld.RedDotMgr.MarkDirty(item);
		}
	}

	public void MarkTabReddotStatus(int shopId)
	{
		string sumTabReddotKey = GetSumTabReddotKey(shopId);
		foreach (string item in m_reddotTree)
		{
			if (sumTabReddotKey == item)
			{
				AzurWorld.RedDotMgr.MarkDirty(item);
				break;
			}
		}
	}

	public void CheckRedTipTreeRegisterStatus()
	{
		if (m_reddotTree.Count == 0)
		{
			RegisterRedTipStatus();
		}
	}

	public void RegisterRedTipStatus()
	{
		string id = "Mall_Reddot";
		RedDotNode parent = AzurWorld.RedDotMgr.RegistRedDot(id, null, isRefresh: false, 44);
		foreach (int mainTabId in MainTabIds)
		{
			string mainTabReddotKey = GetMainTabReddotKey(mainTabId);
			RedDotNode parent2 = AzurWorld.RedDotMgr.RegistRedDot(mainTabReddotKey, parent);
			TDMallShopGroup data = TDBaseTable<TDMallShopGroupTable, TDMallShopGroup, int>.GetData(mainTabId);
			bool flag = false;
			if (data.isMall)
			{
				foreach (int shop in data.shopList)
				{
					if (IsShopNeedShowReddot(shop))
					{
						flag = true;
						string sumTabReddotKey = GetSumTabReddotKey(shop);
						AzurWorld.RedDotMgr.RegistRedDot(sumTabReddotKey, parent2, GetShopReddotStatus, isRefresh: false, 44);
						m_reddotTree.Add(sumTabReddotKey);
					}
				}
			}
			else
			{
				foreach (int shop2 in data.shopList)
				{
					if (IsNonMallShopNeedShowReddot(shop2))
					{
						flag = true;
						string sumTabReddotKey2 = GetSumTabReddotKey(shop2);
						AzurWorld.RedDotMgr.RegistRedDot(sumTabReddotKey2, parent2, GetNonMallShopReddotStatusCallback, isRefresh: false, 44);
						m_reddotTree.Add(sumTabReddotKey2);
					}
				}
			}
			if (!flag)
			{
				AzurWorld.RedDotMgr.UnRegistRedDot(mainTabReddotKey);
			}
		}
		string mainTabReddotKey2 = GetMainTabReddotKey(RecommendGroupId);
		AzurWorld.RedDotMgr.RegistRedDot(mainTabReddotKey2, parent, GetRecommendShopReddotStatus, isRefresh: false, 44);
		ReqReddotStatus();
	}

	private bool GetRecommendShopReddotStatus(RedDotNode node)
	{
		return CheckRecommendReddotStatus();
	}

	public string GetMainTabReddotKey(int mallGroupId)
	{
		return $"Mall_Tab_{mallGroupId}";
	}

	public string GetSumTabReddotKey(int shopId)
	{
		return $"Mall_Sum_Tab_{shopId}";
	}

	public bool GetShopReddotStatus(RedDotNode node)
	{
		int shopId = int.Parse(node.name.Split('_')[3]);
		return GetShopReddotStatus(shopId);
	}

	public bool GetShopReddotStatus(int shopId)
	{
		TDMallShop data = TDBaseTable<TDMallShopTable, TDMallShop, int>.GetData(shopId);
		if (data == null)
		{
			return false;
		}
		if (data.serverMallType == 2)
		{
			return HasLoginGiftPackReadyReward();
		}
		if (data.systemUnLockId > 0 && !AzurWorld.IntegrateMgr.SystemUnlockModule.getSystemIsOpen(data.systemUnLockId))
		{
			return false;
		}
		if (data.goodsList != null && data.goodsList.Count > 0)
		{
			foreach (int goods in data.goodsList)
			{
				if (IsGoodsNeedShowReddot(goods) && IsMallGoodsReddotEligible(shopId, goods))
				{
					if (IsFreeLimitedMallReddotGoods(goods))
					{
						return true;
					}
					int serverReddotStatus = GetServerReddotStatus(goods);
					ulong serverReddotCycleTime = GetServerReddotCycleTime(goods);
					if (CalculateReddotRightStatus(goods, serverReddotStatus, serverReddotCycleTime) == 1)
					{
						return true;
					}
				}
			}
		}
		if (data.goodsListPurchase != null && data.goodsListPurchase.Count > 0)
		{
			foreach (int item in data.goodsListPurchase)
			{
				if (IsGoodsNeedShowReddot(item) && IsMallGoodsReddotEligible(shopId, item))
				{
					if (IsFreeLimitedMallReddotGoods(item))
					{
						return true;
					}
					int serverReddotStatus2 = GetServerReddotStatus(item);
					ulong serverReddotCycleTime2 = GetServerReddotCycleTime(item);
					if (CalculateReddotRightStatus(item, serverReddotStatus2, serverReddotCycleTime2) == 1)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public bool IsMallGoodsReddotEligible(int shopId, int goodsId)
	{
		return GetGoodsStatus(shopId, goodsId) == 0;
	}

	public bool IsFreeLimitedMallReddotGoods(int goodsId)
	{
		if (IsGoodsThePurchaseGoods(goodsId))
		{
			TDMallPayGoods data = TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(goodsId, showErrorTips: false);
			if (data == null || data.rowOffset == 0 || data.redDots == 0)
			{
				return false;
			}
			if (data.goodsNum <= 0)
			{
				return false;
			}
			if (data.costPurchaseDiamondNum <= 0)
			{
				return data.purchaseSdkID <= 0;
			}
			return false;
		}
		TDMallGoods data2 = TDBaseTable<TDMallGoodsTable, TDMallGoods, int>.GetData(goodsId, showErrorTips: false);
		if (data2 == null || data2.rowOffset == 0 || data2.redDots == 0)
		{
			return false;
		}
		if (data2.goodsNum <= 0)
		{
			return false;
		}
		return IsFreeMallGoodsCost(data2.costId);
	}

	private static bool IsFreeMallGoodsCost(List<List<int>> costId)
	{
		if (costId == null || costId.Count == 0)
		{
			return true;
		}
		List<int> list = costId.get_Item(0);
		if (list == null || list.Count < 3)
		{
			return true;
		}
		return list.get_Item(2) <= 0;
	}

	private bool HasLoginGiftPackReadyReward()
	{
		NovicePackInfo novicePackInfo = NovicePackInfo;
		if (novicePackInfo == null || novicePackInfo.status != NovicePackStatus.NpsBought)
		{
			return false;
		}
		List<TDMallShopGiftpackLogin> dataByGroupId = TDMallShopGiftpackLoginTable.GetDataByGroupId((int)novicePackInfo.groupId);
		if (dataByGroupId == null || dataByGroupId.Count == 0)
		{
			return false;
		}
		HashSet<uint> hashSet = ((novicePackInfo.alreadyFetcheds != null) ? new HashSet<uint>(novicePackInfo.alreadyFetcheds) : null);
		foreach (TDMallShopGiftpackLogin item in dataByGroupId)
		{
			if (novicePackInfo.loginDays >= (uint)item.day && (hashSet == null || !hashSet.Contains((uint)item.id)))
			{
				return true;
			}
		}
		return false;
	}

	public int GetServerReddotStatus(int goodsId)
	{
		foreach (MallReddotCache payRedTip in m_payRedTipList)
		{
			if (payRedTip.goodsId == goodsId)
			{
				return (int)payRedTip.status;
			}
		}
		foreach (MallReddotCache diamondRedTip in m_diamondRedTipList)
		{
			if (diamondRedTip.goodsId == goodsId)
			{
				return (int)diamondRedTip.status;
			}
		}
		return 0;
	}

	public ulong GetServerReddotCycleTime(int goodsId)
	{
		foreach (MallReddotCache payRedTip in m_payRedTipList)
		{
			if (payRedTip.goodsId == goodsId)
			{
				return payRedTip.cycleTime;
			}
		}
		foreach (MallReddotCache diamondRedTip in m_diamondRedTipList)
		{
			if (diamondRedTip.goodsId == goodsId)
			{
				return diamondRedTip.cycleTime;
			}
		}
		return 0uL;
	}

	public bool IsGoodsNeedShowReddot(int goodsId)
	{
		if (IsGoodsThePurchaseGoods(goodsId))
		{
			TDMallPayGoods data = TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(goodsId);
			if (data != null)
			{
				return data.redDots != 0;
			}
			return false;
		}
		TDMallGoods data2 = TDBaseTable<TDMallGoodsTable, TDMallGoods, int>.GetData(goodsId);
		if (data2 != null)
		{
			return data2.redDots != 0;
		}
		return false;
	}

	public bool IsShopGroupNeedShowReddot(int shopGroupId)
	{
		if (IsShopGroupRecommend(shopGroupId))
		{
			return true;
		}
		TDMallShopGroup data = TDBaseTable<TDMallShopGroupTable, TDMallShopGroup, int>.GetData(shopGroupId, showErrorTips: false);
		if (data.rowOffset == 0)
		{
			return false;
		}
		if (data.shopList == null || data.shopList.Count == 0)
		{
			return false;
		}
		foreach (int shop in data.shopList)
		{
			if (data.isMall)
			{
				if (IsShopNeedShowReddot(shop))
				{
					return true;
				}
			}
			else if (IsNonMallShopNeedShowReddot(shop))
			{
				return true;
			}
		}
		return false;
	}

	public bool IsShopNeedShowReddot(int shopId)
	{
		TDMallShop data = TDBaseTable<TDMallShopTable, TDMallShop, int>.GetData(shopId);
		if (data == null)
		{
			return false;
		}
		if (data.serverMallType == 2)
		{
			return true;
		}
		if (data.goodsList != null && data.goodsList.Count > 0)
		{
			foreach (int goods in data.goodsList)
			{
				if (IsGoodsNeedShowReddot(goods))
				{
					return true;
				}
			}
		}
		if (data.goodsListPurchase != null && data.goodsListPurchase.Count > 0)
		{
			foreach (int item in data.goodsListPurchase)
			{
				if (IsGoodsNeedShowReddot(item))
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool GetReddotStatus(int goodsId)
	{
		if (IsFreeLimitedMallReddotGoods(goodsId))
		{
			int shopIdByGoodsId = TDMallShopTable.GetShopIdByGoodsId(goodsId);
			return IsMallGoodsReddotEligible(shopIdByGoodsId, goodsId);
		}
		bool flag = IsGoodsThePurchaseGoods(goodsId);
		MallReddotCache mallReddotCache = new MallReddotCache
		{
			goodsId = (uint)goodsId,
			status = 1u
		};
		if (flag)
		{
			foreach (MallReddotCache payRedTip in m_payRedTipList)
			{
				if (payRedTip.goodsId == goodsId)
				{
					int num = CalculateReddotRightStatus(goodsId, (int)payRedTip.status, payRedTip.cycleTime);
					if (num != (int)payRedTip.status)
					{
						mallReddotCache.status = (uint)num;
						m_payRedTipRefreshPool.Add(mallReddotCache);
					}
					return num == 1;
				}
			}
		}
		else
		{
			foreach (MallReddotCache diamondRedTip in m_diamondRedTipList)
			{
				if (diamondRedTip.goodsId == goodsId)
				{
					int num2 = CalculateReddotRightStatus(goodsId, (int)diamondRedTip.status, diamondRedTip.cycleTime);
					if (num2 != (int)diamondRedTip.status)
					{
						mallReddotCache.status = (uint)num2;
						m_diamondRedTipRefreshPool.Add(mallReddotCache);
					}
					return num2 == 1;
				}
			}
		}
		return false;
	}

	public void SetReddotStatus(int goodsId, int status)
	{
		if (GetServerReddotStatus(goodsId) != status)
		{
			bool flag = IsGoodsThePurchaseGoods(goodsId);
			MallReddotCache item = new MallReddotCache
			{
				goodsId = (uint)goodsId,
				status = (uint)status
			};
			if (flag)
			{
				m_payRedTipRefreshPool.Add(item);
			}
			else
			{
				m_diamondRedTipRefreshPool.Add(item);
			}
			ReqSetReddotStatus();
		}
	}

	public int CalculateReddotRightStatus(int goodsId, int oldStatus = 0, ulong cycleTime = 0uL)
	{
		int shopIdByGoodsId = TDMallShopTable.GetShopIdByGoodsId(goodsId);
		PlayerMallGoods singleGoodsInfoByParams = GetSingleGoodsInfoByParams(shopIdByGoodsId, goodsId);
		if (singleGoodsInfoByParams == null)
		{
			return oldStatus;
		}
		double nowServer = TimeUtility.NowServer;
		if ((double)singleGoodsInfoByParams.beginTime > nowServer)
		{
			return 0;
		}
		if (singleGoodsInfoByParams.endTime != 0L && (double)singleGoodsInfoByParams.endTime < nowServer)
		{
			return 2;
		}
		if (IsGoodsThePurchaseGoods(goodsId))
		{
			if (TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(goodsId).redDots == 1)
			{
				if (!GetGoodsHaveAnyStockNum(shopIdByGoodsId, goodsId))
				{
					return 2;
				}
				return 1;
			}
		}
		else if (TDBaseTable<TDMallGoodsTable, TDMallGoods, int>.GetData(goodsId).redDots == 1)
		{
			if (!GetGoodsHaveAnyStockNum(shopIdByGoodsId, goodsId))
			{
				return 2;
			}
			return 1;
		}
		switch (oldStatus)
		{
		case 0:
			return 1;
		case 2:
			if (cycleTime != 0 && nowServer > (double)cycleTime)
			{
				return 1;
			}
			break;
		}
		if (oldStatus == 1 && !GetGoodsHaveAnyStockNum(shopIdByGoodsId, goodsId))
		{
			return 2;
		}
		return oldStatus;
	}

	public void TrySetGainDisapperTypeReddotDisapper(int goodsId)
	{
		TDMallPayGoods data = TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(goodsId);
		if (data != null && data.redDots == 1)
		{
			int shopIdByGoodsId = TDMallShopTable.GetShopIdByGoodsId(goodsId);
			if (!GetGoodsHaveAnyStockNum(shopIdByGoodsId, goodsId))
			{
				SetReddotStatus(goodsId, 2);
			}
		}
	}

	public void TryCleanShopReddot(int shopId)
	{
		TDMallShop data = TDBaseTable<TDMallShopTable, TDMallShop, int>.GetData(shopId);
		if (data == null)
		{
			return;
		}
		List<int> goodsListPurchase = data.goodsListPurchase;
		if (goodsListPurchase != null && goodsListPurchase.Count > 0)
		{
			foreach (int item in data.goodsListPurchase)
			{
				if (TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(item).redDots == 3)
				{
					SetReddotStatus(item, 2);
				}
			}
		}
		goodsListPurchase = data.goodsList;
		if (goodsListPurchase == null || goodsListPurchase.Count <= 0)
		{
			return;
		}
		foreach (int goods in data.goodsList)
		{
			if (TDBaseTable<TDMallGoodsTable, TDMallGoods, int>.GetData(goods).redDots == 3)
			{
				SetReddotStatus(goods, 2);
			}
		}
	}

	public void TryCleanReddotByClick(int goods)
	{
		if (IsGoodsThePurchaseGoods(goods))
		{
			int redDots = TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(goods).redDots;
			if (redDots == 2 || redDots == 3)
			{
				SetReddotStatus(goods, 2);
			}
		}
		else
		{
			int redDots = TDBaseTable<TDMallGoodsTable, TDMallGoods, int>.GetData(goods).redDots;
			if (redDots == 2 || redDots == 3)
			{
				SetReddotStatus(goods, 2);
			}
		}
	}

	public MJSDKProductInfo GetGoodsSDKProductInfo(int goodsId)
	{
		TDMallPayGoods data = TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(goodsId);
		if (!m_SDKProductInfoList.TryGetValue(data.purchaseSdkID, out var value))
		{
			return null;
		}
		return value;
	}

	public MJSDKProductInfo GetNonMallGoodsSDKProductInfo(int purchaseSdkId)
	{
		if (!m_SDKProductInfoList.TryGetValue(purchaseSdkId, out var value))
		{
			return null;
		}
		return value;
	}

	public void GetSDKProductInfo(List<int> goodsIdList, Action<List<MJSDKProductInfo>> callback)
	{
		if (!m_isInitFullSDKData || !m_enterMall || goodsIdList.Count == 0)
		{
			return;
		}
		double nowTime = TimeUtility.NowServer;
		bool flag = CheckMallListHaveNullSDKInfo(goodsIdList);
		if (nowTime < _mNextGetMallSDKTime && !flag)
		{
			return;
		}
		List<string> list = new List<string>(goodsIdList.Count);
		foreach (int goodsId in goodsIdList)
		{
			TDMallPayGoods mallPayGoodsConfig = GetMallPayGoodsConfig(goodsId);
			if (!(mallPayGoodsConfig == null))
			{
				TDPurchaseSdk data = TDBaseTable<TDPurchaseSdkTable, TDPurchaseSdk, int>.GetData(mallPayGoodsConfig.purchaseSdkID);
				if (!(data == null))
				{
					list.Add(data.itemId);
				}
			}
		}
		MJSDKManager.QueryProductInfoList(JsonConvert.SerializeObject(list), (MJSDKData sdkData) =>
		{
			nowTime = TimeUtility.NowServer;
			_mNextGetMallSDKTime = nowTime + (double)_mDetailTime;
			if (sdkData is MJSDKProductData mJSDKProductData)
			{
				foreach (MJSDKProductInfo item in mJSDKProductData.productInfo)
				{
					int sDKIdByItemId = TDPurchaseSdkTable.GetSDKIdByItemId(item.itemId);
					m_SDKProductInfoList.set_Item(sDKIdByItemId, item);
				}
				foreach (int goodsId2 in goodsIdList)
				{
					EventAdapter<EShopEvent>.instance.DispatchEvent(EShopEvent.GetMallSDKInfo, VarList.Get().AddInt(goodsId2));
				}
				callback?.Invoke(mJSDKProductData.productInfo);
			}
		});
	}

	public void GetNoneMallSDKProductInfo(List<int> purchaseSdkIdList, Action<List<MJSDKProductInfo>> callback)
	{
		if (!m_isInitFullSDKData || purchaseSdkIdList.Count == 0)
		{
			return;
		}
		double nowTime = TimeUtility.NowServer;
		bool flag = CheckNoneMallListHaveNullSDKInfo(purchaseSdkIdList);
		if (nowTime < _mNextGetNoneMallSDKTime && !flag)
		{
			if (callback == null)
			{
				return;
			}
			List<MJSDKProductInfo> list = new List<MJSDKProductInfo>();
			foreach (int purchaseSdkId in purchaseSdkIdList)
			{
				MJSDKProductInfo nonMallGoodsSDKProductInfo = GetNonMallGoodsSDKProductInfo(purchaseSdkId);
				list.Add(nonMallGoodsSDKProductInfo);
			}
			callback(list);
			return;
		}
		List<string> list2 = new List<string>(purchaseSdkIdList.Count);
		foreach (int purchaseSdkId2 in purchaseSdkIdList)
		{
			TDPurchaseSdk data = TDBaseTable<TDPurchaseSdkTable, TDPurchaseSdk, int>.GetData(purchaseSdkId2);
			if (!(data == null))
			{
				list2.Add(data.itemId);
			}
		}
		MJSDKManager.QueryProductInfoList(JsonConvert.SerializeObject(list2), (MJSDKData sdkData) =>
		{
			nowTime = TimeUtility.NowServer;
			_mNextGetNoneMallSDKTime = nowTime + (double)_mDetailTime;
			if (sdkData is MJSDKProductData { productInfo: not null } mJSDKProductData)
			{
				foreach (MJSDKProductInfo item in mJSDKProductData.productInfo)
				{
					if (item != null)
					{
						int sDKIdByItemId = TDPurchaseSdkTable.GetSDKIdByItemId(item.itemId);
						m_SDKProductInfoList.set_Item(sDKIdByItemId, item);
						EventAdapter<EShopEvent>.instance.DispatchEvent(EShopEvent.GetNoneMallSDKInfo, VarList.Get().AddInt(sDKIdByItemId));
					}
				}
				callback?.Invoke(mJSDKProductData.productInfo);
			}
		});
	}

	public bool CheckMallListHaveNullSDKInfo(List<int> goodsList)
	{
		bool result = false;
		foreach (int goods in goodsList)
		{
			if (GetGoodsSDKProductInfo(goods) == null)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public bool CheckNoneMallListHaveNullSDKInfo(List<int> purchaseSdkIdList)
	{
		bool result = false;
		foreach (int purchaseSdkId in purchaseSdkIdList)
		{
			if (GetNonMallGoodsSDKProductInfo(purchaseSdkId) == null)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public void GetPurchaseProductInfoList(int shopId, Action<List<MJSDKProductInfo>> callback)
	{
		List<int> shopPurchaseGoodsList = GetShopPurchaseGoodsList(shopId);
		GetSDKProductInfo(shopPurchaseGoodsList, (List<MJSDKProductInfo> productInfoData) =>
		{
			callback?.Invoke(productInfoData);
		});
	}

	public void GetGoodsPurchaseProductInfo(int goodsId, Action<List<MJSDKProductInfo>> callback)
	{
		List<int> goodsIdList = new List<int> { goodsId };
		GetSDKProductInfo(goodsIdList, (List<MJSDKProductInfo> productInfoData) =>
		{
			callback?.Invoke(productInfoData);
		});
	}

	public void GetFullSDKInfoLoginIn()
	{
		MJSDKManager.QueryProductInfoList(JsonConvert.SerializeObject((from item in TDBaseTable<TDPurchaseSdkTable, TDPurchaseSdk, int>.GetInstance()
			where !string.IsNullOrEmpty(item.Value.itemId)
			select item.Value.itemId).ToList()), (MJSDKData sdkData) =>
		{
			if (sdkData is MJSDKProductData mJSDKProductData)
			{
				foreach (MJSDKProductInfo item in mJSDKProductData.productInfo)
				{
					int sDKIdByItemId = TDPurchaseSdkTable.GetSDKIdByItemId(item.itemId);
					m_SDKProductInfoList.set_Item(sDKIdByItemId, item);
				}
			}
			if (m_SDKProductInfoList.Count > 0)
			{
				MJLog.LogImportant("GetFullSDKInfoLoginIn InfoListCount: {0} Output First-Goods-PriceDisplay: {1}", m_SDKProductInfoList.Count, m_SDKProductInfoList.get_Item(0).priceDisplay);
			}
			m_isInitFullSDKData = true;
		});
		CancelSetFullSDKReqTimer();
		m_initFullTimer = TimerMgr.instance.Once((float _) =>
		{
			m_isInitFullSDKData = true;
		}, 60f);
	}

	public void CancelSetFullSDKReqTimer()
	{
		if (m_initFullTimer >= 0)
		{
			TimerMgr.instance.Stop(m_initFullTimer);
			m_initFullTimer = -1;
		}
	}

	public void HandleShopGoodsTipSync(SCShopGoodsTipSync rsp)
	{
		if (rsp == null)
		{
			return;
		}
		if (rsp.isAll)
		{
			m_shopGoodsTipSet.Clear();
		}
		if (rsp.tipInfos != null)
		{
			uint[] tipInfos = rsp.tipInfos;
			foreach (uint item in tipInfos)
			{
				m_shopGoodsTipSet.Add(item);
			}
		}
		MarkShopTabReddotStatus();
	}

	public void MarkShopTabReddotStatus()
	{
		foreach (string item in m_shopReddotTree)
		{
			AzurWorld.RedDotMgr.MarkDirty(item);
		}
		MarkTabReddotStatus();
	}

	public void ReqShopGoodsTip(int shopId, int slotId, int goodsId)
	{
		m_shopGoodsTipSet.Add((uint)slotId);
		MarkShopTabReddotStatus();
		CSShopGoodsTipReq cSShopGoodsTipReq = new CSShopGoodsTipReq();
		cSShopGoodsTipReq.shopId = (uint)shopId;
		cSShopGoodsTipReq.slotId = (uint)slotId;
		cSShopGoodsTipReq.goodsId = (uint)goodsId;
		NetManager.SendMessage(CSProtoIDType.CSProtoShopGoodsTipReq, cSShopGoodsTipReq, null, isMask: false);
	}

	public bool IsShopGoodsTipRead(uint slotId)
	{
		return m_shopGoodsTipSet.Contains(slotId);
	}

	public bool IsNonMallShopNeedShowReddot(int shopId)
	{
		TDShop data = TDBaseTable<TDShopTable, TDShop, int>.GetData(shopId, showErrorTips: false);
		if (data.rowOffset == 0)
		{
			return false;
		}
		if (data.goodsList != null && data.goodsList.Count > 0)
		{
			foreach (int goods in data.goodsList)
			{
				if (IsNonMallGoodsNeedShowReddot(goods))
				{
					return true;
				}
			}
		}
		if (data.goodsListPurchase != null && data.goodsListPurchase.Count > 0)
		{
			foreach (int item in data.goodsListPurchase)
			{
				if (IsNonMallGoodsNeedShowReddot(item))
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool IsNonMallGoodsNeedShowReddot(int goodsId)
	{
		TDGoods data = TDBaseTable<TDGoodsTable, TDGoods, int>.GetData(goodsId, showErrorTips: false);
		if (data.rowOffset != 0)
		{
			return data.redDots != 0;
		}
		return false;
	}

	public bool GetNonMallShopReddotStatus(int shopId)
	{
		TDShop data = TDBaseTable<TDShopTable, TDShop, int>.GetData(shopId, showErrorTips: false);
		if (data.rowOffset == 0)
		{
			return false;
		}
		if (data.goodsList != null && data.goodsList.Count > 0)
		{
			foreach (int goods in data.goodsList)
			{
				if (IsNonMallGoodsNeedShowReddot(goods) && IsNonMallGoodsReddotEligible(shopId, goods))
				{
					if (IsFreeLimitedNonMallReddotGoods(goods))
					{
						return true;
					}
					ShopItem singleShopItem = GetSingleShopItem(shopId, goods);
					if (singleShopItem != null && !IsShopGoodsTipRead(singleShopItem.slotId))
					{
						return true;
					}
				}
			}
		}
		if (data.goodsListPurchase != null && data.goodsListPurchase.Count > 0)
		{
			foreach (int item in data.goodsListPurchase)
			{
				if (IsNonMallGoodsNeedShowReddot(item) && IsNonMallGoodsReddotEligible(shopId, item))
				{
					if (IsFreeLimitedNonMallReddotGoods(item))
					{
						return true;
					}
					ShopItem singleShopItem2 = GetSingleShopItem(shopId, item);
					if (singleShopItem2 != null && !IsShopGoodsTipRead(singleShopItem2.slotId))
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public bool IsNonMallGoodsReddotEligible(int shopId, int goodsId)
	{
		return GetShopItemStatus(shopId, goodsId) == 0;
	}

	public bool IsFreeLimitedNonMallReddotGoods(int goodsId)
	{
		TDGoods data = TDBaseTable<TDGoodsTable, TDGoods, int>.GetData(goodsId, showErrorTips: false);
		if (data.rowOffset == 0 || data.redDots == 0)
		{
			return false;
		}
		if (data.goodsNum <= 0)
		{
			return false;
		}
		List<List<int>> costId = data.costId;
		if (costId == null || costId.Count == 0)
		{
			return true;
		}
		List<int> list = costId.get_Item(0);
		if (list == null || list.Count < 3)
		{
			return true;
		}
		return list.get_Item(2) <= 0;
	}

	public bool GetNonMallShopReddotStatusCallback(RedDotNode node)
	{
		int shopId = int.Parse(node.name.Split('_')[3]);
		return GetNonMallShopReddotStatus(shopId);
	}

	public void RegisterShopRedTipStatus(int shopId, RedDotNode parentNode)
	{
		TDShop data = TDBaseTable<TDShopTable, TDShop, int>.GetData(shopId);
		if (data == null || data.goodsList == null)
		{
			return;
		}
		foreach (int goods in data.goodsList)
		{
			TDGoods data2 = TDBaseTable<TDGoodsTable, TDGoods, int>.GetData(goods);
			if (!(data2 == null) && data2.redDots != 0)
			{
				string shopGoodsReddotKey = GetShopGoodsReddotKey(shopId, goods);
				AzurWorld.RedDotMgr.RegistRedDot(shopGoodsReddotKey, parentNode, GetShopGoodsReddotStatus);
				m_shopReddotTree.Add(shopGoodsReddotKey);
			}
		}
	}

	public string GetShopReddotKey(int shopId)
	{
		return $"Shop_Reddot_{shopId}";
	}

	public string GetShopGoodsReddotKey(int shopId, int goodsId)
	{
		return $"Shop_Goods_{shopId}_{goodsId}";
	}

	public bool GetShopGoodsReddotStatus(RedDotNode node)
	{
		string[] array = node.name.Split('_');
		if (array.Length < 4)
		{
			return false;
		}
		int shopId = int.Parse(array[2]);
		int goodsId = int.Parse(array[3]);
		return GetShopGoodsReddotStatus(shopId, goodsId);
	}

	public bool GetShopGoodsReddotStatus(int shopId, int goodsId)
	{
		if (!IsNonMallGoodsNeedShowReddot(goodsId))
		{
			return false;
		}
		if (!IsNonMallGoodsReddotEligible(shopId, goodsId))
		{
			return false;
		}
		if (IsFreeLimitedNonMallReddotGoods(goodsId))
		{
			return true;
		}
		ShopItem singleShopItem = GetSingleShopItem(shopId, goodsId);
		if (singleShopItem == null)
		{
			return false;
		}
		return !IsShopGoodsTipRead(singleShopItem.slotId);
	}

	public void RegisterShopRedExternal(List<ShopInfo> shopList)
	{
		ShopInfo shopInfo = shopList.Find((ShopInfo x) => x.shopId == 504);
		if (shopInfo != null)
		{
			StoreManager.GetStore<AbbysStore>().RegistAbbysShopReddot((int)shopInfo.endTime);
		}
		ShopInfo shopInfo2 = shopList.Find((ShopInfo x) => x.shopId == 502);
		if (shopInfo2 != null)
		{
			RegistEntrustShopReddot((int)shopInfo2.endTime);
		}
	}

	public void ClearShopReddotData()
	{
		m_shopGoodsTipSet.Clear();
		m_shopReddotTree.Clear();
	}

	public int GetClickGiftTimeCount()
	{
		if (_mMallActType2Time <= 0.0)
		{
			return 0;
		}
		return (int)(TimeUtility.NowMillisecond - _mMallActType2Time);
	}

	public void EnterMallStaticPoint()
	{
		VarList args = VarList.Get() < 2 < 0 < 0 < 0 < 0 < 0 < 1;
		AzurWorld.StatisticPointMgr.Dispatch(EStatisticPointEvent.EEnterMall, args);
	}

	public void ChangeMallShopIdStaticPoint(int prevShopId, int nextShopId)
	{
		int num = TDMallShopGroupTable.GetShopGroupIdByShopId(prevShopId);
		int num2 = TDMallShopGroupTable.GetShopGroupIdByShopId(nextShopId);
		if (num == num2)
		{
			num = 0;
			num2 = 0;
		}
		List<int> sortedGoodsIdsByOrderAndId = GetSortedGoodsIdsByOrderAndId(nextShopId);
		VarList args = VarList.Get() < 2 < num < num2 < prevShopId < nextShopId < 0 < 2 < 0 < sortedGoodsIdsByOrderAndId;
		_mMallActType2Time = TimeUtility.NowMillisecond;
		AzurWorld.StatisticPointMgr.Dispatch(EStatisticPointEvent.EEnterMall, args);
	}

	public void ClickMallGiftStaticPoint(int goodsId)
	{
		int clickGiftTimeCount = GetClickGiftTimeCount();
		VarList args = VarList.Get() < 2 < 0 < 0 < 0 < 0 < goodsId < 3 < clickGiftTimeCount;
		AzurWorld.StatisticPointMgr.Dispatch(EStatisticPointEvent.EEnterMall, args);
	}

	public int GetClickNoneMallGiftTimeCount()
	{
		if (_mNoneMallActType2Time <= 0.0)
		{
			return 0;
		}
		return (int)(TimeUtility.NowMillisecond - _mNoneMallActType2Time);
	}

	public void EnterNoneMallStaticPoint()
	{
		VarList args = VarList.Get() < 1 < 0 < 0 < 0 < 0 < 0 < 1;
		AzurWorld.StatisticPointMgr.Dispatch(EStatisticPointEvent.EEnterMall, args);
	}

	public void ChangeNoneMallShopIdStaticPoint(int prevShopId, int nextShopId, int prevTab = 0, int nextTab = 0)
	{
		if (prevTab == nextTab)
		{
			prevTab = 0;
			nextTab = 0;
		}
		List<int> sortedShopGoodsIds = GetSortedShopGoodsIds(nextShopId);
		VarList args = VarList.Get() < 1 < prevTab < nextTab < prevShopId < nextShopId < 0 < 2 < 0 < sortedShopGoodsIds;
		_mNoneMallActType2Time = TimeUtility.NowMillisecond;
		AzurWorld.StatisticPointMgr.Dispatch(EStatisticPointEvent.EEnterMall, args);
	}

	public void ClickNoneMallGiftStaticPoint(int goodsId)
	{
		int clickNoneMallGiftTimeCount = GetClickNoneMallGiftTimeCount();
		VarList args = VarList.Get() < 1 < 0 < 0 < 0 < 0 < goodsId < 3 < clickNoneMallGiftTimeCount;
		AzurWorld.StatisticPointMgr.Dispatch(EStatisticPointEvent.EEnterMall, args);
	}

	public void EnterMonthlyCardStaticPoint(int prevTab = 0, int prevShopId = 0)
	{
		VarList args = VarList.Get() < 3 < prevTab < 0 < prevShopId < 0 < 0 < 2;
		AzurWorld.StatisticPointMgr.Dispatch(EStatisticPointEvent.EEnterMall, args);
	}

	public void EnterPassportStaticPoint(int prevTab = 0, int prevShopId = 0)
	{
		VarList args = VarList.Get() < 4 < prevTab < 0 < prevShopId < 0 < 0 < 2;
		AzurWorld.StatisticPointMgr.Dispatch(EStatisticPointEvent.EEnterMall, args);
	}

	public void EnterDormShopIdStaticPoint(int shopId)
	{
		int shopGroupIdByShopId = TDMallShopGroupTable.GetShopGroupIdByShopId(shopId);
		VarList args = VarList.Get() < 2 < 0 < shopGroupIdByShopId < 0 < shopId < 0 < 1;
		AzurWorld.StatisticPointMgr.Dispatch(EStatisticPointEvent.EEnterMall, args);
	}

	public void RechargeClickStaticPoint(int goodsId)
	{
		TDMallPayGoods data = TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(goodsId);
		if (!(data == null))
		{
			TDPurchaseSdk data2 = TDBaseTable<TDPurchaseSdkTable, TDPurchaseSdk, int>.GetData(data.purchaseSdkID);
			if (!(data2 == null))
			{
				int clickGiftTimeCount = GetClickGiftTimeCount();
				VarList args = VarList.Get() < data.purchaseSdkID < data2.itemId < clickGiftTimeCount < goodsId;
				AzurWorld.StatisticPointMgr.Dispatch(EStatisticPointEvent.ERechargeClick, args);
			}
		}
	}

	public void RechargeClickStaticPointBySDKId(int sdkId)
	{
		TDPurchaseSdk data = TDBaseTable<TDPurchaseSdkTable, TDPurchaseSdk, int>.GetData(sdkId);
		if (!(data == null))
		{
			int clickGiftTimeCount = GetClickGiftTimeCount();
			VarList args = VarList.Get() < sdkId < data.itemId < clickGiftTimeCount < sdkId;
			AzurWorld.StatisticPointMgr.Dispatch(EStatisticPointEvent.ERechargeClick, args);
		}
	}

	public void ERechargeStartStaticPoint(int goodsId, string gameorder)
	{
		TDMallPayGoods data = TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(goodsId);
		if (!(data == null))
		{
			TDPurchaseSdk data2 = TDBaseTable<TDPurchaseSdkTable, TDPurchaseSdk, int>.GetData(data.purchaseSdkID);
			if (!(data2 == null))
			{
				int clickGiftTimeCount = GetClickGiftTimeCount();
				VarList args = VarList.Get() < data.purchaseSdkID < data2.itemId < clickGiftTimeCount < goodsId < gameorder;
				AzurWorld.StatisticPointMgr.Dispatch(EStatisticPointEvent.ERechargeStart, args);
			}
		}
	}

	public void ERechargeStartStaticPointBySDKId(int sdkId, string gameorder)
	{
		TDPurchaseSdk data = TDBaseTable<TDPurchaseSdkTable, TDPurchaseSdk, int>.GetData(sdkId);
		if (!(data == null))
		{
			int clickGiftTimeCount = GetClickGiftTimeCount();
			VarList args = VarList.Get() < sdkId < data.itemId < clickGiftTimeCount < sdkId < gameorder;
			AzurWorld.StatisticPointMgr.Dispatch(EStatisticPointEvent.ERechargeStart, args);
		}
	}

	public void ERechargeReceiveStaticPoint(string gameorder)
	{
		int clickGiftTimeCount = GetClickGiftTimeCount();
		VarList args = VarList.Get() < gameorder < clickGiftTimeCount;
		AzurWorld.StatisticPointMgr.Dispatch(EStatisticPointEvent.ERechargeReceive, args);
	}

	public void ERechargeDeliverStaticPoint(string gameorder)
	{
		int clickGiftTimeCount = GetClickGiftTimeCount();
		VarList args = VarList.Get() < gameorder < clickGiftTimeCount;
		AzurWorld.StatisticPointMgr.Dispatch(EStatisticPointEvent.ERechargeDeliver, args);
	}

	public void ShopRecommendJumpClickStaticPoint(int shopRecommendId)
	{
		VarList args = VarList.Get() < shopRecommendId;
		AzurWorld.StatisticPointMgr.Dispatch(EStatisticPointEvent.EShopRecommendJumpClick, args);
	}

	public void HandleNovicePackSync(NovicePackInfo info)
	{
		m_novicePackInfo = info;
		EventAdapter<EShopEvent>.instance.DispatchEvent(EShopEvent.NovicePackSync);
		MarkTabReddotStatus();
	}

	public bool IsShopMall(int shopId)
	{
		return TDBaseTable<TDMallShopTable, TDMallShop, int>.GetData(shopId, showErrorTips: false) != null;
	}

	public bool IsGoodsMall(int goodsId)
	{
		TDMallGoods data = TDBaseTable<TDMallGoodsTable, TDMallGoods, int>.GetData(goodsId, showErrorTips: false);
		if (data != null && data.rowOffset != 0)
		{
			return true;
		}
		TDMallPayGoods data2 = TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(goodsId, showErrorTips: false);
		if (data2 != null)
		{
			return data2.rowOffset != 0;
		}
		return false;
	}

	public bool IsShopGroupMall(int shopGroupId)
	{
		TDMallShopGroup data = TDBaseTable<TDMallShopGroupTable, TDMallShopGroup, int>.GetData(shopGroupId, showErrorTips: false);
		if (data != null)
		{
			return data.isMall;
		}
		return false;
	}

	public List<int> GetSubTabIds(int shopGroupId)
	{
		if (IsShopGroupMall(shopGroupId))
		{
			return GetRemoveShelveSoldSubTabIds(shopGroupId);
		}
		return GetNonMallSubTabIds(shopGroupId);
	}

	public List<int> GetRemoveShelveSoldSubTabIds(int shopGroupId)
	{
		List<int> list = new List<int>();
		foreach (int item in TDMallShopGroupTable.GetShopIdsByGroupId(shopGroupId))
		{
			TDMallShop data = TDBaseTable<TDMallShopTable, TDMallShop, int>.GetData(item, showErrorTips: false);
			bool flag = true;
			if (data.serverMallType == 2)
			{
				flag = IsLoginGiftPackShopOnShelf(NovicePackInfo);
			}
			else if (data.tabShowCtrl == 1 && data.timelimit <= 0)
			{
				flag = false;
				foreach (int goods in data.goodsList)
				{
					if (GetGoodsHaveAnyStockNum(item, goods))
					{
						flag = true;
						break;
					}
				}
				foreach (int item2 in data.goodsListPurchase)
				{
					if (GetGoodsHaveAnyStockNum(item, item2))
					{
						flag = true;
						break;
					}
				}
			}
			if (data.systemUnLockId > 0)
			{
				flag = AzurWorld.IntegrateMgr.SystemUnlockModule.getOnlySystemUnlock(data.systemUnLockId) & flag;
			}
			if (flag)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public int GetMainTabIndex(int shopGroupId)
	{
		return m_mainTabIds.IndexOf(shopGroupId);
	}

	public int GetSubTabIndex(int mainTabId)
	{
		return m_mainTabChosenSubTabIds.GetValueOrDefault(mainTabId, -1);
	}

	public int GetMainTabIndexNow()
	{
		return m_mainTabNow;
	}

	public TDMallShopGroup GetShopGroup(int shopGroupId)
	{
		return TDBaseTable<TDMallShopGroupTable, TDMallShopGroup, int>.GetData(shopGroupId);
	}

	public TDMallShop GetShop(int shopId)
	{
		return TDBaseTable<TDMallShopTable, TDMallShop, int>.GetData(shopId);
	}

	public TDMallGoods GetGoods(int goodsId)
	{
		return TDBaseTable<TDMallGoodsTable, TDMallGoods, int>.GetData(goodsId);
	}

	public int GetGoodLeftBuyTime(int goodId)
	{
		int shopIdByGoodsId = TDMallShopTable.GetShopIdByGoodsId(goodId);
		return GetGoodsStockNum(shopIdByGoodsId, goodId);
	}

	public List<int> GetAllActiveMallShop()
	{
		List<int> list = new List<int>();
		foreach (int mainTabId in MainTabIds)
		{
			foreach (int shop in TDBaseTable<TDMallShopGroupTable, TDMallShopGroup, int>.GetData(mainTabId, showErrorTips: false).shopList)
			{
				if (IsShopCanEnter(shop))
				{
					list.Add(shop);
				}
			}
		}
		return list;
	}

	public void ReqMallInitInfo(EWorldEvent id, VarList args)
	{
		ReqPopupRewards();
		if (!m_isMallFirstReq)
		{
			FullReqGameServerInfo();
			GetFullSDKInfoLoginIn();
			InitMallShopSystemIdList();
			m_isMallFirstReq = true;
		}
	}

	public void FullReqGameServerInfo()
	{
		RefreshMainTab();
		ReqGetAllShopGoodsList();
		ReqGetAllNonMallShopGoodsList();
		ReqGetRechargeDiamondInfo();
		RegisterRedTipStatus();
	}

	public void RefreshMainTab()
	{
		m_mainTabIds.Clear();
		List<int> allShopGroupIds = TDMallShopGroupTable.GetAllShopGroupIds();
		List<int> list = new List<int>();
		foreach (int item in allShopGroupIds)
		{
			bool flag = IsTabCanEnter(item);
			SetShopTabRefreshTimer(item);
			if (flag)
			{
				list.Add(item);
			}
		}
		list.Sort((int a, int b) =>
		{
			TDMallShopGroup data = TDBaseTable<TDMallShopGroupTable, TDMallShopGroup, int>.GetData(a);
			TDMallShopGroup data2 = TDBaseTable<TDMallShopGroupTable, TDMallShopGroup, int>.GetData(b);
			return data.order.CompareTo(data2.order);
		});
		m_mainTabIds.AddRange(list);
		EventAdapter<EShopEvent>.instance.DispatchEvent(EShopEvent.RefreshMainTab);
		CheckRedTipTreeRegisterStatus();
	}

	public static bool IsTabCanEnter(int shopGroupId)
	{
		TDMallShopGroup data = TDBaseTable<TDMallShopGroupTable, TDMallShopGroup, int>.GetData(shopGroupId, showErrorTips: false);
		if (data == null)
		{
			return false;
		}
		bool isMall = data.isMall;
		foreach (int item in TDMallShopGroupTable.GetShopIdsByGroupId(shopGroupId))
		{
			if (isMall ? IsShopCanEnter(item) : IsNonMallShopCanEnter(item))
			{
				return true;
			}
		}
		return false;
	}

	public int CheckAndGetFirstCanEnterShopInMainTab(int shopGroupId, List<int> shopIdList, int curIndexId)
	{
		bool isMall = TDBaseTable<TDMallShopGroupTable, TDMallShopGroup, int>.GetData(shopGroupId, showErrorTips: false).isMall;
		int shopId = shopIdList.get_Item(curIndexId);
		if (isMall ? IsShopCanEnter(shopId) : IsNonMallShopCanEnter(shopId))
		{
			return curIndexId;
		}
		for (int i = 0; i < shopIdList.Count; i++)
		{
			if (isMall ? IsShopCanEnter(shopIdList.get_Item(i)) : IsNonMallShopCanEnter(shopIdList.get_Item(i)))
			{
				return i;
			}
		}
		return -1;
	}

	public void ShowTabCantEnterTip(int shopGroupId)
	{
		foreach (int item in TDMallShopGroupTable.GetShopIdsByGroupId(shopGroupId))
		{
			TDMallShop data = TDBaseTable<TDMallShopTable, TDMallShop, int>.GetData(item, showErrorTips: false);
			if (data != null && data.systemUnLockId > 0)
			{
				WorldAdapter.ShowFlyMsg(TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetData(data.systemUnLockId, showErrorTips: false).gmCloseTips.value);
				break;
			}
		}
	}

	public static bool IsShopCanEnter(int shopId)
	{
		TDMallShop data = TDBaseTable<TDMallShopTable, TDMallShop, int>.GetData(shopId, showErrorTips: false);
		bool flag = true;
		bool flag2 = true;
		bool flag3 = true;
		if (data != null)
		{
			if (data.systemUnLockId > 0)
			{
				flag = AzurWorld.IntegrateMgr.SystemUnlockModule.getSystemIsOpen(data.systemUnLockId);
			}
			if (data.timelimit > 0)
			{
				double nowServer = TimeUtility.NowServer;
				flag2 = AzurWorld.CommonTimeManager.IsTimeLimitOnline(data.timelimit, nowServer);
			}
			List<List<int>> unlockCondition = data.unlockCondition;
			if (unlockCondition != null && unlockCondition.Count > 0)
			{
				flag3 = AzurWorld.ConditionMgr.CheckCond(data.unlockCondition);
			}
			return flag & flag2 & flag3;
		}
		return false;
	}

	public List<int> GetSortedGoodsIdsByOrderAndId(int shopId)
	{
		List<int> shopGoodsList = GetShopGoodsList(shopId);
		List<int> shopPurchaseGoodsList = GetShopPurchaseGoodsList(shopId);
		List<int> list = new List<int>(shopGoodsList.Count + shopPurchaseGoodsList.Count);
		list.AddRange(shopGoodsList);
		list.AddRange(shopPurchaseGoodsList);
		if (list.Count == 0)
		{
			return list;
		}
		list.RemoveAll((int id) => IsGoodsDisappeared(shopId, id));
		if (list.Count == 0)
		{
			return list;
		}
		list.RemoveAll((int id) => !IsMallGoodsShowConditionMet(id));
		if (list.Count == 0)
		{
			return list;
		}
		Dictionary<int, (int status, int order)> sortKey = new Dictionary<int, (int, int)>(list.Count);
		foreach (int item2 in list)
		{
			int item = (IsGoodsThePurchaseGoods(item2) ? TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(item2, showErrorTips: false).order : TDBaseTable<TDMallGoodsTable, TDMallGoods, int>.GetData(item2, showErrorTips: false).order);
			sortKey.set_Item(item2, (GetGoodsStatus(shopId, item2), item));
		}
		list.Sort((int a, int b) =>
		{
			(int, int) tuple = sortKey.get_Item(a);
			(int, int) tuple2 = sortKey.get_Item(b);
			if (tuple.Item1 != tuple2.Item1)
			{
				return tuple.Item1.CompareTo(tuple2.Item1);
			}
			return (tuple.Item2 != tuple2.Item2) ? tuple.Item2.CompareTo(tuple2.Item2) : a.CompareTo(b);
		});
		return list;
	}

	private bool IsMallGoodsShowConditionMet(int goodsId)
	{
		string showCondition;
		if (IsGoodsThePurchaseGoods(goodsId))
		{
			TDMallPayGoods data = TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(goodsId, showErrorTips: false);
			if (data.rowOffset == 0)
			{
				return true;
			}
			showCondition = data.showCondition;
		}
		else
		{
			TDMallGoods data2 = TDBaseTable<TDMallGoodsTable, TDMallGoods, int>.GetData(goodsId, showErrorTips: false);
			if (data2.rowOffset == 0)
			{
				return true;
			}
			showCondition = data2.showCondition;
		}
		if (string.IsNullOrEmpty(showCondition))
		{
			return true;
		}
		return WorldAdapter.CheckConditionIsComplete(showCondition, isGroup: true);
	}

	public bool CheckGiftPackageCanShow(int goodsId)
	{
		int shopIdByGoodsId = TDMallShopTable.GetShopIdByGoodsId(goodsId);
		bool flag = IsGoodsDisappeared(shopIdByGoodsId, goodsId);
		bool flag2 = IsMallGoodsShowConditionMet(goodsId);
		bool goodsHaveAnyStockNum = GetGoodsHaveAnyStockNum(shopIdByGoodsId, goodsId);
		return !flag & flag2 & goodsHaveAnyStockNum;
	}

	private void HandleShopInfo(SCPlayerMallGetDiamondGoodsList rsp)
	{
		if (rsp != null)
		{
			m_goodsList.set_Item((int)rsp.diamondShopId, rsp.diamondGoodsLists);
		}
	}

	public List<PlayerMallGoods> GetGoodsListByShopId(int shopId)
	{
		return m_goodsList.GetValueOrDefault(shopId);
	}

	public PlayerMallGoods GetSingleGoodsInfoByParams(int shopId, int goodId)
	{
		List<PlayerMallGoods> valueOrDefault = m_goodsList.GetValueOrDefault(shopId);
		List<PlayerMallGoods> valueOrDefault2 = m_purchaseGoodsList.GetValueOrDefault(shopId);
		if (valueOrDefault != null)
		{
			foreach (PlayerMallGoods item in valueOrDefault)
			{
				if (item.goodsId == goodId)
				{
					return item;
				}
			}
		}
		if (valueOrDefault2 != null)
		{
			foreach (PlayerMallGoods item2 in valueOrDefault2)
			{
				if (item2.goodsId == goodId)
				{
					return item2;
				}
			}
		}
		return null;
	}

	public List<int> GetShopFullGoodsList(int shopId)
	{
		List<int> list = new List<int>();
		bool flag = !m_goodsList.TryGetValue(shopId, out var value);
		bool flag2 = !m_purchaseGoodsList.TryGetValue(shopId, out var value2);
		if (flag & flag2)
		{
			return list;
		}
		if (value != null)
		{
			foreach (PlayerMallGoods item in value)
			{
				if (IsGoodsStillOnline((int)item.goodsId))
				{
					list.Add((int)item.goodsId);
				}
			}
		}
		if (value2 != null)
		{
			foreach (PlayerMallGoods item2 in value2)
			{
				if (IsGoodsStillOnline((int)item2.goodsId))
				{
					list.Add((int)item2.goodsId);
				}
			}
		}
		return list;
	}

	public List<int> GetShopGoodsList(int shopId)
	{
		List<int> list = new List<int>();
		if (!m_goodsList.TryGetValue(shopId, out var value) || value == null)
		{
			return list;
		}
		foreach (PlayerMallGoods item in value)
		{
			if (IsGoodsStillOnline((int)item.goodsId))
			{
				list.Add((int)item.goodsId);
			}
		}
		return list;
	}

	public void RefreshGoodsAfterBought(SCPlayerMallBuyDiamondGoods rsp, Action callback)
	{
		if (m_goodsList.TryGetValue((int)rsp.diamondShopId, out var value))
		{
			foreach (PlayerMallGoods item in value)
			{
				if (item.goodsId == rsp.diamondGoods.goodsId)
				{
					item.currPurchaseNum = rsp.diamondGoods.currPurchaseNum;
					if (GetGoodsStockNum((int)rsp.diamondShopId, (int)item.goodsId) == 0)
					{
						ReqGetGoodsList((int)rsp.diamondShopId);
					}
				}
			}
		}
		callback?.Invoke();
	}

	public bool IsShopStillOnline(int shopId)
	{
		TDMallShop shop = GetShop(shopId);
		if (shop != null && shop.timelimit > 0)
		{
			double nowServer = TimeUtility.NowServer;
			return AzurWorld.CommonTimeManager.IsTimeLimitOnline(shop.timelimit, nowServer);
		}
		return true;
	}

	public bool IsGoodsStillOnline(int goodsId)
	{
		int shopIdByGoodsId = TDMallShopTable.GetShopIdByGoodsId(goodsId);
		PlayerMallGoods singleGoodsInfoByParams = GetSingleGoodsInfoByParams(shopIdByGoodsId, goodsId);
		if (singleGoodsInfoByParams == null)
		{
			return false;
		}
		double nowServer = TimeUtility.NowServer;
		if (singleGoodsInfoByParams.beginTime == 0L && singleGoodsInfoByParams.endTime == 0L)
		{
			return true;
		}
		if (nowServer < (double)singleGoodsInfoByParams.beginTime || nowServer > (double)singleGoodsInfoByParams.endTime)
		{
			return false;
		}
		return true;
	}

	public bool IsGoodsDisappeared(int shopId, int goodsId)
	{
		TDMallGoods data = TDBaseTable<TDMallGoodsTable, TDMallGoods, int>.GetData(goodsId, showErrorTips: false);
		if (data.rowOffset != 0)
		{
			return EvaluateGoodsDisappearType(data.disappearType, shopId, goodsId);
		}
		TDMallPayGoods data2 = TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(goodsId, showErrorTips: false);
		if (data2.rowOffset != 0)
		{
			return EvaluateGoodsDisappearType(data2.disappearType, shopId, goodsId);
		}
		return false;
	}

	private bool EvaluateGoodsDisappearType(int disappearType, int shopId, int goodsId)
	{
		switch (disappearType)
		{
		case 3:
			return false;
		case 2:
			return GetGoodsStockNum(shopId, goodsId) <= 0;
		case 1:
		{
			PlayerMallGoods singleGoodsInfoByParams = GetSingleGoodsInfoByParams(shopId, goodsId);
			if (singleGoodsInfoByParams != null && singleGoodsInfoByParams.endTime != 0)
			{
				return TimeUtility.NowServer >= (double)singleGoodsInfoByParams.endTime;
			}
			return !IsGoodsStillOnline(goodsId);
		}
		default:
			return false;
		}
	}

	public ulong GetGoodsEndtime(int goodsId)
	{
		int shopIdByGoodsId = TDMallShopTable.GetShopIdByGoodsId(goodsId);
		PlayerMallGoods singleGoodsInfoByParams = GetSingleGoodsInfoByParams(shopIdByGoodsId, goodsId);
		if (singleGoodsInfoByParams == null)
		{
			return 0uL;
		}
		if (singleGoodsInfoByParams.endTime == long.MaxValue)
		{
			return 0uL;
		}
		int showEndTimeMaxNum = GetShowEndTimeMaxNum();
		if ((double)singleGoodsInfoByParams.endTime - TimeUtility.NowServer >= (double)showEndTimeMaxNum)
		{
			return 0uL;
		}
		return singleGoodsInfoByParams.endTime;
	}

	public int GetShowEndTimeMaxNum()
	{
		return TDGameTable.GetData("MALLSHOP_GOODS_TIME_LIMIT").intVal * 24 * 60 * 60;
	}

	public ulong GetGoodsResetTime(int goodsId)
	{
		int shopIdByGoodsId = TDMallShopTable.GetShopIdByGoodsId(goodsId);
		PlayerMallGoods singleGoodsInfoByParams = GetSingleGoodsInfoByParams(shopIdByGoodsId, goodsId);
		if (singleGoodsInfoByParams == null)
		{
			return 0uL;
		}
		if (singleGoodsInfoByParams.resetTime == long.MaxValue)
		{
			return 0uL;
		}
		return singleGoodsInfoByParams.resetTime;
	}

	public (ulong, bool) GetGoodsLatestTime(int goodsId)
	{
		ulong goodsEndtime = GetGoodsEndtime(goodsId);
		ulong goodsResetTime = GetGoodsResetTime(goodsId);
		if (goodsEndtime == 0)
		{
			return (goodsResetTime, false);
		}
		if (goodsResetTime == 0)
		{
			return (goodsEndtime, true);
		}
		ulong item = ((goodsEndtime < goodsResetTime) ? goodsEndtime : goodsResetTime);
		bool item2 = goodsEndtime < goodsResetTime;
		return (item, item2);
	}

	public ulong GetOriginalGoodsEndTime(int goodsId)
	{
		TDMallPayGoods mallPayGoodsConfig = GetMallPayGoodsConfig(goodsId);
		if (mallPayGoodsConfig == null)
		{
			return 0uL;
		}
		if (mallPayGoodsConfig.originalPriceGoodsId > 0)
		{
			return GetGoodsEndtime(mallPayGoodsConfig.originalPriceGoodsId);
		}
		return 0uL;
	}

	public (bool, int) IsHaveNotGainSpecialItem(string item)
	{
		List<RewardData> rewardDataList = RewardUtil.GetRewardDataList(item);
		bool item2 = false;
		int item3 = 0;
		foreach (RewardData item4 in rewardDataList)
		{
			if (item4.itemType != 37 && item4.itemType != 34 && item4.itemType != 39 && item4.itemType != 40 && item4.itemType != 41)
			{
				continue;
			}
			item2 = true;
			if (item4.itemType == 39)
			{
				if (!AzurWorld.heroMgr.HasHeroClothing(item4.itemId))
				{
					item3 = item4.itemId;
					break;
				}
			}
			else if (item4.itemType == 34)
			{
				if (!MyPlayerHelper.IsClothUnLock(item4.itemId))
				{
					item3 = item4.itemId;
					break;
				}
			}
			else if (item4.itemType == 37)
			{
				if (!StoreManager.GetStore<PetStore>().HasPetSkin(item4.itemId))
				{
					item3 = item4.itemId;
					break;
				}
			}
			else if (item4.itemType == 40)
			{
				if (!StoreManager.GetStore<HomeDormStore>().homeDormHeroBackGroundData.GetIsHasSceneItem((uint)item4.itemId))
				{
					item3 = item4.itemId;
					break;
				}
			}
			else if (item4.itemType == 41 && !AzurWorld.mountMgr.CheckContainsVehicleByCfgId(item4.itemId))
			{
				item3 = item4.itemId;
				break;
			}
		}
		return (item2, item3);
	}

	public void SetSpecialShop(bool isEnter)
	{
		IsInSpecialShop = isEnter;
	}

	public int GetGoodsStockNum(int shopId, int goodsId)
	{
		PlayerMallGoods singleGoodsInfoByParams = GetSingleGoodsInfoByParams(shopId, goodsId);
		if (singleGoodsInfoByParams == null)
		{
			return 0;
		}
		TDMallGoods goods = GetGoods(goodsId);
		TDMallPayGoods mallPayGoodsConfig = GetMallPayGoodsConfig(goodsId);
		string text = "";
		int num = 1;
		if (goods != null)
		{
			text = goods.item;
			num = goods.goodsNum;
		}
		else
		{
			text = mallPayGoodsConfig.item;
			num = mallPayGoodsConfig.goodsNum;
		}
		(bool, int) tuple = IsHaveNotGainSpecialItem(text);
		int num2 = Math.Max(0, (int)(num - singleGoodsInfoByParams.currPurchaseNum));
		if (!tuple.Item1)
		{
			if (num <= 0)
			{
				return 999;
			}
			return num2;
		}
		if (tuple.Item2 == 0 || num2 <= 0)
		{
			return 0;
		}
		return num2;
	}

	public int GetGoodsFullStock(int goodsId)
	{
		bool flag = IsGoodsThePurchaseGoods(goodsId);
		int num = 0;
		num = ((!flag) ? GetGoods(goodsId).goodsNum : GetMallPayGoodsConfig(goodsId).goodsNum);
		if (num <= 0)
		{
			return -1;
		}
		return num;
	}

	public bool GetGoodsHaveAnyStockNum(int shopId, int goodsId)
	{
		if (GetGoodsFullStock(goodsId) <= 0)
		{
			return true;
		}
		return GetGoodsStockNum(shopId, goodsId) > 0;
	}

	public int GetGoodsStatus(int shopId, int goodsId)
	{
		if (!GetGoodsHaveAnyStockNum(shopId, goodsId))
		{
			return 2;
		}
		if (!IsGoodsStillOnline(goodsId))
		{
			return 1;
		}
		if (!GetGoodsUnLock(shopId, goodsId))
		{
			return 1;
		}
		return 0;
	}

	public bool GetKiboFashionGoodsBuyStatus(int petSkinId)
	{
		TDMallPayGoods payGoodsContainShopKiboSkinId = TDMallPayGoodsTable.GetPayGoodsContainShopKiboSkinId(petSkinId);
		if (payGoodsContainShopKiboSkinId == null || payGoodsContainShopKiboSkinId.goodsId == 0)
		{
			return false;
		}
		int shopIdByGoodsId = TDMallShopTable.GetShopIdByGoodsId(payGoodsContainShopKiboSkinId.goodsId);
		if (GetGoodsStatus(shopIdByGoodsId, payGoodsContainShopKiboSkinId.goodsId) == 0)
		{
			return true;
		}
		return false;
	}

	public bool GetKiboFashionByLoginGiftShop(int petskinId)
	{
		TDMallShop data = TDBaseTable<TDMallShopTable, TDMallShop, int>.GetData(202, showErrorTips: false);
		if (data == null)
		{
			return false;
		}
		if (!TDMallShopGiftpackLoginTable.IsContainShopKiboSkinId(ModuleShopSpecialGift.ParseSharpSeparatedIntAt(data.param, 1), petskinId))
		{
			return false;
		}
		return true;
	}

	public bool IsLoginGiftPackShopOnShelf(NovicePackInfo info)
	{
		if (info == null)
		{
			return true;
		}
		List<TDMallShopGiftpackLogin> dataByGroupId = TDMallShopGiftpackLoginTable.GetDataByGroupId((int)info.groupId);
		HashSet<uint> hashSet = ((info.alreadyFetcheds != null) ? new HashSet<uint>(info.alreadyFetcheds) : null);
		foreach (TDMallShopGiftpackLogin item in dataByGroupId)
		{
			if (hashSet == null || !hashSet.Contains((uint)item.id))
			{
				return true;
			}
		}
		return false;
	}

	public Color GetFashionQualityColor(string item)
	{
		ColorUtility.TryParseHtmlString("#9da8c1", out var color);
		if (item == null)
		{
			return color;
		}
		foreach (RewardData rewardData in RewardUtil.GetRewardDataList(item))
		{
			if (rewardData.itemType == 37 || rewardData.itemType == 34 || rewardData.itemType == 39 || rewardData.itemType == 41)
			{
				switch (WorldAdapter.GetItemQuality(rewardData.itemType, rewardData.itemId))
				{
				case 4:
					ColorUtility.TryParseHtmlString("#f6b01a", out color);
					break;
				case 3:
					ColorUtility.TryParseHtmlString("#c480dc", out color);
					break;
				case 2:
					ColorUtility.TryParseHtmlString("#6397db", out color);
					break;
				case 1:
					ColorUtility.TryParseHtmlString("#82d58a", out color);
					break;
				default:
					ColorUtility.TryParseHtmlString("#9da8c1", out color);
					break;
				}
			}
		}
		return color;
	}

	public (bool isMax, string heroName) CheckHeroMaxStar(int itemType, int itemId)
	{
		if (itemType != 1)
		{
			return (isMax: false, heroName: null);
		}
		int num = 0;
		if (LuaShitManager.L_HeroStore.DoFunc<int, bool>("getHasHero", itemId))
		{
			num = AzurWorld.heroMgr.GetHeroByConfigId(itemId).heroGrade;
		}
		LuaTable luaTable = LuaShitManager.GetTpl("getHeroTpl").DoFunc<int, int, LuaTable>("getGradeUpItem", itemId, num);
		if (luaTable == null || !luaTable.ContainsKey(1) || !luaTable.ContainsKey(2))
		{
			return (isMax: false, heroName: null);
		}
		int t = luaTable.Get<int>(1);
		int val = luaTable.Get<int>(2);
		int num2 = LuaShitManager.L_ItemTplManager.DoFunc<int, int, int>("getItemNum", 3, t);
		int intVal = TDGameTable.GetData("HERO_MAX_GRADE").intVal;
		if (Mathf.FloorToInt((float)num2 / (float)Math.Max(1, val)) + num >= intVal)
		{
			string value = TDBaseTable<TDHeroTable, TDHero, int>.GetData(itemId).name.value;
			return (isMax: true, heroName: value);
		}
		return (isMax: false, heroName: null);
	}

	public bool CheckDormGoodsRedDotNew(int goodsId)
	{
		bool num = TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(goodsId, showErrorTips: false).redDots > 0 && GetReddotStatus(goodsId);
		int goodsStatus = GetGoodsStatus(701, goodsId);
		if (num)
		{
			return goodsStatus != 2;
		}
		return false;
	}

	public string GetShopDormGoodsNewReddotKey(int goodsId)
	{
		uint myPlayerId = AzurWorld.playerMgr.myPlayerId;
		return string.Format("{0}_{1}_{2}", "ShopDormGoodsNew", goodsId, myPlayerId);
	}

	public bool CheckShopDormGoodsNewRedDot()
	{
		foreach (KeyValuePair<int, int> dormHeroGood in GetDormHeroGoods(701))
		{
			if (CheckDormGoodsRedDotNew(dormHeroGood.Value))
			{
				return true;
			}
		}
		return false;
	}

	public void ClearDormGoodsRedNew(int goodsId)
	{
		string shopDormGoodsNewReddotKey = GetShopDormGoodsNewReddotKey(goodsId);
		PlayerPrefsUtility.SetString(shopDormGoodsNewReddotKey, "1");
		AzurWorld.RedDotMgr.RefreshRedDot(shopDormGoodsNewReddotKey);
		AzurWorld.RedDotMgr.RefreshRedDot("ShopDromEntry_New_Goods");
	}

	public Dictionary<int, int> GetDormHeroGoods(int shopId)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		if (TDBaseTable<TDMallShopTable, TDMallShop, int>.GetData(shopId, showErrorTips: false) != null)
		{
			List<int> shopPurchaseGoodsList = GetShopPurchaseGoodsList(shopId);
			if (shopPurchaseGoodsList != null && shopPurchaseGoodsList.Count > 0)
			{
				foreach (int item in shopPurchaseGoodsList)
				{
					TDMallPayGoods data = TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(item, showErrorTips: false);
					if (data != null)
					{
						RewardData rewardDataByItemType = data.GetRewardDataByItemType(40);
						if (rewardDataByItemType.itemId > 0)
						{
							dictionary.Add(TDBaseTable<TDHomeDormItemTable, TDHomeDormItem, int>.GetData(rewardDataByItemType.itemId, showErrorTips: false).heroId, item);
						}
					}
				}
			}
		}
		return dictionary;
	}

	public bool GetGoodsUnLock(int shopId, int goodsId)
	{
		if (GetGoodsUnLockProcessCondition(shopId, goodsId))
		{
			return GetGoodsUnLockStaticCondition(shopId, goodsId);
		}
		return false;
	}

	public bool GetGoodsUnLockProcessCondition(int shopId, int goodsId)
	{
		PlayerMallGoods singleGoodsInfoByParams = GetSingleGoodsInfoByParams(shopId, goodsId);
		if (singleGoodsInfoByParams == null)
		{
			return false;
		}
		uint[] unlockCondIds = singleGoodsInfoByParams.unlockCondIds;
		if (unlockCondIds != null && unlockCondIds.Length > 0)
		{
			return singleGoodsInfoByParams.isAllCondDone;
		}
		return true;
	}

	public string GetGoodsUnLockWords(int goodsId)
	{
		int shopIdByGoodsId = TDMallShopTable.GetShopIdByGoodsId(goodsId);
		if (GetGoodsUnLock(shopIdByGoodsId, goodsId))
		{
			return "";
		}
		List<int> goodsUnLockProcessConditionId = GetGoodsUnLockProcessConditionId(shopIdByGoodsId, goodsId);
		if (goodsUnLockProcessConditionId.get_Item(0) != -1)
		{
			TDCommonCondition data = TDBaseTable<TDCommonConditionTable, TDCommonCondition, int>.GetData(goodsUnLockProcessConditionId.get_Item(0));
			return ((data.descShow.value == "") ? "" : data.descShow.value) + goodsUnLockProcessConditionId.get_Item(1) + "/" + goodsUnLockProcessConditionId.get_Item(2);
		}
		List<int> goodsUnLockStaticConditionId = GetGoodsUnLockStaticConditionId(shopIdByGoodsId, goodsId);
		if (goodsUnLockStaticConditionId.get_Item(0) != -1)
		{
			return TDBaseTable<TDCommonConditionTable, TDCommonCondition, int>.GetData(goodsUnLockStaticConditionId.get_Item(0)).descShow.value.Replace("{playerlevel}", goodsUnLockStaticConditionId.get_Item(1).ToString());
		}
		return "";
	}

	public List<int> GetGoodsUnLockProcessConditionId(int shopId, int goodsId)
	{
		List<int> result = new List<int> { -1, -1, -1 };
		PlayerMallGoods singleGoodsInfoByParams = GetSingleGoodsInfoByParams(shopId, goodsId);
		if (singleGoodsInfoByParams == null)
		{
			return result;
		}
		string goodsCommonCondition = GetGoodsCommonCondition(goodsId);
		uint[] unlockCondIds = singleGoodsInfoByParams.unlockCondIds;
		if (unlockCondIds != null && unlockCondIds.Length > 0)
		{
			for (int i = 0; i < singleGoodsInfoByParams.unlockCondIds.Length; i++)
			{
				int conditionIndexId = GetConditionIndexId(goodsCommonCondition, (int)singleGoodsInfoByParams.unlockCondIds[i]);
				uint num = singleGoodsInfoByParams.unlockProgresses[i];
				List<int> goodsUnlockParam = GetGoodsUnlockParam(goodsId);
				if (num != (uint)goodsUnlockParam.get_Item(conditionIndexId))
				{
					return new List<int>
					{
						(int)singleGoodsInfoByParams.unlockCondIds[i],
						(int)num,
						goodsUnlockParam.get_Item(conditionIndexId)
					};
				}
			}
		}
		return result;
	}

	public List<int> GetGoodsUnLockStaticConditionId(int shopId, int goodsId)
	{
		List<int> result = new List<int> { -1, -1 };
		PlayerMallGoods singleGoodsInfoByParams = GetSingleGoodsInfoByParams(shopId, goodsId);
		if (singleGoodsInfoByParams == null)
		{
			return result;
		}
		string goodsCommonCondition = GetGoodsCommonCondition(goodsId);
		if (goodsCommonCondition == null || string.IsNullOrEmpty(goodsCommonCondition))
		{
			return result;
		}
		List<List<int>> missingSegments = GetMissingSegments(goodsCommonCondition, singleGoodsInfoByParams.unlockCondIds);
		if (missingSegments.Count != 0)
		{
			foreach (List<int> item in missingSegments)
			{
				if (!AzurWorld.ConditionMgr.CheckCond(item))
				{
					return item;
				}
			}
		}
		return result;
	}

	public bool GetGoodsUnLockStaticCondition(int shopId, int goodsId)
	{
		return GetGoodsUnLockStaticConditionId(shopId, goodsId).get_Item(0) == -1;
	}

	public string GetGoodsCommonCondition(int goodsId)
	{
		if (IsGoodsThePurchaseGoods(goodsId))
		{
			return TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(goodsId).commonCondition;
		}
		return TDBaseTable<TDMallGoodsTable, TDMallGoods, int>.GetData(goodsId).commonCondition;
	}

	public List<int> GetGoodsUnlockParam(int goodsId)
	{
		bool flag = IsGoodsThePurchaseGoods(goodsId);
		List<int> list = new List<int>();
		if (flag)
		{
			return TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(goodsId).unlockParam;
		}
		return TDBaseTable<TDMallGoodsTable, TDMallGoods, int>.GetData(goodsId).unlockParam;
	}

	public int GetConditionIndexId(string input, int num)
	{
		int num2 = -1;
		string[] array = input.Split('|', StringSplitOptions.RemoveEmptyEntries);
		foreach (string obj in array)
		{
			num2++;
			string[] array2 = obj.Split('#', StringSplitOptions.RemoveEmptyEntries);
			if (array2.Length != 0 && int.TryParse(array2[0], out var result) && result == num)
			{
				return num2;
			}
		}
		return num2;
	}

	public static List<List<int>> GetMissingSegments(string input, IEnumerable<uint> existingIds)
	{
		List<List<int>> list = new List<List<int>>();
		if (string.IsNullOrWhiteSpace(input))
		{
			return list;
		}
		HashSet<uint> hashSet = new HashSet<uint>(existingIds ?? Enumerable.Empty<uint>());
		string[] array = input.Split('|', StringSplitOptions.RemoveEmptyEntries);
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('#', StringSplitOptions.RemoveEmptyEntries);
			if (array2.Length == 0 || !uint.TryParse(array2[0], out var result) || hashSet.Contains(result))
			{
				continue;
			}
			List<int> list2 = new List<int>();
			bool flag = true;
			string[] array3 = array2;
			for (int j = 0; j < array3.Length; j++)
			{
				if (!int.TryParse(array3[j], out var result2))
				{
					flag = false;
					break;
				}
				list2.Add(result2);
			}
			if (flag)
			{
				list.Add(list2);
			}
		}
		return list;
	}

	public TDGoods GetNormalGoods(int goodsId)
	{
		return TDBaseTable<TDGoodsTable, TDGoods, int>.GetData(goodsId);
	}

	public bool CheckShopItemBuyStatusAndTip(int shopId, int goodsId)
	{
		switch (GetShopItemStatus(shopId, goodsId))
		{
		case 1:
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.Get("notice_hero_favor_plot_locked"));
			return false;
		case 2:
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.Get("msg_pageshop_goodssoldout"));
			return false;
		default:
			return true;
		}
	}

	public int GetShopItemStatus(int shopId, int goodsId)
	{
		if (!IsShopUnLock(shopId))
		{
			return 1;
		}
		if (!GetShopItemHaveAnyStockNum(shopId, goodsId))
		{
			return 2;
		}
		if (!IsShopItemStillOnline(shopId, goodsId))
		{
			return 1;
		}
		if (!OnCheckLockStatus(shopId, goodsId, lockActive: false))
		{
			return 1;
		}
		return 0;
	}

	private bool OnCheckLockStatus(int shopId, int goodsId, bool lockActive)
	{
		TDShop data = TDBaseTable<TDShopTable, TDShop, int>.GetData(shopId);
		TDGoods data2 = TDBaseTable<TDGoodsTable, TDGoods, int>.GetData(goodsId);
		bool flag = !lockActive;
		int maxUnlockTime = GetMaxUnlockTime(data2.timelimit, data.timelimit);
		bool flag2 = WorldAdapter.CheckConditionIsComplete(data.unlockCondition, isGroup: true);
		ulong startTime2;
		if (!string.IsNullOrEmpty(data2.commonCondition))
		{
			flag = WorldAdapter.CheckConditionIsComplete(data2.commonCondition, isGroup: true);
			if (flag && AzurWorld.CommonTimeManager.TryGetStartTime(maxUnlockTime, out var startTime) && (double)startTime > TimeUtility.NowServer)
			{
				flag = false;
			}
		}
		else if (!flag2)
		{
			flag = false;
		}
		else if (AzurWorld.CommonTimeManager.TryGetStartTime(maxUnlockTime, out startTime2) && (double)startTime2 > TimeUtility.NowServer)
		{
			flag = false;
		}
		if (flag && !flag2)
		{
			flag = false;
		}
		return flag;
	}

	private int GetMaxUnlockTime(int limitTime1, int limitTime2)
	{
		AzurWorld.CommonTimeManager.TryGetStartTime(limitTime1, out var startTime);
		AzurWorld.CommonTimeManager.TryGetStartTime(limitTime2, out var startTime2);
		if (startTime <= startTime2)
		{
			return limitTime2;
		}
		return limitTime1;
	}

	public bool IsShopUnLock(int shopId)
	{
		TDShop data = TDBaseTable<TDShopTable, TDShop, int>.GetData(shopId);
		if (!string.IsNullOrEmpty(data.unlockCondition))
		{
			return WorldAdapter.CheckConditionIsComplete(data.unlockCondition, isGroup: true);
		}
		return true;
	}

	public bool GetShopItemHaveAnyStockNum(int shopId, int goodsId)
	{
		if (GetShopItemFullStock(goodsId) <= 0)
		{
			return true;
		}
		return GetShopItemStockNum(shopId, goodsId) > 0;
	}

	public int GetShopItemFullStock(int goodsId)
	{
		int num = 0;
		num = GetNormalGoods(goodsId).goodsNum;
		if (num <= 0)
		{
			return -1;
		}
		return num;
	}

	public int GetShopItemStockNum(int shopId, int goodsId)
	{
		ShopItem singleShopItem = GetSingleShopItem(shopId, goodsId);
		if (singleShopItem == null)
		{
			return 0;
		}
		TDGoods normalGoods = GetNormalGoods(goodsId);
		string item = normalGoods.item;
		int goodsNum = normalGoods.goodsNum;
		(bool, int) tuple = IsHaveNotGainSpecialItem(item);
		if (!tuple.Item1)
		{
			if (goodsNum <= 0)
			{
				return 999;
			}
			return Math.Max(0, (int)(goodsNum - singleShopItem.buyTimes));
		}
		if (tuple.Item2 != 0)
		{
			return goodsNum;
		}
		return 0;
	}

	public bool IsShopItemStillOnline(int shopId, int goodsId)
	{
		if (shopId == 0)
		{
			shopId = TDShopTable.GetShopIdByGoodsId(goodsId);
		}
		ShopItem singleShopItem = GetSingleShopItem(shopId, goodsId);
		if (singleShopItem == null)
		{
			return false;
		}
		double nowServer = TimeUtility.NowServer;
		if (singleShopItem.beginTime != 0 && nowServer < (double)singleShopItem.beginTime)
		{
			return false;
		}
		if (singleShopItem.endTime != 0 && nowServer > (double)singleShopItem.endTime)
		{
			return false;
		}
		return true;
	}

	public ShopItem GetSingleShopItem(int shopId, int goodId)
	{
		ShopInfo valueOrDefault = m_shopInfoDic.GetValueOrDefault(shopId);
		if (valueOrDefault != null)
		{
			foreach (ShopItem shopItem in valueOrDefault.shopItems)
			{
				if (shopItem.goodsId == goodId)
				{
					return shopItem;
				}
			}
		}
		return null;
	}

	public ShopItem GetSingleShopItemBySlotId(int shopId, uint slotId)
	{
		ShopInfo valueOrDefault = m_shopInfoDic.GetValueOrDefault(shopId);
		if (valueOrDefault != null)
		{
			foreach (ShopItem shopItem in valueOrDefault.shopItems)
			{
				if (shopItem.slotId == slotId)
				{
					return shopItem;
				}
			}
		}
		return null;
	}

	public ulong GetShopItemEndTime(int shopId, int goodsId)
	{
		return GetSingleShopItem(shopId, goodsId)?.endTime ?? 0;
	}

	public ulong GetShopItemDeadTime(int shopId, int goodsId)
	{
		return GetSingleShopItem(shopId, goodsId)?.deadTime ?? 0;
	}

	public uint GetShopItemSlotId(int shopId, int goodsId)
	{
		return GetSingleShopItem(shopId, goodsId)?.slotId ?? 0;
	}

	public uint GetShopEndTime(int shopId)
	{
		return m_shopInfoDic.GetValueOrDefault(shopId)?.endTime ?? 0;
	}

	public int GetReqShopId()
	{
		return m_reqBuyShopId;
	}

	public int GetReqBuyGoodsId()
	{
		return m_reqBuyGoodsId;
	}

	public List<int> GetCanEnterShopIdsByGroupId(int shopGroupId)
	{
		List<int> list = new List<int>();
		foreach (int item in TDShopGroupTable.GetShopIdsByGroupId(shopGroupId))
		{
			if (IsNonMallShopCanEnter(item))
			{
				list.Add(item);
			}
		}
		return list;
	}

	public bool IsShopGroupCanEnter(int shopGroupId)
	{
		foreach (int item in TDShopGroupTable.GetShopIdsByGroupId(shopGroupId))
		{
			if (IsNonMallShopCanEnter(item))
			{
				return true;
			}
		}
		return false;
	}

	public string GetNoneMallLinePriceByGoodsId(int goodsId, int num = 1)
	{
		TDGoods data = TDBaseTable<TDGoodsTable, TDGoods, int>.GetData(goodsId);
		int specialPrice = data.specialPrice;
		int num2 = ((data.costId != null && data.costId.Count > 0) ? data.costId.get_Item(0).get_Item(2) : 0);
		if (specialPrice > 0 && num2 > 0)
		{
			return DataNumUtil.GetNumString((long)(Math.Ceiling((decimal)num2 * 10000m / (decimal)(10000 - specialPrice)) * (decimal)num));
		}
		return string.Empty;
	}

	public string CheckFirstMonthSpLimit(int shopId, int goodsId, bool useSecondText = false)
	{
		TDGoods data = TDBaseTable<TDGoodsTable, TDGoods, int>.GetData(goodsId);
		if (data == null)
		{
			return string.Empty;
		}
		if (data.refreshType == 3 && data.monthlyRefreshFirstSkip > 0 && IsInFirstMonthShowLimitTime(shopId, goodsId))
		{
			if (!useSecondText)
			{
				return TDWordsTable.GetValue("ui_shop_monthly_refresh_first_skip");
			}
			return TDWordsTable.GetValue("ui_shop_monthly_refresh_first_skip2");
		}
		return string.Empty;
	}

	public bool IsInFirstMonthShowLimitTime(int shopId, int goodsId)
	{
		ulong shopItemDeadTime = GetShopItemDeadTime(shopId, goodsId);
		if (shopItemDeadTime == 0)
		{
			return false;
		}
		TDGame data = TDGameTable.GetData("MONTHLY_REFRESH_FIRST_SKIP_TIME_STAMP");
		if (data == null)
		{
			return false;
		}
		DateTime dateTime = UTime.GetDateTime(data.intVal);
		return UTime.GetDateTime((int)shopItemDeadTime).AddMonths(-1) <= dateTime;
	}

	public void SaveWebPopUpRewardsList(Rewards reward)
	{
		_mSaveWebPopUpRewardsList.Add(reward);
	}

	public void SavePurchaseSDKId(uint sdkId)
	{
		_mSavePurchaseSDKIdList.Add(sdkId);
	}

	public void PopUpWebRewardsist()
	{
		CommonShowRewards(_mSaveWebPopUpRewardsList, () =>
		{
			CheckShowBattlePassBuyTips(_mSavePurchaseSDKIdList);
			_mSavePurchaseSDKIdList.Clear();
			_mSaveWebPopUpRewardsList.Clear();
		});
	}

	public void HandleGetPayGoodsList(SCPlayerMallGetPayGoodsList rsp)
	{
		if (rsp.payGoodsId != 0)
		{
			List<PlayerMallGoods> list = m_purchaseGoodsList.get_Item((int)rsp.payShopId);
			int num = list.FindIndex((PlayerMallGoods x) => x.goodsId == rsp.payGoodsId);
			if (num >= 0 && rsp.payGoodsLists != null && rsp.payGoodsLists.Count > 0)
			{
				list.set_Item(num, rsp.payGoodsLists.get_Item(0));
			}
			List<int> goodsIdList = new List<int> { (int)rsp.payGoodsId };
			GetSDKProductInfo(goodsIdList, (List<MJSDKProductInfo> sdkData) =>
			{
			});
			SetLatestRefreshAlarm(rsp.payGoodsLists, (int)rsp.payShopId);
			EventAdapter<EShopEvent>.instance.DispatchEvent(EShopEvent.GetSingleGoodsInfo, VarList.Get().AddInt((int)rsp.payGoodsId));
		}
		else
		{
			m_purchaseGoodsList.set_Item((int)rsp.payShopId, rsp.payGoodsLists);
			List<int> shopPurchaseGoodsList = GetShopPurchaseGoodsList((int)rsp.payShopId);
			GetSDKProductInfo(shopPurchaseGoodsList, (List<MJSDKProductInfo> sdkData) =>
			{
			});
			SetLatestRefreshAlarm(rsp.payGoodsLists, (int)rsp.payShopId);
			EventAdapter<EShopEvent>.instance.DispatchEvent(EShopEvent.ScGetGoodsList, VarList.Get().AddInt((int)rsp.payShopId));
		}
		MarkTabReddotStatus((int)rsp.payShopId);
	}

	public decimal GetGoodsRealPrice(int goodsId)
	{
		if (IsGoodsThePurchaseGoods(goodsId))
		{
			MJSDKProductInfo goodsSDKProductInfo = GetGoodsSDKProductInfo(goodsId);
			if (goodsSDKProductInfo == null)
			{
				return 0m;
			}
			return Math.Round((decimal)goodsSDKProductInfo.price / 100m, 2, MidpointRounding.AwayFromZero);
		}
		TDMallGoods goods = GetGoods(goodsId);
		return (goods.costId != null && goods.costId.Count > 0) ? goods.costId.get_Item(0).get_Item(2) : 0;
	}

	public string GetGoodsDisplayPrice(int goodsId)
	{
		if (IsGoodsThePurchaseGoods(goodsId))
		{
			MJSDKProductInfo goodsSDKProductInfo = GetGoodsSDKProductInfo(goodsId);
			if (goodsSDKProductInfo == null || string.IsNullOrEmpty(goodsSDKProductInfo.priceDisplay))
			{
				if (Application.isEditor)
				{
					TDPurchaseSdk data = TDBaseTable<TDPurchaseSdkTable, TDPurchaseSdk, int>.GetData(TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(goodsId).purchaseSdkID);
					string result = $"￥{data.GetRepeatPurchaseTiedDiamondNum() / 10}";
					if (!(data != null))
					{
						return TDWordsTable.GetValue("ui_mallshop_not_sdk_btntext");
					}
					return result;
				}
				return TDWordsTable.GetValue("ui_mallshop_not_sdk_btntext");
			}
			return goodsSDKProductInfo.priceDisplay;
		}
		TDMallGoods goods = GetGoods(goodsId);
		if (goods.costId == null || goods.costId.Count <= 0)
		{
			return "0";
		}
		return goods.costId.get_Item(0).get_Item(2).ToString();
	}

	public string GetLinePriceByGoodsId(int goodsId)
	{
		if (IsGoodsThePurchaseGoods(goodsId))
		{
			TDMallPayGoods mallPayGoodsConfig = GetMallPayGoodsConfig(goodsId);
			decimal goodsRealPrice = GetGoodsRealPrice(goodsId);
			string goodsDisplayPrice = GetGoodsDisplayPrice(goodsId);
			if (goodsRealPrice == 0m)
			{
				if (Application.isEditor)
				{
					decimal price = (decimal)TDBaseTable<TDPurchaseSdkTable, TDPurchaseSdk, int>.GetData(TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(goodsId).purchaseSdkID).GetRepeatPurchaseTiedDiamondNum() / (decimal)(10000 - mallPayGoodsConfig.specialPrice) * 10000m / 10m;
					return GetShowPriceFunc(price, goodsDisplayPrice);
				}
				return "";
			}
			decimal price2 = goodsRealPrice / (decimal)(10000 - mallPayGoodsConfig.specialPrice) * 10000m;
			return GetShowPriceFunc(price2, goodsDisplayPrice);
		}
		TDMallGoods goods = GetGoods(goodsId);
		return (GetGoodsRealPrice(goodsId) / (decimal)(10000 - goods.specialPrice) * 10000m).ToString("0");
	}

	public string GetShowPriceFunc(decimal price, string displayPrice)
	{
		string[] array = displayPrice.Split('.');
		int num = ((array.Length > 1 && array[1].Any((char c) => c != '0')) ? array[1].Length : 0);
		if (num <= 0)
		{
			return Math.Ceiling(price).ToString("N0", CultureInfo.InvariantCulture);
		}
		return price.ToString($"N{num}", CultureInfo.InvariantCulture);
	}

	public string GetGoodsCurrencyDisplayPrice(int goodsId)
	{
		MJSDKProductInfo goodsSDKProductInfo = GetGoodsSDKProductInfo(goodsId);
		if (goodsSDKProductInfo == null || string.IsNullOrEmpty(goodsSDKProductInfo.currencyCode))
		{
			return "";
		}
		return goodsSDKProductInfo.currencyCode;
	}

	public string GetOriginalGoodsDisplayPrice(int goodsId)
	{
		if (IsGoodsThePurchaseGoods(goodsId))
		{
			TDMallPayGoods mallPayGoodsConfig = GetMallPayGoodsConfig(goodsId);
			if (mallPayGoodsConfig.originalPriceGoodsId > 0)
			{
				return GetGoodsDisplayPrice(mallPayGoodsConfig.originalPriceGoodsId);
			}
		}
		return string.Empty;
	}

	public List<int> GetShopPurchaseGoodsList(int shopId)
	{
		List<int> list = new List<int>();
		if (!m_purchaseGoodsList.TryGetValue(shopId, out var value) || value == null)
		{
			return list;
		}
		foreach (PlayerMallGoods item in value)
		{
			if (IsGoodsStillOnline((int)item.goodsId))
			{
				list.Add((int)item.goodsId);
			}
		}
		return list;
	}

	public void HandleCreateMallGoodsOrder(SCPlayerMallCreatePayOrderNtf rsp)
	{
		if (rsp == null)
		{
			return;
		}
		SCPlayerMallCreatePayOrderNtf orderData = rsp;
		ERechargeStartStaticPoint((int)orderData.payGoodsId, orderData.orderId.ToString());
		MJSDKProductInfo goodsSDKProductInfo = GetGoodsSDKProductInfo((int)orderData.payGoodsId);
		if (goodsSDKProductInfo == null)
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.GetValue("ui_goods_01"));
			return;
		}
		TDMallPayGoods data = TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData((int)orderData.payGoodsId);
		MJSDKManager.Purchase(new PurchaseInfo
		{
			orderNumber = orderData.orderId.ToString(),
			orderSign = orderData.orderSign,
			productId = goodsSDKProductInfo.productId,
			itemId = goodsSDKProductInfo.itemId,
			productName = data.goodsName.value,
			amount = goodsSDKProductInfo.price * orderData.buyCount,
			quantity = (int)orderData.buyCount,
			productType = "consumes",
			currencyCode = goodsSDKProductInfo.currencyCode,
			callBackInfo = "",
			notifyUrl = orderData.callbackUrl,
			extInfo = orderData.extInfo
		}, (MJSDKData sdkData) =>
		{
			ERechargeReceiveStaticPoint(orderData.orderId.ToString());
		});
	}

	public void HandleCreateNonMallGoodsOrder(SCNonMallCreatePayOrderNtf rsp)
	{
		if (rsp == null)
		{
			return;
		}
		SCNonMallCreatePayOrderNtf orderData = rsp;
		ERechargeStartStaticPoint((int)orderData.purchaseSdkId, orderData.orderId.ToString());
		MJSDKProductInfo nonMallGoodsSDKProductInfo = GetNonMallGoodsSDKProductInfo((int)orderData.purchaseSdkId);
		if (nonMallGoodsSDKProductInfo == null)
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.GetValue("ui_goods_01"));
			return;
		}
		MJSDKManager.Purchase(new PurchaseInfo
		{
			orderNumber = orderData.orderId.ToString(),
			orderSign = orderData.orderSign,
			productId = nonMallGoodsSDKProductInfo.productId,
			itemId = nonMallGoodsSDKProductInfo.itemId,
			productName = m_noneShopProductName,
			amount = nonMallGoodsSDKProductInfo.price * orderData.buyCount,
			quantity = (int)orderData.buyCount,
			productType = "consumes",
			currencyCode = nonMallGoodsSDKProductInfo.currencyCode,
			callBackInfo = "",
			notifyUrl = orderData.callbackUrl,
			extInfo = orderData.extInfo
		}, (MJSDKData sdkData) =>
		{
			ERechargeReceiveStaticPoint(orderData.orderId.ToString());
		});
	}

	public void HandleSuccessCurrencyBuy(SCPlayerMallPaySuccessNtf rsp)
	{
		ReportClientADEvent((int)rsp.payGoodsId);
		GetSingleShopGoodsList((int)rsp.payShopId);
		EventAdapter<EShopEvent>.instance.DispatchEvent(EShopEvent.BuyGoodsMove);
		if (rsp.sendType == 1)
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.GetValue("pay_deliver_by_mail_message"));
		}
		if (m_isMallFirstReq)
		{
			ReqPopupRewards();
		}
		RefreshPurchaseGoodsAfterBought(rsp, () =>
		{
			EventAdapter<EShopEvent>.instance.DispatchEvent(EShopEvent.BuyPurchaseGoods, VarList.Get().AddInt((int)rsp.payShopId).AddInt((int)rsp.payGoodsId));
		});
		m_shopPurchaseCallback?.Invoke();
		m_shopPurchaseCallback = null;
		ERechargeDeliverStaticPoint(rsp.orderId.ToString());
		TrySetGainDisapperTypeReddotDisapper((int)rsp.payGoodsId);
	}

	private void ReportClientADEvent(int goodsId)
	{
		if (goodsId == 20201)
		{
			GameUtil.LogClientADEvent("purchase_first");
		}
	}

	public void HandleSuccessNoneMallCurrencyBuy(SCPlayerNoMallPaySuccessNtf rsp)
	{
		EventAdapter<EShopEvent>.instance.DispatchEvent(EShopEvent.BuyGoodsMove);
		if (rsp.sendType == 1)
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.GetValue("pay_deliver_by_mail_message"));
		}
		if (m_isMallFirstReq)
		{
			ReqPopupRewards();
		}
		m_noneShopPurchaseCallback?.Invoke();
		m_noneShopPurchaseCallback = null;
		m_noneShopProductName = "";
		ERechargeDeliverStaticPoint(rsp.orderId.ToString());
	}

	public void HandleGetRechargeDiamondInfo(SCPlayerMallGetRechargeDiamond rsp)
	{
		m_rechargeDiamondItemList.Clear();
		if (rsp.purchaseSdkIdLists != null && rsp.firstRechargeTimeLists != null)
		{
			for (int i = 0; i < rsp.purchaseSdkIdLists.Length; i++)
			{
				m_rechargeDiamondItemList.Add((int)rsp.purchaseSdkIdLists[i], rsp.firstRechargeTimeLists[i]);
			}
			List<int> list = new List<int>();
			uint[] purchaseSdkIdLists = rsp.purchaseSdkIdLists;
			foreach (uint item in purchaseSdkIdLists)
			{
				list.Add((int)item);
			}
			GetNoneMallSDKProductInfo(list, (List<MJSDKProductInfo> sdkData) =>
			{
			});
		}
		EventAdapter<EShopEvent>.instance.DispatchEvent(EShopEvent.GetRechargeDiamondInfo);
	}

	public void HandleSuccessRechargeDiamondCurrencyBuy(SCPlayerMallGetRechargeDiamond rsp)
	{
		EventAdapter<EShopEvent>.instance.DispatchEvent(EShopEvent.BuyRechargeDiamondGoodsSuccess, VarList.Get().AddInt((int)rsp.purchaseSdkId));
		if (!m_rechargeDiamondItemList.ContainsKey((int)rsp.purchaseSdkId))
		{
			m_rechargeDiamondItemList.Add((int)rsp.purchaseSdkId, rsp.firstRechargeTime);
			return;
		}
		m_rechargeDiamondItemList.Remove((int)rsp.purchaseSdkId);
		m_rechargeDiamondItemList.Add((int)rsp.purchaseSdkId, rsp.firstRechargeTime);
	}

	public void RefreshPurchaseGoodsAfterBought(SCPlayerMallPaySuccessNtf rsp, Action callback)
	{
		if (m_purchaseGoodsList.TryGetValue((int)rsp.payShopId, out var value))
		{
			foreach (PlayerMallGoods item in value)
			{
				if (item.goodsId == rsp.payGoodsId)
				{
					item.currPurchaseNum++;
				}
			}
		}
		callback?.Invoke();
	}

	public void RefreshPurchaseGoodsAfterDiamondBought(SCPlayerMallBuyPayGoods rsp, Action callback)
	{
		if (m_purchaseGoodsList.TryGetValue((int)rsp.payShopId, out var value))
		{
			foreach (PlayerMallGoods item in value)
			{
				if (item.goodsId == rsp.payGoods.goodsId)
				{
					item.currPurchaseNum++;
				}
			}
		}
		callback?.Invoke();
	}

	public bool IsGoodsThePurchaseGoods(int goodsId)
	{
		TDMallPayGoods data = TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(goodsId, showErrorTips: false);
		if (data != null)
		{
			return data.rowOffset != 0;
		}
		return false;
	}

	public bool GetIsRechargeDiamondItemFirstCharge(int purchaseSdkID)
	{
		if (m_rechargeDiamondItemList == null)
		{
			return true;
		}
		foreach (KeyValuePair<int, ulong> rechargeDiamondItem in m_rechargeDiamondItemList)
		{
			if (rechargeDiamondItem.Key == purchaseSdkID)
			{
				return rechargeDiamondItem.Value == 0;
			}
		}
		return true;
	}

	public bool CheckGoodsBuyStatusAndTip(int shopId, int goodsId)
	{
		switch (GetGoodsStatus(shopId, goodsId))
		{
		case 1:
			AzurWorld.FlymsgManager.ShowNormalMsgByKey("notice_hero_favor_plot_locked");
			return false;
		case 2:
			AzurWorld.FlymsgManager.ShowNormalMsgByKey("msg_pageshop_goodssoldout");
			return false;
		default:
			return true;
		}
	}

	public bool CheckGoodsBuyCurrencyStatusAndTip(int consumeNum, int currencyType, int currencyId)
	{
		int num = LuaShitManager.L_ItemTplManager.DoFunc<int, int, int>("getItemNum", currencyType, currencyId);
		if (consumeNum > num)
		{
			LuaTable luaTable = LuaShitManager.L_ItemTplManager.DoFunc<int, int, LuaTable>("getItemConfig", currencyType, currencyId);
			string arg = ((luaTable != null && luaTable.ContainsKey("name")) ? luaTable.Get<string>("name") : "");
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.Get("notice_pageSpecialShopBuyTip_03", arg));
			return false;
		}
		return true;
	}

	public bool CheckShowRecommendPage(int recommendId)
	{
		TDMallShopRecommend data = TDBaseTable<TDMallShopRecommendTable, TDMallShopRecommend, int>.GetData(recommendId, showErrorTips: false);
		if (data == null)
		{
			return false;
		}
		if (!TDMallShopRecommendTable.CheckStartEndTime(data))
		{
			return false;
		}
		DataConst.ShopRecommendType type = (DataConst.ShopRecommendType)data.type;
		if (Type2Func_CheckShow.TryGetValue(type, out var value))
		{
			return (bool)GetType().GetMethod(value).Invoke(this, new object[1] { recommendId });
		}
		return true;
	}

	public bool CheckShowRecommendMonthlyCard(int recommendId)
	{
		return true;
	}

	public bool CheckShowRecommendBattlePass(int recommendId)
	{
		return BattlePassStore.CheckShowBattlePass();
	}

	public bool CheckShowRecommendGiftPack(int recommendId)
	{
		TDMallShopRecommend data = TDBaseTable<TDMallShopRecommendTable, TDMallShopRecommend, int>.GetData(recommendId, showErrorTips: false);
		if (data == null)
		{
			return false;
		}
		List<List<int>> goodsParam = data.goodsParam;
		if (goodsParam != null && goodsParam.Count > 0)
		{
			foreach (List<int> item in goodsParam)
			{
				if (item.Count >= 3 && IsGoodsStillOnline(item.get_Item(1)) && GetGoodsStatus(item.get_Item(2), item.get_Item(1)) != 2)
				{
					return true;
				}
			}
		}
		return !CheckShopDisappearType(data);
	}

	private bool CheckShopDisappearType(TDMallShopRecommend tdShopRecommend)
	{
		if (tdShopRecommend.disappearType == 2)
		{
			return CheckSoldOutRecommendGoodsParam(tdShopRecommend.id);
		}
		if (tdShopRecommend.disappearType == 1 && tdShopRecommend.timelimit > 0 && AzurWorld.CommonTimeManager.TryGetEndTime(tdShopRecommend.timelimit, out var endTime) && TimeUtility.NowServer > (double)endTime)
		{
			return true;
		}
		return false;
	}

	public bool CheckShowRecommendFurniture(int recommendId)
	{
		return true;
	}

	public bool CheckShowRecommendHomeSuit(int recommendId)
	{
		return true;
	}

	public bool CheckShowRecommendPetDress(int recommendId)
	{
		return true;
	}

	public bool CheckShowRecommendPetDressSpecial(int recommendId)
	{
		return true;
	}

	public bool CheckShowRecommendVehicleSpecial(int recommendId)
	{
		return true;
	}

	public bool CheckShowRecommendHeroFashion(int recommendId)
	{
		return true;
	}

	public bool CheckShowRecommendPlayerFashion(int recommendId)
	{
		return true;
	}

	public bool CheckSoldOutRecommendPage(int recommendId)
	{
		TDMallShopRecommend data = TDBaseTable<TDMallShopRecommendTable, TDMallShopRecommend, int>.GetData(recommendId, showErrorTips: false);
		if (data == null)
		{
			return true;
		}
		DataConst.ShopRecommendType type = (DataConst.ShopRecommendType)data.type;
		if (Type2Func_SoldOut.TryGetValue(type, out var value))
		{
			return (bool)GetType().GetMethod(value).Invoke(this, new object[1] { recommendId });
		}
		return CheckSoldOutRecommendGoodsParam(recommendId);
	}

	private bool CheckSoldOutRecommendGoodsParam(int recommendId)
	{
		TDMallShopRecommend data = TDBaseTable<TDMallShopRecommendTable, TDMallShopRecommend, int>.GetData(recommendId, showErrorTips: false);
		if (data == null)
		{
			return true;
		}
		return CheckSoldOutRecommendGoodsParam(data.goodsParam);
	}

	private bool CheckSoldOutRecommendGoodsParam(List<List<int>> goodsParam)
	{
		if (goodsParam == null || goodsParam.Count == 0)
		{
			return true;
		}
		foreach (List<int> item in goodsParam)
		{
			if (item.Count > 2 && GetSingleGoodsInfoByParams(item.get_Item(2), item.get_Item(1)) != null && GetGoodsStatus(item.get_Item(2), item.get_Item(1)) != 2)
			{
				return false;
			}
		}
		return true;
	}

	public bool CheckSoldOutRecommendMonthlyCard(int recommendId)
	{
		return false;
	}

	public bool CheckSoldOutRecommendBattlePass(int recommendId)
	{
		return StoreManager.GetStore<BattlePassStore>().HasBuyPremiumPro();
	}

	public bool CheckSoldOutRecommendGiftPack(int recommendId)
	{
		return CheckSoldOutRecommendGoodsParam(recommendId);
	}

	public bool CheckSoldOutRecommendFurniture(int recommendId)
	{
		return CheckSoldOutRecommendGoodsParam(recommendId);
	}

	public bool CheckSoldOutRecommendHomeSuit(int recommendId)
	{
		return CheckSoldOutRecommendGoodsParam(recommendId);
	}

	public bool CheckSoldOutRecommendPetDress(int recommendId)
	{
		return CheckSoldOutRecommendGoodsParam(recommendId);
	}

	public bool CheckSoldOutRecommendPetDressSpecial(int recommendId)
	{
		return CheckSoldOutRecommendGoodsParam(recommendId);
	}

	public bool CheckSoldOutRecommendVehicleSpecial(int recommendId)
	{
		return CheckSoldOutRecommendGoodsParam(recommendId);
	}

	public bool CheckSoldOutRecommendHeroFashion(int recommendId)
	{
		return CheckSoldOutRecommendGoodsParam(recommendId);
	}

	public bool CheckSoldOutRecommendPlayerFashion(int recommendId)
	{
		return CheckSoldOutRecommendGoodsParam(recommendId);
	}

	public List<int> GetShowShopRecommendIds(bool isSort = false)
	{
		List<int> list = new List<int>();
		List<int> allShopRecommendIds = TDMallShopRecommendTable.GetAllShopRecommendIds();
		for (int i = 0; i < allShopRecommendIds.Count; i++)
		{
			if (CheckShowRecommendPage(allShopRecommendIds.get_Item(i)))
			{
				list.Add(allShopRecommendIds.get_Item(i));
			}
		}
		if (isSort && list.Count > 1)
		{
			Dictionary<int, bool> _sortSoldOut = new Dictionary<int, bool>(list.Count);
			foreach (int item in list)
			{
				bool value = CheckSoldOutRecommendPage(item);
				_sortSoldOut.Add(item, value);
			}
			list.Sort((int a, int b) =>
			{
				bool flag = _sortSoldOut.ContainsKey(a) && _sortSoldOut.get_Item(a);
				bool value2 = _sortSoldOut.ContainsKey(b) && _sortSoldOut.get_Item(b);
				int num = flag.CompareTo(value2);
				if (num != 0)
				{
					return num;
				}
				TDMallShopRecommend data = TDBaseTable<TDMallShopRecommendTable, TDMallShopRecommend, int>.GetData(a);
				TDMallShopRecommend data2 = TDBaseTable<TDMallShopRecommendTable, TDMallShopRecommend, int>.GetData(b);
				int num2 = data.order.CompareTo(data2.order);
				return (num2 != 0) ? num2 : a.CompareTo(b);
			});
		}
		return list;
	}

	public bool IsShopRecommendStillOnline(int recommendId)
	{
		TDMallShopRecommend data = TDBaseTable<TDMallShopRecommendTable, TDMallShopRecommend, int>.GetData(recommendId, showErrorTips: false);
		if (data == null)
		{
			return false;
		}
		if (data.timelimit > 0)
		{
			double nowServer = TimeUtility.NowServer;
			return AzurWorld.CommonTimeManager.IsTimeLimitOnline(data.timelimit, nowServer);
		}
		return true;
	}

	public ulong GetShopRecommendEndTime(int recommendId)
	{
		TDMallShopRecommend data = TDBaseTable<TDMallShopRecommendTable, TDMallShopRecommend, int>.GetData(recommendId, showErrorTips: false);
		if (data == null)
		{
			return 0uL;
		}
		if (data.timelimit > 0 && AzurWorld.CommonTimeManager.TryGetEndTime(data.timelimit, out var endTime))
		{
			int showEndTimeMaxNum = GetShowEndTimeMaxNum();
			if ((double)endTime - TimeUtility.NowServer >= (double)(ulong)showEndTimeMaxNum)
			{
				return 0uL;
			}
			return endTime;
		}
		return 0uL;
	}

	public bool CheckRecommendReddotStatus()
	{
		List<int> showShopRecommendIds = GetShowShopRecommendIds();
		for (int i = 0; i < showShopRecommendIds.Count; i++)
		{
			if (CheckRecommendTabRedDotNew(showShopRecommendIds.get_Item(i)))
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckRecommendTabRedDotNew(int recommendId)
	{
		return !PlayerPrefsUtility.HasKey(GetRecommendTabNewReddotKey(recommendId));
	}

	public string GetRecommendTabNewReddotKey(int recommendId)
	{
		uint myPlayerId = AzurWorld.playerMgr.myPlayerId;
		return string.Format("{0}_{1}_{2}", "ShopRecommendNew", recommendId, myPlayerId);
	}

	public void ClearRecommendTabRedNew(int recommendId)
	{
		string recommendTabNewReddotKey = GetRecommendTabNewReddotKey(recommendId);
		string mainTabReddotKey = GetMainTabReddotKey(RecommendGroupId);
		PlayerPrefsUtility.SetString(recommendTabNewReddotKey, "1");
		AzurWorld.RedDotMgr.RefreshRedDot(recommendTabNewReddotKey);
		AzurWorld.RedDotMgr.RefreshRedDot(mainTabReddotKey);
	}

	public bool IsShopGroupRecommend(int shopGroupId)
	{
		return shopGroupId == RecommendGroupId;
	}

	public void ReqRecommendShopGoodsList(int recommendId)
	{
		TDMallShopRecommend data = TDBaseTable<TDMallShopRecommendTable, TDMallShopRecommend, int>.GetData(recommendId, showErrorTips: false);
		if (data == null)
		{
			return;
		}
		List<List<int>> goodsParam = data.goodsParam;
		if (goodsParam == null || goodsParam.Count <= 0)
		{
			return;
		}
		foreach (List<int> item in goodsParam)
		{
			if (item.Count >= 3)
			{
				GetSingleShopGoodsList(item.get_Item(2));
			}
		}
	}

	public bool IsFirstEnterRecommendGoodsToday(int goodsId)
	{
		if (goodsId <= 0)
		{
			return false;
		}
		string key = $"ShopRecommendPage_FirstEnterToday_{AzurWorld.playerMgr.myPlayerId}_{goodsId}";
		if (!double.TryParse(PlayerPrefsUtility.GetString(key, string.Empty, forceNoEncrypt: true), out var result))
		{
			result = PlayerPrefsUtility.GetFloat(key, 0f, forceNoEncrypt: true);
		}
		double nowServer = TimeUtility.NowServer;
		if (TimeUtility.IsSameDay(result, nowServer))
		{
			return false;
		}
		PlayerPrefsUtility.SetString(key, nowServer.ToString("R"), forceNoEncrypt: true);
		return true;
	}

	public string GetRecommendModuleName(DataConst.ShopRecommendType type)
	{
		if (Type2ModuleName.TryGetValue(type, out var value))
		{
			return value;
		}
		return string.Empty;
	}

	public string GetRecommendModuleName(int recommendId)
	{
		TDMallShopRecommend data = TDBaseTable<TDMallShopRecommendTable, TDMallShopRecommend, int>.GetData(recommendId, showErrorTips: false);
		if (data == null)
		{
			return string.Empty;
		}
		DataConst.ShopRecommendType type = (DataConst.ShopRecommendType)data.type;
		return GetRecommendModuleName(type);
	}

	public bool IsShopRecommendSystemOpen()
	{
		return AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(4406);
	}

	private static int ResolveShopSystemUnlockId(int systemUnLockId)
	{
		if (systemUnLockId <= 0)
		{
			return 6;
		}
		return systemUnLockId;
	}

	public int GetEffectiveSystemUnlockId(int systemUnLockId)
	{
		return ResolveShopSystemUnlockId(systemUnLockId);
	}

	public static bool IsNonMallShopSystemOpen(int systemUnLockId)
	{
		return AzurWorld.IntegrateMgr.SystemUnlockModule.getSystemIsOpen(ResolveShopSystemUnlockId(systemUnLockId));
	}

	public static bool IsNonMallTabCanEnter(int shopGroupId)
	{
		foreach (int item in TDMallShopGroupTable.GetShopIdsByGroupId(shopGroupId))
		{
			if (IsNonMallShopCanEnter(item))
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsNonMallShopCanEnter(int shopId)
	{
		TDShop data = TDBaseTable<TDShopTable, TDShop, int>.GetData(shopId, showErrorTips: false);
		if (data.rowOffset == 0)
		{
			return false;
		}
		if (!string.IsNullOrEmpty(data.unlockCondition) && !WorldAdapter.CheckConditionIsComplete(data.unlockCondition, isGroup: true))
		{
			return false;
		}
		if (data.timelimit > 0)
		{
			double nowServer = TimeUtility.NowServer;
			if (!AzurWorld.CommonTimeManager.IsTimeLimitOnline(data.timelimit, nowServer))
			{
				return false;
			}
		}
		if (!IsNonMallShopSystemOpen(data.systemUnLockId))
		{
			return false;
		}
		return true;
	}

	public List<int> GetNonMallSubTabIds(int shopGroupId)
	{
		List<int> list = new List<int>();
		foreach (int item in TDMallShopGroupTable.GetShopIdsByGroupId(shopGroupId))
		{
			if (IsNonMallShopCanEnter(item))
			{
				list.Add(item);
			}
		}
		return list;
	}

	public List<int> GetSortedShopGoodsIds(int shopId)
	{
		TDShop data = TDBaseTable<TDShopTable, TDShop, int>.GetData(shopId, showErrorTips: false);
		if (data.rowOffset == 0)
		{
			return new List<int>();
		}
		List<int> list = new List<int>();
		if (data.goodsList != null)
		{
			list.AddRange(data.goodsList);
		}
		if (list.Count == 0)
		{
			return list;
		}
		list.RemoveAll((int id) => !IsShopItemStillOnline(shopId, id));
		if (list.Count == 0)
		{
			return list;
		}
		list.RemoveAll((int id) => IsShopGoodsDisappeared(shopId, id));
		if (list.Count == 0)
		{
			return list;
		}
		list.RemoveAll((int id) => !IsShopGoodsShowConditionMet(id));
		if (list.Count == 0)
		{
			return list;
		}
		Dictionary<int, (int status, int order)> sortKey = new Dictionary<int, (int, int)>(list.Count);
		foreach (int item in list)
		{
			int order = TDBaseTable<TDGoodsTable, TDGoods, int>.GetData(item, showErrorTips: false).order;
			sortKey.set_Item(item, (GetShopItemStatus(shopId, item), order));
		}
		list.Sort((int a, int b) =>
		{
			(int, int) tuple = sortKey.get_Item(a);
			(int, int) tuple2 = sortKey.get_Item(b);
			if (tuple.Item1 != tuple2.Item1)
			{
				return tuple.Item1.CompareTo(tuple2.Item1);
			}
			return (tuple.Item2 != tuple2.Item2) ? tuple.Item2.CompareTo(tuple2.Item2) : a.CompareTo(b);
		});
		return list;
	}

	public bool IsShopGoodsDisappeared(int shopId, int goodsId)
	{
		TDGoods data = TDBaseTable<TDGoodsTable, TDGoods, int>.GetData(goodsId, showErrorTips: false);
		if (data.rowOffset == 0)
		{
			return false;
		}
		return EvaluateShopGoodsDisappearType(data.disappearType, shopId, goodsId);
	}

	private bool EvaluateShopGoodsDisappearType(int disappearType, int shopId, int goodsId)
	{
		return disappearType switch
		{
			3 => false, 
			2 => GetShopItemStockNum(shopId, goodsId) <= 0, 
			1 => !IsShopItemStillOnline(shopId, goodsId), 
			_ => false, 
		};
	}

	public bool IsShopGoodsShowConditionMet(int goodsId)
	{
		TDGoods data = TDBaseTable<TDGoodsTable, TDGoods, int>.GetData(goodsId, showErrorTips: false);
		if (data.rowOffset == 0)
		{
			return true;
		}
		if (string.IsNullOrEmpty(data.showCondition))
		{
			return true;
		}
		return WorldAdapter.CheckConditionIsComplete(data.showCondition, isGroup: true);
	}

	public List<int> GetAllActiveNonMallShop()
	{
		List<int> list = new List<int>();
		foreach (int mainTabId in MainTabIds)
		{
			if (IsShopGroupMall(mainTabId))
			{
				continue;
			}
			foreach (int shop in TDBaseTable<TDMallShopGroupTable, TDMallShopGroup, int>.GetData(mainTabId, showErrorTips: false).shopList)
			{
				if (IsNonMallShopCanEnter(shop))
				{
					list.Add(shop);
				}
			}
		}
		return list;
	}

	public void ReqGetAllNonMallShopGoodsList()
	{
		List<int> allActiveNonMallShop = GetAllActiveNonMallShop();
		if (allActiveNonMallShop.Count != 0)
		{
			uint[] array = new uint[allActiveNonMallShop.Count];
			for (int i = 0; i < allActiveNonMallShop.Count; i++)
			{
				array[i] = (uint)allActiveNonMallShop.get_Item(i);
			}
			ReqListShopArrayItems(array);
		}
	}

	public void SetNonMallUnOpenShopTimer(int shopGroupId)
	{
		foreach (int item in TDMallShopGroupTable.GetShopIdsByGroupId(shopGroupId))
		{
			TDShop data = TDBaseTable<TDShopTable, TDShop, int>.GetData(item, showErrorTips: false);
			if (data.rowOffset != 0 && data.timelimit > 0)
			{
				double nowServer = TimeUtility.NowServer;
				if (!AzurWorld.CommonTimeManager.IsTimeLimitOnline(data.timelimit, nowServer))
				{
					SetShopLatestTimer(data.timelimit);
				}
			}
		}
	}

	public int GetHomeShopType()
	{
		return 6;
	}

	public List<int> GetHomeShopShowGoodsList(int shopId, bool isSort = false)
	{
		TDShop data = TDBaseTable<TDShopTable, TDShop, int>.GetData(shopId);
		List<int> list = new List<int>();
		if (data != null && data.goodsList != null)
		{
			foreach (int goods in data.goodsList)
			{
				if (IsGoodsShowConditionMet(goods) && IsShopItemStillOnline(shopId, goods) && !IsShopGoodsDisappeared(shopId, goods))
				{
					list.Add(goods);
				}
			}
		}
		if (isSort && list.Count > 1)
		{
			Dictionary<int, int> _statusSort = new Dictionary<int, int>(list.Count);
			foreach (int item in list)
			{
				_statusSort.Add(item, GetShopItemStatus(shopId, item));
			}
			list.Sort((int a, int b) =>
			{
				int num = (_statusSort.ContainsKey(a) ? _statusSort.get_Item(a) : 0);
				int value = (_statusSort.ContainsKey(b) ? _statusSort.get_Item(b) : 0);
				int num2 = num.CompareTo(value);
				if (num2 != 0)
				{
					return num2;
				}
				TDGoods data2 = TDBaseTable<TDGoodsTable, TDGoods, int>.GetData(a);
				TDGoods data3 = TDBaseTable<TDGoodsTable, TDGoods, int>.GetData(b);
				int num3 = data2.order.CompareTo(data3.order);
				return (num3 != 0) ? num3 : a.CompareTo(b);
			});
		}
		return list;
	}

	private bool IsGoodsShowConditionMet(int goodsId)
	{
		TDGoods data = TDBaseTable<TDGoodsTable, TDGoods, int>.GetData(goodsId, showErrorTips: false);
		if (data.rowOffset == 0)
		{
			return true;
		}
		string showCondition = data.showCondition;
		if (string.IsNullOrEmpty(showCondition))
		{
			return true;
		}
		return WorldAdapter.CheckConditionIsComplete(showCondition, isGroup: true);
	}

	public bool GetShopItemUnLock(int shopId, int goodsId)
	{
		if (GetShopItemUnLockProcessCondition(shopId, goodsId))
		{
			return GetShopItemUnLockStaticCondition(shopId, goodsId);
		}
		return false;
	}

	public bool GetShopItemLockActive(int shopId, int goodsId)
	{
		int shopItemStatus = GetShopItemStatus(shopId, goodsId);
		if (shopItemStatus == 2)
		{
			return false;
		}
		return shopItemStatus == 1;
	}

	public bool GetShopItemUnLockProcessCondition(int shopId, int goodsId)
	{
		if (GetSingleShopItem(shopId, goodsId) == null)
		{
			return false;
		}
		return true;
	}

	public LangString GetShopItemUnLockWords(int shopId, int goodsId)
	{
		if (GetShopItemUnLock(shopId, goodsId))
		{
			return new LangString();
		}
		List<int> shopItemUnLockProcessConditionId = GetShopItemUnLockProcessConditionId(shopId, goodsId);
		if (shopItemUnLockProcessConditionId.get_Item(0) != -1)
		{
			return TDBaseTable<TDCommonConditionTable, TDCommonCondition, int>.GetData(shopItemUnLockProcessConditionId.get_Item(0)).descShow;
		}
		int shopItemUnLockStaticConditionId = GetShopItemUnLockStaticConditionId(shopId, goodsId);
		if (shopItemUnLockStaticConditionId != -1)
		{
			return TDBaseTable<TDCommonConditionTable, TDCommonCondition, int>.GetData(shopItemUnLockStaticConditionId).descShow;
		}
		return new LangString();
	}

	public List<int> GetShopItemUnLockProcessConditionId(int shopId, int goodsId)
	{
		List<int> result = new List<int> { -1, -1, -1 };
		if (GetSingleShopItem(shopId, goodsId) == null)
		{
			return result;
		}
		GetShopItemCommonCondition(goodsId);
		return result;
	}

	public int GetShopItemUnLockStaticConditionId(int shopId, int goodsId)
	{
		PlayerMallGoods singleGoodsInfoByParams = GetSingleGoodsInfoByParams(shopId, goodsId);
		if (singleGoodsInfoByParams == null)
		{
			return -1;
		}
		string goodsCommonCondition = GetGoodsCommonCondition(goodsId);
		if (goodsCommonCondition == null || string.IsNullOrEmpty(goodsCommonCondition))
		{
			return -1;
		}
		List<List<int>> missingSegments = GetMissingSegments(goodsCommonCondition, singleGoodsInfoByParams.unlockCondIds);
		if (missingSegments.Count != 0)
		{
			foreach (List<int> item in missingSegments)
			{
				if (!AzurWorld.ConditionMgr.CheckCond(item))
				{
					return item.get_Item(0);
				}
			}
		}
		return -1;
	}

	public bool GetShopItemUnLockStaticCondition(int shopId, int goodsId)
	{
		return GetShopItemUnLockStaticConditionId(shopId, goodsId) == -1;
	}

	public string GetShopItemCommonCondition(int goodsId)
	{
		return TDBaseTable<TDGoodsTable, TDGoods, int>.GetData(goodsId).commonCondition;
	}

	public List<int> GetShopItemUnlockParam(int goodsId)
	{
		return TDBaseTable<TDGoodsTable, TDGoods, int>.GetData(goodsId).unlockParam;
	}

	public void SetLatestNonMallRefreshAlarm(int shopId = 0)
	{
		EnsureNonMallShopTimerListener();
		if (shopId <= 0)
		{
			shopId = ResolveNonMallAlarmShopId();
		}
		if (shopId <= 0 || IsShopMall(shopId))
		{
			CancelNonMallGoodsAlarm();
			m_latestNonMallAlarm = 0;
			m_latestNonMallAlarmShopId = 0;
			return;
		}
		m_latestNonMallAlarmShopId = shopId;
		m_latestNonMallAlarm = 0;
		ShopInfo value = null;
		if (m_shopInfoDic == null || !m_shopInfoDic.TryGetValue(shopId, out value) || value?.shopItems == null || value.shopItems.Count == 0)
		{
			CancelNonMallGoodsAlarm();
			return;
		}
		double now = TimeUtility.Now;
		foreach (ShopItem shopItem in value.shopItems)
		{
			TrySetLatestNonMallAlarm((int)shopItem.deadTime, now);
			TrySetLatestNonMallAlarm((int)shopItem.beginTime, now);
			TrySetLatestNonMallAlarm((int)shopItem.endTime, now);
		}
		if (m_latestNonMallAlarm == 0)
		{
			CancelNonMallGoodsAlarm();
		}
		else
		{
			ScheduleNonMallGoodsRefreshTimer((uint)shopId);
		}
	}

	private int ResolveNonMallAlarmShopId()
	{
		if (m_latestNonMallAlarmShopId > 0)
		{
			return m_latestNonMallAlarmShopId;
		}
		int subTabIndex = GetSubTabIndex(m_mainTabNow);
		if (subTabIndex > 0 && !IsShopMall(subTabIndex))
		{
			return subTabIndex;
		}
		return 0;
	}

	private void EnsureNonMallShopTimerListener()
	{
		if (!s_nonMallShopTimerListenerRegistered)
		{
			s_nonMallShopTimerListenerRegistered = true;
			EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnServerTimeSync, OnNonMallShopServerTimeSync);
		}
	}

	private void OnNonMallShopServerTimeSync(EWorldEvent et, VarList data)
	{
		if (m_latestNonMallAlarmShopId <= 0)
		{
			return;
		}
		double nowServer = TimeUtility.NowServer;
		double nowClient = TimeUtility.NowClient;
		if (m_lastNonMallShopTimerServerTime > 0.0 && m_lastNonMallShopTimerClientTime > 0.0)
		{
			double num = nowServer - m_lastNonMallShopTimerServerTime;
			double num2 = nowClient - m_lastNonMallShopTimerClientTime;
			if (num >= 0.0 && Math.Abs(num - num2) < 2.0)
			{
				return;
			}
		}
		double lastNonMallShopTimerServerTime = m_lastNonMallShopTimerServerTime;
		m_lastNonMallShopTimerServerTime = nowServer;
		m_lastNonMallShopTimerClientTime = nowClient;
		if (lastNonMallShopTimerServerTime > 0.0 && nowServer > lastNonMallShopTimerServerTime && NonMallShopHasAlarmInRange(m_latestNonMallAlarmShopId, lastNonMallShopTimerServerTime, nowServer))
		{
			m_latestNonMallAlarm = 0;
			ScheduleNonMallShopItemsReq((uint)m_latestNonMallAlarmShopId, 1.5f);
		}
		else
		{
			SetLatestNonMallRefreshAlarm(m_latestNonMallAlarmShopId);
		}
	}

	private bool NonMallShopHasAlarmInRange(int shopId, double fromExclusive, double toInclusive)
	{
		if (m_shopInfoDic == null || !m_shopInfoDic.TryGetValue(shopId, out var value) || value?.shopItems == null)
		{
			return false;
		}
		foreach (ShopItem shopItem in value.shopItems)
		{
			if (IsTimeInRange(shopItem.deadTime, fromExclusive, toInclusive) || IsTimeInRange(shopItem.beginTime, fromExclusive, toInclusive) || IsTimeInRange(shopItem.endTime, fromExclusive, toInclusive))
			{
				return true;
			}
		}
		return false;
	}

	private static bool IsTimeInRange(ulong time, double fromExclusive, double toInclusive)
	{
		if (time == 0L)
		{
			return false;
		}
		if ((double)time > fromExclusive)
		{
			return (double)time <= toInclusive;
		}
		return false;
	}

	private void ScheduleNonMallGoodsRefreshTimer(uint refreshShopId)
	{
		float val = (float)((double)m_latestNonMallAlarm - TimeUtility.Now);
		if (refreshShopId == 0)
		{
			CancelNonMallGoodsAlarm();
			return;
		}
		float delaySeconds = Math.Max(val, 0f) + 1.5f;
		ScheduleNonMallShopItemsReq(refreshShopId, delaySeconds);
	}

	private void ScheduleNonMallShopItemsReq(uint refreshShopId, float delaySeconds)
	{
		if (refreshShopId == 0)
		{
			CancelNonMallGoodsAlarm();
			return;
		}
		if (m_LTimerMgr == null)
		{
			ReqListShopArrayItems(new uint[1] { refreshShopId });
			return;
		}
		m_LTimerMgr.DoAction<object, string, Action, float>("newOrResetTimer", this, "ShopRefreshItems", () =>
		{
			m_latestNonMallAlarm = 0;
			ReqListShopArrayItems(new uint[1] { refreshShopId });
		}, delaySeconds);
	}

	private void TrySetLatestNonMallAlarm(int refreshTime, double nowTime)
	{
		if (refreshTime != 0 && !((double)refreshTime < nowTime) && (m_latestNonMallAlarm == 0 || refreshTime < m_latestNonMallAlarm))
		{
			m_latestNonMallAlarm = refreshTime;
		}
	}

	public void CancelNonMallGoodsAlarm()
	{
		if (m_LTimerMgr != null)
		{
			m_LTimerMgr.DoAction("stopTimer", (object)this, "ShopRefreshItems", LuaCallMode.Self);
		}
	}

	public void SetShopTabRefreshTimer(int shopGroupId)
	{
		if (IsShopGroupMall(shopGroupId))
		{
			foreach (int item in TDMallShopGroupTable.GetShopIdsByGroupId(shopGroupId))
			{
				TDMallShop data = TDBaseTable<TDMallShopTable, TDMallShop, int>.GetData(item, showErrorTips: false);
				if (data != null && data.timelimit > 0)
				{
					SetShopLatestTimer(data.timelimit);
				}
			}
			return;
		}
		SetNonMallUnOpenShopTimer(shopGroupId);
	}

	public void SetShopLatestTimer(int timeLimit)
	{
		AzurWorld.CommonTimeManager.TryGetStartTime(timeLimit, out var startTime);
		AzurWorld.CommonTimeManager.TryGetEndTime(timeLimit, out var endTime);
		if (startTime != 0L && (m_latestShopOpenAlarmTime == 0L || startTime < m_latestShopOpenAlarmTime))
		{
			m_latestShopOpenAlarmTime = startTime;
		}
		if (endTime != 0L && (m_latestShopOpenAlarmTime == 0L || endTime < m_latestShopOpenAlarmTime))
		{
			m_latestShopOpenAlarmTime = endTime;
		}
		double num = (double)m_latestShopOpenAlarmTime - TimeUtility.Now;
		if (num > 0.0)
		{
			m_shopTimerId = TimerMgr.instance.Once((float _) =>
			{
				FireLatestShopAlarmRefresh();
			}, (float)num);
		}
	}

	private void FireLatestShopAlarmRefresh()
	{
		if (m_latestShopOpenAlarmTime != 0)
		{
			m_latestShopOpenAlarmTime = 0uL;
			CancelShopAlarm();
			RefreshMainTab();
		}
	}

	public void CancelShopAlarm()
	{
		if (m_shopTimerId >= 0)
		{
			TimerMgr.instance.Stop(m_shopTimerId);
			m_shopTimerId = -1;
		}
	}

	public void SetLatestRefreshAlarm(List<PlayerMallGoods> goodsList, int replyShopId = 0)
	{
		if (goodsList == null || goodsList.Count == 0)
		{
			return;
		}
		double now = TimeUtility.Now;
		int num = int.MaxValue;
		int num2 = 0;
		foreach (PlayerMallGoods goods in goodsList)
		{
			if ((int)goods.resetTime != 0 && (double)(int)goods.resetTime > now && (int)goods.resetTime < num)
			{
				num = (int)goods.resetTime;
				num2 = TDMallShopTable.GetShopIdByGoodsId((int)goods.goodsId);
			}
			if ((int)goods.endTime != 0 && (double)(int)goods.endTime > now && (int)goods.endTime < num)
			{
				num = (int)goods.endTime;
				num2 = TDMallShopTable.GetShopIdByGoodsId((int)goods.goodsId);
			}
			if ((int)goods.beginTime != 0 && (double)(int)goods.beginTime > now && (int)goods.beginTime < num)
			{
				num = (int)goods.beginTime;
				num2 = TDMallShopTable.GetShopIdByGoodsId((int)goods.goodsId);
			}
		}
		if (num != int.MaxValue)
		{
			if (num2 == 0)
			{
				num2 = replyShopId;
			}
			if (m_latestAlarm == 0 || num <= m_latestAlarm)
			{
				m_latestAlarm = num;
				m_latestAlarmShopId = num2;
				SetTimerForLatestAlarm();
			}
		}
	}

	public void SetTimerForLatestAlarm()
	{
		if (m_latestAlarm == 0)
		{
			CancelGoodsAlarm();
			m_latestAlarmShopId = 0;
			return;
		}
		CancelGoodsAlarm();
		double num = (double)m_latestAlarm - TimeUtility.Now;
		if (num <= 0.0)
		{
			FireLatestAlarmRefresh();
			return;
		}
		m_timerId = TimerMgr.instance.Once((float _) =>
		{
			FireLatestAlarmRefresh();
		}, (float)num);
	}

	private void OnMallShopServerTimeSync(EWorldEvent et, VarList data)
	{
		if (m_latestShopOpenAlarmTime != 0 && TimeUtility.Now >= (double)m_latestShopOpenAlarmTime)
		{
			FireLatestShopAlarmRefresh();
		}
		if (m_latestAlarm > 0 && m_latestAlarmShopId != 0 && TimeUtility.Now >= (double)m_latestAlarm)
		{
			FireLatestAlarmRefresh();
		}
	}

	private void FireLatestAlarmRefresh()
	{
		int latestAlarmShopId = m_latestAlarmShopId;
		m_latestAlarm = 0;
		m_latestAlarmShopId = 0;
		CancelGoodsAlarm();
		if (latestAlarmShopId != 0)
		{
			if (m_enterMall)
			{
				AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("tips_common_refresh"));
			}
			GetSingleShopGoodsList(latestAlarmShopId);
			MarkTabReddotStatus();
		}
	}

	public void CancelGoodsAlarm()
	{
		if (m_timerId >= 0)
		{
			TimerMgr.instance.Stop(m_timerId);
			m_timerId = -1;
		}
	}

	public override void Initialize()
	{
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnSceneLoaded, ReqMallInitInfo);
		EventAdapter<ESystemUnlockEvent>.GetInstance().Listen(ESystemUnlockEvent.UpdateSystem, OnSystemUnlockChanged);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnServerTimeSync, OnMallShopServerTimeSync);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ERefreshDayChange, OnRefresh4am);
	}

	public override void Clear()
	{
		ClearDataList();
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnSceneLoaded, ReqMallInitInfo);
		EventAdapter<ESystemUnlockEvent>.GetInstance().Cancel(ESystemUnlockEvent.UpdateSystem, OnSystemUnlockChanged);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnServerTimeSync, OnMallShopServerTimeSync);
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ERefreshDayChange, OnRefresh4am);
	}

	private void OnSystemUnlockChanged(ESystemUnlockEvent evt, VarList args)
	{
		if (args != null)
		{
			int num = args.GetInt(0);
			if (num == 44)
			{
				FullReqGameServerInfo();
			}
			if (m_mallSys.Contains(num))
			{
				ReqReddotStatus();
			}
		}
	}

	private void InitMallShopSystemIdList()
	{
		foreach (KeyValuePair<int, TDMallShop> item in TDBaseTable<TDMallShopTable, TDMallShop, int>.GetInstance())
		{
			if (item.Value.systemUnLockId > 0)
			{
				m_mallSys.TryAdd(item.Value.systemUnLockId);
			}
		}
	}

	private void OnRefresh4am(EPlayerEvent id, VarList args)
	{
		MarkTabReddotStatus();
	}

	public static ShopStore GetStore()
	{
		return StoreManager.GetStore<ShopStore>();
	}

	public void ClearDataList()
	{
		m_mainTabIds?.Clear();
		m_mainTabChosenSubTabIds?.Clear();
		m_goodsList?.Clear();
		m_novicePackInfo = null;
		CancelGoodsAlarm();
		CancelShopAlarm();
		m_latestAlarm = 0;
		m_latestAlarmShopId = 0;
		m_latestShopOpenAlarmTime = 0uL;
		m_reddotTree?.Clear();
		m_shopReddotTree?.Clear();
		m_shopGoodsTipSet?.Clear();
		m_enterMall = false;
		m_purchaseGoodsList?.Clear();
		m_SDKProductInfoList?.Clear();
		m_rechargeDiamondItemList?.Clear();
		m_isMallFirstReq = false;
		m_isInitFullSDKData = false;
		CancelSetFullSDKReqTimer();
	}
}
