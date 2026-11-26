using System.Collections;
using Azur.Gameplay.Core;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay.StatisticPoint;

public class StatisticPointBattlePerformanceMgr : MonoBehaviour
{
	private class MonitorState
	{
		public int stageType;

		public int stageId;

		public int mapId;

		public string coordinate = "0";

		public float duration;

		public float maxContinuousDuration;

		public int frameCount;

		public float totalFps;

		public float minFps;

		public int jank;

		public int bigJank;

		public bool isMonitoring;

		public Coroutine coroutine;

		public void Reset()
		{
			stageType = 0;
			stageId = 0;
			mapId = 0;
			coordinate = "0";
			duration = 0f;
			maxContinuousDuration = 0f;
			frameCount = 0;
			totalFps = 0f;
			minFps = float.MaxValue;
			jank = 0;
			bigJank = 0;
		}
	}

	private static StatisticPointBattlePerformanceMgr instance;

	private readonly float JANK_MIN_TIME = 0.084f;

	private readonly float BIG_JANK_MIN_TIME = 0.125f;

	private readonly MonitorState _battleState = new MonitorState();

	private readonly MonitorState _challengeState = new MonitorState();

	public static StatisticPointBattlePerformanceMgr Instance
	{
		get
		{
			if (instance == null)
			{
				instance = new GameObject("StatisticPointBattlePerformanceMgr").AddComponent<StatisticPointBattlePerformanceMgr>();
			}
			return instance;
		}
	}

	private StatisticPointBattlePerformanceMgr()
	{
	}

	public void StartTimer(EPerformanceChannel channel, int stageId = 0, int mapId = 0, string coordinate = "0", int stageType = 0)
	{
		MonitorState state = GetState(channel);
		state.Reset();
		state.stageType = stageType;
		state.stageId = stageId;
		state.mapId = mapId;
		if (string.IsNullOrEmpty(coordinate) || coordinate == "")
		{
			coordinate = "0";
		}
		state.coordinate = coordinate;
		state.isMonitoring = true;
		if (state.coroutine != null)
		{
			StopCoroutine(state.coroutine);
			state.coroutine = null;
		}
		state.coroutine = StartCoroutine(MonitorPerformance(state));
	}

	public void SetMaxContinuousDuration(EPerformanceChannel channel, int duration)
	{
		GetState(channel).maxContinuousDuration = duration;
	}

	public void EndTimer(EPerformanceChannel channel)
	{
		GetState(channel).isMonitoring = false;
	}

	public void OnDestroy()
	{
	}

	private MonitorState GetState(EPerformanceChannel channel)
	{
		if (channel != EPerformanceChannel.Challenge)
		{
			return _battleState;
		}
		return _challengeState;
	}

	private IEnumerator MonitorPerformance(MonitorState state)
	{
		state.bigJank = 0;
		state.jank = 0;
		while (state.isMonitoring)
		{
			state.duration += Time.deltaTime;
			if (state.maxContinuousDuration > 0f && state.duration > state.maxContinuousDuration)
			{
				break;
			}
			float num = 1f / Time.deltaTime;
			if (Time.deltaTime > BIG_JANK_MIN_TIME)
			{
				state.bigJank++;
				state.jank++;
			}
			else if (Time.deltaTime > JANK_MIN_TIME)
			{
				state.jank++;
			}
			state.totalFps += num;
			state.frameCount++;
			if (num < state.minFps)
			{
				state.minFps = num;
			}
			yield return null;
		}
		if (state.maxContinuousDuration <= 0f)
		{
			state.duration += Time.deltaTime;
		}
		int num2 = (int)(state.totalFps / (float)state.frameCount);
		int num3 = (int)state.minFps;
		AzurWorld.StatisticPointMgr.Dispatch(EStatisticPointEvent.EPerformanceData, VarList.Get() < state.stageType < state.stageId < state.mapId < state.coordinate < num2 < num3 < (int)state.duration < state.jank < state.bigJank < "");
		state.coroutine = null;
	}
}
