using System;
using System.Collections.Generic;
using UnityEngine;

namespace Azur.Gameplay.AssetLoadTest;

public class LoadTestRuntimeControl
{
	private Queue<AssetsWrapper> m_Queue = new Queue<AssetsWrapper>();

	private List<AssetsWrapper> m_Loading = new List<AssetsWrapper>();

	private List<AssetsWrapper> m_LoadDone = new List<AssetsWrapper>();

	private Queue<AssetsWrapper> m_LoadDoneSum = new Queue<AssetsWrapper>();

	private float m_WatchDogStartTime;

	public bool Running { get; private set; }

	public bool UnLoadAfterBatchDone { get; set; }

	public LoadTestConst.TestLoadStrategy LoadStrategy { get; private set; }

	public int ParallelCount { get; private set; } = 1;

	public float EscapeWarnningTime { get; private set; } = 50f;

	public float EscapeTime { get; private set; } = 100f;

	public void Start()
	{
		if (Running)
		{
			Stop();
		}
		Running = true;
	}

	public void Stop()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		if (!Running)
		{
			return;
		}
		Running = false;
		foreach (AssetsWrapper item in m_Loading)
		{
			item.UnLoad();
		}
		Enumerator<AssetsWrapper> enumerator2 = m_LoadDoneSum.GetEnumerator();
		try
		{
			while (enumerator2.MoveNext())
			{
				enumerator2.Current.UnLoad();
			}
		}
		finally
		{
			((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
		}
		m_Loading.Clear();
		m_Queue.Clear();
		m_LoadDone.Clear();
		m_LoadDoneSum.Clear();
		m_WatchDogStartTime = float.MaxValue;
	}

	public void Insert(AssetsWrapper asset)
	{
		m_Queue.Enqueue(asset);
	}

	public float GetProgress()
	{
		int num = m_Queue.Count + m_Loading.Count;
		int count = m_LoadDoneSum.Count;
		return (float)count / ((float)num + (float)count);
	}

	public string GetProgressText()
	{
		int num = m_Queue.Count + m_Loading.Count;
		int count = m_LoadDoneSum.Count;
		return count + "/" + (num + count);
	}

	public void Update()
	{
		if (!Running)
		{
			return;
		}
		if (m_Loading.Count > 0)
		{
			for (int num = m_Loading.Count - 1; num >= 0; num--)
			{
				AssetsWrapper assetsWrapper = m_Loading.get_Item(num);
				if (!assetsWrapper.m_IsLoading)
				{
					OnAssetsLoaded(assetsWrapper);
				}
			}
			DogWarning();
		}
		else if (m_Queue.Count > 0)
		{
			if (UnLoadAfterBatchDone && m_LoadDone.Count > 0)
			{
				for (int num2 = m_LoadDone.Count - 1; num2 >= 0; num2--)
				{
					AssetsWrapper assetsWrapper2 = m_LoadDone.get_Item(num2);
					if (assetsWrapper2.Statge == LoadTestConst.AssetsStage.NotLoad)
					{
						m_LoadDone.Remove(assetsWrapper2);
					}
					else
					{
						assetsWrapper2.UnLoad();
					}
				}
				return;
			}
			m_WatchDogStartTime = Time.realtimeSinceStartup;
			m_LoadDone.Clear();
			for (int i = 0; i < ParallelCount; i++)
			{
				AssetsWrapper assetsWrapper3 = m_Queue.Dequeue();
				if (assetsWrapper3 != null)
				{
					m_Loading.Add(assetsWrapper3);
					assetsWrapper3.Load(LoadStrategy);
				}
			}
		}
		else
		{
			Stop();
		}
	}

	private void OnAssetsLoaded(AssetsWrapper asset)
	{
		m_LoadDone.Add(asset);
		m_LoadDoneSum.Enqueue(asset);
		m_Loading.Remove(asset);
		LoadTestCore.LoadDoneCallBack?.Invoke(asset);
	}

	private void DogWarning()
	{
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if (!(m_WatchDogStartTime - realtimeSinceStartup > EscapeTime))
		{
			return;
		}
		string text = string.Empty;
		int num = 0;
		foreach (AssetsWrapper item in m_LoadDone)
		{
			num++;
			text = ((!item.m_HasLoaded) ? (text + $"资源加载失败{num} {item.AssetPath}/n") : (text + $"资源成功加载{num} {item.AssetPath}/n"));
		}
		foreach (AssetsWrapper item2 in m_Loading)
		{
			num++;
			text += $"资源正在加载{num} {item2.AssetPath} /n";
		}
	}

	public void SetParallelCount(int count)
	{
		ParallelCount = count;
	}
}
