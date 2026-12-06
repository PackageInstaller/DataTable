using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.UI;

namespace GameLogic.GameModules.PlayerModule;

public class AchieveManager : IDisposable
{
	private Dictionary<AchieveType, Dictionary<int, List<TaskData>>> allAchieveTypeDic = new Dictionary<AchieveType, Dictionary<int, List<TaskData>>>();

	private Dictionary<AchieveType, List<TaskData>> allAchieveListDic = new Dictionary<AchieveType, List<TaskData>>();

	private bool isInited;

	private AchieveManager()
	{
	}

	public void Dispose()
	{
	}

	public void InitAchieveDataList()
	{
		if (isInited)
		{
			return;
		}
		isInited = true;
		Dictionary<int, TaskData> allTaskData = DataMisc.GetAllTaskData();
		DataHub dataHub = Singleton<DataHub>.Get();
		int num = 21;
		foreach (KeyValuePair<int, TaskData> item in allTaskData)
		{
			TaskData value = item.Value;
			GameData_TaskAchieve data = dataHub.GetData<GameData_TaskAchieve>(value.TaskId, checkLegal: false);
			if (value.taskType == num && data != null)
			{
				AchieveType type = (AchieveType)data.type;
				if (!allAchieveTypeDic.TryGetValue(type, out var value2))
				{
					value2 = new Dictionary<int, List<TaskData>>();
					allAchieveTypeDic.Add(type, value2);
				}
				if (!value2.TryGetValue(data.page, out var value3))
				{
					value3 = new List<TaskData>();
					value2.Add(data.page, value3);
				}
				value3.Add(value);
				if (!allAchieveListDic.TryGetValue(type, out var value4))
				{
					value4 = new List<TaskData>();
					allAchieveListDic.Add(type, value4);
				}
				value4.Add(value);
			}
		}
	}

	public Dictionary<int, List<TaskData>> GetPageDic(AchieveType type)
	{
		if (allAchieveTypeDic.TryGetValue(type, out var value))
		{
			return value;
		}
		return new Dictionary<int, List<TaskData>>();
	}

	public List<TaskData> GetAchieveDataList(AchieveType type, int page = -1)
	{
		if (page == -1)
		{
			if (allAchieveListDic.TryGetValue(type, out var value))
			{
				return value;
			}
		}
		else if (allAchieveTypeDic.ContainsKey(type) && allAchieveTypeDic.get_Item(type).ContainsKey(page))
		{
			return allAchieveTypeDic.get_Item(type).get_Item(page);
		}
		return new List<TaskData>();
	}

	public int GetAchieveCount(AchieveType type)
	{
		return GetAchieveDataList(type).Count;
	}

	public int GetAchieveCompletedCount(AchieveType type)
	{
		List<TaskData> achieveDataList = GetAchieveDataList(type);
		int num = 0;
		int num2 = 30;
		foreach (TaskData item in achieveDataList)
		{
			if (item.Status >= num2)
			{
				num++;
			}
		}
		return num;
	}

	public void OpenAchieveListPanel(AchieveType type)
	{
		UIMgr uIMgr = MonoSingleton<UIMgr>.Get();
		object[] array = new object[2]
		{
			Name_UI.UI_AchieveList,
			null
		};
		string[] array2 = new string[1];
		int num = (int)type;
		array2[0] = num.ToString();
		array[1] = array2;
		uIMgr.CmdUI<UICmd_OpenUIWithOption>(array);
	}

	public void ShowTaskTargetGetPanel(int stepId)
	{
		if (Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.Achievement))
		{
			MonoSingleton<UIMgr>.Get().RegisterWaitAction(WaitPipe.Achieve, Name_UI.UI_TargetGet, WaitActionSort.Notice, () =>
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUIWithOption>(new object[2]
				{
					Name_UI.UI_TargetGet,
					new string[1] { stepId.ToString() }
				});
			});
		}
	}

	public int GetAchievementCompleteCount(AchieveQuality quality)
	{
		int num = 30;
		int num2 = 0;
		foreach (KeyValuePair<AchieveType, List<TaskData>> item in allAchieveListDic)
		{
			foreach (TaskData item2 in item.Value)
			{
				if (item2.Status >= num && Singleton<DataHub>.Get().GetData<GameData_TaskAchieve>(item2.TaskId).rare == (int)quality)
				{
					num2++;
				}
			}
		}
		return num2;
	}
}
