#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Client;
using CSnap.Core;
using Google.Protobuf;
using ProtoCsmsg;
using ProtoObject;
using cfg.common;

namespace Model;

public class ModelActOnlineReward : ModelBase
{
	private Dictionary<int, OnlineRewardInfo> _onlineRewardInfo = new Dictionary<int, OnlineRewardInfo>();

	private Dictionary<int, List<OnlineReward>> _onlineRewardTBInfo = new Dictionary<int, List<OnlineReward>>();

	protected override void Ctor()
	{
		BindServerMessage(typeof(SC_OnlineActivitiesInfo), On_SC_OnlineActivitiesInfo);
		BindServerMessage(typeof(SC_GainOnlineReward), On_SC_GainOnlineReward);
	}

	protected override void Dtor()
	{
		UnbindServerMessage(typeof(SC_OnlineActivitiesInfo), On_SC_OnlineActivitiesInfo);
		UnbindServerMessage(typeof(SC_GainOnlineReward), On_SC_GainOnlineReward);
	}

	protected override void OnReset()
	{
		_onlineRewardInfo.Clear();
		_onlineRewardTBInfo.Clear();
	}

	public bool TryGetonlineRewardInfo(int actId, out OnlineRewardInfo info)
	{
		if (_onlineRewardInfo.ContainsKey(actId))
		{
			info = _onlineRewardInfo.get_Item(actId);
			return true;
		}
		info = null;
		return false;
	}

	public bool TryGetonlineRewardTBInfo(int actId, out List<OnlineReward> info)
	{
		if (_onlineRewardTBInfo.ContainsKey(actId))
		{
			info = _onlineRewardTBInfo.get_Item(actId);
			return true;
		}
		info = new List<OnlineReward>();
		List<OnlineReward> dataList = PbConfigManager.GetTables().TbOnlineReward.DataList;
		for (int i = 0; i < dataList.Count; i++)
		{
			OnlineReward onlineReward = dataList.get_Item(i);
			if (onlineReward.ActivityId == actId)
			{
				info.Add(onlineReward);
			}
		}
		if (info.Count > 0)
		{
			_onlineRewardTBInfo.Add(actId, info);
			return true;
		}
		info = null;
		return false;
	}

	public int GetRedDot(int actId)
	{
		TryGetonlineRewardInfo(actId, out var info);
		if (info == null)
		{
			return 0;
		}
		TryGetonlineRewardTBInfo(actId, out var info2);
		if (info2 == null)
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < info2.Count; i++)
		{
			OnlineReward onlineReward = info2.get_Item(i);
			if (!info.HasGainId.Contains(onlineReward.Id))
			{
				int num2 = onlineReward.Time * 60 * 1000;
				long num3 = Util.GetServerTimeStampMs() - info.BeginTime;
				long num4 = info.AccumulateTime + num3;
				if ((int)((num2 - num4) / 1000) <= 0)
				{
					num++;
				}
			}
		}
		return num;
	}

	public void UpdateActivity(int actId)
	{
		if (ModelFacade4All.GetModel<ModelRedDot>().GetRedDotNumByName("MAIN_ACTIVITY") <= 0 && GetRedDot(actId) > 0)
		{
			ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.MainActivity);
		}
	}

	public void Req_GainOnlineReward(int actId, int rewardId)
	{
		CS_GainOnlineReward cS_GainOnlineReward = GenericPool<CS_GainOnlineReward>.Get();
		cS_GainOnlineReward.ActivityId = actId;
		cS_GainOnlineReward.RewardId = rewardId;
		NetManager.Instance.Send(cS_GainOnlineReward);
		GenericPool<CS_GainOnlineReward>.Release(cS_GainOnlineReward, collectionCheck: false);
		CSnapLogInstance.Publish($"[ModelActOnlineReward] 在线奖励领取 actId:{actId} rewardId:{rewardId} 引导中：{MonoSingleton<GuideManager>.Instance.Guiding}");
		if (!MonoSingleton<GuideManager>.Instance.Guiding)
		{
			MonoSingleton<DataAnalyticsManager>.Instance.DAMicaEvent_Online_Reward_Get();
		}
	}

	private void On_SC_OnlineActivitiesInfo(IMessage message)
	{
		SC_OnlineActivitiesInfo sC_OnlineActivitiesInfo = (SC_OnlineActivitiesInfo)message;
		_onlineRewardInfo.Clear();
		for (int i = 0; i < sC_OnlineActivitiesInfo.Infos.Count; i++)
		{
			OnlineRewardInfo onlineRewardInfo = sC_OnlineActivitiesInfo.Infos.get_Item(i);
			_onlineRewardInfo.Add(onlineRewardInfo.ActivityId, onlineRewardInfo);
			Signals.Get<UpdateActOnlineRewardInfoSignal>().Dispatch(onlineRewardInfo.ActivityId);
		}
		ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.MainActivity);
	}

	private void On_SC_GainOnlineReward(IMessage message)
	{
		SC_GainOnlineReward sC_GainOnlineReward = (SC_GainOnlineReward)message;
		if (sC_GainOnlineReward.ErrorCode != 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_GainOnlineReward.ErrorCode);
			return;
		}
		if (_onlineRewardInfo.ContainsKey(sC_GainOnlineReward.ActivityId))
		{
			_onlineRewardInfo.get_Item(sC_GainOnlineReward.ActivityId).HasGainId.AddRange(sC_GainOnlineReward.RewardId);
			Signals.Get<UpdateActGainOnlineRewardSignal>().Dispatch(sC_GainOnlineReward.ActivityId, sC_GainOnlineReward.RewardId);
		}
		ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.MainActivity);
	}
}
