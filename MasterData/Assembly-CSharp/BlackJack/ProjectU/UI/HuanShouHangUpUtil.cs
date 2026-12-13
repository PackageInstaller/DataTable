using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public static class HuanShouHangUpUtil
{
	private static int m_huanShouHangUpRedPointParam = 100;

	public static bool CanTakeResourcePoint(bool _1 = false)
	{
		if (_1)
		{
			int _2 = 0;
			GameStaticVar.gamePlayer._0024Zzd(GameFunctionType.GameFunctionType_SelfBuildSectHuanShou, m_huanShouHangUpRedPointParam, out _2);
			if (_2 != SBSectHomeUIUtil.GetCurSeasonID())
			{
				return false;
			}
		}
		if (!SBSectHomeUIUtil.IsOnSeason())
		{
			return false;
		}
		bool result = false;
		foreach (int key in ConfigDataLoader.Instance.GetAllConfigDataSBSectHuanShouResourcePointInfo().Keys)
		{
			if (GameStaticVar.gamePlayer._0024Dde(key) > 0)
			{
				result = true;
			}
		}
		return result;
	}

	public static void SetHangUpRewardProcessState(CommonUIStateController _1)
	{
		float num = 0f;
		foreach (ConfigDataSBSectHuanShouResourcePointInfo value in ConfigDataLoader.Instance.GetAllConfigDataSBSectHuanShouResourcePointInfo().Values)
		{
			float num2 = 100f * (float)GameStaticVar.gamePlayer._0024Dde(value.ID) / (float)value.MaxStoreAmount;
			if (num < num2)
			{
				num = num2;
			}
		}
		string text;
		if (num >= 75f)
		{
			text = "100";
		}
		else if (num >= 50f)
		{
			text = "75";
		}
		else if (num >= 25f)
		{
			text = "50";
		}
		else
		{
			text = ((num > 0.0001f) ? "25" : "0");
		}
		_1.SetToUIStateExtra(text);
	}

	public static void TaskAllResourcePoint(Action<bool> _1 = null)
	{
		List<int> list = new List<int>();
		foreach (int key in ConfigDataLoader.Instance.GetAllConfigDataSBSectHuanShouResourcePointInfo().Keys)
		{
			if (GameStaticVar.gamePlayer._0024Dde(key) > 0)
			{
				list.Add(key);
			}
		}
		if (list.Count == 0)
		{
			Singleton<EventManager>.Instance._0024VNb(EventID.HuanShou_ResourcePoint_TakeAllResource, _1: true);
			if (_1 != null)
			{
				_1(obj: false);
			}
			return;
		}
		HuanShouTakeResourcePointNetTask huanShouTakeResourcePointNetTask = new HuanShouTakeResourcePointNetTask();
		huanShouTakeResourcePointNetTask.EventOnStop += (Task task) =>
		{
			HuanShouTakeResourcePointNetTask huanShouTakeResourcePointNetTask2 = task as HuanShouTakeResourcePointNetTask;
			if (huanShouTakeResourcePointNetTask2 != null && huanShouTakeResourcePointNetTask2.Result == 0)
			{
				ShowRewardUITask.StartUITask(huanShouTakeResourcePointNetTask2.ItemList);
				Singleton<EventManager>.Instance._0024VNb(EventID.HuanShou_ResourcePoint_TakeAllResource, _1: true);
			}
			else
			{
				Singleton<EventManager>.Instance._0024VNb(EventID.HuanShou_ResourcePoint_TakeAllResource, _1: false);
			}
			if (_1 != null)
			{
				_1(huanShouTakeResourcePointNetTask2.Result == 0);
			}
		};
		huanShouTakeResourcePointNetTask.Start();
	}

	public static void SetHuanShouHangUpEnterSeasonRedPoint(int _1)
	{
		GameStaticVar.gamePlayer._0024zzd(GameFunctionType.GameFunctionType_SelfBuildSectHuanShou, m_huanShouHangUpRedPointParam);
		GameStaticVar.gamePlayer._0024Yzd(GameFunctionType.GameFunctionType_SelfBuildSectHuanShou, m_huanShouHangUpRedPointParam, _1);
	}
}
