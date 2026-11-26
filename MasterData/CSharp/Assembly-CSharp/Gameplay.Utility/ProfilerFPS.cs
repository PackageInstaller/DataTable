using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Flows;
using CircularBuffer;
using Lens.Gameplay.UI.BlackMask;
using UnityEngine;

namespace Gameplay.Utility;

public class ProfilerFPS
{
	public struct FPSData
	{
		public int frameCount;

		public float time;

		public float fps;

		public float milliSecond;

		public bool isGC;
	}

	private const int fpsDataCapacity = 600;

	private CircularBuffer<FPSData> fpsData = new CircularBuffer<FPSData>(600);

	private float stampInterval = 0.1f;

	private float statisticsInterval = 5f;

	private float lastStatisticsTime;

	private int lastCollectCount;

	private int count;

	private float deltaTime;

	private int countAll;

	public float deltaTimeAll;

	public float fpsAvg;

	public float fpsAvgLow;

	private bool isGC;

	public FPSData lastFPSData
	{
		get
		{
			if (!fpsData.IsEmpty)
			{
				return fpsData.Back();
			}
			return default;
		}
	}

	public void Update()
	{
		count++;
		countAll++;
		float unscaledDeltaTime = Time.unscaledDeltaTime;
		deltaTime += unscaledDeltaTime;
		deltaTimeAll += unscaledDeltaTime;
		if (GC.CollectionCount(0) > lastCollectCount)
		{
			isGC = true;
			lastCollectCount = GC.CollectionCount(0);
		}
		_ = GameFlow.inLoading;
		_ = BlackMaskManager.Instance.IsAnyShowing;
		if (deltaTime >= stampInterval)
		{
			Stamp(isGC);
			isGC = false;
		}
		if (deltaTimeAll >= lastStatisticsTime + statisticsInterval)
		{
			Statistics(isIgnorGC: false);
			lastStatisticsTime = deltaTimeAll;
		}
	}

	private void Stamp(bool isGCFrame)
	{
		float fps = (float)count / deltaTime;
		float milliSecond = deltaTime * 1000f / (float)count;
		FPSData item = new FPSData
		{
			frameCount = countAll,
			time = deltaTimeAll,
			fps = fps,
			milliSecond = milliSecond,
			isGC = isGCFrame
		};
		fpsData.PushBack(item);
		count = 0;
		deltaTime = 0f;
	}

	public void Statistics(bool isIgnorGC)
	{
		float num = 0f;
		float num2 = 0f;
		List<FPSData> list = AzurCollectionPool<List<FPSData>, FPSData>.Get();
		int size = fpsData.Size;
		list.Clear();
		for (int i = 0; i < size; i++)
		{
			list.Add(fpsData[i]);
		}
		if (isIgnorGC)
		{
			list.RemoveAll(StaticIsGC);
		}
		list.Sort(CompareFPSData);
		int num3 = Mathf.Max(1, (int)((float)list.Count * 0.01f));
		for (int j = 0; j < list.Count; j++)
		{
			FPSData fPSData = list.get_Item(j);
			num += fPSData.fps;
			if (j < num3)
			{
				num2 += fPSData.fps;
			}
		}
		fpsAvg = ((fpsData.Size > 0) ? (num / (float)fpsData.Size) : 0f);
		fpsAvgLow = num2 / (float)num3;
		AzurCollectionPool<List<FPSData>, FPSData>.Release(list);
	}

	private static bool StaticIsGC(FPSData data)
	{
		return data.isGC;
	}

	private static int CompareFPSData(FPSData l, FPSData r)
	{
		return l.fps.CompareTo(r.fps);
	}
}
