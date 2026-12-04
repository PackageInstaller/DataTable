using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Client;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class SMSModule : Singleton<SMSModule>, CNetSms, INetClientModule
{
	private SMSModuleData _data;

	private bool _isSmsWindowOpen;

	private uint _backgroundCheckSmsTimer;

	public Dictionary<int, SmsSenderData> SmsSenderDatas => _data.SmsSenderDatas;

	public static CNetSms NetCore => Singleton<SMSModule>.Instance;

	private SMSModule()
	{
	}

	public void InitModule(PlayerPOD playerPod)
	{
		_data = new SMSModuleData();
		_data.Init(playerPod);
		_backgroundCheckSmsTimer = Singleton<TimerManager>.Instance.StartTimer(StartCheckSms, 60f, -1);
	}

	public void ClearModule()
	{
		_backgroundCheckSmsTimer.StopTimer();
		_data.Dispose();
		_data = null;
		_isSmsWindowOpen = false;
	}

	public void SetSmsWindowOpen(bool isOpen)
	{
		_isSmsWindowOpen = isOpen;
		if (isOpen)
		{
			Singleton<RedDotManager>.Instance.SetRedDotValue(RedDotId.SMS, 0);
		}
	}

	private void StartCheckSms()
	{
		List<SMSPOD> list = ListPool<SMSPOD>.Get();
		int serverTimestampSec = Singleton<GameServerModule>.Instance.ServerTimestampSec;
		foreach (SmsSenderData value in SmsSenderDatas.Values)
		{
			foreach (SMSPOD value2 in value.smsPods.Values)
			{
				CfgSMS cfgSMS = TableCenter.sms.Get(value2.cid);
				if (cfgSMS != null && cfgSMS.Type == 2 && !IsSmsFinished(value2.cid) && serverTimestampSec >= value2.showTime)
				{
					list.Add(value2);
				}
			}
		}
		if (list.Count > 0)
		{
			if (!_isSmsWindowOpen)
			{
				Singleton<RedDotManager>.Instance.SetRedDotValue(RedDotId.SMS, 1);
			}
			foreach (SMSPOD item in list)
			{
				MsgDispatcher.Broadcast(MsgEventType.SmsInsert, item.cid);
			}
		}
		ListPool<SMSPOD>.Put(list);
	}

	public void SetSmsReaded(int cid)
	{
		CfgSMS cfgSMS = TableCenter.sms.Get(cid);
		if (cfgSMS != null && _data.SmsSenderDatas.TryGetValue(cfgSMS.NpcId, out var value) && value.smsPods.TryGetValue(cfgSMS.Id, out var value2))
		{
			value2.read = true;
		}
	}

	public void SetSmsCompleted(int cid)
	{
		if (TableCenter.sms.Get(cid) != null)
		{
			_data.FinishedSmsIds.Add(cid);
		}
	}

	public void AddSmsSelect(int cid, int dialogId, int index)
	{
		CfgSMS cfgSMS = TableCenter.sms.Get(cid);
		if (cfgSMS != null && _data.SmsSenderDatas.TryGetValue(cfgSMS.NpcId, out var value))
		{
			if (value.smsPods.TryGetValue(cfgSMS.Id, out var value2))
			{
				value2.selectedIndex.Add(index);
			}
			if (_data.HistoryData.TryGetValue(cfgSMS.NpcId, out var value3))
			{
				value3.selectedIndex.Add(index);
				return;
			}
			SMSHistoryData value4 = new SMSHistoryData
			{
				smsId = cfgSMS.Id,
				smsDialogId = dialogId,
				selectedIndex = new List<int> { index }
			};
			_data.HistoryData.TryAdd(cfgSMS.NpcId, value4);
		}
	}

	public int GetSmsSelectCount(int cid)
	{
		CfgSMS cfgSMS = TableCenter.sms.Get(cid);
		if (cfgSMS != null && _data.SmsSenderDatas.TryGetValue(cfgSMS.NpcId, out var value) && value.smsPods.TryGetValue(cfgSMS.Id, out var value2))
		{
			return value2.selectedIndex.Count;
		}
		return 0;
	}

	public bool CanCareNpc()
	{
		return _data.CurrentCareCount < APIUISMS.SMSCareMaxCount;
	}

	public void SetNpcCare(int npcId, bool care)
	{
		_data.SetNpcCare(npcId, care);
	}

	public bool HaveSmsToRead(int npcId)
	{
		if (SmsSenderDatas.TryGetValue(npcId, out var value))
		{
			int serverTimestampSec = Singleton<GameServerModule>.Instance.ServerTimestampSec;
			foreach (SMSPOD value3 in value.smsPods.Values)
			{
				if (!_data.FinishedSmsIds.Contains(value3.cid) && value3.showTime <= serverTimestampSec)
				{
					return true;
				}
			}
			if (TableCenter.sms.NpcSmsMap.TryGetValue(npcId, out var value2))
			{
				foreach (int item in value2)
				{
					if (!IsSmsFinished(item) && CheckSmsCondition(item))
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public bool HaveSpecialSms(int npcId)
	{
		return GetUnreadSpecialSmsCount(npcId) > 0;
	}

	public int GetUnreadSpecialSmsCount(int npcId)
	{
		if (!SmsSenderDatas.TryGetValue(npcId, out var value))
		{
			return 0;
		}
		int num = 0;
		int serverTimestampSec = Singleton<GameServerModule>.Instance.ServerTimestampSec;
		foreach (SMSPOD value2 in value.smsPods.Values)
		{
			if (!IsSmsFinished(value2.cid) && value2.showTime <= serverTimestampSec)
			{
				CfgSMS cfgSMS = TableCenter.sms.Get(value2.cid);
				if (cfgSMS != null && cfgSMS.Type == 1)
				{
					num++;
				}
			}
		}
		return num;
	}

	public bool HaveUnclaimedSmsGift(int npcId)
	{
		if (!SmsSenderDatas.TryGetValue(npcId, out var value))
		{
			return false;
		}
		int serverTimestampSec = Singleton<GameServerModule>.Instance.ServerTimestampSec;
		foreach (SMSPOD value2 in value.smsPods.Values)
		{
			if (!IsSmsFinished(value2.cid) && value2.showTime <= serverTimestampSec)
			{
				CfgSMS cfgSMS = TableCenter.sms.Get(value2.cid);
				if (cfgSMS != null && cfgSMS.ClaimReward.Count > 0 && IsSmsDialogFinished(npcId, value2.cid, value2.read))
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool HaveUnfinishedSmsQuest(int npcId)
	{
		if (!SmsSenderDatas.TryGetValue(npcId, out var value))
		{
			return false;
		}
		int serverTimestampSec = Singleton<GameServerModule>.Instance.ServerTimestampSec;
		foreach (SMSPOD value2 in value.smsPods.Values)
		{
			CfgSMS cfgSMS = TableCenter.sms.Get(value2.cid);
			if (cfgSMS != null && cfgSMS.QuestID > 0 && value2.showTime <= serverTimestampSec && !IsSmsFinished(value2.cid))
			{
				return true;
			}
		}
		return false;
	}

	private bool IsSmsDialogFinished(int npcId, int smsId, bool isRead)
	{
		if (_data.HistoryData.TryGetValue(npcId, out var value) && value.smsId == smsId)
		{
			CfgSMSDialog cfgSMSDialog = TableCenter.smsDialog.Get(value.smsDialogId);
			if (cfgSMSDialog != null && cfgSMSDialog.JumpID.Count > 0 && cfgSMSDialog.JumpID.get_Item(0) == -1)
			{
				return true;
			}
		}
		if (isRead && TableCenter.smsDialog.SmsIdMap.TryGetValue(smsId, out var value2) && value2.Count > 0)
		{
			CfgSMSDialog cfgSMSDialog2 = TableCenter.smsDialog.Get(value2.get_Item(0));
			if (cfgSMSDialog2 != null && cfgSMSDialog2.JumpID.Count > 0)
			{
				return cfgSMSDialog2.JumpID.get_Item(0) == -1;
			}
			return false;
		}
		return false;
	}

	public bool IsSmsFinished(int smsId)
	{
		return _data.FinishedSmsIds.Contains(smsId);
	}

	public int GetCurrentSmsId(int npcId)
	{
		int result = -1;
		if (_data.SmsSenderDatas.TryGetValue(npcId, out var value))
		{
			int serverTimestampSec = Singleton<GameServerModule>.Instance.ServerTimestampSec;
			foreach (SMSPOD value3 in value.smsPods.Values)
			{
				if (!IsSmsFinished(value3.cid) && serverTimestampSec >= value3.showTime)
				{
					return value3.cid;
				}
			}
			if (_data.HistoryData.TryGetValue(npcId, out var value2))
			{
				return value2.smsId;
			}
		}
		return result;
	}

	public List<int> GetSpecialSmsList(int npcId)
	{
		List<int> list = new List<int>();
		if (_data.SmsSenderDatas.TryGetValue(npcId, out var value))
		{
			foreach (SMSPOD value2 in value.smsPods.Values)
			{
				if (!_data.FinishedSmsIds.Contains(value2.cid))
				{
					CfgSMS cfgSMS = TableCenter.sms.Get(value2.cid);
					if (cfgSMS != null && cfgSMS.Type == 1)
					{
						list.Add(value2.cid);
					}
				}
			}
		}
		return list;
	}

	public List<int> GetFinishedSmsList(int npcId)
	{
		List<int> list = new List<int>();
		if (TableCenter.sms.NpcSmsMap.TryGetValue(npcId, out var value))
		{
			foreach (int item in value)
			{
				if (_data.FinishedSmsIds.Contains(item))
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	public List<int> GetReadedDialogList(int npcId, int smsId)
	{
		List<int> list = new List<int>();
		if (!TableCenter.smsDialog.SmsIdMap.TryGetValue(smsId, out var value) || value.Count == 0)
		{
			return list;
		}
		_data.HistoryData.TryGetValue(npcId, out var value2);
		if (value2 != null && value2.smsId != smsId)
		{
			value2 = null;
		}
		SMSPOD value3 = null;
		if (_data.SmsSenderDatas.TryGetValue(npcId, out var value4))
		{
			value4.smsPods.TryGetValue(smsId, out value3);
		}
		if (value2 == null && value3 == null)
		{
			return list;
		}
		List<int> list2 = ((value3 != null) ? value3.selectedIndex : value2.selectedIndex);
		int num = 0;
		bool flag = value2 == null;
		CfgSMSDialog cfgSMSDialog = TableCenter.smsDialog.Get(value.get_Item(0));
		while (cfgSMSDialog != null)
		{
			list.Add(cfgSMSDialog.Id);
			flag |= value2 != null && cfgSMSDialog.Id == value2.smsDialogId;
			if (cfgSMSDialog.JumpID.Count == 0 || cfgSMSDialog.JumpID.get_Item(0) == -1 || (flag && num >= list2.Count))
			{
				break;
			}
			int num2 = 0;
			if (HasSelectionOptions(cfgSMSDialog))
			{
				if (num >= list2.Count)
				{
					break;
				}
				num2 = list2.get_Item(num);
				if (num2 < 0 || num2 >= cfgSMSDialog.JumpID.Count)
				{
					break;
				}
				num++;
			}
			cfgSMSDialog = TableCenter.smsDialog.Get(cfgSMSDialog.JumpID.get_Item(num2));
		}
		if (value3 != null && list.Count > 0)
		{
			SMSModuleData data = _data;
			int index = list.Count - 1;
			data.UpdateSmsHistory(npcId, smsId, list.get_Item(index));
			SMSHistoryData sMSHistoryData = _data.HistoryData.get_Item(npcId);
			sMSHistoryData.selectedIndex.Clear();
			sMSHistoryData.selectedIndex.AddRange(value3.selectedIndex);
		}
		return list;
	}

	public bool HasSelectionOptions(CfgSMSDialog dialog)
	{
		if (dialog?.OptionsContents == null)
		{
			return false;
		}
		foreach (string optionsContent in dialog.OptionsContents)
		{
			if (!string.IsNullOrEmpty(optionsContent))
			{
				return true;
			}
		}
		return false;
	}

	public string GetSMSPreviewText(int npcId)
	{
		int currentSmsId = GetCurrentSmsId(npcId);
		if (currentSmsId <= 0)
		{
			return string.Empty;
		}
		List<int> readedDialogList = GetReadedDialogList(npcId, currentSmsId);
		for (int num = readedDialogList.Count - 1; num >= 0; num--)
		{
			CfgSMSDialog cfgSMSDialog = TableCenter.smsDialog.Get(readedDialogList.get_Item(num));
			if (cfgSMSDialog != null && cfgSMSDialog.CurrentPlayer != 0)
			{
				if (!string.IsNullOrEmpty(cfgSMSDialog.Contents))
				{
					if (cfgSMSDialog.Contents.Length <= 6)
					{
						return cfgSMSDialog.Contents;
					}
					return cfgSMSDialog.Contents.Substring(0, 6) + "...";
				}
				if (!string.IsNullOrEmpty(cfgSMSDialog.SmallImage))
				{
					return APIUISMS.SMSImagePreviewText;
				}
			}
		}
		return string.Empty;
	}

	public List<int> GetActiveSmsList(int npcId)
	{
		List<int> list = new List<int>();
		if (TableCenter.sms.NpcSmsMap.TryGetValue(npcId, out var value))
		{
			foreach (int item in value)
			{
				if (!IsSmsFinished(item) && CheckSmsCondition(item))
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	public List<SmsSenderData> GetSenderListByType(int type)
	{
		List<SmsSenderData> list = new List<SmsSenderData>();
		foreach (SmsSenderData value in SmsSenderDatas.Values)
		{
			if (TableCenter.smsNpc.Get(value.npcId).Type == type)
			{
				list.Add(value);
			}
		}
		return list;
	}

	public bool HaveSenderType(int type)
	{
		foreach (SmsSenderData value in SmsSenderDatas.Values)
		{
			if (TableCenter.smsNpc.Get(value.npcId).Type == type)
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckSmsCondition(int smsCid)
	{
		CfgSMS cfgSMS = TableCenter.sms.Get(smsCid);
		if (cfgSMS == null || cfgSMS.Type != 3)
		{
			return false;
		}
		return ConditionSystemUtil.Check(cfgSMS.ConditionId).Item1;
	}

	public void SaveHistory()
	{
		_data.SaveHistory();
	}

	public void SetHistoryData(int npcId, int smsId, int smsDialogId)
	{
		_data.UpdateSmsHistory(npcId, smsId, smsDialogId);
	}

	public ISession GetSession()
	{
		return Singleton<GameServerModule>.Instance.CurrSession;
	}

	void CNetSms.SC_notifySMSUpdate(ISession session, SMSPOD smsPOD)
	{
		if (_data.UpdateSmsData(smsPOD))
		{
			if (!_isSmsWindowOpen)
			{
				Singleton<RedDotManager>.Instance.SetRedDotValue(RedDotId.SMS, 1);
			}
			MsgDispatcher.Broadcast(MsgEventType.SmsNew, smsPOD.cid);
		}
	}
}
