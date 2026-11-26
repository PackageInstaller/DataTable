using System;
using System.Collections.Generic;
using Azur.Gameplay.CommonAction;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.WorldGraph.AzurGraph;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Serialization;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.BehaviourTrees;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework.Internal;
using UnityEngine;

namespace Azur.Gameplay.WorldGraph.AzurGraphOwner;

public class AzurSubBehaviourTreeGraphOwner : AzurGraphOwnerBase, IAzurSubBehaviourTree
{
	private TDWorldAi m_GraphConfig;

	private EntityHandle m_AttachEntity;

	private Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework.Graph m_Graph;

	private BehaviourTreeOwner m_parentOwner;

	private IGraphAssignable m_CreatingAssignable;

	private Action m_GraphCreateCb;

	private Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework.Graph m_CreatingInstance;

	private ulong m_UnitId;

	private Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework.Graph m_Instance;

	protected override void OnLoadConfig()
	{
		m_GraphConfig = TDBaseTable<TDWorldAiTable, TDWorldAi, int>.GetData(GetConfigId());
	}

	protected override AzurGraphCreateDataBase GetAzurGraphCreateData()
	{
		if (m_GraphConfig == null)
		{
			return null;
		}
		AzurSubBehaviourTreeGraphCreateData azurSubBehaviourTreeGraphCreateData = PoolManager.Instance.FastGet<AzurSubBehaviourTreeGraphCreateData>();
		azurSubBehaviourTreeGraphCreateData.SetGraphPath(m_GraphConfig.GetPath());
		azurSubBehaviourTreeGraphCreateData.SetConfigId(m_GraphConfig.id);
		return azurSubBehaviourTreeGraphCreateData;
	}

	protected override void RecycleAzurGraphCreateData(AzurGraphCreateDataBase graphData)
	{
		if (graphData is AzurSubBehaviourTreeGraphCreateData azurSubBehaviourTreeGraphCreateData)
		{
			azurSubBehaviourTreeGraphCreateData.OnReset();
			PoolManager.Instance.FastRecycle(azurSubBehaviourTreeGraphCreateData);
		}
	}

	protected override Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework.Graph OnGetGraph()
	{
		return m_Graph;
	}

	protected override EAzurGraphOwnerType OnGetOwnerType()
	{
		return EAzurGraphOwnerType.SubBehaviourTree;
	}

	protected override void OnObtainCreateData(AzurGraphOwnerCreateDataBase data)
	{
		if (data is AzurSubBehaviourTreeGraphOwnerCreateData azurSubBehaviourTreeGraphOwnerCreateData)
		{
			m_AttachEntity = azurSubBehaviourTreeGraphOwnerCreateData.entityEntity;
			m_parentOwner = azurSubBehaviourTreeGraphOwnerCreateData.parentGraphOwner;
			m_UnitId = azurSubBehaviourTreeGraphOwnerCreateData.unitId;
		}
	}

	public override bool CheckInitialized()
	{
		return m_Graph != null;
	}

	protected override void OnInitAzurGraphOwner()
	{
		if (GetAzurGraph() == null)
		{
			MJLog.LogError("找不到AzurGraph{0}", GetAzurGraphId(), ELogModule.Graph);
			return;
		}
		if (!GetAzurGraph().GetGraph(out var graph))
		{
			MJLog.LogError("找不到graph{0}", GetAzurGraphId(), ELogModule.Graph);
			return;
		}
		graph.Rid = GetAzurGraphOwnerId();
		graph.BindEntity(m_AttachEntity);
		graph.BindUnitId(m_UnitId);
		m_Graph = graph;
	}

	private void BindVariable(Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework.Graph graph)
	{
		if (graph == null || GetPropertyVariable == null)
		{
			return;
		}
		ICommonBlackBoard commonBlackBoard = GetPropertyVariable.GetCommonBlackBoard();
		if (commonBlackBoard == null)
		{
			return;
		}
		foreach (KeyValuePair<string, Variable> variable in graph.blackboard.variables)
		{
			if (variable.Value.isSyncAzur)
			{
				variable.Value.SetCommonBlackBoard(commonBlackBoard);
			}
		}
	}

	private void RemoveVariable(Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework.Graph graph)
	{
		if (graph == null || !(m_AttachEntity.entity is WorldEntity { worldData: not null } worldEntity) || worldEntity.worldData.PropertyVariable == null || graph == null || graph.blackboard == null)
		{
			return;
		}
		foreach (KeyValuePair<string, Variable> variable in graph.blackboard.variables)
		{
			if (variable.Value.isSyncAzur)
			{
				variable.Value.SetCommonBlackBoard(null);
			}
		}
	}

	public Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework.Graph InstanceGraph(IGraphAssignable assignable, Component agent)
	{
		if (assignable.subGraph != null && assignable.subGraph == assignable.currentInstance)
		{
			return assignable.currentInstance;
		}
		if (assignable.instances == null)
		{
			assignable.instances = new Dictionary<Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework.Graph, Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework.Graph>();
		}
		if (!assignable.instances.TryGetValue(m_Graph, out m_Instance))
		{
			m_Instance = (BehaviourTree)GraphShellPool.Rent(typeof(BehaviourTree));
			m_Instance.name = m_Graph.name;
			GraphLoadData data = new GraphLoadData
			{
				source = m_Graph.GetGraphSource(),
				json = m_Graph.GetSerializedJsonData(),
				jsonKey = m_Graph.GetJsonKey(),
				references = m_Graph.GetSerializedReferencesData(),
				agent = agent
			};
			m_Instance.LoadOverwrite(data);
			m_Instance.BindEntity(m_AttachEntity);
			m_Instance.BindUnitId(m_UnitId);
			BindVariable(m_Instance);
			assignable.instances.set_Item(m_Graph, m_Instance);
		}
		assignable.subGraph = m_Instance;
		assignable.currentInstance = m_Instance;
		BehaviourTree behaviourTree = m_Instance as BehaviourTree;
		if (behaviourTree != null)
		{
			behaviourTree.AIId = m_GraphConfig.id;
			GraphHelper.OverrideBehaviourGraphParams(m_GraphConfig, behaviourTree);
		}
		m_Instance.Rid = GetAzurGraphOwnerId();
		return m_Instance;
	}

	public bool TryInstanceGraphAsync(IGraphAssignable assignable, Component agent, Action callback)
	{
		if (assignable.subGraph != null && assignable.subGraph == assignable.currentInstance)
		{
			callback?.Invoke();
			return true;
		}
		if (m_CreatingAssignable != null)
		{
			if (assignable == m_CreatingAssignable)
			{
				return true;
			}
			MJLog.LogError("已有进行中的behaviourTree在反序列化中！开始失败");
			return false;
		}
		if (assignable.instances == null)
		{
			assignable.instances = new Dictionary<Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework.Graph, Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework.Graph>();
		}
		if (m_Graph == null)
		{
			return false;
		}
		if (assignable.instances.TryGetValue(m_Graph, out var value))
		{
			assignable.subGraph = value;
			assignable.currentInstance = value;
			GraphHelper.OverrideBehaviourGraphParams(m_GraphConfig, value as BehaviourTree);
			callback?.Invoke();
			return true;
		}
		m_CreatingAssignable = assignable;
		m_GraphCreateCb = callback;
		m_CreatingInstance = (BehaviourTree)GraphShellPool.Rent(typeof(BehaviourTree));
		m_CreatingInstance.name = m_Graph.name;
		if (agent is GraphOwner graphOwner)
		{
			m_CreatingInstance.Rid = graphOwner.azurGraphOwnerData.rid;
		}
		GraphLoadData data = new GraphLoadData
		{
			source = m_Graph.GetGraphSource(),
			json = m_Graph.GetSerializedJsonData(),
			references = m_Graph.GetSerializedReferencesData(),
			agent = agent,
			jsonKey = m_Graph.GetJsonKey(),
			templateFsData = m_Graph.GetTemplateFSData()
		};
		m_CreatingInstance.LoadOverwriteAsync(data, OnGraphLoadOverwrite);
		return true;
	}

	private void OnGraphLoadOverwrite()
	{
		if (m_CreatingAssignable != null)
		{
			m_CreatingInstance.BindEntity(m_AttachEntity);
			m_CreatingInstance.BindUnitId(m_UnitId);
			BindVariable(m_CreatingInstance);
			m_CreatingAssignable.instances.set_Item(m_Graph, m_CreatingInstance);
			m_CreatingAssignable.subGraph = m_CreatingInstance;
			m_CreatingAssignable.currentInstance = m_CreatingInstance;
			BehaviourTree behaviourTree = m_CreatingInstance as BehaviourTree;
			if (behaviourTree != null)
			{
				behaviourTree.AIId = m_GraphConfig.id;
				GraphHelper.OverrideBehaviourGraphParams(m_GraphConfig, behaviourTree);
			}
			m_CreatingInstance.Rid = GetAzurGraphOwnerId();
			Action graphCreateCb = m_GraphCreateCb;
			m_CreatingInstance.ClearGraphJson();
			m_CreatingAssignable = null;
			m_CreatingInstance = null;
			m_GraphCreateCb = null;
			m_Graph?.ClearGraphJson();
			ReleaseGraph();
			graphCreateCb?.Invoke();
		}
	}

	protected override void OnStop()
	{
		RemoveVariable(m_Instance);
		GetGraphManager().ReleaseGraph(GetAzurGraphId());
		m_Graph?.BindEntity(null);
		m_Graph = null;
		m_GraphCreateCb = null;
		if (m_CreatingInstance != null)
		{
			GraphShellPool.Return(m_CreatingInstance);
		}
		m_CreatingInstance = null;
		m_CreatingAssignable = null;
	}

	protected override void OnClear()
	{
		m_Graph?.BindEntity(null);
		m_GraphConfig = default;
		m_AttachEntity = null;
		m_parentOwner = null;
		m_Instance = null;
		m_GraphCreateCb = null;
		m_CreatingInstance = null;
		m_CreatingAssignable = null;
		m_Graph = null;
		m_UnitId = 0uL;
	}
}
