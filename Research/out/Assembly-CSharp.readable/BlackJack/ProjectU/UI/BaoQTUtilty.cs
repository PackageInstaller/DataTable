using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.UI;

public static class BaoQTUtilty
{
	public const int BookDialogueRedPointIndex = 97;

	public const int ClueNoteRedPointIndex = 98;

	public const int CaseRedPointOffset = 100;

	public const int CharacterRedPointIndex = 99;

	public static bool IsActivityOpen()
	{
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_BaoQingTian);
		if (activityInfo == null)
		{
			return false;
		}
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_BaoQingTian, p2: false) && activityInfo._0024kke(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			return !UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_BaoQingTianClueNote, p2: false);
		}
		return false;
	}

	public static void UpdateRedPoint()
	{
		XianJianChallengeUtils.UpdateChallengeRedPoint();
		bool flag = HasCaseCanJudge() || HasCaseCanOpenBattle() || IsBaoQingTianNew();
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_BAOQING_TIAN, flag ? 1 : 0);
	}

	public static bool IsBaoQingTianNew()
	{
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		if (playerContext == null)
		{
			return false;
		}
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_BaoQingTian);
		if (activityInfo == null || OperateActivityUIUtil.IsPastActivity(activityInfo._0024eke()))
		{
			return false;
		}
		int p = activityInfo._0024eke();
		int dayOfYear = playerContext.GetCurrServerTime().DayOfYear;
		int p2 = 0;
		if (playerContext.GamePlayer._0024BAD(GameFunctionType.GameFunctionType_BaoQingTian, p, out p2))
		{
			if (p2 == 0)
			{
				return true;
			}
			return p2 != dayOfYear;
		}
		return true;
	}

	public static void AddBaoQTDailyNew()
	{
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		if (playerContext == null)
		{
			return;
		}
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_BaoQingTian);
		if (activityInfo != null)
		{
			int p = activityInfo._0024eke();
			int dayOfYear = playerContext.GetCurrServerTime().DayOfYear;
			int p2 = 0;
			if (playerContext.GamePlayer._0024BAD(GameFunctionType.GameFunctionType_BaoQingTian, p, out p2))
			{
				playerContext.GamePlayer._0024bAD(GameFunctionType.GameFunctionType_BaoQingTian, p);
				playerContext.GamePlayer._0024AAD(GameFunctionType.GameFunctionType_BaoQingTian, p, dayOfYear);
			}
			else
			{
				playerContext.GamePlayer._0024AAD(GameFunctionType.GameFunctionType_BaoQingTian, p, dayOfYear);
			}
		}
	}

	public static bool HasNoteUITaskRedPoint()
	{
		if (!HasCaseDescRedPoint())
		{
			return HasCharacterRedPoint();
		}
		return true;
	}

	public static bool HasNewClueRedPoint()
	{
		int num = GameStaticVar.gamePlayer._0024pjD();
		if (num == 0)
		{
			return false;
		}
		ConfigDataBaoQingTianActivityInfo configDataBaoQingTianActivityInfo = ConfigDataLoader.Instance.GetConfigDataBaoQingTianActivityInfo(num);
		if (configDataBaoQingTianActivityInfo == null || configDataBaoQingTianActivityInfo.CaseList == null || configDataBaoQingTianActivityInfo.CaseList.Count == 0)
		{
			return false;
		}
		List<int> clueReadList = GetClueReadList();
		foreach (int @case in configDataBaoQingTianActivityInfo.CaseList)
		{
			foreach (int caseNoteId in GetCaseNoteIdList(@case))
			{
				if (!clueReadList.Contains(caseNoteId))
				{
					return true;
				}
			}
		}
		return false;
	}

	public static bool HasCaseCanJudge()
	{
		int num = GameStaticVar.gamePlayer._0024pjD();
		if (num == 0)
		{
			return false;
		}
		ConfigDataBaoQingTianActivityInfo configDataBaoQingTianActivityInfo = ConfigDataLoader.Instance.GetConfigDataBaoQingTianActivityInfo(num);
		if (configDataBaoQingTianActivityInfo == null || configDataBaoQingTianActivityInfo.CaseList == null || configDataBaoQingTianActivityInfo.CaseList.Count == 0)
		{
			return false;
		}
		foreach (int @case in configDataBaoQingTianActivityInfo.CaseList)
		{
			foreach (BaoQingTianQuestionInfo questionInfo in GetCaseInfo(@case).QuestionInfos)
			{
				if (!questionInfo.IsCompleted)
				{
					return true;
				}
			}
		}
		return false;
	}

	public static bool HasCaseCanOpenBattle()
	{
		int num = GameStaticVar.gamePlayer._0024pjD();
		if (num == 0)
		{
			return false;
		}
		ConfigDataBaoQingTianActivityInfo configDataBaoQingTianActivityInfo = ConfigDataLoader.Instance.GetConfigDataBaoQingTianActivityInfo(num);
		if (configDataBaoQingTianActivityInfo == null || configDataBaoQingTianActivityInfo.CaseList == null || configDataBaoQingTianActivityInfo.CaseList.Count == 0)
		{
			return false;
		}
		List<int> list = new List<int>();
		foreach (int @case in configDataBaoQingTianActivityInfo.CaseList)
		{
			if (!GameStaticVar.gamePlayer._0024sjD(@case))
			{
				list.Add(@case);
			}
		}
		foreach (int item in list)
		{
			bool flag = true;
			BaoQingTianCaseInfo caseInfo = GetCaseInfo(item);
			if (caseInfo == null)
			{
				continue;
			}
			foreach (ConfigDataBaoQingTianQuestionInfo questionConf in caseInfo.Config.QuestionConfs)
			{
				BaoQingTianQuestionInfo baoQingTianQuestionInfo = caseInfo._0024cEb(questionConf.ID);
				if (baoQingTianQuestionInfo == null)
				{
					flag = false;
				}
				else if (!baoQingTianQuestionInfo.IsCompleted)
				{
					flag = false;
				}
			}
			if (flag)
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsNewActivity()
	{
		int num = GameStaticVar.gamePlayer._0024pjD();
		int p = 0;
		GameStaticVar.gamePlayer._0024BAD(GameFunctionType.GameFunctionType_BaoQingTian, 0, out p);
		if (num != 0 && p != num)
		{
			GameStaticVar.gamePlayer._0024cAD(GameFunctionType.GameFunctionType_BaoQingTian);
			GameStaticVar.gamePlayer._0024AAD(GameFunctionType.GameFunctionType_BaoQingTian, 0, num);
			return true;
		}
		return false;
	}

	public static BaoQingTianCaseInfo GetCaseInfo(int p1)
	{
		BaoQingTianCaseInfo baoQingTianCaseInfo = GameStaticVar.gamePlayer._0024PjD(p1);
		if (baoQingTianCaseInfo == null)
		{
			baoQingTianCaseInfo = new BaoQingTianCaseInfo(p1);
		}
		return baoQingTianCaseInfo;
	}

	public static List<int> GetCaseNoteIdList(int p1)
	{
		BaoQingTianCaseInfo caseInfo = GetCaseInfo(p1);
		List<int> list = new List<int>();
		foreach (int noteId in caseInfo.NoteIds)
		{
			ConfigDataBaoQingTianNoteInfo configDataBaoQingTianNoteInfo = ConfigDataLoader.Instance.GetConfigDataBaoQingTianNoteInfo(noteId);
			if (configDataBaoQingTianNoteInfo != null && configDataBaoQingTianNoteInfo.CaseId == caseInfo.Id)
			{
				list.Add(noteId);
			}
		}
		return list;
	}

	public static List<int> GetCaseDesList(int p1)
	{
		List<int> list = new List<int>();
		ConfigDataBaoQingTianCaseInfo configDataBaoQingTianCaseInfo = ConfigDataLoader.Instance.GetConfigDataBaoQingTianCaseInfo(p1);
		if (configDataBaoQingTianCaseInfo != null)
		{
			foreach (ConfigDataBaoQingTianCaseDescriptInfo descriptConf in configDataBaoQingTianCaseInfo.DescriptConfs)
			{
				if (GameStaticVar.gamePlayer._0024cQD(descriptConf.UnlockCond, out var _))
				{
					list.Add(descriptConf.ID);
				}
			}
		}
		return list;
	}

	public static int GetFistUnlockCase()
	{
		int num = GameStaticVar.gamePlayer._0024pjD();
		if (num == 0)
		{
			return 0;
		}
		ConfigDataBaoQingTianActivityInfo configDataBaoQingTianActivityInfo = ConfigDataLoader.Instance.GetConfigDataBaoQingTianActivityInfo(num);
		if (configDataBaoQingTianActivityInfo == null || configDataBaoQingTianActivityInfo.CaseList == null || configDataBaoQingTianActivityInfo.CaseList.Count == 0)
		{
			return 0;
		}
		foreach (int @case in configDataBaoQingTianActivityInfo.CaseList)
		{
			ConfigDataBaoQingTianCaseInfo configDataBaoQingTianCaseInfo = ConfigDataLoader.Instance.GetConfigDataBaoQingTianCaseInfo(@case);
			if (GameStaticVar.gamePlayer._0024cQD(configDataBaoQingTianCaseInfo.UnlockCond, out var p))
			{
				return @case;
			}
			if (configDataBaoQingTianCaseInfo.DescriptConfs.Count <= 0)
			{
				continue;
			}
			foreach (ConfigDataBaoQingTianCaseDescriptInfo descriptConf in configDataBaoQingTianCaseInfo.DescriptConfs)
			{
				if (GameStaticVar.gamePlayer._0024cQD(descriptConf.UnlockCond, out p))
				{
					return configDataBaoQingTianCaseInfo.ID;
				}
			}
		}
		return 0;
	}

	public static int GetCurCase()
	{
		int result = 0;
		int num = GameStaticVar.gamePlayer._0024pjD();
		if (num == 0)
		{
			return 0;
		}
		ConfigDataBaoQingTianActivityInfo configDataBaoQingTianActivityInfo = ConfigDataLoader.Instance.GetConfigDataBaoQingTianActivityInfo(num);
		if (configDataBaoQingTianActivityInfo == null || configDataBaoQingTianActivityInfo.CaseList == null || configDataBaoQingTianActivityInfo.CaseList.Count == 0)
		{
			return 0;
		}
		foreach (int @case in configDataBaoQingTianActivityInfo.CaseList)
		{
			ConfigDataBaoQingTianCaseInfo configDataBaoQingTianCaseInfo = ConfigDataLoader.Instance.GetConfigDataBaoQingTianCaseInfo(@case);
			if (GameStaticVar.gamePlayer._0024cQD(configDataBaoQingTianCaseInfo.UnlockCond, out var _))
			{
				result = @case;
			}
		}
		return result;
	}

	private static List<int> GetReadList(int p1)
	{
		if (!GameStaticVar.gamePlayer._0024DAD(GameFunctionType.GameFunctionType_BaoQingTian, p1, out var p2))
		{
			return new List<int>();
		}
		return p2;
	}

	public static void SetReadList(int p1, List<int> p2)
	{
		GameStaticVar.gamePlayer._0024dAD(GameFunctionType.GameFunctionType_BaoQingTian, p1);
		GameStaticVar.gamePlayer._0024CAD(GameFunctionType.GameFunctionType_BaoQingTian, p1, p2);
	}

	public static List<int> GetBookDialogueReadList()
	{
		return GetReadList(97);
	}

	public static void SetBookDialogueReadList(List<int> p1)
	{
		SetReadList(97, p1);
	}

	public static bool HasCaseDescRedPoint()
	{
		ConfigDataBaoQingTianActivityInfo configDataBaoQingTianActivityInfo = ConfigDataLoader.Instance.GetConfigDataBaoQingTianActivityInfo(GameStaticVar.gamePlayer._0024pjD());
		if (configDataBaoQingTianActivityInfo == null)
		{
			return false;
		}
		foreach (int @case in configDataBaoQingTianActivityInfo.CaseList)
		{
			if (GetCaseDescReadList(@case).Count != GetCaseDesList(@case).Count)
			{
				return true;
			}
		}
		return false;
	}

	public static bool HasCharacterRedPoint()
	{
		ConfigDataBaoQingTianActivityInfo configDataBaoQingTianActivityInfo = ConfigDataLoader.Instance.GetConfigDataBaoQingTianActivityInfo(GameStaticVar.gamePlayer._0024pjD());
		if (configDataBaoQingTianActivityInfo == null)
		{
			return false;
		}
		RepeatedField<int> caseList = configDataBaoQingTianActivityInfo.CaseList;
		List<int> list = new List<int>();
		foreach (int item in caseList)
		{
			ConfigDataBaoQingTianCaseInfo configDataBaoQingTianCaseInfo = ConfigDataLoader.Instance.GetConfigDataBaoQingTianCaseInfo(item);
			list.AddRange(configDataBaoQingTianCaseInfo.CharacterList);
		}
		List<int> characterReadList = GetCharacterReadList();
		foreach (int item2 in list)
		{
			ConfigDataBaoQingTianCharacterInfo configDataBaoQingTianCharacterInfo = ConfigDataLoader.Instance.GetConfigDataBaoQingTianCharacterInfo(item2);
			if (!characterReadList.Contains(configDataBaoQingTianCharacterInfo.ID) && GameStaticVar.gamePlayer._0024cQD(configDataBaoQingTianCharacterInfo.UnlockCond, out var _))
			{
				return true;
			}
		}
		return false;
	}

	public static List<int> GetClueReadList()
	{
		return GetReadList(98);
	}

	public static List<int> GetCaseDescReadList(int p1)
	{
		return GetReadList(p1 + 100);
	}

	public static List<int> GetCharacterReadList()
	{
		return GetReadList(99);
	}

	public static void SetCharacterReadList(List<int> p1)
	{
		SetReadList(99, p1);
	}

	public static void SetCaseDescReadList(int p1, List<int> p2)
	{
		SetReadList(p1 + 100, p2);
	}

	public static void SetClueReadList(List<int> p1)
	{
		SetReadList(98, p1);
	}

	public static int GetActivityId()
	{
		return OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_BaoQingTian)?._0024eke() ?? 0;
	}
}
