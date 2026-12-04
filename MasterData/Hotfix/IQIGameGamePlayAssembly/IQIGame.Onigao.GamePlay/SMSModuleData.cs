using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class SMSModuleData
{
	private Dictionary<int, SmsSenderData> _senderDatas = new Dictionary<int, SmsSenderData>();

	private Dictionary<int, SMSHistoryData> _historyData;

	private HashSet<int> _finishedSmsIds = new HashSet<int>();

	private int _currentCareCount;

	private PlayerPreferenceString smsHistorySaveData = new PlayerPreferenceString(string.Format("{0}{1}", "Game_SMS_", GameDataCenter.PlayerData.pid), string.Empty);

	public Dictionary<int, SmsSenderData> SmsSenderDatas => _senderDatas;

	public Dictionary<int, SMSHistoryData> HistoryData => _historyData;

	public HashSet<int> FinishedSmsIds => _finishedSmsIds;

	public int CurrentCareCount => _currentCareCount;

	public void Init(PlayerPOD playerPod)
	{
		InitData(playerPod);
		MsgDispatcher.AddListener<SoulData>(MsgEventType.SoulAdd, AddSoul);
	}

	private void InitData(PlayerPOD playerPod)
	{
		_finishedSmsIds.Clear();
		_finishedSmsIds.AddRange(playerPod.finishedSMSList);
		_senderDatas.Clear();
		_currentCareCount = 0;
		if (string.IsNullOrEmpty(smsHistorySaveData.Value))
		{
			_historyData = new Dictionary<int, SMSHistoryData>();
		}
		else
		{
			_historyData = JsonHelper.DeserializeJson<Dictionary<int, SMSHistoryData>>(smsHistorySaveData.Value);
		}
		foreach (KeyValuePair<int, SoulData> soul in GameDataCenter.PlayerData.soul.GetSouls())
		{
			if (TableCenter.sms.NpcSmsMap.ContainsKey(soul.Key))
			{
				SmsSenderData smsSenderData = ClassPool<SmsSenderData>.Get();
				smsSenderData.npcId = soul.Key;
				smsSenderData.care = soul.Value.smsCare;
				_senderDatas.Add(soul.Key, smsSenderData);
				if (smsSenderData.care)
				{
					_currentCareCount++;
				}
			}
		}
		foreach (CfgSMSNpc data in TableCenter.smsNpc.DataList)
		{
			if (data.Type == 2 && ConditionSystemUtil.Check(data.NpcCondition).Item1)
			{
				SmsSenderData smsSenderData2 = ClassPool<SmsSenderData>.Get();
				smsSenderData2.npcId = data.Id;
				_senderDatas.Add(data.Id, smsSenderData2);
			}
		}
		int serverTimestampSec = Singleton<GameServerModule>.Instance.ServerTimestampSec;
		foreach (SMSPOD sms in playerPod.smsList)
		{
			CfgSMS cfgSMS = TableCenter.sms.Get(sms.cid);
			if (cfgSMS == null)
			{
				continue;
			}
			if (_senderDatas.TryGetValue(cfgSMS.NpcId, out var value))
			{
				value.smsPods.Add(sms.cid, sms);
				if (sms.showTime <= serverTimestampSec)
				{
					Singleton<RedDotManager>.Instance.SetRedDotValue(RedDotId.SMS, 1);
				}
			}
			if (_historyData.TryGetValue(cfgSMS.NpcId, out var value2) && value2.smsId == cfgSMS.Id)
			{
				value2.selectedIndex.Clear();
				value2.selectedIndex.AddRange(sms.selectedIndex);
			}
		}
	}

	private void AddSoul(SoulData soulData)
	{
		if (TableCenter.sms.NpcSmsMap.ContainsKey(soulData.cid))
		{
			SmsSenderData smsSenderData = ClassPool<SmsSenderData>.Get();
			smsSenderData.npcId = soulData.cid;
			smsSenderData.care = soulData.smsCare;
			SmsSenderDatas.Add(soulData.cid, smsSenderData);
			if (smsSenderData.care)
			{
				_currentCareCount++;
			}
		}
	}

	public void UpdateSmsHistory(int npcId, int smsId, int smsDialogId)
	{
		if (_historyData.TryGetValue(npcId, out var value))
		{
			if (value.smsId != smsId)
			{
				value.selectedIndex.Clear();
			}
			value.smsId = smsId;
			value.smsDialogId = smsDialogId;
		}
		else
		{
			SMSHistoryData sMSHistoryData = new SMSHistoryData();
			sMSHistoryData.smsId = smsId;
			sMSHistoryData.smsDialogId = smsDialogId;
			sMSHistoryData.selectedIndex = new List<int>();
			_historyData.Add(npcId, sMSHistoryData);
		}
	}

	public void SaveHistory()
	{
		smsHistorySaveData.Value = JsonHelper.SerializeObject(_historyData);
	}

	public void SetNpcCare(int npcId, bool care)
	{
		if (SmsSenderDatas.TryGetValue(npcId, out var value) && value.care != care)
		{
			value.care = care;
			if (care)
			{
				_currentCareCount++;
			}
			else
			{
				_currentCareCount--;
			}
		}
	}

	public bool UpdateSmsData(SMSPOD smsPod)
	{
		CfgSMS cfgSMS = TableCenter.sms.Get(smsPod.cid);
		if (cfgSMS == null)
		{
			return false;
		}
		if (SmsSenderDatas.TryGetValue(cfgSMS.NpcId, out var value))
		{
			if (value.smsPods.ContainsKey(smsPod.cid))
			{
				value.smsPods.set_Item(smsPod.cid, smsPod);
				return false;
			}
			value.smsPods.Add(smsPod.cid, smsPod);
			return true;
		}
		SmsSenderData smsSenderData = ClassPool<SmsSenderData>.Get();
		smsSenderData.npcId = cfgSMS.NpcId;
		smsSenderData.smsPods.Add(smsPod.cid, smsPod);
		SmsSenderDatas.Add(smsSenderData.npcId, smsSenderData);
		return true;
	}

	public void Dispose()
	{
		MsgDispatcher.RemoveListener<SoulData>(MsgEventType.SoulAdd, AddSoul);
		foreach (SmsSenderData value in _senderDatas.Values)
		{
			ClassPool<SmsSenderData>.Put(value);
		}
		_senderDatas.Clear();
	}
}
