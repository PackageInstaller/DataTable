using System.Collections.Generic;
using CSnap.Client;
using CSnap.Core;
using Google.Protobuf;
using ProtoCsmsg;
using ProtoObject;
using cfg.common;

namespace Model;

public class ModelReputation : ModelBase
{
	private int userScore;

	private int recordTotalCount;

	private Dictionary<int, UserReputationBehavior> recodDic = new Dictionary<int, UserReputationBehavior>();

	private List<int> rewardList = new List<int>();

	private List<ReputationBase> needShowTipsMsg = new List<ReputationBase>();

	private bool canShowTips;

	protected override void Ctor()
	{
		base.Ctor();
		BindServerMessage(typeof(SC_NotifyUserReputation), On_SC_NotifyUserReputation);
		BindServerMessage(typeof(SC_QueryReputationBehavior), On_SC_QueryReputationBehavior);
		BindServerMessage(typeof(SC_NotifyReputationBehavior), On_SC_NotifyReputationBehavior);
		BindServerMessage(typeof(SC_GainReputationReward), On_SC_GainReputationReward);
		BindServerMessage(typeof(SC_ReputationBehaviorAppeal), On_SC_ReputationBehaviorAppeal);
	}

	protected override void Dtor()
	{
		base.Dtor();
		needShowTipsMsg.Clear();
	}

	protected override void OnReset()
	{
	}

	public void ClearData()
	{
		recordTotalCount = 0;
		recodDic.Clear();
	}

	private void On_SC_NotifyUserReputation(IMessage message)
	{
		SC_NotifyUserReputation sC_NotifyUserReputation = (SC_NotifyUserReputation)message;
		rewardList.Clear();
		userScore = sC_NotifyUserReputation.ReputationScore;
		foreach (int gainedReputationId in sC_NotifyUserReputation.GainedReputationIds)
		{
			rewardList.Add(gainedReputationId);
		}
	}

	private void On_SC_QueryReputationBehavior(IMessage message)
	{
		SC_QueryReputationBehavior sC_QueryReputationBehavior = (SC_QueryReputationBehavior)message;
		recordTotalCount = sC_QueryReputationBehavior.TotalCount;
		for (int i = 0; i < sC_QueryReputationBehavior.ReputationBehaviors.Count; i++)
		{
			recodDic.set_Item(sC_QueryReputationBehavior.StartIndex + i, sC_QueryReputationBehavior.ReputationBehaviors.get_Item(i));
		}
	}

	private void On_SC_NotifyReputationBehavior(IMessage message)
	{
		SC_NotifyReputationBehavior sC_NotifyReputationBehavior = (SC_NotifyReputationBehavior)message;
		if (sC_NotifyReputationBehavior.ReputationBehavior.Count <= 0)
		{
			return;
		}
		foreach (ReputationBase item in sC_NotifyReputationBehavior.ReputationBehavior)
		{
			needShowTipsMsg.Add(item);
		}
		CheckShowTips();
	}

	public bool CheckShowTips()
	{
		if (!canShowTips)
		{
			return false;
		}
		if (needShowTipsMsg.Count > 0)
		{
			Commander();
			needShowTipsMsg.RemoveAt(0);
		}
		return needShowTipsMsg.Count > 0;
	}

	public void Commander()
	{
		ModelCommand model = ModelFacade4All.GetModel<ModelCommand>();
		if (model != null && model.TryAddSingleCommand(CommandConst.CommandPriority.UserCredit, 1))
		{
			CommandOpenScreenUntilClose command = CommandPool.Instance.GetCommand<CommandOpenScreenUntilClose>();
			command.Init("ViolationNoticePopPanelController", null, new ReputationParamData(needShowTipsMsg.get_Item(0)));
			ModelCommand.AddEasyCommand(command, CommandConst.CommandPriority.UserCredit);
		}
		else
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("ViolationNoticePopPanelController", new ReputationParamData(needShowTipsMsg.get_Item(0)));
		}
	}

	private void On_SC_GainReputationReward(IMessage message)
	{
		SC_GainReputationReward sC_GainReputationReward = (SC_GainReputationReward)message;
		if (sC_GainReputationReward.ErrorCode == 0)
		{
			rewardList.Add(sC_GainReputationReward.Id);
		}
		Signals.Get<UpdateUserCreditPanel>().Dispatch();
	}

	private void On_SC_ReputationBehaviorAppeal(IMessage message)
	{
		SC_ReputationBehaviorAppeal sC_ReputationBehaviorAppeal = (SC_ReputationBehaviorAppeal)message;
		if (sC_ReputationBehaviorAppeal.ErrorCode != 0)
		{
			return;
		}
		foreach (KeyValuePair<int, UserReputationBehavior> item in recodDic)
		{
			if (item.Value.Base.Guid == sC_ReputationBehaviorAppeal.Guid)
			{
				item.Value.AppealTime = 444L;
			}
		}
	}

	public void Req_QueryBehavior(int start, int end)
	{
		CS_QueryReputationBehavior cS_QueryReputationBehavior = GenericPool<CS_QueryReputationBehavior>.Get();
		cS_QueryReputationBehavior.StartIndex = start;
		cS_QueryReputationBehavior.EndIndex = end;
		NetManager.Instance.Send(cS_QueryReputationBehavior);
		GenericPool<CS_QueryReputationBehavior>.Release(cS_QueryReputationBehavior, collectionCheck: false);
	}

	public void ReqQueryFirst()
	{
		CS_QueryReputationBehavior cS_QueryReputationBehavior = GenericPool<CS_QueryReputationBehavior>.Get();
		cS_QueryReputationBehavior.StartIndex = 0;
		cS_QueryReputationBehavior.EndIndex = 5;
		NetManager.Instance.Send(cS_QueryReputationBehavior);
		GenericPool<CS_QueryReputationBehavior>.Release(cS_QueryReputationBehavior, collectionCheck: false);
	}

	public void Req_GainReward(int rewardId)
	{
		CS_GainReputationReward cS_GainReputationReward = GenericPool<CS_GainReputationReward>.Get();
		cS_GainReputationReward.Id = rewardId;
		NetManager.Instance.Send(cS_GainReputationReward);
		GenericPool<CS_GainReputationReward>.Release(cS_GainReputationReward, collectionCheck: false);
	}

	public void Req_AppealRecord(ulong recordId)
	{
		CS_ReputationBehaviorAppeal cS_ReputationBehaviorAppeal = GenericPool<CS_ReputationBehaviorAppeal>.Get();
		cS_ReputationBehaviorAppeal.Guid = recordId;
		NetManager.Instance.Send(cS_ReputationBehaviorAppeal);
		GenericPool<CS_ReputationBehaviorAppeal>.Release(cS_ReputationBehaviorAppeal, collectionCheck: false);
	}

	public void Req_LookAppealRecord(ulong recordId)
	{
		CS_ReadReputationBehavior cS_ReadReputationBehavior = GenericPool<CS_ReadReputationBehavior>.Get();
		cS_ReadReputationBehavior.Guid = recordId;
		NetManager.Instance.Send(cS_ReadReputationBehavior);
		GenericPool<CS_ReadReputationBehavior>.Release(cS_ReadReputationBehavior, collectionCheck: false);
	}

	public int GetUserReputationScore()
	{
		return userScore;
	}

	public int GetRecordTotalCount()
	{
		return recordTotalCount;
	}

	public UserReputationBehavior GetUserReputationBehavior(int id)
	{
		if (recodDic.ContainsKey(id))
		{
			return recodDic.get_Item(id);
		}
		return null;
	}

	public bool CheckCanGetReward(int id)
	{
		if (rewardList.Contains(id))
		{
			return false;
		}
		return true;
	}

	public bool CheckLimit(int limitedType)
	{
		List<CreditReward> dataList = PbConfigManager.GetTables().TbCreditReward.DataList;
		for (int num = dataList.Count - 1; num >= 0; num--)
		{
			if (userScore <= dataList.get_Item(num).ScoreRange.get_Item(1) && dataList.get_Item(num).Limit.Contains(limitedType))
			{
				ShowMessageTip(limitedType, dataList.get_Item(num).ScoreRange.get_Item(1));
				return false;
			}
		}
		return true;
	}

	public void ShowMessageTip(int limitType, int scoreRange)
	{
		CreditBehaviorLimit creditBehaviorLimit = PbConfigManager.GetTables().TbCreditBehaviorLimit.Get(limitType);
		string language = LocalizationManager.Instance.GetLanguage(33492uL);
		string language2 = LocalizationManager.Instance.GetLanguage((ulong)creditBehaviorLimit.Describe);
		MonoSingleton<UIViewManager>.Instance.ShowMessageTips(string.Format(language, scoreRange / 100, language2));
	}

	public void SetCanShow(bool canShow = false)
	{
		canShowTips = canShow;
	}
}
