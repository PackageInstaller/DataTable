using System;
using System.Collections.Generic;
using System.IO;
using Azur.Core.Collection;
using Azur.Perf;
using UnityEngine;

namespace Lens.Framework;

public class ClassManager : SingletonManager<ClassManager>
{
	private enum CreateReason
	{
		FirstPool,
		PoolMiss,
		Prewarm
	}

	public class Pool
	{
		private int minCountInternal;

		public Type type;

		public string typeName;

		public SharedList<IClass> freeList;

		public int usingCount;

		public uint currentIndex;

		public float time;

		public float clearFreeListTime;

		private bool m_IsError;

		public int minCount => (int)((float)minCountInternal * StorePercent);

		public bool isEmpty => freeList.Count == 0;

		public Pool()
		{
		}

		public Pool(SharedListPool<IClass> sharedListPool, Type type, int count, int minCount = -1, bool firstGet = false)
		{
			minCountInternal = minCount;
			this.type = type;
			typeName = type.FullName;
			freeList = sharedListPool.GetList();
			Store(count, (!firstGet) ? CreateReason.Prewarm : CreateReason.FirstPool);
			m_IsError = IsErrorType(type);
		}

		public void Store(int count)
		{
			Store(count, CreateReason.Prewarm);
		}

		private void Store(int count, CreateReason reason)
		{
			for (int i = 0; (float)i < (float)count * StorePercent; i++)
			{
				IClass obj = Activator.CreateInstance(type) as IClass;
				obj.objIndex = 0u;
				freeList.Add(obj);
			}
		}

		public IClass GetObject()
		{
			time = Time.time;
			usingCount++;
			IClass obj = ((freeList.Count > 0) ? freeList.Pop() : (Activator.CreateInstance(type) as IClass));
			obj.objIndex = ++currentIndex;
			obj.version++;
			return obj;
		}

		public bool CheckUsingGC()
		{
			if (freeList.Count > 0 && freeList.Count > minCount && Time.time - clearFreeListTime > ObjClearStartTime)
			{
				int value = ((minCount != -1) ? ((int)((float)(freeList.Count - minCount) * ClearPercent)) : ((int)((float)freeList.Count * ClearPercent)));
				value = Math.Clamp(value, 0, freeList.Count);
				int count = freeList.Count - value;
				freeList.RemoveRange(value, count);
				clearFreeListTime = Time.time;
			}
			if (usingCount == 0 && minCount <= 0 && Time.time - time > PoolDestroyTime)
			{
				return true;
			}
			return false;
		}

		public void FreeObject(IClass obj)
		{
			if (obj.objIndex != 0)
			{
				obj.OnReset();
				obj.objIndex = 0u;
				usingCount--;
				if (m_IsError)
				{
					obj = null;
				}
				else
				{
					freeList.Add(obj);
					obj.version++;
				}
				if (usingCount <= 0)
				{
					time = Time.time;
				}
				clearFreeListTime = Time.time;
			}
		}

		public void Clear()
		{
			freeList.Clear();
		}

		public void Reset()
		{
			clearFreeListTime = 0f;
			usingCount = 0;
			time = 0f;
			type = null;
			typeName = null;
			if (freeList != null)
			{
				freeList.Clear();
			}
		}
	}

	private const int DEFAULT_CAPACITY = 20000;

	public static float ObjClearStartTime = 3f;

	public static float ClearPercent = 0.5f;

	public static float PoolDestroyTime = 3f;

	private static float s_StorePercent = 1f;

	public const string tag = "ClassManager";

	private static Action<Type> storeHandler;

	private static Action<Type> getHandler;

	private static Action<Type> freeHandler;

	private static Action<Type> clearHandler;

	private static List<Type> s_ErrorTypes = new List<Type>();

	public Dictionary<Type, Pool> m_poolDict;

	private List<Pool> m_poolList;

	private SharedListPool<IClass> m_sharedListPool;

	private int m_realSize;

	private int m_checkIndex;

	private int maxCheckCount = 30;

	private uint m_currentIndex;

	private RefCritic m_refCritic;

	private List<Type> m_waitDelete = new List<Type>();

	private Action<string, string> m_logHandler;

	private ClassLruPool m_LruPool;

	public static float StorePercent
	{
		get
		{
			return s_StorePercent;
		}
		set
		{
			s_StorePercent = value;
			if (usingLru)
			{
				s_LruPool.storePercent = s_StorePercent;
			}
		}
	}

	public static RefCritic s_critic
	{
		get
		{
			return SingletonManager<ClassManager>.p_instance.m_refCritic;
		}
		set
		{
			SingletonManager<ClassManager>.p_instance.m_refCritic = value;
		}
	}

	public static ClassManager GetEditorInstance => SingletonManager<ClassManager>.p_instance;

	private static ClassLruPool s_LruPool
	{
		get
		{
			return SingletonManager<ClassManager>.p_instance?.m_LruPool;
		}
		set
		{
			if (SingletonManager<ClassManager>.p_instance != null)
			{
				SingletonManager<ClassManager>.p_instance.m_LruPool = value;
			}
		}
	}

	public static bool usingLru
	{
		get
		{
			return s_LruPool != null;
		}
		set
		{
			if (usingLru != value && SingletonManager<ClassManager>.p_instance != null)
			{
				SingletonManager<ClassManager>.p_instance.SetLruEnable(value);
			}
		}
	}

	public static void AddErrorType(params Type[] types)
	{
		s_ErrorTypes.AddRange(types);
	}

	private static bool IsErrorType(Type type)
	{
		for (int i = 0; i < s_ErrorTypes.Count; i++)
		{
			if (s_ErrorTypes.get_Item(i).IsAssignableFrom(type))
			{
				return true;
			}
		}
		return false;
	}

	public override void Initialize()
	{
		base.Initialize();
		SetLruEnable(lruEnable: true);
	}

	private void SetLruEnable(bool lruEnable)
	{
		if (lruEnable)
		{
			DisposeOriginManager();
			InitLru();
		}
		else
		{
			DisposeLru();
			InitOriginManager();
		}
	}

	private void InitLru()
	{
		float num;
		if (RuntimePerf.memoryLevel <= MemoryLevel.ExtremelyLow)
		{
			num = 0f;
		}
		else if (RuntimePerf.memoryLevel <= MemoryLevel.Low)
		{
			num = 0.3f;
		}
		else
		{
			num = ((RuntimePerf.memoryLevel > MemoryLevel.Medium) ? 1f : 0.6f);
		}
		int maxCache = Math.Max(12000, (int)(35000f * num));
		m_LruPool = new ClassLruPool(maxCache);
		m_LruPool.storePercent = num;
	}

	private void DisposeLru()
	{
		m_LruPool?.Dispose();
		m_LruPool = null;
	}

	private void InitOriginManager()
	{
		m_poolDict = new Dictionary<Type, Pool>();
		m_poolList = new List<Pool>();
		m_sharedListPool = new SharedListPool<IClass>(20000);
	}

	private void DisposeOriginManager()
	{
		m_poolDict = null;
		m_poolList = null;
		m_sharedListPool = null;
		m_realSize = 0;
	}

	public static void SetMaxCache(int maxCache)
	{
		if (usingLru)
		{
			s_LruPool.maxCache = maxCache;
		}
	}

	public void AutoRelease()
	{
		if (usingLru)
		{
			s_LruPool.AutoRelease();
			return;
		}
		int i = m_checkIndex;
		for (int num = i + maxCheckCount; i < num && i < m_realSize; i++)
		{
			Pool pool = m_poolList.get_Item(i);
			if (pool.CheckUsingGC())
			{
				m_poolDict.Remove(pool.type);
				m_poolList.set_Item(i, m_poolList.get_Item(m_realSize - 1));
				m_poolList.set_Item(m_realSize - 1, (Pool)null);
				m_realSize--;
				pool.Reset();
				if (i != m_realSize)
				{
					i--;
				}
			}
		}
		m_checkIndex = ((i < m_realSize) ? i : 0);
	}

	public override void Shutdown()
	{
		base.Shutdown();
		if (usingLru)
		{
			s_LruPool.Dispose();
			s_LruPool = null;
		}
		storeHandler = null;
		getHandler = null;
		clearHandler = null;
		freeHandler = null;
		SingletonManager<ClassManager>.p_instance = null;
	}

	public void SetLogHandler(Action<string, string> callback)
	{
		m_logHandler = callback;
	}

	private void AddPool(Pool pool)
	{
		SingletonManager<ClassManager>.p_instance.m_poolDict.set_Item(pool.type, pool);
		if (m_realSize < SingletonManager<ClassManager>.p_instance.m_poolList.Count)
		{
			SingletonManager<ClassManager>.p_instance.m_poolList.set_Item(m_realSize, pool);
		}
		else
		{
			SingletonManager<ClassManager>.p_instance.m_poolList.Add(pool);
		}
		m_realSize++;
	}

	public static void RegisterCreateFunc(Type type, Func<object> createFunc)
	{
		if (usingLru)
		{
			s_LruPool.RegisterCreateFunc(type, createFunc);
		}
	}

	public static void Store(Type type, int count, Func<object> createFunc = null)
	{
		if (usingLru)
		{
			s_LruPool.Store(type, count, createFunc);
			return;
		}
		_ = SingletonManager<ClassManager>.p_instance.m_poolDict;
		if (SingletonManager<ClassManager>.p_instance.m_poolDict.TryGetValue(type, out var value))
		{
			value.Store(count);
		}
		else
		{
			SingletonManager<ClassManager>.p_instance.AddPool(new Pool(SingletonManager<ClassManager>.p_instance.m_sharedListPool, type, count, count));
		}
		if (storeHandler != null)
		{
			storeHandler(type);
		}
	}

	public static void Store<T>(int count, Func<object> createFunc = null)
	{
		Store(typeof(T), count, createFunc);
	}

	private static Pool GetPool(Type type)
	{
		if (SingletonManager<ClassManager>.p_instance.m_poolDict.TryGetValue(type, out var value))
		{
			return value;
		}
		return null;
	}

	private static Pool GetPool(string name)
	{
		_ = SingletonManager<ClassManager>.p_instance.m_poolList;
		for (int i = 0; i < SingletonManager<ClassManager>.p_instance.m_realSize; i++)
		{
			Pool pool = SingletonManager<ClassManager>.p_instance.m_poolList.get_Item(i);
			if (pool.typeName == name)
			{
				return pool;
			}
		}
		return null;
	}

	public static T Get<T>() where T : class, IClass
	{
		return (T)Get(typeof(T));
	}

	public static IClass Get(Type type)
	{
		if (usingLru)
		{
			return s_LruPool.Get(type);
		}
		if (!SingletonManager<ClassManager>.p_instance.m_poolDict.TryGetValue(type, out var value))
		{
			value = new Pool(SingletonManager<ClassManager>.p_instance.m_sharedListPool, type, 1, -1, firstGet: true);
			SingletonManager<ClassManager>.p_instance.AddPool(value);
		}
		IClass result = value.GetObject();
		if (getHandler != null)
		{
			getHandler(type);
		}
		return result;
	}

	public static void Free(IClass obj)
	{
		if (obj == null || SingletonManager<ClassManager>.p_instance == null)
		{
			return;
		}
		if (usingLru)
		{
			s_LruPool.Free(obj);
			return;
		}
		Type type = obj.GetType();
		if (SingletonManager<ClassManager>.p_instance.m_poolDict.TryGetValue(type, out var value))
		{
			value.FreeObject(obj);
			SingletonManager<ClassManager>.p_instance.m_refCritic?.Critic(obj);
		}
		else
		{
			Log("LaoHan: freeObject dont has this type =>" + obj.GetType());
		}
		if (freeHandler != null)
		{
			freeHandler(type);
		}
	}

	public void Clear<T>()
	{
		if (!usingLru)
		{
			Type typeFromHandle = typeof(T);
			GetPool(typeFromHandle).Clear();
			if (clearHandler != null)
			{
				clearHandler(typeFromHandle);
			}
		}
	}

	public static void Clear()
	{
		if (usingLru)
		{
			s_LruPool.Clear();
			return;
		}
		for (int i = 0; i < SingletonManager<ClassManager>.p_instance.m_realSize; i++)
		{
			Pool pool = SingletonManager<ClassManager>.p_instance.m_poolList.get_Item(i);
			clearHandler?.Invoke(pool.type);
			pool.Clear();
		}
	}

	private static void Log(string str)
	{
		if (SingletonManager<ClassManager>.p_instance.m_logHandler != null)
		{
			SingletonManager<ClassManager>.p_instance.m_logHandler("ClassManager", str);
		}
	}

	public static void LogToPath(string path)
	{
		if (usingLru)
		{
			using (StreamWriter writer = new StreamWriter(path, append: false))
			{
				s_LruPool.LogToStream(writer);
			}
		}
	}

	public static void ManualGC()
	{
		if (usingLru)
		{
			return;
		}
		SingletonManager<ClassManager>.p_instance.m_waitDelete.Clear();
		for (int i = 0; i < SingletonManager<ClassManager>.p_instance.m_realSize; i++)
		{
			Pool pool = SingletonManager<ClassManager>.p_instance.m_poolList.get_Item(i);
			if (pool.usingCount <= 0)
			{
				if (pool.freeList.Count > pool.minCount && pool.minCount > 0)
				{
					pool.freeList.RemoveRange(pool.minCount - 1, pool.freeList.Count - pool.minCount);
				}
				else if (pool.minCount <= 0)
				{
					pool.freeList.Clear();
					SingletonManager<ClassManager>.p_instance.m_poolList.set_Item(i, SingletonManager<ClassManager>.p_instance.m_poolList.get_Item(SingletonManager<ClassManager>.p_instance.m_realSize - 1));
					SingletonManager<ClassManager>.p_instance.m_poolList.set_Item(SingletonManager<ClassManager>.p_instance.m_realSize - 1, (Pool)null);
					SingletonManager<ClassManager>.p_instance.m_realSize--;
					SingletonManager<ClassManager>.p_instance.m_poolDict.Remove(pool.type);
					i--;
					pool.Reset();
				}
			}
			else if (pool.freeList.Count > pool.minCount && pool.minCount > 0)
			{
				pool.freeList.RemoveRange(pool.minCount - 1, pool.freeList.Count - pool.minCount);
			}
			else
			{
				pool.freeList.Clear();
			}
		}
	}

	public static int GetClassManagerPoolCount()
	{
		if (usingLru)
		{
			return s_LruPool.totalTypesCount;
		}
		return SingletonManager<ClassManager>.p_instance.m_realSize;
	}

	public static ClassPoolsInfo GetPoolsInfo()
	{
		if (s_LruPool != null)
		{
			return s_LruPool.GetSumInfo();
		}
		ClassPoolsInfo result = new ClassPoolsInfo
		{
			poolsCount = SingletonManager<ClassManager>.p_instance.m_realSize
		};
		for (int i = 0; i < SingletonManager<ClassManager>.p_instance.m_realSize; i++)
		{
			Pool pool = SingletonManager<ClassManager>.p_instance.m_poolList.get_Item(i);
			result.usingCount += (uint)pool.usingCount;
			result.cacheCount += pool.freeList.Count;
		}
		return result;
	}
}
