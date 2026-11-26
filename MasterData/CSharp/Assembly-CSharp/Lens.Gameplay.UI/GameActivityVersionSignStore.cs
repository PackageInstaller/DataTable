using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Lens.Gameplay.UI;

public class GameActivityVersionSignStore : BaseStore
{
	public override void Initialize()
	{
	}

	public override void Clear()
	{
	}

	public GameEventData_VersionSign GetActivityData(int activityId)
	{
		GameEventData gameEventData;
		return (StoreManager.GetStore<GameEventStore>().TryGetGameEventData(activityId, out gameEventData) ? gameEventData : null) as GameEventData_VersionSign;
	}

	public void ReqCsProtoDoSign(int activityId, Action callback = null)
	{
		CSUint32 cSUint = ProtoFactory.Get<CSUint32>();
		cSUint.u32 = (uint)activityId;
		NetManager.SendMessage(CSProtoIDType.CSProtoActivityVersionSign, cSUint, (int errorCode, object obj) =>
		{
			if (errorCode <= 0)
			{
				if (!(obj is Rewards rewards))
				{
					MJLog.LogError("GameActivityVersionSignEvent rewards is null", ELogModule.Activity);
				}
				else
				{
					DataUtil.ParseRewardConfig(rewards.rewards, needSort: true);
					List<WorldRewardData> list = new List<WorldRewardData>();
					WorldHelper.GetRewardData(rewards, list);
					WorldAdapter.ShowCommonRewards(list, (int)rewards.src);
					callback?.Invoke();
				}
			}
		});
	}

	public EGameActivityVersionSignState GetSignState(int activityId, int dayId)
	{
		EGameActivityVersionSignState result = EGameActivityVersionSignState.Lock;
		GameEventData_VersionSign activityData = GetActivityData(activityId);
		if (dayId <= activityData.CurrMaxSignCount && dayId > activityData.RewardCount)
		{
			result = EGameActivityVersionSignState.Unlock;
		}
		else if (dayId <= activityData.RewardCount)
		{
			result = EGameActivityVersionSignState.IsReceived;
		}
		return result;
	}

	public void RefreshSignState(int activityId)
	{
		EventAdapter<EGameActivityVersionSignEvent>.GetInstance().DispatchEvent(EGameActivityVersionSignEvent.SignDataChanged, VarList.Get() < activityId);
	}
}
