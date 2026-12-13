using System;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public static class LianYaoHelper
{
	public static Sprite GetMatIconById(int _1)
	{
		return AssetUtility.GetSprite(ConfigDataLoader.Instance.GetConfigDataRefineDemonMaterialInfo(_1).HeadImage);
	}

	public static int GetEntryId()
	{
		return YunShanUIUtility.GetEntryIdByActivity();
	}

	public static int GetOverFireSeconds()
	{
		return ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_LianYaoFireOverdoseTime) / 1000;
	}

	public static void FinishGameReq(RefineDemonGameInstance _1, Action<bool> _1 = null)
	{
		YunShanRefineDemonSingleGameStatistic yunShanRefineDemonSingleGameStatistic = _1._0024msc();
		YunShanLianYaoFinishGameNetTask yunShanLianYaoFinishGameNetTask = new YunShanLianYaoFinishGameNetTask(_1.m_context.m_entryId, yunShanRefineDemonSingleGameStatistic);
		yunShanLianYaoFinishGameNetTask.EventOnStop += (Task task) =>
		{
			YunShanLianYaoFinishGameNetTask yunShanLianYaoFinishGameNetTask2 = task as YunShanLianYaoFinishGameNetTask;
			bool obj = false;
			if (yunShanLianYaoFinishGameNetTask2 == null)
			{
				Debug.LogError($"YunShanLianYaoFinishGameNetTask networkError {task.GetType().Name}");
			}
			else if (yunShanLianYaoFinishGameNetTask2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(yunShanLianYaoFinishGameNetTask2.Result);
			}
			else
			{
				obj = true;
			}
			if (_1 != null)
			{
				_1(obj);
			}
		};
		yunShanLianYaoFinishGameNetTask.Start();
	}

	public static bool IsLianYaoOpen()
	{
		int entryIdByActivity = YunShanUIUtility.GetEntryIdByActivity();
		ConfigDataYunShanEntryInfo configDataYunShanEntryInfo = ConfigDataLoader.Instance.GetConfigDataYunShanEntryInfo(entryIdByActivity);
		if (configDataYunShanEntryInfo == null)
		{
			return false;
		}
		return GameStaticVar.gamePlayer._0024DFD(entryIdByActivity, configDataYunShanEntryInfo.UnlockRefineDemonEventId);
	}

	private static bool HasMissionCompletedWaitConfirm()
	{
		int entryId = GetEntryId();
		ConfigDataRefineDemonEntryInfo configDataRefineDemonEntryInfo = ConfigDataLoader.Instance.GetConfigDataRefineDemonEntryInfo(entryId);
		foreach (int infoMission in configDataRefineDemonEntryInfo.InfoMissions)
		{
			ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = GameStaticVar.gamePlayer._0024mxD(infoMission);
			if (iLBGamePlayerProcessingMissionBase != null && iLBGamePlayerProcessingMissionBase._0024tHe())
			{
				return true;
			}
		}
		foreach (int challengeMission in configDataRefineDemonEntryInfo.ChallengeMissions)
		{
			ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase2 = GameStaticVar.gamePlayer._0024mxD(challengeMission);
			if (iLBGamePlayerProcessingMissionBase2 != null && iLBGamePlayerProcessingMissionBase2._0024tHe())
			{
				return true;
			}
		}
		return false;
	}

	public static bool RefreshRedPoint()
	{
		if (!IsLianYaoOpen())
		{
			Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_YunShan_LianYao_Book_Mission, 0);
			Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_YunShan_LianYao_Book_Daily, 0);
			return false;
		}
		bool flag = HasMissionCompletedWaitConfirm();
		Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_YunShan_LianYao_Book_Mission, flag ? 1 : 0);
		bool flag2 = true;
		int dayOfYear = GameStaticVar.playerContext.GetCurrServerTime().DayOfYear;
		int  = 0;
		if (GameStaticVar.gamePlayer._0024Zzd(GameFunctionType.GameFunctionType_YunShan, YunShanBigMapUIUtil.EnterLianYaoDayRedPointParam, out ))
		{
			if ( == 0)
			{
				flag2 = false;
			}
			flag2 =  == dayOfYear;
		}
		else
		{
			flag2 = false;
		}
		Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_YunShan_LianYao_Book_Daily, (!flag2) ? 1 : 0);
		if (!flag)
		{
			return !flag2;
		}
		return true;
	}
}
