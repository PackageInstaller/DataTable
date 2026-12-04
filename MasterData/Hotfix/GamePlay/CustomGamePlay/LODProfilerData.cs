#define LOG_PUBLISH
using CSnap.Core;
using CSnap.Math;
using UnityEngine;

namespace CustomGamePlay;

public class LODProfilerData
{
	public int addCount;

	public int addCountByBoss;

	public int addCountByElite;

	public int addCountDistance;

	public int addCountAINotIdle;

	public int addCountByIgnoreCulling;

	public int removeByDead;

	public int removeByDis;

	public int removeByLOD;

	private int preTotal;

	private int preActive;

	public void Reset()
	{
		addCount = 0;
		addCountByBoss = 0;
		addCountByElite = 0;
		addCountDistance = 0;
		addCountAINotIdle = 0;
		addCountByIgnoreCulling = 0;
		removeByDead = 0;
		removeByDis = 0;
		removeByLOD = 0;
	}

	public void LogData(int total, int active, float dis)
	{
		if (math.abs(preTotal - total) >= 5 || math.abs(preActive - active) >= 5)
		{
			_ = 0;
			if (active > 60 && Mathf.Abs(active - preActive) > 10)
			{
				Log.Error($"[ServerMonsterLODSystem]:同时活跃的怪物数量{active} 超过60，请谨慎配置");
			}
			preTotal = total;
			preActive = active;
		}
	}
}
