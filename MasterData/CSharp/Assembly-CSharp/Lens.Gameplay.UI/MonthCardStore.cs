using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using Protocal.ProtoID;
using Unity.Mathematics;
using XLua;

namespace Lens.Gameplay.UI;

public class MonthCardStore : BaseStore
{
	public MonthCardGE m_MonthCardGE = new MonthCardGE();

	private ulong m_monthCardEndTime;

	private ulong m_monthCardRewardEndTime;

	private bool m_hasOpenedToday;

	private bool m_hasOpenPagesQueue;

	private bool m_isBagAction;

	public void SyncMonthlyCardInfo(int errorCode, SCMonthlyCardInfoSync protoData)
	{
		if (errorCode == 0 && protoData?.monthlyCardInfo != null)
		{
			m_monthCardEndTime = protoData.monthlyCardInfo.monthlyCardEndtime;
			m_monthCardRewardEndTime = protoData.monthlyCardInfo.monthlyCardClientRewardEndtime;
			m_hasOpenedToday = TimeUtility.NowServer < (double)m_monthCardRewardEndTime;
			if (protoData.isFirst)
			{
				EventAdapter<EMonthCardEvents>.instance.Dispatch(EMonthCardEvents.ActiveMonthCard);
			}
			m_MonthCardGE.OnMonthlyCardInfoSync(protoData.isFirst);
		}
	}

	public void ReqMonthlyCardReward(Action<List<CommonItem>> callback)
	{
		CSMonthlyCardReward data = ProtoFactory.Get<CSMonthlyCardReward>();
		NetManager.SendMessage(CSProtoIDType.CSProtoMonthlyCardReward, data, (int errorCode, object msgData) =>
		{
			if (errorCode <= 0 && msgData is Rewards rewards)
			{
				List<CommonItem> obj = DataUtil.ParseRewardConfig(rewards.rewards);
				if (callback != null)
				{
					callback(obj);
				}
			}
		});
	}

	public void ActiveMonthCard()
	{
		GameUtil.LogClientADEvent("purchase_month_card");
		EventAdapter<EMonthCardEvents>.instance.Dispatch(EMonthCardEvents.BuyMonthCard);
	}

	public bool GetHasMonthCard()
	{
		return (double)m_monthCardEndTime > TimeUtility.NowServer;
	}

	public ulong GetMonthCardEndTime()
	{
		return m_monthCardEndTime;
	}

	public ulong GetMonthCardRemainTime()
	{
		if (m_monthCardEndTime > (ulong)math.ceil(TimeUtility.NowServer))
		{
			return m_monthCardEndTime - (ulong)math.ceil(TimeUtility.NowServer);
		}
		return 0uL;
	}

	public int GetMonthCardRemainDay()
	{
		return TimeUtility.GetSecondInfo(GetMonthCardRemainTime()).day;
	}

	public int GetMonthCardRemainHour()
	{
		return TimeUtility.GetSecondInfo(GetMonthCardRemainTime()).hour;
	}

	public int GetMonthCardRemainMinute()
	{
		return TimeUtility.GetSecondInfo(GetMonthCardRemainTime()).minute;
	}

	public int GetMonthCardRemainSecond()
	{
		return TimeUtility.GetSecondInfo(GetMonthCardRemainTime()).second;
	}

	public string GetMonthCardRemainBuffTime()
	{
		TimeUtility.TimeInfo secondInfo = TimeUtility.GetSecondInfo(GetMonthCardRemainTime());
		if (secondInfo.day > 0)
		{
			return TDWordsTable.Get("ui_timeUtil_05", $"{secondInfo.day:D2}", $"{secondInfo.hour:D2}");
		}
		if (secondInfo.minute > 0 || secondInfo.hour > 0)
		{
			return TDWordsTable.Get("ui_timeUtil_06", $"{secondInfo.hour:D2}", $"{secondInfo.minute:D2}");
		}
		return TDWordsTable.Get("ui_timeUtil_07", "0", $"{secondInfo.second:D2}");
	}

	public void OnOpenRewardPageQueue(string _reward)
	{
		List<RewardData> list = DataUtil.ParseRewardConfig(_reward);
		LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaOptions.Set("itemList", luaTable);
		for (int i = 0; i < list.Count; i++)
		{
			RewardData rewardData = list.get_Item(i);
			LuaTable luaTable2 = LuaManager.GetLuaEnv().NewTable();
			luaTable2.Set("itemId", rewardData.itemId);
			luaTable2.Set("itemType", rewardData.itemType);
			luaTable2.Set("txt_count", rewardData.itemNum.ToString());
			luaTable.Set(i + 1, luaTable2);
		}
		UIManager.Open("pageReward", luaOptions);
	}

	public bool GetHasOpenedMonthCardPage()
	{
		return m_hasOpenedToday;
	}

	public void SetHasOpenedMonthCardPage(bool ret)
	{
		m_hasOpenedToday = ret;
	}

	public bool GetHasOpenPagesQueue()
	{
		return m_hasOpenPagesQueue;
	}

	public void SetHasOpenPagesQueue(bool ret)
	{
		if (m_hasOpenPagesQueue != ret)
		{
			m_hasOpenPagesQueue = ret;
		}
	}

	public bool GetIsBagAction()
	{
		return m_isBagAction;
	}

	public void SetIsBagAction(bool ret)
	{
		m_isBagAction = ret;
	}

	public bool CheckAndShowPurchaseLimit()
	{
		TDMonthlyCard data = TDBaseTable<TDMonthlyCardTable, TDMonthlyCard, int>.GetData(TDMallGameExtend.intVal(TDMallGameTable.GetData("MONTHLY_CADR_PURCHASE_SDK_ID")));
		if (GetMonthCardRemainDay() >= data.maxDay)
		{
			string value = TDWordsTable.GetValue("ui_monthlycard_day_limit");
			AzurWorld.FlymsgManager.ShowNormalMsg(value);
			return true;
		}
		return false;
	}

	public override void Initialize()
	{
		m_MonthCardGE.Init();
	}

	public override void Clear()
	{
		m_MonthCardGE.Destroy();
		m_monthCardEndTime = 0uL;
		m_monthCardRewardEndTime = 0uL;
		m_hasOpenedToday = false;
		m_hasOpenPagesQueue = false;
	}
}
