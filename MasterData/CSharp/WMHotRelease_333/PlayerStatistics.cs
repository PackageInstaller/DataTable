using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStatistics
{
	private class EventData
	{
		public string EvtMissionId;

		public Action EvtCallback;
	}

	private static PlayerStatistics _inst;

	private bool disFlag;

	private Dictionary<PlayerStatisticsType, int> _dataDic = new Dictionary<PlayerStatisticsType, int>();

	private Dictionary<PlayerStatisticsType, List<EventData>> _evtMap = new Dictionary<PlayerStatisticsType, List<EventData>>();

	private Dictionary<PlayerStatisticsType, List<EventData>> _addMap = new Dictionary<PlayerStatisticsType, List<EventData>>();

	private Dictionary<PlayerStatisticsType, List<EventData>> _removeMap = new Dictionary<PlayerStatisticsType, List<EventData>>();

	private Queue<PlayerStatisticsType> _disList = new Queue<PlayerStatisticsType>();

	public static PlayerStatistics Inst => _inst ?? (_inst = new PlayerStatistics());

	public void Startup(Dictionary<string, object> missionInfo)
	{
		_dataDic.Clear();
	}

	public void AddData(PlayerStatisticsType type, int addNum)
	{
		if (_dataDic.ContainsKey(type))
		{
			_dataDic.get_Item(type) += addNum;
		}
		else
		{
			_dataDic.Add(type, addNum);
		}
	}

	public int GetTypeData(PlayerStatisticsType type)
	{
		int value = 0;
		_dataDic.TryGetValue(type, out value);
		return value;
	}

	public void AddListener(PlayerStatisticsType type, Action func, string missionId)
	{
		if (!_evtMap.ContainsKey(type))
		{
			_evtMap.Add(type, new List<EventData>());
		}
		if (disFlag)
		{
			EventData eventData = new EventData();
			eventData.EvtCallback = func;
			eventData.EvtMissionId = missionId;
			if (!_addMap.ContainsKey(type))
			{
				_addMap.Add(type, new List<EventData>());
			}
			_addMap.get_Item(type).Add(eventData);
			return;
		}
		int count = _evtMap.get_Item(type).Count;
		for (int i = 0; i < count; i++)
		{
			EventData eventData2 = _evtMap.get_Item(type).get_Item(i);
			if (eventData2.EvtMissionId == missionId && eventData2.EvtCallback == func)
			{
				if (WMUtilPlatform.IsEditor)
				{
					Debug.LogWarning("事件重复添加:" + type);
				}
				return;
			}
		}
		EventData eventData3 = new EventData();
		eventData3.EvtCallback = func;
		eventData3.EvtMissionId = missionId;
		_evtMap.get_Item(type).Add(eventData3);
	}

	public void RemoveListener(PlayerStatisticsType type, Action func, string missionId)
	{
		if (!_evtMap.ContainsKey(type))
		{
			return;
		}
		if (disFlag)
		{
			EventData eventData = new EventData();
			eventData.EvtCallback = func;
			eventData.EvtMissionId = missionId;
			if (!_removeMap.ContainsKey(type))
			{
				_removeMap.Add(type, new List<EventData>());
			}
			_removeMap.get_Item(type).Add(eventData);
			return;
		}
		int count = _evtMap.get_Item(type).Count;
		for (int num = count - 1; num >= 0; num--)
		{
			EventData eventData2 = _evtMap.get_Item(type).get_Item(num);
			if (eventData2 != null && eventData2.EvtCallback == func && eventData2.EvtMissionId == missionId)
			{
				_evtMap.get_Item(type).RemoveAt(num);
				break;
			}
		}
	}

	private void DispatchEvent(PlayerStatisticsType type)
	{
		if (disFlag)
		{
			_disList.Enqueue(type);
			return;
		}
		List<EventData> value = null;
		if (_evtMap.TryGetValue(type, out value) && value != null)
		{
			for (int i = 0; i < value.Count; i++)
			{
				try
				{
					value.get_Item(i).EvtCallback();
				}
				catch (Exception ex)
				{
					Debug.LogError(ex.ToString());
				}
			}
		}
		disFlag = false;
		List<EventData> list = null;
		foreach (PlayerStatisticsType key in _removeMap.Keys)
		{
			list = _removeMap.get_Item(key);
			int count = list.Count;
			for (int j = 0; j < count; j++)
			{
				RemoveListener(key, list.get_Item(j).EvtCallback, list.get_Item(j).EvtMissionId);
			}
			list.Clear();
		}
		foreach (PlayerStatisticsType key2 in _addMap.Keys)
		{
			list = _addMap.get_Item(key2);
			int count2 = list.Count;
			for (int k = 0; k < count2; k++)
			{
				AddListener(key2, list.get_Item(k).EvtCallback, list.get_Item(k).EvtMissionId);
			}
			list.Clear();
		}
		if (_disList.Count > 0)
		{
			PlayerStatisticsType type2 = _disList.Dequeue();
			DispatchEvent(type2);
		}
	}
}
