using System.Collections.Generic;
using CfgTable;

namespace IQIGame.Onigao.GamePlay;

public static class APIUIQuest
{
	public static readonly int[][] TabTypes = new int[3][]
	{
		new int[2] { 1, 2 },
		new int[1] { 1 },
		new int[1] { 2 }
	};

	public static readonly List<QuestType> ShowQuestType = new List<QuestType>
	{
		QuestType.Main,
		QuestType.Side,
		QuestType.Interlude,
		QuestType.Activity,
		QuestType.Dating,
		QuestType.Detective,
		QuestType.MapExploration
	};

	public static string GetQuestTitle(QuestTargetType targetType)
	{
		return targetType switch
		{
			QuestTargetType.Switch => UIAPI.GetText(1000196), 
			QuestTargetType.JoinAll => UIAPI.GetText(1000197), 
			QuestTargetType.JoinAny => UIAPI.GetText(1000198), 
			QuestTargetType.JoinMany => UIAPI.GetText(1000199), 
			_ => UIAPI.GetText(1000196), 
		};
	}

	public static string GetTargetDesc(string cfgDesc, int progress, int targetNum, int status)
	{
		string arg = string.Format(cfgDesc, progress, targetNum);
		string arg2 = "#54C5CF";
		switch (status)
		{
		case 0:
			arg2 = "#FFFFFF";
			break;
		case 2:
			arg2 = "#FE2B2B";
			break;
		}
		return $"<color={arg2}>{arg}</color>";
	}

	public static string ShowDailyQuestPoints(int num)
	{
		return $"x{num}";
	}

	public static string GetDailyQuestPointsDescNum(int num, int targetNum)
	{
		string arg = "#54C5CF";
		return $"<color={arg}><size=36>{num}</size></color>/{targetNum}";
	}

	public static float DailyQuestProgressOffseet(float per)
	{
		if ((double)per < 0.2)
		{
			per /= 2f;
			return per;
		}
		if (per < 1f)
		{
			per -= 0.09f;
			return per;
		}
		return per;
	}

	public static string GetQuestTypeName(QuestType questType)
	{
		return questType switch
		{
			QuestType.Main => UIAPI.GetText(1000200), 
			QuestType.Side => UIAPI.GetText(1000201), 
			QuestType.Interlude => UIAPI.GetText(1000202), 
			QuestType.Activity => UIAPI.GetText(1000203), 
			QuestType.Dating => UIAPI.GetText(1000204), 
			QuestType.Detective => UIAPI.GetText(1000205), 
			QuestType.MapExploration => UIAPI.GetText(1000206), 
			_ => string.Empty, 
		};
	}

	public static string GetQuestTypeIcon(QuestType questType)
	{
		int num = questType switch
		{
			QuestType.Main => 1, 
			QuestType.Side => 2, 
			QuestType.Interlude => 3, 
			QuestType.Activity => 4, 
			QuestType.Dating => 5, 
			QuestType.Detective => 6, 
			QuestType.MapExploration => 7, 
			_ => 0, 
		};
		if (num != 0)
		{
			return $"Res/05_Images/Sprite/UIQuest/Quest_Type_0{num}.png";
		}
		return string.Empty;
	}
}
