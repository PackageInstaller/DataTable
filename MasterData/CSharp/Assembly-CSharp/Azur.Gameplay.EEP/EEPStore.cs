using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;

namespace Azur.Gameplay.EEP;

public class EEPStore : BaseStore
{
	private const float REWARD_CONFIRM_TIMEOUT = 10f;

	private Dictionary<int, EEPData> m_EEPDataDict = new Dictionary<int, EEPData>();

	private Dictionary<uint, float> m_RewardConfirmingEepDict = new Dictionary<uint, float>();

	public override void Initialize()
	{
	}

	public override void Clear()
	{
		m_EEPDataDict.Clear();
		m_RewardConfirmingEepDict.Clear();
	}

	public void SyncEventData(EcologyEvent ecologyEvent)
	{
		int id = (int)ecologyEvent.id;
		if (!m_EEPDataDict.TryGetValue(id, out var value))
		{
			value = new EEPData();
			m_EEPDataDict.Add(id, value);
		}
		value.Populate(ecologyEvent);
		if (ecologyEvent.status == 1)
		{
			MarkRewardConfirmed(ecologyEvent.id);
		}
	}

	public void SyncDelEvent(uint id)
	{
		m_EEPDataDict.Remove((int)id);
		m_RewardConfirmingEepDict.Remove(id);
	}

	public EEPData GetEventData(int eepId)
	{
		return m_EEPDataDict.GetValueOrDefault(eepId);
	}

	public void SendStep(uint eepUniqueId, uint step)
	{
		CSWorldEcologyStep cSWorldEcologyStep = ProtoFactory.Get<CSWorldEcologyStep>();
		cSWorldEcologyStep.id = eepUniqueId;
		cSWorldEcologyStep.step = step;
		AzurWorld.service.net.SendMessage(CSProtoIDType.CSProtoWorldEcologyStep, cSWorldEcologyStep);
	}

	public void SendGetReward(uint eepUniqueId)
	{
		m_RewardConfirmingEepDict.set_Item(eepUniqueId, Time.realtimeSinceStartup);
		CSWorldEcologyGetReward cSWorldEcologyGetReward = ProtoFactory.Get<CSWorldEcologyGetReward>();
		cSWorldEcologyGetReward.SetId(eepUniqueId);
		AzurWorld.service.net.SendMessage(CSProtoIDType.CSProtoWorldEcologyGetReward, cSWorldEcologyGetReward, OnGetReward);
	}

	public void SendReqRefresh()
	{
		ProtoNullRsp data = ProtoFactory.Get<ProtoNullRsp>();
		AzurWorld.service.net.SendMessage(CSProtoIDType.CSProtoWorldEcologyReset, data, null, isMask: false);
	}

	public void MarkRewardConfirmed(uint eepUniqueId)
	{
		m_RewardConfirmingEepDict.Remove(eepUniqueId);
	}

	public bool IsRewardConfirming(uint eepUniqueId)
	{
		if (m_RewardConfirmingEepDict.TryGetValue(eepUniqueId, out var value))
		{
			return Time.realtimeSinceStartup - value < 10f;
		}
		return false;
	}

	public void ClearExpiredRewardConfirmations()
	{
		List<uint> list = AzurCollectionPool<List<uint>, uint>.Get();
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		foreach (KeyValuePair<uint, float> item in m_RewardConfirmingEepDict)
		{
			if (realtimeSinceStartup - item.Value >= 10f)
			{
				list.Add(item.Key);
			}
		}
		foreach (uint item2 in list)
		{
			m_RewardConfirmingEepDict.Remove(item2);
		}
		AzurCollectionPool<List<uint>, uint>.Release(list);
	}

	private void OnGetReward(int code, object data)
	{
		if (code != 0)
		{
			MJLog.LogError("领取奖励失败", ELogModule.EEP);
		}
		else if (data is Rewards rewards && rewards.rewards.Count != 0)
		{
			AzurWorld.RewardManager.ShowReward(rewards, 3, fromShop: false, sort: false);
		}
	}
}
