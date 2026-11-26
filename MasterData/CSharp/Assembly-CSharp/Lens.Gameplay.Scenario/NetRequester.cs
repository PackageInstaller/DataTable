using System;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Lens.Gameplay.Scenario;

public class NetRequester
{
	public void ActivityGrowUpEventSelectReq(uint eventID, uint optionalID, OnNetMsgCallback callback = null)
	{
		CSActivityGrowUpEventSelectReq cSActivityGrowUpEventSelectReq = ProtoFactory.Get<CSActivityGrowUpEventSelectReq>();
		cSActivityGrowUpEventSelectReq.activityId = (uint)AzurWorld.scenarioManager.RuntimeData.ActivityID;
		cSActivityGrowUpEventSelectReq.eventId = eventID;
		cSActivityGrowUpEventSelectReq.optionalId = optionalID;
		NetManager.SendMessage(CSProtoIDType.CSProtoActivityGrowUpEventSelectReq, cSActivityGrowUpEventSelectReq, callback);
	}

	public void ActivityGrowUpRestReq(OnNetMsgCallback callback)
	{
		CSActivityGrowUpRestReq cSActivityGrowUpRestReq = ProtoFactory.Get<CSActivityGrowUpRestReq>();
		cSActivityGrowUpRestReq.activityId = (uint)AzurWorld.scenarioManager.RuntimeData.ActivityID;
		NetManager.SendMessage(CSProtoIDType.CSProtoActivityGrowUpRestReq, cSActivityGrowUpRestReq, callback);
	}

	public void ActivityGrowUpHeadPatReq(OnNetMsgCallback callback)
	{
		CSActivityGrowUpTouchHeadReq cSActivityGrowUpTouchHeadReq = ProtoFactory.Get<CSActivityGrowUpTouchHeadReq>();
		cSActivityGrowUpTouchHeadReq.activityId = (uint)AzurWorld.scenarioManager.RuntimeData.ActivityID;
		NetManager.SendMessage(CSProtoIDType.CSProtoActivityGrowUpTouchHeadReq, cSActivityGrowUpTouchHeadReq, callback);
	}

	public void ActivityGrowUpRestInteractSubmitReq(OnNetMsgCallback callback, bool hasReward)
	{
		CSActivityGrowUpRestInteractSubmitReq cSActivityGrowUpRestInteractSubmitReq = ProtoFactory.Get<CSActivityGrowUpRestInteractSubmitReq>();
		cSActivityGrowUpRestInteractSubmitReq.activityId = (uint)AzurWorld.scenarioManager.RuntimeData.ActivityID;
		cSActivityGrowUpRestInteractSubmitReq.addMoodVal = (hasReward ? 1u : 0u);
		cSActivityGrowUpRestInteractSubmitReq.restId = 3u;
		NetManager.SendMessage(CSProtoIDType.CSProtoActivityGrowUpRestInteractSubmitReq, cSActivityGrowUpRestInteractSubmitReq, callback);
	}

	public void ActivityGrowUpTrainReq(uint trainOptionID, OnNetMsgCallback callback = null)
	{
		CSActivityGrowUpTrainReq cSActivityGrowUpTrainReq = ProtoFactory.Get<CSActivityGrowUpTrainReq>();
		cSActivityGrowUpTrainReq.activityId = (uint)AzurWorld.scenarioManager.RuntimeData.ActivityID;
		cSActivityGrowUpTrainReq.trainOptionId = trainOptionID;
		NetManager.SendMessage(CSProtoIDType.CSProtoActivityGrowUpTrainReq, cSActivityGrowUpTrainReq, callback);
	}

	public void ActivityGrowUpSelectStart(uint startId, uint[] assistId, uint difficulty, OnNetMsgCallback callback = null)
	{
		CSActivityGrowUpStartSelectReq cSActivityGrowUpStartSelectReq = ProtoFactory.Get<CSActivityGrowUpStartSelectReq>();
		cSActivityGrowUpStartSelectReq.activityId = (uint)AzurWorld.scenarioManager.RuntimeData.ActivityID;
		cSActivityGrowUpStartSelectReq.startingId = startId;
		cSActivityGrowUpStartSelectReq.selectAssistCharIds = assistId;
		cSActivityGrowUpStartSelectReq.startingDifficultLv = difficulty;
		NetManager.SendMessage(CSProtoIDType.CSProtoActivityGrowUpStartSelectReq, cSActivityGrowUpStartSelectReq, callback);
	}

	public void ActivityGrowUpEnterReq(OnNetMsgCallback callback = null)
	{
		CSActivityGrowUpEnterReq cSActivityGrowUpEnterReq = ProtoFactory.Get<CSActivityGrowUpEnterReq>();
		cSActivityGrowUpEnterReq.activityId = (uint)AzurWorld.scenarioManager.GlobalData.CurSelectionID;
		NetManager.SendMessage(CSProtoIDType.CSProtoActivityGrowUpEnterReq, cSActivityGrowUpEnterReq, callback);
	}

	public void ActivityGrowUpResetReq()
	{
		CSActivityGrowUpResetReq cSActivityGrowUpResetReq = ProtoFactory.Get<CSActivityGrowUpResetReq>();
		cSActivityGrowUpResetReq.activityId = (uint)AzurWorld.scenarioManager.RuntimeData.ActivityID;
		NetManager.SendMessage(CSProtoIDType.CSProtoActivityGrowUpResetReq, cSActivityGrowUpResetReq);
	}

	public void ActivityGrowUpSelectStatusReq(uint index)
	{
	}

	public void ActivityGrowUpSelectTalentReq(uint index)
	{
	}

	public void ActivityGrowUpSelectTrialReq(uint trialId, Action callback)
	{
		CSEnterCultTrial cSEnterCultTrial = ProtoFactory.Get<CSEnterCultTrial>();
		cSEnterCultTrial.activityId = (uint)AzurWorld.scenarioManager.RuntimeData.ActivityID;
		cSEnterCultTrial.trialId = trialId;
		NetManager.SendMessage(CSProtoIDType.CSProtoSelectCultTrial, cSEnterCultTrial, (int i, object o) =>
		{
			if (i == 0)
			{
				callback?.Invoke();
			}
		});
	}

	public void ActivityGrowUpTrialSweep(Action<bool> callBack)
	{
		CSEnterCultTrial cSEnterCultTrial = ProtoFactory.Get<CSEnterCultTrial>();
		cSEnterCultTrial.activityId = (uint)AzurWorld.scenarioManager.RuntimeData.ActivityID;
		cSEnterCultTrial.trialId = (uint)AzurWorld.scenarioManager.RuntimeData.GetCurTrialID();
		NetManager.SendMessage(CSProtoIDType.CSProtoSweepCultTrial, cSEnterCultTrial, (int i, object o) =>
		{
			bool obj = i == 0;
			callBack?.Invoke(obj);
		});
	}

	public void ActivityRewardGet(uint[] rewards, Action<int, object> callBack)
	{
		ActivityRewardGet(AzurWorld.scenarioManager.GlobalData.CurSelectionID, rewards, callBack);
	}

	public void ActivityRewardGet(int activityId, uint[] rewards, Action<int, object> callBack)
	{
		CSActivityReward cSActivityReward = ProtoFactory.Get<CSActivityReward>();
		cSActivityReward.activityId = (uint)activityId;
		cSActivityReward.rewardIdLists = rewards;
		NetManager.SendMessage(CSProtoIDType.CSProtoActivityReward, cSActivityReward, (int i, object o) =>
		{
			callBack?.Invoke(i, o);
		});
	}

	public void ActivityExitGamePlay(Action callBack = null)
	{
		CSActivityGrowUpResetReq cSActivityGrowUpResetReq = ProtoFactory.Get<CSActivityGrowUpResetReq>();
		cSActivityGrowUpResetReq.activityId = (uint)AzurWorld.scenarioManager.GlobalData.CurSelectionID;
		NetManager.SendMessage(CSProtoIDType.CSProtoActivityGrowUpResetReq, cSActivityGrowUpResetReq, (int i, object o) =>
		{
			if (i == 0)
			{
				callBack?.Invoke();
			}
		});
	}

	public void ReqSaveEndlessTrail(Action<bool> callBack, int index)
	{
		int activityID = AzurWorld.scenarioManager.RuntimeData.ActivityID;
		if (!AzurWorld.scenarioManager.GlobalData.TryGetStartingId(activityID, out var startingId))
		{
			MJLog.LogError("保存无尽试炼存档失败，活动{0}缺少当前开局数据", activityID, ELogModule.Scenario);
			callBack?.Invoke(obj: false);
			return;
		}
		CSArchiveGrowupData cSArchiveGrowupData = ProtoFactory.Get<CSArchiveGrowupData>();
		cSArchiveGrowupData.activityId = (uint)activityID;
		cSArchiveGrowupData.archiveId = (uint)index;
		cSArchiveGrowupData.startingId = (uint)startingId;
		NetManager.SendMessage(CSProtoIDType.CSProtoArchiveGrowupData, cSArchiveGrowupData, (int i, object o) =>
		{
			bool obj = i == 0;
			callBack?.Invoke(obj);
		});
	}

	public void ReqEnterEndlessTrail(Action<bool> callBack, int archiveId)
	{
		AzurWorld.scenarioManager.RuntimeData.SetRealTimeScore(0);
		int curSelectionID = AzurWorld.scenarioManager.GlobalData.CurSelectionID;
		CSEnterCultTrial cSEnterCultTrial = ProtoFactory.Get<CSEnterCultTrial>();
		cSEnterCultTrial.activityId = (uint)curSelectionID;
		cSEnterCultTrial.trialId = (uint)AzurWorld.scenarioManager.EndlessTrial.GetTrialId(curSelectionID);
		cSEnterCultTrial.archiveId = (uint)archiveId;
		NetManager.SendMessage(CSProtoIDType.CSProtoEnterCultTrial, cSEnterCultTrial, (int id, object args) =>
		{
			bool obj = id == 0;
			callBack?.Invoke(obj);
		});
	}

	public void ReqGropupTravelEnd()
	{
		CSActivityGrowUpEventFinishReq cSActivityGrowUpEventFinishReq = ProtoFactory.Get<CSActivityGrowUpEventFinishReq>();
		cSActivityGrowUpEventFinishReq.activityId = (uint)AzurWorld.scenarioManager.RuntimeData.ActivityID;
		NetManager.SendMessage(CSProtoIDType.CSProtoActivityGrowUpEventFinishReq, cSActivityGrowUpEventFinishReq);
	}

	public void ReqCulTrialSwitchStep(Action callBack)
	{
		CSCultTrialSwitchStep cSCultTrialSwitchStep = ProtoFactory.Get<CSCultTrialSwitchStep>();
		cSCultTrialSwitchStep.activityId = (uint)AzurWorld.scenarioManager.RuntimeData.ActivityID;
		cSCultTrialSwitchStep.trialId = (uint)AzurWorld.scenarioManager.RuntimeData.GetCurTrialID();
		NetManager.SendMessage(CSProtoIDType.CSProtoCultTrialSwitchStep, cSCultTrialSwitchStep, (int id, object args) =>
		{
			if (id != 0)
			{
				MJLog.LogError("请求通过试炼阶段失败");
			}
			else
			{
				callBack?.Invoke();
			}
		});
	}

	public void ActivityGrowUpShopBuyReq(uint goodId, OnNetMsgCallback callback = null)
	{
		CSActivityGrowUpShopBuyReq cSActivityGrowUpShopBuyReq = ProtoFactory.Get<CSActivityGrowUpShopBuyReq>();
		cSActivityGrowUpShopBuyReq.activityId = (uint)AzurWorld.scenarioManager.RuntimeData.ActivityID;
		cSActivityGrowUpShopBuyReq.goodId = goodId;
		NetManager.SendMessage(CSProtoIDType.CSProtoActivityGrowUpShopBuyReq, cSActivityGrowUpShopBuyReq, callback);
	}

	public void ReqGrowUpTravelResumeInfo(Action callback)
	{
		CSActivityGrowUpEventInfoReq cSActivityGrowUpEventInfoReq = ProtoFactory.Get<CSActivityGrowUpEventInfoReq>();
		cSActivityGrowUpEventInfoReq.activityId = (uint)AzurWorld.scenarioManager.RuntimeData.ActivityID;
		NetManager.SendMessage(CSProtoIDType.CSProtoActivityGrowUpEventInfoReq, cSActivityGrowUpEventInfoReq, (int code, object data) =>
		{
			if (code == 0 && data is SCActivityGrowUpEventInfoRsp sCActivityGrowUpEventInfoRsp)
			{
				AzurWorld.scenarioManager.RuntimeData.LastEventID = sCActivityGrowUpEventInfoRsp.eventId;
				AzurWorld.scenarioManager.RuntimeData.LastEventStep = (int)sCActivityGrowUpEventInfoRsp.curStep;
				AzurWorld.scenarioManager.RuntimeData.LastEventOptions = sCActivityGrowUpEventInfoRsp.eventOptionInfos;
			}
			else
			{
				MJLog.LogError("请求获取进行中游历事件失败");
			}
			callback?.Invoke();
		});
	}

	public void ReqEnterTrialDay(Action callBack)
	{
		CSUint32 cSUint = ProtoFactory.Get<CSUint32>();
		cSUint.u32 = (uint)AzurWorld.scenarioManager.RuntimeData.ActivityID;
		NetManager.SendMessage(CSProtoIDType.CSProtoGetTrialGroup, cSUint, (int code, object data) =>
		{
			callBack?.Invoke();
		});
	}
}
