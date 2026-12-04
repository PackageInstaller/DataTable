using CSnap.Core;
using Entitas;
using UnityEngine;

namespace CustomGamePlay;

public class TimeScaleSystem : SystemBase, IExecuteSystem, ISystem
{
	public TimeScaleSystem()
		: base(null)
	{
	}

	public void Execute()
	{
		World world = GetWorld();
		TimeScaleComponent singletonComponent = world.GetSingletonComponent<TimeScaleComponent>();
		if (singletonComponent != null && (!world.IsRunningClient() || GetSingletonComponent<ReplicatedSessionComponent>().ConnectionState == EConnectionState.Connected))
		{
			if (Mathf.Approximately(singletonComponent.TimeScale, 1f))
			{
				singletonComponent.GameTime = world.CommandFrameTime;
			}
			else
			{
				singletonComponent.GameTime += world.ConstantCommandFrameInterval * (float)world.TotalFrameExecuteCount * singletonComponent.TimeScale;
			}
		}
	}
}
