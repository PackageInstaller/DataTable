using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.CommonDefine.CommonDefine;

public class HomeTravelInfo
{
	public List<int> CharacterIds = new List<int>();

	public List<int> EventIds = new List<int>();

	public List<HomeTravelEventTextProcess> EventTextProcesses = new List<HomeTravelEventTextProcess>();

	public Dictionary<int, bool> CompleteAchievementIds = new Dictionary<int, bool>();

	public List<int> FoodIds = new List<int>();

	public int CityId { get; set; }

	public DateTime StartTime { get; set; }

	public DateTime EndTime { get; set; }

	public int CustomId { get; set; }

	public void InitEventTextProcesses()
	{
		EventTextProcesses.Clear();
		for (int i = 0; i < EventIds.Count; i++)
		{
			int num = EventIds.get_Item(i);
			ConfigDataHomeTravelEventInfo configDataHomeTravelEventInfo = ConfigDataLoader.Instance.GetConfigDataHomeTravelEventInfo(num);
			if (configDataHomeTravelEventInfo == null)
			{
				continue;
			}
			foreach (int item in configDataHomeTravelEventInfo.Drsc)
			{
				HomeTravelEventTextProcess homeTravelEventTextProcess = new HomeTravelEventTextProcess();
				homeTravelEventTextProcess.TextId = item;
				homeTravelEventTextProcess.IsCompleted = false;
				EventTextProcesses.Add(homeTravelEventTextProcess);
			}
		}
		double totalSeconds = (EndTime - StartTime).TotalSeconds;
		int num2 = EventTextProcesses.Count - 1;
		double value = totalSeconds / (double)num2;
		DateTime endTime = StartTime;
		for (int j = 0; j < EventTextProcesses.Count; j++)
		{
			EventTextProcesses.get_Item(j).EndTime = endTime;
			endTime = endTime.AddSeconds(value);
		}
	}

	public bool IsTravelComplete(DateTime _1)
	{
		if (!IsAllEventTextProcessEnd())
		{
			return false;
		}
		return _1 >= EndTime;
	}

	public bool IsAllEventTextProcessEnd()
	{
		foreach (HomeTravelEventTextProcess eventTextProcess in EventTextProcesses)
		{
			if (!eventTextProcess.IsCompleted)
			{
				return false;
			}
		}
		return true;
	}

	public List<HomeTravelEventTextProcess> GetEndProcessList()
	{
		List<HomeTravelEventTextProcess> list = new List<HomeTravelEventTextProcess>();
		for (int i = 0; i < EventTextProcesses.Count && EventTextProcesses.get_Item(i).IsCompleted; i++)
		{
			list.Add(EventTextProcesses.get_Item(i));
		}
		return list;
	}

	public void GetStartEndTimeByEventPoolType(HomeTravelEventPoolType _1, out DateTime _1, out DateTime _1)
	{
		_1 = (_1 = DateTime.MinValue);
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < EventIds.Count; i++)
		{
			ConfigDataHomeTravelEventInfo configDataHomeTravelEventInfo = ConfigDataLoader.Instance.GetConfigDataHomeTravelEventInfo(EventIds.get_Item(i));
			if (configDataHomeTravelEventInfo.EventPoolType == _1 && configDataHomeTravelEventInfo.Drsc.Count != 0)
			{
				if (num == 0)
				{
					num = configDataHomeTravelEventInfo.Drsc.get_Item(0);
				}
				num2 = configDataHomeTravelEventInfo.Drsc.get_Item(configDataHomeTravelEventInfo.Drsc.Count - 1);
			}
		}
		for (int j = 0; j < EventTextProcesses.Count; j++)
		{
			HomeTravelEventTextProcess homeTravelEventTextProcess = EventTextProcesses.get_Item(j);
			if (homeTravelEventTextProcess.TextId == num)
			{
				_1 = homeTravelEventTextProcess.EndTime;
			}
			if (homeTravelEventTextProcess.TextId == num2)
			{
				if (j < EventTextProcesses.Count - 1)
				{
					_1 = EventTextProcesses.get_Item(j + 1).EndTime;
				}
				else
				{
					_1 = homeTravelEventTextProcess.EndTime;
				}
				break;
			}
		}
	}
}
