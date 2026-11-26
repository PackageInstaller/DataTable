using System;
using UnityEngine;

namespace Gameplay.Utility;

public class ProfilerGC
{
	private float deltaTime;

	private float lastSamplingTime;

	private float GPM;

	private float GPMAverage;

	private int lastCollectCount;

	private int samplingGcCount;

	public ProfilerGC()
	{
		GC.Collect();
	}

	public void Update()
	{
		if (GC.CollectionCount(0) <= lastCollectCount)
		{
			return;
		}
		lastCollectCount = GC.CollectionCount(0);
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if (lastSamplingTime == 0f)
		{
			lastSamplingTime = realtimeSinceStartup;
			return;
		}
		samplingGcCount++;
		float num = realtimeSinceStartup - lastSamplingTime;
		if (num >= 10f)
		{
			float num2 = (float)samplingGcCount / num * 60f;
			samplingGcCount = 0;
			lastSamplingTime = realtimeSinceStartup;
			GPMAverage = (GPMAverage * deltaTime + num2 * num) / (deltaTime + num);
			deltaTime += num;
		}
	}

	public void Statistics()
	{
	}
}
