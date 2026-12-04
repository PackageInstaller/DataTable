using System.Collections.Generic;
using CSnap.Client;
using CSnap.Core;
using Google.Protobuf;
using ProtoCsmsg;
using ProtoObject;

namespace Model;

public class ModelInvite : ModelBase
{
	private string inviteCode = "";

	private string binderCode = "";

	private Dictionary<string, UserBaseSimpleShow> checkDic = new Dictionary<string, UserBaseSimpleShow>();

	private List<BinderInfo> binderInfos = new List<BinderInfo>();

	protected override void Ctor()
	{
		BindServerMessage(typeof(SC_BindInviteCode), On_SC_BindInviteCode);
		BindServerMessage(typeof(SC_InviteCodeNotify), On_SC_InviteCodeNotify);
		BindServerMessage(typeof(SC_QueryInviterInfoRsp), On_SC_QueryInviterInfoRsp);
		BindServerMessage(typeof(SC_GainBinderRewardRsp), On_SC_GainBinderRewardRsp);
	}

	protected override void OnReset()
	{
		checkDic.Clear();
		binderInfos.Clear();
	}

	private void On_SC_BindInviteCode(IMessage iMsg)
	{
		SC_BindInviteCode sC_BindInviteCode = (SC_BindInviteCode)iMsg;
		if (sC_BindInviteCode.ErrorCode != 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_BindInviteCode.ErrorCode);
		}
		else if (!string.IsNullOrEmpty(sC_BindInviteCode.InviteCode))
		{
			binderCode = sC_BindInviteCode.InviteCode;
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(8496uL);
			Signals.Get<BinderInviteRefreshSignal>().Dispatch();
		}
	}

	private void On_SC_InviteCodeNotify(IMessage iMsg)
	{
		binderInfos.Clear();
		SC_InviteCodeNotify sC_InviteCodeNotify = (SC_InviteCodeNotify)iMsg;
		inviteCode = sC_InviteCodeNotify.InviteCode;
		binderCode = sC_InviteCodeNotify.BoundInviteCode;
		foreach (BinderInfo invitee in sC_InviteCodeNotify.Invitees)
		{
			binderInfos.Add(invitee);
		}
		Signals.Get<BinderInviteRefreshSignal>().Dispatch();
	}

	private void On_SC_QueryInviterInfoRsp(IMessage iMsg)
	{
		SC_QueryInviterInfoRsp sC_QueryInviterInfoRsp = (SC_QueryInviterInfoRsp)iMsg;
		if (sC_QueryInviterInfoRsp.ErrorCode != 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_QueryInviterInfoRsp.ErrorCode);
			Signals.Get<UpdateBindPanel>().Dispatch(arg1: false);
		}
		else
		{
			checkDic.set_Item(sC_QueryInviterInfoRsp.InviteCode, sC_QueryInviterInfoRsp.BaseSimpleShow);
			Signals.Get<UpdateBindPanel>().Dispatch(arg1: true);
		}
	}

	private void On_SC_GainBinderRewardRsp(IMessage iMsg)
	{
		_ = (SC_GainBinderRewardRsp)iMsg;
	}

	public void Req_BindInviteCode(string code)
	{
		CS_BindInviteCode cS_BindInviteCode = GenericPool<CS_BindInviteCode>.Get();
		cS_BindInviteCode.InviteCode = code;
		NetManager.Instance.Send(cS_BindInviteCode);
		GenericPool<CS_BindInviteCode>.Release(cS_BindInviteCode, collectionCheck: false);
	}

	public void Req_CheckInviteCodeMsg(string code)
	{
		CS_QueryInviterInfoReq cS_QueryInviterInfoReq = GenericPool<CS_QueryInviterInfoReq>.Get();
		cS_QueryInviterInfoReq.InviteCode = code;
		NetManager.Instance.Send(cS_QueryInviterInfoReq);
		GenericPool<CS_QueryInviterInfoReq>.Release(cS_QueryInviterInfoReq, collectionCheck: false);
	}

	public void Req_GetInviteReward()
	{
		CS_GainBinderRewardReq cS_GainBinderRewardReq = GenericPool<CS_GainBinderRewardReq>.Get();
		NetManager.Instance.Send(cS_GainBinderRewardReq);
		GenericPool<CS_GainBinderRewardReq>.Release(cS_GainBinderRewardReq, collectionCheck: false);
	}

	public string GetInviteCode()
	{
		return inviteCode;
	}

	public UserBaseSimpleShow GetSimpleShow(string code)
	{
		if (checkDic.ContainsKey(code))
		{
			return checkDic.get_Item(code);
		}
		return null;
	}

	public bool HasBindPlayer()
	{
		if (string.IsNullOrEmpty(binderCode))
		{
			return false;
		}
		return true;
	}

	public string GetBinderCode()
	{
		return binderCode;
	}

	public List<BinderInfo> GetBinderInfos()
	{
		return binderInfos;
	}

	public int GetBinderRewardCount()
	{
		int num = 0;
		foreach (BinderInfo binderInfo in binderInfos)
		{
			if (!binderInfo.HasRewarded)
			{
				num++;
			}
		}
		return num;
	}

	public int GetBinderHasGetRewardCount()
	{
		int num = 0;
		foreach (BinderInfo binderInfo in binderInfos)
		{
			if (binderInfo.HasRewarded)
			{
				num++;
			}
		}
		return num;
	}

	public int GetRedDot(int actId)
	{
		return GetBinderRewardCount();
	}
}
