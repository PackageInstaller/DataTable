using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class TimelineManagerSystem : ExecuteSystemBase<Game>, IMonoUpdateSystem, ISystem
{
	public TimelineManagerSystem(IMatcher matcher)
		: base(matcher)
	{
	}

	public TimelineManagerSystem()
		: base((IMatcher)null)
	{
	}

	public override void Execute()
	{
		RealExecute(GetWorld(), ELogicTimelineAdvanceType.LogicExecute);
	}

	public void MonoUpdate(float deltaTime)
	{
		RealExecute(GetWorld(), ELogicTimelineAdvanceType.MonoUpdate, deltaTime);
	}

	public void RealExecute(World world, ELogicTimelineAdvanceType type, float deltaTime = 0f)
	{
		List<LogicTimeLineBase> allLogicTimeLine = GetWorld().GetSingletonComponent<TimelineHandleComponent>().AllLogicTimeLine;
		float executeSpeed = 1f;
		TimeScaleComponent singletonComponent = world.GetSingletonComponent<TimeScaleComponent>();
		if (singletonComponent != null)
		{
			executeSpeed = singletonComponent.TimeScale;
		}
		for (int i = 0; i < allLogicTimeLine.Count; i++)
		{
			LogicTimeLineBase logicTimeLineBase = allLogicTimeLine.get_Item(i);
			if (logicTimeLineBase != null)
			{
				logicTimeLineBase.SetExecuteSpeed(executeSpeed);
				switch (type)
				{
				case ELogicTimelineAdvanceType.LogicExecute:
					logicTimeLineBase.Execute(world);
					break;
				case ELogicTimelineAdvanceType.MonoUpdate:
					logicTimeLineBase.MonoUpdateExecute(world, deltaTime);
					break;
				}
			}
		}
		for (int num = allLogicTimeLine.Count - 1; num >= 0; num--)
		{
			LogicTimeLineBase logicTimeLineBase2 = allLogicTimeLine.get_Item(num);
			if (logicTimeLineBase2 != null && logicTimeLineBase2.isRemoveTag)
			{
				allLogicTimeLine.Remove(logicTimeLineBase2);
			}
		}
	}
}
