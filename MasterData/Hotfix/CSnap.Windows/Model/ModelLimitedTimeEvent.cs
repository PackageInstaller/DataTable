using System.Collections.Generic;
using System.Linq;
using CSnap.Client;
using Google.Protobuf;
using Newtonsoft.Json;
using ProtoCsmsg;
using ProtoObject;
using cfg.common;

namespace Model;

public class ModelLimitedTimeEvent : ModelBase
{
	private LimitedTimeEventInfoList _dataInfo;

	private Dictionary<int, ActivityBattleLimitExtraDropInfo> infos = new Dictionary<int, ActivityBattleLimitExtraDropInfo>();

	protected override void Ctor()
	{
		BindServerMessage(typeof(SC_NotifyAllActivityBattleLimitDrop), On_SC_NotifyAllActivityBattleLimitDrop);
	}

	protected override void Dtor()
	{
		UnbindServerMessage(typeof(SC_NotifyAllActivityBattleLimitDrop), On_SC_NotifyAllActivityBattleLimitDrop);
	}

	private void On_SC_NotifyAllActivityBattleLimitDrop(IMessage iMsg)
	{
		infos.Clear();
		foreach (KeyValuePair<int, ActivityBattleLimitExtraDropInfo> activityLimitDropInfo in ((SC_NotifyAllActivityBattleLimitDrop)iMsg).ActivityLimitDropInfos)
		{
			infos.set_Item(activityLimitDropInfo.Key, activityLimitDropInfo.Value);
		}
	}

	protected override void OnReset()
	{
		_dataInfo = null;
	}

	public int GetIsBattleStage(int _actId)
	{
		List<ActivityBattleLimitExtraDrop> dataList = PbConfigManager.GetTables().TbActivityBattleLimitExtraDrop.DataList;
		int result = -1;
		List<ActivityBattleLimitExtraDrop> list = new List<ActivityBattleLimitExtraDrop>();
		foreach (ActivityBattleLimitExtraDrop item in dataList)
		{
			if (item.ActivityId == _actId)
			{
				list.Add(item);
			}
		}
		long serverTimeStampMs = Util.GetServerTimeStampMs();
		foreach (ActivityBattleLimitExtraDrop item2 in list)
		{
			long num = Util.TBConvertToUnixTimestampMs(item2.StartTime, isLocalTime: false);
			long num2 = Util.TBConvertToUnixTimestampMs(item2.EndTime, isLocalTime: false);
			if (serverTimeStampMs >= num && serverTimeStampMs < num2)
			{
				result = item2.Id;
				return item2.Id;
			}
		}
		return result;
	}

	public int GetPreviewRewardItemId(int _actId)
	{
		List<ActivityBattleLimitExtraDrop> dataList = PbConfigManager.GetTables().TbActivityBattleLimitExtraDrop.DataList;
		int result = -1;
		List<ActivityBattleLimitExtraDrop> list = new List<ActivityBattleLimitExtraDrop>();
		foreach (ActivityBattleLimitExtraDrop item in dataList)
		{
			if (item.ActivityId == _actId)
			{
				list.Add(item);
			}
		}
		long serverTimeStampMs = Util.GetServerTimeStampMs();
		long num = long.MaxValue;
		foreach (ActivityBattleLimitExtraDrop item2 in list)
		{
			long num2 = Util.TBConvertToUnixTimestampMs(item2.StartTime, isLocalTime: false);
			if (num2 > serverTimeStampMs && num2 < num)
			{
				num = num2;
				result = item2.Id;
			}
		}
		return result;
	}

	public List<RewardData> GetPreviewRewardList(int _actId, int battleId)
	{
		ActivityBattleLimitExtraDrop activityBattleLimitExtraDrop = PbConfigManager.GetTables().TbActivityBattleLimitExtraDrop.Get(battleId);
		new RewardData((uint)activityBattleLimitExtraDrop.Reward.First().Key, activityBattleLimitExtraDrop.Reward.First().Value);
		List<RewardData> list = new List<RewardData>();
		if (infos.ContainsKey(_actId))
		{
			ActivityBattleLimitExtraDropInfo activityBattleLimitExtraDropInfo = infos.get_Item(_actId);
			if (activityBattleLimitExtraDropInfo.LimitDropInfos.ContainsKey(battleId))
			{
				UBattleLimitExtraDropInfo uBattleLimitExtraDropInfo = activityBattleLimitExtraDropInfo.LimitDropInfos.get_Item(battleId);
				for (int i = 0; i < uBattleLimitExtraDropInfo.Count; i++)
				{
					foreach (KeyValuePair<int, int> item in activityBattleLimitExtraDrop.Reward)
					{
						list.Add(new RewardData((uint)item.Key, item.Value));
					}
				}
			}
		}
		return list;
	}

	public int GetMaxCount(int battleId)
	{
		return PbConfigManager.GetTables().TbActivityBattleLimitExtraDrop.Get(battleId)?.MaxCount ?? 0;
	}

	public int GetCurCount(int _actId, int battleId)
	{
		if (infos.ContainsKey(_actId))
		{
			ActivityBattleLimitExtraDropInfo activityBattleLimitExtraDropInfo = infos.get_Item(_actId);
			if (activityBattleLimitExtraDropInfo.LimitDropInfos.ContainsKey(battleId))
			{
				return activityBattleLimitExtraDropInfo.LimitDropInfos.get_Item(battleId).Count;
			}
		}
		return 0;
	}

	public long GetNextBattleStageStartTime(int previewId)
	{
		ActivityBattleLimitExtraDrop activityBattleLimitExtraDrop = PbConfigManager.GetTables().TbActivityBattleLimitExtraDrop.Get(previewId);
		if (activityBattleLimitExtraDrop != null)
		{
			return Util.TBConvertToUnixTimestampMs(activityBattleLimitExtraDrop.StartTime, isLocalTime: false);
		}
		return 0L;
	}

	public LimitedTimeEventInfo GetCurOpenInfo()
	{
		if (_dataInfo == null)
		{
			return null;
		}
		return _dataInfo.GetCurOpenInfo();
	}

	public LimitedTimeEventInfo GetNextOpenInfo()
	{
		if (_dataInfo == null)
		{
			return null;
		}
		return _dataInfo.GetNextOpenInfo();
	}

	public void SetSettingLoginData(string data)
	{
		_dataInfo = Str2LimitedTimeEventInfo(data);
	}

	public void SetSettingAddData(string data)
	{
		_dataInfo = Str2LimitedTimeEventInfo(data);
	}

	public LimitedTimeEventInfoList Str2LimitedTimeEventInfo(string jsonString)
	{
		LimitedTimeEventInfoList? limitedTimeEventInfoList = JsonConvert.DeserializeObject<LimitedTimeEventInfoList>(jsonString);
		limitedTimeEventInfoList.InitializeAndSort();
		return limitedTimeEventInfoList;
	}
}
