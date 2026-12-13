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
		int  = 0;
		if (GameStaticVar.gamePlayer._0024PUd(GameFunctionType.GameFunctionType_YunShan, EnterDayRedPointParam, out ))
		{
			if ( == 0)
			{
				flag = false;
			}
			flag =  == dayOfYear;
		}
		else
		{
			flag = false;
		}
		string text = Singleton<RedPointSystem>.Instance._0024opb(RedPointSystem.E_UIList.E_MAIN_YunShan_OpenDay);
		Singleton<RedPointSystem>.Instance._0024Lpb(text, (!flag) ? 1 : 0);
		bool flag2 = false;
		int curActivityEntryId = GetCurActivityEntryId();
		foreach (int curActivityArea in GetCurActivityAreaList(_1: true))
		{
			text = string.Format(Singleton<RedPointSystem>.Instance._0024opb(RedPointSystem.E_UIList.E_MAIN_YunShan_Area), curActivityArea.ToString());
			if (!flag2 && IsAreaNewUnlock(curActivityEntryId, curActivityArea))
			{
				flag2 = true;
				Singleton<RedPointSystem>.Instance._0024Lpb(text, 1);
			}
			else
			{
				Singleton<RedPointSystem>.Instance._0024Lpb(text, 0);
			}
		}
		bool flag3 = LianYaoHelper.RefreshRedPoint();
		return (flag2 || !flag) | flag3;
	}

	public static bool IsYunShanOpen(bool _1 = false)
	{
		bool result = true;
		if (!PlayerContext.GamePlayer._0024lpD(GameFunctionType.GameFunctionType_YunShan, out var _))
		{
			if (_1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_YunShan);
			}
			result = false;
		}
		ILBOperationalActivityBase activityInfo = GetActivityInfo();
		if (activityInfo == null || !activityInfo._0024jCe(PlayerContext.GetCurrServerTime()))
		{
			result = false;
		}
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_YunShan, _1: false))
		{
			result = false;
		}
		return result;
	}

	public static ILBOperationalActivityBase GetActivityInfo()
	{
		return PlayerContext.GamePlayer._0024FTD(OperationalActivityType.OperationalActivityType_YunShan, (ILBOperationalActivityBase iLBOperationalActivityBase) => iLBOperationalActivityBase._0024jCe(PlayerContext.GetCurrServerTime()));
	}

	public static void EnterYunShanActivity(UIIntent _1, bool _1 = true)
	{
		int curActivityEntryId = GetCurActivityEntryId();
		ConfigDataYunShanEntryInfo entryConfig = ConfigDataLoader.Instance.GetConfigDataYunShanEntryInfo(GetCurActivityEntryId());
		List<int> areaList = GetCurActivityAreaList(_1: true);
		if (!HasAreaAnyEventPass(curActivityEntryId, areaList.get_Item(0)))
		{
			UIIntentReturnable rootIntent = new UIIntentReturnable(_1, typeof(YunShanBigMapUITask).Name);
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
							UIManager.Instance.FindUITaskWithName(_1.TargetTaskName)?.Pause();
						});
					}
				});
			});
		}
		else if (YunShanBigMapUITask.StartUITask(_1, _1) != null)
		{
			UIManager.Instance.FindUITaskWithName(_1.TargetTaskName)?.Pause();
		}
		GameStaticVar.gamePlayer._0024pUd(GameFunctionType.GameFunctionType_YunShan, EnterDayRedPointParam);
		GameStaticVar.gamePlayer._0024OUd(GameFunctionType.GameFunctionType_YunShan, EnterDayRedPointParam, GameStaticVar.playerContext.GetCurrServerTime().DayOfYear);
	}

	public static bool IsAreaAllMainEventPass(int _1)
	{
		if (!GameStaticVar.gamePlayer._0024RZD(_1))
		{
			return false;
		}
		foreach (ConfigDataYunShanEventInfo value in ConfigDataLoader.Instance.GetAllConfigDataYunShanEventInfo().Values)
		{
			if (value.Area == _1 && value.IsMaster && !GameStaticVar.gamePlayer._0024fAD(GetCurActivityEntryId(), value.ID))
			{
				return false;
			}
		}
		return true;
	}

	public static List<int> GetCurActivityAreaList(bool _1 = false)
	{
		ConfigDataYunShanEntryInfo configDataYunShanEntryInfo = ConfigDataLoader.Instance.GetConfigDataYunShanEntryInfo(GetCurActivityEntryId());
		if (configDataYunShanEntryInfo == null)
		{
			return new List<int>();
		}
		List<int> list = new List<int>();
		foreach (ConfigDataYunShanAreaInfo value in ConfigDataLoader.Instance.GetAllConfigDataYunShanAreaInfo().Values)
		{
			if (value.EntryId == configDataYunShanEntryInfo.ID && (!_1 || value.Type == YunShanAreaType.YunShanAreaType_Explore))
			{
				list.Add(value.ID);
			}
		}
		return list;
	}

	public static bool HasAreaAnyEventPass(int _1, int _1)
	{
		foreach (ConfigDataYunShanEventInfo value in ConfigDataLoader.Instance.GetAllConfigDataYunShanEventInfo().Values)
		{
			if (value.Area == _1 && GameStaticVar.gamePlayer._0024fAD(_1, value.ID))
			{
				return true;
			}
		}
		return false;
	}

	public static void PlayPv(int _1, Action _1 = null)
	{
		Action action = () =>
		{
			if (_1 != null)
			{
				_1();
			}
		};
		ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(_1);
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
		return GetActivityInfo()?._0024ECe().OperationalActivityParms.get_Item(0).P1 ?? 0;
	}

	public static List<int> GetMapListRedPoint(int _1)
	{
		List<int> _2 = null;
		GameStaticVar.gamePlayer._0024RUd(GameFunctionType.GameFunctionType_YunShan, GetCurActivityEntryId() + _1, out _2);
		if (_2 == null)
		{
			_2 = new List<int>();
		}
		return _2;
	}

	public static bool IsAreaNewUnlock(int _1, int _1)
	{
		if (GameStaticVar.gamePlayer._0024RZD(_1) && !HasAreaAnyEventPass(GetCurActivityEntryId(), _1))
		{
			List<int> mapListRedPoint = GetMapListRedPoint(AreaUnlockRedPointParam);
			if (mapListRedPoint == null || !mapListRedPoint.Contains(_1))
			{
				return true;
			}
		}
		return false;
	}

	public static void SetMapListRedPoint(int _1, List<int> _1)
	{
		GameStaticVar.gamePlayer._0024rUd(GameFunctionType.GameFunctionType_YunShan, GetCurActivityEntryId() + _1);
		GameStaticVar.gamePlayer._0024QUd(GameFunctionType.GameFunctionType_YunShan, GetCurActivityEntryId() + _1, _1);
	}
}
