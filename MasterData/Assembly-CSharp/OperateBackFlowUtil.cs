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

	public static bool GetValidActivity(ref List<ConfigDataBackFlowActivity> _1)
	{
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_BackFlow);
		if (_1 != null)
		{
			_1.Clear();
		}
		if (!CheckActvityValid(_1: false))
		{
			return false;
		}
		foreach (KeyValuePair<int, ConfigDataBackFlowActivity> item in ConfigDataLoader.Instance.GetAllConfigDataBackFlowActivity())
		{
			if (item.Value.BackFlowID == activityInfo._0024QIe().ID && _1 != null)
			{
				_1.Add(item.Value);
			}
		}
		List<ConfigDataBackFlowActivity> obj = _1;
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
			if (item.Value.BackFlowID == backFlowActivityBase._0024QIe().ID && item.Value.ActivityClientType == BackFlowClientType.BackFlowClientType_Gift)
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
		return projectUPlayerContext.GamePlayer._0024azD();
	}

	public static bool CheckGMTClose(bool _1 = true)
	{
		if (IsBackFlowActivityClosed() & _1)
		{
			LBBackFlowOperationalActivityBase backFlowActivityBase = GetBackFlowActivityBase();
			if (backFlowActivityBase != null)
			{
				Debug.Log($"Backflow GMT Close activiyId={backFlowActivityBase._0024pIe()}");
				TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024nGb(StringTableId.StringTableId_BackFlowInfo));
			}
		}
		return IsBackFlowActivityClosed();
	}

	public static bool CheckActvityValid(bool _1 = true)
	{
		LBBackFlowOperationalActivityBase backFlowActivityBase = GetBackFlowActivityBase();
		if ((backFlowActivityBase == null) & _1)
		{
			CommonUtility.ShowErrorCodeStringInfo(6908);
		}
		bool flag = CheckGMTClose(_1);
		if (backFlowActivityBase != null)
		{
			return !flag;
		}
		return false;
	}

	public static int GetMissionIndex(ConfigDataBackFlowActivity _1, ActivityParam _1)
	{
		if (_1 == null || _1.OperationalActivityParms == null)
		{
			return -1;
		}
		RepeatedField<ActivityParam> operationalActivityParms = _1.OperationalActivityParms;
		int result = -1;
		for (int i = 0; i < operationalActivityParms.Count; i++)
		{
			if (operationalActivityParms.get_Item(i) == _1)
			{
				result = i;
				break;
			}
		}
		return result;
	}

	public static List<BagItem> GetRewardItems(ConfigDataBackFlowActivity _1, ActivityParam _1)
	{
		int missionIndex = GetMissionIndex(_1, _1);
		if (missionIndex >= 0 && missionIndex < _1.Reward.Count)
		{
			CommonLogicUtil.ConvertDropIdToBagItemBase(_1.Reward.get_Item(missionIndex), out var _2);
			return _2;
		}
		return null;
	}

	public static bool CanSignGetReward(List<ConfigDataBackFlowActivity> _1)
	{
		return _1?.Any((ConfigDataBackFlowActivity configDataBackFlowActivity) => configDataBackFlowActivity.ActivityType == BackFlowType.BackFlowType_Sign && configDataBackFlowActivity.OperationalActivityParms != null && configDataBackFlowActivity.OperationalActivityParms.Any((ActivityParam activityParam) => CanSignGetReward(configDataBackFlowActivity, activityParam))) ?? false;
	}

	public static bool CanSignGetReward(ConfigDataBackFlowActivity _1, ActivityParam _1)
	{
		LBBackFlowOperationalActivityBase backFlowActivityBase = GetBackFlowActivityBase();
		if (_1 == null || _1 == null || backFlowActivityBase == null)
		{
			return false;
		}
		BackFlowActivityInfo backFlowActivityInfo = backFlowActivityBase._0024fIe();
		int missionIndex = GetMissionIndex(_1, _1);
		if (_1.ActivityType == BackFlowType.BackFlowType_Sign)
		{
			if (missionIndex < 0 || backFlowActivityInfo.LoginDays <= missionIndex)
			{
				return false;
			}
			return !IsSignGotAllRewards(_1, _1);
		}
		return false;
	}

	public static bool HaveSignGotReward(ConfigDataBackFlowActivity _1, ActivityParam _1)
	{
		LBBackFlowOperationalActivityBase backFlowActivityBase = GetBackFlowActivityBase();
		if (_1 == null || _1 == null || backFlowActivityBase == null)
		{
			return false;
		}
		BackFlowActivityInfo backFlowActivityInfo = backFlowActivityBase._0024fIe();
		int missionIndex = GetMissionIndex(_1, _1);
		if (_1.ActivityType == BackFlowType.BackFlowType_Sign)
		{
			if (missionIndex >= 0 && backFlowActivityInfo.RewardClaim.Count > missionIndex)
			{
				return backFlowActivityInfo.RewardClaim.get_Item(missionIndex) > 0;
			}
			return false;
		}
		return false;
	}

	public static bool IsSignGotAllRewards(ConfigDataBackFlowActivity _1, ActivityParam _1)
	{
		bool flag = HaveSignGotReward(_1, _1);
		bool flag2 = HaveSignGotExReward(_1, _1);
		if (!IsSignExRewardValid(_1))
		{
			return flag;
		}
		return flag2 & flag;
	}

	public static bool IsSignExRewardValid(ActivityParam _1)
	{
		if (_1 != null && _1.P2 == 1)
		{
			return IsSignMonthCardValid();
		}
		return false;
	}

	public static bool HaveSignGotExReward(ConfigDataBackFlowActivity _1, ActivityParam _1)
	{
		LBBackFlowOperationalActivityBase backFlowActivityBase = GetBackFlowActivityBase();
		if (_1 == null || _1 == null || backFlowActivityBase == null)
		{
			return false;
		}
		BackFlowActivityInfo backFlowActivityInfo = backFlowActivityBase._0024fIe();
		int missionIndex = GetMissionIndex(_1, _1);
		if (_1.ActivityType == BackFlowType.BackFlowType_Sign)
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
		return GameStaticVar.gamePlayer._0024AZD(SignMonthCardId);
	}

	public static int GetSignProgress(ConfigDataBackFlowActivity _1, ActivityParam _1)
	{
		LBBackFlowOperationalActivityBase backFlowActivityBase = GetBackFlowActivityBase();
		if (_1 == null || _1 == null || backFlowActivityBase == null)
		{
			return 0;
		}
		BackFlowActivityInfo backFlowActivityInfo = backFlowActivityBase._0024fIe();
		GetMissionIndex(_1, _1);
		if (_1.ActivityType == BackFlowType.BackFlowType_Sign)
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
		DateTime dateTime = backFlowActivityBase._0024RIe();
		DateTime dateTime2 = backFlowActivityBase._0024sIe();
		string text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_XYFormat_X_Month_Y_Day);
		string arg = string.Format(text, dateTime.Month, dateTime.Day);
		string arg2 = string.Format(text + " {2:D2}:{3:D2}", dateTime2.Month, dateTime2.Day, dateTime2.TimeOfDay.Hours, dateTime2.TimeOfDay.Minutes);
		return string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_ActivityTime), arg, arg2);
	}

	public static bool IsMissionComplete(int _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		return projectUPlayerContext.GamePlayer._0024rxD(_1);
	}

	public static bool CanGetMissionReward(int _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		return projectUPlayerContext.GamePlayer._0024mxD(_1)?._0024tHe() ?? false;
	}

	public static List<int> SortMissions(List<int> _1)
	{
		if (_1 == null || _1.Count < 2)
		{
			return _1;
		}
		if (m_tmpIntList == null)
		{
			m_tmpIntList = new List<int>();
		}
		m_tmpIntList.Clear();
		m_tmpIntList.AddRange(_1);
		m_tmpIntList.Sort((int num, int num2) =>
		{
			bool flag = IsMissionComplete(num);
			bool flag2 = IsMissionComplete(num2);
			bool flag3 = CanGetMissionReward(num);
			bool flag4 = CanGetMissionReward(num2);
			int result = _1.IndexOf(num) - _1.IndexOf(num2);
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
		_1.Clear();
		_1.AddRange(m_tmpIntList);
		return _1;
	}

	public static int GetMissionMaxScore()
	{
		LBBackFlowOperationalActivityBase backFlowActivityBase = GetBackFlowActivityBase();
		BackFlowActivityInfo backFlowActivityInfo = backFlowActivityBase?._0024fIe();
		if (backFlowActivityBase == null || backFlowActivityInfo == null)
		{
			return 0;
		}
		return backFlowActivityInfo.MissionScore;
	}

	public static bool CanGetScoreReward(int _1, ConfigDataBackFlowMissionRewardInfo _1 = null)
	{
		LBBackFlowOperationalActivityBase backFlowActivityBase = GetBackFlowActivityBase();
		BackFlowActivityInfo backFlowActivityInfo = backFlowActivityBase?._0024fIe();
		if (backFlowActivityBase == null || backFlowActivityInfo == null)
		{
			return false;
		}
		_1 = ((_1 == null) ? GetRewardInfo(backFlowActivityBase._0024pIe()) : _1);
		if (_1 == null)
		{
			return false;
		}
		int num = _1.BackFlowPoints.IndexOf(_1);
		bool flag = num >= 0 && backFlowActivityInfo.MissionRewardClaim.Count > num && backFlowActivityInfo.MissionRewardClaim.get_Item(num) > 0;
		if (backFlowActivityInfo.MissionScore >= _1)
		{
			return !flag;
		}
		return false;
	}

	public static bool HaveGotScoreReward(int _1, ConfigDataBackFlowMissionRewardInfo _1 = null)
	{
		LBBackFlowOperationalActivityBase backFlowActivityBase = GetBackFlowActivityBase();
		BackFlowActivityInfo backFlowActivityInfo = backFlowActivityBase?._0024fIe();
		if (backFlowActivityBase == null || backFlowActivityInfo == null)
		{
			return false;
		}
		_1 = ((_1 == null) ? GetRewardInfo(backFlowActivityBase._0024pIe()) : _1);
		if (_1 == null)
		{
			return false;
		}
		int num = _1.BackFlowPoints.IndexOf(_1);
		if (num >= 0 && backFlowActivityInfo.MissionRewardClaim.Count > num)
		{
			return backFlowActivityInfo.MissionRewardClaim.get_Item(num) > 0;
		}
		return false;
	}

	public static ConfigDataBackFlowMissionRewardInfo GetRewardInfo(int _1)
	{
		foreach (KeyValuePair<int, ConfigDataBackFlowMissionRewardInfo> item in ConfigDataLoader.Instance.GetAllConfigDataBackFlowMissionRewardInfo())
		{
			if (item.Value.BackFlowID == _1)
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
		DateTime dateTime = backFlowActivityBase._0024RIe();
		DateTime dateTime2 = projectUPlayerContext.GamePlayer._0024NTd();
		DateTime dateTime3 = projectUPlayerContext.GamePlayer._0024DID(dateTime);
		return (projectUPlayerContext.GamePlayer._0024DID(dateTime2) - dateTime3).Days + 1;
	}

	public static void SetRedPoint(ConfigDataBackFlowActivity _1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext && _1 != null)
		{
			projectUPlayerContext.GamePlayer._0024Xzd(GameFunctionType.GameFunctionType_BackFlowActivity, _1.ID);
		}
	}

	public static bool HaveRedPoint(ConfigDataBackFlowActivity _1)
	{
		if (GetBackFlowActivityBase() == null || _1 == null)
		{
			return false;
		}
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		bool flag = projectUPlayerContext.GamePlayer._0024vzd(GameFunctionType.GameFunctionType_BackFlowActivity, _1.ID);
		switch (_1.ActivityClientType)
		{
		case BackFlowClientType.BackFlowClientType_Sign:
			foreach (ActivityParam operationalActivityParm in _1.OperationalActivityParms)
			{
				if (CanSignGetReward(_1, operationalActivityParm))
				{
					return true;
				}
			}
			break;
		case BackFlowClientType.BackFlowClientType_Task:
		{
			int missionDay = GetMissionDay();
			foreach (ActivityParam operationalActivityParm2 in _1.OperationalActivityParms)
			{
				if (missionDay >= operationalActivityParm2.P2 && CanGetMissionReward(operationalActivityParm2.P1))
				{
					return true;
				}
			}
			ConfigDataBackFlowMissionRewardInfo rewardInfo = GetRewardInfo(_1.BackFlowID);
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
			foreach (ActivityParam operationalActivityParm3 in _1.OperationalActivityParms)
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
		if (!CheckActvityValid(_1: false))
		{
			return;
		}
		foreach (KeyValuePair<int, ConfigDataBackFlowActivity> item in ConfigDataLoader.Instance.GetAllConfigDataBackFlowActivity())
		{
			if (item.Value.BackFlowID == activityInfo._0024QIe().ID && HaveRedPoint(item.Value))
			{
				flag = true;
				break;
			}
		}
		Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_BACKFLOWACTIVITY, flag ? 1 : 0);
	}
}
