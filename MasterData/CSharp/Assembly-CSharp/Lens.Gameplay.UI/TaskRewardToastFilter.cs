using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.UI;

internal static class TaskRewardToastFilter
{
	private const int CommonItemType = 3;

	private const int NormalKiboCardItemId = 1000001;

	private const int PrologueCreateCharacterRewardTaskId = 106001;

	private const int PrologueCreateCharacterRewardNodeId = 11;

	private const int PrologueCreateCharacterBranchRewardTaskId = 106003;

	private const int PrologueCreateCharacterBranchRewardNodeId = 54;

	private const int PrologueCreateCharacterRewardFlyNodeId1 = 5;

	private const int PrologueCreateCharacterRewardFlyNodeId2 = 56;

	private const int PrologueCreateCharacterRewardFlyNodeId3 = 61;

	public static void RemoveHiddenTaskRewardToasts(int taskId, List<WorldRewardData> rewards)
	{
		if (ShouldCheckTask(taskId))
		{
			RemoveHiddenTaskRewardToasts(rewards);
		}
	}

	public static void RemoveHiddenTaskRewardToasts(int taskId, int nodeId, List<WorldRewardData> rewards)
	{
		if (ShouldCheckTaskNode(taskId, nodeId))
		{
			RemoveHiddenTaskRewardToasts(rewards);
		}
	}

	public static void RemoveHiddenTaskRewardToasts(List<Tuple<int, int>> taskParams, List<WorldRewardData> rewards)
	{
		if (ShouldCheckTask(taskParams))
		{
			RemoveHiddenTaskRewardToasts(rewards);
		}
	}

	private static void RemoveHiddenTaskRewardToasts(List<WorldRewardData> rewards)
	{
		if (rewards == null || rewards.Count <= 0)
		{
			return;
		}
		CommonPool<WorldRewardData> commonPool = CommonPool<WorldRewardData>.CreateInstance();
		for (int num = rewards.Count - 1; num >= 0; num--)
		{
			WorldRewardData worldRewardData = rewards.get_Item(num);
			if (ShouldHideTaskRewardToast(worldRewardData))
			{
				rewards.RemoveAt(num);
				worldRewardData.Reset2Cache();
				commonPool?.Recycle(worldRewardData);
			}
		}
	}

	private static bool ShouldHideTaskRewardToast(WorldRewardData reward)
	{
		if (reward.itemType == 3)
		{
			return reward.itemId == 1000001;
		}
		return false;
	}

	private static bool ShouldCheckTask(int taskId)
	{
		if (taskId != 106001)
		{
			return taskId == 106003;
		}
		return true;
	}

	private static bool ShouldCheckTaskNode(int taskId, int nodeId)
	{
		if (taskId != 106001 || nodeId != 11)
		{
			if (taskId == 106003)
			{
				return nodeId == 54;
			}
			return false;
		}
		return true;
	}

	private static bool ShouldCheckTask(List<Tuple<int, int>> taskParams)
	{
		if (taskParams == null || taskParams.Count <= 0)
		{
			return false;
		}
		for (int i = 0; i < taskParams.Count; i++)
		{
			if (ShouldCheckTaskNode(taskParams.get_Item(i).Item1, taskParams.get_Item(i).Item2))
			{
				return true;
			}
		}
		return false;
	}

	public static bool ShouldSuppressFlymsg(string name)
	{
		if (name != "rewardMsg_flyMsg")
		{
			return false;
		}
		int nowTransTaskId = AzurWorld.TaskMgr.GetNowTransTaskId();
		if (nowTransTaskId != 106001)
		{
			return false;
		}
		int excuteNode = AzurWorld.TaskMgr.GetExcuteNode(nowTransTaskId);
		if (excuteNode != 5 && excuteNode != 56)
		{
			return excuteNode == 61;
		}
		return true;
	}
}
