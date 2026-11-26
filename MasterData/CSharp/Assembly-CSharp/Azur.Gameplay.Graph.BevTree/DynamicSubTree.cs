using System;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Azur.Gameplay.WorldGraph;
using Azur.Gameplay.WorldGraph.AzurGraphOwner;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.BehaviourTrees;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Category("SubGraphs")]
[Name("动态子树(World)", 0)]
[Description("动态子树（运行时根据id动态加载加载）")]
public class DynamicSubTree : BTNodeNested<BehaviourTree>
{
	[Name("节点Id", 0)]
	public BBParameter<int> nodeId;

	[Name("默认子树", 0)]
	public BBParameter<int> defaultTree;

	private BBParameter<BehaviourTree> _subTree;

	private int m_subTreeId;

	private bool m_IsLoading;

	public override BehaviourTree subGraph
	{
		get
		{
			return _subTree?.value;
		}
		set
		{
		}
	}

	public override BBParameter subGraphParameter => _subTree;

	public override void OnGraphStarted()
	{
		_ = graph.unitId;
		_ = 0;
	}

	private void OnCreateGraph()
	{
		m_IsLoading = false;
		if (_subTree == null)
		{
			_subTree = new BBParameter<BehaviourTree>();
		}
		if (nodeId == null)
		{
			return;
		}
		BehaviourTree behaviourTree = graph as BehaviourTree;
		if (behaviourTree == null)
		{
			return;
		}
		int num = WorldHelper.GetSubTreeId(behaviourTree.AIId, nodeId.value);
		if (num == 0)
		{
			num = defaultTree.value;
		}
		if (num == 0)
		{
			_ = graph.unitId;
			_ = 0;
			return;
		}
		if (graph.unitId == 0)
		{
			_ = entity.GetEntity<AliveEntity>().data.entityId;
		}
		try
		{
			if (graph.unitId != 0)
			{
				AzurSubBehaviourTreeGraphOwnerCreateData azurSubBehaviourTreeGraphOwnerCreateData = PoolManager.Instance.FastGet<AzurSubBehaviourTreeGraphOwnerCreateData>();
				azurSubBehaviourTreeGraphOwnerCreateData.SetConfigId(num);
				azurSubBehaviourTreeGraphOwnerCreateData.SetUnitId(graph.unitId);
				if (graph.agent is BehaviourTreeOwner parentGraphOwner)
				{
					azurSubBehaviourTreeGraphOwnerCreateData.parentGraphOwner = parentGraphOwner;
				}
				AzurWorld.GraphOwnerMgr.CreateAzurGraphOwner(azurSubBehaviourTreeGraphOwnerCreateData, out m_subTreeId);
				azurSubBehaviourTreeGraphOwnerCreateData.OnReset();
				PoolManager.Instance.FastRecycle(azurSubBehaviourTreeGraphOwnerCreateData);
			}
			else
			{
				AzurSubBehaviourTreeGraphOwnerCreateData azurSubBehaviourTreeGraphOwnerCreateData2 = PoolManager.Instance.FastGet<AzurSubBehaviourTreeGraphOwnerCreateData>();
				azurSubBehaviourTreeGraphOwnerCreateData2.SetConfigId(num);
				azurSubBehaviourTreeGraphOwnerCreateData2.SetEntityEntity(entity);
				if (graph.agent is BehaviourTreeOwner parentGraphOwner2)
				{
					azurSubBehaviourTreeGraphOwnerCreateData2.parentGraphOwner = parentGraphOwner2;
				}
				AzurWorld.GraphOwnerMgr.CreateAzurGraphOwner(azurSubBehaviourTreeGraphOwnerCreateData2, out m_subTreeId);
				azurSubBehaviourTreeGraphOwnerCreateData2.OnReset();
				PoolManager.Instance.FastRecycle(azurSubBehaviourTreeGraphOwnerCreateData2);
			}
		}
		catch (Exception ex)
		{
			MJLog.LogError("子树加载失败：{0}", ex.Message);
			MJLog.LogError(ex.StackTrace);
			throw;
		}
	}

	protected override Status OnExecute(Component agent, IBlackboard blackboard)
	{
		if (m_subTreeId == 0)
		{
			_ = graph.unitId;
			_ = 0;
			OnCreateGraph();
		}
		if (status == Status.Resting)
		{
			if (!AzurWorld.GraphOwnerMgr.GetAzurGraphOwner(m_subTreeId, out var azurGraphOwner))
			{
				SetStatus(Status.Failure);
				return Status.Failure;
			}
			if (azurGraphOwner is IAzurSubBehaviourTree azurSubBehaviourTree)
			{
				m_IsLoading = true;
				SetStatus(Status.Running);
				if (!azurSubBehaviourTree.TryInstanceGraphAsync(this, agent, OnGraphInstanceCreated))
				{
					_ = graph.unitId;
					_ = 0;
					SetStatus(Status.Resting);
					m_IsLoading = false;
					return Status.Resting;
				}
			}
		}
		SetStatus(Status.Running);
		if (currentInstance == null)
		{
			if (m_IsLoading)
			{
				return Status.Running;
			}
			MJLog.LogError("动态子树错误 currentInstance is null {0}", m_subTreeId, ELogModule.Graph);
			return Status.Error;
		}
		if (m_IsLoading)
		{
			if (subGraph == null)
			{
				return Status.Running;
			}
			m_IsLoading = false;
			this.TryStartSubGraph(agent);
		}
		currentInstance.UpdateGraph(graph.deltaTime);
		if (currentInstance.repeat && currentInstance.rootStatus != Status.Running)
		{
			this.TryReadAndUnbindMappedVariables();
		}
		return currentInstance.rootStatus;
	}

	public override void OnGraphStoped()
	{
		_subTree = null;
		m_IsLoading = false;
		currentInstance = null;
		if (m_subTreeId != 0)
		{
			AzurWorld.GraphOwnerMgr.StopGraphOwner(m_subTreeId);
			m_subTreeId = 0;
		}
	}

	protected override void OnReset()
	{
		if (currentInstance != null)
		{
			currentInstance.Stop();
		}
	}

	private void OnGraphInstanceCreated()
	{
		if (m_IsLoading)
		{
			_subTree.value = currentInstance;
		}
	}
}
