using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;

public class OperateBackFlowUtil
{
	private static int m_sSignMonthCardId;

	private static List<int> m_tmpIntList;

	public static int SignMonthCardId
	{
		get
		{
			if (m_sSignMonthCardId <= 0)
			{
				foreach (KeyValuePair<int, ConfigDataMonthCardInfo> item in ConfigDataLoader.Instance.GetAllConfigDataMonthCardInfo())
				{
					foreach (MonthCardEffectInfo effectInfo in item.Value.EffectInfoList)
					{
						if (effectInfo.Type == MonthCardEffectType.MonthCardEffectType_BackFlowSignRewardMultiple)
						{
							m_sSignMonthCardId = item.Key;
							break;
						}
					}
				}
			}
			return m_sSignMonthCardId;
		}
	}

	public static bool GetValidActivity(ref List<ConfigDataBackFlowActivity> p1)
	{
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_BackFlow);
		if (p1 != null)
		{
			p1.Clear();
		}
		if (!CheckActvityValid(p1: false))
		{
			return false;
		}
		foreach (KeyValuePair<int, ConfigDataBackFlowActivity> item in ConfigDataLoader.Instance.GetAllConfigDataBackFlowActivity())
		{
			if (item.Value.BackFlowID == activityInfo._0024Fke().ID && p1 != null)
			{
				p1.Add(item.Value);
			}
		}
		List<ConfigDataBackFlowActivity> obj = p1;
		if (obj == null)
		{
			return false;
		}
		return obj.Count > 0;
	}

	public static LBBackFlowOperationalActivityBase GetBackFlowActivityBase()
	{
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_BackFlow);
		if (!OperateActivityUIUtil.IsValidActivity(activityInfo))
		{
			return null;
		}
		return activityInfo as LBBackFlowOperationalActivityBase;
	}

	public static Dictionary<int, int> GetBackFlowGiftSortIdx()
	{
		LBBackFlowOperationalActivityBase backFlowActivityBase = GetBackFlowActivityBase();
		if (backFlowActivityBase == null)
		{
			return null;
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (KeyValuePair<int, ConfigDataBackFlowActivity> item in ConfigDataLoader.Instance.GetAllConfigDataBackFlowActivity())
		{
			if (item.Value.BackFlowID == backFlowActivityBase._0024Fke().ID && item.Value.ActivityClientType == BackFlowClientType.BackFlowClientType_Gift)
			{
				for (int i = 0; i < item.Value.OperationalActivityParms.Count; i++)
				{
					ActivityParam activityParam = item.Value.OperationalActivityParms.get_Item(i);
					dictionary.set_Item(activityParam.P1, i);
				}
				return dictionary;
			}
		}
		return dictionary;
	}

	public static bool IsBackFlowActivityClosed()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return true;
		}
		return projectUPlayerContext.GamePlayer._0024cae();
	}

	public static bool CheckGMTClose(bool p1 = true)
	{
		if (IsBackFlowActivityClosed() & p1)
		{
			LBBackFlowOperationalActivityBase backFlowActivityBase = GetBackFlowActivityBase();
			if (backFlowActivityBase != null)
			{
				Debug.Log($"Backflow GMT Close activiyId={backFlowActivityBase._0024eke()}");
				TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_BackFlowInfo));
			}
		}
		return IsBackFlowActivityClosed();
	}

	public static bool CheckActvityValid(bool p1 = true)
	{
		LBBackFlowOperationalActivityBase backFlowActivityBase = GetBackFlowActivityBase();
		if ((backFlowActivityBase == null) & p1)
		{
			CommonUtility.ShowErrorCodeStringInfo(6908);
		}
		bool flag = CheckGMTClose(p1);
		if (backFlowActivityBase != null)
		{
			return !flag;
		}
		return false;
	}

	public static int GetMissionIndex(ConfigDataBackFlowActivity p1, ActivityParam p2)
	{
		if (p1 == null || p1.OperationalActivityParms == null)
		{
			return -1;
		}
		RepeatedField<ActivityParam> operationalActivityParms = p1.OperationalActivityParms;
		int result = -1;
		for (int i = 0; i < operationalActivityParms.Count; i++)
		{
			if (operationalActivityParms.get_Item(i) == p2)
			{
				result = i;
				break;
			}
		}
		return result;
	}

	public static List<BagItem> GetRewardItems(ConfigDataBackFlowActivity p1, ActivityParam p2)
	{
		int missionIndex = GetMissionIndex(p1, p2);
		if (missionIndex >= 0 && missionIndex < p1.Reward.Count)
		{
			CommonLogicUtil.ConvertDropIdToBagItemBase(p1.Reward.get_Item(missionIndex), out var p3);
			return p3;
		}
		return null;
	}

	public static bool CanSignGetReward(List<ConfigDataBackFlowActivity> p1)
	{
		return p1?.Any((ConfigDataBackFlowActivity configDataBackFlowActivity) => configDataBackFlowActivity.ActivityType == BackFlowType.BackFlowType_Sign && configDataBackFlowActivity.OperationalActivityParms != null && configDataBackFlowActivity.OperationalActivityParms.Any((ActivityParam p2) => CanSignGetReward(configDataBackFlowActivity, p2))) ?? false;
	}

	public static bool CanSignGetReward(ConfigDataBackFlowActivity p1, ActivityParam p2)
	{
		LBBackFlowOperationalActivityBase backFlowActivityBase = GetBackFlowActivityBase();
		if (p1 == null || p2 == null || backFlowActivityBase == null)
		{
			return false;
		}
		BackFlowActivityInfo backFlowActivityInfo = backFlowActivityBase._0024uJe();
		int missionIndex = GetMissionIndex(p1, p2);
		if (p1.ActivityType == BackFlowType.BackFlowType_Sign)
		{
			if (missionIndex < 0 || backFlowActivityInfo.LoginDays <= missionIndex)
			{
				return false;
			}
			return !IsSignGotAllRewards(p1, p2);
		}
		return false;
	}

	public static bool HaveSignGotReward(ConfigDataBackFlowActivity p1, ActivityParam p2)
	{
		LBBackFlowOperationalActivityBase backFlowActivityBase = GetBackFlowActivityBase();
		if (p1 == null || p2 == null || backFlowActivityBase == null)
		{
			return false;
		}
		BackFlowActivityInfo backFlowActivityInfo = backFlowActivityBase._0024uJe();
		int missionIndex = GetMissionIndex(p1, p2);
		if (p1.ActivityType == BackFlowType.BackFlowType_Sign)
		{
			if (missionIndex >= 0 && backFlowActivityInfo.RewardClaim.Count > missionIndex)
			{
				return backFlowActivityInfo.RewardClaim.get_Item(missionIndex) > 0;
			}
			return false;
		}
		return false;
	}

	public static bool IsSignGotAllRewards(ConfigDataBackFlowActivity p1, ActivityParam p2)
	{
		bool flag = HaveSignGotReward(p1, p2);
		bool flag2 = HaveSignGotExReward(p1, p2);
		if (!IsSignExRewardValid(p2))
		{
			return flag;
		}
		return flag2 & flag;
	}

	public static bool IsSignExRewardValid(ActivityParam p1)
	{
		if (p1 != null && p1.P2 == 1)
		{
			return IsSignMonthCardValid();
		}
		return false;
	}

	public static bool HaveSignGotExReward(ConfigDataBackFlowActivity p1, ActivityParam p2)
	{
		LBBackFlowOperationalActivityBase backFlowActivityBase = GetBackFlowActivityBase();
		if (p1 == null || p2 == null || backFlowActivityBase == null)
		{
			return false;
		}
		BackFlowActivityInfo backFlowActivityInfo = backFlowActivityBase._0024uJe();
		int missionIndex = GetMissionIndex(p1, p2);
		if (p1.ActivityType == BackFlowType.BackFlowType_Sign)
		{
			if (missionIndex >= 0 && backFlowActivityInfo.ExtRewardClaim.Count > missionIndex)
			{
				return backFlowActivityInfo.ExtRewardClaim.get_Item(missionIndex) > 0;
			}
			return false;
		}
		return false;
	}

	public static bool IsSignMonthCardValid()
	{
		return GameStaticVar.gamePlayer._0024CAe(SignMonthCardId);
	}

	public static int GetSignProgress(ConfigDataBackFlowActivity p1, ActivityParam p2)
	{
		LBBackFlowOperationalActivityBase backFlowActivityBase = GetBackFlowActivityBase();
		if (p1 == null || p2 == null || backFlowActivityBase == null)
		{
			return 0;
		}
		BackFlowActivityInfo backFlowActivityInfo = backFlowActivityBase._0024uJe();
		GetMissionIndex(p1, p2);
		if (p1.ActivityType == BackFlowType.BackFlowType_Sign)
		{
			return backFlowActivityInfo.LoginDays;
		}
		return 0;
	}

	public static string GetTimeStr()
	{
		LBBackFlowOperationalActivityBase backFlowActivityBase = GetBackFlowActivityBase();
		if (backFlowActivityBase == null)
		{
			return string.Empty;
		}
		DateTime dateTime = backFlowActivityBase._0024Gke();
		DateTime dateTime2 = backFlowActivityBase._0024hke();
		string text = ConfigDataUtils._0024thb(StringTableId.StringTableId_XYFormat_X_Month_Y_Day);
		string arg = string.Format(text, dateTime.Month, dateTime.Day);
		string arg2 = string.Format(text + " {2:D2}:{3:D2}", dateTime2.Month, dateTime2.Day, dateTime2.TimeOfDay.Hours, dateTime2.TimeOfDay.Minutes);
		return string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ActivityTime), arg, arg2);
	}

	public static bool IsMissionComplete(int p1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		return projectUPlayerContext.GamePlayer._0024tyD(p1);
	}

	public static bool CanGetMissionReward(int p1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		return projectUPlayerContext.GamePlayer._0024oyD(p1)?._0024ije() ?? false;
	}

	public static List<int> SortMissions(List<int> p1)
	{
		if (p1 == null || p1.Count < 2)
		{
			return p1;
		}
		if (m_tmpIntList == null)
		{
			m_tmpIntList = new List<int>();
		}
		m_tmpIntList.Clear();
		m_tmpIntList.AddRange(p1);
		m_tmpIntList.Sort((int num, int num2) =>
		{
			bool flag = IsMissionComplete(num);
			bool flag2 = IsMissionComplete(num2);
			bool flag3 = CanGetMissionReward(num);
			bool flag4 = CanGetMissionReward(num2);
			int result = p1.IndexOf(num) - p1.IndexOf(num2);
			if (flag != flag2)
			{
				result = ((!flag2) ? 1 : (-1));
			}
			else if (flag3 != flag4)
			{
				result = (flag4 ? 1 : (-1));
			}
			return result;
		});
		p1.Clear();
		p1.AddRange(m_tmpIntList);
		return p1;
	}

	public static int GetMissionMaxScore()
	{
		LBBackFlowOperationalActivityBase backFlowActivityBase = GetBackFlowActivityBase();
		BackFlowActivityInfo backFlowActivityInfo = backFlowActivityBase?._0024uJe();
		if (backFlowActivityBase == null || backFlowActivityInfo == null)
		{
			return 0;
		}
		return backFlowActivityInfo.MissionScore;
	}

	public static bool CanGetScoreReward(int p1, ConfigDataBackFlowMissionRewardInfo p2 = null)
	{
		LBBackFlowOperationalActivityBase backFlowActivityBase = GetBackFlowActivityBase();
		BackFlowActivityInfo backFlowActivityInfo = backFlowActivityBase?._0024uJe();
		if (backFlowActivityBase == null || backFlowActivityInfo == null)
		{
			return false;
		}
		p2 = ((p2 == null) ? GetRewardInfo(backFlowActivityBase._0024eke()) : p2);
		if (p2 == null)
		{
			return false;
		}
		int num = p2.BackFlowPoints.IndexOf(p1);
		bool flag = num >= 0 && backFlowActivityInfo.MissionRewardClaim.Count > num && backFlowActivityInfo.MissionRewardClaim.get_Item(num) > 0;
		if (backFlowActivityInfo.MissionScore >= p1)
		{
			return !flag;
		}
		return false;
	}

	public static bool HaveGotScoreReward(int p1, ConfigDataBackFlowMissionRewardInfo p2 = null)
	{
		LBBackFlowOperationalActivityBase backFlowActivityBase = GetBackFlowActivityBase();
		BackFlowActivityInfo backFlowActivityInfo = backFlowActivityBase?._0024uJe();
		if (backFlowActivityBase == null || backFlowActivityInfo == null)
		{
			return false;
		}
		p2 = ((p2 == null) ? GetRewardInfo(backFlowActivityBase._0024eke()) : p2);
		if (p2 == null)
		{
			return false;
		}
		int num = p2.BackFlowPoints.IndexOf(p1);
		if (num >= 0 && backFlowActivityInfo.MissionRewardClaim.Count > num)
		{
			return backFlowActivityInfo.MissionRewardClaim.get_Item(num) > 0;
		}
		return false;
	}

	public static ConfigDataBackFlowMissionRewardInfo GetRewardInfo(int p1)
	{
		foreach (KeyValuePair<int, ConfigDataBackFlowMissionRewardInfo> item in ConfigDataLoader.Instance.GetAllConfigDataBackFlowMissionRewardInfo())
		{
			if (item.Value.BackFlowID == p1)
			{
				return item.Value;
			}
		}
		return null;
	}

	public static int GetMissionDay()
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		LBBackFlowOperationalActivityBase backFlowActivityBase = GetBackFlowActivityBase();
		if (backFlowActivityBase == null || projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null)
		{
			return 0;
		}
		DateTime p = backFlowActivityBase._0024Gke();
		DateTime p2 = projectUPlayerContext.GamePlayer._0024PUd();
		DateTime dateTime = projectUPlayerContext.GamePlayer._0024FJD(p);
		return (projectUPlayerContext.GamePlayer._0024FJD(p2) - dateTime).Days + 1;
	}

	public static void SetRedPoint(ConfigDataBackFlowActivity p1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext && p1 != null)
		{
			projectUPlayerContext.GamePlayer._0024ZaD(GameFunctionType.GameFunctionType_BackFlowActivity, p1.ID);
		}
	}

	public static bool HaveRedPoint(ConfigDataBackFlowActivity p1)
	{
		if (GetBackFlowActivityBase() == null || p1 == null)
		{
			return false;
		}
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		bool flag = projectUPlayerContext.GamePlayer._0024xaD(GameFunctionType.GameFunctionType_BackFlowActivity, p1.ID);
		switch (p1.ActivityClientType)
		{
		case BackFlowClientType.BackFlowClientType_Sign:
			foreach (ActivityParam operationalActivityParm in p1.OperationalActivityParms)
			{
				if (CanSignGetReward(p1, operationalActivityParm))
				{
					return true;
				}
			}
			break;
		case BackFlowClientType.BackFlowClientType_Task:
		{
			int missionDay = GetMissionDay();
			foreach (ActivityParam operationalActivityParm2 in p1.OperationalActivityParms)
			{
				if (missionDay >= operationalActivityParm2.P2 && CanGetMissionReward(operationalActivityParm2.P1))
				{
					return true;
				}
			}
			ConfigDataBackFlowMissionRewardInfo rewardInfo = GetRewardInfo(p1.BackFlowID);
			if (rewardInfo == null)
			{
				break;
			}
			foreach (int backFlowPoint in rewardInfo.BackFlowPoints)
			{
				if (CanGetScoreReward(backFlowPoint, rewardInfo))
				{
					return true;
				}
			}
			break;
		}
		case BackFlowClientType.BackFlowClientType_TaskThree:
			foreach (ActivityParam operationalActivityParm3 in p1.OperationalActivityParms)
			{
				if (CanGetMissionReward(operationalActivityParm3.P1))
				{
					return true;
				}
			}
			break;
		}
		return !flag;
	}

	public static void UpdateRedPoint()
	{
		bool flag = false;
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_BackFlow);
		if (!CheckActvityValid(p1: false))
		{
			return;
		}
		foreach (KeyValuePair<int, ConfigDataBackFlowActivity> item in ConfigDataLoader.Instance.GetAllConfigDataBackFlowActivity())
		{
			if (item.Value.BackFlowID == activityInfo._0024Fke().ID && HaveRedPoint(item.Value))
			{
				flag = true;
				break;
			}
		}
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_BACKFLOWACTIVITY, flag ? 1 : 0);
	}
}
