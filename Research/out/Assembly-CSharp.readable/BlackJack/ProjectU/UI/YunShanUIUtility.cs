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
			RepeatedField<ActivityParam> operationalActivityParms = activityInfo._0024Fke().OperationalActivityParms;
			if (operationalActivityParms.Count > 0)
			{
				return operationalActivityParms.get_Item(0).P1;
			}
		}
		return -1;
	}

	public static List<ConfigDataYunShanQuestInfo> GetAllQuestByAreaId(int p1)
	{
		if (m_area2QuestListDic == null)
		{
			m_area2QuestListDic = new Dictionary<int, List<ConfigDataYunShanQuestInfo>>();
		}
		if (!m_area2QuestListDic.TryGetValue(p1, out var value))
		{
			value = new List<ConfigDataYunShanQuestInfo>();
			foreach (ConfigDataYunShanQuestInfo item in ConfigDataLoader.Instance.GetAllConfigDataYunShanQuestInfoEx())
			{
				if (item.Area == p1 || item.Area == 0)
				{
					value.Add(item);
				}
			}
		}
		return value;
	}

	public static bool CheckAreaProgress(int p1, out int p2, out int p3)
	{
		p2 = 0;
		p3 = 0;
		ConfigDataYunShanAreaInfo configDataYunShanAreaInfo = ConfigDataLoader.Instance.GetConfigDataYunShanAreaInfo(p1);
		if (configDataYunShanAreaInfo == null)
		{
			return false;
		}
		foreach (int item in configDataYunShanAreaInfo.GetEventInProgress())
		{
			p3++;
			if (CheckEventFinished(configDataYunShanAreaInfo.EntryId, item))
			{
				p2++;
			}
		}
		if (p3 == 0)
		{
			return false;
		}
		return true;
	}

	public static float Distance(Vector3 p1, Vector3 p2)
	{
		p1.y = 0f;
		p2.y = 0f;
		return Vector3.Distance(p1, p2);
	}

	public static bool CheckEventFinished(int p1, int p2)
	{
		if (p2 != 0)
		{
			return GameStaticVar.gamePlayer._0024FGD(p1, p2);
		}
		return true;
	}

	public static bool CanGetAreaReward(int p1)
	{
		int p2 = 0;
		return GameStaticVar.gamePlayer._0024ZGe(p1, out p2);
	}

	public static bool HasGetAreaReward(int p1)
	{
		int p2 = 0;
		GameStaticVar.gamePlayer._0024ZGe(p1, out p2);
		return p2 == 12896;
	}

	public static void GetAreaReward(int p1, Action<bool> p2 = null)
	{
		YunShanAreaProgressRewardNetTask yunShanAreaProgressRewardNetTask = new YunShanAreaProgressRewardNetTask(p1);
		yunShanAreaProgressRewardNetTask.EventOnStop += (Task task) =>
		{
			if (!(task is YunShanAreaProgressRewardNetTask yunShanAreaProgressRewardNetTask2))
			{
				Debug.LogError($"YunShanUIUtility networkError {task.GetType().Name}");
				if (p2 != null)
				{
					p2(obj: false);
				}
			}
			else if (yunShanAreaProgressRewardNetTask2.Result != 0)
			{
				if (p2 != null)
				{
					p2(obj: false);
				}
			}
			else
			{
				ShowRewardUITask.StartUITask(yunShanAreaProgressRewardNetTask2.RewardList, p2: false, () =>
				{
					if (p2 != null)
					{
						p2(obj: true);
					}
				});
			}
		};
		yunShanAreaProgressRewardNetTask.Start();
	}

	public static bool IsGuardUnlock(int p1, bool p2)
	{
		ConfigDataYunShanEntryInfo configDataYunShanEntryInfo = ConfigDataLoader.Instance.GetConfigDataYunShanEntryInfo(p1);
		if (configDataYunShanEntryInfo != null && GameStaticVar.gamePlayer._0024FGD(p1, configDataYunShanEntryInfo.UnlockGuardEventId))
		{
			return true;
		}
		if (p2)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_FuncLocked);
		}
		return false;
	}

	public static void GetGuardInfo(int p1, int p2, out YunShanGuardInfo p3, out YunShanGuardInfo p4)
	{
		p3 = (p4 = null);
		YunShanActorInfo yunShanActorInfo = GameStaticVar.gamePlayer._0024NfD(p1, p2);
		if (yunShanActorInfo == null)
		{
			return;
		}
		ushort num = 0;
		foreach (int item in yunShanActorInfo._0024Bob())
		{
			YunShanGuardInfo yunShanGuardInfo = GameStaticVar.gamePlayer._0024qfD(p1, item);
			if (yunShanGuardInfo != null)
			{
				switch (num)
				{
				case 0:
					p3 = yunShanGuardInfo;
					break;
				case 1:
					p4 = yunShanGuardInfo;
					break;
				}
			}
			num++;
		}
	}

	public static bool IsGuardShowRedPoint(int p1)
	{
		if (!IsGuardUnlock(p1, p2: false))
		{
			return false;
		}
		bool flag = false;
		foreach (YunShanActorInfo item in GameStaticVar.gamePlayer._0024ofD(p1))
		{
			if (item._0024cob(0) <= 0 || item._0024cob(1) <= 0)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return false;
		}
		return HasFreeEscort(p1);
	}

	public static bool HasFreeEscort(int p1)
	{
		foreach (YunShanGuardInfo item in GameStaticVar.gamePlayer._0024PfD(p1))
		{
			if (item.CharId <= 0)
			{
				return true;
			}
		}
		return false;
	}

	public static bool CheckGuardIsUnlock(int p1, int p2)
	{
		foreach (YunShanGuardInfo item in GameStaticVar.gamePlayer._0024PfD(p1))
		{
			if (item.ItemId == p2)
			{
				return true;
			}
		}
		return false;
	}
}
