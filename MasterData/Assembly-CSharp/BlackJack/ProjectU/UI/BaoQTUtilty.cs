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
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_BaoQingTian, _1: false) && activityInfo._0024vIe(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			return !UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_BaoQingTianClueNote, _1: false);
		}
		return false;
	}

	public static void UpdateRedPoint()
	{
		XianJianChallengeUtils.UpdateChallengeRedPoint();
		bool flag = HasCaseCanJudge() || HasCaseCanOpenBattle() || IsBaoQingTianNew();
		Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_BAOQING_TIAN, flag ? 1 : 0);
	}

	public static bool IsBaoQingTianNew()
	{
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		if (playerContext == null)
		{
			return false;
		}
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_BaoQingTian);
		if (activityInfo == null || OperateActivityUIUtil.IsPastActivity(activityInfo._0024pIe()))
		{
			return false;
		}
		int num = activityInfo._0024pIe();
		int dayOfYear = playerContext.GetCurrServerTime().DayOfYear;
		int  = 0;
		if (playerContext.GamePlayer._0024Zzd(GameFunctionType.GameFunctionType_BaoQingTian, num, out ))
		{
			if ( == 0)
			{
				return true;
			}
			return  != dayOfYear;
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
			int num = activityInfo._0024pIe();
			int dayOfYear = playerContext.GetCurrServerTime().DayOfYear;
			int  = 0;
			if (playerContext.GamePlayer._0024Zzd(GameFunctionType.GameFunctionType_BaoQingTian, num, out ))
			{
				playerContext.GamePlayer._0024zzd(GameFunctionType.GameFunctionType_BaoQingTian, num);
				playerContext.GamePlayer._0024Yzd(GameFunctionType.GameFunctionType_BaoQingTian, num, dayOfYear);
			}
			else
			{
				playerContext.GamePlayer._0024Yzd(GameFunctionType.GameFunctionType_BaoQingTian, num, dayOfYear);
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
		int num = GameStaticVar.gamePlayer._0024niD();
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
		int num = GameStaticVar.gamePlayer._0024niD();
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
		int num = GameStaticVar.gamePlayer._0024niD();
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
			if (!GameStaticVar.gamePlayer._0024qiD(@case))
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
				BaoQingTianQuestionInfo baoQingTianQuestionInfo = caseInfo._0024WDb(questionConf.ID);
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
		int num = GameStaticVar.gamePlayer._0024niD();
		int  = 0;
		GameStaticVar.gamePlayer._0024Zzd(GameFunctionType.GameFunctionType_BaoQingTian, 0, out );
		if (num != 0 &&  != num)
		{
			GameStaticVar.gamePlayer._0024aZd(GameFunctionType.GameFunctionType_BaoQingTian);
			GameStaticVar.gamePlayer._0024Yzd(GameFunctionType.GameFunctionType_BaoQingTian, 0, num);
			return true;
		}
		return false;
	}

	public static BaoQingTianCaseInfo GetCaseInfo(int _1)
	{
		BaoQingTianCaseInfo baoQingTianCaseInfo = GameStaticVar.gamePlayer._0024NiD(_1);
		if (baoQingTianCaseInfo == null)
		{
			baoQingTianCaseInfo = new BaoQingTianCaseInfo(_1);
		}
		return baoQingTianCaseInfo;
	}

	public static List<int> GetCaseNoteIdList(int _1)
	{
		BaoQingTianCaseInfo caseInfo = GetCaseInfo(_1);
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

	public static List<int> GetCaseDesList(int _1)
	{
		List<int> list = new List<int>();
		ConfigDataBaoQingTianCaseInfo configDataBaoQingTianCaseInfo = ConfigDataLoader.Instance.GetConfigDataBaoQingTianCaseInfo(_1);
		if (configDataBaoQingTianCaseInfo != null)
		{
			foreach (ConfigDataBaoQingTianCaseDescriptInfo descriptConf in configDataBaoQingTianCaseInfo.DescriptConfs)
			{
				if (GameStaticVar.gamePlayer._0024aPD(descriptConf.UnlockCond, out var _))
				{
					list.Add(descriptConf.ID);
				}
			}
		}
		return list;
	}

	public static int GetFistUnlockCase()
	{
		int num = GameStaticVar.gamePlayer._0024niD();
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
			if (GameStaticVar.gamePlayer._0024aPD(configDataBaoQingTianCaseInfo.UnlockCond, out var ))
			{
				return @case;
			}
			if (configDataBaoQingTianCaseInfo.DescriptConfs.Count <= 0)
			{
				continue;
			}
			foreach (ConfigDataBaoQingTianCaseDescriptInfo descriptConf in configDataBaoQingTianCaseInfo.DescriptConfs)
			{
				if (GameStaticVar.gamePlayer._0024aPD(descriptConf.UnlockCond, out ))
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
		int num = GameStaticVar.gamePlayer._0024niD();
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
			if (GameStaticVar.gamePlayer._0024aPD(configDataBaoQingTianCaseInfo.UnlockCond, out var _))
			{
				result = @case;
			}
		}
		return result;
	}

	private static List<int> GetReadList(int _1)
	{
		if (!GameStaticVar.gamePlayer._0024BZd(GameFunctionType.GameFunctionType_BaoQingTian, _1, out var _2))
		{
			return new List<int>();
		}
		return _2;
	}

	public static void SetReadList(int _1, List<int> _1)
	{
		GameStaticVar.gamePlayer._0024bZd(GameFunctionType.GameFunctionType_BaoQingTian, _1);
		GameStaticVar.gamePlayer._0024AZd(GameFunctionType.GameFunctionType_BaoQingTian, _1, _1);
	}

	public static List<int> GetBookDialogueReadList()
	{
		return GetReadList(97);
	}

	public static void SetBookDialogueReadList(List<int> _1)
	{
		SetReadList(97, _1);
	}

	public static bool HasCaseDescRedPoint()
	{
		ConfigDataBaoQingTianActivityInfo configDataBaoQingTianActivityInfo = ConfigDataLoader.Instance.GetConfigDataBaoQingTianActivityInfo(GameStaticVar.gamePlayer._0024niD());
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
		ConfigDataBaoQingTianActivityInfo configDataBaoQingTianActivityInfo = ConfigDataLoader.Instance.GetConfigDataBaoQingTianActivityInfo(GameStaticVar.gamePlayer._0024niD());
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
			if (!characterReadList.Contains(configDataBaoQingTianCharacterInfo.ID) && GameStaticVar.gamePlayer._0024aPD(configDataBaoQingTianCharacterInfo.UnlockCond, out var _))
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

	public static List<int> GetCaseDescReadList(int _1)
	{
		return GetReadList(_1 + 100);
	}

	public static List<int> GetCharacterReadList()
	{
		return GetReadList(99);
	}

	public static void SetCharacterReadList(List<int> _1)
	{
		SetReadList(99, _1);
	}

	public static void SetCaseDescReadList(int _1, List<int> _1)
	{
		SetReadList(_1 + 100, _1);
	}

	public static void SetClueReadList(List<int> _1)
	{
		SetReadList(98, _1);
	}

	public static int GetActivityId()
	{
		return OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_BaoQingTian)?._0024pIe() ?? 0;
	}
}
