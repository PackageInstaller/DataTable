using System.Collections.Generic;
using Azur.Gameplay.Core.Net;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Azur.Gameplay.Journey;

internal sealed class JourneyNetCenter : IJourneyNetCommands
{
	private readonly JourneyManager m_owner;

	public JourneyNetCenter(JourneyManager owner)
	{
		m_owner = owner;
	}

	public void OnScJourneySyncPush(int errorCode, object data)
	{
		SCJourneySync sCJourneySync = data as SCJourneySync;
		m_owner.ReceiveJourneySync(sCJourneySync);
		StoreManager.GetStore<JourneyStore>().RefreshJourney(sCJourneySync);
	}

	public void OnJourneyTypeUnlockPush(int errorCode, SCTaskJourneyTypeUnlock rsp)
	{
		if (rsp != null && rsp.subTypes != null && rsp.subTypes.Length != 0)
		{
			m_owner.ReceiveJourneyTypeUnlock(rsp);
		}
	}

	public void ReqJourneySetTrace(int journeyTaskId, bool isTrace, OnNetMsgCallback callback)
	{
		CSJourneyTrace cSJourneyTrace = ProtoFactory.Get<CSJourneyTrace>();
		cSJourneyTrace.SetJourneyId((uint)journeyTaskId);
		cSJourneyTrace.SetIsTrace(isTrace);
		NetManager.SendMessage(CSProtoIDType.CSProtoJourneyClientTrace, cSJourneyTrace, callback, isMask: false);
	}

	public void ReqJourneyTypeReward(int journeyType)
	{
		ReqJourneyReceivePointReward(null);
	}

	public void ReqJourneySpecialReward(List<int> param, OnNetMsgCallback callback)
	{
		ReqJourneyReceiveSpecialReward(param, callback);
	}

	public void ReqJourneyFinishedReward(IReadOnlyList<int> journeyIds, OnNetMsgCallback callback, bool notShowRewardPage = false)
	{
		CSRepeatedUint32 cSRepeatedUint = ProtoFactory.Get<CSRepeatedUint32>();
		cSRepeatedUint.u32s = ToUintArray(journeyIds);
		NetManager.SendMessage(CSProtoIDType.CSProtoJourneyTaskFinish, cSRepeatedUint, (int errorCode, object rspData) =>
		{
			callback?.Invoke(errorCode, rspData);
			if (!notShowRewardPage)
			{
				DataUtil.OnHandleShowRewardWithShowType(errorCode, rspData, 3);
			}
			else
			{
				DataUtil.OnHandleShowRewardWithShowType(errorCode, rspData, 1);
			}
		}, isMask: false);
	}

	public void ReqJourneyReceivePointReward(OnNetMsgCallback callback)
	{
		ProtoNullRsp data = ProtoFactory.Get<ProtoNullRsp>();
		NetManager.SendMessage(CSProtoIDType.CSProtoJourneyReceivePointReward, data, (int errorCode, object rspData) =>
		{
			callback?.Invoke(errorCode, rspData);
			DataUtil.OnHandleShowRewardWithShowType(errorCode, rspData, 3);
		}, isMask: false);
	}

	public void ReqJourneyReceiveSpecialReward(IReadOnlyList<int> rewardIds, OnNetMsgCallback callback)
	{
		CSRepeatedUint32 cSRepeatedUint = ProtoFactory.Get<CSRepeatedUint32>();
		cSRepeatedUint.u32s = ToUintArray(rewardIds);
		NetManager.SendMessage(CSProtoIDType.CSProtoJourneyReceiveSpecialReward, cSRepeatedUint, (int errorCode, object rspData) =>
		{
			callback?.Invoke(errorCode, rspData);
			DataUtil.OnHandleShowRewardWithShowType(errorCode, rspData, 3);
			if (errorCode == 0)
			{
				TriggerGuideParamEventArgs e = ClassManager.Get<TriggerGuideParamEventArgs>();
				if (rewardIds != null)
				{
					for (int i = 0; i < rewardIds.Count; i++)
					{
						e.guideParams.Add(new GuideParam
						{
							type = 1001,
							param = rewardIds.get_Item(i).ToString()
						});
					}
				}
				if (e.guideParams.Count > 0)
				{
					ExternalManager.DispatchEvent(EExternalEventType.TriggerGuideById, e);
				}
				ClassManager.Free(e);
			}
		}, isMask: false);
	}

	private static uint[] ToUintArray(IReadOnlyList<int> values)
	{
		if (values == null || values.Count == 0)
		{
			return null;
		}
		uint[] array = new uint[values.Count];
		for (int i = 0; i < values.Count; i++)
		{
			array[i] = (uint)values.get_Item(i);
		}
		return array;
	}
}
