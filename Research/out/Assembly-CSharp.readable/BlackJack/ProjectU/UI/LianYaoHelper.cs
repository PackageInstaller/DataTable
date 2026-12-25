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
	public static Sprite GetMatIconById(int p1)
	{
		return AssetUtility.GetSprite(ConfigDataLoader.Instance.GetConfigDataRefineDemonMaterialInfo(p1).HeadImage);
	}

	public static int GetEntryId()
	{
		return YunShanUIUtility.GetEntryIdByActivity();
	}

	public static int GetOverFireSeconds()
	{
		return ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_LianYaoFireOverdoseTime) / 1000;
	}

	public static void FinishGameReq(RefineDemonGameInstance p1, Action<bool> p2 = null)
	{
		YunShanRefineDemonSingleGameStatistic p3 = p1._0024gtc();
		YunShanLianYaoFinishGameNetTask yunShanLianYaoFinishGameNetTask = new YunShanLianYaoFinishGameNetTask(p1.m_context.m_entryId, p3);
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
			if (p2 != null)
			{
				p2(obj);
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
		return GameStaticVar.gamePlayer._0024FGD(entryIdByActivity, configDataYunShanEntryInfo.UnlockRefineDemonEventId);
	}

	private static bool HasMissionCompletedWaitConfirm()
	{
		int entryId = GetEntryId();
		ConfigDataRefineDemonEntryInfo configDataRefineDemonEntryInfo = ConfigDataLoader.Instance.GetConfigDataRefineDemonEntryInfo(entryId);
		foreach (int infoMission in configDataRefineDemonEntryInfo.InfoMissions)
		{
			ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = GameStaticVar.gamePlayer._0024oyD(infoMission);
			if (iLBGamePlayerProcessingMissionBase != null && iLBGamePlayerProcessingMissionBase._0024ije())
			{
				return true;
			}
		}
		foreach (int challengeMission in configDataRefineDemonEntryInfo.ChallengeMissions)
		{
			ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase2 = GameStaticVar.gamePlayer._0024oyD(challengeMission);
			if (iLBGamePlayerProcessingMissionBase2 != null && iLBGamePlayerProcessingMissionBase2._0024ije())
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
			Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_YunShan_LianYao_Book_Mission, 0);
			Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_YunShan_LianYao_Book_Daily, 0);
			return false;
		}
		bool flag = HasMissionCompletedWaitConfirm();
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_YunShan_LianYao_Book_Mission, flag ? 1 : 0);
		bool flag2 = true;
		int dayOfYear = GameStaticVar.playerContext.GetCurrServerTime().DayOfYear;
		int p = 0;
		if (GameStaticVar.gamePlayer._0024BAD(GameFunctionType.GameFunctionType_YunShan, YunShanBigMapUIUtil.EnterLianYaoDayRedPointParam, out p))
		{
			if (p == 0)
			{
				flag2 = false;
			}
			flag2 = p == dayOfYear;
		}
		else
		{
			flag2 = false;
		}
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_YunShan_LianYao_Book_Daily, (!flag2) ? 1 : 0);
		if (!flag)
		{
			return !flag2;
		}
		return true;
	}
}
