using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Shop;
using MJUnionSDK;
using Protocal.Cs;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayUIShopShopStoreWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(ShopStore);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 273, 7, 5);
		Utils.RegisterFunc(L, -3, "HandleGetGoodsList", _m_HandleGetGoodsList);
		Utils.RegisterFunc(L, -3, "HandleBuyGoods", _m_HandleBuyGoods);
		Utils.RegisterFunc(L, -3, "HandleBuyPayGoodsInDiamond", _m_HandleBuyPayGoodsInDiamond);
		Utils.RegisterFunc(L, -3, "CommonShowRewards", _m_CommonShowRewards);
		Utils.RegisterFunc(L, -3, "ShowSingleDressUpObtainDialog", _m_ShowSingleDressUpObtainDialog);
		Utils.RegisterFunc(L, -3, "ShowDressUpObtainDialog", _m_ShowDressUpObtainDialog);
		Utils.RegisterFunc(L, -3, "CheckShowBattlePassBuyTips", _m_CheckShowBattlePassBuyTips);
		Utils.RegisterFunc(L, -3, "BattlePassShowRewards", _m_BattlePassShowRewards);
		Utils.RegisterFunc(L, -3, "ReqGetGoodsList", _m_ReqGetGoodsList);
		Utils.RegisterFunc(L, -3, "GetSingleShopGoodsList", _m_GetSingleShopGoodsList);
		Utils.RegisterFunc(L, -3, "ReqGetAllShopGoodsList", _m_ReqGetAllShopGoodsList);
		Utils.RegisterFunc(L, -3, "ShopBuyGoodsRequest", _m_ShopBuyGoodsRequest);
		Utils.RegisterFunc(L, -3, "ReqBuyGoods", _m_ReqBuyGoods);
		Utils.RegisterFunc(L, -3, "ReqPopupRewards", _m_ReqPopupRewards);
		Utils.RegisterFunc(L, -3, "ChangeSubTabId", _m_ChangeSubTabId);
		Utils.RegisterFunc(L, -3, "SetMainTabIdNow", _m_SetMainTabIdNow);
		Utils.RegisterFunc(L, -3, "GetShopIdMallTab", _m_GetShopIdMallTab);
		Utils.RegisterFunc(L, -3, "JumpToMallByCheckUIStatus", _m_JumpToMallByCheckUIStatus);
		Utils.RegisterFunc(L, -3, "OpenMallStoreByGoodsId", _m_OpenMallStoreByGoodsId);
		Utils.RegisterFunc(L, -3, "OpenMallStoreByGoodsIdThenBuy", _m_OpenMallStoreByGoodsIdThenBuy);
		Utils.RegisterFunc(L, -3, "OpenMallStore", _m_OpenMallStore);
		Utils.RegisterFunc(L, -3, "OpenNoneMallStore", _m_OpenNoneMallStore);
		Utils.RegisterFunc(L, -3, "OpenMallStoreWithCB", _m_OpenMallStoreWithCB);
		Utils.RegisterFunc(L, -3, "JumpToMallStore", _m_JumpToMallStore);
		Utils.RegisterFunc(L, -3, "JumpToOtherMainTab", _m_JumpToOtherMainTab);
		Utils.RegisterFunc(L, -3, "OpenFashionBuyPreviewPage", _m_OpenFashionBuyPreviewPage);
		Utils.RegisterFunc(L, -3, "OpenDormGoodsPage", _m_OpenDormGoodsPage);
		Utils.RegisterFunc(L, -3, "OpenBuyTipModel", _m_OpenBuyTipModel);
		Utils.RegisterFunc(L, -3, "OpenCommonBuyTipModel", _m_OpenCommonBuyTipModel);
		Utils.RegisterFunc(L, -3, "OpenCurrencyBuyTipModel", _m_OpenCurrencyBuyTipModel);
		Utils.RegisterFunc(L, -3, "ReqGetNovicePackReward", _m_ReqGetNovicePackReward);
		Utils.RegisterFunc(L, -3, "IsEnoughTiedDiamond", _m_IsEnoughTiedDiamond);
		Utils.RegisterFunc(L, -3, "ChangePayToFreeDiamond", _m_ChangePayToFreeDiamond);
		Utils.RegisterFunc(L, -3, "RegistEntrustShopReddot", _m_RegistEntrustShopReddot);
		Utils.RegisterFunc(L, -3, "SetEntrustShopBrowsed", _m_SetEntrustShopBrowsed);
		Utils.RegisterFunc(L, -3, "GetEntrustShopReddotState", _m_GetEntrustShopReddotState);
		Utils.RegisterFunc(L, -3, "OpenNoneMallBuyTipModel", _m_OpenNoneMallBuyTipModel);
		Utils.RegisterFunc(L, -3, "ReqBuyNoneMallShopItem", _m_ReqBuyNoneMallShopItem);
		Utils.RegisterFunc(L, -3, "ReqListShopItems", _m_ReqListShopItems);
		Utils.RegisterFunc(L, -3, "ReqListShopArrayItems", _m_ReqListShopArrayItems);
		Utils.RegisterFunc(L, -3, "SyncListShopItems", _m_SyncListShopItems);
		Utils.RegisterFunc(L, -3, "HandleBuyNoneMallShopItem", _m_HandleBuyNoneMallShopItem);
		Utils.RegisterFunc(L, -3, "GetMallPayGoodsConfig", _m_GetMallPayGoodsConfig);
		Utils.RegisterFunc(L, -3, "ReqPayPurchaseGoodsByDiamond", _m_ReqPayPurchaseGoodsByDiamond);
		Utils.RegisterFunc(L, -3, "ReqGetPurchaseShopGoodsList", _m_ReqGetPurchaseShopGoodsList);
		Utils.RegisterFunc(L, -3, "ReqGetPurchaseGoodsInfo", _m_ReqGetPurchaseGoodsInfo);
		Utils.RegisterFunc(L, -3, "ReqGetRechargeDiamondInfo", _m_ReqGetRechargeDiamondInfo);
		Utils.RegisterFunc(L, -3, "BuyPurchaseGoods", _m_BuyPurchaseGoods);
		Utils.RegisterFunc(L, -3, "BuyNoneMallPurchaseGoods", _m_BuyNoneMallPurchaseGoods);
		Utils.RegisterFunc(L, -3, "GMTestCreatePayOrderAndPay", _m_GMTestCreatePayOrderAndPay);
		Utils.RegisterFunc(L, -3, "ReqSetReddotStatus", _m_ReqSetReddotStatus);
		Utils.RegisterFunc(L, -3, "ReqReddotStatus", _m_ReqReddotStatus);
		Utils.RegisterFunc(L, -3, "HandleMallReddotInfo", _m_HandleMallReddotInfo);
		Utils.RegisterFunc(L, -3, "MarkTabReddotStatus", _m_MarkTabReddotStatus);
		Utils.RegisterFunc(L, -3, "CheckRedTipTreeRegisterStatus", _m_CheckRedTipTreeRegisterStatus);
		Utils.RegisterFunc(L, -3, "RegisterRedTipStatus", _m_RegisterRedTipStatus);
		Utils.RegisterFunc(L, -3, "GetMainTabReddotKey", _m_GetMainTabReddotKey);
		Utils.RegisterFunc(L, -3, "GetSumTabReddotKey", _m_GetSumTabReddotKey);
		Utils.RegisterFunc(L, -3, "GetShopReddotStatus", _m_GetShopReddotStatus);
		Utils.RegisterFunc(L, -3, "IsMallGoodsReddotEligible", _m_IsMallGoodsReddotEligible);
		Utils.RegisterFunc(L, -3, "IsFreeLimitedMallReddotGoods", _m_IsFreeLimitedMallReddotGoods);
		Utils.RegisterFunc(L, -3, "GetServerReddotStatus", _m_GetServerReddotStatus);
		Utils.RegisterFunc(L, -3, "IsGoodsNeedShowReddot", _m_IsGoodsNeedShowReddot);
		Utils.RegisterFunc(L, -3, "IsShopGroupNeedShowReddot", _m_IsShopGroupNeedShowReddot);
		Utils.RegisterFunc(L, -3, "IsShopNeedShowReddot", _m_IsShopNeedShowReddot);
		Utils.RegisterFunc(L, -3, "GetReddotStatus", _m_GetReddotStatus);
		Utils.RegisterFunc(L, -3, "SetReddotStatus", _m_SetReddotStatus);
		Utils.RegisterFunc(L, -3, "CalculateReddotRightStatus", _m_CalculateReddotRightStatus);
		Utils.RegisterFunc(L, -3, "GetGoodsSDKProductInfo", _m_GetGoodsSDKProductInfo);
		Utils.RegisterFunc(L, -3, "GetNonMallGoodsSDKProductInfo", _m_GetNonMallGoodsSDKProductInfo);
		Utils.RegisterFunc(L, -3, "GetSDKProductInfo", _m_GetSDKProductInfo);
		Utils.RegisterFunc(L, -3, "GetNoneMallSDKProductInfo", _m_GetNoneMallSDKProductInfo);
		Utils.RegisterFunc(L, -3, "CheckMallListHaveNullSDKInfo", _m_CheckMallListHaveNullSDKInfo);
		Utils.RegisterFunc(L, -3, "CheckNoneMallListHaveNullSDKInfo", _m_CheckNoneMallListHaveNullSDKInfo);
		Utils.RegisterFunc(L, -3, "GetPurchaseProductInfoList", _m_GetPurchaseProductInfoList);
		Utils.RegisterFunc(L, -3, "GetGoodsPurchaseProductInfo", _m_GetGoodsPurchaseProductInfo);
		Utils.RegisterFunc(L, -3, "GetFullSDKInfoLoginIn", _m_GetFullSDKInfoLoginIn);
		Utils.RegisterFunc(L, -3, "CancelSetFullSDKReqTimer", _m_CancelSetFullSDKReqTimer);
		Utils.RegisterFunc(L, -3, "HandleShopGoodsTipSync", _m_HandleShopGoodsTipSync);
		Utils.RegisterFunc(L, -3, "MarkShopTabReddotStatus", _m_MarkShopTabReddotStatus);
		Utils.RegisterFunc(L, -3, "ReqShopGoodsTip", _m_ReqShopGoodsTip);
		Utils.RegisterFunc(L, -3, "IsShopGoodsTipRead", _m_IsShopGoodsTipRead);
		Utils.RegisterFunc(L, -3, "IsNonMallShopNeedShowReddot", _m_IsNonMallShopNeedShowReddot);
		Utils.RegisterFunc(L, -3, "IsNonMallGoodsNeedShowReddot", _m_IsNonMallGoodsNeedShowReddot);
		Utils.RegisterFunc(L, -3, "GetNonMallShopReddotStatus", _m_GetNonMallShopReddotStatus);
		Utils.RegisterFunc(L, -3, "IsNonMallGoodsReddotEligible", _m_IsNonMallGoodsReddotEligible);
		Utils.RegisterFunc(L, -3, "IsFreeLimitedNonMallReddotGoods", _m_IsFreeLimitedNonMallReddotGoods);
		Utils.RegisterFunc(L, -3, "GetNonMallShopReddotStatusCallback", _m_GetNonMallShopReddotStatusCallback);
		Utils.RegisterFunc(L, -3, "RegisterShopRedTipStatus", _m_RegisterShopRedTipStatus);
		Utils.RegisterFunc(L, -3, "GetShopReddotKey", _m_GetShopReddotKey);
		Utils.RegisterFunc(L, -3, "GetShopGoodsReddotKey", _m_GetShopGoodsReddotKey);
		Utils.RegisterFunc(L, -3, "GetShopGoodsReddotStatus", _m_GetShopGoodsReddotStatus);
		Utils.RegisterFunc(L, -3, "RegisterShopRedExternal", _m_RegisterShopRedExternal);
		Utils.RegisterFunc(L, -3, "ClearShopReddotData", _m_ClearShopReddotData);
		Utils.RegisterFunc(L, -3, "GetClickGiftTimeCount", _m_GetClickGiftTimeCount);
		Utils.RegisterFunc(L, -3, "EnterMallStaticPoint", _m_EnterMallStaticPoint);
		Utils.RegisterFunc(L, -3, "ChangeMallShopIdStaticPoint", _m_ChangeMallShopIdStaticPoint);
		Utils.RegisterFunc(L, -3, "ClickMallGiftStaticPoint", _m_ClickMallGiftStaticPoint);
		Utils.RegisterFunc(L, -3, "GetClickNoneMallGiftTimeCount", _m_GetClickNoneMallGiftTimeCount);
		Utils.RegisterFunc(L, -3, "EnterNoneMallStaticPoint", _m_EnterNoneMallStaticPoint);
		Utils.RegisterFunc(L, -3, "ChangeNoneMallShopIdStaticPoint", _m_ChangeNoneMallShopIdStaticPoint);
		Utils.RegisterFunc(L, -3, "ClickNoneMallGiftStaticPoint", _m_ClickNoneMallGiftStaticPoint);
		Utils.RegisterFunc(L, -3, "EnterMonthlyCardStaticPoint", _m_EnterMonthlyCardStaticPoint);
		Utils.RegisterFunc(L, -3, "EnterPassportStaticPoint", _m_EnterPassportStaticPoint);
		Utils.RegisterFunc(L, -3, "EnterDormShopIdStaticPoint", _m_EnterDormShopIdStaticPoint);
		Utils.RegisterFunc(L, -3, "RechargeClickStaticPoint", _m_RechargeClickStaticPoint);
		Utils.RegisterFunc(L, -3, "RechargeClickStaticPointBySDKId", _m_RechargeClickStaticPointBySDKId);
		Utils.RegisterFunc(L, -3, "ERechargeStartStaticPoint", _m_ERechargeStartStaticPoint);
		Utils.RegisterFunc(L, -3, "ERechargeStartStaticPointBySDKId", _m_ERechargeStartStaticPointBySDKId);
		Utils.RegisterFunc(L, -3, "ERechargeReceiveStaticPoint", _m_ERechargeReceiveStaticPoint);
		Utils.RegisterFunc(L, -3, "ERechargeDeliverStaticPoint", _m_ERechargeDeliverStaticPoint);
		Utils.RegisterFunc(L, -3, "ShopRecommendJumpClickStaticPoint", _m_ShopRecommendJumpClickStaticPoint);
		Utils.RegisterFunc(L, -3, "HandleNovicePackSync", _m_HandleNovicePackSync);
		Utils.RegisterFunc(L, -3, "IsShopMall", _m_IsShopMall);
		Utils.RegisterFunc(L, -3, "IsGoodsMall", _m_IsGoodsMall);
		Utils.RegisterFunc(L, -3, "IsShopGroupMall", _m_IsShopGroupMall);
		Utils.RegisterFunc(L, -3, "GetSubTabIds", _m_GetSubTabIds);
		Utils.RegisterFunc(L, -3, "GetRemoveShelveSoldSubTabIds", _m_GetRemoveShelveSoldSubTabIds);
		Utils.RegisterFunc(L, -3, "GetMainTabIndex", _m_GetMainTabIndex);
		Utils.RegisterFunc(L, -3, "GetSubTabIndex", _m_GetSubTabIndex);
		Utils.RegisterFunc(L, -3, "GetMainTabIndexNow", _m_GetMainTabIndexNow);
		Utils.RegisterFunc(L, -3, "GetShopGroup", _m_GetShopGroup);
		Utils.RegisterFunc(L, -3, "GetShop", _m_GetShop);
		Utils.RegisterFunc(L, -3, "GetGoods", _m_GetGoods);
		Utils.RegisterFunc(L, -3, "GetGoodLeftBuyTime", _m_GetGoodLeftBuyTime);
		Utils.RegisterFunc(L, -3, "GetAllActiveMallShop", _m_GetAllActiveMallShop);
		Utils.RegisterFunc(L, -3, "ReqMallInitInfo", _m_ReqMallInitInfo);
		Utils.RegisterFunc(L, -3, "FullReqGameServerInfo", _m_FullReqGameServerInfo);
		Utils.RegisterFunc(L, -3, "RefreshMainTab", _m_RefreshMainTab);
		Utils.RegisterFunc(L, -3, "CheckAndGetFirstCanEnterShopInMainTab", _m_CheckAndGetFirstCanEnterShopInMainTab);
		Utils.RegisterFunc(L, -3, "ShowTabCantEnterTip", _m_ShowTabCantEnterTip);
		Utils.RegisterFunc(L, -3, "GetSortedGoodsIdsByOrderAndId", _m_GetSortedGoodsIdsByOrderAndId);
		Utils.RegisterFunc(L, -3, "CheckGiftPackageCanShow", _m_CheckGiftPackageCanShow);
		Utils.RegisterFunc(L, -3, "GetGoodsListByShopId", _m_GetGoodsListByShopId);
		Utils.RegisterFunc(L, -3, "GetSingleGoodsInfoByParams", _m_GetSingleGoodsInfoByParams);
		Utils.RegisterFunc(L, -3, "GetShopFullGoodsList", _m_GetShopFullGoodsList);
		Utils.RegisterFunc(L, -3, "GetShopGoodsList", _m_GetShopGoodsList);
		Utils.RegisterFunc(L, -3, "RefreshGoodsAfterBought", _m_RefreshGoodsAfterBought);
		Utils.RegisterFunc(L, -3, "IsShopStillOnline", _m_IsShopStillOnline);
		Utils.RegisterFunc(L, -3, "IsGoodsStillOnline", _m_IsGoodsStillOnline);
		Utils.RegisterFunc(L, -3, "IsGoodsDisappeared", _m_IsGoodsDisappeared);
		Utils.RegisterFunc(L, -3, "GetGoodsEndtime", _m_GetGoodsEndtime);
		Utils.RegisterFunc(L, -3, "GetGoodsResetTime", _m_GetGoodsResetTime);
		Utils.RegisterFunc(L, -3, "GetGoodsLatestTime", _m_GetGoodsLatestTime);
		Utils.RegisterFunc(L, -3, "GetOriginalGoodsEndTime", _m_GetOriginalGoodsEndTime);
		Utils.RegisterFunc(L, -3, "IsHaveNotGainSpecialItem", _m_IsHaveNotGainSpecialItem);
		Utils.RegisterFunc(L, -3, "GetGoodsStockNum", _m_GetGoodsStockNum);
		Utils.RegisterFunc(L, -3, "GetGoodsFullStock", _m_GetGoodsFullStock);
		Utils.RegisterFunc(L, -3, "GetGoodsHaveAnyStockNum", _m_GetGoodsHaveAnyStockNum);
		Utils.RegisterFunc(L, -3, "GetGoodsStatus", _m_GetGoodsStatus);
		Utils.RegisterFunc(L, -3, "GetKiboFashionGoodsBuyStatus", _m_GetKiboFashionGoodsBuyStatus);
		Utils.RegisterFunc(L, -3, "IsLoginGiftPackShopOnShelf", _m_IsLoginGiftPackShopOnShelf);
		Utils.RegisterFunc(L, -3, "GetFashionQualityColor", _m_GetFashionQualityColor);
		Utils.RegisterFunc(L, -3, "CheckHeroMaxStar", _m_CheckHeroMaxStar);
		Utils.RegisterFunc(L, -3, "CheckDormGoodsRedDotNew", _m_CheckDormGoodsRedDotNew);
		Utils.RegisterFunc(L, -3, "GetShopDormGoodsNewReddotKey", _m_GetShopDormGoodsNewReddotKey);
		Utils.RegisterFunc(L, -3, "CheckShopDormGoodsNewRedDot", _m_CheckShopDormGoodsNewRedDot);
		Utils.RegisterFunc(L, -3, "ClearDormGoodsRedNew", _m_ClearDormGoodsRedNew);
		Utils.RegisterFunc(L, -3, "GetDormHeroGoods", _m_GetDormHeroGoods);
		Utils.RegisterFunc(L, -3, "GetGoodsUnLock", _m_GetGoodsUnLock);
		Utils.RegisterFunc(L, -3, "GetGoodsUnLockProcessCondition", _m_GetGoodsUnLockProcessCondition);
		Utils.RegisterFunc(L, -3, "GetGoodsUnLockWords", _m_GetGoodsUnLockWords);
		Utils.RegisterFunc(L, -3, "GetGoodsUnLockProcessConditionId", _m_GetGoodsUnLockProcessConditionId);
		Utils.RegisterFunc(L, -3, "GetGoodsUnLockStaticConditionId", _m_GetGoodsUnLockStaticConditionId);
		Utils.RegisterFunc(L, -3, "GetGoodsUnLockStaticCondition", _m_GetGoodsUnLockStaticCondition);
		Utils.RegisterFunc(L, -3, "GetGoodsCommonCondition", _m_GetGoodsCommonCondition);
		Utils.RegisterFunc(L, -3, "GetGoodsUnlockParam", _m_GetGoodsUnlockParam);
		Utils.RegisterFunc(L, -3, "GetConditionIndexId", _m_GetConditionIndexId);
		Utils.RegisterFunc(L, -3, "GetNormalGoods", _m_GetNormalGoods);
		Utils.RegisterFunc(L, -3, "CheckShopItemBuyStatusAndTip", _m_CheckShopItemBuyStatusAndTip);
		Utils.RegisterFunc(L, -3, "GetShopItemStatus", _m_GetShopItemStatus);
		Utils.RegisterFunc(L, -3, "IsShopUnLock", _m_IsShopUnLock);
		Utils.RegisterFunc(L, -3, "GetShopItemHaveAnyStockNum", _m_GetShopItemHaveAnyStockNum);
		Utils.RegisterFunc(L, -3, "GetShopItemFullStock", _m_GetShopItemFullStock);
		Utils.RegisterFunc(L, -3, "GetShopItemStockNum", _m_GetShopItemStockNum);
		Utils.RegisterFunc(L, -3, "IsShopItemStillOnline", _m_IsShopItemStillOnline);
		Utils.RegisterFunc(L, -3, "GetSingleShopItem", _m_GetSingleShopItem);
		Utils.RegisterFunc(L, -3, "GetSingleShopItemBySlotId", _m_GetSingleShopItemBySlotId);
		Utils.RegisterFunc(L, -3, "GetShopItemEndTime", _m_GetShopItemEndTime);
		Utils.RegisterFunc(L, -3, "GetShopItemDeadTime", _m_GetShopItemDeadTime);
		Utils.RegisterFunc(L, -3, "GetShopItemSlotId", _m_GetShopItemSlotId);
		Utils.RegisterFunc(L, -3, "GetShopEndTime", _m_GetShopEndTime);
		Utils.RegisterFunc(L, -3, "GetReqShopId", _m_GetReqShopId);
		Utils.RegisterFunc(L, -3, "GetReqBuyGoodsId", _m_GetReqBuyGoodsId);
		Utils.RegisterFunc(L, -3, "GetCanEnterShopIdsByGroupId", _m_GetCanEnterShopIdsByGroupId);
		Utils.RegisterFunc(L, -3, "IsShopGroupCanEnter", _m_IsShopGroupCanEnter);
		Utils.RegisterFunc(L, -3, "GetNoneMallLinePriceByGoodsId", _m_GetNoneMallLinePriceByGoodsId);
		Utils.RegisterFunc(L, -3, "SaveWebPopUpRewardsList", _m_SaveWebPopUpRewardsList);
		Utils.RegisterFunc(L, -3, "SavePurchaseSDKId", _m_SavePurchaseSDKId);
		Utils.RegisterFunc(L, -3, "PopUpWebRewardsist", _m_PopUpWebRewardsist);
		Utils.RegisterFunc(L, -3, "HandleGetPayGoodsList", _m_HandleGetPayGoodsList);
		Utils.RegisterFunc(L, -3, "GetGoodsRealPrice", _m_GetGoodsRealPrice);
		Utils.RegisterFunc(L, -3, "GetGoodsDisplayPrice", _m_GetGoodsDisplayPrice);
		Utils.RegisterFunc(L, -3, "GetLinePriceByGoodsId", _m_GetLinePriceByGoodsId);
		Utils.RegisterFunc(L, -3, "GetShowPriceFunc", _m_GetShowPriceFunc);
		Utils.RegisterFunc(L, -3, "GetGoodsCurrencyDisplayPrice", _m_GetGoodsCurrencyDisplayPrice);
		Utils.RegisterFunc(L, -3, "GetOriginalGoodsDisplayPrice", _m_GetOriginalGoodsDisplayPrice);
		Utils.RegisterFunc(L, -3, "GetShopPurchaseGoodsList", _m_GetShopPurchaseGoodsList);
		Utils.RegisterFunc(L, -3, "HandleCreateMallGoodsOrder", _m_HandleCreateMallGoodsOrder);
		Utils.RegisterFunc(L, -3, "HandleCreateNonMallGoodsOrder", _m_HandleCreateNonMallGoodsOrder);
		Utils.RegisterFunc(L, -3, "HandleSuccessCurrencyBuy", _m_HandleSuccessCurrencyBuy);
		Utils.RegisterFunc(L, -3, "HandleSuccessNoneMallCurrencyBuy", _m_HandleSuccessNoneMallCurrencyBuy);
		Utils.RegisterFunc(L, -3, "HandleGetRechargeDiamondInfo", _m_HandleGetRechargeDiamondInfo);
		Utils.RegisterFunc(L, -3, "HandleSuccessRechargeDiamondCurrencyBuy", _m_HandleSuccessRechargeDiamondCurrencyBuy);
		Utils.RegisterFunc(L, -3, "RefreshPurchaseGoodsAfterBought", _m_RefreshPurchaseGoodsAfterBought);
		Utils.RegisterFunc(L, -3, "RefreshPurchaseGoodsAfterDiamondBought", _m_RefreshPurchaseGoodsAfterDiamondBought);
		Utils.RegisterFunc(L, -3, "IsGoodsThePurchaseGoods", _m_IsGoodsThePurchaseGoods);
		Utils.RegisterFunc(L, -3, "GetIsRechargeDiamondItemFirstCharge", _m_GetIsRechargeDiamondItemFirstCharge);
		Utils.RegisterFunc(L, -3, "CheckGoodsBuyStatusAndTip", _m_CheckGoodsBuyStatusAndTip);
		Utils.RegisterFunc(L, -3, "CheckGoodsBuyCurrencyStatusAndTip", _m_CheckGoodsBuyCurrencyStatusAndTip);
		Utils.RegisterFunc(L, -3, "CheckShowRecommendPage", _m_CheckShowRecommendPage);
		Utils.RegisterFunc(L, -3, "CheckShowRecommendMonthlyCard", _m_CheckShowRecommendMonthlyCard);
		Utils.RegisterFunc(L, -3, "CheckShowRecommendBattlePass", _m_CheckShowRecommendBattlePass);
		Utils.RegisterFunc(L, -3, "CheckShowRecommendGiftPack", _m_CheckShowRecommendGiftPack);
		Utils.RegisterFunc(L, -3, "CheckShowRecommendFurniture", _m_CheckShowRecommendFurniture);
		Utils.RegisterFunc(L, -3, "CheckShowRecommendHomeSuit", _m_CheckShowRecommendHomeSuit);
		Utils.RegisterFunc(L, -3, "CheckShowRecommendPetDress", _m_CheckShowRecommendPetDress);
		Utils.RegisterFunc(L, -3, "CheckShowRecommendPetDressSpecial", _m_CheckShowRecommendPetDressSpecial);
		Utils.RegisterFunc(L, -3, "CheckShowRecommendVehicleSpecial", _m_CheckShowRecommendVehicleSpecial);
		Utils.RegisterFunc(L, -3, "CheckShowRecommendHeroFashion", _m_CheckShowRecommendHeroFashion);
		Utils.RegisterFunc(L, -3, "CheckShowRecommendPlayerFashion", _m_CheckShowRecommendPlayerFashion);
		Utils.RegisterFunc(L, -3, "CheckSoldOutRecommendPage", _m_CheckSoldOutRecommendPage);
		Utils.RegisterFunc(L, -3, "CheckSoldOutRecommendMonthlyCard", _m_CheckSoldOutRecommendMonthlyCard);
		Utils.RegisterFunc(L, -3, "CheckSoldOutRecommendBattlePass", _m_CheckSoldOutRecommendBattlePass);
		Utils.RegisterFunc(L, -3, "CheckSoldOutRecommendGiftPack", _m_CheckSoldOutRecommendGiftPack);
		Utils.RegisterFunc(L, -3, "CheckSoldOutRecommendFurniture", _m_CheckSoldOutRecommendFurniture);
		Utils.RegisterFunc(L, -3, "CheckSoldOutRecommendHomeSuit", _m_CheckSoldOutRecommendHomeSuit);
		Utils.RegisterFunc(L, -3, "CheckSoldOutRecommendPetDress", _m_CheckSoldOutRecommendPetDress);
		Utils.RegisterFunc(L, -3, "CheckSoldOutRecommendPetDressSpecial", _m_CheckSoldOutRecommendPetDressSpecial);
		Utils.RegisterFunc(L, -3, "CheckSoldOutRecommendVehicleSpecial", _m_CheckSoldOutRecommendVehicleSpecial);
		Utils.RegisterFunc(L, -3, "CheckSoldOutRecommendHeroFashion", _m_CheckSoldOutRecommendHeroFashion);
		Utils.RegisterFunc(L, -3, "CheckSoldOutRecommendPlayerFashion", _m_CheckSoldOutRecommendPlayerFashion);
		Utils.RegisterFunc(L, -3, "GetShowShopRecommendIds", _m_GetShowShopRecommendIds);
		Utils.RegisterFunc(L, -3, "IsShopRecommendStillOnline", _m_IsShopRecommendStillOnline);
		Utils.RegisterFunc(L, -3, "GetShopRecommendEndTime", _m_GetShopRecommendEndTime);
		Utils.RegisterFunc(L, -3, "CheckRecommendReddotStatus", _m_CheckRecommendReddotStatus);
		Utils.RegisterFunc(L, -3, "CheckRecommendTabRedDotNew", _m_CheckRecommendTabRedDotNew);
		Utils.RegisterFunc(L, -3, "GetRecommendTabNewReddotKey", _m_GetRecommendTabNewReddotKey);
		Utils.RegisterFunc(L, -3, "ClearRecommendTabRedNew", _m_ClearRecommendTabRedNew);
		Utils.RegisterFunc(L, -3, "IsShopGroupRecommend", _m_IsShopGroupRecommend);
		Utils.RegisterFunc(L, -3, "ReqRecommendShopGoodsList", _m_ReqRecommendShopGoodsList);
		Utils.RegisterFunc(L, -3, "IsFirstEnterRecommendGoodsToday", _m_IsFirstEnterRecommendGoodsToday);
		Utils.RegisterFunc(L, -3, "GetRecommendModuleName", _m_GetRecommendModuleName);
		Utils.RegisterFunc(L, -3, "GetEffectiveSystemUnlockId", _m_GetEffectiveSystemUnlockId);
		Utils.RegisterFunc(L, -3, "GetNonMallSubTabIds", _m_GetNonMallSubTabIds);
		Utils.RegisterFunc(L, -3, "GetSortedShopGoodsIds", _m_GetSortedShopGoodsIds);
		Utils.RegisterFunc(L, -3, "IsShopGoodsDisappeared", _m_IsShopGoodsDisappeared);
		Utils.RegisterFunc(L, -3, "IsShopGoodsShowConditionMet", _m_IsShopGoodsShowConditionMet);
		Utils.RegisterFunc(L, -3, "GetAllActiveNonMallShop", _m_GetAllActiveNonMallShop);
		Utils.RegisterFunc(L, -3, "ReqGetAllNonMallShopGoodsList", _m_ReqGetAllNonMallShopGoodsList);
		Utils.RegisterFunc(L, -3, "SetNonMallUnOpenShopTimer", _m_SetNonMallUnOpenShopTimer);
		Utils.RegisterFunc(L, -3, "GetHomeShopType", _m_GetHomeShopType);
		Utils.RegisterFunc(L, -3, "GetHomeShopShowGoodsList", _m_GetHomeShopShowGoodsList);
		Utils.RegisterFunc(L, -3, "GetShopItemUnLock", _m_GetShopItemUnLock);
		Utils.RegisterFunc(L, -3, "GetShopItemLockActive", _m_GetShopItemLockActive);
		Utils.RegisterFunc(L, -3, "GetShopItemUnLockProcessCondition", _m_GetShopItemUnLockProcessCondition);
		Utils.RegisterFunc(L, -3, "GetShopItemUnLockWords", _m_GetShopItemUnLockWords);
		Utils.RegisterFunc(L, -3, "GetShopItemUnLockProcessConditionId", _m_GetShopItemUnLockProcessConditionId);
		Utils.RegisterFunc(L, -3, "GetShopItemUnLockStaticConditionId", _m_GetShopItemUnLockStaticConditionId);
		Utils.RegisterFunc(L, -3, "GetShopItemUnLockStaticCondition", _m_GetShopItemUnLockStaticCondition);
		Utils.RegisterFunc(L, -3, "GetShopItemCommonCondition", _m_GetShopItemCommonCondition);
		Utils.RegisterFunc(L, -3, "GetShopItemUnlockParam", _m_GetShopItemUnlockParam);
		Utils.RegisterFunc(L, -3, "SetLatestNonMallRefreshAlarm", _m_SetLatestNonMallRefreshAlarm);
		Utils.RegisterFunc(L, -3, "CancelNonMallGoodsAlarm", _m_CancelNonMallGoodsAlarm);
		Utils.RegisterFunc(L, -3, "SetShopTabRefreshTimer", _m_SetShopTabRefreshTimer);
		Utils.RegisterFunc(L, -3, "SetShopLatestTimer", _m_SetShopLatestTimer);
		Utils.RegisterFunc(L, -3, "CancelShopAlarm", _m_CancelShopAlarm);
		Utils.RegisterFunc(L, -3, "SetLatestRefreshAlarm", _m_SetLatestRefreshAlarm);
		Utils.RegisterFunc(L, -3, "SetTimerForLatestAlarm", _m_SetTimerForLatestAlarm);
		Utils.RegisterFunc(L, -3, "CancelGoodsAlarm", _m_CancelGoodsAlarm);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.RegisterFunc(L, -3, "Clear", _m_Clear);
		Utils.RegisterFunc(L, -3, "ClearDataList", _m_ClearDataList);
		Utils.RegisterFunc(L, -2, "IsBrowsedEntrustShop", _g_get_IsBrowsedEntrustShop);
		Utils.RegisterFunc(L, -2, "MainTabIds", _g_get_MainTabIds);
		Utils.RegisterFunc(L, -2, "m_enterMall", _g_get_m_enterMall);
		Utils.RegisterFunc(L, -2, "m_shopModelLoaded", _g_get_m_shopModelLoaded);
		Utils.RegisterFunc(L, -2, "NovicePackInfo", _g_get_NovicePackInfo);
		Utils.RegisterFunc(L, -2, "m_currentRecommendId", _g_get_m_currentRecommendId);
		Utils.RegisterFunc(L, -2, "m_latestShopOpenAlarmTime", _g_get_m_latestShopOpenAlarmTime);
		Utils.RegisterFunc(L, -1, "IsBrowsedEntrustShop", _s_set_IsBrowsedEntrustShop);
		Utils.RegisterFunc(L, -1, "m_enterMall", _s_set_m_enterMall);
		Utils.RegisterFunc(L, -1, "m_shopModelLoaded", _s_set_m_shopModelLoaded);
		Utils.RegisterFunc(L, -1, "m_currentRecommendId", _s_set_m_currentRecommendId);
		Utils.RegisterFunc(L, -1, "m_latestShopOpenAlarmTime", _s_set_m_latestShopOpenAlarmTime);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 10, 1, 1);
		Utils.RegisterFunc(L, -4, "IsTabCanEnter", _m_IsTabCanEnter_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsShopCanEnter", _m_IsShopCanEnter_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetMissingSegments", _m_GetMissingSegments_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsNonMallShopSystemOpen", _m_IsNonMallShopSystemOpen_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsNonMallTabCanEnter", _m_IsNonMallTabCanEnter_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsNonMallShopCanEnter", _m_IsNonMallShopCanEnter_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetStore", _m_GetStore_xlua_st_);
		Utils.RegisterObject(L, translator, -4, "DormShopId", 701);
		Utils.RegisterObject(L, translator, -4, "RecommendGroupId", ShopStore.RecommendGroupId);
		Utils.RegisterFunc(L, -2, "GlobalGmPay", _g_get_GlobalGmPay);
		Utils.RegisterFunc(L, -1, "GlobalGmPay", _s_set_GlobalGmPay);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			if (LuaRef.lua_gettop(L) == 1)
			{
				ShopStore o = new ShopStore();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Shop.ShopStore constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HandleGetGoodsList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			SCPlayerMallGetDiamondGoodsList rsp = (SCPlayerMallGetDiamondGoodsList)objectTranslator.GetObject(L, 2, typeof(SCPlayerMallGetDiamondGoodsList));
			shopStore.HandleGetGoodsList(rsp);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HandleBuyGoods(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			SCPlayerMallBuyDiamondGoods rsp = (SCPlayerMallBuyDiamondGoods)objectTranslator.GetObject(L, 2, typeof(SCPlayerMallBuyDiamondGoods));
			shopStore.HandleBuyGoods(rsp);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HandleBuyPayGoodsInDiamond(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			SCPlayerMallBuyPayGoods rsp = (SCPlayerMallBuyPayGoods)objectTranslator.GetObject(L, 2, typeof(SCPlayerMallBuyPayGoods));
			shopStore.HandleBuyPayGoodsInDiamond(rsp);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CommonShowRewards(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<Rewards>(L, 2))
			{
				Rewards rewards = (Rewards)objectTranslator.GetObject(L, 2, typeof(Rewards));
				shopStore.CommonShowRewards(rewards);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<List<SCPlayerMallBuyDiamondGoods>>(L, 2))
			{
				List<SCPlayerMallBuyDiamondGoods> rewardsData = (List<SCPlayerMallBuyDiamondGoods>)objectTranslator.GetObject(L, 2, typeof(List<SCPlayerMallBuyDiamondGoods>));
				shopStore.CommonShowRewards(rewardsData);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<List<Rewards>>(L, 2) && objectTranslator.Assignable<Action>(L, 3))
			{
				List<Rewards> rewards2 = (List<Rewards>)objectTranslator.GetObject(L, 2, typeof(List<Rewards>));
				Action callback = objectTranslator.GetDelegate<Action>(L, 3);
				shopStore.CommonShowRewards(rewards2, callback);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<List<Rewards>>(L, 2))
			{
				List<Rewards> rewards3 = (List<Rewards>)objectTranslator.GetObject(L, 2, typeof(List<Rewards>));
				shopStore.CommonShowRewards(rewards3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Shop.ShopStore.CommonShowRewards!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShowSingleDressUpObtainDialog(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Action>(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5))
			{
				int itemType = LuaRef.xlua_tointeger(L, 2);
				int itemId = LuaRef.xlua_tointeger(L, 3);
				Action onClose = objectTranslator.GetDelegate<Action>(L, 4);
				bool isShowGo = LuaRef.lua_toboolean(L, 5);
				bool value = shopStore.ShowSingleDressUpObtainDialog(itemType, itemId, onClose, isShowGo);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Action>(L, 4))
			{
				int itemType2 = LuaRef.xlua_tointeger(L, 2);
				int itemId2 = LuaRef.xlua_tointeger(L, 3);
				Action onClose2 = objectTranslator.GetDelegate<Action>(L, 4);
				bool value2 = shopStore.ShowSingleDressUpObtainDialog(itemType2, itemId2, onClose2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				int itemType3 = LuaRef.xlua_tointeger(L, 2);
				int itemId3 = LuaRef.xlua_tointeger(L, 3);
				bool value3 = shopStore.ShowSingleDressUpObtainDialog(itemType3, itemId3);
				LuaRef.lua_pushboolean(L, value3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Shop.ShopStore.ShowSingleDressUpObtainDialog!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShowDressUpObtainDialog(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			List<WorldRewardData> dressUpRewards = (List<WorldRewardData>)objectTranslator.GetObject(L, 2, typeof(List<WorldRewardData>));
			shopStore.ShowDressUpObtainDialog(dressUpRewards);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckShowBattlePassBuyTips(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			List<uint> sdkIdList = (List<uint>)objectTranslator.GetObject(L, 2, typeof(List<uint>));
			shopStore.CheckShowBattlePassBuyTips(sdkIdList);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_BattlePassShowRewards(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			RechargePopupData rsp = (RechargePopupData)objectTranslator.GetObject(L, 2, typeof(RechargePopupData));
			shopStore.BattlePassShowRewards(rsp);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqGetGoodsList(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int shopId = LuaRef.xlua_tointeger(L, 2);
			shopStore.ReqGetGoodsList(shopId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSingleShopGoodsList(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int shopId = LuaRef.xlua_tointeger(L, 2);
			shopStore.GetSingleShopGoodsList(shopId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqGetAllShopGoodsList(IntPtr L)
	{
		try
		{
			((ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ReqGetAllShopGoodsList();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShopBuyGoodsRequest(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && objectTranslator.Assignable<Action>(L, 5))
			{
				int shopId = LuaRef.xlua_tointeger(L, 2);
				int goodsId = LuaRef.xlua_tointeger(L, 3);
				int buyCount = LuaRef.xlua_tointeger(L, 4);
				Action callback = objectTranslator.GetDelegate<Action>(L, 5);
				shopStore.ShopBuyGoodsRequest(shopId, goodsId, buyCount, callback);
				return 0;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				int shopId2 = LuaRef.xlua_tointeger(L, 2);
				int goodsId2 = LuaRef.xlua_tointeger(L, 3);
				int buyCount2 = LuaRef.xlua_tointeger(L, 4);
				shopStore.ShopBuyGoodsRequest(shopId2, goodsId2, buyCount2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Shop.ShopStore.ShopBuyGoodsRequest!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqBuyGoods(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && objectTranslator.Assignable<Action>(L, 5))
			{
				int shopId = LuaRef.xlua_tointeger(L, 2);
				int goodsId = LuaRef.xlua_tointeger(L, 3);
				int buyCount = LuaRef.xlua_tointeger(L, 4);
				Action callback = objectTranslator.GetDelegate<Action>(L, 5);
				shopStore.ReqBuyGoods(shopId, goodsId, buyCount, callback);
				return 0;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				int shopId2 = LuaRef.xlua_tointeger(L, 2);
				int goodsId2 = LuaRef.xlua_tointeger(L, 3);
				int buyCount2 = LuaRef.xlua_tointeger(L, 4);
				shopStore.ReqBuyGoods(shopId2, goodsId2, buyCount2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Shop.ShopStore.ReqBuyGoods!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqPopupRewards(IntPtr L)
	{
		try
		{
			((ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ReqPopupRewards();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ChangeSubTabId(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int subTabId = LuaRef.xlua_tointeger(L, 2);
			shopStore.ChangeSubTabId(subTabId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetMainTabIdNow(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int mainTabIdNow = LuaRef.xlua_tointeger(L, 2);
			shopStore.SetMainTabIdNow(mainTabIdNow);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetShopIdMallTab(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			int shopId = LuaRef.xlua_tointeger(L, 2);
			(int, int) shopIdMallTab = shopStore.GetShopIdMallTab(shopId);
			objectTranslator.Push(L, shopIdMallTab);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_JumpToMallByCheckUIStatus(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int shopId = LuaRef.xlua_tointeger(L, 2);
			bool value = shopStore.JumpToMallByCheckUIStatus(shopId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OpenMallStoreByGoodsId(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int goodsId = LuaRef.xlua_tointeger(L, 2);
			bool value = shopStore.OpenMallStoreByGoodsId(goodsId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OpenMallStoreByGoodsIdThenBuy(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int goodsId = LuaRef.xlua_tointeger(L, 2);
			bool value = shopStore.OpenMallStoreByGoodsIdThenBuy(goodsId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OpenMallStore(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int shopId = LuaRef.xlua_tointeger(L, 2);
			bool value = shopStore.OpenMallStore(shopId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OpenNoneMallStore(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int mainTabId = LuaRef.xlua_tointeger(L, 2);
			int sumTabId = LuaRef.xlua_tointeger(L, 3);
			bool value = shopStore.OpenNoneMallStore(mainTabId, sumTabId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OpenMallStoreWithCB(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			int shopId = LuaRef.xlua_tointeger(L, 2);
			Action callback = objectTranslator.GetDelegate<Action>(L, 3);
			shopStore.OpenMallStoreWithCB(shopId, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_JumpToMallStore(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int shopId = LuaRef.xlua_tointeger(L, 2);
			shopStore.JumpToMallStore(shopId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_JumpToOtherMainTab(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int mainTabId = LuaRef.xlua_tointeger(L, 2);
			int sumTabId = LuaRef.xlua_tointeger(L, 3);
			shopStore.JumpToOtherMainTab(mainTabId, sumTabId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OpenFashionBuyPreviewPage(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<Action>(L, 3))
			{
				int goodsId = LuaRef.xlua_tointeger(L, 2);
				Action callback = objectTranslator.GetDelegate<Action>(L, 3);
				bool value = shopStore.OpenFashionBuyPreviewPage(goodsId, callback);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int goodsId2 = LuaRef.xlua_tointeger(L, 2);
				bool value2 = shopStore.OpenFashionBuyPreviewPage(goodsId2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Shop.ShopStore.OpenFashionBuyPreviewPage!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OpenDormGoodsPage(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<Action>(L, 3))
			{
				int goodsId = LuaRef.xlua_tointeger(L, 2);
				Action callback = objectTranslator.GetDelegate<Action>(L, 3);
				bool value = shopStore.OpenDormGoodsPage(goodsId, callback);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int goodsId2 = LuaRef.xlua_tointeger(L, 2);
				bool value2 = shopStore.OpenDormGoodsPage(goodsId2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Shop.ShopStore.OpenDormGoodsPage!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OpenBuyTipModel(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				int goodsId = LuaRef.xlua_tointeger(L, 2);
				bool purchaseByDiamond = LuaRef.lua_toboolean(L, 3);
				shopStore.OpenBuyTipModel(goodsId, purchaseByDiamond);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int goodsId2 = LuaRef.xlua_tointeger(L, 2);
				shopStore.OpenBuyTipModel(goodsId2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Shop.ShopStore.OpenBuyTipModel!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OpenCommonBuyTipModel(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				int goodsId = LuaRef.xlua_tointeger(L, 2);
				bool soldOutMask = LuaRef.lua_toboolean(L, 3);
				bool lockActive = LuaRef.lua_toboolean(L, 4);
				shopStore.OpenCommonBuyTipModel(goodsId, soldOutMask, lockActive);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				int goodsId2 = LuaRef.xlua_tointeger(L, 2);
				bool soldOutMask2 = LuaRef.lua_toboolean(L, 3);
				shopStore.OpenCommonBuyTipModel(goodsId2, soldOutMask2);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int goodsId3 = LuaRef.xlua_tointeger(L, 2);
				shopStore.OpenCommonBuyTipModel(goodsId3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Shop.ShopStore.OpenCommonBuyTipModel!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OpenCurrencyBuyTipModel(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5))
			{
				int goodsId = LuaRef.xlua_tointeger(L, 2);
				bool soldOutMask = LuaRef.lua_toboolean(L, 3);
				bool lockActive = LuaRef.lua_toboolean(L, 4);
				bool purchaseByDiamond = LuaRef.lua_toboolean(L, 5);
				shopStore.OpenCurrencyBuyTipModel(goodsId, soldOutMask, lockActive, purchaseByDiamond);
				return 0;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				int goodsId2 = LuaRef.xlua_tointeger(L, 2);
				bool soldOutMask2 = LuaRef.lua_toboolean(L, 3);
				bool lockActive2 = LuaRef.lua_toboolean(L, 4);
				shopStore.OpenCurrencyBuyTipModel(goodsId2, soldOutMask2, lockActive2);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				int goodsId3 = LuaRef.xlua_tointeger(L, 2);
				bool soldOutMask3 = LuaRef.lua_toboolean(L, 3);
				shopStore.OpenCurrencyBuyTipModel(goodsId3, soldOutMask3);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int goodsId4 = LuaRef.xlua_tointeger(L, 2);
				shopStore.OpenCurrencyBuyTipModel(goodsId4);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Shop.ShopStore.OpenCurrencyBuyTipModel!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqGetNovicePackReward(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint day = LuaRef.xlua_touint(L, 2);
			shopStore.ReqGetNovicePackReward(day);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsEnoughTiedDiamond(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int consumeNum = LuaRef.xlua_tointeger(L, 2);
			bool value = shopStore.IsEnoughTiedDiamond(consumeNum);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ChangePayToFreeDiamond(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<Action>(L, 3))
			{
				int consumeNum = LuaRef.xlua_tointeger(L, 2);
				Action callback = objectTranslator.GetDelegate<Action>(L, 3);
				shopStore.ChangePayToFreeDiamond(consumeNum, callback);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int consumeNum2 = LuaRef.xlua_tointeger(L, 2);
				shopStore.ChangePayToFreeDiamond(consumeNum2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Shop.ShopStore.ChangePayToFreeDiamond!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegistEntrustShopReddot(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int endTime = LuaRef.xlua_tointeger(L, 2);
			shopStore.RegistEntrustShopReddot(endTime);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetEntrustShopBrowsed(IntPtr L)
	{
		try
		{
			((ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetEntrustShopBrowsed();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetEntrustShopReddotState(IntPtr L)
	{
		try
		{
			bool entrustShopReddotState = ((ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetEntrustShopReddotState();
			LuaRef.lua_pushboolean(L, entrustShopReddotState);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OpenNoneMallBuyTipModel(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				int goodsId = LuaRef.xlua_tointeger(L, 2);
				int slotId = LuaRef.xlua_tointeger(L, 3);
				shopStore.OpenNoneMallBuyTipModel(goodsId, slotId);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int goodsId2 = LuaRef.xlua_tointeger(L, 2);
				shopStore.OpenNoneMallBuyTipModel(goodsId2);
				return 0;
			}
			if (num == 6 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && objectTranslator.Assignable<List<int>>(L, 5) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 6))
			{
				int shopId = LuaRef.xlua_tointeger(L, 2);
				int goodsId3 = LuaRef.xlua_tointeger(L, 3);
				int slotId2 = LuaRef.xlua_tointeger(L, 4);
				List<int> resBarItemTplIdList = (List<int>)objectTranslator.GetObject(L, 5, typeof(List<int>));
				bool isNumSlider = LuaRef.lua_toboolean(L, 6);
				shopStore.OpenNoneMallBuyTipModel(shopId, goodsId3, slotId2, resBarItemTplIdList, isNumSlider);
				return 0;
			}
			if (num == 5 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && objectTranslator.Assignable<List<int>>(L, 5))
			{
				int shopId2 = LuaRef.xlua_tointeger(L, 2);
				int goodsId4 = LuaRef.xlua_tointeger(L, 3);
				int slotId3 = LuaRef.xlua_tointeger(L, 4);
				List<int> resBarItemTplIdList2 = (List<int>)objectTranslator.GetObject(L, 5, typeof(List<int>));
				shopStore.OpenNoneMallBuyTipModel(shopId2, goodsId4, slotId3, resBarItemTplIdList2);
				return 0;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				int shopId3 = LuaRef.xlua_tointeger(L, 2);
				int goodsId5 = LuaRef.xlua_tointeger(L, 3);
				int slotId4 = LuaRef.xlua_tointeger(L, 4);
				shopStore.OpenNoneMallBuyTipModel(shopId3, goodsId5, slotId4);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Shop.ShopStore.OpenNoneMallBuyTipModel!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqBuyNoneMallShopItem(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 7 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 6) && objectTranslator.Assignable<Action>(L, 7))
			{
				int shopId = LuaRef.xlua_tointeger(L, 2);
				int goodsId = LuaRef.xlua_tointeger(L, 3);
				int slotId = LuaRef.xlua_tointeger(L, 4);
				int times = LuaRef.xlua_tointeger(L, 5);
				int sign = LuaRef.xlua_tointeger(L, 6);
				Action callback = objectTranslator.GetDelegate<Action>(L, 7);
				shopStore.ReqBuyNoneMallShopItem(shopId, goodsId, slotId, times, sign, callback);
				return 0;
			}
			if (num == 6 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 6))
			{
				int shopId2 = LuaRef.xlua_tointeger(L, 2);
				int goodsId2 = LuaRef.xlua_tointeger(L, 3);
				int slotId2 = LuaRef.xlua_tointeger(L, 4);
				int times2 = LuaRef.xlua_tointeger(L, 5);
				int sign2 = LuaRef.xlua_tointeger(L, 6);
				shopStore.ReqBuyNoneMallShopItem(shopId2, goodsId2, slotId2, times2, sign2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Shop.ShopStore.ReqBuyNoneMallShopItem!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqListShopItems(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<Action>(L, 3))
			{
				int shopId = LuaRef.xlua_tointeger(L, 2);
				Action callback = objectTranslator.GetDelegate<Action>(L, 3);
				shopStore.ReqListShopItems(shopId, callback);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int shopId2 = LuaRef.xlua_tointeger(L, 2);
				shopStore.ReqListShopItems(shopId2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Shop.ShopStore.ReqListShopItems!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqListShopArrayItems(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<uint[]>(L, 2) && objectTranslator.Assignable<Action>(L, 3))
			{
				uint[] shopIds = (uint[])objectTranslator.GetObject(L, 2, typeof(uint[]));
				Action callback = objectTranslator.GetDelegate<Action>(L, 3);
				shopStore.ReqListShopArrayItems(shopIds, callback);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<uint[]>(L, 2))
			{
				uint[] shopIds2 = (uint[])objectTranslator.GetObject(L, 2, typeof(uint[]));
				shopStore.ReqListShopArrayItems(shopIds2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Shop.ShopStore.ReqListShopArrayItems!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncListShopItems(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			ShopInfo info = (ShopInfo)objectTranslator.GetObject(L, 2, typeof(ShopInfo));
			shopStore.SyncListShopItems(info);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HandleBuyNoneMallShopItem(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			SCShopInfoSync data = (SCShopInfoSync)objectTranslator.GetObject(L, 2, typeof(SCShopInfoSync));
			shopStore.HandleBuyNoneMallShopItem(data);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMallPayGoodsConfig(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			int goodsId = LuaRef.xlua_tointeger(L, 2);
			TDMallPayGoods mallPayGoodsConfig = shopStore.GetMallPayGoodsConfig(goodsId);
			objectTranslator.Push(L, mallPayGoodsConfig);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqPayPurchaseGoodsByDiamond(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && objectTranslator.Assignable<Action>(L, 5))
			{
				int shopId = LuaRef.xlua_tointeger(L, 2);
				int goodsId = LuaRef.xlua_tointeger(L, 3);
				int buyCount = LuaRef.xlua_tointeger(L, 4);
				Action callback = objectTranslator.GetDelegate<Action>(L, 5);
				shopStore.ReqPayPurchaseGoodsByDiamond(shopId, goodsId, buyCount, callback);
				return 0;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				int shopId2 = LuaRef.xlua_tointeger(L, 2);
				int goodsId2 = LuaRef.xlua_tointeger(L, 3);
				int buyCount2 = LuaRef.xlua_tointeger(L, 4);
				shopStore.ReqPayPurchaseGoodsByDiamond(shopId2, goodsId2, buyCount2);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				int shopId3 = LuaRef.xlua_tointeger(L, 2);
				int goodsId3 = LuaRef.xlua_tointeger(L, 3);
				shopStore.ReqPayPurchaseGoodsByDiamond(shopId3, goodsId3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Shop.ShopStore.ReqPayPurchaseGoodsByDiamond!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqGetPurchaseShopGoodsList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<Action>(L, 3))
			{
				int shopId = LuaRef.xlua_tointeger(L, 2);
				Action callback = objectTranslator.GetDelegate<Action>(L, 3);
				shopStore.ReqGetPurchaseShopGoodsList(shopId, callback);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int shopId2 = LuaRef.xlua_tointeger(L, 2);
				shopStore.ReqGetPurchaseShopGoodsList(shopId2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Shop.ShopStore.ReqGetPurchaseShopGoodsList!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqGetPurchaseGoodsInfo(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int payGoodsId = LuaRef.xlua_tointeger(L, 2);
			shopStore.ReqGetPurchaseGoodsInfo(payGoodsId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqGetRechargeDiamondInfo(IntPtr L)
	{
		try
		{
			((ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ReqGetRechargeDiamondInfo();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_BuyPurchaseGoods(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 6 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && objectTranslator.Assignable<Action>(L, 5) && objectTranslator.Assignable<Action>(L, 6))
			{
				int shopId = LuaRef.xlua_tointeger(L, 2);
				int goodsId = LuaRef.xlua_tointeger(L, 3);
				int buycount = LuaRef.xlua_tointeger(L, 4);
				Action sucCallback = objectTranslator.GetDelegate<Action>(L, 5);
				Action failCallBack = objectTranslator.GetDelegate<Action>(L, 6);
				shopStore.BuyPurchaseGoods(shopId, goodsId, buycount, sucCallback, failCallBack);
				return 0;
			}
			if (num == 5 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && objectTranslator.Assignable<Action>(L, 5))
			{
				int shopId2 = LuaRef.xlua_tointeger(L, 2);
				int goodsId2 = LuaRef.xlua_tointeger(L, 3);
				int buycount2 = LuaRef.xlua_tointeger(L, 4);
				Action sucCallback2 = objectTranslator.GetDelegate<Action>(L, 5);
				shopStore.BuyPurchaseGoods(shopId2, goodsId2, buycount2, sucCallback2);
				return 0;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				int shopId3 = LuaRef.xlua_tointeger(L, 2);
				int goodsId3 = LuaRef.xlua_tointeger(L, 3);
				int buycount3 = LuaRef.xlua_tointeger(L, 4);
				shopStore.BuyPurchaseGoods(shopId3, goodsId3, buycount3);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				int shopId4 = LuaRef.xlua_tointeger(L, 2);
				int goodsId4 = LuaRef.xlua_tointeger(L, 3);
				shopStore.BuyPurchaseGoods(shopId4, goodsId4);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Shop.ShopStore.BuyPurchaseGoods!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_BuyNoneMallPurchaseGoods(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 6 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && objectTranslator.Assignable<Action>(L, 5) && objectTranslator.Assignable<Action>(L, 6))
			{
				int purchaseSdkId = LuaRef.xlua_tointeger(L, 2);
				string productName = Lua.lua_tostring(L, 3);
				int buycount = LuaRef.xlua_tointeger(L, 4);
				Action sucCallback = objectTranslator.GetDelegate<Action>(L, 5);
				Action failCallBack = objectTranslator.GetDelegate<Action>(L, 6);
				shopStore.BuyNoneMallPurchaseGoods(purchaseSdkId, productName, buycount, sucCallback, failCallBack);
				return 0;
			}
			if (num == 5 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && objectTranslator.Assignable<Action>(L, 5))
			{
				int purchaseSdkId2 = LuaRef.xlua_tointeger(L, 2);
				string productName2 = Lua.lua_tostring(L, 3);
				int buycount2 = LuaRef.xlua_tointeger(L, 4);
				Action sucCallback2 = objectTranslator.GetDelegate<Action>(L, 5);
				shopStore.BuyNoneMallPurchaseGoods(purchaseSdkId2, productName2, buycount2, sucCallback2);
				return 0;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				int purchaseSdkId3 = LuaRef.xlua_tointeger(L, 2);
				string productName3 = Lua.lua_tostring(L, 3);
				int buycount3 = LuaRef.xlua_tointeger(L, 4);
				shopStore.BuyNoneMallPurchaseGoods(purchaseSdkId3, productName3, buycount3);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING))
			{
				int purchaseSdkId4 = LuaRef.xlua_tointeger(L, 2);
				string productName4 = Lua.lua_tostring(L, 3);
				shopStore.BuyNoneMallPurchaseGoods(purchaseSdkId4, productName4);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Shop.ShopStore.BuyNoneMallPurchaseGoods!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GMTestCreatePayOrderAndPay(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Action>(L, 4))
			{
				int shopId = LuaRef.xlua_tointeger(L, 2);
				int goodsId = LuaRef.xlua_tointeger(L, 3);
				Action callback = objectTranslator.GetDelegate<Action>(L, 4);
				shopStore.GMTestCreatePayOrderAndPay(shopId, goodsId, callback);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				int shopId2 = LuaRef.xlua_tointeger(L, 2);
				int goodsId2 = LuaRef.xlua_tointeger(L, 3);
				shopStore.GMTestCreatePayOrderAndPay(shopId2, goodsId2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Shop.ShopStore.GMTestCreatePayOrderAndPay!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqSetReddotStatus(IntPtr L)
	{
		try
		{
			((ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ReqSetReddotStatus();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqReddotStatus(IntPtr L)
	{
		try
		{
			((ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ReqReddotStatus();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HandleMallReddotInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			MallReddotInfo rsp = (MallReddotInfo)objectTranslator.GetObject(L, 2, typeof(MallReddotInfo));
			shopStore.HandleMallReddotInfo(rsp);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_MarkTabReddotStatus(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			switch (LuaRef.lua_gettop(L))
			{
			case 1:
				shopStore.MarkTabReddotStatus();
				return 0;
			case 2:
				if (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
				{
					int shopId = LuaRef.xlua_tointeger(L, 2);
					shopStore.MarkTabReddotStatus(shopId);
					return 0;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Shop.ShopStore.MarkTabReddotStatus!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckRedTipTreeRegisterStatus(IntPtr L)
	{
		try
		{
			((ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CheckRedTipTreeRegisterStatus();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterRedTipStatus(IntPtr L)
	{
		try
		{
			((ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RegisterRedTipStatus();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMainTabReddotKey(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int mallGroupId = LuaRef.xlua_tointeger(L, 2);
			string mainTabReddotKey = shopStore.GetMainTabReddotKey(mallGroupId);
			Lua.lua_pushstring(L, mainTabReddotKey);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSumTabReddotKey(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int shopId = LuaRef.xlua_tointeger(L, 2);
			string sumTabReddotKey = shopStore.GetSumTabReddotKey(shopId);
			Lua.lua_pushstring(L, sumTabReddotKey);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetShopReddotStatus(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int shopId = LuaRef.xlua_tointeger(L, 2);
				bool shopReddotStatus = shopStore.GetShopReddotStatus(shopId);
				LuaRef.lua_pushboolean(L, shopReddotStatus);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<RedDotNode>(L, 2))
			{
				RedDotNode node = (RedDotNode)objectTranslator.GetObject(L, 2, typeof(RedDotNode));
				bool shopReddotStatus2 = shopStore.GetShopReddotStatus(node);
				LuaRef.lua_pushboolean(L, shopReddotStatus2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Shop.ShopStore.GetShopReddotStatus!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsMallGoodsReddotEligible(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int shopId = LuaRef.xlua_tointeger(L, 2);
			int goodsId = LuaRef.xlua_tointeger(L, 3);
			bool value = shopStore.IsMallGoodsReddotEligible(shopId, goodsId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsFreeLimitedMallReddotGoods(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int goodsId = LuaRef.xlua_tointeger(L, 2);
			bool value = shopStore.IsFreeLimitedMallReddotGoods(goodsId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetServerReddotStatus(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int goodsId = LuaRef.xlua_tointeger(L, 2);
			int serverReddotStatus = shopStore.GetServerReddotStatus(goodsId);
			LuaRef.xlua_pushinteger(L, serverReddotStatus);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsGoodsNeedShowReddot(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int goodsId = LuaRef.xlua_tointeger(L, 2);
			bool value = shopStore.IsGoodsNeedShowReddot(goodsId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsShopGroupNeedShowReddot(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int shopGroupId = LuaRef.xlua_tointeger(L, 2);
			bool value = shopStore.IsShopGroupNeedShowReddot(shopGroupId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsShopNeedShowReddot(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int shopId = LuaRef.xlua_tointeger(L, 2);
			bool value = shopStore.IsShopNeedShowReddot(shopId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetReddotStatus(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int goodsId = LuaRef.xlua_tointeger(L, 2);
			bool reddotStatus = shopStore.GetReddotStatus(goodsId);
			LuaRef.lua_pushboolean(L, reddotStatus);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetReddotStatus(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int goodsId = LuaRef.xlua_tointeger(L, 2);
			int status = LuaRef.xlua_tointeger(L, 3);
			shopStore.SetReddotStatus(goodsId, status);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CalculateReddotRightStatus(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				int goodsId = LuaRef.xlua_tointeger(L, 2);
				int oldStatus = LuaRef.xlua_tointeger(L, 3);
				int value = shopStore.CalculateReddotRightStatus(goodsId, oldStatus, 0uL);
				LuaRef.xlua_pushinteger(L, value);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int goodsId2 = LuaRef.xlua_tointeger(L, 2);
				int value2 = shopStore.CalculateReddotRightStatus(goodsId2, 0, 0uL);
				LuaRef.xlua_pushinteger(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Shop.ShopStore.CalculateReddotRightStatus!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetGoodsSDKProductInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			int goodsId = LuaRef.xlua_tointeger(L, 2);
			MJSDKProductInfo goodsSDKProductInfo = shopStore.GetGoodsSDKProductInfo(goodsId);
			objectTranslator.Push(L, goodsSDKProductInfo);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetNonMallGoodsSDKProductInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			int purchaseSdkId = LuaRef.xlua_tointeger(L, 2);
			MJSDKProductInfo nonMallGoodsSDKProductInfo = shopStore.GetNonMallGoodsSDKProductInfo(purchaseSdkId);
			objectTranslator.Push(L, nonMallGoodsSDKProductInfo);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSDKProductInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			List<int> goodsIdList = (List<int>)objectTranslator.GetObject(L, 2, typeof(List<int>));
			Action<List<MJSDKProductInfo>> callback = objectTranslator.GetDelegate<Action<List<MJSDKProductInfo>>>(L, 3);
			shopStore.GetSDKProductInfo(goodsIdList, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetNoneMallSDKProductInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			List<int> purchaseSdkIdList = (List<int>)objectTranslator.GetObject(L, 2, typeof(List<int>));
			Action<List<MJSDKProductInfo>> callback = objectTranslator.GetDelegate<Action<List<MJSDKProductInfo>>>(L, 3);
			shopStore.GetNoneMallSDKProductInfo(purchaseSdkIdList, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckMallListHaveNullSDKInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			List<int> goodsList = (List<int>)objectTranslator.GetObject(L, 2, typeof(List<int>));
			bool value = shopStore.CheckMallListHaveNullSDKInfo(goodsList);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckNoneMallListHaveNullSDKInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			List<int> purchaseSdkIdList = (List<int>)objectTranslator.GetObject(L, 2, typeof(List<int>));
			bool value = shopStore.CheckNoneMallListHaveNullSDKInfo(purchaseSdkIdList);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPurchaseProductInfoList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			int shopId = LuaRef.xlua_tointeger(L, 2);
			Action<List<MJSDKProductInfo>> callback = objectTranslator.GetDelegate<Action<List<MJSDKProductInfo>>>(L, 3);
			shopStore.GetPurchaseProductInfoList(shopId, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetGoodsPurchaseProductInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			int goodsId = LuaRef.xlua_tointeger(L, 2);
			Action<List<MJSDKProductInfo>> callback = objectTranslator.GetDelegate<Action<List<MJSDKProductInfo>>>(L, 3);
			shopStore.GetGoodsPurchaseProductInfo(goodsId, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetFullSDKInfoLoginIn(IntPtr L)
	{
		try
		{
			((ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetFullSDKInfoLoginIn();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CancelSetFullSDKReqTimer(IntPtr L)
	{
		try
		{
			((ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CancelSetFullSDKReqTimer();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HandleShopGoodsTipSync(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			SCShopGoodsTipSync rsp = (SCShopGoodsTipSync)objectTranslator.GetObject(L, 2, typeof(SCShopGoodsTipSync));
			shopStore.HandleShopGoodsTipSync(rsp);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_MarkShopTabReddotStatus(IntPtr L)
	{
		try
		{
			((ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).MarkShopTabReddotStatus();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqShopGoodsTip(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int shopId = LuaRef.xlua_tointeger(L, 2);
			int slotId = LuaRef.xlua_tointeger(L, 3);
			int goodsId = LuaRef.xlua_tointeger(L, 4);
			shopStore.ReqShopGoodsTip(shopId, slotId, goodsId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsShopGoodsTipRead(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint slotId = LuaRef.xlua_touint(L, 2);
			bool value = shopStore.IsShopGoodsTipRead(slotId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsNonMallShopNeedShowReddot(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int shopId = LuaRef.xlua_tointeger(L, 2);
			bool value = shopStore.IsNonMallShopNeedShowReddot(shopId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsNonMallGoodsNeedShowReddot(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int goodsId = LuaRef.xlua_tointeger(L, 2);
			bool value = shopStore.IsNonMallGoodsNeedShowReddot(goodsId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetNonMallShopReddotStatus(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int shopId = LuaRef.xlua_tointeger(L, 2);
			bool nonMallShopReddotStatus = shopStore.GetNonMallShopReddotStatus(shopId);
			LuaRef.lua_pushboolean(L, nonMallShopReddotStatus);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsNonMallGoodsReddotEligible(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int shopId = LuaRef.xlua_tointeger(L, 2);
			int goodsId = LuaRef.xlua_tointeger(L, 3);
			bool value = shopStore.IsNonMallGoodsReddotEligible(shopId, goodsId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsFreeLimitedNonMallReddotGoods(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int goodsId = LuaRef.xlua_tointeger(L, 2);
			bool value = shopStore.IsFreeLimitedNonMallReddotGoods(goodsId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetNonMallShopReddotStatusCallback(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			RedDotNode node = (RedDotNode)objectTranslator.GetObject(L, 2, typeof(RedDotNode));
			bool nonMallShopReddotStatusCallback = shopStore.GetNonMallShopReddotStatusCallback(node);
			LuaRef.lua_pushboolean(L, nonMallShopReddotStatusCallback);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterShopRedTipStatus(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			int shopId = LuaRef.xlua_tointeger(L, 2);
			RedDotNode parentNode = (RedDotNode)objectTranslator.GetObject(L, 3, typeof(RedDotNode));
			shopStore.RegisterShopRedTipStatus(shopId, parentNode);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetShopReddotKey(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int shopId = LuaRef.xlua_tointeger(L, 2);
			string shopReddotKey = shopStore.GetShopReddotKey(shopId);
			Lua.lua_pushstring(L, shopReddotKey);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetShopGoodsReddotKey(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int shopId = LuaRef.xlua_tointeger(L, 2);
			int goodsId = LuaRef.xlua_tointeger(L, 3);
			string shopGoodsReddotKey = shopStore.GetShopGoodsReddotKey(shopId, goodsId);
			Lua.lua_pushstring(L, shopGoodsReddotKey);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetShopGoodsReddotStatus(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				int shopId = LuaRef.xlua_tointeger(L, 2);
				int goodsId = LuaRef.xlua_tointeger(L, 3);
				bool shopGoodsReddotStatus = shopStore.GetShopGoodsReddotStatus(shopId, goodsId);
				LuaRef.lua_pushboolean(L, shopGoodsReddotStatus);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<RedDotNode>(L, 2))
			{
				RedDotNode node = (RedDotNode)objectTranslator.GetObject(L, 2, typeof(RedDotNode));
				bool shopGoodsReddotStatus2 = shopStore.GetShopGoodsReddotStatus(node);
				LuaRef.lua_pushboolean(L, shopGoodsReddotStatus2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Shop.ShopStore.GetShopGoodsReddotStatus!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterShopRedExternal(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			List<ShopInfo> shopList = (List<ShopInfo>)objectTranslator.GetObject(L, 2, typeof(List<ShopInfo>));
			shopStore.RegisterShopRedExternal(shopList);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearShopReddotData(IntPtr L)
	{
		try
		{
			((ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearShopReddotData();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetClickGiftTimeCount(IntPtr L)
	{
		try
		{
			int clickGiftTimeCount = ((ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetClickGiftTimeCount();
			LuaRef.xlua_pushinteger(L, clickGiftTimeCount);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EnterMallStaticPoint(IntPtr L)
	{
		try
		{
			((ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).EnterMallStaticPoint();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ChangeMallShopIdStaticPoint(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int prevShopId = LuaRef.xlua_tointeger(L, 2);
			int nextShopId = LuaRef.xlua_tointeger(L, 3);
			shopStore.ChangeMallShopIdStaticPoint(prevShopId, nextShopId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClickMallGiftStaticPoint(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int goodsId = LuaRef.xlua_tointeger(L, 2);
			shopStore.ClickMallGiftStaticPoint(goodsId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetClickNoneMallGiftTimeCount(IntPtr L)
	{
		try
		{
			int clickNoneMallGiftTimeCount = ((ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetClickNoneMallGiftTimeCount();
			LuaRef.xlua_pushinteger(L, clickNoneMallGiftTimeCount);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EnterNoneMallStaticPoint(IntPtr L)
	{
		try
		{
			((ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).EnterNoneMallStaticPoint();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ChangeNoneMallShopIdStaticPoint(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5))
			{
				int prevShopId = LuaRef.xlua_tointeger(L, 2);
				int nextShopId = LuaRef.xlua_tointeger(L, 3);
				int prevTab = LuaRef.xlua_tointeger(L, 4);
				int nextTab = LuaRef.xlua_tointeger(L, 5);
				shopStore.ChangeNoneMallShopIdStaticPoint(prevShopId, nextShopId, prevTab, nextTab);
				return 0;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				int prevShopId2 = LuaRef.xlua_tointeger(L, 2);
				int nextShopId2 = LuaRef.xlua_tointeger(L, 3);
				int prevTab2 = LuaRef.xlua_tointeger(L, 4);
				shopStore.ChangeNoneMallShopIdStaticPoint(prevShopId2, nextShopId2, prevTab2);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				int prevShopId3 = LuaRef.xlua_tointeger(L, 2);
				int nextShopId3 = LuaRef.xlua_tointeger(L, 3);
				shopStore.ChangeNoneMallShopIdStaticPoint(prevShopId3, nextShopId3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Shop.ShopStore.ChangeNoneMallShopIdStaticPoint!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClickNoneMallGiftStaticPoint(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int goodsId = LuaRef.xlua_tointeger(L, 2);
			shopStore.ClickNoneMallGiftStaticPoint(goodsId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EnterMonthlyCardStaticPoint(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				int prevTab = LuaRef.xlua_tointeger(L, 2);
				int prevShopId = LuaRef.xlua_tointeger(L, 3);
				shopStore.EnterMonthlyCardStaticPoint(prevTab, prevShopId);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int prevTab2 = LuaRef.xlua_tointeger(L, 2);
				shopStore.EnterMonthlyCardStaticPoint(prevTab2);
				return 0;
			}
			if (num == 1)
			{
				shopStore.EnterMonthlyCardStaticPoint();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Shop.ShopStore.EnterMonthlyCardStaticPoint!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EnterPassportStaticPoint(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				int prevTab = LuaRef.xlua_tointeger(L, 2);
				int prevShopId = LuaRef.xlua_tointeger(L, 3);
				shopStore.EnterPassportStaticPoint(prevTab, prevShopId);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int prevTab2 = LuaRef.xlua_tointeger(L, 2);
				shopStore.EnterPassportStaticPoint(prevTab2);
				return 0;
			}
			if (num == 1)
			{
				shopStore.EnterPassportStaticPoint();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Shop.ShopStore.EnterPassportStaticPoint!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EnterDormShopIdStaticPoint(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int shopId = LuaRef.xlua_tointeger(L, 2);
			shopStore.EnterDormShopIdStaticPoint(shopId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RechargeClickStaticPoint(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int goodsId = LuaRef.xlua_tointeger(L, 2);
			shopStore.RechargeClickStaticPoint(goodsId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RechargeClickStaticPointBySDKId(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int sdkId = LuaRef.xlua_tointeger(L, 2);
			shopStore.RechargeClickStaticPointBySDKId(sdkId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ERechargeStartStaticPoint(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int goodsId = LuaRef.xlua_tointeger(L, 2);
			string gameorder = Lua.lua_tostring(L, 3);
			shopStore.ERechargeStartStaticPoint(goodsId, gameorder);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ERechargeStartStaticPointBySDKId(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int sdkId = LuaRef.xlua_tointeger(L, 2);
			string gameorder = Lua.lua_tostring(L, 3);
			shopStore.ERechargeStartStaticPointBySDKId(sdkId, gameorder);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ERechargeReceiveStaticPoint(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string gameorder = Lua.lua_tostring(L, 2);
			shopStore.ERechargeReceiveStaticPoint(gameorder);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ERechargeDeliverStaticPoint(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string gameorder = Lua.lua_tostring(L, 2);
			shopStore.ERechargeDeliverStaticPoint(gameorder);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShopRecommendJumpClickStaticPoint(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int shopRecommendId = LuaRef.xlua_tointeger(L, 2);
			shopStore.ShopRecommendJumpClickStaticPoint(shopRecommendId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HandleNovicePackSync(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			NovicePackInfo info = (NovicePackInfo)objectTranslator.GetObject(L, 2, typeof(NovicePackInfo));
			shopStore.HandleNovicePackSync(info);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsShopMall(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int shopId = LuaRef.xlua_tointeger(L, 2);
			bool value = shopStore.IsShopMall(shopId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsGoodsMall(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int goodsId = LuaRef.xlua_tointeger(L, 2);
			bool value = shopStore.IsGoodsMall(goodsId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsShopGroupMall(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int shopGroupId = LuaRef.xlua_tointeger(L, 2);
			bool value = shopStore.IsShopGroupMall(shopGroupId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSubTabIds(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			int shopGroupId = LuaRef.xlua_tointeger(L, 2);
			List<int> subTabIds = shopStore.GetSubTabIds(shopGroupId);
			objectTranslator.Push(L, subTabIds);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRemoveShelveSoldSubTabIds(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			int shopGroupId = LuaRef.xlua_tointeger(L, 2);
			List<int> removeShelveSoldSubTabIds = shopStore.GetRemoveShelveSoldSubTabIds(shopGroupId);
			objectTranslator.Push(L, removeShelveSoldSubTabIds);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMainTabIndex(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int shopGroupId = LuaRef.xlua_tointeger(L, 2);
			int mainTabIndex = shopStore.GetMainTabIndex(shopGroupId);
			LuaRef.xlua_pushinteger(L, mainTabIndex);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSubTabIndex(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int mainTabId = LuaRef.xlua_tointeger(L, 2);
			int subTabIndex = shopStore.GetSubTabIndex(mainTabId);
			LuaRef.xlua_pushinteger(L, subTabIndex);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMainTabIndexNow(IntPtr L)
	{
		try
		{
			int mainTabIndexNow = ((ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetMainTabIndexNow();
			LuaRef.xlua_pushinteger(L, mainTabIndexNow);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetShopGroup(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			int shopGroupId = LuaRef.xlua_tointeger(L, 2);
			TDMallShopGroup shopGroup = shopStore.GetShopGroup(shopGroupId);
			objectTranslator.Push(L, shopGroup);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetShop(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			int shopId = LuaRef.xlua_tointeger(L, 2);
			TDMallShop shop = shopStore.GetShop(shopId);
			objectTranslator.Push(L, shop);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetGoods(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			int goodsId = LuaRef.xlua_tointeger(L, 2);
			TDMallGoods goods = shopStore.GetGoods(goodsId);
			objectTranslator.Push(L, goods);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetGoodLeftBuyTime(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int goodId = LuaRef.xlua_tointeger(L, 2);
			int goodLeftBuyTime = shopStore.GetGoodLeftBuyTime(goodId);
			LuaRef.xlua_pushinteger(L, goodLeftBuyTime);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllActiveMallShop(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<int> allActiveMallShop = ((ShopStore)objectTranslator.FastGetCSObj(L, 1)).GetAllActiveMallShop();
			objectTranslator.Push(L, allActiveMallShop);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqMallInitInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EWorldEvent v);
			VarList args = (VarList)objectTranslator.GetObject(L, 3, typeof(VarList));
			shopStore.ReqMallInitInfo(v, args);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FullReqGameServerInfo(IntPtr L)
	{
		try
		{
			((ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).FullReqGameServerInfo();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshMainTab(IntPtr L)
	{
		try
		{
			((ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RefreshMainTab();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsTabCanEnter_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = ShopStore.IsTabCanEnter(LuaRef.xlua_tointeger(L, 1));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckAndGetFirstCanEnterShopInMainTab(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			int shopGroupId = LuaRef.xlua_tointeger(L, 2);
			List<int> shopIdList = (List<int>)objectTranslator.GetObject(L, 3, typeof(List<int>));
			int curIndexId = LuaRef.xlua_tointeger(L, 4);
			int value = shopStore.CheckAndGetFirstCanEnterShopInMainTab(shopGroupId, shopIdList, curIndexId);
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShowTabCantEnterTip(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int shopGroupId = LuaRef.xlua_tointeger(L, 2);
			shopStore.ShowTabCantEnterTip(shopGroupId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsShopCanEnter_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = ShopStore.IsShopCanEnter(LuaRef.xlua_tointeger(L, 1));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSortedGoodsIdsByOrderAndId(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			int shopId = LuaRef.xlua_tointeger(L, 2);
			List<int> sortedGoodsIdsByOrderAndId = shopStore.GetSortedGoodsIdsByOrderAndId(shopId);
			objectTranslator.Push(L, sortedGoodsIdsByOrderAndId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckGiftPackageCanShow(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int goodsId = LuaRef.xlua_tointeger(L, 2);
			bool value = shopStore.CheckGiftPackageCanShow(goodsId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetGoodsListByShopId(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			int shopId = LuaRef.xlua_tointeger(L, 2);
			List<PlayerMallGoods> goodsListByShopId = shopStore.GetGoodsListByShopId(shopId);
			objectTranslator.Push(L, goodsListByShopId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSingleGoodsInfoByParams(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			int shopId = LuaRef.xlua_tointeger(L, 2);
			int goodId = LuaRef.xlua_tointeger(L, 3);
			PlayerMallGoods singleGoodsInfoByParams = shopStore.GetSingleGoodsInfoByParams(shopId, goodId);
			objectTranslator.Push(L, singleGoodsInfoByParams);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetShopFullGoodsList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			int shopId = LuaRef.xlua_tointeger(L, 2);
			List<int> shopFullGoodsList = shopStore.GetShopFullGoodsList(shopId);
			objectTranslator.Push(L, shopFullGoodsList);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetShopGoodsList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			int shopId = LuaRef.xlua_tointeger(L, 2);
			List<int> shopGoodsList = shopStore.GetShopGoodsList(shopId);
			objectTranslator.Push(L, shopGoodsList);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshGoodsAfterBought(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			SCPlayerMallBuyDiamondGoods rsp = (SCPlayerMallBuyDiamondGoods)objectTranslator.GetObject(L, 2, typeof(SCPlayerMallBuyDiamondGoods));
			Action callback = objectTranslator.GetDelegate<Action>(L, 3);
			shopStore.RefreshGoodsAfterBought(rsp, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsShopStillOnline(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int shopId = LuaRef.xlua_tointeger(L, 2);
			bool value = shopStore.IsShopStillOnline(shopId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsGoodsStillOnline(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int goodsId = LuaRef.xlua_tointeger(L, 2);
			bool value = shopStore.IsGoodsStillOnline(goodsId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsGoodsDisappeared(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int shopId = LuaRef.xlua_tointeger(L, 2);
			int goodsId = LuaRef.xlua_tointeger(L, 3);
			bool value = shopStore.IsGoodsDisappeared(shopId, goodsId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetGoodsEndtime(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int goodsId = LuaRef.xlua_tointeger(L, 2);
			ulong goodsEndtime = shopStore.GetGoodsEndtime(goodsId);
			LuaRef.lua_pushuint64(L, goodsEndtime);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetGoodsResetTime(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int goodsId = LuaRef.xlua_tointeger(L, 2);
			ulong goodsResetTime = shopStore.GetGoodsResetTime(goodsId);
			LuaRef.lua_pushuint64(L, goodsResetTime);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetGoodsLatestTime(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			int goodsId = LuaRef.xlua_tointeger(L, 2);
			(ulong, bool) goodsLatestTime = shopStore.GetGoodsLatestTime(goodsId);
			objectTranslator.Push(L, goodsLatestTime);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetOriginalGoodsEndTime(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int goodsId = LuaRef.xlua_tointeger(L, 2);
			ulong originalGoodsEndTime = shopStore.GetOriginalGoodsEndTime(goodsId);
			LuaRef.lua_pushuint64(L, originalGoodsEndTime);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsHaveNotGainSpecialItem(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			string item = Lua.lua_tostring(L, 2);
			(bool, int) tuple = shopStore.IsHaveNotGainSpecialItem(item);
			objectTranslator.Push(L, tuple);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetGoodsStockNum(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int shopId = LuaRef.xlua_tointeger(L, 2);
			int goodsId = LuaRef.xlua_tointeger(L, 3);
			int goodsStockNum = shopStore.GetGoodsStockNum(shopId, goodsId);
			LuaRef.xlua_pushinteger(L, goodsStockNum);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetGoodsFullStock(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int goodsId = LuaRef.xlua_tointeger(L, 2);
			int goodsFullStock = shopStore.GetGoodsFullStock(goodsId);
			LuaRef.xlua_pushinteger(L, goodsFullStock);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetGoodsHaveAnyStockNum(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int shopId = LuaRef.xlua_tointeger(L, 2);
			int goodsId = LuaRef.xlua_tointeger(L, 3);
			bool goodsHaveAnyStockNum = shopStore.GetGoodsHaveAnyStockNum(shopId, goodsId);
			LuaRef.lua_pushboolean(L, goodsHaveAnyStockNum);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetGoodsStatus(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int shopId = LuaRef.xlua_tointeger(L, 2);
			int goodsId = LuaRef.xlua_tointeger(L, 3);
			int goodsStatus = shopStore.GetGoodsStatus(shopId, goodsId);
			LuaRef.xlua_pushinteger(L, goodsStatus);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetKiboFashionGoodsBuyStatus(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int petSkinId = LuaRef.xlua_tointeger(L, 2);
			bool kiboFashionGoodsBuyStatus = shopStore.GetKiboFashionGoodsBuyStatus(petSkinId);
			LuaRef.lua_pushboolean(L, kiboFashionGoodsBuyStatus);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsLoginGiftPackShopOnShelf(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			NovicePackInfo info = (NovicePackInfo)objectTranslator.GetObject(L, 2, typeof(NovicePackInfo));
			bool value = shopStore.IsLoginGiftPackShopOnShelf(info);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetFashionQualityColor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			string item = Lua.lua_tostring(L, 2);
			Color fashionQualityColor = shopStore.GetFashionQualityColor(item);
			objectTranslator.PushUnityEngineColor(L, fashionQualityColor);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckHeroMaxStar(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			int itemType = LuaRef.xlua_tointeger(L, 2);
			int itemId = LuaRef.xlua_tointeger(L, 3);
			(bool, string) tuple = shopStore.CheckHeroMaxStar(itemType, itemId);
			objectTranslator.Push(L, tuple);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckDormGoodsRedDotNew(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int goodsId = LuaRef.xlua_tointeger(L, 2);
			bool value = shopStore.CheckDormGoodsRedDotNew(goodsId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetShopDormGoodsNewReddotKey(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int goodsId = LuaRef.xlua_tointeger(L, 2);
			string shopDormGoodsNewReddotKey = shopStore.GetShopDormGoodsNewReddotKey(goodsId);
			Lua.lua_pushstring(L, shopDormGoodsNewReddotKey);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckShopDormGoodsNewRedDot(IntPtr L)
	{
		try
		{
			bool value = ((ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CheckShopDormGoodsNewRedDot();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearDormGoodsRedNew(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int goodsId = LuaRef.xlua_tointeger(L, 2);
			shopStore.ClearDormGoodsRedNew(goodsId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetDormHeroGoods(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			int shopId = LuaRef.xlua_tointeger(L, 2);
			Dictionary<int, int> dormHeroGoods = shopStore.GetDormHeroGoods(shopId);
			objectTranslator.Push(L, dormHeroGoods);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetGoodsUnLock(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int shopId = LuaRef.xlua_tointeger(L, 2);
			int goodsId = LuaRef.xlua_tointeger(L, 3);
			bool goodsUnLock = shopStore.GetGoodsUnLock(shopId, goodsId);
			LuaRef.lua_pushboolean(L, goodsUnLock);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetGoodsUnLockProcessCondition(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int shopId = LuaRef.xlua_tointeger(L, 2);
			int goodsId = LuaRef.xlua_tointeger(L, 3);
			bool goodsUnLockProcessCondition = shopStore.GetGoodsUnLockProcessCondition(shopId, goodsId);
			LuaRef.lua_pushboolean(L, goodsUnLockProcessCondition);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetGoodsUnLockWords(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int goodsId = LuaRef.xlua_tointeger(L, 2);
			string goodsUnLockWords = shopStore.GetGoodsUnLockWords(goodsId);
			Lua.lua_pushstring(L, goodsUnLockWords);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetGoodsUnLockProcessConditionId(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			int shopId = LuaRef.xlua_tointeger(L, 2);
			int goodsId = LuaRef.xlua_tointeger(L, 3);
			List<int> goodsUnLockProcessConditionId = shopStore.GetGoodsUnLockProcessConditionId(shopId, goodsId);
			objectTranslator.Push(L, goodsUnLockProcessConditionId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetGoodsUnLockStaticConditionId(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			int shopId = LuaRef.xlua_tointeger(L, 2);
			int goodsId = LuaRef.xlua_tointeger(L, 3);
			List<int> goodsUnLockStaticConditionId = shopStore.GetGoodsUnLockStaticConditionId(shopId, goodsId);
			objectTranslator.Push(L, goodsUnLockStaticConditionId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetGoodsUnLockStaticCondition(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int shopId = LuaRef.xlua_tointeger(L, 2);
			int goodsId = LuaRef.xlua_tointeger(L, 3);
			bool goodsUnLockStaticCondition = shopStore.GetGoodsUnLockStaticCondition(shopId, goodsId);
			LuaRef.lua_pushboolean(L, goodsUnLockStaticCondition);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetGoodsCommonCondition(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int goodsId = LuaRef.xlua_tointeger(L, 2);
			string goodsCommonCondition = shopStore.GetGoodsCommonCondition(goodsId);
			Lua.lua_pushstring(L, goodsCommonCondition);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetGoodsUnlockParam(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			int goodsId = LuaRef.xlua_tointeger(L, 2);
			List<int> goodsUnlockParam = shopStore.GetGoodsUnlockParam(goodsId);
			objectTranslator.Push(L, goodsUnlockParam);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetConditionIndexId(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string input = Lua.lua_tostring(L, 2);
			int num = LuaRef.xlua_tointeger(L, 3);
			int conditionIndexId = shopStore.GetConditionIndexId(input, num);
			LuaRef.xlua_pushinteger(L, conditionIndexId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMissingSegments_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			string input = Lua.lua_tostring(L, 1);
			IEnumerable<uint> existingIds = (IEnumerable<uint>)objectTranslator.GetObject(L, 2, typeof(IEnumerable<uint>));
			List<List<int>> missingSegments = ShopStore.GetMissingSegments(input, existingIds);
			objectTranslator.Push(L, missingSegments);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetNormalGoods(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			int goodsId = LuaRef.xlua_tointeger(L, 2);
			TDGoods normalGoods = shopStore.GetNormalGoods(goodsId);
			objectTranslator.Push(L, normalGoods);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckShopItemBuyStatusAndTip(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int shopId = LuaRef.xlua_tointeger(L, 2);
			int goodsId = LuaRef.xlua_tointeger(L, 3);
			bool value = shopStore.CheckShopItemBuyStatusAndTip(shopId, goodsId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetShopItemStatus(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int shopId = LuaRef.xlua_tointeger(L, 2);
			int goodsId = LuaRef.xlua_tointeger(L, 3);
			int shopItemStatus = shopStore.GetShopItemStatus(shopId, goodsId);
			LuaRef.xlua_pushinteger(L, shopItemStatus);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsShopUnLock(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int shopId = LuaRef.xlua_tointeger(L, 2);
			bool value = shopStore.IsShopUnLock(shopId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetShopItemHaveAnyStockNum(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int shopId = LuaRef.xlua_tointeger(L, 2);
			int goodsId = LuaRef.xlua_tointeger(L, 3);
			bool shopItemHaveAnyStockNum = shopStore.GetShopItemHaveAnyStockNum(shopId, goodsId);
			LuaRef.lua_pushboolean(L, shopItemHaveAnyStockNum);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetShopItemFullStock(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int goodsId = LuaRef.xlua_tointeger(L, 2);
			int shopItemFullStock = shopStore.GetShopItemFullStock(goodsId);
			LuaRef.xlua_pushinteger(L, shopItemFullStock);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetShopItemStockNum(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int shopId = LuaRef.xlua_tointeger(L, 2);
			int goodsId = LuaRef.xlua_tointeger(L, 3);
			int shopItemStockNum = shopStore.GetShopItemStockNum(shopId, goodsId);
			LuaRef.xlua_pushinteger(L, shopItemStockNum);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsShopItemStillOnline(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int shopId = LuaRef.xlua_tointeger(L, 2);
			int goodsId = LuaRef.xlua_tointeger(L, 3);
			bool value = shopStore.IsShopItemStillOnline(shopId, goodsId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSingleShopItem(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			int shopId = LuaRef.xlua_tointeger(L, 2);
			int goodId = LuaRef.xlua_tointeger(L, 3);
			ShopItem singleShopItem = shopStore.GetSingleShopItem(shopId, goodId);
			objectTranslator.Push(L, singleShopItem);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSingleShopItemBySlotId(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			int shopId = LuaRef.xlua_tointeger(L, 2);
			uint slotId = LuaRef.xlua_touint(L, 3);
			ShopItem singleShopItemBySlotId = shopStore.GetSingleShopItemBySlotId(shopId, slotId);
			objectTranslator.Push(L, singleShopItemBySlotId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetShopItemEndTime(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int shopId = LuaRef.xlua_tointeger(L, 2);
			int goodsId = LuaRef.xlua_tointeger(L, 3);
			ulong shopItemEndTime = shopStore.GetShopItemEndTime(shopId, goodsId);
			LuaRef.lua_pushuint64(L, shopItemEndTime);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetShopItemDeadTime(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int shopId = LuaRef.xlua_tointeger(L, 2);
			int goodsId = LuaRef.xlua_tointeger(L, 3);
			ulong shopItemDeadTime = shopStore.GetShopItemDeadTime(shopId, goodsId);
			LuaRef.lua_pushuint64(L, shopItemDeadTime);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetShopItemSlotId(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int shopId = LuaRef.xlua_tointeger(L, 2);
			int goodsId = LuaRef.xlua_tointeger(L, 3);
			uint shopItemSlotId = shopStore.GetShopItemSlotId(shopId, goodsId);
			LuaRef.xlua_pushuint(L, shopItemSlotId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetShopEndTime(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int shopId = LuaRef.xlua_tointeger(L, 2);
			uint shopEndTime = shopStore.GetShopEndTime(shopId);
			LuaRef.xlua_pushuint(L, shopEndTime);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetReqShopId(IntPtr L)
	{
		try
		{
			int reqShopId = ((ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetReqShopId();
			LuaRef.xlua_pushinteger(L, reqShopId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetReqBuyGoodsId(IntPtr L)
	{
		try
		{
			int reqBuyGoodsId = ((ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetReqBuyGoodsId();
			LuaRef.xlua_pushinteger(L, reqBuyGoodsId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCanEnterShopIdsByGroupId(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			int shopGroupId = LuaRef.xlua_tointeger(L, 2);
			List<int> canEnterShopIdsByGroupId = shopStore.GetCanEnterShopIdsByGroupId(shopGroupId);
			objectTranslator.Push(L, canEnterShopIdsByGroupId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsShopGroupCanEnter(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int shopGroupId = LuaRef.xlua_tointeger(L, 2);
			bool value = shopStore.IsShopGroupCanEnter(shopGroupId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetNoneMallLinePriceByGoodsId(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int goodsId = LuaRef.xlua_tointeger(L, 2);
			string noneMallLinePriceByGoodsId = shopStore.GetNoneMallLinePriceByGoodsId(goodsId);
			Lua.lua_pushstring(L, noneMallLinePriceByGoodsId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SaveWebPopUpRewardsList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			Rewards reward = (Rewards)objectTranslator.GetObject(L, 2, typeof(Rewards));
			shopStore.SaveWebPopUpRewardsList(reward);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SavePurchaseSDKId(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint sdkId = LuaRef.xlua_touint(L, 2);
			shopStore.SavePurchaseSDKId(sdkId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PopUpWebRewardsist(IntPtr L)
	{
		try
		{
			((ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).PopUpWebRewardsist();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HandleGetPayGoodsList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			SCPlayerMallGetPayGoodsList rsp = (SCPlayerMallGetPayGoodsList)objectTranslator.GetObject(L, 2, typeof(SCPlayerMallGetPayGoodsList));
			shopStore.HandleGetPayGoodsList(rsp);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetGoodsRealPrice(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			int goodsId = LuaRef.xlua_tointeger(L, 2);
			decimal goodsRealPrice = shopStore.GetGoodsRealPrice(goodsId);
			objectTranslator.PushDecimal(L, goodsRealPrice);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetGoodsDisplayPrice(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int goodsId = LuaRef.xlua_tointeger(L, 2);
			string goodsDisplayPrice = shopStore.GetGoodsDisplayPrice(goodsId);
			Lua.lua_pushstring(L, goodsDisplayPrice);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetLinePriceByGoodsId(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int goodsId = LuaRef.xlua_tointeger(L, 2);
			string linePriceByGoodsId = shopStore.GetLinePriceByGoodsId(goodsId);
			Lua.lua_pushstring(L, linePriceByGoodsId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetShowPriceFunc(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out decimal val);
			string displayPrice = Lua.lua_tostring(L, 3);
			string showPriceFunc = shopStore.GetShowPriceFunc(val, displayPrice);
			Lua.lua_pushstring(L, showPriceFunc);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetGoodsCurrencyDisplayPrice(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int goodsId = LuaRef.xlua_tointeger(L, 2);
			string goodsCurrencyDisplayPrice = shopStore.GetGoodsCurrencyDisplayPrice(goodsId);
			Lua.lua_pushstring(L, goodsCurrencyDisplayPrice);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetOriginalGoodsDisplayPrice(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int goodsId = LuaRef.xlua_tointeger(L, 2);
			string originalGoodsDisplayPrice = shopStore.GetOriginalGoodsDisplayPrice(goodsId);
			Lua.lua_pushstring(L, originalGoodsDisplayPrice);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetShopPurchaseGoodsList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			int shopId = LuaRef.xlua_tointeger(L, 2);
			List<int> shopPurchaseGoodsList = shopStore.GetShopPurchaseGoodsList(shopId);
			objectTranslator.Push(L, shopPurchaseGoodsList);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HandleCreateMallGoodsOrder(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			SCPlayerMallCreatePayOrderNtf rsp = (SCPlayerMallCreatePayOrderNtf)objectTranslator.GetObject(L, 2, typeof(SCPlayerMallCreatePayOrderNtf));
			shopStore.HandleCreateMallGoodsOrder(rsp);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HandleCreateNonMallGoodsOrder(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			SCNonMallCreatePayOrderNtf rsp = (SCNonMallCreatePayOrderNtf)objectTranslator.GetObject(L, 2, typeof(SCNonMallCreatePayOrderNtf));
			shopStore.HandleCreateNonMallGoodsOrder(rsp);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HandleSuccessCurrencyBuy(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			SCPlayerMallPaySuccessNtf rsp = (SCPlayerMallPaySuccessNtf)objectTranslator.GetObject(L, 2, typeof(SCPlayerMallPaySuccessNtf));
			shopStore.HandleSuccessCurrencyBuy(rsp);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HandleSuccessNoneMallCurrencyBuy(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			SCPlayerNoMallPaySuccessNtf rsp = (SCPlayerNoMallPaySuccessNtf)objectTranslator.GetObject(L, 2, typeof(SCPlayerNoMallPaySuccessNtf));
			shopStore.HandleSuccessNoneMallCurrencyBuy(rsp);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HandleGetRechargeDiamondInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			SCPlayerMallGetRechargeDiamond rsp = (SCPlayerMallGetRechargeDiamond)objectTranslator.GetObject(L, 2, typeof(SCPlayerMallGetRechargeDiamond));
			shopStore.HandleGetRechargeDiamondInfo(rsp);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HandleSuccessRechargeDiamondCurrencyBuy(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			SCPlayerMallGetRechargeDiamond rsp = (SCPlayerMallGetRechargeDiamond)objectTranslator.GetObject(L, 2, typeof(SCPlayerMallGetRechargeDiamond));
			shopStore.HandleSuccessRechargeDiamondCurrencyBuy(rsp);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshPurchaseGoodsAfterBought(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			SCPlayerMallPaySuccessNtf rsp = (SCPlayerMallPaySuccessNtf)objectTranslator.GetObject(L, 2, typeof(SCPlayerMallPaySuccessNtf));
			Action callback = objectTranslator.GetDelegate<Action>(L, 3);
			shopStore.RefreshPurchaseGoodsAfterBought(rsp, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshPurchaseGoodsAfterDiamondBought(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			SCPlayerMallBuyPayGoods rsp = (SCPlayerMallBuyPayGoods)objectTranslator.GetObject(L, 2, typeof(SCPlayerMallBuyPayGoods));
			Action callback = objectTranslator.GetDelegate<Action>(L, 3);
			shopStore.RefreshPurchaseGoodsAfterDiamondBought(rsp, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsGoodsThePurchaseGoods(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int goodsId = LuaRef.xlua_tointeger(L, 2);
			bool value = shopStore.IsGoodsThePurchaseGoods(goodsId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetIsRechargeDiamondItemFirstCharge(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int purchaseSdkID = LuaRef.xlua_tointeger(L, 2);
			bool isRechargeDiamondItemFirstCharge = shopStore.GetIsRechargeDiamondItemFirstCharge(purchaseSdkID);
			LuaRef.lua_pushboolean(L, isRechargeDiamondItemFirstCharge);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckGoodsBuyStatusAndTip(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int shopId = LuaRef.xlua_tointeger(L, 2);
			int goodsId = LuaRef.xlua_tointeger(L, 3);
			bool value = shopStore.CheckGoodsBuyStatusAndTip(shopId, goodsId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckGoodsBuyCurrencyStatusAndTip(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int consumeNum = LuaRef.xlua_tointeger(L, 2);
			int currencyType = LuaRef.xlua_tointeger(L, 3);
			int currencyId = LuaRef.xlua_tointeger(L, 4);
			bool value = shopStore.CheckGoodsBuyCurrencyStatusAndTip(consumeNum, currencyType, currencyId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckShowRecommendPage(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int recommendId = LuaRef.xlua_tointeger(L, 2);
			bool value = shopStore.CheckShowRecommendPage(recommendId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckShowRecommendMonthlyCard(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int recommendId = LuaRef.xlua_tointeger(L, 2);
			bool value = shopStore.CheckShowRecommendMonthlyCard(recommendId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckShowRecommendBattlePass(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int recommendId = LuaRef.xlua_tointeger(L, 2);
			bool value = shopStore.CheckShowRecommendBattlePass(recommendId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckShowRecommendGiftPack(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int recommendId = LuaRef.xlua_tointeger(L, 2);
			bool value = shopStore.CheckShowRecommendGiftPack(recommendId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckShowRecommendFurniture(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int recommendId = LuaRef.xlua_tointeger(L, 2);
			bool value = shopStore.CheckShowRecommendFurniture(recommendId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckShowRecommendHomeSuit(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int recommendId = LuaRef.xlua_tointeger(L, 2);
			bool value = shopStore.CheckShowRecommendHomeSuit(recommendId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckShowRecommendPetDress(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int recommendId = LuaRef.xlua_tointeger(L, 2);
			bool value = shopStore.CheckShowRecommendPetDress(recommendId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckShowRecommendPetDressSpecial(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int recommendId = LuaRef.xlua_tointeger(L, 2);
			bool value = shopStore.CheckShowRecommendPetDressSpecial(recommendId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckShowRecommendVehicleSpecial(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int recommendId = LuaRef.xlua_tointeger(L, 2);
			bool value = shopStore.CheckShowRecommendVehicleSpecial(recommendId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckShowRecommendHeroFashion(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int recommendId = LuaRef.xlua_tointeger(L, 2);
			bool value = shopStore.CheckShowRecommendHeroFashion(recommendId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckShowRecommendPlayerFashion(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int recommendId = LuaRef.xlua_tointeger(L, 2);
			bool value = shopStore.CheckShowRecommendPlayerFashion(recommendId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckSoldOutRecommendPage(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int recommendId = LuaRef.xlua_tointeger(L, 2);
			bool value = shopStore.CheckSoldOutRecommendPage(recommendId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckSoldOutRecommendMonthlyCard(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int recommendId = LuaRef.xlua_tointeger(L, 2);
			bool value = shopStore.CheckSoldOutRecommendMonthlyCard(recommendId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckSoldOutRecommendBattlePass(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int recommendId = LuaRef.xlua_tointeger(L, 2);
			bool value = shopStore.CheckSoldOutRecommendBattlePass(recommendId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckSoldOutRecommendGiftPack(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int recommendId = LuaRef.xlua_tointeger(L, 2);
			bool value = shopStore.CheckSoldOutRecommendGiftPack(recommendId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckSoldOutRecommendFurniture(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int recommendId = LuaRef.xlua_tointeger(L, 2);
			bool value = shopStore.CheckSoldOutRecommendFurniture(recommendId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckSoldOutRecommendHomeSuit(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int recommendId = LuaRef.xlua_tointeger(L, 2);
			bool value = shopStore.CheckSoldOutRecommendHomeSuit(recommendId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckSoldOutRecommendPetDress(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int recommendId = LuaRef.xlua_tointeger(L, 2);
			bool value = shopStore.CheckSoldOutRecommendPetDress(recommendId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckSoldOutRecommendPetDressSpecial(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int recommendId = LuaRef.xlua_tointeger(L, 2);
			bool value = shopStore.CheckSoldOutRecommendPetDressSpecial(recommendId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckSoldOutRecommendVehicleSpecial(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int recommendId = LuaRef.xlua_tointeger(L, 2);
			bool value = shopStore.CheckSoldOutRecommendVehicleSpecial(recommendId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckSoldOutRecommendHeroFashion(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int recommendId = LuaRef.xlua_tointeger(L, 2);
			bool value = shopStore.CheckSoldOutRecommendHeroFashion(recommendId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckSoldOutRecommendPlayerFashion(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int recommendId = LuaRef.xlua_tointeger(L, 2);
			bool value = shopStore.CheckSoldOutRecommendPlayerFashion(recommendId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetShowShopRecommendIds(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool isSort = LuaRef.lua_toboolean(L, 2);
				List<int> showShopRecommendIds = shopStore.GetShowShopRecommendIds(isSort);
				objectTranslator.Push(L, showShopRecommendIds);
				return 1;
			}
			if (num == 1)
			{
				List<int> showShopRecommendIds2 = shopStore.GetShowShopRecommendIds();
				objectTranslator.Push(L, showShopRecommendIds2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Shop.ShopStore.GetShowShopRecommendIds!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsShopRecommendStillOnline(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int recommendId = LuaRef.xlua_tointeger(L, 2);
			bool value = shopStore.IsShopRecommendStillOnline(recommendId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetShopRecommendEndTime(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int recommendId = LuaRef.xlua_tointeger(L, 2);
			ulong shopRecommendEndTime = shopStore.GetShopRecommendEndTime(recommendId);
			LuaRef.lua_pushuint64(L, shopRecommendEndTime);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckRecommendReddotStatus(IntPtr L)
	{
		try
		{
			bool value = ((ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CheckRecommendReddotStatus();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckRecommendTabRedDotNew(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int recommendId = LuaRef.xlua_tointeger(L, 2);
			bool value = shopStore.CheckRecommendTabRedDotNew(recommendId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRecommendTabNewReddotKey(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int recommendId = LuaRef.xlua_tointeger(L, 2);
			string recommendTabNewReddotKey = shopStore.GetRecommendTabNewReddotKey(recommendId);
			Lua.lua_pushstring(L, recommendTabNewReddotKey);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearRecommendTabRedNew(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int recommendId = LuaRef.xlua_tointeger(L, 2);
			shopStore.ClearRecommendTabRedNew(recommendId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsShopGroupRecommend(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int shopGroupId = LuaRef.xlua_tointeger(L, 2);
			bool value = shopStore.IsShopGroupRecommend(shopGroupId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqRecommendShopGoodsList(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int recommendId = LuaRef.xlua_tointeger(L, 2);
			shopStore.ReqRecommendShopGoodsList(recommendId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsFirstEnterRecommendGoodsToday(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int goodsId = LuaRef.xlua_tointeger(L, 2);
			bool value = shopStore.IsFirstEnterRecommendGoodsToday(goodsId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRecommendModuleName(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int recommendId = LuaRef.xlua_tointeger(L, 2);
				string recommendModuleName = shopStore.GetRecommendModuleName(recommendId);
				Lua.lua_pushstring(L, recommendModuleName);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<DataConst.ShopRecommendType>(L, 2))
			{
				objectTranslator.Get(L, 2, out DataConst.ShopRecommendType v);
				string recommendModuleName2 = shopStore.GetRecommendModuleName(v);
				Lua.lua_pushstring(L, recommendModuleName2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Shop.ShopStore.GetRecommendModuleName!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetEffectiveSystemUnlockId(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int systemUnLockId = LuaRef.xlua_tointeger(L, 2);
			int effectiveSystemUnlockId = shopStore.GetEffectiveSystemUnlockId(systemUnLockId);
			LuaRef.xlua_pushinteger(L, effectiveSystemUnlockId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsNonMallShopSystemOpen_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = ShopStore.IsNonMallShopSystemOpen(LuaRef.xlua_tointeger(L, 1));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsNonMallTabCanEnter_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = ShopStore.IsNonMallTabCanEnter(LuaRef.xlua_tointeger(L, 1));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsNonMallShopCanEnter_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = ShopStore.IsNonMallShopCanEnter(LuaRef.xlua_tointeger(L, 1));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetNonMallSubTabIds(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			int shopGroupId = LuaRef.xlua_tointeger(L, 2);
			List<int> nonMallSubTabIds = shopStore.GetNonMallSubTabIds(shopGroupId);
			objectTranslator.Push(L, nonMallSubTabIds);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSortedShopGoodsIds(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			int shopId = LuaRef.xlua_tointeger(L, 2);
			List<int> sortedShopGoodsIds = shopStore.GetSortedShopGoodsIds(shopId);
			objectTranslator.Push(L, sortedShopGoodsIds);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsShopGoodsDisappeared(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int shopId = LuaRef.xlua_tointeger(L, 2);
			int goodsId = LuaRef.xlua_tointeger(L, 3);
			bool value = shopStore.IsShopGoodsDisappeared(shopId, goodsId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsShopGoodsShowConditionMet(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int goodsId = LuaRef.xlua_tointeger(L, 2);
			bool value = shopStore.IsShopGoodsShowConditionMet(goodsId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllActiveNonMallShop(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<int> allActiveNonMallShop = ((ShopStore)objectTranslator.FastGetCSObj(L, 1)).GetAllActiveNonMallShop();
			objectTranslator.Push(L, allActiveNonMallShop);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqGetAllNonMallShopGoodsList(IntPtr L)
	{
		try
		{
			((ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ReqGetAllNonMallShopGoodsList();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetNonMallUnOpenShopTimer(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int nonMallUnOpenShopTimer = LuaRef.xlua_tointeger(L, 2);
			shopStore.SetNonMallUnOpenShopTimer(nonMallUnOpenShopTimer);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHomeShopType(IntPtr L)
	{
		try
		{
			int homeShopType = ((ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetHomeShopType();
			LuaRef.xlua_pushinteger(L, homeShopType);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHomeShopShowGoodsList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				int shopId = LuaRef.xlua_tointeger(L, 2);
				bool isSort = LuaRef.lua_toboolean(L, 3);
				List<int> homeShopShowGoodsList = shopStore.GetHomeShopShowGoodsList(shopId, isSort);
				objectTranslator.Push(L, homeShopShowGoodsList);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int shopId2 = LuaRef.xlua_tointeger(L, 2);
				List<int> homeShopShowGoodsList2 = shopStore.GetHomeShopShowGoodsList(shopId2);
				objectTranslator.Push(L, homeShopShowGoodsList2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Shop.ShopStore.GetHomeShopShowGoodsList!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetShopItemUnLock(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int shopId = LuaRef.xlua_tointeger(L, 2);
			int goodsId = LuaRef.xlua_tointeger(L, 3);
			bool shopItemUnLock = shopStore.GetShopItemUnLock(shopId, goodsId);
			LuaRef.lua_pushboolean(L, shopItemUnLock);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetShopItemLockActive(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int shopId = LuaRef.xlua_tointeger(L, 2);
			int goodsId = LuaRef.xlua_tointeger(L, 3);
			bool shopItemLockActive = shopStore.GetShopItemLockActive(shopId, goodsId);
			LuaRef.lua_pushboolean(L, shopItemLockActive);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetShopItemUnLockProcessCondition(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int shopId = LuaRef.xlua_tointeger(L, 2);
			int goodsId = LuaRef.xlua_tointeger(L, 3);
			bool shopItemUnLockProcessCondition = shopStore.GetShopItemUnLockProcessCondition(shopId, goodsId);
			LuaRef.lua_pushboolean(L, shopItemUnLockProcessCondition);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetShopItemUnLockWords(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			int shopId = LuaRef.xlua_tointeger(L, 2);
			int goodsId = LuaRef.xlua_tointeger(L, 3);
			LangString shopItemUnLockWords = shopStore.GetShopItemUnLockWords(shopId, goodsId);
			objectTranslator.Push(L, shopItemUnLockWords);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetShopItemUnLockProcessConditionId(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			int shopId = LuaRef.xlua_tointeger(L, 2);
			int goodsId = LuaRef.xlua_tointeger(L, 3);
			List<int> shopItemUnLockProcessConditionId = shopStore.GetShopItemUnLockProcessConditionId(shopId, goodsId);
			objectTranslator.Push(L, shopItemUnLockProcessConditionId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetShopItemUnLockStaticConditionId(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int shopId = LuaRef.xlua_tointeger(L, 2);
			int goodsId = LuaRef.xlua_tointeger(L, 3);
			int shopItemUnLockStaticConditionId = shopStore.GetShopItemUnLockStaticConditionId(shopId, goodsId);
			LuaRef.xlua_pushinteger(L, shopItemUnLockStaticConditionId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetShopItemUnLockStaticCondition(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int shopId = LuaRef.xlua_tointeger(L, 2);
			int goodsId = LuaRef.xlua_tointeger(L, 3);
			bool shopItemUnLockStaticCondition = shopStore.GetShopItemUnLockStaticCondition(shopId, goodsId);
			LuaRef.lua_pushboolean(L, shopItemUnLockStaticCondition);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetShopItemCommonCondition(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int goodsId = LuaRef.xlua_tointeger(L, 2);
			string shopItemCommonCondition = shopStore.GetShopItemCommonCondition(goodsId);
			Lua.lua_pushstring(L, shopItemCommonCondition);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetShopItemUnlockParam(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			int goodsId = LuaRef.xlua_tointeger(L, 2);
			List<int> shopItemUnlockParam = shopStore.GetShopItemUnlockParam(goodsId);
			objectTranslator.Push(L, shopItemUnlockParam);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetLatestNonMallRefreshAlarm(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int latestNonMallRefreshAlarm = LuaRef.xlua_tointeger(L, 2);
				shopStore.SetLatestNonMallRefreshAlarm(latestNonMallRefreshAlarm);
				return 0;
			}
			if (num == 1)
			{
				shopStore.SetLatestNonMallRefreshAlarm();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Shop.ShopStore.SetLatestNonMallRefreshAlarm!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CancelNonMallGoodsAlarm(IntPtr L)
	{
		try
		{
			((ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CancelNonMallGoodsAlarm();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetShopTabRefreshTimer(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int shopTabRefreshTimer = LuaRef.xlua_tointeger(L, 2);
			shopStore.SetShopTabRefreshTimer(shopTabRefreshTimer);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetShopLatestTimer(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int shopLatestTimer = LuaRef.xlua_tointeger(L, 2);
			shopStore.SetShopLatestTimer(shopLatestTimer);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CancelShopAlarm(IntPtr L)
	{
		try
		{
			((ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CancelShopAlarm();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetLatestRefreshAlarm(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<List<PlayerMallGoods>>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				List<PlayerMallGoods> goodsList = (List<PlayerMallGoods>)objectTranslator.GetObject(L, 2, typeof(List<PlayerMallGoods>));
				int replyShopId = LuaRef.xlua_tointeger(L, 3);
				shopStore.SetLatestRefreshAlarm(goodsList, replyShopId);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<List<PlayerMallGoods>>(L, 2))
			{
				List<PlayerMallGoods> goodsList2 = (List<PlayerMallGoods>)objectTranslator.GetObject(L, 2, typeof(List<PlayerMallGoods>));
				shopStore.SetLatestRefreshAlarm(goodsList2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Shop.ShopStore.SetLatestRefreshAlarm!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetTimerForLatestAlarm(IntPtr L)
	{
		try
		{
			((ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetTimerForLatestAlarm();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CancelGoodsAlarm(IntPtr L)
	{
		try
		{
			((ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CancelGoodsAlarm();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Initialize(IntPtr L)
	{
		try
		{
			((ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Initialize();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Clear(IntPtr L)
	{
		try
		{
			((ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Clear();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetStore_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore store = ShopStore.GetStore();
			objectTranslator.Push(L, store);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearDataList(IntPtr L)
	{
		try
		{
			((ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearDataList();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsBrowsedEntrustShop(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, shopStore.IsBrowsedEntrustShop);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_MainTabIds(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushAny(L, shopStore.MainTabIds);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_enterMall(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, shopStore.m_enterMall);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_shopModelLoaded(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, shopStore.m_shopModelLoaded);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_NovicePackInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ShopStore shopStore = (ShopStore)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, shopStore.NovicePackInfo);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_currentRecommendId(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, shopStore.m_currentRecommendId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_latestShopOpenAlarmTime(IntPtr L)
	{
		try
		{
			ShopStore shopStore = (ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushuint64(L, shopStore.m_latestShopOpenAlarmTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_GlobalGmPay(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, ShopStore.GlobalGmPay);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_IsBrowsedEntrustShop(IntPtr L)
	{
		try
		{
			((ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsBrowsedEntrustShop = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_enterMall(IntPtr L)
	{
		try
		{
			((ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_enterMall = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_shopModelLoaded(IntPtr L)
	{
		try
		{
			((ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_shopModelLoaded = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_currentRecommendId(IntPtr L)
	{
		try
		{
			((ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_currentRecommendId = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_latestShopOpenAlarmTime(IntPtr L)
	{
		try
		{
			((ShopStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_latestShopOpenAlarmTime = LuaRef.lua_touint64(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_GlobalGmPay(IntPtr L)
	{
		try
		{
			ShopStore.GlobalGmPay = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
