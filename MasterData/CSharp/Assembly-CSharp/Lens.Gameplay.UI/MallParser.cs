using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Lens.Gameplay.UI.Shop;
using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class MallParser : IServerParser
{
	private ShopStore mShopStore => StoreManager.GetStore<ShopStore>();

	public void OnSocket_18030(int errorCode, SCPlayerMallGetDiamondGoodsList rsp)
	{
		if (errorCode == 0)
		{
			mShopStore.HandleGetGoodsList(rsp);
		}
	}

	public void OnSocket_18031(int errorCode, SCPlayerMallBuyDiamondGoods rsp)
	{
		if (errorCode == 0)
		{
			mShopStore.HandleBuyGoods(rsp);
		}
	}

	public void OnSocket_18032(int errorCode, SCPlayerMallGetPayGoodsList rsp)
	{
		if (errorCode == 0)
		{
			mShopStore.HandleGetPayGoodsList(rsp);
		}
	}

	public void OnSocket_18033(int errorCode, SCPlayerMallBuyPayGoods rsp)
	{
		if (errorCode == 0)
		{
			mShopStore.HandleBuyPayGoodsInDiamond(rsp);
		}
	}

	public void OnSocket_18035(int errorCode, SCPlayerMallCreatePayOrderNtf rsp)
	{
		NetManager.HideNetMask("PlayerMallCreatePayOrder");
		if (errorCode == 0)
		{
			if (rsp.errcode == 0)
			{
				mShopStore.HandleCreateMallGoodsOrder(rsp);
			}
			else
			{
				NetManager.ShowErrorCodeTip(18035, (int)rsp.errcode);
			}
		}
	}

	public void OnSocket_18036(int errorCode, SCPlayerMallPaySuccessNtf rsp)
	{
		if (errorCode == 0)
		{
			mShopStore.HandleSuccessCurrencyBuy(rsp);
		}
	}

	public void OnSocket_18038(int errorCode, SCNonMallCreatePayOrderNtf rsp)
	{
		NetManager.HideNetMask("PlayerNoneMallCreatePayOrder");
		if (errorCode == 0)
		{
			if (rsp.errcode == 0)
			{
				mShopStore.HandleCreateNonMallGoodsOrder(rsp);
			}
			else
			{
				NetManager.ShowErrorCodeTip(18038, (int)rsp.errcode);
			}
		}
	}

	public void OnSocket_18039(int errorCode, SCPlayerNoMallPaySuccessNtf rsp)
	{
		if (errorCode == 0)
		{
			mShopStore.HandleSuccessNoneMallCurrencyBuy(rsp);
		}
	}

	public void OnSocket_18040(int errorCode, NovicePackInfo rsp)
	{
		if (errorCode == 0)
		{
			mShopStore.HandleNovicePackSync(rsp);
		}
	}

	public void OnSocket_18041(int errorCode, Rewards rsp)
	{
		if (errorCode == 0)
		{
			mShopStore.CommonShowRewards(rsp);
			EventAdapter<EShopEvent>.instance.DispatchEvent(EShopEvent.NovicePackReward);
		}
	}

	public void OnSocket_18042(int errorCode, SCPlayerMallGetRechargeDiamond rsp)
	{
		if (errorCode == 0)
		{
			mShopStore.HandleGetRechargeDiamondInfo(rsp);
		}
	}

	public void OnSocket_18043(int errorCode, SCPlayerMallGetRechargeDiamond rsp)
	{
		if (errorCode == 0)
		{
			mShopStore.HandleSuccessRechargeDiamondCurrencyBuy(rsp);
		}
	}

	public void OnSocket_18045(int errorCode, MallReddotInfo rsp)
	{
		if (errorCode == 0)
		{
			mShopStore.HandleMallReddotInfo(rsp);
		}
	}

	public void OnSocket_18048(int errorCode, RechargePopupData rsp)
	{
		if (errorCode == 0)
		{
			if (rsp.paySource == 1)
			{
				mShopStore.SavePurchaseSDKId(rsp.purchaseSdkId);
				if (rsp.mallData != null)
				{
					mShopStore.SaveWebPopUpRewardsList(rsp.mallData.payRewards);
				}
				if (rsp.nonMallData != null && rsp.nonMallData.isOversold)
				{
					mShopStore.SaveWebPopUpRewardsList(rsp.nonMallData.oversoldRewards);
				}
				if (rsp.battlepassData != null)
				{
					mShopStore.SaveWebPopUpRewardsList(rsp.battlepassData.rewards);
				}
				if (rsp.rechargeDiamond != null)
				{
					mShopStore.SaveWebPopUpRewardsList(rsp.rechargeDiamond.rewards);
				}
			}
			else
			{
				if (rsp.mallData != null)
				{
					mShopStore.CommonShowRewards(rsp.mallData.payRewards);
				}
				if (rsp.nonMallData != null && rsp.nonMallData.isOversold)
				{
					mShopStore.CommonShowRewards(rsp.nonMallData.oversoldRewards);
				}
				if (rsp.battlepassData != null)
				{
					mShopStore.BattlePassShowRewards(rsp);
				}
				if (rsp.rechargeDiamond != null)
				{
					mShopStore.CommonShowRewards(rsp.rechargeDiamond.rewards);
				}
			}
			if (rsp.monthlyCardData != null)
			{
				StoreManager.GetStore<MonthCardStore>().m_MonthCardGE.QueuePurchaseRewards(rsp.popupId, rsp.monthlyCardData.rewards);
			}
			if (rsp.mallData != null || rsp.nonMallData != null || rsp.battlepassData != null || rsp.rechargeDiamond != null || rsp.monthlyCardData != null)
			{
				mShopStore.ReqPopupRewards();
			}
			else
			{
				mShopStore.PopUpWebRewardsist();
			}
		}
		StoreManager.GetStore<MonthCardStore>().m_MonthCardGE.OnRechargePopupReceived(errorCode == 0 && rsp.mallData == null && rsp.nonMallData == null && rsp.battlepassData == null && rsp.rechargeDiamond == null && rsp.monthlyCardData == null);
	}

	public void Dispose()
	{
	}
}
