using System.Collections.Generic;
using CSnap.Client;
using CSnap.Core;
using CSnap.Math;
using Google.Protobuf;
using ProtoCsmsg;
using ProtoObject;
using cfg.common;

namespace Model;

public class ModelActivitySign : ModelBase
{
	private Dictionary<int, UserActivitySign> _signInfo = new Dictionary<int, UserActivitySign>();

	private Dictionary<int, List<int>> _signCacheTBInfo = new Dictionary<int, List<int>>();

	private Dictionary<int, int> _signRechargeInfo = new Dictionary<int, int>();

	public bool IsSignInit;

	protected override void Ctor()
	{
		BindServerMessage(typeof(SC_NotifySignRewardList), On_SC_NotifySignRewardList);
		BindServerMessage(typeof(SC_GetSignReward), On_SC_GetSignReward);
		BindServerMessage(typeof(SC_NotifyRechargeSign), On_SC_NotifyRechargeSign);
		Signals.Get<DailyResetSignal>().AddListener(OnDailyResetSignal);
	}

	protected override void Dtor()
	{
		UnbindServerMessage(typeof(SC_NotifySignRewardList), On_SC_NotifySignRewardList);
		UnbindServerMessage(typeof(SC_GetSignReward), On_SC_GetSignReward);
		UnbindServerMessage(typeof(SC_NotifyRechargeSign), On_SC_NotifyRechargeSign);
		Signals.Get<DailyResetSignal>().RemoveListener(OnDailyResetSignal);
	}

	protected override void OnReset()
	{
		_signInfo.Clear();
		_signCacheTBInfo.Clear();
		IsSignInit = false;
	}

	public bool TryGetSignTBInfo(int actId, out List<int> info)
	{
		info = new List<int>();
		if (_signCacheTBInfo.ContainsKey(actId))
		{
			info = _signCacheTBInfo.get_Item(actId);
		}
		else
		{
			foreach (SignIn data in PbConfigManager.GetTables().TbSignIn.DataList)
			{
				if (data.Activity == actId)
				{
					info.Add(data.Id);
				}
			}
			if (info.Count <= 0)
			{
				return false;
			}
			info.Sort(SignTBSort);
			_signCacheTBInfo.set_Item(actId, info);
		}
		return true;
	}

	public int GetTodayDayNum(int actId)
	{
		if (!TryGetSignInfo(actId, out var info))
		{
			return -1;
		}
		_ = ModelFacade4All.GetModel<ModelLogin>().CumulativeLoginDays;
		return info.DayCount;
	}

	public bool TryGetSignInfo(int actId, out UserActivitySign info)
	{
		info = null;
		if (!_signInfo.ContainsKey(actId))
		{
			return false;
		}
		info = _signInfo.get_Item(actId);
		return true;
	}

	public int GetRedDot(int actId)
	{
		if (!TryGetSignTBInfo(actId, out var info))
		{
			return 0;
		}
		if (!TryGetSignInfo(actId, out var info2))
		{
			return 0;
		}
		_ = ModelFacade4All.GetModel<ModelLogin>().CumulativeLoginDays;
		int num = math.clamp(info2.DayCount, 0, info.Count) - info2.RewardSignDays.Count;
		if (info.Count > 0)
		{
			SignIn signIn = PbConfigManager.GetTables().TbSignIn.Get(info.get_Item(0));
			if (actId != 1013 && signIn != null && signIn.RechargeId > 0 && !GetSignIsRecharge(actId))
			{
				return 0;
			}
		}
		if (num > 0)
		{
			return num;
		}
		return 0;
	}

	public bool IsCompleted(int actId)
	{
		if (!TryGetSignTBInfo(actId, out var info))
		{
			return false;
		}
		if (!TryGetSignInfo(actId, out var info2))
		{
			return false;
		}
		return info.Count - info2.RewardSignDays.Count == 0;
	}

	public bool GetSignIsRecharge(int actid)
	{
		if (_signRechargeInfo.ContainsKey(actid))
		{
			return true;
		}
		return false;
	}

	public void Rep_CS_GetSignInfo(int id)
	{
		CS_GetSignReward cS_GetSignReward = GenericPool<CS_GetSignReward>.Get();
		cS_GetSignReward.SignId = id;
		NetManager.Instance.Send(cS_GetSignReward);
		GenericPool<CS_GetSignReward>.Release(cS_GetSignReward, collectionCheck: false);
	}

	private void On_SC_NotifySignRewardList(IMessage iMsg)
	{
		_signInfo.Clear();
		_signRechargeInfo.Clear();
		foreach (UserActivitySign signInfo in ((SC_NotifySignRewardList)iMsg).SignInfos)
		{
			_signInfo.Add(signInfo.ActivityId, signInfo);
			if (signInfo.RechargeIdList != null && signInfo.RechargeIdList.Count > 0)
			{
				_signRechargeInfo.set_Item(signInfo.ActivityId, signInfo.RechargeIdList.get_Item(0));
			}
		}
		ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.MainActivity);
		IsSignInit = true;
		ModelFacade4Lobby.GetModel<ModelActivity>()?.LoginShowCheck();
		Signals.Get<ActivitySignDataRefreshSignal>().Dispatch();
	}

	private void On_SC_NotifyRechargeSign(IMessage iMsg)
	{
		SC_NotifyRechargeSign sC_NotifyRechargeSign = (SC_NotifyRechargeSign)iMsg;
		_signRechargeInfo.set_Item(sC_NotifyRechargeSign.ActivityId, sC_NotifyRechargeSign.RechargeId);
		foreach (int signId in sC_NotifyRechargeSign.SignIdList)
		{
			SignIn signIn = PbConfigManager.GetTables().TbSignIn.Get(signId);
			_signInfo.get_Item(sC_NotifyRechargeSign.ActivityId).RewardSignDays.Add(signIn.Days);
		}
		Signals.Get<ActivitySignDataRefreshSignal>().Dispatch();
	}

	private void On_SC_GetSignReward(IMessage iMsg)
	{
		SC_GetSignReward sC_GetSignReward = (SC_GetSignReward)iMsg;
		if (sC_GetSignReward.ErrorCode != 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(8459uL);
			return;
		}
		for (int i = 0; i < sC_GetSignReward.SignId.Count; i++)
		{
			SignIn signIn = PbConfigManager.GetTables().TbSignIn.Get(sC_GetSignReward.SignId.get_Item(i));
			if (!_signInfo.ContainsKey(signIn.Activity))
			{
				return;
			}
			_signInfo.get_Item(signIn.Activity).RewardSignDays.Add(signIn.Days);
		}
		Signals.Get<ActivitySignDataRefreshSignal>().Dispatch();
		ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.MainActivity);
	}

	private void OnDailyResetSignal()
	{
		Signals.Get<ActivitySignDataRefreshSignal>().Dispatch();
		ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.MainActivity);
	}

	public int SignTBSort(int a, int b)
	{
		SignIn signIn = PbConfigManager.GetTables().TbSignIn.Get(a);
		SignIn signIn2 = PbConfigManager.GetTables().TbSignIn.Get(b);
		if (signIn == null || signIn2 == null)
		{
			return a - b;
		}
		if (signIn.Days != signIn2.Days)
		{
			return signIn.Days - signIn2.Days;
		}
		return a - b;
	}
}
