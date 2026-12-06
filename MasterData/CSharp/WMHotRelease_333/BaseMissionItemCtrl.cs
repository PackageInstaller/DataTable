using System.Collections.Generic;
using UnityEngine.UI;

public class BaseMissionItemCtrl : HotBehaviour
{
	protected MissionData _data;

	protected string GetProgressStr(Image bar = null)
	{
		string empty = string.Empty;
		switch (_data.ConditionType)
		{
		case MissionConditionType.DefeatEnemyCount:
		case MissionConditionType.GetPropCount:
		case MissionConditionType.UseFunctionCount:
		case MissionConditionType.FinishMissionCount:
		case MissionConditionType.DefeatEnemyCount_CardId:
		{
			string[] array7 = _data.Param.Split(';');
			int num18 = int.Parse(array7[1]);
			int num19 = 0;
			if (_data.Complete)
			{
				num19 = num18;
			}
			else if (_data.Progress.Count != 0)
			{
				num19 = _data.Progress.get_Item(0);
			}
			empty = num19 + "/" + num18;
			if (bar != null)
			{
				bar.fillAmount = (float)num19 * 1f / (float)num18;
			}
			break;
		}
		case MissionConditionType.CardLevelUpCount:
		case MissionConditionType.DrawCardCount:
		case MissionConditionType.DefeatBoss:
		case MissionConditionType.DefeatAnyEnemy:
		case MissionConditionType.SweepCount:
		case MissionConditionType.UseStrength:
		case MissionConditionType.PlayerLevel:
		case MissionConditionType.ChangeCardGroupCount:
		case MissionConditionType.DrawFreeCardCount:
		case MissionConditionType.ChangeMainCardCount:
		case MissionConditionType.DrawTenCardCount:
		case MissionConditionType.EnterCardFileCount:
		case MissionConditionType.HaveFriendsCount:
		case MissionConditionType.CardCount:
		case MissionConditionType.BadgeExchangeCount:
		case MissionConditionType.CardTrainCount:
		case MissionConditionType.GetOilTimes:
		case MissionConditionType.GetDailyAwardPoint:
		case MissionConditionType.StartOilTimes:
		case MissionConditionType.DefeatEnemyWithoutBossWhenWin:
		case MissionConditionType.DefeatBossWhenWin:
		case MissionConditionType.GetTransportTimes:
		case MissionConditionType.UseSupportCardTimes:
		case MissionConditionType.RecoverPower:
		case MissionConditionType.TotalSignInCount:
		case MissionConditionType.SetOurSupportCard:
		case MissionConditionType.SignInCount:
		{
			int num21 = int.Parse(_data.Param);
			int num22 = 0;
			if (_data.Complete)
			{
				num22 = num21;
			}
			else if (_data.Progress.Count != 0)
			{
				num22 = _data.Progress.get_Item(0);
			}
			empty = num22 + "/" + num21;
			if (bar != null)
			{
				bar.fillAmount = (float)num22 * 1f / (float)num21;
			}
			break;
		}
		case MissionConditionType.DefeatAnyEnemyInTargetMaps:
		{
			int num30 = int.Parse(_data.Param.Split('#')[0]);
			int num31 = 0;
			if (_data.Complete)
			{
				num31 = num30;
			}
			else if (_data.Progress.Count != 0)
			{
				num31 = _data.Progress.get_Item(0);
			}
			empty = num31 + "/" + num30;
			if (bar != null)
			{
				bar.fillAmount = (float)num31 * 1f / (float)num30;
			}
			break;
		}
		case MissionConditionType.CardEliteLevel:
		case MissionConditionType.DailyLogin:
		{
			int num11 = 0;
			if (_data.Complete)
			{
				num11 = 1;
			}
			empty = num11 + "/1";
			if (bar != null)
			{
				bar.fillAmount = (float)num11 * 1f / 1f;
			}
			break;
		}
		case MissionConditionType.StageBattleWinCount:
		{
			string[] array6 = _data.Param.Split(';');
			int num14 = int.Parse(array6[2]);
			int num15 = 0;
			if (_data.Complete)
			{
				num15 = num14;
			}
			else if (_data.Progress.Count != 0)
			{
				num15 = _data.Progress.get_Item(0);
			}
			empty = num15 + "/" + num14;
			if (bar != null)
			{
				bar.fillAmount = (float)num15 * 1f / (float)num14;
			}
			break;
		}
		case MissionConditionType.FinishMissionList:
		case MissionConditionType.GetAwardMissionList:
		{
			string[] array = _data.Param.Split(';');
			int num3 = 0;
			foreach (int item in _data.Progress)
			{
				if (item == 1)
				{
					num3++;
				}
			}
			empty = num3 + "/" + array.Length;
			if (bar != null)
			{
				bar.fillAmount = (float)num3 * 1f / (float)array.Length;
			}
			break;
		}
		case MissionConditionType.ResStage3StarCount:
		{
			string[] array4 = _data.Param.Split('#');
			int num9 = int.Parse(array4[1]);
			int num10 = 0;
			if (_data.Complete)
			{
				num10 = num9;
			}
			else if (_data.Progress.Count != 0)
			{
				num10 = _data.Progress.get_Item(0);
			}
			empty = num10 + "/" + num9;
			if (bar != null)
			{
				bar.fillAmount = (float)num10 * 1f / (float)num9;
			}
			break;
		}
		case MissionConditionType.MultiStageBattleWinCount:
		{
			string[] array9 = _data.Param.Split('#');
			int num27 = 0;
			int num28 = 0;
			for (int j = 0; j < array9.Length; j++)
			{
				string[] array10 = array9[j].Split(';');
				int num29 = int.Parse(array10[2]);
				num27 += num29;
				if (!_data.Complete && _data.Progress.Count != 0)
				{
					num28 = ((_data.Progress.get_Item(j) <= num29) ? (num28 + _data.Progress.get_Item(j)) : (num28 + num29));
				}
			}
			if (_data.Complete)
			{
				num28 = num27;
			}
			empty = num28 + "/" + num27;
			if (bar != null)
			{
				bar.fillAmount = (float)num28 * 1f / (float)num27;
			}
			break;
		}
		case MissionConditionType.AnyStageBattleWinCountExceptType:
		case MissionConditionType.AnyStageBattleWinWithStartsCount:
		case MissionConditionType.AnyStageBattleWinCountIncludeType:
		{
			string[] array5 = _data.Param.Split('#');
			int num12 = int.Parse(array5[0].Split(';')[0]);
			int num13 = 0;
			if (_data.Complete)
			{
				num13 = num12;
			}
			else if (_data.Progress.Count != 0)
			{
				num13 = _data.Progress.get_Item(0);
			}
			empty = num13 + "/" + num12;
			if (bar != null)
			{
				bar.fillAmount = (float)num13 * 1f / (float)num12;
			}
			break;
		}
		case MissionConditionType.UsePropCount:
		{
			string[] array2 = _data.Param.Split('#');
			int num6 = 0;
			int num7 = 0;
			for (int i = 0; i < array2.Length; i++)
			{
				string[] array3 = array2[i].Split(';');
				int num8 = int.Parse(array3[1]);
				num6 += num8;
				if (!_data.Complete && _data.Progress.Count != 0)
				{
					num7 = ((_data.Progress.get_Item(i) <= num8) ? (num7 + _data.Progress.get_Item(i)) : (num7 + num8));
				}
			}
			if (_data.Complete)
			{
				num7 = num6;
			}
			empty = num7 + "/" + num6;
			if (bar != null)
			{
				bar.fillAmount = (float)num7 * 1f / (float)num6;
			}
			break;
		}
		case MissionConditionType.CardEliteLevelCount:
		case MissionConditionType.ActivitySkillLevelCount:
		case MissionConditionType.CardPotenLevelCount:
		case MissionConditionType.CardFitMainCount:
		case MissionConditionType.TypeChapterStoryLineStarsCount:
		{
			string[] array8 = _data.Param.Split(';');
			int num23 = int.Parse(array8[0]);
			int num24 = 0;
			if (_data.Complete)
			{
				num24 = num23;
			}
			else if (_data.Progress.Count != 0)
			{
				num24 = _data.Progress.get_Item(0);
			}
			empty = num24 + "/" + num23;
			if (bar != null)
			{
				bar.fillAmount = (float)num24 * 1f / (float)num23;
			}
			break;
		}
		case MissionConditionType.FinishStoryMaps:
			if (_data.Complete)
			{
				empty = 1 + "/" + 1;
				if (bar != null)
				{
					bar.fillAmount = 1f;
				}
			}
			else if (_data.Progress.Count != 0)
			{
				empty = _data.Progress.get_Item(0) + "/" + 1;
				if (bar != null)
				{
					bar.fillAmount = (float)_data.Progress.get_Item(0) * 1f / 1f;
				}
			}
			else
			{
				empty = 0 + "/" + 1;
				if (bar != null)
				{
					bar.fillAmount = 0f;
				}
			}
			break;
		case MissionConditionType.StageBattleWinInTrainMaps:
			empty = _data.Progress.Count + "/" + _data.Param.Split(';')[1].Split(',').Length;
			if (bar != null)
			{
				bar.fillAmount = (float)_data.Progress.Count / (float)_data.Param.Split(';')[1].Split(',').Length;
			}
			break;
		case MissionConditionType.DefeatEnemyInOneRoundInTrainMaps:
		{
			int num20 = (_data.Complete ? 1 : 0);
			empty = num20 + "/" + 1;
			if (bar != null)
			{
				bar.fillAmount = (float)num20 / 1f;
			}
			break;
		}
		case MissionConditionType.CompleteAllActMapsOfSpecChapterId:
		{
			int num4 = 0;
			int num5;
			if (_data.Complete)
			{
				num5 = LogicCache.DicActivityMapInfosOfChapter.get_Item(_data.Param).Count;
				num4 = num5;
			}
			else if (_data.Progress.Count > 0)
			{
				num5 = _data.Progress.get_Item(0);
				if (_data.Progress.Count > 1)
				{
					num4 = _data.Progress.get_Item(1);
				}
			}
			else
			{
				num5 = LogicCache.DicActivityMapInfosOfChapter.get_Item(_data.Param).Count;
			}
			empty = num4 + "/" + num5;
			if (bar != null)
			{
				bar.fillAmount = (float)num4 * 1f / (float)num5;
			}
			break;
		}
		case MissionConditionType.CompleteAllNoviceMaps:
		{
			int num25 = 0;
			int num26 = 0;
			if (_data.Progress.Count > 0)
			{
				num26 = _data.Progress.get_Item(0);
				if (_data.Progress.Count > 1)
				{
					num25 = _data.Progress.get_Item(1);
				}
			}
			else
			{
				IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> dicTrainMapInfos = LogicCache.DicTrainMapInfos;
				foreach (KeyValuePair<string, IReadOnlyDictionary<string, string>> item2 in dicTrainMapInfos)
				{
					if (!(item2.Value.get_Item("chapterId") == "0"))
					{
						num26++;
					}
				}
			}
			empty = num25 + "/" + num26;
			if (bar != null)
			{
				bar.fillAmount = (float)num25 * 1f / (float)num26;
			}
			break;
		}
		case MissionConditionType.CardArmySoldierLevelCount:
		case MissionConditionType.CardArmyTypeLevelCount:
		{
			int num16 = int.Parse(_data.Param.Split(';')[1]);
			int num17 = 0;
			if (_data.Complete)
			{
				num17 = num16;
			}
			else if (_data.Progress.Count != 0)
			{
				num17 = _data.Progress.get_Item(0);
			}
			empty = num17 + "/" + num16;
			if (bar != null)
			{
				bar.fillAmount = (float)num17 * 1f / (float)num16;
			}
			break;
		}
		default:
		{
			int num = 0;
			int num2 = int.Parse(_data.Param.Split(';')[0]);
			num = ((!_data.Complete) ? ((_data.Progress.Count > 0) ? _data.Progress.get_Item(0) : 0) : num2);
			empty = num + "/" + num2;
			if (bar != null)
			{
				bar.fillAmount = (float)num / (float)num2;
			}
			break;
		}
		}
		return empty;
	}
}
