using System;
using System.Text;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public static class SoulAbyssNewHardUtil
{
	public static bool IsFuncOpen(bool p1 = false)
	{
		bool result = true;
		if (!GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_AbysslChallengeNewHard, out var p2))
		{
			if (p1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_AbysslChallengeNewHard);
			}
			result = false;
		}
		if (ConfigDataAbysslChallengeExtInfo.Default == null)
		{
			p2 = 3101;
			if (p1)
			{
				TipWindowUITask.ShowTipWindow(p2, TipWindowUITask.TipType.Normal);
			}
			result = false;
		}
		if (ConfigDataAbysslChallengeExtInfo.Default.DT_NewHardStartTime > GameStaticVar.playerContext.GetCurrServerTime())
		{
			if (p1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_AbyssChallengeNewHardTimeUnlockTip);
			}
			result = false;
		}
		if (!GameStaticVar.gamePlayer._0024cQD(ConfigDataAbysslChallengeExtInfo.Default.NewHardOpenConds, out p2))
		{
			if (p1)
			{
				TipWindowUITask.ShowTipWindow(p2, TipWindowUITask.TipType.Normal);
			}
			result = false;
		}
		return result;
	}

	public static void StartBattle(AbyssChallengeRoundInfo p1, int p2)
	{
		ConfigDataAbysslChallengeHalfPartInfo configDataAbysslChallengeHalfPartInfo = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeHalfPartInfo(p2);
		string text = null;
		if (configDataAbysslChallengeHalfPartInfo.IsFirstHalf)
		{
			if (p1.FirstHalfPass)
			{
				text = ConfigDataUtils._0024thb(StringTableId.StringTableId_SoulAbyssNewHardFirstHalfRepeatBattleTip);
			}
		}
		else
		{
			bool flag = true;
			foreach (int secondFormationCharId in p1.SecondFormationCharIds)
			{
				if (secondFormationCharId == 0)
				{
					flag = false;
					break;
				}
			}
			if (!flag)
			{
				text = ConfigDataUtils._0024thb(StringTableId.StringTableId_SoulAbyssNewHardSecondHalfNotSetFormationTip);
			}
		}
		if (text != null)
		{
			MessageBox.Show(text, () =>
			{
				DoStartBattle(p2);
			}, () =>
			{
			});
		}
		else
		{
			DoStartBattle(p2);
		}
	}

	public static void DoStartBattle(int p1)
	{
		ConfigDataAbysslChallengeHalfPartInfo halfPartInfo = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeHalfPartInfo(p1);
		AbyssChallengeRoundInfo roundInfo = GameStaticVar.gamePlayer._0024EhD();
		SoulAbyssNewHardBattleStartNetTask soulAbyssNewHardBattleStartNetTask = new SoulAbyssNewHardBattleStartNetTask(roundInfo.Round, halfPartInfo.IsFirstHalf);
		soulAbyssNewHardBattleStartNetTask.EventOnStop += (Task task) =>
		{
			if (!(task is SoulAbyssNewHardBattleStartNetTask soulAbyssNewHardBattleStartNetTask2))
			{
				Debug.LogError($"SoulAbyssNewHardBattleStartNetTask networkError {task.GetType().Name}");
			}
			else if (soulAbyssNewHardBattleStartNetTask2.Result != 0)
			{
				WorldMapUtil.HanleEnterLevelError(soulAbyssNewHardBattleStartNetTask2.Result);
			}
			else
			{
				int num = 0;
				num = ((!halfPartInfo.IsFirstHalf) ? roundInfo.SecondBattleSceneId : ConfigDataLoader.Instance.GetConfigDataAbysslChallengeBattlePoolInfo(roundInfo.FirstBattlePoolId).BattleSceneId);
				Singleton<HappeningManager>.Instance.StartBattleHappening(BattleType.BattleType_AbysslChallengeNewHard, num);
			}
		};
		soulAbyssNewHardBattleStartNetTask.Start();
	}

	public static int GetRankIndex(RankingListType p1)
	{
		foreach (ConfigDataAbysslChallengeRankInfo value in ConfigDataLoader.Instance.GetAllConfigDataAbysslChallengeRankInfo().Values)
		{
			if (value.NewRankType == p1)
			{
				return value.ID;
			}
		}
		return -1;
	}

	public static bool IsAchievementComp(int p1)
	{
		return GameStaticVar.gamePlayer._0024EhD()?.FirstHalfAchievementIds.Contains(p1) ?? false;
	}

	public static string GetDropSoulPreviewStr()
	{
		if (!IsFuncOpen())
		{
			return null;
		}
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = GameStaticVar.gamePlayer._0024EhD();
		if (abyssChallengeRoundInfo == null)
		{
			return null;
		}
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		foreach (ACNHDropSoalPreInfo dropSoalPreview in ConfigDataAbysslChallengeExtInfo.Default.DropSoalPreviewList)
		{
			DateTime dateTime = abyssChallengeRoundInfo.StartTime.AddDays(dropSoalPreview.StartWeek * 7);
			if (currServerTime < dateTime)
			{
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(dropSoalPreview.SoalItemId);
				return string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_HuanHaiYuanJiDropTip), configDataItemInfo.ItemName);
			}
		}
		return null;
	}

	public static string GetCoverImage()
	{
		string result = "Assets/GameProject/RuntimeAssets/UI/UIImage/UnchartedBanner_ABS/Mystsries_051.png@Mystsries_051";
		if (!IsFuncOpen())
		{
			return result;
		}
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = GameStaticVar.gamePlayer._0024EhD();
		if (abyssChallengeRoundInfo == null)
		{
			return result;
		}
		ConfigDataAbysslChallengeBattleSceneInfo configDataAbysslChallengeBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeBattleSceneInfo(abyssChallengeRoundInfo.SecondBattleSceneId);
		if (configDataAbysslChallengeBattleSceneInfo != null)
		{
			return configDataAbysslChallengeBattleSceneInfo.EntryImagePath;
		}
		return result;
	}

	private static string TimeSpanToString(TimeSpan p1)
	{
		string value = ConfigDataUtils._0024thb(StringTableId.StringTableId_Time_Day);
		string value2 = ConfigDataUtils._0024thb(StringTableId.StringTableId_Time_Hour);
		string value3 = ConfigDataUtils._0024thb(StringTableId.StringTableId_Time_Minute);
		StringBuilder stringBuilder = new StringBuilder();
		if (p1.Days > 0)
		{
			stringBuilder.Append(p1.Days.ToString());
			stringBuilder.Append(value);
		}
		else if (p1.Hours > 0)
		{
			stringBuilder.Append(p1.Hours.ToString());
			stringBuilder.Append(value2);
		}
		else
		{
			stringBuilder.Append(Mathf.Max(p1.Minutes, 1));
			stringBuilder.Append(value3);
		}
		return stringBuilder.ToString();
	}
}
