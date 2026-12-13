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
	public static bool IsFuncOpen(bool _1 = false)
	{
		bool result = true;
		if (!GameStaticVar.gamePlayer._0024lpD(GameFunctionType.GameFunctionType_AbysslChallengeNewHard, out var _2))
		{
			if (_1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_AbysslChallengeNewHard);
			}
			result = false;
		}
		if (ConfigDataAbysslChallengeExtInfo.Default == null)
		{
			_2 = 3101;
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(_2, TipWindowUITask.TipType.Normal);
			}
			result = false;
		}
		if (ConfigDataAbysslChallengeExtInfo.Default.DT_NewHardStartTime > GameStaticVar.playerContext.GetCurrServerTime())
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_AbyssChallengeNewHardTimeUnlockTip);
			}
			result = false;
		}
		if (!GameStaticVar.gamePlayer._0024kkD(ConfigDataAbysslChallengeExtInfo.Default.NewHardOpenConds, out _2))
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(_2, TipWindowUITask.TipType.Normal);
			}
			result = false;
		}
		return result;
	}

	public static void StartBattle(AbyssChallengeRoundInfo _1, int _1)
	{
		ConfigDataAbysslChallengeHalfPartInfo configDataAbysslChallengeHalfPartInfo = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeHalfPartInfo(_1);
		string text = null;
		if (configDataAbysslChallengeHalfPartInfo.IsFirstHalf)
		{
			if (_1.FirstHalfPass)
			{
				text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_SoulAbyssNewHardFirstHalfRepeatBattleTip);
			}
		}
		else
		{
			bool flag = true;
			foreach (int secondFormationCharId in _1.SecondFormationCharIds)
			{
				if (secondFormationCharId == 0)
				{
					flag = false;
					break;
				}
			}
			if (!flag)
			{
				text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_SoulAbyssNewHardSecondHalfNotSetFormationTip);
			}
		}
		if (text != null)
		{
			MessageBox.Show(text, () =>
			{
				DoStartBattle(_1);
			}, () =>
			{
			});
		}
		else
		{
			DoStartBattle(_1);
		}
	}

	public static void DoStartBattle(int _1)
	{
		ConfigDataAbysslChallengeHalfPartInfo halfPartInfo = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeHalfPartInfo(_1);
		AbyssChallengeRoundInfo roundInfo = GameStaticVar.gamePlayer._0024ebD();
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

	public static int GetRankIndex(RankingListType _1)
	{
		foreach (ConfigDataAbysslChallengeRankInfo value in ConfigDataLoader.Instance.GetAllConfigDataAbysslChallengeRankInfo().Values)
		{
			if (value.NewRankType == _1)
			{
				return value.ID;
			}
		}
		return -1;
	}

	public static bool IsAchievementComp(int _1)
	{
		return GameStaticVar.gamePlayer._0024ebD()?.FirstHalfAchievementIds.Contains(_1) ?? false;
	}

	public static string GetDropSoulPreviewStr()
	{
		if (!IsFuncOpen())
		{
			return null;
		}
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = GameStaticVar.gamePlayer._0024ebD();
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
				return string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_HuanHaiYuanJiDropTip), configDataItemInfo.ItemName);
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
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = GameStaticVar.gamePlayer._0024ebD();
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

	private static string TimeSpanToString(TimeSpan _1)
	{
		string value = ConfigDataUtils._0024KGb(StringTableId.StringTableId_Time_Day);
		string value2 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_Time_Hour);
		string value3 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_Time_Minute);
		StringBuilder stringBuilder = new StringBuilder();
		if (_1.Days > 0)
		{
			stringBuilder.Append(_1.Days.ToString());
			stringBuilder.Append(value);
		}
		else if (_1.Hours > 0)
		{
			stringBuilder.Append(_1.Hours.ToString());
			stringBuilder.Append(value2);
		}
		else
		{
			stringBuilder.Append(Mathf.Max(_1.Minutes, 1));
			stringBuilder.Append(value3);
		}
		return stringBuilder.ToString();
	}
}
