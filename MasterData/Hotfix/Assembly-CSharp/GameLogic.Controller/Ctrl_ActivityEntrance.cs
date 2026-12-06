using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using UnityEngine;

namespace GameLogic.Controller;

public class Ctrl_ActivityEntrance : UIController<ActivityEntranceModel>
{
	private float refreshTimeInterval = 2f;

	private float nextRefreshTime;

	public bool IsActivityOpen(int activityId)
	{
		for (int i = 0; i < Model.ActivityDataList.Count; i++)
		{
			if (Model.ActivityDataList.get_Item(i).csvData.ID == activityId)
			{
				return Model.ActivityDataList.get_Item(i).IsOpen;
			}
		}
		return false;
	}

	public bool IsActivitySubTypeOpen(EnumActivitySubType activitySubType)
	{
		for (int i = 0; i < Model.ActivityDataList.Count; i++)
		{
			if (Model.ActivityDataList.get_Item(i) != null && Model.ActivityDataList.get_Item(i).csvData != null)
			{
				GameData_Activity data = Singleton<DataHub>.Get().GetData<GameData_Activity>(Model.ActivityDataList.get_Item(i).csvData.ID);
				if (data != null && data.subType == (int)activitySubType)
				{
					return Model.ActivityDataList.get_Item(i).IsOpen;
				}
			}
		}
		return false;
	}

	public int GetOpenActivitySubType(EnumActivitySubType activitySubType)
	{
		for (int i = 0; i < Model.ActivityDataList.Count; i++)
		{
			if (Model.ActivityDataList.get_Item(i) != null && Model.ActivityDataList.get_Item(i).csvData != null)
			{
				GameData_Activity data = Singleton<DataHub>.Get().GetData<GameData_Activity>(Model.ActivityDataList.get_Item(i).csvData.ID);
				if (data != null && data.subType == (int)activitySubType && Model.ActivityDataList.get_Item(i).IsOpen)
				{
					return data.ID;
				}
			}
		}
		return -1;
	}

	public CommonActivityData GetActivatedData(int activityId)
	{
		for (int i = 0; i < Model.ActivityDataList.Count; i++)
		{
			if (Model.ActivityDataList.get_Item(i).csvData.ID == activityId)
			{
				return Model.ActivityDataList.get_Item(i);
			}
		}
		return null;
	}

	public CommonActivityData GetActivatedData(EnumActivitySubType activitySubType, bool refreshBeforeGet = false)
	{
		for (int i = 0; i < Model.ActivityDataList.Count; i++)
		{
			if (Model.ActivityDataList.get_Item(i) == null)
			{
				continue;
			}
			if (refreshBeforeGet)
			{
				Model.ActivityDataList.get_Item(i).RefreshStatus();
			}
			if (Model.ActivityDataList.get_Item(i).IsOpen && Model.ActivityDataList.get_Item(i).csvData != null)
			{
				GameData_Activity data = Singleton<DataHub>.Get().GetData<GameData_Activity>(Model.ActivityDataList.get_Item(i).csvData.ID);
				if (data != null && data.subType == (int)activitySubType)
				{
					return Model.ActivityDataList.get_Item(i);
				}
			}
		}
		return null;
	}

	public List<CommonActivityData> GetActivatedDatas(EnumActivitySubType activitySubType)
	{
		List<CommonActivityData> list = new List<CommonActivityData>();
		for (int i = 0; i < Model.ActivityDataList.Count; i++)
		{
			if (Model.ActivityDataList.get_Item(i) != null && Model.ActivityDataList.get_Item(i).csvData != null)
			{
				GameData_Activity data = Singleton<DataHub>.Get().GetData<GameData_Activity>(Model.ActivityDataList.get_Item(i).csvData.ID);
				if (data != null && data.subType == (int)activitySubType)
				{
					list.Add(Model.ActivityDataList.get_Item(i));
				}
			}
		}
		return list;
	}

	public List<CommonActivityData> GetActivatedDataList()
	{
		return Model.ActivatedActivityDataList;
	}

	public List<CommonActivityData> GetBannnerDataList()
	{
		return Model.ActivatedBannerList;
	}

	public List<CommonActivityData> GetRechargeBannnerDataList()
	{
		return Model.ActivatedRechargeBannerList;
	}

	protected override void SubscribeSignal()
	{
	}

	protected override void UnsubscribeSignal()
	{
	}

	public void UpdateActivatedDataList()
	{
		Model.RefreshActivatedDataList();
	}

	public void SetActivityCompled(int activityId)
	{
		for (int i = 0; i < Model.ActivityDataList.Count; i++)
		{
			if (activityId == Model.ActivityDataList.get_Item(i).csvData.ID)
			{
				Model.ActivityDataList.get_Item(i).SetCompleted();
			}
		}
		Model.RefreshActivatedDataList();
	}

	public void SetActivityCompled(EnumActivitySubType activitySubType)
	{
		for (int i = 0; i < Model.ActivityDataList.Count; i++)
		{
			if (activitySubType == (EnumActivitySubType)Model.ActivityDataList.get_Item(i).csvData.subType)
			{
				Model.ActivityDataList.get_Item(i).SetCompleted();
			}
		}
		Model.RefreshActivatedDataList();
	}

	public void RemoveActivityNewMark(EnumActivitySubType activitySubType)
	{
		for (int i = 0; i < Model.ActivityDataList.Count; i++)
		{
			if (activitySubType == (EnumActivitySubType)Model.ActivityDataList.get_Item(i).csvData.subType)
			{
				Singleton<RedManager>.Get().RemoveActivityNewRed(Model.ActivityDataList.get_Item(i).csvData.ID);
			}
		}
	}

	private void Update()
	{
		if (Model != null)
		{
			if (nextRefreshTime == 0f)
			{
				nextRefreshTime = Time.realtimeSinceStartup + refreshTimeInterval;
			}
			else if (nextRefreshTime < Time.realtimeSinceStartup)
			{
				nextRefreshTime = Time.realtimeSinceStartup + refreshTimeInterval;
				Model.RefreshActivatedDataList();
			}
		}
	}

	public int GetDungeonDropExtraTimes(EnumActivitySubType activitySubType)
	{
		int result = 0;
		CommonActivityData activatedData = GetActivatedData(activitySubType);
		if (activatedData != null)
		{
			GameData_ActivityDungeonDrop data = Singleton<DataHub>.Get().GetData<GameData_ActivityDungeonDrop>(activatedData.csvData.ID);
			if (data != null)
			{
				return data.Times;
			}
		}
		return result;
	}

	public GameData_ActivityDungeonDrop GetDungeonDropGamedata(int dungeonType)
	{
		List<CommonActivityData> allDungeonDropDataActivityData = GetAllDungeonDropDataActivityData();
		for (int i = 0; i < allDungeonDropDataActivityData.Count; i++)
		{
			GameData_ActivityDungeonDrop data = Singleton<DataHub>.Get().GetData<GameData_ActivityDungeonDrop>(allDungeonDropDataActivityData.get_Item(i).csvData.ID);
			if (data != null && data.DungeonType.ParseIntFromStr_noCache().Contains(dungeonType))
			{
				return data;
			}
		}
		return null;
	}

	public List<CommonActivityData> GetAllDungeonDropDataActivityData()
	{
		List<CommonActivityData> list = new List<CommonActivityData>();
		CommonActivityData activatedData = GetActivatedData(EnumActivitySubType.DailyDungeonDrop);
		if (activatedData != null)
		{
			list.Add(activatedData);
		}
		CommonActivityData activatedData2 = GetActivatedData(EnumActivitySubType.CareerDungeonDrop);
		if (activatedData2 != null)
		{
			list.Add(activatedData2);
		}
		CommonActivityData activatedData3 = GetActivatedData(EnumActivitySubType.SuitDungeonDrop);
		if (activatedData3 != null)
		{
			list.Add(activatedData3);
		}
		CommonActivityData activatedData4 = GetActivatedData(EnumActivitySubType.RougeDungeonDrop);
		if (activatedData4 != null)
		{
			list.Add(activatedData4);
		}
		return list;
	}

	public int GetDungeonDropRewardCount(int activityId)
	{
		return Model.GetActivityDungeonMultipCount(activityId);
	}

	public void UpdateDungeonDropRewardCount(int dungeonType, int count)
	{
		GameData_ActivityDungeonDrop dungeonDropGamedata = GetDungeonDropGamedata(dungeonType);
		if (dungeonDropGamedata != null)
		{
			Model.UpdateActivityDungeonMultip(dungeonDropGamedata.ID, count);
		}
	}

	public string GetDungeonDropRewardCountDesc(GameData_ActivityDungeonDrop dropData, string current, int limitCount)
	{
		string empty = string.Empty;
		if (dropData == null)
		{
			return empty;
		}
		if (dropData.Type == 2)
		{
			return GLMisc.StringText("UI_AcitityDungeonDropLimitWeek_" + dropData.Times, current, limitCount.ToString());
		}
		if (dropData.Type == 99)
		{
			return GLMisc.StringText("UI_AcitityDungeonDropLimitActivity_" + dropData.Times, current, limitCount.ToString());
		}
		return GLMisc.StringText("UI_AcitityDungeonDropLimit_" + dropData.Times, current, limitCount.ToString());
	}
}
