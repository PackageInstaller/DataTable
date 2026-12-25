using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public static class YunShanBigMapUIUtil
{
	private const int m_areaPvRedPointParam = 100;

	private const int m_areaUnlockRedPointParam = 200;

	private const int m_enterDayRedPointParam = 300;

	private const int m_standAreaIdRedPointParam = 400;

	private const int m_enterLianYaoDayRedPointParam = 500;

	private static ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public static int AreaPvRedPointParam => 100 + GetCurActivityEntryId();

	public static int AreaUnlockRedPointParam => 200 + GetCurActivityEntryId();

	public static int EnterDayRedPointParam => 300 + GetCurActivityEntryId();

	public static int StandAreaIdRedPointParam => 400 + GetCurActivityEntryId();

	public static int EnterLianYaoDayRedPointParam => 500 + GetCurActivityEntryId();

	public static bool RefreshRedPoint()
	{
		if (!IsYunShanOpen())
		{
			return false;
		}
		int dayOfYear = GameStaticVar.playerContext.GetCurrServerTime().DayOfYear;
		bool flag = true;
		int p = 0;
		if (GameStaticVar.gamePlayer._0024BAD(GameFunctionType.GameFunctionType_YunShan, EnterDayRedPointParam, out p))
		{
			if (p == 0)
			{
				flag = false;
			}
			flag = p == dayOfYear;
		}
		else
		{
			flag = false;
		}
		string p2 = Singleton<RedPointSystem>.Instance._0024zPb(RedPointSystem.E_UIList.E_MAIN_YunShan_OpenDay);
		Singleton<RedPointSystem>.Instance._0024WPb(p2, (!flag) ? 1 : 0);
		bool flag2 = false;
		int curActivityEntryId = GetCurActivityEntryId();
		foreach (int curActivityArea in GetCurActivityAreaList(p1: true))
		{
			p2 = string.Format(Singleton<RedPointSystem>.Instance._0024zPb(RedPointSystem.E_UIList.E_MAIN_YunShan_Area), curActivityArea.ToString());
			if (!flag2 && IsAreaNewUnlock(curActivityEntryId, curActivityArea))
			{
				flag2 = true;
				Singleton<RedPointSystem>.Instance._0024WPb(p2, 1);
			}
			else
			{
				Singleton<RedPointSystem>.Instance._0024WPb(p2, 0);
			}
		}
		bool flag3 = LianYaoHelper.RefreshRedPoint();
		return (flag2 || !flag) | flag3;
	}

	public static bool IsYunShanOpen(bool p1 = false)
	{
		bool result = true;
		if (!PlayerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_YunShan, out var _))
		{
			if (p1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_YunShan);
			}
			result = false;
		}
		ILBOperationalActivityBase activityInfo = GetActivityInfo();
		if (activityInfo == null || !activityInfo._0024kke(PlayerContext.GetCurrServerTime()))
		{
			result = false;
		}
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_YunShan, p2: false))
		{
			result = false;
		}
		return result;
	}

	public static ILBOperationalActivityBase GetActivityInfo()
	{
		return PlayerContext.GamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_YunShan, (ILBOperationalActivityBase p1) => p1._0024kke(PlayerContext.GetCurrServerTime()));
	}

	public static void EnterYunShanActivity(UIIntent p1, bool p2 = true)
	{
		int curActivityEntryId = GetCurActivityEntryId();
		ConfigDataYunShanEntryInfo entryConfig = ConfigDataLoader.Instance.GetConfigDataYunShanEntryInfo(GetCurActivityEntryId());
		List<int> areaList = GetCurActivityAreaList(p1: true);
		if (!HasAreaAnyEventPass(curActivityEntryId, areaList.get_Item(0)))
		{
			UIIntentReturnable rootIntent = new UIIntentReturnable(p1, typeof(YunShanBigMapUITask).Name);
			CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
			{
				PlayPv(entryConfig.CutInVideoID, () =>
				{
					if (entryConfig.FirstEventId > 0)
					{
						CommonUITask.Instance.HideFadeOutLoadingFadeIn();
						ConfigDataYunShanEventInfo configDataYunShanEventInfo = ConfigDataLoader.Instance.GetConfigDataYunShanEventInfo(entryConfig.FirstEventId);
						if (configDataYunShanEventInfo != null && configDataYunShanEventInfo.TriggerType == YunShanEventTriggerType.YunShanEventTriggerType_Battle)
						{
							YunShanMapUITask.HandleBattleEvent(entryConfig.FirstEventId);
						}
						else
						{
							Debug.LogError("[YunShanBigMapUIUtil] the first event must be a battle");
						}
					}
					else
					{
						YunShanMapUITask.StartUITask(rootIntent, areaList.get_Item(0), () =>
						{
							UIUtility.UITaskLoadAllResCompleted(typeof(YunShanMapUITask));
							UIManager.Instance.FindUITaskWithName(p1.TargetTaskName)?.Pause();
						});
					}
				});
			});
		}
		else if (YunShanBigMapUITask.StartUITask(p1, p2) != null)
		{
			UIManager.Instance.FindUITaskWithName(p1.TargetTaskName)?.Pause();
		}
		GameStaticVar.gamePlayer._0024bAD(GameFunctionType.GameFunctionType_YunShan, EnterDayRedPointParam);
		GameStaticVar.gamePlayer._0024AAD(GameFunctionType.GameFunctionType_YunShan, EnterDayRedPointParam, GameStaticVar.playerContext.GetCurrServerTime().DayOfYear);
	}

	public static bool IsAreaAllMainEventPass(int p1)
	{
		if (!GameStaticVar.gamePlayer._0024zGe(p1))
		{
			return false;
		}
		foreach (ConfigDataYunShanEventInfo value in ConfigDataLoader.Instance.GetAllConfigDataYunShanEventInfo().Values)
		{
			if (value.Area == p1 && value.IsMaster && !GameStaticVar.gamePlayer._0024FGD(GetCurActivityEntryId(), value.ID))
			{
				return false;
			}
		}
		return true;
	}

	public static List<int> GetCurActivityAreaList(bool p1 = false)
	{
		ConfigDataYunShanEntryInfo configDataYunShanEntryInfo = ConfigDataLoader.Instance.GetConfigDataYunShanEntryInfo(GetCurActivityEntryId());
		if (configDataYunShanEntryInfo == null)
		{
			return new List<int>();
		}
		List<int> list = new List<int>();
		foreach (ConfigDataYunShanAreaInfo value in ConfigDataLoader.Instance.GetAllConfigDataYunShanAreaInfo().Values)
		{
			if (value.EntryId == configDataYunShanEntryInfo.ID && (!p1 || value.Type == YunShanAreaType.YunShanAreaType_Explore))
			{
				list.Add(value.ID);
			}
		}
		return list;
	}

	public static bool HasAreaAnyEventPass(int p1, int p2)
	{
		foreach (ConfigDataYunShanEventInfo value in ConfigDataLoader.Instance.GetAllConfigDataYunShanEventInfo().Values)
		{
			if (value.Area == p2 && GameStaticVar.gamePlayer._0024FGD(p1, value.ID))
			{
				return true;
			}
		}
		return false;
	}

	public static void PlayPv(int p1, Action p2 = null)
	{
		Action action = () =>
		{
			if (p2 != null)
			{
				p2();
			}
		};
		ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(p1);
		if (configDataCutInVideo != null)
		{
			CommonUITask.Instance.m_videoCtrl.StartPlayVideo(configDataCutInVideo, action);
		}
		else
		{
			action();
		}
	}

	public static int GetCurActivityEntryId()
	{
		return GetActivityInfo()?._0024Fke().OperationalActivityParms.get_Item(0).P1 ?? 0;
	}

	public static List<int> GetMapListRedPoint(int p1)
	{
		List<int> p2 = null;
		GameStaticVar.gamePlayer._0024DAD(GameFunctionType.GameFunctionType_YunShan, GetCurActivityEntryId() + p1, out p2);
		if (p2 == null)
		{
			p2 = new List<int>();
		}
		return p2;
	}

	public static bool IsAreaNewUnlock(int p1, int p2)
	{
		if (GameStaticVar.gamePlayer._0024zGe(p2) && !HasAreaAnyEventPass(GetCurActivityEntryId(), p2))
		{
			List<int> mapListRedPoint = GetMapListRedPoint(AreaUnlockRedPointParam);
			if (mapListRedPoint == null || !mapListRedPoint.Contains(p2))
			{
				return true;
			}
		}
		return false;
	}

	public static void SetMapListRedPoint(int p1, List<int> p2)
	{
		GameStaticVar.gamePlayer._0024dAD(GameFunctionType.GameFunctionType_YunShan, GetCurActivityEntryId() + p1);
		GameStaticVar.gamePlayer._0024CAD(GameFunctionType.GameFunctionType_YunShan, GetCurActivityEntryId() + p1, p2);
	}
}
