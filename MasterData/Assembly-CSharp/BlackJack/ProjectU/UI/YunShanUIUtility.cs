using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using Google.Protobuf.Collections;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public static class YunShanUIUtility
{
	private static Dictionary<int, List<ConfigDataYunShanQuestInfo>> m_area2QuestListDic;

	public static void ClearConfigDataCacheForGM()
	{
		m_area2QuestListDic = null;
	}

	public static int GetEntryIdByActivity()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext))
		{
			return -1;
		}
		ILBOperationalActivityBase activityInfo = YunShanBigMapUIUtil.GetActivityInfo();
		if (activityInfo != null)
		{
			RepeatedField<ActivityParam> operationalActivityParms = activityInfo._0024QIe().OperationalActivityParms;
			if (operationalActivityParms.Count > 0)
			{
				return operationalActivityParms.get_Item(0).P1;
			}
		}
		return -1;
	}

	public static List<ConfigDataYunShanQuestInfo> GetAllQuestByAreaId(int _1)
	{
		if (m_area2QuestListDic == null)
		{
			m_area2QuestListDic = new Dictionary<int, List<ConfigDataYunShanQuestInfo>>();
		}
		if (!m_area2QuestListDic.TryGetValue(_1, out var value))
		{
			value = new List<ConfigDataYunShanQuestInfo>();
			foreach (ConfigDataYunShanQuestInfo item in ConfigDataLoader.Instance.GetAllConfigDataYunShanQuestInfoEx())
			{
				if (item.Area == _1 || item.Area == 0)
				{
					value.Add(item);
				}
			}
		}
		return value;
	}

	public static bool CheckAreaProgress(int _1, out int _1, out int _1)
	{
		_1 = 0;
		_1 = 0;
		ConfigDataYunShanAreaInfo configDataYunShanAreaInfo = ConfigDataLoader.Instance.GetConfigDataYunShanAreaInfo(_1);
		if (configDataYunShanAreaInfo == null)
		{
			return false;
		}
		foreach (int item in configDataYunShanAreaInfo.GetEventInProgress())
		{
			_1++;
			if (CheckEventFinished(configDataYunShanAreaInfo.EntryId, item))
			{
				_1++;
			}
		}
		if (_1 == 0)
		{
			return false;
		}
		return true;
	}

	public static float Distance(Vector3 _1, Vector3 _1)
	{
		_1.y = 0f;
		_1.y = 0f;
		return Vector3.Distance(_1, _1);
	}

	public static bool CheckEventFinished(int _1, int _1)
	{
		if (_1 != 0)
		{
			return GameStaticVar.gamePlayer._0024DFD(_1, _1);
		}
		return true;
	}

	public static bool CanGetAreaReward(int _1)
	{
		int _2 = 0;
		return GameStaticVar.gamePlayer._0024pFe(_1, out _2);
	}

	public static bool HasGetAreaReward(int _1)
	{
		int _2 = 0;
		GameStaticVar.gamePlayer._0024pFe(_1, out _2);
		return _2 == 12896;
	}

	public static void GetAreaReward(int _1, Action<bool> _1 = null)
	{
		YunShanAreaProgressRewardNetTask yunShanAreaProgressRewardNetTask = new YunShanAreaProgressRewardNetTask(_1);
		yunShanAreaProgressRewardNetTask.EventOnStop += (Task task) =>
		{
			if (!(task is YunShanAreaProgressRewardNetTask yunShanAreaProgressRewardNetTask2))
			{
				Debug.LogError($"YunShanUIUtility networkError {task.GetType().Name}");
				if (_1 != null)
				{
					_1(obj: false);
				}
			}
			else if (yunShanAreaProgressRewardNetTask2.Result != 0)
			{
				if (_1 != null)
				{
					_1(obj: false);
				}
			}
			else
			{
				ShowRewardUITask.StartUITask(yunShanAreaProgressRewardNetTask2.RewardList, _1: false, () =>
				{
					if (_1 != null)
					{
						_1(obj: true);
					}
				});
			}
		};
		yunShanAreaProgressRewardNetTask.Start();
	}

	public static bool IsGuardUnlock(int _1, bool _1)
	{
		ConfigDataYunShanEntryInfo configDataYunShanEntryInfo = ConfigDataLoader.Instance.GetConfigDataYunShanEntryInfo(_1);
		if (configDataYunShanEntryInfo != null && GameStaticVar.gamePlayer._0024DFD(_1, configDataYunShanEntryInfo.UnlockGuardEventId))
		{
			return true;
		}
		if (_1)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_FuncLocked);
		}
		return false;
	}

	public static void GetGuardInfo(int _1, int _1, out YunShanGuardInfo _1, out YunShanGuardInfo _1)
	{
		_1 = (_1 = null);
		YunShanActorInfo yunShanActorInfo = GameStaticVar.gamePlayer._0024LeD(_1, _1);
		if (yunShanActorInfo == null)
		{
			return;
		}
		ushort num = 0;
		foreach (int item in yunShanActorInfo._0024Vnb())
		{
			YunShanGuardInfo yunShanGuardInfo = GameStaticVar.gamePlayer._0024oeD(_1, item);
			if (yunShanGuardInfo != null)
			{
				switch (num)
				{
				case 0:
					_1 = yunShanGuardInfo;
					break;
				case 1:
					_1 = yunShanGuardInfo;
					break;
				}
			}
			num++;
		}
	}

	public static bool IsGuardShowRedPoint(int _1)
	{
		if (!IsGuardUnlock(_1, _1: false))
		{
			return false;
		}
		bool flag = false;
		foreach (YunShanActorInfo item in GameStaticVar.gamePlayer._0024meD(_1))
		{
			if (item._0024wnb(0) <= 0 || item._0024wnb(1) <= 0)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return false;
		}
		return HasFreeEscort(_1);
	}

	public static bool HasFreeEscort(int _1)
	{
		foreach (YunShanGuardInfo item in GameStaticVar.gamePlayer._0024NeD(_1))
		{
			if (item.CharId <= 0)
			{
				return true;
			}
		}
		return false;
	}

	public static bool CheckGuardIsUnlock(int _1, int _1)
	{
		foreach (YunShanGuardInfo item in GameStaticVar.gamePlayer._0024NeD(_1))
		{
			if (item.ItemId == _1)
			{
				return true;
			}
		}
		return false;
	}
}
