using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public static class FengShenEventUtil
{
	public static void ShowEvent(int _1, int _1 = 0, Action<int, int> _1 = null)
	{
		Debug.Log("fengshenevent showevent: " + _1);
		FengShenEventDialogueUITask.StartUITask(_1, _1, (int num, int a, bool flag) =>
		{
			if (flag || !FengShenGameUtil.CanOpen())
			{
				if (_1 != null)
				{
					_1(num, -1);
				}
			}
			else
			{
				int realChooseIndex = Mathf.Max(a, 0);
				new FengShenHandleEventNetTask(_1, _1, realChooseIndex).Send((FengShenHandleEventNetTask fengShenHandleEventNetTask) =>
				{
					if (fengShenHandleEventNetTask.Result == 0)
					{
						FengShenEventUITask.StartUITask(num, realChooseIndex);
					}
					if (_1 != null)
					{
						_1(num, realChooseIndex);
					}
				});
			}
		});
	}

	public static FengShenTrainingInfo GetTrainingInfo()
	{
		return GameStaticVar.gamePlayer._0024jwd()?.TrainingInfo;
	}

	public static int GetMaxMoraleValue()
	{
		return FengShenGameUtil.GetEntryInfo()?.TrainingMoraleMax ?? 100;
	}

	public static float GetMoraleMultiple(int _1)
	{
		foreach (KeyValuePair<int, ConfigDataFengShenTrainingMoraleMultipleInfo> item in ConfigDataLoader.Instance.GetAllConfigDataFengShenTrainingMoraleMultipleInfo())
		{
			if (item.Value.LeftEndPoint <= _1 && item.Value.RightEndPoint > _1)
			{
				return (float)item.Value.Multiple * 1f / 10000f;
			}
		}
		return 1f;
	}

	public static int GetLocation(int _1)
	{
		FengShenRoundInfo roundInfo = FengShenGameUtil.GetRoundInfo();
		if (roundInfo == null)
		{
			return 0;
		}
		for (int i = 0; i < roundInfo.MapEvents.Count; i++)
		{
			if (roundInfo.MapEvents.get_Item(i).Id == _1)
			{
				return roundInfo.MapEvents.get_Item(i).Location;
			}
		}
		return 0;
	}

	public static string GetPropStringByPropType(FengShenTrainingPropertyType _1)
	{
		return _1 switch
		{
			FengShenTrainingPropertyType.FengShenTrainingPropertyType_Command => ConfigDataUtils._0024nGb(StringTableId.StringTableId_FengShenLeaderShipTip), 
			FengShenTrainingPropertyType.FengShenTrainingPropertyType_Charm => ConfigDataUtils._0024nGb(StringTableId.StringTableId_FengShenCharmTip), 
			FengShenTrainingPropertyType.FengShenTrainingPropertyType_Force => ConfigDataUtils._0024nGb(StringTableId.StringTableId_FengShenForceTip), 
			FengShenTrainingPropertyType.FengShenTrainingPropertyType_Intellect => ConfigDataUtils._0024nGb(StringTableId.StringTableId_FengShenIntelligenceTip), 
			FengShenTrainingPropertyType.FengShenTrainingPropertyType_Morale => ConfigDataUtils._0024nGb(StringTableId.StringTableId_FengShenMoraleTip), 
			_ => ConfigDataUtils._0024nGb(StringTableId.StringTableId_AllPropertyTip), 
		};
	}

	public static int GetNextChooseDialogueId(int _1)
	{
		for (ConfigDataDialogueInfo configDataDialogueInfo = ConfigDataLoader.Instance.GetConfigDataDialogueInfo(_1); configDataDialogueInfo != null; configDataDialogueInfo = ConfigDataLoader.Instance.GetConfigDataDialogueInfo(configDataDialogueInfo.NextID))
		{
			if (configDataDialogueInfo.ChooseItems != null && configDataDialogueInfo.ChooseItems.Count > 0)
			{
				return configDataDialogueInfo.ID;
			}
		}
		return 0;
	}

	public static void InitPropCtrl<T>(GameObject _1, List<T> _1) where T : UIControllerBase
	{
		_1.Clear();
		_1.Clear();
		int num = 1;
		foreach (GameObject child in _1.GetChildren())
		{
			if (!Enum.IsDefined(typeof(FengShenTrainingPropertyType), num))
			{
				break;
			}
			T item = GameObjectUtility.AddControllerToGameObject<T>(child);
			_1.Add(item);
			num++;
		}
	}

	public static bool IsTrainAssistLock()
	{
		ConfigDataFengShenEntryInfo entryInfo = FengShenGameUtil.GetEntryInfo();
		int num = ((entryInfo.TrainAssistUnlockInfo.Count > 0) ? entryInfo.TrainAssistUnlockInfo.get_Item(0) : 0);
		int num2 = ((entryInfo.TrainAssistUnlockInfo.Count > 1) ? entryInfo.TrainAssistUnlockInfo.get_Item(1) : 0);
		FengShenRoundInfo fengShenRoundInfo = GameStaticVar.gamePlayer._0024jwd();
		if (fengShenRoundInfo == null)
		{
			return true;
		}
		if (fengShenRoundInfo.Round > num)
		{
			return false;
		}
		if (fengShenRoundInfo.Round == num)
		{
			return FengShenGameUtil.GetServerTotalDay() < num2;
		}
		return true;
	}
}
