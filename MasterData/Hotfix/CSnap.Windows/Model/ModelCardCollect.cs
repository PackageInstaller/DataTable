using System;
using System.Collections.Generic;
using System.Linq;
using CSnap.Client;
using CSnap.Core;
using Google.Protobuf;
using ProtoCsmsg;
using ProtoObject;
using cfg.common;

namespace Model;

public class ModelCardCollect : ModelBase
{
	private Dictionary<int, int> cardDic = new Dictionary<int, int>();

	private Dictionary<int, int> rewardDic = new Dictionary<int, int>();

	private Dictionary<uint, UserActivityCardInfo> friendDic = new Dictionary<uint, UserActivityCardInfo>();

	private List<PresentCardRecord> sendRecord = new List<PresentCardRecord>();

	private List<PresentCardRecord> reciveRecord = new List<PresentCardRecord>();

	private int _curSelectCardId;

	private bool needCheckShow;

	private List<int> showList = new List<int>();

	protected override void Ctor()
	{
		BindServerMessage(typeof(SC_PresentCardRsp), On_SC_PresendCardRsp);
		BindServerMessage(typeof(SC_GetPresentRecordsRsp), On_SC_GetPresentRecordsRsp);
		BindServerMessage(typeof(SC_UserCardInfoNotify), On_SC_UserCardInfoNotify);
		BindServerMessage(typeof(SC_QueryUserCardInfoRsp), On_SC_QueryUserCardInfoRsp);
		BindServerMessage(typeof(SC_GainCollectCardRewardRsp), On_SC_GainCollectCardRewardRsp);
		BindServerMessage(typeof(SC_SetPresentRecordsRsp), On_SC_SetPresentRecordsRsp);
		Signals.Get<CardCollectGiveItemSelectSignal>().AddListener(SetSelect);
	}

	protected override void Dtor()
	{
		UnbindServerMessage(typeof(SC_PresentCardRsp), On_SC_PresendCardRsp);
		UnbindServerMessage(typeof(SC_GetPresentRecordsRsp), On_SC_GetPresentRecordsRsp);
		UnbindServerMessage(typeof(SC_UserCardInfoNotify), On_SC_UserCardInfoNotify);
		UnbindServerMessage(typeof(SC_QueryUserCardInfoRsp), On_SC_QueryUserCardInfoRsp);
		UnbindServerMessage(typeof(SC_GainCollectCardRewardRsp), On_SC_GainCollectCardRewardRsp);
		UnbindServerMessage(typeof(SC_SetPresentRecordsRsp), On_SC_SetPresentRecordsRsp);
		Signals.Get<CardCollectGiveItemSelectSignal>().RemoveListener(SetSelect);
	}

	protected override void OnReset()
	{
	}

	private void SetSelect(int id, int index)
	{
		_curSelectCardId = id;
	}

	public int GetSelectCard()
	{
		return _curSelectCardId;
	}

	private void On_SC_SetPresentRecordsRsp(IMessage iMsg)
	{
		_ = (SC_SetPresentRecordsRsp)iMsg;
		Signals.Get<ReciveRecordRefrshRedDot>().Dispatch();
	}

	private void On_SC_PresendCardRsp(IMessage iMsg)
	{
		SC_PresentCardRsp sC_PresentCardRsp = (SC_PresentCardRsp)iMsg;
		if (sC_PresentCardRsp.ErrCode != 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_PresentCardRsp.ErrCode);
		}
		else
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(193019uL);
		}
		Req_GetPresendRecord();
	}

	private void On_SC_GetPresentRecordsRsp(IMessage iMsg)
	{
		sendRecord.Clear();
		reciveRecord.Clear();
		SC_GetPresentRecordsRsp sC_GetPresentRecordsRsp = (SC_GetPresentRecordsRsp)iMsg;
		if (sC_GetPresentRecordsRsp.ErrorCode != 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_GetPresentRecordsRsp.ErrorCode);
		}
		foreach (PresentCardRecord record in sC_GetPresentRecordsRsp.Records)
		{
			if (record.FromUid == ModelFacade4All.GetModel<ModelPlayer>().UserData.userId)
			{
				sendRecord.Add(record);
			}
			else if (record.CardItemId != 0)
			{
				record.ToUid = ModelFacade4All.GetModel<ModelPlayer>().UserData.userId;
				reciveRecord.Add(record);
			}
		}
		sendRecord.Reverse();
		reciveRecord.Reverse();
		Signals.Get<ReciveRecordRefrshRedDot>().Dispatch();
	}

	private void On_SC_UserCardInfoNotify(IMessage iMsg)
	{
		SC_UserCardInfoNotify sC_UserCardInfoNotify = (SC_UserCardInfoNotify)iMsg;
		if (!needCheckShow)
		{
			cardDic.Clear();
		}
		foreach (ActivityCardInfo item in sC_UserCardInfoNotify.UserActivityCardInfo.ActivityCardInfo)
		{
			foreach (CardInfo item2 in item.CardInfo)
			{
				if (cardDic.ContainsKey(item2.ItemId))
				{
					int num = cardDic.get_Item(item2.ItemId);
					if (item2.Count - num > 0 && needCheckShow)
					{
						showList.Add(item2.ItemId);
					}
				}
				else if (needCheckShow)
				{
					showList.Add(item2.ItemId);
				}
				cardDic.set_Item(item2.ItemId, item2.Count);
			}
			rewardDic.set_Item(item.Id, item.RewardCount);
		}
		if (needCheckShow)
		{
			Signals.Get<CardCollectRefreshUISignal>().Dispatch(showList);
			showList.Clear();
		}
		else
		{
			Signals.Get<CardCollectRefreshUISignal>().Dispatch(null);
		}
		Req_GetPresendRecord();
	}

	private void On_SC_QueryUserCardInfoRsp(IMessage iMsg)
	{
		SC_QueryUserCardInfoRsp sC_QueryUserCardInfoRsp = (SC_QueryUserCardInfoRsp)iMsg;
		if (sC_QueryUserCardInfoRsp.ErrCode != 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_QueryUserCardInfoRsp.ErrCode);
		}
		foreach (UserActivityCardInfo item in sC_QueryUserCardInfoRsp.UserActivityCardInfo)
		{
			friendDic.set_Item(item.Uid, item);
		}
		Signals.Get<CardCollectScrollRefreshSignal>().Dispatch();
	}

	private void On_SC_GainCollectCardRewardRsp(IMessage iMsg)
	{
		SC_GainCollectCardRewardRsp sC_GainCollectCardRewardRsp = (SC_GainCollectCardRewardRsp)iMsg;
		if (sC_GainCollectCardRewardRsp.ErrCode != 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_GainCollectCardRewardRsp.ErrCode);
		}
	}

	public void Req_PresendCard(uint uid, int cardid, int actId)
	{
		CS_PresentCardReq cS_PresentCardReq = GenericPool<CS_PresentCardReq>.Get();
		cS_PresentCardReq.ToUid = uid;
		cS_PresentCardReq.CardItemId = cardid;
		cS_PresentCardReq.Id = actId;
		NetManager.Instance.Send(cS_PresentCardReq);
		GenericPool<CS_PresentCardReq>.Release(cS_PresentCardReq, collectionCheck: false);
	}

	public void Req_GetPresendRecord()
	{
		CS_GetPresentRecordsReq cS_GetPresentRecordsReq = GenericPool<CS_GetPresentRecordsReq>.Get();
		NetManager.Instance.Send(cS_GetPresentRecordsReq);
		GenericPool<CS_GetPresentRecordsReq>.Release(cS_GetPresentRecordsReq, collectionCheck: false);
	}

	public void Req_ExchangeReward(int _actId)
	{
		CS_GainCollectCardRewardReq cS_GainCollectCardRewardReq = GenericPool<CS_GainCollectCardRewardReq>.Get();
		cS_GainCollectCardRewardReq.Id = _actId;
		NetManager.Instance.Send(cS_GainCollectCardRewardReq);
		GenericPool<CS_GainCollectCardRewardReq>.Release(cS_GainCollectCardRewardReq, collectionCheck: false);
	}

	public void CheckFriendMsg()
	{
		List<uint> viewTypeList = ModelFacade4All.GetModel<ModelFriend>().GetViewTypeList(FRIEND_VIEW_TYPE.ViewFriend);
		if (viewTypeList.Count == 0)
		{
			return;
		}
		List<uint> list = new List<uint>();
		foreach (uint item in viewTypeList)
		{
			list.Add(item);
		}
		Req_QueryFriendMsg(viewTypeList);
	}

	public void Req_QueryFriendMsg(List<uint> uids)
	{
		CS_QueryUserCardInfoReq cS_QueryUserCardInfoReq = GenericPool<CS_QueryUserCardInfoReq>.Get();
		cS_QueryUserCardInfoReq.Uids.Clear();
		for (int i = 0; i < uids.Count; i++)
		{
			if (cS_QueryUserCardInfoReq.Uids.Count > 3)
			{
				cS_QueryUserCardInfoReq.Uids.Add(uids.get_Item(i));
				NetManager.Instance.Send(cS_QueryUserCardInfoReq);
				cS_QueryUserCardInfoReq.Uids.Clear();
			}
			else
			{
				cS_QueryUserCardInfoReq.Uids.Add(uids.get_Item(i));
			}
		}
		if (cS_QueryUserCardInfoReq.Uids.Count > 0)
		{
			NetManager.Instance.Send(cS_QueryUserCardInfoReq);
		}
		GenericPool<CS_QueryUserCardInfoReq>.Release(cS_QueryUserCardInfoReq, collectionCheck: false);
	}

	public int GetSingleCardCount(int itemID)
	{
		if (cardDic.ContainsKey(itemID))
		{
			return cardDic.get_Item(itemID);
		}
		return (int)ModelFacade4All.GetModel<ModelItem>().GetItemCount(itemID);
	}

	public int GetFriendCardCount(uint uid, int cardID)
	{
		if (!friendDic.ContainsKey(uid))
		{
			return 0;
		}
		foreach (ActivityCardInfo item in friendDic.get_Item(uid).ActivityCardInfo)
		{
			foreach (CardInfo item2 in item.CardInfo)
			{
				if (item2.ItemId == cardID)
				{
					return item2.Count;
				}
			}
		}
		return 0;
	}

	public List<int> GetActCarIDList(int stageId)
	{
		return PbConfigManager.GetTables().TbOpenServerCelebration.Get(stageId)?.Itemlist;
	}

	public int GetCardStage(int cardID)
	{
		for (int i = 0; i < PbConfigManager.GetTables().TbOpenServerCelebration.DataList.Count; i++)
		{
			if (GetActCarIDList(PbConfigManager.GetTables().TbOpenServerCelebration.DataList.get_Item(i).Id).Contains(cardID))
			{
				return i + 1;
			}
		}
		return 0;
	}

	public int GetMasterCardCount()
	{
		return (int)ModelFacade4All.GetModel<ModelItem>().GetItemCount(90125);
	}

	public int GetExchangeTimes(int stage)
	{
		if (rewardDic.ContainsKey(stage))
		{
			return rewardDic.get_Item(stage);
		}
		return 0;
	}

	public int GetCanExchangeTimes(int stageId)
	{
		OpenServerCelebration openServerCelebration = PbConfigManager.GetTables().TbOpenServerCelebration.Get(stageId);
		int num = 0;
		if (rewardDic.ContainsKey(stageId))
		{
			num = rewardDic.get_Item(stageId);
		}
		int num2 = openServerCelebration.Limit - num;
		if (num2 <= 0)
		{
			return -1;
		}
		int num3 = (openServerCelebration.Itemlist.All((int key) => cardDic.ContainsKey(key)) ? openServerCelebration.Itemlist.Select((int key) => cardDic.get_Item(key)).Min() : 0);
		if (num3 != 0)
		{
			if (num3 <= num2)
			{
				return num3;
			}
			return num2;
		}
		return 0;
	}

	[Obsolete("获取剩余可兑换次数(废弃的)")]
	public string GetExchangeTimesStr(int stageId)
	{
		OpenServerCelebration tbdata = PbConfigManager.GetTables().TbOpenServerCelebration.Get(stageId);
		int num = 0;
		if (rewardDic.ContainsKey(stageId))
		{
			num = rewardDic.get_Item(stageId);
		}
		int num2 = tbdata.Limit - num;
		int num3 = (tbdata.Itemlist.All((int key) => cardDic.ContainsKey(key)) ? tbdata.Itemlist.Select((int key) => cardDic.get_Item(key)).Min() : 0);
		if (num3 != 0)
		{
			return $"×{((num3 > num2) ? num2 : num3)}";
		}
		return "";
	}

	public List<int> GetAllStageList(int fatherActivityId)
	{
		List<int> fatherAndChildByPlay = ModelFacade4Lobby.GetModel<ModelActivity>().GetFatherAndChildByPlay(fatherActivityId, ActivityPlay.CardCollect);
		List<int> list = new List<int>();
		foreach (OpenServerCelebration data in PbConfigManager.GetTables().TbOpenServerCelebration.DataList)
		{
			if (fatherAndChildByPlay.Contains(data.ActivityId))
			{
				list.Add(data.Id);
			}
		}
		return list;
	}

	public int GetStageState(int actID)
	{
		OpenServerCelebration openServerCelebration = PbConfigManager.GetTables().TbOpenServerCelebration.Get(actID);
		if (openServerCelebration == null)
		{
			return 0;
		}
		long serverTimeStampMs = Util.GetServerTimeStampMs();
		if (openServerCelebration.TimeType == 2)
		{
			long num = ModelFacade4Lobby.GetModel<ModelActivity>().GetActStartTime(openServerCelebration.ActivityId) + (long)(openServerCelebration.StartDay - 1) * 24L * 60 * 60 * 1000;
			long num2 = num + (long)openServerCelebration.DurationDay * 24L * 60 * 60 * 1000;
			if (Util.GetNextServerRefreshUtc(num / 1000) * 1000 - num < 14400000)
			{
				num2 += 86400000;
			}
			num2 = Util.GetNextServerRefreshUtc(num2 / 1000) * 1000 - 86400000;
			if (openServerCelebration.StartDay > 1)
			{
				num = num2 - openServerCelebration.DurationDay * 86400000;
			}
			if (serverTimeStampMs < num)
			{
				return 0;
			}
			if (serverTimeStampMs > num2)
			{
				return 2;
			}
			return 1;
		}
		long num3 = Util.TBConvertToUnixTimestampMs(openServerCelebration.StartTime, isLocalTime: false);
		long num4 = Util.TBConvertToUnixTimestampMs(openServerCelebration.EndTime, isLocalTime: false);
		if (serverTimeStampMs < num3)
		{
			return 0;
		}
		if (serverTimeStampMs > num4)
		{
			return 2;
		}
		return 1;
	}

	public long GetStageLeftTime(int stageId)
	{
		OpenServerCelebration openServerCelebration = PbConfigManager.GetTables().TbOpenServerCelebration.Get(stageId);
		if (openServerCelebration == null)
		{
			return 0L;
		}
		long serverTimeStampMs = Util.GetServerTimeStampMs();
		if (openServerCelebration.TimeType == 2)
		{
			long num = ModelFacade4Lobby.GetModel<ModelActivity>().GetActStartTime(openServerCelebration.ActivityId) + (long)(openServerCelebration.StartDay - 1) * 24L * 60 * 60 * 1000;
			long num2 = num + (long)openServerCelebration.DurationDay * 24L * 60 * 60 * 1000;
			if (Util.GetNextServerRefreshUtc(num / 1000) * 1000 - num < 14400000)
			{
				num2 += 86400000;
			}
			num2 = Util.GetNextServerRefreshUtc(num2 / 1000) * 1000 - 86400000;
			if (openServerCelebration.StartDay > 1)
			{
				num = num2 - openServerCelebration.DurationDay * 86400000;
			}
			return num2 - serverTimeStampMs;
		}
		return Util.TBConvertToUnixTimestampMs(openServerCelebration.EndTime, isLocalTime: false) - serverTimeStampMs;
	}

	public int GetStateByActID(int activityID)
	{
		foreach (OpenServerCelebration data in PbConfigManager.GetTables().TbOpenServerCelebration.DataList)
		{
			if (data.ActivityId != activityID)
			{
				continue;
			}
			long serverTimeStampMs = Util.GetServerTimeStampMs();
			long num = Util.TBConvertToUnixTimestampMs(data.StartTime, isLocalTime: false);
			long num2 = Util.TBConvertToUnixTimestampMs(data.EndTime, isLocalTime: false);
			if (data.TimeType == 2)
			{
				num = ModelFacade4Lobby.GetModel<ModelActivity>().GetActStartTime(data.ActivityId) + (long)(data.StartDay - 1) * 24L * 60 * 60 * 1000;
				num2 = num + (long)data.DurationDay * 24L * 60 * 60 * 1000;
				if (Util.GetNextServerRefreshUtc(num / 1000) * 1000 - num < 14400000)
				{
					num2 += 86400000;
				}
				num2 = Util.GetNextServerRefreshUtc(num2 / 1000) * 1000 - 86400000;
				if (data.StartDay > 1)
				{
					num2 -= 86400000;
					num = num2 - data.DurationDay * 86400000;
				}
			}
			if (serverTimeStampMs >= num && serverTimeStampMs < num2)
			{
				return data.Id;
			}
		}
		return 0;
	}

	public List<PresentCardRecord> GetRecord(int type)
	{
		if (type == 0)
		{
			return sendRecord;
		}
		return reciveRecord;
	}

	public uint GetRecordUserId()
	{
		if (reciveRecord.Count == 0)
		{
			return 0u;
		}
		return reciveRecord.get_Item(0).FromUid;
	}

	public int GetRecordRedDot()
	{
		foreach (PresentCardRecord item in reciveRecord)
		{
			if (item.IsNew)
			{
				return 1;
			}
		}
		return 0;
	}

	public void SetRecordRedDot()
	{
		CS_SetPresentRecordsReq cS_SetPresentRecordsReq = GenericPool<CS_SetPresentRecordsReq>.Get();
		cS_SetPresentRecordsReq.Indexs.Clear();
		foreach (PresentCardRecord item in reciveRecord)
		{
			if (item.IsNew)
			{
				item.IsNew = false;
				cS_SetPresentRecordsReq.Indexs.Add(item.Index);
			}
		}
		if (cS_SetPresentRecordsReq.Indexs.Count > 0)
		{
			NetManager.Instance.Send(cS_SetPresentRecordsReq);
		}
		GenericPool<CS_SetPresentRecordsReq>.Release(cS_SetPresentRecordsReq, collectionCheck: false);
	}

	public int GetRedDot(int actId)
	{
		int recordRedDot = GetRecordRedDot();
		int num = 0;
		List<OpenServerCelebration> dataList = PbConfigManager.GetTables().TbOpenServerCelebration.DataList;
		int num2 = 0;
		foreach (OpenServerCelebration item in dataList)
		{
			if (GetStageState(item.Id) == 0)
			{
				continue;
			}
			if (item.ActivityId == actId)
			{
				int canExchangeTimes = GetCanExchangeTimes(item.Id);
				if (canExchangeTimes > 0)
				{
					num += canExchangeTimes;
				}
			}
			int num3 = (int)ModelFacade4All.GetModel<ModelItem>().GetItemCount(item.Cardpacket);
			num2 += num3;
		}
		ModelRedDot.eActivityRedType eActivityRedType = ModelRedDot.eActivityRedType.Begin;
		if (num > 0)
		{
			eActivityRedType |= ModelRedDot.eActivityRedType.GetReward;
		}
		if (recordRedDot + num2 > 0)
		{
			eActivityRedType |= ModelRedDot.eActivityRedType.Other;
		}
		return (int)eActivityRedType;
	}

	public void SetCheckShow(bool needShow)
	{
		needCheckShow = needShow;
	}
}
