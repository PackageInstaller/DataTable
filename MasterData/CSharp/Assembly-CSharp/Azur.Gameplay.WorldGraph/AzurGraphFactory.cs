using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.WorldGraph.AzurGraph;
using YooAsset;

namespace Azur.Gameplay.WorldGraph;

public class AzurGraphFactory
{
	private Dictionary<EAzurGraphOwnerType, Func<int, string, LoadPriority, bool, IAzurGraph>> m_CreateFuncDict;

	public void Init()
	{
		m_CreateFuncDict = AzurCollectionPool<Dictionary<EAzurGraphOwnerType, Func<int, string, LoadPriority, bool, IAzurGraph>>, KeyValuePair<EAzurGraphOwnerType, Func<int, string, LoadPriority, bool, IAzurGraph>>>.Get();
		m_CreateFuncDict.Add(EAzurGraphOwnerType.Flow, CreateFlowGraph);
		m_CreateFuncDict.Add(EAzurGraphOwnerType.Fsm, CreateFsmGraph);
		m_CreateFuncDict.Add(EAzurGraphOwnerType.BehaviourTree, CreateBehaviourTreeGraph);
		m_CreateFuncDict.Add(EAzurGraphOwnerType.SubBehaviourTree, CreateSubBehaviourTreeGraph);
	}

	private IAzurGraph CreateFlowGraph(int configId, string graphPath, LoadPriority priority, bool asyncLoad)
	{
		AzurFlowGraph azurFlowGraph = PoolManager.Instance.FastGet<AzurFlowGraph>();
		azurFlowGraph.CreateGraph(configId, graphPath, priority, asyncLoad);
		return azurFlowGraph;
	}

	private IAzurGraph CreateFsmGraph(int configId, string graphPath, LoadPriority priority, bool asyncLoad)
	{
		AzurFsmGraph azurFsmGraph = PoolManager.Instance.FastGet<AzurFsmGraph>();
		azurFsmGraph.CreateGraph(configId, graphPath, priority, asyncLoad);
		return azurFsmGraph;
	}

	private IAzurGraph CreateBehaviourTreeGraph(int configId, string graphPath, LoadPriority priority, bool asyncLoad)
	{
		AzurBehaviourTreeGraph azurBehaviourTreeGraph = PoolManager.Instance.FastGet<AzurBehaviourTreeGraph>();
		azurBehaviourTreeGraph.CreateGraph(configId, graphPath, priority, asyncLoad);
		return azurBehaviourTreeGraph;
	}

	private IAzurGraph CreateSubBehaviourTreeGraph(int configId, string graphPath, LoadPriority priority, bool asyncLoad)
	{
		AzurSubBehaviourTreeGraph azurSubBehaviourTreeGraph = PoolManager.Instance.FastGet<AzurSubBehaviourTreeGraph>();
		azurSubBehaviourTreeGraph.CreateGraph(configId, graphPath, priority, asyncLoad);
		return azurSubBehaviourTreeGraph;
	}

	public IAzurGraph CreateGraph(AzurGraphCreateDataBase data)
	{
		if (m_CreateFuncDict.TryGetValue(data.GetGraphType(), out var value))
		{
			return value(data.GetConfigId, data.GetGraphPath, data.GraphLoadPriority, data.asyncLoad);
		}
		return null;
	}

	public void RecycleGraph(IAzurGraph azurGraph)
	{
		if (azurGraph is AzurFlowGraph azurFlowGraph)
		{
			azurFlowGraph.OnReset();
			PoolManager.Instance.FastRecycle(azurFlowGraph);
		}
		else if (azurGraph is AzurFsmGraph azurFsmGraph)
		{
			azurFsmGraph.OnReset();
			PoolManager.Instance.FastRecycle(azurFsmGraph);
		}
		else if (azurGraph is AzurBehaviourTreeGraph azurBehaviourTreeGraph)
		{
			azurBehaviourTreeGraph.OnReset();
			PoolManager.Instance.FastRecycle(azurBehaviourTreeGraph);
		}
		else if (azurGraph is AzurSubBehaviourTreeGraph azurSubBehaviourTreeGraph)
		{
			azurSubBehaviourTreeGraph.OnReset();
			PoolManager.Instance.FastRecycle(azurSubBehaviourTreeGraph);
		}
	}

	public void OnReset()
	{
		m_CreateFuncDict.Clear();
		AzurCollectionPool<Dictionary<EAzurGraphOwnerType, Func<int, string, LoadPriority, bool, IAzurGraph>>, KeyValuePair<EAzurGraphOwnerType, Func<int, string, LoadPriority, bool, IAzurGraph>>>.Release(m_CreateFuncDict);
	}
}
