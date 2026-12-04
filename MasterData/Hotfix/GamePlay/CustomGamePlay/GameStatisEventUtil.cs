#define LOG_WARNING
using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

public static class GameStatisEventUtil
{
	public static void AddEvent(World world, GameEvent gameEvent)
	{
		gameEvent.Initialize();
		List<IGameEventHandler>[] processEventList = world.GetSingletonComponent<GameStatisEventComponent>().ProcessEventList;
		if (processEventList != null)
		{
			processEventList[(int)gameEvent.EventType].Add(gameEvent);
			return;
		}
		CommonObjectPool.Instance().RecycleToPool(ref gameEvent);
		Log.Warning("[AddEvent]:请检查GameStatisEventComponent 初始化流程 ,ProcessEventList = null");
	}
}
