using System;
using System.Collections.Generic;
using Lens.Framework.UI.Utility;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Condition;

public static class ConditionFactory
{
	private static ObjectPool<List<int>> s_ParamListPool;

	static ConditionFactory()
	{
		s_ParamListPool = new ObjectPool<List<int>>((List<int> list) =>
		{
			list.Clear();
		}, (List<int> list) =>
		{
			list.Clear();
		});
	}

	public static bool CheckPlayerLevel(int targetLevel)
	{
		List<int> list = s_ParamListPool.Get();
		try
		{
			list.Add(2004);
			list.Add(targetLevel);
			return AzurWorld.ConditionMgr.SafeQuickCheck(list);
		}
		finally
		{
			s_ParamListPool.Release(list);
		}
	}

	public static bool CheckTimeRange(int startHour, int endHour)
	{
		List<int> list = s_ParamListPool.Get();
		try
		{
			list.Add(2010);
			list.Add(startHour);
			list.Add(endHour);
			return AzurWorld.ConditionMgr.SafeQuickCheck(list);
		}
		finally
		{
			s_ParamListPool.Release(list);
		}
	}

	public static bool CheckTaskComplete(int taskId)
	{
		List<int> list = s_ParamListPool.Get();
		try
		{
			list.Add(2007);
			list.Add(taskId);
			return AzurWorld.ConditionMgr.SafeQuickCheck(list);
		}
		finally
		{
			s_ParamListPool.Release(list);
		}
	}

	public static bool CheckWorldObjectState(int objectId, int targetState)
	{
		List<int> list = s_ParamListPool.Get();
		try
		{
			list.Add(40003);
			list.Add(objectId);
			list.Add(targetState);
			return AzurWorld.ConditionMgr.SafeQuickCheck(list);
		}
		finally
		{
			s_ParamListPool.Release(list);
		}
	}

	public static bool CheckKillMonster(int monsterId, int count)
	{
		List<int> list = s_ParamListPool.Get();
		try
		{
			list.Add(12002);
			list.Add(monsterId);
			list.Add(count);
			return AzurWorld.ConditionMgr.SafeQuickCheck(list);
		}
		finally
		{
			s_ParamListPool.Release(list);
		}
	}

	public static int CreatePlayerLevelCond(int targetLevel, Action<int> changeCallback)
	{
		List<int> list = s_ParamListPool.Get();
		list.Add(2004);
		list.Add(targetLevel);
		int result = AzurWorld.ConditionMgr.CreateCond(list, changeCallback);
		s_ParamListPool.Release(list);
		return result;
	}

	public static int CreateKillMonsterCond(int monsterId, int count, Action<int> changeCallback)
	{
		List<int> list = s_ParamListPool.Get();
		list.Add(12002);
		list.Add(monsterId);
		list.Add(count);
		int result = AzurWorld.ConditionMgr.CreateCond(list, changeCallback);
		s_ParamListPool.Release(list);
		return result;
	}

	public static int CreateWorldObjectStateCond(int objectId, int targetState, Action<int> changeCallback)
	{
		List<int> list = s_ParamListPool.Get();
		list.Add(40003);
		list.Add(objectId);
		list.Add(targetState);
		int result = AzurWorld.ConditionMgr.CreateCond(list, changeCallback);
		s_ParamListPool.Release(list);
		return result;
	}

	public static int CreateTaskCompleteCond(int taskId, Action<int> changeCallback)
	{
		List<int> list = s_ParamListPool.Get();
		list.Add(2007);
		list.Add(taskId);
		int result = AzurWorld.ConditionMgr.CreateCond(list, changeCallback);
		s_ParamListPool.Release(list);
		return result;
	}

	public static void FreeCond(int condId)
	{
		AzurWorld.ConditionMgr.Free(condId);
	}
}
