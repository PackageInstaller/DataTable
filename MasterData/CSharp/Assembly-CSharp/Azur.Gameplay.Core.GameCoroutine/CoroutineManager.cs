using System.Collections;
using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Lens.Framework.Extension;
using UnityEngine;

namespace Azur.Gameplay.Core.GameCoroutine;

public class CoroutineManager
{
	private static long m_SId = 2000L;

	private static CoroutineManager m_Instance;

	private static QueueMatrix<CoroutineWrapper> m_WrapperPool = new QueueMatrix<CoroutineWrapper>(64);

	private static Dictionary<long, CoroutineWrapper> m_ActiveCoroutines = new Dictionary<long, CoroutineWrapper>(64);

	private static Dictionary<int, long> m_EnumeratorKeys = new Dictionary<int, long>(64);

	private static CoroutineMono m_CoroutineRunner;

	public static CoroutineManager CreateInstance()
	{
		if (m_Instance != null)
		{
			return m_Instance;
		}
		m_Instance = new CoroutineManager();
		return m_Instance;
	}

	public void Initialize(GameObject gameObject)
	{
		m_CoroutineRunner = gameObject.GetOrAddComponent<CoroutineMono>();
	}

	public static long Start(IEnumerator coroutine)
	{
		if (m_CoroutineRunner == null)
		{
			return -1L;
		}
		CoroutineWrapper wrapper = GetWrapper();
		if (m_SId == 0L)
		{
			m_SId++;
		}
		m_SId++;
		long sId = m_SId;
		wrapper.Init(coroutine, sId);
		m_ActiveCoroutines.Add(sId, wrapper);
		m_EnumeratorKeys.Add(coroutine.GetHashCode(), sId);
		wrapper.coroutine = m_CoroutineRunner.StartCoroutine(wrapper);
		return sId;
	}

	public static void Stop(long sid)
	{
		if (m_ActiveCoroutines.TryGetValue(sid, out var value))
		{
			m_CoroutineRunner.StopCoroutine(value.coroutine);
			m_ActiveCoroutines.Remove(sid);
			if (m_EnumeratorKeys.ContainsKey(value.originalHash))
			{
				m_EnumeratorKeys.Remove(value.originalHash);
			}
			FreeWrapperToPool(value);
		}
	}

	public static void Stop(IEnumerator original)
	{
		int hashCode = original.GetHashCode();
		if (m_EnumeratorKeys.TryGetValue(hashCode, out var value))
		{
			CoroutineWrapper coroutineWrapper = m_ActiveCoroutines.get_Item(value);
			m_CoroutineRunner.StopCoroutine(coroutineWrapper.coroutine);
			m_ActiveCoroutines.Remove(value);
			m_EnumeratorKeys.Remove(hashCode);
			FreeWrapperToPool(coroutineWrapper);
		}
	}

	public static bool IsRunning(long sid)
	{
		return m_ActiveCoroutines.ContainsKey(sid);
	}

	public static void StopAll()
	{
		foreach (CoroutineWrapper value in m_ActiveCoroutines.Values)
		{
			m_CoroutineRunner.StopCoroutine(value.coroutine);
		}
		m_ActiveCoroutines.Clear();
		m_EnumeratorKeys.Clear();
	}

	public static void Reset()
	{
		StopAll();
	}

	internal static void OnCoroutineComplete(CoroutineWrapper wrapper)
	{
		if (wrapper != null && m_ActiveCoroutines.ContainsKey(wrapper.sId))
		{
			m_ActiveCoroutines.Remove(wrapper.sId);
			if (m_EnumeratorKeys.ContainsKey(wrapper.originalHash))
			{
				m_EnumeratorKeys.Remove(wrapper.originalHash);
			}
		}
		FreeWrapperToPool(wrapper);
	}

	private static CoroutineWrapper GetWrapper()
	{
		if (m_WrapperPool.Count > 0)
		{
			return m_WrapperPool.Dequeue();
		}
		return new CoroutineWrapper();
	}

	private static void FreeWrapperToPool(CoroutineWrapper wrapper)
	{
		wrapper.Reset();
		m_WrapperPool.Enqueue(wrapper);
	}
}
