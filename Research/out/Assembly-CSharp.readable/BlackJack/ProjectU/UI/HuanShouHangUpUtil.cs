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

	public static bool CanTakeResourcePoint(bool p1 = false)
	{
		if (p1)
		{
			int p2 = 0;
			GameStaticVar.gamePlayer._0024BAD(GameFunctionType.GameFunctionType_SelfBuildSectHuanShou, m_huanShouHangUpRedPointParam, out p2);
			if (p2 != SBSectHomeUIUtil.GetCurSeasonID())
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
			if (GameStaticVar.gamePlayer._0024mee(key) > 0)
			{
				result = true;
			}
		}
		return result;
	}

	public static void SetHangUpRewardProcessState(CommonUIStateController p1)
	{
		float num = 0f;
		foreach (ConfigDataSBSectHuanShouResourcePointInfo value in ConfigDataLoader.Instance.GetAllConfigDataSBSectHuanShouResourcePointInfo().Values)
		{
			float num2 = 100f * (float)GameStaticVar.gamePlayer._0024mee(value.ID) / (float)value.MaxStoreAmount;
			if (num < num2)
			{
				num = num2;
			}
		}
		string p2;
		if (num >= 75f)
		{
			p2 = "100";
		}
		else if (num >= 50f)
		{
			p2 = "75";
		}
		else if (num >= 25f)
		{
			p2 = "50";
		}
		else
		{
			p2 = ((num > 0.0001f) ? "25" : "0");
		}
		p1.SetToUIStateExtra(p2);
	}

	public static void TaskAllResourcePoint(Action<bool> p1 = null)
	{
		List<int> list = new List<int>();
		foreach (int key in ConfigDataLoader.Instance.GetAllConfigDataSBSectHuanShouResourcePointInfo().Keys)
		{
			if (GameStaticVar.gamePlayer._0024mee(key) > 0)
			{
				list.Add(key);
			}
		}
		if (list.Count == 0)
		{
			Singleton<EventManager>.Instance._0024BOb(EventID.HuanShou_ResourcePoint_TakeAllResource, p2: true);
			if (p1 != null)
			{
				p1(obj: false);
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
				Singleton<EventManager>.Instance._0024BOb(EventID.HuanShou_ResourcePoint_TakeAllResource, p2: true);
			}
			else
			{
				Singleton<EventManager>.Instance._0024BOb(EventID.HuanShou_ResourcePoint_TakeAllResource, p2: false);
			}
			if (p1 != null)
			{
				p1(huanShouTakeResourcePointNetTask2.Result == 0);
			}
		};
		huanShouTakeResourcePointNetTask.Start();
	}

	public static void SetHuanShouHangUpEnterSeasonRedPoint(int p1)
	{
		GameStaticVar.gamePlayer._0024bAD(GameFunctionType.GameFunctionType_SelfBuildSectHuanShou, m_huanShouHangUpRedPointParam);
		GameStaticVar.gamePlayer._0024AAD(GameFunctionType.GameFunctionType_SelfBuildSectHuanShou, m_huanShouHangUpRedPointParam, p1);
	}
}
