#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Client;
using CSnap.Core;
using Google.Protobuf;
using ProtoCsmsg;
using ProtoObject;
using cfg;
using cfg.common;

namespace Model;

public class ModelVIP : ModelBase
{
	private bool _isShowPopToday;

	private Dictionary<VIPCardIds, VIPCardInfo> _cardSCInfo = new Dictionary<VIPCardIds, VIPCardInfo>();

	protected override void Ctor()
	{
		BindServerMessage(typeof(SC_SetWeekMonthCardInfo), On_SC_SetWeekMonthCardInfo);
		BindServerMessage(typeof(SC_WeekMonthCardInfoNotify), On_SC_WeekMonthCardInfoNotify);
		BindServerMessage(typeof(SC_WeekMonthCardInstantlyRewardNotify), On_SC_WeekMonthCardInstantlyRewardNotify);
		BindServerMessage(typeof(SC_WeekMonthCardDailyRewardNotify), On_SC_WeekMonthCardDailyRewardNotify);
	}

	protected override void Dtor()
	{
	}

	protected override void OnReset()
	{
		_cardSCInfo.Clear();
		_isShowPopToday = false;
	}

	private void CheckAndPopShow()
	{
		if (IsCheckCardValidity())
		{
			ModelFacade4All.GetModel<ModelCommand>();
			ModelCommand.AddEasyCommand(CommandPool.Instance.GetCommand<CommandVIPCardShow>(), CommandConst.CommandPriority.VIPCardShow);
		}
	}

	private void PopShowBuyReward(VIPCardIds id, bool isFirst)
	{
		ModelItem model = ModelFacade4All.GetModel<ModelItem>();
		MonthlyWeeklyCard monthlyWeeklyCard = PbConfigManager.GetTables().TbMonthlyWeeklyCard.Get((int)id);
		if (monthlyWeeklyCard == null)
		{
			return;
		}
		foreach (KeyValuePair<int, int> instantlyreward in monthlyWeeklyCard.Instantlyrewards)
		{
			model.AddItemPopShow(instantlyreward.Key, instantlyreward.Value);
		}
		if (isFirst)
		{
			foreach (KeyValuePair<int, int> everdayreward in monthlyWeeklyCard.Everdayrewards)
			{
				model.AddItemPopShow(everdayreward.Key, everdayreward.Value);
			}
		}
		Req_SetWeekMonthCardInfo();
		model.CheckQueuePopShow();
	}

	public long GetVIPEndTime(VIPCardIds id)
	{
		if (_cardSCInfo.ContainsKey(id))
		{
			return _cardSCInfo.get_Item(id).ExpireTime;
		}
		return 0L;
	}

	public bool GetVIPEndTimeStr(VIPCardIds id, out string timeStr)
	{
		timeStr = string.Empty;
		long vIPEndTime = GetVIPEndTime(id);
		long serverTimeStampMs = Util.GetServerTimeStampMs();
		long num = vIPEndTime - serverTimeStampMs;
		if (num <= 0)
		{
			LocalizationManager.Instance.TryGetLanguage(165007uL, out var value);
			timeStr = "<color=#C9CACD>" + value + "</color>";
			return false;
		}
		string language = LocalizationManager.Instance.GetLanguage(165006uL);
		timeStr = string.Format(language, UIUtils.TimeSpan2String(TimeSpan.FromMilliseconds(num)));
		return true;
	}

	public bool TryGetVIPInfo(VIPCardIds id, out VIPCardInfo info)
	{
		info = default;
		if (_cardSCInfo.ContainsKey(id))
		{
			info = _cardSCInfo.get_Item(id);
		}
		else if (PbConfigManager.GetTables().TbMonthlyWeeklyCard.Get((int)id) != null)
		{
			info.Id = id;
			_cardSCInfo.Add(id, info);
		}
		return info.Id != 0;
	}

	public bool IsCheckCardValidity()
	{
		if (_isShowPopToday)
		{
			return false;
		}
		long serverTimeStampMs = Util.GetServerTimeStampMs();
		bool flag = false;
		foreach (VIPCardInfo value in _cardSCInfo.Values)
		{
			if (value.ExpireTime > serverTimeStampMs)
			{
				flag = true;
			}
		}
		if (!flag)
		{
			return false;
		}
		return true;
	}

	public void Req_SetWeekMonthCardInfo()
	{
		CS_SetWeekMonthCardInfo cS_SetWeekMonthCardInfo = GenericPool<CS_SetWeekMonthCardInfo>.Get();
		_isShowPopToday = true;
		cS_SetWeekMonthCardInfo.IsPopup = true;
		NetManager.Instance.Send(cS_SetWeekMonthCardInfo);
		GenericPool<CS_SetWeekMonthCardInfo>.Release(cS_SetWeekMonthCardInfo, collectionCheck: false);
	}

	private void On_SC_SetWeekMonthCardInfo(IMessage message)
	{
		SC_SetWeekMonthCardInfo sC_SetWeekMonthCardInfo = GenericPool<SC_SetWeekMonthCardInfo>.Get();
		_isShowPopToday = sC_SetWeekMonthCardInfo.IsPopup;
	}

	private void On_SC_WeekMonthCardInfoNotify(IMessage message)
	{
		SC_WeekMonthCardInfoNotify sC_WeekMonthCardInfoNotify = (SC_WeekMonthCardInfoNotify)message;
		_cardSCInfo.Clear();
		for (int i = 0; i < sC_WeekMonthCardInfoNotify.Cards.Count; i++)
		{
			WeekMonthCardInfo weekMonthCardInfo = sC_WeekMonthCardInfoNotify.Cards.get_Item(i);
			if (!Enum.IsDefined(typeof(VIPCardIds), weekMonthCardInfo.CarId))
			{
				CSnapLogInstance.Error("这个id没有在枚举中 id:" + weekMonthCardInfo.CarId);
				continue;
			}
			VIPCardInfo value = new VIPCardInfo
			{
				Id = (VIPCardIds)weekMonthCardInfo.CarId,
				ExpireTime = weekMonthCardInfo.ExpireTime
			};
			_cardSCInfo.Add(value.Id, value);
		}
		_isShowPopToday = sC_WeekMonthCardInfoNotify.IsPopup;
		Signals.Get<UpdateVipCardSignal>().Dispatch();
		CheckAndPopShow();
	}

	private void On_SC_WeekMonthCardInstantlyRewardNotify(IMessage message)
	{
		SC_WeekMonthCardInstantlyRewardNotify sC_WeekMonthCardInstantlyRewardNotify = (SC_WeekMonthCardInstantlyRewardNotify)message;
		VIPCardInfo info;
		if (!Enum.IsDefined(typeof(VIPCardIds), sC_WeekMonthCardInstantlyRewardNotify.RewardInfo.CardId))
		{
			CSnapLogInstance.Error("这个id没有在枚举中 id:" + sC_WeekMonthCardInstantlyRewardNotify.RewardInfo.CardId);
		}
		else if (TryGetVIPInfo((VIPCardIds)sC_WeekMonthCardInstantlyRewardNotify.RewardInfo.CardId, out info))
		{
			long serverTimeStampMs = Util.GetServerTimeStampMs();
			bool isFirst = info.ExpireTime < serverTimeStampMs;
			info.ExpireTime = sC_WeekMonthCardInstantlyRewardNotify.ExpireTime;
			_cardSCInfo.set_Item(info.Id, info);
			Signals.Get<UpdateVipCardSignal>().Dispatch();
			PopShowBuyReward(info.Id, isFirst);
		}
	}

	private void On_SC_WeekMonthCardDailyRewardNotify(IMessage message)
	{
		CheckAndPopShow();
	}

	public static string GetFirstSubscribeRewardTipStr(VIPCardIds type)
	{
		Tables tables = PbConfigManager.GetTables();
		MonthlyWeeklyCard monthlyWeeklyCard = tables.TbMonthlyWeeklyCard.Get((int)type);
		if (monthlyWeeklyCard != null)
		{
			foreach (KeyValuePair<int, int> firstlySubscribeReward in monthlyWeeklyCard.FirstlySubscribeRewards)
			{
				int key = firstlySubscribeReward.Key;
				int value = firstlySubscribeReward.Value;
				ItemsBase itemsBase = tables.TbItemsBase.Get(key);
				if (itemsBase != null)
				{
					string language = LocalizationManager.Instance.GetLanguage((ulong)itemsBase.Name);
					return string.Format(LocalizationManager.Instance.GetLanguage(8503uL), language, value);
				}
			}
		}
		return "";
	}

	public bool GetSubscribed(VIPCardIds type)
	{
		return true;
	}

	public static void PopSubscribeWindow(VIPCardIds type)
	{
		StoreVIPCardSubscribeRulePanelParam storeVIPCardSubscribeRulePanelParam = GenericPool<StoreVIPCardSubscribeRulePanelParam>.Get();
		storeVIPCardSubscribeRulePanelParam.CardType = type;
		MonoSingleton<UIViewManager>.Instance.OpenScreen("StoreVIPCardSubscribeRulePanelController", storeVIPCardSubscribeRulePanelParam);
		GenericPool<StoreVIPCardSubscribeRulePanelParam>.Release(storeVIPCardSubscribeRulePanelParam);
	}

	public void ReqSubscribe(VIPCardIds type)
	{
	}
}
