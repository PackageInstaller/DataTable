using System;
using Azur.Gameplay.MapManager;
using Azur.Gameplay.Table;
using Azur.Gameplay.Task;
using UnityEngine;

namespace Lens.Gameplay.UI.Map;

public static class MapNodeDisplayOrderUtil
{
	private const int SortScale = 256;

	private const int MaxTaskSubtypeSubOrder = 255;

	private const int TracedTaskSubOrderOffset = 64;

	public static void InsertAtDisplayOrder(Transform parent, RectTransform newTrans, int newDisplayOrder, Func<Transform, int> getDisplayOrderForSibling)
	{
		if (parent == null || newTrans == null)
		{
			return;
		}
		int num = 0;
		for (int i = 0; i < parent.childCount; i++)
		{
			Transform child = parent.GetChild(i);
			if (!(child == newTrans) && getDisplayOrderForSibling(child) < newDisplayOrder)
			{
				num++;
			}
		}
		newTrans.SetSiblingIndex(num);
	}

	public static int GetDisplayOrderForMapNode(MapNodeBase node)
	{
		if (node == null)
		{
			return 0;
		}
		TDWorldFilter data = TDBaseTable<TDWorldFilterTable, TDWorldFilter, int>.GetData(node.type);
		int num = ((data.id != 0) ? data.sort : 0);
		int num2 = GetTaskSubtypeSubOrder(node);
		if (num2 < 0)
		{
			num2 = 0;
		}
		if (num2 > 255)
		{
			num2 = 255;
		}
		return num * 256 + num2;
	}

	public static int GetDisplayOrderForTaskTraceNode(int taskId)
	{
		int taskSubtypeSubOrderFromTaskId = GetTaskSubtypeSubOrderFromTaskId(taskId);
		return 2147483392 + taskSubtypeSubOrderFromTaskId;
	}

	private static int GetTaskSubtypeSubOrder(MapNodeBase node)
	{
		mapSievingType type = (mapSievingType)node.type;
		int num = 0;
		if (type == mapSievingType.task)
		{
			num = node.id;
		}
		else
		{
			if (type != mapSievingType.taskNpc || !(node is MapTaskNpcNode mapTaskNpcNode))
			{
				return 0;
			}
			num = mapTaskNpcNode.taskId;
		}
		int num2 = GetTaskSubtypeSubOrderFromTaskId(num);
		if (type == mapSievingType.task)
		{
			num2 += 64;
		}
		return num2;
	}

	private static int GetTaskSubtypeSubOrderFromTaskId(int taskId)
	{
		if (taskId <= 0)
		{
			return 0;
		}
		TDTask data = TDBaseTable<TDTaskTable, TDTask, int>.GetData(taskId);
		if (data == null)
		{
			return 0;
		}
		return MapTaskTypeToSiblingSubOrder(data.type);
	}

	private static int MapTaskTypeToSiblingSubOrder(int taskTypeField)
	{
		switch ((ETaskType)taskTypeField)
		{
		case ETaskType.Main:
			return 48;
		case ETaskType.Branch:
		case ETaskType.Guide:
			return 32;
		case ETaskType.Stochastic:
		case ETaskType.ActiveTaskTagType:
			return 16;
		default:
			return 8;
		}
	}
}
