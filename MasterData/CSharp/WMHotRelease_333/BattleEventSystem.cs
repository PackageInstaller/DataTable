using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class BattleEventSystem
{
	private class EventData
	{
		public object EvtObj;

		public Action<int, IParam> EvtCallback;
	}

	private class EvtDisInfo
	{
		public int EvtId;

		public IParam Param;
	}

	private Dictionary<int, List<EventData>> _evtMap = new Dictionary<int, List<EventData>>();

	private bool disFlag;

	private Dictionary<int, List<EventData>> _addMap = new Dictionary<int, List<EventData>>();

	private Dictionary<int, List<EventData>> _removeMap = new Dictionary<int, List<EventData>>();

	private Queue<EvtDisInfo> _disList = new Queue<EvtDisInfo>();

	private Dictionary<AttributeType, int> _attributeEventIdDic = new Dictionary<AttributeType, int>();

	public static BattleEventSystem Inst
	{
		[CompilerGenerated]
		get
		{
			return (!(BaseBattleScene.inst == null)) ? BaseBattleScene.inst.battleEventSystem : null;
		}
	}

	public BattleEventSystem()
	{
		InitAttributeEventId();
	}

	public void AddEventListener(int id, Action<int, IParam> func, object obj)
	{
		if (!_evtMap.ContainsKey(id))
		{
			_evtMap.Add(id, new List<EventData>());
		}
		if (disFlag)
		{
			EventData eventData = new EventData();
			eventData.EvtCallback = func;
			eventData.EvtObj = obj;
			if (!_addMap.ContainsKey(id))
			{
				_addMap.Add(id, new List<EventData>());
			}
			_addMap.get_Item(id).Add(eventData);
			return;
		}
		int count = _evtMap.get_Item(id).Count;
		for (int i = 0; i < count; i++)
		{
			EventData eventData2 = _evtMap.get_Item(id).get_Item(i);
			if (object.ReferenceEquals(eventData2.EvtObj, obj) && eventData2.EvtCallback == func)
			{
				if (EditorDebug.NeedShowLog())
				{
					Debug.LogWarning("事件重复添加:" + id);
				}
				return;
			}
		}
		EventData eventData3 = new EventData();
		eventData3.EvtCallback = func;
		eventData3.EvtObj = obj;
		_evtMap.get_Item(id).Add(eventData3);
	}

	public void RemoveEventListener(int id, Action<int, IParam> func, object obj)
	{
		if (!_evtMap.ContainsKey(id))
		{
			return;
		}
		if (disFlag)
		{
			EventData eventData = new EventData();
			eventData.EvtCallback = func;
			eventData.EvtObj = obj;
			if (!_removeMap.ContainsKey(id))
			{
				_removeMap.Add(id, new List<EventData>());
			}
			_removeMap.get_Item(id).Add(eventData);
			return;
		}
		int count = _evtMap.get_Item(id).Count;
		for (int num = count - 1; num >= 0; num--)
		{
			EventData eventData2 = _evtMap.get_Item(id).get_Item(num);
			if (eventData2 != null && eventData2.EvtCallback == func && object.ReferenceEquals(eventData2.EvtObj, obj))
			{
				_evtMap.get_Item(id).RemoveAt(num);
				break;
			}
		}
	}

	public void RemoveEventListenerOfObj(object callObj)
	{
		if (callObj == null)
		{
			Debug.LogWarning("移除事件的对象为空");
			return;
		}
		foreach (List<EventData> value in _evtMap.Values)
		{
			int count = value.Count;
			for (int num = count - 1; num >= 0; num--)
			{
				EventData eventData = value.get_Item(num);
				if (eventData != null && object.ReferenceEquals(eventData.EvtObj, callObj))
				{
					value.RemoveAt(num);
				}
			}
		}
	}

	public void DispatchEvent(int id, IParam param)
	{
		if (disFlag)
		{
			EvtDisInfo evtDisInfo = new EvtDisInfo();
			evtDisInfo.EvtId = id;
			evtDisInfo.Param = param;
			_disList.Enqueue(evtDisInfo);
			return;
		}
		List<EventData> value = null;
		if (_evtMap.TryGetValue(id, out value) && value != null)
		{
			List<EventData> list = new List<EventData>();
			list.AddRange(value);
			for (int i = 0; i < list.Count; i++)
			{
				try
				{
					list.get_Item(i).EvtCallback(id, param);
				}
				catch (Exception ex)
				{
					Debug.LogError(ex.ToString());
				}
			}
		}
		disFlag = false;
		List<EventData> list2 = null;
		foreach (int key in _removeMap.Keys)
		{
			list2 = _removeMap.get_Item(key);
			int count = list2.Count;
			for (int j = 0; j < count; j++)
			{
				RemoveEventListener(key, list2.get_Item(j).EvtCallback, list2.get_Item(j).EvtObj);
			}
			list2.Clear();
		}
		foreach (int key2 in _addMap.Keys)
		{
			list2 = _addMap.get_Item(key2);
			int count2 = list2.Count;
			for (int k = 0; k < count2; k++)
			{
				AddEventListener(key2, list2.get_Item(k).EvtCallback, list2.get_Item(k).EvtObj);
			}
			list2.Clear();
		}
		if (_disList.Count > 0)
		{
			EvtDisInfo evtDisInfo2 = _disList.Dequeue();
			DispatchEvent(evtDisInfo2.EvtId, evtDisInfo2.Param);
		}
	}

	private void InitAttributeEventId()
	{
	}

	public void DispatchUnitAttributeEvent(AttributeType attriType, int dynamicId, int oldValue)
	{
		BattleEventParam.BattleUnitAttriChangeParam.dynamicId = dynamicId;
		BattleEventParam.BattleUnitAttriChangeParam.AttriType = attriType;
		DispatchEvent(17, BattleEventParam.BattleUnitAttriChangeParam);
		if (_attributeEventIdDic.ContainsKey(attriType))
		{
			BattleEventParam.BattleUnitAttriChangeParam.dynamicId = dynamicId;
			BattleEventParam.BattleUnitAttriChangeParam.oldValue = oldValue;
			DispatchEvent(_attributeEventIdDic.get_Item(attriType), BattleEventParam.BattleUnitAttriChangeParam);
		}
	}

	public void Clear()
	{
		foreach (List<EventData> value in _evtMap.Values)
		{
			int count = value.Count;
			for (int num = count - 1; num >= 0; num--)
			{
				value.set_Item(num, (EventData)null);
			}
			value.Clear();
		}
	}
}
