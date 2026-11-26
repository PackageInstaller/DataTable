using System;
using System.Collections.Generic;
using Lens.Framework.Core;

namespace Lens.Gameplay.Modules.BigWorld;

public class StrippedManager : Singleton<StrippedManager>
{
	public class StrppedData
	{
		public Action completeHandler;

		public Action updateHandler;

		public float time;

		public float targetTime;

		public bool canExit;

		public int index;

		public bool isStart;

		public void OnReset()
		{
			completeHandler = null;
			updateHandler = null;
			time = 0f;
			targetTime = 0f;
			canExit = false;
			index = 0;
			isStart = false;
		}
	}

	private Action overHandler;

	private MyDictionary<int, int> m_entityId2IndexDic = new MyDictionary<int, int>(13);

	private MyDictionary<int, int> m_index2EntityIdDic = new MyDictionary<int, int>(13);

	private List<StrppedData> m_usingList = new List<StrppedData>(64);

	private List<StrppedData> m_freeList = new List<StrppedData>(64);

	private List<Action> updateHandler = new List<Action>(5);

	private int m_mark = 1000;

	private bool m_startMask;

	private float m_time;

	private bool m_isStart;

	private Dictionary<int, int> m_interpolateFrameEntity = new Dictionary<int, int>(4);

	public override void Initialize(Options options = null)
	{
		for (int i = 0; i < 64; i++)
		{
			m_freeList.Add(new StrppedData());
		}
	}

	public override void Reset()
	{
		overHandler = null;
		m_entityId2IndexDic.Clear();
		m_index2EntityIdDic.Clear();
		m_usingList.Clear();
		m_freeList.Clear();
		updateHandler.Clear();
		m_mark = 1000;
		m_startMask = false;
		m_time = 0f;
		m_isStart = false;
		base.Reset();
	}

	public override void Dispose()
	{
		base.Dispose();
	}

	public override void Update()
	{
		foreach (KeyValuePair<int, int> item in m_interpolateFrameEntity)
		{
			AliveEntity entity = EntityManager.GetEntity(item.Key).GetEntity<AliveEntity>();
			if (entity == null)
			{
				continue;
			}
			for (int i = 0; i < item.Value; i++)
			{
				if (entity.data.aliveState != EEntityAliveState.Alive)
				{
					break;
				}
				entity.OnUpdate();
				entity.OnLateUpdate();
			}
		}
		m_interpolateFrameEntity.Clear();
		if (m_isStart)
		{
			if (m_time > 25f)
			{
				ForceEnd();
			}
			m_time += TimeManager.globalDeltaTime;
		}
		for (int j = 0; j < m_usingList.Count; j++)
		{
			StrppedData strppedData = m_usingList.get_Item(j);
			if (!strppedData.isStart)
			{
				strppedData.time += TimeManager.globalDeltaTime;
				if (strppedData.time > new MyFloat(3) / new MyFloat(2))
				{
					strppedData.isStart = true;
					strppedData.canExit = true;
				}
				continue;
			}
			if (strppedData.time < strppedData.targetTime)
			{
				if (strppedData.updateHandler != null)
				{
					strppedData.updateHandler();
				}
			}
			else if (strppedData.canExit)
			{
				if (strppedData.completeHandler != null)
				{
					strppedData.completeHandler();
					strppedData.completeHandler = null;
					strppedData.updateHandler = null;
				}
				int key = m_index2EntityIdDic[strppedData.index];
				m_index2EntityIdDic.Remove(strppedData.index);
				m_entityId2IndexDic.Remove(key);
				strppedData.OnReset();
				m_freeList.Add(strppedData);
				m_usingList.Remove(strppedData);
				j--;
				if (m_usingList.Count <= 0)
				{
					overHandler?.Invoke();
					overHandler = null;
					m_startMask = false;
					m_isStart = false;
				}
			}
			else if (strppedData.time >= strppedData.targetTime)
			{
				strppedData.canExit = true;
			}
			strppedData.time += TimeManager.globalDeltaTime;
		}
		for (int k = 0; k < updateHandler.Count; k++)
		{
			if (updateHandler.get_Item(k) != null)
			{
				updateHandler.get_Item(k)();
			}
		}
	}

	public int GetUsingCount()
	{
		return m_usingList.Count;
	}

	public static void CanExit(int index)
	{
		for (int i = 0; i < Singleton<StrippedManager>.p_instance.m_usingList.Count; i++)
		{
			StrppedData strppedData = Singleton<StrippedManager>.p_instance.m_usingList.get_Item(i);
			if (strppedData.index != index)
			{
				continue;
			}
			if (strppedData.time < strppedData.targetTime || !strppedData.isStart)
			{
				strppedData.canExit = true;
				continue;
			}
			if (strppedData.completeHandler != null)
			{
				strppedData.completeHandler();
				strppedData.completeHandler = null;
				strppedData.updateHandler = null;
			}
			strppedData.OnReset();
			Singleton<StrippedManager>.p_instance.m_freeList.Add(strppedData);
			Singleton<StrippedManager>.p_instance.m_usingList.Remove(strppedData);
			i--;
			if (Singleton<StrippedManager>.p_instance.m_usingList.Count <= 0)
			{
				Singleton<StrippedManager>.p_instance.overHandler();
				Singleton<StrippedManager>.p_instance.overHandler = null;
				Singleton<StrippedManager>.p_instance.m_isStart = false;
				Singleton<StrippedManager>.p_instance.updateHandler.Clear();
				Singleton<StrippedManager>.p_instance.m_startMask = false;
			}
		}
	}

	public static void AddUpdate(Action onUpdateHandler)
	{
		Singleton<StrippedManager>.p_instance.updateHandler.Add(onUpdateHandler);
	}

	public static void RemoveUpdate(Action onUpdateHandler)
	{
		Singleton<StrippedManager>.p_instance.updateHandler.Remove(onUpdateHandler);
	}

	public static void Clear()
	{
		if (Singleton<StrippedManager>.p_instance != null)
		{
			for (int i = 0; i < Singleton<StrippedManager>.p_instance.m_usingList.Count; i++)
			{
				StrppedData strppedData = Singleton<StrippedManager>.p_instance.m_usingList.get_Item(i);
				strppedData.OnReset();
				Singleton<StrippedManager>.p_instance.m_freeList.Add(strppedData);
			}
			Singleton<StrippedManager>.p_instance.m_usingList.Clear();
			Singleton<StrippedManager>.p_instance.m_entityId2IndexDic.Clear();
			Singleton<StrippedManager>.p_instance.m_index2EntityIdDic.Clear();
			Singleton<StrippedManager>.p_instance.m_startMask = false;
			Singleton<StrippedManager>.p_instance.m_isStart = false;
		}
	}

	public static void ForceEnd()
	{
		int num;
		for (num = 0; num < Singleton<StrippedManager>.p_instance.m_usingList.Count; num++)
		{
			StrppedData strppedData = Singleton<StrippedManager>.p_instance.m_usingList.get_Item(num);
			if (strppedData.isStart && strppedData.completeHandler != null)
			{
				strppedData.completeHandler();
				strppedData.completeHandler = null;
				strppedData.updateHandler = null;
			}
			int key = Singleton<StrippedManager>.p_instance.m_index2EntityIdDic[strppedData.index];
			Singleton<StrippedManager>.p_instance.m_index2EntityIdDic.Remove(strppedData.index);
			Singleton<StrippedManager>.p_instance.m_entityId2IndexDic.Remove(key);
			strppedData.OnReset();
			Singleton<StrippedManager>.p_instance.m_freeList.Add(strppedData);
			Singleton<StrippedManager>.p_instance.m_usingList.Remove(strppedData);
			num--;
		}
		if (Singleton<StrippedManager>.p_instance.m_usingList.Count <= 0 && Singleton<StrippedManager>.p_instance.overHandler != null)
		{
			Singleton<StrippedManager>.p_instance.overHandler();
		}
		Singleton<StrippedManager>.p_instance.m_startMask = false;
		Singleton<StrippedManager>.p_instance.m_isStart = false;
	}

	public static int ToStripped()
	{
		bool flag = Singleton<StrippedManager>.p_instance.m_freeList.Count == 0;
		StrppedData strppedData = (flag ? new StrppedData() : Singleton<StrippedManager>.p_instance.m_freeList.get_Item(0));
		Singleton<StrippedManager>.p_instance.m_usingList.Add(strppedData);
		if (!flag)
		{
			Singleton<StrippedManager>.p_instance.m_freeList.RemoveAt(0);
		}
		Singleton<StrippedManager>.p_instance.m_mark++;
		strppedData.index = Singleton<StrippedManager>.p_instance.m_mark;
		return Singleton<StrippedManager>.p_instance.m_mark;
	}

	public static void UnStripped(int index)
	{
		for (int i = 0; i < Singleton<StrippedManager>.p_instance.m_usingList.Count; i++)
		{
			if (Singleton<StrippedManager>.p_instance.m_usingList.get_Item(i).index == index)
			{
				StrppedData strppedData = Singleton<StrippedManager>.p_instance.m_usingList.get_Item(i);
				if (strppedData.completeHandler != null)
				{
					strppedData.completeHandler();
					strppedData.completeHandler = null;
					strppedData.updateHandler = null;
				}
				int key = Singleton<StrippedManager>.p_instance.m_index2EntityIdDic[strppedData.index];
				Singleton<StrippedManager>.p_instance.m_index2EntityIdDic.Remove(strppedData.index);
				Singleton<StrippedManager>.p_instance.m_entityId2IndexDic.Remove(key);
				strppedData.OnReset();
				break;
			}
		}
	}

	public static void UnStrippedWithEntity(int entityId)
	{
		if (Singleton<StrippedManager>.p_instance.m_entityId2IndexDic.ContainsKey(entityId))
		{
			UnStripped(Singleton<StrippedManager>.p_instance.m_entityId2IndexDic[entityId]);
		}
	}

	public static void Start(int index, MyFloat time, Action onStart, Action onUpdate, Action onComplete, Action onOver)
	{
		if (!Singleton<StrippedManager>.p_instance.m_startMask)
		{
			Singleton<StrippedManager>.p_instance.m_time = 0f;
			Singleton<StrippedManager>.p_instance.overHandler = onOver;
			Singleton<StrippedManager>.p_instance.m_startMask = true;
			Singleton<StrippedManager>.p_instance.m_isStart = true;
		}
		for (int i = 0; i < Singleton<StrippedManager>.p_instance.m_usingList.Count; i++)
		{
			if (Singleton<StrippedManager>.p_instance.m_usingList.get_Item(i).index == index)
			{
				StrppedData strppedData = Singleton<StrippedManager>.p_instance.m_usingList.get_Item(i);
				if (time > strppedData.targetTime)
				{
					strppedData.targetTime = time;
					strppedData.updateHandler = onUpdate;
					strppedData.completeHandler = onComplete;
					strppedData.time = 0f;
					strppedData.isStart = true;
					onStart?.Invoke();
				}
				return;
			}
		}
		_ = Macro.log;
	}

	public static int Start(MyFloat time, Action onStart, Action onUpdate, Action onComplete, Action onOver)
	{
		int num = ToStripped();
		Start(num, time, onStart, onUpdate, onComplete, onOver);
		return num;
	}

	public static int StartWithEntityId(int entityId, MyFloat time, Action onStart, Action onUpdate, Action onComplete, Action onOver)
	{
		int num;
		if (Singleton<StrippedManager>.p_instance.m_entityId2IndexDic.ContainsKey(entityId))
		{
			num = Singleton<StrippedManager>.p_instance.m_entityId2IndexDic[entityId];
		}
		else
		{
			num = ToStripped();
			Singleton<StrippedManager>.p_instance.m_entityId2IndexDic.Add(entityId, num);
			Singleton<StrippedManager>.p_instance.m_index2EntityIdDic.Add(num, entityId);
		}
		Start(num, time, onStart, onUpdate, onComplete, onOver);
		return num;
	}

	public static void AddInterpolateFrameEntity(int id, int count)
	{
		if (Singleton<StrippedManager>.p_instance != null)
		{
			if (Singleton<StrippedManager>.p_instance.m_interpolateFrameEntity.ContainsKey(id))
			{
				Singleton<StrippedManager>.p_instance.m_interpolateFrameEntity.set_Item(id, count);
			}
			else
			{
				Singleton<StrippedManager>.p_instance.m_interpolateFrameEntity.Add(id, count);
			}
		}
	}
}
