using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace Azur.Gameplay.Core.Pool;

public class CacheTestCase : MonoBehaviour
{
	private class TestClass
	{
		private static int g_nextID;

		public readonly int id;

		public TestClass()
		{
			id = g_nextID++;
		}
	}

	private string _testCase;

	private int _nextObjID;

	private List<ICacheDictionary<string, TestClass>> _caches;

	private float _preUpdTime;

	private float _curTime;

	private void Awake()
	{
		_curTime = Time.time;
	}

	[ContextMenu("GCEnable: true")]
	public void GCEnable()
	{
		CacheCollectionMgr.me.debugDisableUpdate = false;
	}

	[ContextMenu("GCEnable: false")]
	public void GCDisable()
	{
		CacheCollectionMgr.me.debugDisableUpdate = true;
	}

	[ContextMenu("TraceWeakForever: true")]
	public void TraceWeakForever()
	{
		CacheCollectionMgr.me.debugTraceWeakRefForever = true;
	}

	[ContextMenu("TraceWeakForever: false")]
	public void DisableTraceWeakForever()
	{
		CacheCollectionMgr.me.debugTraceWeakRefForever = false;
	}

	[ContextMenu("CacheGCSimulate: Deepest")]
	public void SimulateGCDeepest()
	{
		CacheCollectionMgr.me.simulateGCDeep = CacheGCDeep.Deepest;
	}

	[ContextMenu("CacheGCSimulate: Deep")]
	public void SimulateGCDeep()
	{
		CacheCollectionMgr.me.simulateGCDeep = CacheGCDeep.Deep;
	}

	[ContextMenu("CacheGCSimulate: Normal")]
	public void SimulateGCNormal()
	{
		CacheCollectionMgr.me.simulateGCDeep = CacheGCDeep.Normal;
	}

	[ContextMenu("CacheGCSimulate: Stop")]
	public void ClearSimulateGC()
	{
		CacheCollectionMgr.me.simulateGCDeep = null;
	}

	[ContextMenu("CacheTest: Stop")]
	public void StopCurrentCase()
	{
		_testCase = null;
	}

	[ContextMenu("CacheTest: Clear")]
	public void ClearCurrentCase()
	{
		StopCurrentCase();
		_caches = null;
	}

	[ContextMenu("CacheTest: Start Normal")]
	public void TestNormal()
	{
		ClearCurrentCase();
		_testCase = "Normal";
		_caches = new List<ICacheDictionary<string, TestClass>>();
		int num = Random.Range(1, 100);
		while (num-- > 0)
		{
			ICacheDictionary<string, TestClass> cacheDictionary2;
			if (Random.Range(0, 2) <= 1)
			{
				ICacheDictionary<string, TestClass> cacheDictionary = new CacheDictionaryRH<string, TestClass>("CacheTestNormal" + num, Random.Range(1, 100), Random.Range(0.3f, 400f));
				cacheDictionary2 = cacheDictionary;
			}
			else
			{
				ICacheDictionary<string, TestClass> cacheDictionary = new CacheDictionary<string, TestClass>("CacheTestNormal" + num, Random.Range(1, 100), Random.Range(0.3f, 400f));
				cacheDictionary2 = cacheDictionary;
			}
			ICacheDictionary<string, TestClass> item = cacheDictionary2;
			_caches.Add(item);
		}
	}

	private void _UpdateNormalTestCase()
	{
		if (_curTime - _preUpdTime < 0.2f)
		{
			return;
		}
		_preUpdTime = _curTime;
		int num = Random.Range(0, _caches.Count + 1);
		int num2 = Random.Range(0, _caches.Count);
		while (num-- > 0)
		{
			num2 = ((num2 < _caches.Count) ? num2 : 0);
			ICacheDictionary<string, TestClass> cacheDictionary = _caches.get_Item(num2);
			int num3 = Random.Range(0, 30);
			while (num3-- > 0)
			{
				cacheDictionary.Add(cacheDictionary.name + "_" + _nextObjID++, new TestClass());
			}
		}
	}

	[ContextMenu("CacheTest: Start ThreadSafe")]
	public void TestThreadSafe()
	{
		ClearCurrentCase();
		_testCase = "ThreadSafe";
		_caches = new List<ICacheDictionary<string, TestClass>>();
		int num = Random.Range(1, 100);
		while (num-- > 0)
		{
			ICacheDictionary<string, TestClass> cacheDictionary2;
			if (Random.Range(0, 2) <= 1)
			{
				ICacheDictionary<string, TestClass> cacheDictionary = new SafeCacheDictionaryRH<string, TestClass>("CacheTestNormal" + num, Random.Range(1, 100), Random.Range(0.3f, 400f));
				cacheDictionary2 = cacheDictionary;
			}
			else
			{
				ICacheDictionary<string, TestClass> cacheDictionary = new SafeCacheDictionary<string, TestClass>("CacheTestNormal" + num, Random.Range(1, 100), Random.Range(0.3f, 400f));
				cacheDictionary2 = cacheDictionary;
			}
			ICacheDictionary<string, TestClass> item = cacheDictionary2;
			_caches.Add(item);
		}
		System.Threading.Tasks.Task.Run(() =>
		{
			while (_testCase == "ThreadSafe")
			{
				_UpdateThreadTestCase();
				Thread.Sleep(10);
			}
		});
	}

	private void _UpdateThreadTestCase()
	{
		if (!(_curTime - _preUpdTime < 0.2f))
		{
			_preUpdTime = _curTime;
			int count = _caches.Count;
			int num = 0;
			while (count-- > 0)
			{
				num = ((num < _caches.Count) ? num : 0);
				ICacheDictionary<string, TestClass> cacheDictionary = _caches.get_Item(num);
				cacheDictionary.Add(cacheDictionary.name + "_" + _nextObjID++, new TestClass());
				cacheDictionary.Add(cacheDictionary.name + "_" + _nextObjID++, new TestClass());
				cacheDictionary.Add(cacheDictionary.name + "_" + _nextObjID++, new TestClass());
			}
		}
	}

	public void Update()
	{
		_curTime = Time.time;
		if (_testCase == "Normal")
		{
			_UpdateNormalTestCase();
		}
	}
}
