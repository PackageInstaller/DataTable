using System;
using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Client;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class MallModule : Singleton<MallModule>, CNetMall, INetClientModule
{
	private MallModuleData MallData => GameDataCenter.PlayerData?.Mall;

	public static CNetMall NetCore => Singleton<MallModule>.Instance;

	private MallModule()
	{
	}

	public void InitModule(PlayerPOD playerPOD)
	{
		MallModuleData mall = new MallModuleData(playerPOD.mallBuyCountRecords, playerPOD.mallStartSellTime, playerPOD.payCount, playerPOD.monthCard);
		GameDataCenter.PlayerData.Mall = mall;
	}

	public void ClearModule()
	{
		GameDataCenter.PlayerData.Mall = null;
	}

	ISession CNetMall.GetSession()
	{
		return Singleton<GameServerModule>.Instance.CurrSession;
	}

	void CNetMall.SC_notifyMallRefresh(ISession session, Dictionary<int, int> mallBuyCountRecords)
	{
		MallData.RefreshMallBuyCountRecords(mallBuyCountRecords);
		MsgDispatcher.Broadcast(MsgEventType.MallItemUpdateBuyCountRecords);
	}

	void CNetMall.SC_notifyMallStartSellTime(ISession session, Dictionary<int, int> mallStartSellTime)
	{
		MallData.RefreshMallStartSellTime(mallStartSellTime);
		MsgDispatcher.Broadcast(MsgEventType.MallItemUpdateStartSellTime);
	}

	void CNetMall.SC_notifyPayInfo(ISession session, Dictionary<int, int> payCount)
	{
		MallData.RefreshPayCount(payCount);
		MsgDispatcher.Broadcast(MsgEventType.MallItemUpdatePayCount);
	}

	void CNetMall.SC_notifyMonthCard(ISession session, Dictionary<int, int> monthCard)
	{
		Dictionary<int, int> monthCard2 = MallData.monthCard;
		MallData.RefreshMonthCard(monthCard);
		BroadcastMonthCardChange(monthCard, monthCard2);
	}

	private void BroadcastMonthCardChange(Dictionary<int, int> monthCard, Dictionary<int, int> oldMonthCard)
	{
		foreach (KeyValuePair<int, int> item in monthCard)
		{
			if (!oldMonthCard.TryGetValue(item.Key, out var value) || item.Value != value)
			{
				MsgDispatcher.Broadcast(MsgEventType.MallItemMonthCardChanged, item.Key);
			}
		}
	}

	void CNetMall.SC_notifyRecharge(ISession session, NotifyRechargePOD notifyRechargePOD)
	{
		NoticeModule.ShowUIItemGet(notifyRechargePOD.unsafe_exBonus);
		MsgDispatcher.Broadcast(MsgEventType.MallItemRechargeSuccess, notifyRechargePOD.goodsId);
	}

	public int GetMonthCardInvlidTime(int monthCardId)
	{
		if (!MallData.monthCard.TryGetValue(monthCardId, out var value))
		{
			return 0;
		}
		return value;
	}

	public void GetMallMoneyPanelItemList(int mallTypeCid, List<int> result)
	{
		if (!TableCenter.mallItem.MallItemMap.TryGetValue(mallTypeCid, out var value))
		{
			LogGame.LogError($"mallItem表中不存在MallType={mallTypeCid}的相关商品数据！！！");
			return;
		}
		foreach (int item in value)
		{
			CfgMallItem cfgMallItem = TableCenter.mallItem.Get(item);
			if (cfgMallItem.SellType != MallSellType.Free)
			{
				int num = 0;
				num = ((cfgMallItem.SellType != MallSellType.Item) ? 3 : cfgMallItem.Price.get_Item(0));
				if (num != 0 && !result.Contains(num))
				{
					result.Add(num);
				}
			}
		}
	}

	public bool CheckMallTypeIsOpen(MallOriginalType originalType, int mainType)
	{
		foreach (int mallSubTypeCid in TableCenter.mallType.GetMallSubTypeCids(originalType, mainType))
		{
			if (CheckMallTypeIsOpen(mallSubTypeCid))
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckMallTypeIsOpen(int mallTypeCid)
	{
		CfgMallType cfgMallType = TableCenter.mallType.Get(mallTypeCid);
		if (CheckMallTypeIsOpenByTimeLimit(cfgMallType))
		{
			if (CheckMallTypeIsOpenByNormalActivity(cfgMallType))
			{
				return true;
			}
			return CheckMallTypeIsOpenByMallItems(mallTypeCid);
		}
		return false;
	}

	private bool CheckMallTypeIsOpenByTimeLimit(CfgMallType cfgMallType)
	{
		if (cfgMallType.TimeLimitType == MallType_TimeLimitType.Time)
		{
			return CheckTimeLimitIsOpen(cfgMallType.TimeLimitOpen, cfgMallType.TimeLimitEnd);
		}
		return true;
	}

	private bool CheckTimeLimitIsOpen(string timeOpen, string timeClose)
	{
		long num = DateTimeToTicks(timeOpen);
		long ticks = Singleton<GameServerModule>.Instance.ServerTime.Ticks;
		if (ticks >= num)
		{
			num = DateTimeToTicks(timeClose);
			return ticks <= num;
		}
		return false;
	}

	private bool CheckMallTypeIsOpenByNormalActivity(CfgMallType cfgMallType)
	{
		if (cfgMallType.OriginalType == MallOriginalType.Mall && cfgMallType.Type == 1)
		{
			return true;
		}
		return false;
	}

	private bool CheckMallTypeIsOpenByMallItems(int mallTypeCid)
	{
		if (TableCenter.mallItem.MallItemMap.TryGetValue(mallTypeCid, out var value))
		{
			for (int i = 0; i < value.Count; i++)
			{
				if (CheckMallItemIsCanShow(value.get_Item(i)))
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool CheckMallItemIsCanShow(int mallItemCid)
	{
		CfgMallItem cfgMallItem = TableCenter.mallItem.Get(mallItemCid);
		if (CheckMallItemTimeLimitIsOpen(cfgMallItem))
		{
			return CheckConditionIsCanShow(cfgMallItem);
		}
		return false;
	}

	private bool CheckConditionIsCanShow(CfgMallItem cfgMallItem)
	{
		return CheckIsReachCondition(cfgMallItem.ShowConditionId);
	}

	private bool CheckIsReachCondition(int conditionCid)
	{
		if (conditionCid > 0)
		{
			return ConditionSystemUtil.Check(conditionCid).Item1;
		}
		return true;
	}

	public bool IsFirstRecharge(int mallItemCid)
	{
		return GetRechargePayCount(mallItemCid) == 0;
	}

	public int GetRechargePayCount(int mallItemCid)
	{
		if (!MallData.payCount.TryGetValue(mallItemCid, out var value))
		{
			return 0;
		}
		return value;
	}

	public int GetBuyCount(int mallItemCid)
	{
		if (!MallData.mallBuyCountRecords.TryGetValue(mallItemCid, out var value))
		{
			return 0;
		}
		return value;
	}

	private DateTime ParseDate(string strDatetime)
	{
		if (string.IsNullOrEmpty(strDatetime))
		{
			throw new FormatException("时间字符串为空");
		}
		if (!Singleton<GameServerModule>.Instance.TryParseServerDateStr(strDatetime, out var outTime))
		{
			throw new FormatException("时间字符串格式错误");
		}
		return outTime;
	}

	private long DateTimeToTicks(string strDatetime)
	{
		return ParseDate(strDatetime).Ticks;
	}

	public int GetMallLimitSeconds(CfgMallItem cfgMallItem)
	{
		return cfgMallItem.TimeLimitType switch
		{
			MallTimeLimitType.Time => GetMallLimitSecondsByTimeStr(cfgMallItem), 
			MallTimeLimitType.SaleTime => GetMallLimitSecondsBySaleTime(cfgMallItem), 
			_ => 0, 
		};
	}

	private int GetMallLimitSecondsByTimeStr(CfgMallItem cfgMallItem)
	{
		return (int)(ParseDate(cfgMallItem.TimeLimitEnd) - Singleton<GameServerModule>.Instance.ServerTime).TotalSeconds;
	}

	private int GetMallLimitSecondsBySaleTime(CfgMallItem cfgMallItem)
	{
		if (MallData.mallStartSellTime.TryGetValue(cfgMallItem.Id, out var value))
		{
			return value + cfgMallItem.SalesTime - Singleton<GameServerModule>.Instance.ServerTimestampSec;
		}
		return 0;
	}

	private bool CheckMallItemTimeLimitIsOpen(CfgMallItem cfgMallItem)
	{
		return cfgMallItem.TimeLimitType switch
		{
			MallTimeLimitType.Time => CheckTimeLimitIsOpen(cfgMallItem.TimeLimitOpen, cfgMallItem.TimeLimitEnd), 
			MallTimeLimitType.SaleTime => CheckMallItemSaleTimeIsOpen(cfgMallItem), 
			_ => true, 
		};
	}

	private bool CheckMallItemSaleTimeIsOpen(CfgMallItem cfgMallItem)
	{
		if (MallData.mallStartSellTime.TryGetValue(cfgMallItem.Id, out var value))
		{
			int num = value + cfgMallItem.SalesTime;
			int serverTimestampSec = Singleton<GameServerModule>.Instance.ServerTimestampSec;
			if (serverTimestampSec >= value)
			{
				return serverTimestampSec < num;
			}
			return false;
		}
		return false;
	}

	public bool CheckConditionIsCanBuy(CfgMallItem cfgMallItem)
	{
		return CheckIsReachCondition(cfgMallItem.ConditionId);
	}
}
