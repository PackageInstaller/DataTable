using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.ErrorCode;
using Azur.Gameplay.Log;
using Cysharp.Threading.Tasks;

namespace Azur.Gameplay.Core.Event;

public class EventAdapter<T> : IEventDispatcher<T> where T : Enum
{
	public class CallBack : ICacheAble
	{
		public int pri;

		public IEventDispatcher<T>.Listener cb;

		public bool cacheFlag { get; set; }

		public CallBack Init(int p, IEventDispatcher<T>.Listener c)
		{
			pri = p;
			cb = c;
			return this;
		}

		public void Reset2Cache()
		{
			pri = 0;
			cb = null;
		}
	}

	private Dictionary<T, List<CallBack>> _eventDict;

	private Dictionary<T, List<IEventDispatcher<T>.Listener>> _tempDispatchDic;

	private static EventAdapter<T> _instance;

	private CommonPool<CallBack> m_pool;

	public static EventAdapter<T> instance => _instance;

	public static EventAdapter<T> GetInstance()
	{
		return CreateInstance();
	}

	public static EventAdapter<T> CreateInstance()
	{
		if (_instance != null)
		{
			return _instance;
		}
		_instance = CreateNew();
		return _instance;
	}

	public static EventAdapter<T> CreateNew()
	{
		EventAdapter<T> eventAdapter = Activator.CreateInstance<EventAdapter<T>>();
		eventAdapter.OnCreate();
		return eventAdapter;
	}

	private void OnCreate()
	{
		_eventDict = new Dictionary<T, List<CallBack>>();
		m_pool = CommonPool<CallBack>.CreateInstance(new PoolSetting
		{
			maxCacheCount = 30
		});
		_tempDispatchDic = new Dictionary<T, List<IEventDispatcher<T>.Listener>>();
	}

	public void Dispose()
	{
		Clear();
		_tempDispatchDic = null;
		_eventDict = null;
		m_pool = null;
		_instance = null;
	}

	public void Clear()
	{
		_eventDict?.Clear();
		if (_tempDispatchDic == null)
		{
			return;
		}
		foreach (KeyValuePair<T, List<IEventDispatcher<T>.Listener>> item in _tempDispatchDic)
		{
			item.Value.Clear();
		}
	}

	public void Listen(T eventID, IEventDispatcher<T>.Listener listener, int pri = 0)
	{
		if (!_eventDict.TryGetValue(eventID, out var value))
		{
			value = new List<CallBack>();
			_eventDict.Add(eventID, value);
		}
		for (int num = value.Count - 1; num >= 0; num--)
		{
			if (value.get_Item(num).cb == listener)
			{
				MJLog.LogError("same listener. Event: {0}. Func: {1}", eventID, listener?.Method.Name);
				return;
			}
		}
		CallBack item = m_pool.Get().Init(pri, listener);
		for (int i = 0; i < value.Count; i++)
		{
			if (pri < value.get_Item(i).pri)
			{
				value.Insert(i, item);
				return;
			}
		}
		value.Add(item);
	}

	public void Cancel(T eventID, IEventDispatcher<T>.Listener listener)
	{
		if (!_eventDict.TryGetValue(eventID, out var value))
		{
			return;
		}
		for (int num = value.Count - 1; num >= 0; num--)
		{
			if (value.get_Item(num).cb == listener)
			{
				value.get_Item(num).Reset2Cache();
				m_pool.Recycle(value.get_Item(num));
				value.RemoveAt(num);
				break;
			}
		}
	}

	public void Dispatch(T eventID, VarList varList = null)
	{
		if (!_eventDict.TryGetValue(eventID, out var value))
		{
			return;
		}
		if (!_tempDispatchDic.ContainsKey(eventID))
		{
			_tempDispatchDic.set_Item(eventID, new List<IEventDispatcher<T>.Listener>(value.Count));
		}
		_tempDispatchDic.get_Item(eventID).Clear();
		for (int i = 0; i < value.Count; i++)
		{
			_tempDispatchDic.get_Item(eventID).Add(value.get_Item(i).cb);
		}
		for (int j = 0; j < _tempDispatchDic.get_Item(eventID).Count; j++)
		{
			try
			{
				_tempDispatchDic.get_Item(eventID).get_Item(j)?.Invoke(eventID, varList);
			}
			catch (Exception ex)
			{
				ClientErrorCodeManager.Throw(EClientErrorCode.EventSystemException, typeof(T).Name + "." + eventID.ToString());
				MJLog.LogError("[EventAdapter] 逻辑运行失败, {0}事件触发导致错误. \n 错误原因 ;{1} \n 详细错误日志: \n {2} \n \n \n", eventID.ToString(), ex.Message, ex.StackTrace, ELogModule.Event);
			}
		}
		_tempDispatchDic.get_Item(eventID).Clear();
	}

	public void RegisterEvent(T eventEnum, IEventDispatcher<T>.Listener listener)
	{
		Listen(eventEnum, listener);
	}

	public void UnregisterEvent(T eventEnum, IEventDispatcher<T>.Listener listener)
	{
		Cancel(eventEnum, listener);
	}

	public void ClearEvents()
	{
		Clear();
	}

	public void DispatchEvent(T eventEnum, VarList varList = null)
	{
		Dispatch(eventEnum, varList);
	}

	public static void DispatchStatic(T eventEnum, VarList varList = null)
	{
		if (_instance != null)
		{
			_instance.Dispatch(eventEnum, varList);
		}
	}

	public async UniTaskVoid DispatchEventAsync(T eventEnum)
	{
		await UniTask.NextFrame();
		Dispatch(eventEnum);
	}
}
