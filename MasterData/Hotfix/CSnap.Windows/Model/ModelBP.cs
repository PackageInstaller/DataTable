#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Client;
using CSnap.Core;
using Google.Protobuf;
using ProtoCsmsg;
using ProtoObject;
using cfg.common;

namespace Model;

public class ModelBP : ModelBase
{
	private Dictionary<int, ActivityBpInfos> _bpDatas = new Dictionary<int, ActivityBpInfos>();

	private Dictionary<int, List<int>> _bpConfig = new Dictionary<int, List<int>>();

	private Dictionary<int, int> _bpLevelConfig = new Dictionary<int, int>();

	private Dictionary<int, Task> _bpTasks = new Dictionary<int, Task>();

	private Dictionary<int, List<int>> _bpRewardGroup = new Dictionary<int, List<int>>();

	protected override void Ctor()
	{
		BindServerMessage(typeof(SC_ActivityBpLoginInfo), On_SC_ActivityBpLoginInfo);
		BindServerMessage(typeof(SC_UpdateActivityBp), On_SC_UpdateActivityBp);
		BindServerMessage(typeof(SC_BuyBpExp), On_SC_BuyBpExp);
		BindServerMessage(typeof(SC_GainBpLevelReward), On_SC_GainBpLevelReward);
		BindServerMessage(typeof(SC_GainAllBpReward), On_SC_GainAllBpReward);
		Signals.Get<BPMissionChange>().AddListener(OnBPMissionChange);
	}

	protected override void Dtor()
	{
		Signals.Get<BPMissionChange>().RemoveListener(OnBPMissionChange);
	}

	protected override void OnReset()
	{
		_bpDatas.Clear();
		_bpConfig.Clear();
		_bpLevelConfig.Clear();
	}

	public ActivityBpInfos GetInitActivityBpInfos(int actId)
	{
		ActivityBpInfos activityBpInfos = new ActivityBpInfos();
		activityBpInfos.ActivityId = actId;
		List<int> bPConfig = GetBPConfig(actId);
		for (int i = 0; i < bPConfig.Count; i++)
		{
			int bpId = bPConfig.get_Item(i);
			ActivityBpInfo activityBpInfo = new ActivityBpInfo();
			activityBpInfo.BpId = bpId;
			activityBpInfo.Own = false;
			activityBpInfos.BpInfos.Add(activityBpInfo);
		}
		return activityBpInfos;
	}

	public ActivityBpInfos InitMsgActivityBpInfos(ActivityBpInfos msgData)
	{
		ActivityBpInfos activityBpInfos = new ActivityBpInfos();
		activityBpInfos.ActivityId = msgData.ActivityId;
		activityBpInfos.Level = msgData.Level;
		activityBpInfos.Exp = msgData.Exp;
		activityBpInfos.AccumulateWeekExp = msgData.AccumulateWeekExp;
		List<int> bPConfig = GetBPConfig(msgData.ActivityId);
		for (int i = 0; i < bPConfig.Count; i++)
		{
			int num = bPConfig.get_Item(i);
			ActivityBpInfo activityBpInfo = null;
			for (int j = 0; j < msgData.BpInfos.Count; j++)
			{
				ActivityBpInfo activityBpInfo2 = msgData.BpInfos.get_Item(j);
				if (activityBpInfo2.BpId == num)
				{
					activityBpInfo = activityBpInfo2;
					break;
				}
			}
			if (activityBpInfo == null)
			{
				activityBpInfo = new ActivityBpInfo();
				activityBpInfo.BpId = num;
				activityBpInfo.Own = false;
			}
			activityBpInfos.BpInfos.Add(activityBpInfo);
		}
		return activityBpInfos;
	}

	public List<int> GetBPConfig(int actId)
	{
		if (_bpConfig.ContainsKey(actId))
		{
			return _bpConfig.get_Item(actId);
		}
		List<BPConfig> dataList = PbConfigManager.GetTables().TbBPConfig.DataList;
		List<int> list = new List<int>();
		for (int i = 0; i < dataList.Count; i++)
		{
			BPConfig bPConfig = dataList.get_Item(i);
			if (bPConfig.Belong == actId)
			{
				list.Add(bPConfig.Id);
			}
		}
		if (list.Count > 0)
		{
			list.Sort();
			_bpConfig.set_Item(actId, list);
		}
		return list;
	}

	public BPLevel GetBPLevelConfig(int id)
	{
		if (_bpLevelConfig.ContainsKey(id))
		{
			int key = _bpLevelConfig.get_Item(id);
			return PbConfigManager.GetTables().TbBPLevel.Get(key);
		}
		List<BPLevel> dataList = PbConfigManager.GetTables().TbBPLevel.DataList;
		for (int i = 0; i < dataList.Count; i++)
		{
			if (id == dataList.get_Item(i).Belong)
			{
				_bpLevelConfig.set_Item(id, dataList.get_Item(i).Id);
				return dataList.get_Item(i);
			}
		}
		CSnapLogInstance.Error("没有找到这个活动的等级相关的配置" + id);
		return null;
	}

	public ActivityBpInfos GetBPData(int actId)
	{
		if (!_bpDatas.ContainsKey(actId))
		{
			ActivityBpInfos initActivityBpInfos = GetInitActivityBpInfos(actId);
			_bpDatas.set_Item(actId, initActivityBpInfos);
		}
		return _bpDatas.get_Item(actId);
	}

	public List<BPRewardCellData> GetBPRewardGroup(int actId)
	{
		List<BPRewardCellData> list = new List<BPRewardCellData>();
		BPLevel bPLevelConfig = GetBPLevelConfig(actId);
		if (bPLevelConfig == null)
		{
			return list;
		}
		int levelUplimit = bPLevelConfig.LevelUplimit;
		ActivityBpInfos bPData = GetBPData(actId);
		for (int i = 1; i <= levelUplimit; i++)
		{
			BPRewardCellData bPRewardCellData = new BPRewardCellData();
			bPRewardCellData.actId = actId;
			bPRewardCellData.level = i;
			bPRewardCellData.bpIds = new List<int>();
			for (int j = 0; j < bPData.BpInfos.Count; j++)
			{
				bPRewardCellData.bpIds.Add(bPData.BpInfos.get_Item(j).BpId);
			}
			list.Add(bPRewardCellData);
		}
		return list;
	}

	public int FindNextBPRewardCanReceive(int actId)
	{
		ActivityBpInfos bPData = GetBPData(actId);
		if (bPData == null)
		{
			return -1;
		}
		List<BPRewardCellData> bPRewardGroup = GetBPRewardGroup(actId);
		if (bPRewardGroup.Count <= 0 || bPRewardGroup.get_Item(0).bpIds.Count <= 0)
		{
			return -1;
		}
		for (int i = 0; i < bPRewardGroup.Count; i++)
		{
			BPRewardCellData bPRewardCellData = bPRewardGroup.get_Item(i);
			if (bPData.Level < bPRewardCellData.level)
			{
				return -1;
			}
			if (!IsEmptyReward(bPData.BpInfos.get_Item(0).BpId, bPRewardCellData.level) && !bPData.BpInfos.get_Item(0).HasGainedLevel.Contains(bPRewardCellData.level))
			{
				return i;
			}
			if (bPData.BpInfos.Count >= 2 && bPData.BpInfos.get_Item(1).Own && !IsEmptyReward(bPData.BpInfos.get_Item(1).BpId, bPRewardCellData.level) && !bPData.BpInfos.get_Item(1).HasGainedLevel.Contains(bPRewardCellData.level))
			{
				return i;
			}
		}
		return -1;
	}

	public bool IsEmptyReward(int bpId, int level)
	{
		return PbConfigManager.GetTables().TbBPReward.Get(bpId, level).Reward.Count <= 0;
	}

	public int FindNextBPRewardLevelIndex(int actId)
	{
		ActivityBpInfos bPData = GetBPData(actId);
		if (bPData == null)
		{
			return -1;
		}
		List<BPRewardCellData> bPRewardGroup = GetBPRewardGroup(actId);
		if (bPRewardGroup.Count <= 0 || bPRewardGroup.get_Item(0).bpIds.Count <= 0)
		{
			return -1;
		}
		for (int i = 0; i < bPRewardGroup.Count; i++)
		{
			BPRewardCellData bPRewardCellData = bPRewardGroup.get_Item(i);
			if (bPData.Level < bPRewardCellData.level)
			{
				return i;
			}
		}
		return -1;
	}

	public int GetBPRewardRedDot(int actId)
	{
		if (FindNextBPRewardCanReceive(actId) > -1)
		{
			return 1;
		}
		return 0;
	}

	public void Req_BuyBpExp(int actId, int num)
	{
		CS_BuyBpExp cS_BuyBpExp = GenericPool<CS_BuyBpExp>.Get();
		cS_BuyBpExp.ActivityId = actId;
		cS_BuyBpExp.Num = num;
		NetManager.Instance.Send(cS_BuyBpExp);
		GenericPool<CS_BuyBpExp>.Release(cS_BuyBpExp, collectionCheck: false);
	}

	public void Req_GainBpLevelReward(int actId, int bdId, int level)
	{
		CS_GainBpLevelReward cS_GainBpLevelReward = GenericPool<CS_GainBpLevelReward>.Get();
		cS_GainBpLevelReward.ActivityId = actId;
		cS_GainBpLevelReward.BpId = bdId;
		cS_GainBpLevelReward.Level = level;
		NetManager.Instance.Send(cS_GainBpLevelReward);
		GenericPool<CS_GainBpLevelReward>.Release(cS_GainBpLevelReward, collectionCheck: false);
	}

	public void Req_GainAllBpReward(int actId)
	{
		CS_GainAllBpReward cS_GainAllBpReward = GenericPool<CS_GainAllBpReward>.Get();
		cS_GainAllBpReward.ActivityId = actId;
		NetManager.Instance.Send(cS_GainAllBpReward);
		GenericPool<CS_GainAllBpReward>.Release(cS_GainAllBpReward, collectionCheck: false);
	}

	private void On_SC_ActivityBpLoginInfo(IMessage iMsg)
	{
		SC_ActivityBpLoginInfo sC_ActivityBpLoginInfo = (SC_ActivityBpLoginInfo)iMsg;
		_bpDatas.Clear();
		for (int i = 0; i < sC_ActivityBpLoginInfo.BpInfos.Count; i++)
		{
			ActivityBpInfos activityBpInfos = sC_ActivityBpLoginInfo.BpInfos.get_Item(i);
			_bpDatas.set_Item(activityBpInfos.ActivityId, InitMsgActivityBpInfos(activityBpInfos));
		}
		Signals.Get<BPInitComplete>().Dispatch();
	}

	private void On_SC_UpdateActivityBp(IMessage iMsg)
	{
		SC_UpdateActivityBp sC_UpdateActivityBp = (SC_UpdateActivityBp)iMsg;
		ActivityBpInfos bPData = GetBPData(sC_UpdateActivityBp.ActivityId);
		BPExpRefreshData arg = new BPExpRefreshData
		{
			oldLv = bPData.Level
		};
		bPData.Level = sC_UpdateActivityBp.Level;
		arg.newLv = bPData.Level;
		arg.oldExp = bPData.Exp;
		bPData.Exp = sC_UpdateActivityBp.Exp;
		arg.newExp = bPData.Exp;
		bPData.AccumulateWeekExp = sC_UpdateActivityBp.AccumulateWeekExp;
		Signals.Get<BPLevelChange>().Dispatch(arg);
		Signals.Get<BPRewardChange>().Dispatch(sC_UpdateActivityBp.ActivityId);
	}

	private void On_SC_BuyBpExp(IMessage iMsg)
	{
		SC_BuyBpExp sC_BuyBpExp = (SC_BuyBpExp)iMsg;
		if (sC_BuyBpExp.ErrorCode != 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_BuyBpExp.ErrorCode);
			return;
		}
		ActivityBpInfos bPData = GetBPData(sC_BuyBpExp.ActivityId);
		BPExpRefreshData arg = new BPExpRefreshData
		{
			oldLv = bPData.Level
		};
		bPData.Level += sC_BuyBpExp.Num;
		arg.newLv = bPData.Level;
		arg.oldExp = bPData.Exp;
		arg.newExp = bPData.Exp;
		Signals.Get<BPLevelChange>().Dispatch(arg);
	}

	private void On_SC_GainBpLevelReward(IMessage iMsg)
	{
		SC_GainBpLevelReward sC_GainBpLevelReward = (SC_GainBpLevelReward)iMsg;
		if (sC_GainBpLevelReward.ErrorCode != 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_GainBpLevelReward.ErrorCode);
			return;
		}
		ActivityBpInfos bPData = GetBPData(sC_GainBpLevelReward.ActivityId);
		for (int i = 0; i < bPData.BpInfos.Count; i++)
		{
			ActivityBpInfo activityBpInfo = bPData.BpInfos.get_Item(i);
			if (activityBpInfo.BpId == sC_GainBpLevelReward.BpId)
			{
				activityBpInfo.HasGainedLevel.Add(sC_GainBpLevelReward.Level);
			}
		}
		Signals.Get<BPRewardChange>().Dispatch(sC_GainBpLevelReward.ActivityId);
		ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.MainActivity);
	}

	private void On_SC_GainAllBpReward(IMessage iMsg)
	{
		SC_GainAllBpReward sC_GainAllBpReward = (SC_GainAllBpReward)iMsg;
		if (sC_GainAllBpReward.ErrorCode != 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_GainAllBpReward.ErrorCode);
			return;
		}
		ActivityBpInfos bPData = GetBPData(sC_GainAllBpReward.ActivityId);
		for (int i = 0; i < bPData.BpInfos.Count; i++)
		{
			ActivityBpInfo activityBpInfo = bPData.BpInfos.get_Item(i);
			if (activityBpInfo.Own)
			{
				activityBpInfo.HasGainedLevel.Clear();
				for (int j = 1; j <= bPData.Level; j++)
				{
					activityBpInfo.HasGainedLevel.Add(j);
				}
			}
		}
		Signals.Get<BPRewardChange>().Dispatch(sC_GainAllBpReward.ActivityId);
		ModelFacade4All.GetModel<ModelItem>().SetQueuePopShow(needSuspend: false, ITEM_POPSHOW_REASON.BP);
		ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.MainActivity);
	}

	private void OnBPMissionChange(int bpId)
	{
		if (ModelFacade4All.GetModel<ModelMission>().GetBPStatus(bpId) != MISSION_STATE.COMPLETE)
		{
			return;
		}
		BPConfig bPConfig = PbConfigManager.GetTables().TbBPConfig.Get(bpId);
		if (bPConfig == null)
		{
			return;
		}
		bool flag = false;
		ActivityBpInfos bPData = GetBPData(bPConfig.Belong);
		for (int i = 0; i < bPData.BpInfos.Count; i++)
		{
			ActivityBpInfo activityBpInfo = bPData.BpInfos.get_Item(i);
			if (activityBpInfo.BpId != bpId)
			{
				continue;
			}
			activityBpInfo.Own = true;
			for (int j = 1; j <= bPData.Level; j++)
			{
				if (!activityBpInfo.HasGainedLevel.Contains(j))
				{
					flag = true;
					break;
				}
			}
		}
		if (flag)
		{
			Req_GainAllBpReward(bPConfig.Belong);
		}
		else
		{
			ModelFacade4All.GetModel<ModelItem>().SetQueuePopShow(needSuspend: false, ITEM_POPSHOW_REASON.BP);
		}
		Signals.Get<BPRewardChange>().Dispatch(bPConfig.Belong);
	}
}
