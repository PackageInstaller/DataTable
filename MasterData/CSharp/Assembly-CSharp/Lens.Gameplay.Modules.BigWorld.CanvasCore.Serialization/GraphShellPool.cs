using System;
using System.Collections.Generic;
using System.Text;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas.Macros;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.BehaviourTrees;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.StateMachines;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasCore.Serialization;

public static class GraphShellPool
{
	private static bool enabled = false;

	private static readonly Dictionary<Type, Stack<Graph>> pool = new Dictionary<Type, Stack<Graph>>();

	private static int generation;

	public static bool Enabled
	{
		get
		{
			return enabled;
		}
		set
		{
			if (enabled != value)
			{
				enabled = value;
				if (!value)
				{
					Clear();
				}
			}
		}
	}

	public static int PooledCount
	{
		get
		{
			int num = 0;
			foreach (Stack<Graph> value in pool.Values)
			{
				num += value.Count;
			}
			return num;
		}
	}

	public static Graph Rent(Type graphType)
	{
		if (!Enabled || !Application.isPlaying)
		{
			return CreateShell(graphType);
		}
		if (pool.TryGetValue(graphType, out var value) && value.Count > 0)
		{
			Graph graph = value.Pop();
			graph.IsInShellPool = false;
			graph.ShellGeneration = ++generation;
			return graph;
		}
		return CreateShell(graphType);
	}

	private static Graph CreateShell(Type graphType)
	{
		Graph graph = (Graph)ScriptableObject.CreateInstance(graphType);
		graph.ShellGeneration = ++generation;
		return graph;
	}

	public static void Return(Graph g)
	{
		if (g == null || g.IsInShellPool)
		{
			return;
		}
		if (g.AsyncMaterializePending)
		{
			g.AbortAsyncMaterializeIfPending();
			return;
		}
		if (!Enabled || !Application.isPlaying || g is Lens.Gameplay.Modules.BigWorld.FlowCanvas.Macros.Macro)
		{
			g.IsInShellPool = true;
			if (g.isRunning)
			{
				g.Stop();
			}
			g.ClearNestedInstances();
			UnityEngine.Object.Destroy(g);
			return;
		}
		g.IsInShellPool = true;
		try
		{
			if (g.isRunning)
			{
				g.Stop();
			}
			g.ClearForPool();
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
			UnityEngine.Object.Destroy(g);
			return;
		}
		Type type = g.GetType();
		if (!pool.TryGetValue(type, out var value))
		{
			pool.set_Item(type, value = new Stack<Graph>());
		}
		value.Push(g);
	}

	public static void Clear()
	{
		foreach (Stack<Graph> value in pool.Values)
		{
			while (value.Count > 0)
			{
				Graph graph = value.Pop();
				if (graph != null)
				{
					UnityEngine.Object.Destroy(graph);
				}
			}
		}
		pool.Clear();
	}

	public static string GetStatsText()
	{
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		stringBuilder.AppendLine("[图壳池] 统计：");
		foreach (KeyValuePair<Type, Stack<Graph>> item in pool)
		{
			stringBuilder.AppendLine("  " + item.Key.Name + ": " + item.Value.Count + " 个");
			num += item.Value.Count;
		}
		stringBuilder.AppendLine("  合计: " + num + " 个，类型 " + pool.Count + " 种");
		return stringBuilder.ToString();
	}

	public static void Prewarm(Type graphType, int count)
	{
		if (Enabled && Application.isPlaying)
		{
			if (!pool.TryGetValue(graphType, out var value))
			{
				pool.set_Item(graphType, value = new Stack<Graph>());
			}
			int num = 0;
			for (int i = value.Count; i < count; i++)
			{
				Graph graph = (Graph)ScriptableObject.CreateInstance(graphType);
				graph.IsInShellPool = true;
				value.Push(graph);
				num++;
			}
			if (num > 0)
			{
				Debug.Log("[图壳池] 预热: " + graphType.Name + " 新建 " + num + " 个（池内共 " + value.Count + "）");
			}
		}
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	private static void PrewarmOnGameStart()
	{
		PrewarmDefault();
	}

	public static void PrewarmDefault()
	{
		Prewarm(typeof(BehaviourTree), 5);
		Prewarm(typeof(FSM), 5);
		Prewarm(typeof(FlowScript), 5);
	}
}
