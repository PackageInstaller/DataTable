using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Log;
using Azur.Gameplay.WorldGraph;
using Cysharp.Threading.Tasks;
using Lens.Gameplay.Modules.BigWorld.CanvasCore;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Serialization;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Serialization.FullSerializer;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Services;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas.Macros;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.BehaviourTrees;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework.Internal;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.StateMachines;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

[Serializable]
public abstract class Graph : ScriptableObject, ITaskSystem, ISerializationCallbackReceiver
{
	public enum UpdateMode
	{
		NormalUpdate,
		LateUpdate,
		FixedUpdate,
		Manual
	}

	private string _pendingJson;

	private string _pendingJsonKey;

	private List<UnityEngine.Object> _pendingRefs;

	private fsData _pendingFsData;

	private Component _pendingAgent;

	private IBlackboard _pendingParentBB;

	private Exception _asyncMaterializeException;

	private List<Graph> _asyncLeaseChildren;

	private bool _asyncAborted;

	private bool _asyncDefersBlackboardBinding;

	private bool _asyncNeedsMaterialize;

	private int m_configId;

	[SerializeField]
	private string m_JsonKey;

	private fsData _templateFSData;

	[SerializeField]
	private string _serializedGraph;

	[SerializeField]
	private List<UnityEngine.Object> _objectReferences;

	[SerializeField]
	private GraphSource _graphSource = new GraphSource();

	[SerializeField]
	private bool _haltSerialization;

	[SerializeField]
	[Tooltip("An external text asset file to serialize the graph on top of the internal serialization")]
	private TextAsset _externalSerializationFile;

	[NonSerialized]
	private bool haltForUndo;

	private static List<Graph> _runningGraphs;

	private IGraphTarget _graphTarget;

	private IGraphSendEventComponent m_Component;

	private GraphEventBase<IInternalEvent> m_graphInternalEvent = new GraphEventBase<IInternalEvent>();

	internal bool AsyncMaterializePending { get; private set; }

	public TextAsset externalSerializationFile
	{
		get
		{
			return _externalSerializationFile;
		}
		set
		{
			_externalSerializationFile = value;
		}
	}

	internal bool hasInitialized { get; private set; }

	private HierarchyTree.Element flatMetaGraph { get; set; }

	private HierarchyTree.Element fullMetaGraph { get; set; }

	private HierarchyTree.Element nestedMetaGraph { get; set; }

	public abstract Type baseNodeType { get; }

	public abstract bool requiresAgent { get; }

	public abstract bool requiresPrimeNode { get; }

	public abstract bool isTree { get; }

	public abstract PlanarDirection flowDirection { get; }

	public abstract bool allowBlackboardOverrides { get; }

	public abstract bool canAcceptVariableDrops { get; }

	private GraphSource graphSource
	{
		get
		{
			return _graphSource;
		}
		set
		{
			_graphSource = value;
		}
	}

	public string category
	{
		get
		{
			return graphSource.category;
		}
		set
		{
			graphSource.category = value;
		}
	}

	public string comments
	{
		get
		{
			return graphSource.comments;
		}
		set
		{
			graphSource.comments = value;
		}
	}

	public Vector2 translation
	{
		get
		{
			return graphSource.translation;
		}
		set
		{
			graphSource.translation = value;
		}
	}

	public float zoomFactor
	{
		get
		{
			return graphSource.zoomFactor;
		}
		set
		{
			graphSource.zoomFactor = value;
		}
	}

	public List<Node> allNodes
	{
		get
		{
			return graphSource.nodes;
		}
		set
		{
			graphSource.nodes = value;
		}
	}

	public List<CanvasGroup> canvasGroups
	{
		get
		{
			return graphSource.canvasGroups;
		}
		set
		{
			graphSource.canvasGroups = value;
		}
	}

	private BlackboardSource localBlackboard
	{
		get
		{
			return graphSource.localBlackboard;
		}
		set
		{
			graphSource.localBlackboard = value;
		}
	}

	private List<Task> allTasks => graphSource.allTasks;

	private List<BBParameter> allParameters => graphSource.allParameters;

	private List<Connection> allConnections => graphSource.connections;

	public Graph rootGraph
	{
		get
		{
			Graph graph = this;
			while (graph.parentGraph != null)
			{
				graph = graph.parentGraph;
			}
			return graph;
		}
	}

	public bool serializationHalted => _haltSerialization;

	public static IEnumerable<Graph> runningGraphs => _runningGraphs;

	public Graph parentGraph { get; private set; }

	public float elapsedTime { get; private set; }

	public float deltaTime { get; private set; }

	public int lastUpdateFrame { get; private set; }

	public bool didUpdateLastFrame => lastUpdateFrame >= Time.frameCount - 1;

	public bool isRunning { get; private set; }

	public bool isPaused { get; private set; }

	public UpdateMode updateMode { get; private set; }

	public Node primeNode
	{
		get
		{
			if (allNodes.Count > 0)
			{
				Node node = allNodes.get_Item(0);
				if (node.allowAsPrime)
				{
					return node;
				}
			}
			return null;
		}
		set
		{
			if (primeNode == value || value == null || !value.allowAsPrime || !allNodes.Contains(value))
			{
				return;
			}
			if (isRunning)
			{
				if (primeNode != null)
				{
					primeNode.Reset();
				}
				value.Reset();
			}
			allNodes.Remove(value);
			allNodes.Insert(0, value);
			UpdateNodeIDs(alsoReorderList: true);
		}
	}

	public EntityHandle entity { get; private set; }

	public ulong unitId { get; private set; }

	public int Rid { get; set; }

	public IGraphTarget graphTarget
	{
		get
		{
			if (_graphTarget == null && agent is GraphOwner graphOwner)
			{
				_graphTarget = graphOwner.graphTarget;
			}
			return _graphTarget;
		}
	}

	public Component agent { get; private set; }

	public IBlackboard blackboard => localBlackboard;

	public IBlackboard parentBlackboard { get; private set; }

	UnityEngine.Object ITaskSystem.contextObject => this;

	internal bool IsInShellPool { get; set; }

	internal int ShellGeneration { get; set; }

	public static event Action<Graph> onGraphSerialized;

	public static event Action<Graph> onGraphDeserialized;

	public event Action<bool> onFinish;

	private event Action delayedInitCalls;

	internal void BeginPendingMaterialize(string json, string jsonKey, List<UnityEngine.Object> references, fsData templateFsData, Component newAgent, IBlackboard parentBB)
	{
		_pendingJson = json;
		_pendingJsonKey = jsonKey;
		_pendingRefs = references;
		_pendingFsData = templateFsData;
		_pendingAgent = newAgent;
		_pendingParentBB = parentBB;
		_asyncMaterializeException = null;
		_asyncNeedsMaterialize = true;
		_asyncAborted = false;
		AsyncMaterializePending = true;
	}

	private void MaterializePendingOnWorker()
	{
		try
		{
			if (!(string.IsNullOrEmpty(_pendingJsonKey) ? Deserialize(_pendingJson, _pendingRefs, validate: false) : Deserialize(_pendingJsonKey, _pendingJson, _pendingRefs, validate: false, _pendingFsData)))
			{
				throw new InvalidOperationException("Subgraph deserialization failed.");
			}
			UpdateReferences(_pendingAgent, _pendingParentBB);
			OnGraphInitialize();
		}
		catch (Exception asyncMaterializeException)
		{
			_asyncMaterializeException = asyncMaterializeException;
		}
		finally
		{
		}
	}

	private bool FinishPendingMaterializeOnMainThread()
	{
		if (_asyncAborted || _pendingAgent == null)
		{
			AbortAsyncMaterializeIfPending();
			return false;
		}
		if (_asyncMaterializeException != null)
		{
			throw _asyncMaterializeException;
		}
		FlushDelayedInitCalls();
		if (_asyncAborted)
		{
			return false;
		}
		try
		{
			localBlackboard.InitializePropertiesBinding(_pendingAgent, callSetter: false);
		}
		finally
		{
		}
		hasInitialized = true;
		ClearPendingMaterializeData();
		return true;
	}

	private void FlushDelayedInitCalls()
	{
		Action action = delayedInitCalls;
		delayedInitCalls = null;
		action?.Invoke();
	}

	internal void ReleaseAsyncLease()
	{
		bool asyncAborted = _asyncAborted;
		List<Graph> asyncLeaseChildren = _asyncLeaseChildren;
		_asyncLeaseChildren = null;
		if (asyncLeaseChildren != null)
		{
			for (int i = 0; i < asyncLeaseChildren.Count; i++)
			{
				Graph graph = asyncLeaseChildren.get_Item(i);
				if (graph.AsyncMaterializePending)
				{
					if (asyncAborted)
					{
						graph.AbortAsyncMaterializeIfPending();
					}
					graph.ReleaseAsyncLease();
				}
				else
				{
					if (!asyncAborted)
					{
						continue;
					}
					foreach (Graph allInstancedNestedGraph in graph.GetAllInstancedNestedGraphs())
					{
						GraphShellPool.Return(allInstancedNestedGraph);
					}
					GraphShellPool.Return(graph);
				}
			}
		}
		ClearPendingMaterializeState();
		if (asyncAborted)
		{
			GraphShellPool.Return(this);
		}
	}

	private void ClearPendingMaterializeData()
	{
		_pendingJson = null;
		_pendingJsonKey = null;
		_pendingRefs = null;
		_pendingFsData = default;
		_pendingAgent = null;
		_pendingParentBB = null;
		_asyncMaterializeException = null;
		_asyncNeedsMaterialize = false;
	}

	private void ClearPendingMaterializeState()
	{
		ClearPendingMaterializeData();
		_asyncLeaseChildren = null;
		_asyncAborted = false;
		_asyncDefersBlackboardBinding = false;
		AsyncMaterializePending = false;
	}

	internal void AbortAsyncMaterializeIfPending()
	{
		if (_asyncAborted)
		{
			return;
		}
		_asyncAborted = true;
		if (parentGraph != null && parentGraph.AsyncMaterializePending)
		{
			parentGraph.AbortAsyncMaterializeIfPending();
		}
		if (_asyncLeaseChildren == null)
		{
			return;
		}
		for (int i = 0; i < _asyncLeaseChildren.Count; i++)
		{
			Graph graph = _asyncLeaseChildren.get_Item(i);
			if (graph != null)
			{
				GraphShellPool.Return(graph);
			}
		}
	}

	private async UniTask PreInitializeSubGraphsAsync()
	{
		if (_asyncAborted)
		{
			return;
		}
		List<Graph> children = null;
		bool succeeded = false;
		try
		{
			for (int i = 0; i < allNodes.Count; i++)
			{
				if (!(allNodes.get_Item(i) is IGraphAssignable assignable))
				{
					continue;
				}
				Graph graph = assignable.CheckInstanceShellOnly();
				if (!(graph == null))
				{
					if (!graph.AsyncMaterializePending)
					{
						graph._asyncNeedsMaterialize = false;
						graph._asyncAborted = false;
						graph.AsyncMaterializePending = true;
					}
					if (children == null)
					{
						children = new List<Graph>();
						_asyncLeaseChildren = children;
					}
					if (!children.Contains(graph))
					{
						children.Add(graph);
					}
				}
			}
			if (children == null)
			{
				succeeded = true;
				return;
			}
			await System.Threading.Tasks.Task.Run(() =>
			{
				for (int j = 0; j < children.Count; j++)
				{
					if (children.get_Item(j)._asyncNeedsMaterialize)
					{
						children.get_Item(j).MaterializePendingOnWorker();
					}
				}
			});
			for (int i2 = 0; i2 < children.Count; i2++)
			{
				Graph child = children.get_Item(i2);
				if (_asyncAborted)
				{
					child.AbortAsyncMaterializeIfPending();
				}
				if (child._asyncNeedsMaterialize)
				{
					if (!child.FinishPendingMaterializeOnMainThread())
					{
						continue;
					}
				}
				else if (!_asyncAborted && !child.hasInitialized)
				{
					child.Initialize(agent, blackboard.parent, preInitializeSubGraphs: false);
				}
				if (!_asyncAborted)
				{
					await child.PreInitializeSubGraphsAsync();
					if (child.serializationHalted)
					{
						throw new InvalidOperationException("Subgraph initialization failed.");
					}
				}
			}
			succeeded = true;
		}
		finally
		{
			if (!succeeded)
			{
				_haltSerialization = true;
				hasInitialized = false;
			}
			if (children != null)
			{
				for (int num = 0; num < children.Count; num++)
				{
					Graph graph2 = children.get_Item(num);
					if (!succeeded)
					{
						graph2._haltSerialization = true;
						graph2.hasInitialized = false;
					}
					if (_asyncAborted)
					{
						graph2.AbortAsyncMaterializeIfPending();
					}
				}
			}
		}
	}

	public void SetConfigId(int configId)
	{
		m_configId = configId;
	}

	void ISerializationCallbackReceiver.OnBeforeSerialize()
	{
		SelfSerialize();
	}

	void ISerializationCallbackReceiver.OnAfterDeserialize()
	{
		SelfDeserialize();
	}

	protected void OnEnable()
	{
		Validate();
		OnGraphObjectEnable();
	}

	protected void OnDisable()
	{
		OnGraphObjectDisable();
	}

	protected void OnDestroy()
	{
		if (Threader.applicationIsPlaying)
		{
			Stop();
		}
		OnGraphObjectDestroy();
	}

	protected void OnValidate()
	{
	}

	protected void Reset()
	{
		OnGraphValidate();
	}

	public bool SelfSerialize(bool force = false)
	{
		if (_haltSerialization)
		{
			return false;
		}
		if (haltForUndo)
		{
			return false;
		}
		if (Application.isPlaying && !force)
		{
			return false;
		}
		if (!Application.isPlaying)
		{
			m_JsonKey = (string.IsNullOrEmpty(_serializedGraph) ? string.Empty : JSONSerializer.GetMd5(_serializedGraph));
		}
		List<UnityEngine.Object> list = new List<UnityEngine.Object>();
		string text = Serialize(list);
		if (text != _serializedGraph || !list.SequenceEqual(_objectReferences))
		{
			haltForUndo = true;
			haltForUndo = false;
			_serializedGraph = text;
			_objectReferences = list;
			if (onGraphSerialized != null)
			{
				onGraphSerialized(this);
			}
			graphSource.PurgeRedundantReferences();
			flatMetaGraph = null;
			fullMetaGraph = null;
			nestedMetaGraph = null;
			return true;
		}
		return false;
	}

	public bool SelfDeserialize()
	{
		if (!string.IsNullOrEmpty(m_JsonKey))
		{
			if (Deserialize(m_JsonKey, _serializedGraph, _objectReferences, validate: false, _templateFSData))
			{
				if (onGraphDeserialized != null)
				{
					onGraphDeserialized(this);
				}
				return true;
			}
		}
		else if (Deserialize(_serializedGraph, _objectReferences, validate: false))
		{
			if (onGraphDeserialized != null)
			{
				onGraphDeserialized(this);
			}
			return true;
		}
		return false;
	}

	public string Serialize(List<UnityEngine.Object> references)
	{
		if (references == null)
		{
			references = new List<UnityEngine.Object>();
		}
		UpdateNodeIDs(alsoReorderList: true);
		JSONSerializer.EGraphType graphType = JSONSerializer.EGraphType.None;
		if (GetType() == typeof(FSM))
		{
			graphType = JSONSerializer.EGraphType.Fsm;
		}
		if (GetType() == typeof(BehaviourTree))
		{
			graphType = JSONSerializer.EGraphType.BehaviourTree;
		}
		if (GetType() == typeof(FlowScript))
		{
			graphType = JSONSerializer.EGraphType.Flow;
		}
		return JSONSerializer.Serialize(typeof(GraphSource), graphSource.Pack(this), references, pretyJson: false, graphType);
	}

	public bool Deserialize(string serializedGraph, List<UnityEngine.Object> references, bool validate)
	{
		if (string.IsNullOrEmpty(serializedGraph))
		{
			return false;
		}
		if (references == null)
		{
			references = _objectReferences;
		}
		try
		{
			string md = JSONSerializer.GetMd5(serializedGraph);
			JSONSerializer.TryDeserializeOverwrite(graphSource, md, serializedGraph, references);
			if (graphSource.type != GetType().FullName)
			{
				_haltSerialization = true;
				return false;
			}
			_graphSource = graphSource.Unpack(this);
			_objectReferences = references;
			_haltSerialization = false;
			_serializedGraph = string.Empty;
			m_JsonKey = md;
			if (validate)
			{
				Validate();
			}
			return true;
		}
		catch (Exception exception)
		{
			Lens.Gameplay.Modules.BigWorld.CanvasCore.Services.Logger.LogException(exception, "Serialization", this);
			_haltSerialization = true;
			return false;
		}
	}

	public bool Deserialize(string key, string serializedGraph, List<UnityEngine.Object> references, bool validate, fsData fsData = default(fsData))
	{
		if (string.IsNullOrEmpty(serializedGraph) && fsData.IsNull && string.IsNullOrEmpty(key))
		{
			return false;
		}
		if (references == null)
		{
			references = _objectReferences;
		}
		try
		{
			JSONSerializer.TryDeserializeOverwrite(graphSource, key, serializedGraph, references);
			if (graphSource.type != GetType().FullName)
			{
				_haltSerialization = true;
				return false;
			}
			_graphSource = graphSource.Unpack(this);
			_objectReferences = references;
			_haltSerialization = false;
			m_JsonKey = key;
			_serializedGraph = string.Empty;
			if (validate)
			{
				Validate();
			}
			return true;
		}
		catch (Exception exception)
		{
			Lens.Gameplay.Modules.BigWorld.CanvasCore.Services.Logger.LogException(exception, "Serialization", this);
			_haltSerialization = true;
			return false;
		}
	}

	public GraphSource GetGraphSource()
	{
		return _graphSource;
	}

	public string GetSerializedJsonData()
	{
		return _serializedGraph;
	}

	public List<UnityEngine.Object> GetSerializedReferencesData()
	{
		return _objectReferences?.ToList();
	}

	public GraphSource GetGraphSourceMetaDataCopy()
	{
		return new GraphSource().SetMetaData(graphSource);
	}

	public void SetGraphSourceMetaData(GraphSource source)
	{
		graphSource.SetMetaData(source);
	}

	public string GetJsonKey()
	{
		return m_JsonKey;
	}

	public fsData GetTemplateFSData()
	{
		return _templateFSData;
	}

	public string SerializeLocalBlackboard(ref List<UnityEngine.Object> references)
	{
		if (references != null)
		{
			references.Clear();
		}
		return JSONSerializer.Serialize(typeof(BlackboardSource), localBlackboard, references);
	}

	public bool DeserializeLocalBlackboard(string json, List<UnityEngine.Object> references)
	{
		localBlackboard = JSONSerializer.TryDeserializeOverwrite(localBlackboard, json, references);
		return true;
	}

	public void SetParentGraph(Graph graph)
	{
		parentGraph = graph;
	}

	public static T Clone<T>(T graph, Graph parentGraph) where T : Graph
	{
		T val = UnityEngine.Object.Instantiate(graph);
		val.name = val.name.Replace("(Clone)", string.Empty);
		val.parentGraph = parentGraph;
		return val;
	}

	public void Validate()
	{
		if (string.IsNullOrEmpty(_serializedGraph) && _templateFSData.IsNull && string.IsNullOrEmpty(m_JsonKey))
		{
			return;
		}
		for (int i = 0; i < allNodes.Count; i++)
		{
			try
			{
				allNodes.get_Item(i).Validate(this);
			}
			catch (Exception exception)
			{
				Lens.Gameplay.Modules.BigWorld.CanvasCore.Services.Logger.LogException(exception, "Validation", allNodes.get_Item(i));
			}
		}
		for (int j = 0; j < allTasks.Count; j++)
		{
			try
			{
				allTasks.get_Item(j).Validate(this);
			}
			catch (Exception exception2)
			{
				Lens.Gameplay.Modules.BigWorld.CanvasCore.Services.Logger.LogException(exception2, "Validation", allTasks.get_Item(j));
			}
		}
		OnGraphValidate();
	}

	public void BindEntity(EntityHandle entity)
	{
		this.entity = entity;
	}

	public void BindUnitId(ulong id)
	{
		unitId = id;
	}

	public void UpdateReferencesFromOwner(GraphOwner owner, bool force = false)
	{
		UpdateReferences(owner, (owner != null) ? owner.blackboard : null, force);
	}

	public void UpdateReferences(Component newAgent, IBlackboard newParentBlackboard, bool force = false)
	{
		if (((object)agent != newAgent || parentBlackboard != newParentBlackboard) | force)
		{
			agent = newAgent;
			if (agent is GraphOwner graphOwner)
			{
				_graphTarget = graphOwner.graphTarget;
				entity = graphOwner.entityHandle;
				unitId = graphOwner.unitId;
			}
			parentBlackboard = newParentBlackboard;
			if (newParentBlackboard != localBlackboard && allowBlackboardOverrides)
			{
				localBlackboard.parent = newParentBlackboard;
			}
			else
			{
				localBlackboard.parent = null;
			}
			localBlackboard.propertiesBindTarget = newAgent;
			localBlackboard.unityContextObject = this;
			UpdateNodeBBFields();
			((ITaskSystem)this).UpdateTasksOwner();
		}
	}

	private void UpdateNodeBBFields()
	{
		for (int i = 0; i < allParameters.Count; i++)
		{
			if (allParameters.get_Item(i) == null)
			{
				MJLog.LogError("Null param!graph configId{0},rid:{1},name:{2},param index:{3}", m_configId, Rid, name, i);
			}
			allParameters.get_Item(i).bb = blackboard;
		}
	}

	void ITaskSystem.UpdateTasksOwner()
	{
		for (int i = 0; i < allTasks.Count; i++)
		{
			allTasks.get_Item(i).SetOwnerSystem(this);
		}
	}

	public void UpdateNodeIDs(bool alsoReorderList)
	{
		if (allNodes.Count == 0)
		{
			return;
		}
		int lastID = -1;
		Node[] parsed = new Node[allNodes.Count];
		if (primeNode != null)
		{
			lastID = AssignNodeID(primeNode, lastID, ref parsed);
		}
		foreach (Node item in allNodes.OrderBy((Node n) => ((n.inConnections.Count != 0) ? 1 : 0) + n.priority * -1))
		{
			lastID = AssignNodeID(item, lastID, ref parsed);
		}
		if (alsoReorderList)
		{
			allNodes = parsed.ToList();
		}
	}

	private int AssignNodeID(Node node, int lastID, ref Node[] parsed)
	{
		if (!parsed.Contains(node))
		{
			lastID++;
			node.ID = lastID;
			parsed[lastID] = node;
			for (int i = 0; i < node.outConnections.Count; i++)
			{
				Node targetNode = node.outConnections.get_Item(i).targetNode;
				lastID = AssignNodeID(targetNode, lastID, ref parsed);
			}
		}
		return lastID;
	}

	protected void ThreadSafeInitCall(Action call)
	{
		if (Threader.isMainThread)
		{
			call();
		}
		else
		{
			delayedInitCalls += call;
		}
	}

	public void LoadOverwriteAsync(GraphLoadData data, Action callback)
	{
		LoadOverwriteInternalAsync(data, callback).Forget();
	}

	private async UniTaskVoid LoadOverwriteInternalAsync(GraphLoadData data, Action callback)
	{
		if (AsyncMaterializePending)
		{
			throw new InvalidOperationException("Graph initialization is already in progress.");
		}
		if (string.IsNullOrEmpty(m_JsonKey))
		{
			m_JsonKey = data.jsonKey;
		}
		delayedInitCalls = null;
		bool asyncSubGraphPreinit = GraphAsyncSubGraphSwitch.Enabled && data.preInitializeSubGraphs;
		GraphLoadData workData = data;
		if (asyncSubGraphPreinit)
		{
			workData.preInitializeSubGraphs = false;
		}
		int initializingGeneration = ShellGeneration;
		_asyncAborted = false;
		_asyncDefersBlackboardBinding = true;
		AsyncMaterializePending = true;
		try
		{
			await System.Threading.Tasks.Task.Run(() =>
			{
				LoadOverwrite(workData);
			});
			if (IsAsyncOwnerInvalid(data))
			{
				AbortAsyncMaterializeIfPending();
			}
			if (_asyncAborted)
			{
				return;
			}
			FlushDelayedInitCalls();
			if (_asyncAborted)
			{
				return;
			}
			if (asyncSubGraphPreinit)
			{
				await PreInitializeSubGraphsAsync();
			}
			if (IsAsyncOwnerInvalid(data))
			{
				AbortAsyncMaterializeIfPending();
			}
			if (_asyncAborted)
			{
				return;
			}
			localBlackboard.InitializePropertiesBinding(data.agent, callSetter: false);
			if (_asyncAborted)
			{
				return;
			}
			hasInitialized = true;
		}
		catch (Exception exception)
		{
			_haltSerialization = true;
			hasInitialized = false;
			delayedInitCalls = null;
			Debug.LogException(exception);
		}
		finally
		{
			_asyncDefersBlackboardBinding = false;
			ReleaseAsyncLease();
		}
		if (!IsInShellPool && ShellGeneration == initializingGeneration && hasInitialized && !_haltSerialization && !IsAsyncOwnerInvalid(data))
		{
			callback?.Invoke();
		}
	}

	private bool IsAsyncOwnerInvalid(GraphLoadData data)
	{
		if (data.agent == null)
		{
			return true;
		}
		if (data.agent is GraphOwner graphOwner)
		{
			return Rid != graphOwner.azurGraphOwnerData.rid;
		}
		return false;
	}

	public void LoadOverwrite(GraphLoadData data)
	{
		try
		{
			SetGraphSourceMetaData(data.source);
			if (!(string.IsNullOrEmpty(data.jsonKey) ? Deserialize(data.json, data.references, validate: false) : Deserialize(data.jsonKey, data.json, data.references, validate: false)))
			{
				throw new InvalidOperationException("Graph deserialization failed.");
			}
			UpdateReferences(data.agent, data.parentBlackboard);
			Validate();
			OnGraphInitialize();
			if (data.preInitializeSubGraphs)
			{
				ThreadSafeInitCall(PreInitializeSubGraphs);
			}
			if (!_asyncDefersBlackboardBinding)
			{
				ThreadSafeInitCall(() =>
				{
					localBlackboard.InitializePropertiesBinding(data.agent, callSetter: false);
				});
				hasInitialized = true;
			}
		}
		catch
		{
			_haltSerialization = true;
			hasInitialized = false;
			throw;
		}
		finally
		{
		}
	}

	public void Initialize(Component newAgent, IBlackboard newParentBlackboard, bool preInitializeSubGraphs)
	{
		UpdateReferences(newAgent, newParentBlackboard);
		OnGraphInitialize();
		if (preInitializeSubGraphs)
		{
			PreInitializeSubGraphs();
		}
		localBlackboard.InitializePropertiesBinding(newAgent, callSetter: false);
		hasInitialized = true;
	}

	private void PreInitializeSubGraphs()
	{
		foreach (IGraphAssignable item in allNodes.OfType<IGraphAssignable>())
		{
			Graph graph = item.CheckInstance();
			if (graph != null)
			{
				graph.Initialize(agent, blackboard.parent, preInitializeSubGraphs: true);
			}
		}
	}

	public void StartGraph(Component newAgent, IBlackboard newParentBlackboard, UpdateMode newUpdateMode, Action<bool> callback = null)
	{
		if (AsyncMaterializePending || _haltSerialization || (newAgent == null && requiresAgent) || (primeNode == null && requiresPrimeNode) || (isRunning && !isPaused))
		{
			return;
		}
		if (!hasInitialized)
		{
			Initialize(newAgent, newParentBlackboard, preInitializeSubGraphs: false);
		}
		else
		{
			UpdateReferences(newAgent, newParentBlackboard);
		}
		if (callback != null)
		{
			onFinish = callback;
		}
		if (isRunning && isPaused)
		{
			Resume();
			return;
		}
		if (_runningGraphs == null)
		{
			_runningGraphs = new List<Graph>();
		}
		_runningGraphs.Add(this);
		elapsedTime = 0f;
		isRunning = true;
		isPaused = false;
		OnGraphStarted();
		for (int i = 0; i < allNodes.Count; i++)
		{
			allNodes.get_Item(i).OnGraphStarted();
		}
		for (int j = 0; j < allNodes.Count; j++)
		{
			allNodes.get_Item(j).OnPostGraphStarted();
		}
		if (isRunning)
		{
			updateMode = newUpdateMode;
			if (updateMode != UpdateMode.Manual && Rid == 0)
			{
				GraphManager.AddUpdateCall((GraphManager.UpdateMode)updateMode, UpdateGraph);
			}
		}
	}

	public void Stop(bool success = true)
	{
		if (!isRunning)
		{
			return;
		}
		_runningGraphs.Remove(this);
		if (updateMode != UpdateMode.Manual && Rid == 0)
		{
			GraphManager.RemoveUpdateCall((GraphManager.UpdateMode)updateMode, UpdateGraph);
		}
		for (int i = 0; i < allNodes.Count; i++)
		{
			Node node = allNodes.get_Item(i);
			try
			{
				if (node is IGraphAssignable)
				{
					(node as IGraphAssignable).TryStopSubGraph();
				}
			}
			catch (Exception exception)
			{
				Lens.Gameplay.Modules.BigWorld.CanvasCore.Services.Logger.LogException(exception, "Execution", node);
			}
			try
			{
				node.Reset(recursively: false);
			}
			catch (Exception exception2)
			{
				Lens.Gameplay.Modules.BigWorld.CanvasCore.Services.Logger.LogException(exception2, "Execution", node);
			}
			try
			{
				node.OnGraphStoped();
			}
			catch (Exception exception3)
			{
				Lens.Gameplay.Modules.BigWorld.CanvasCore.Services.Logger.LogException(exception3, "Execution", node);
			}
		}
		for (int j = 0; j < allNodes.Count; j++)
		{
			try
			{
				allNodes.get_Item(j).OnPostGraphStoped();
			}
			catch (Exception exception4)
			{
				Lens.Gameplay.Modules.BigWorld.CanvasCore.Services.Logger.LogException(exception4, "Execution", allNodes.get_Item(j));
			}
		}
		try
		{
			OnGraphStoped();
		}
		catch (Exception exception5)
		{
			Lens.Gameplay.Modules.BigWorld.CanvasCore.Services.Logger.LogException(exception5, "Execution", this);
		}
		ClearGraphAllInternalEvent();
		isRunning = false;
		isPaused = false;
		if (onFinish != null)
		{
			Action<bool> action = onFinish;
			onFinish = null;
			try
			{
				action(success);
			}
			catch (Exception exception6)
			{
				Lens.Gameplay.Modules.BigWorld.CanvasCore.Services.Logger.LogException(exception6, "Execution", this);
			}
		}
		elapsedTime = 0f;
	}

	public void Pause()
	{
		if (!isRunning || isPaused)
		{
			return;
		}
		if (updateMode != UpdateMode.Manual && Rid == 0)
		{
			GraphManager.RemoveUpdateCall((GraphManager.UpdateMode)updateMode, UpdateGraph);
		}
		isRunning = true;
		isPaused = true;
		for (int i = 0; i < allNodes.Count; i++)
		{
			Node node = allNodes.get_Item(i);
			if (node is IGraphAssignable)
			{
				(node as IGraphAssignable).TryPauseSubGraph();
			}
			node.OnGraphPaused();
		}
		OnGraphPaused();
	}

	public void Resume()
	{
		if (!isRunning || !isPaused)
		{
			return;
		}
		isRunning = true;
		isPaused = false;
		OnGraphUnpaused();
		for (int i = 0; i < allNodes.Count; i++)
		{
			Node node = allNodes.get_Item(i);
			if (node is IGraphAssignable)
			{
				(node as IGraphAssignable).TryResumeSubGraph();
			}
			node.OnGraphUnpaused();
		}
		if (updateMode != UpdateMode.Manual && Rid == 0)
		{
			GraphManager.AddUpdateCall((GraphManager.UpdateMode)updateMode, UpdateGraph);
		}
	}

	public void Restart()
	{
		Stop();
		StartGraph(agent, blackboard, updateMode, onFinish);
	}

	public void UpdateGraph()
	{
		UpdateGraph(Time.deltaTime);
	}

	public void UpdateGraph(float deltaTime)
	{
		if (isRunning)
		{
			this.deltaTime = deltaTime;
			elapsedTime += deltaTime;
			lastUpdateFrame = Time.frameCount;
			OnGraphUpdate();
		}
	}

	public virtual object OnDerivedDataSerialization()
	{
		return null;
	}

	public virtual void OnDerivedDataDeserialization(object data)
	{
	}

	protected virtual void OnGraphInitialize()
	{
	}

	protected virtual void OnGraphStarted()
	{
	}

	protected virtual void OnGraphUpdate()
	{
	}

	protected virtual void OnGraphStoped()
	{
	}

	protected virtual void OnGraphPaused()
	{
	}

	protected virtual void OnGraphUnpaused()
	{
	}

	protected virtual void OnGraphObjectEnable()
	{
	}

	protected virtual void OnGraphObjectDisable()
	{
	}

	protected virtual void OnGraphObjectDestroy()
	{
	}

	protected virtual void OnGraphValidate()
	{
	}

	public void SendEvent(string name, object value, object sender)
	{
		if (!(agent == null) && isRunning)
		{
			EventRouter component = agent.GetComponent<EventRouter>();
			if (component != null)
			{
				component.InvokeCustomEvent(name, value, sender);
			}
		}
	}

	public void SendEvent<T>(string name, T value, object sender)
	{
		if (!(agent == null) && isRunning)
		{
			EventRouter component = agent.GetComponent<EventRouter>();
			if (component != null)
			{
				component.InvokeCustomEvent(name, value, sender);
			}
		}
	}

	public static void SendGlobalEvent(string name, object value, object sender)
	{
		if (_runningGraphs == null)
		{
			return;
		}
		List<GameObject> list = new List<GameObject>();
		Graph[] array = _runningGraphs.ToArray();
		foreach (Graph graph in array)
		{
			if (graph.agent != null && !list.Contains(graph.agent.gameObject))
			{
				list.Add(graph.agent.gameObject);
				graph.SendEvent(name, value, sender);
			}
		}
	}

	public static void SendGlobalEvent<T>(string name, T value, object sender)
	{
		if (_runningGraphs == null)
		{
			return;
		}
		List<GameObject> list = new List<GameObject>();
		Graph[] array = _runningGraphs.ToArray();
		foreach (Graph graph in array)
		{
			if (graph.agent != null && !list.Contains(graph.agent.gameObject))
			{
				list.Add(graph.agent.gameObject);
				graph.SendEvent(name, value, sender);
			}
		}
	}

	public IEnumerable<BBParameter> GetAllParameters()
	{
		return allParameters;
	}

	public IEnumerable<Connection> GetAllConnections()
	{
		return allConnections;
	}

	public IEnumerable<T> GetAllTasksOfType<T>() where T : Task
	{
		return allTasks.OfType<T>();
	}

	public Node GetNodeWithID(int searchID)
	{
		if (searchID < allNodes.Count && searchID >= 0)
		{
			return allNodes.Find((Node n) => n.ID == searchID);
		}
		return null;
	}

	public IEnumerable<T> GetAllNodesOfType<T>() where T : Node
	{
		return allNodes.OfType<T>();
	}

	public T GetNodeWithTag<T>(string tagName) where T : Node
	{
		return allNodes.OfType<T>().FirstOrDefault((T n) => n.tag == tagName);
	}

	public IEnumerable<T> GetNodesWithTag<T>(string tagName) where T : Node
	{
		return from n in allNodes.OfType<T>()
			where n.tag == tagName
			select n;
	}

	public IEnumerable<T> GetAllTagedNodes<T>() where T : Node
	{
		return from n in allNodes.OfType<T>()
			where !string.IsNullOrEmpty(n.tag)
			select n;
	}

	public IEnumerable<Node> GetRootNodes()
	{
		return allNodes.Where((Node n) => n.inConnections.Count == 0);
	}

	public IEnumerable<Node> GetLeafNodes()
	{
		return allNodes.Where((Node n) => n.outConnections.Count == 0);
	}

	public IEnumerable<T> GetAllNestedGraphs<T>(bool recursive) where T : Graph
	{
		List<T> list = new List<T>();
		foreach (IGraphAssignable item in allNodes.OfType<IGraphAssignable>())
		{
			if (item.subGraph is T)
			{
				list.Add((T)item.subGraph);
				if (recursive)
				{
					list.AddRange(item.subGraph.GetAllNestedGraphs<T>(recursive));
				}
			}
		}
		return list.Distinct();
	}

	public IEnumerable<Graph> GetAllInstancedNestedGraphs()
	{
		if (AsyncMaterializePending)
		{
			if (_asyncLeaseChildren == null)
			{
				return new List<Graph>();
			}
			return new List<Graph>(_asyncLeaseChildren);
		}
		List<Graph> list = new List<Graph>();
		foreach (IGraphAssignable item in allNodes.OfType<IGraphAssignable>())
		{
			if ((item is MacroNodeWrapper && item.currentInstance == null) || item.instances == null)
			{
				continue;
			}
			Dictionary<Graph, Graph>.ValueCollection values = item.instances.Values;
			list.AddRange(values);
			foreach (Graph item2 in values)
			{
				if (item2 != null && !item2.AsyncMaterializePending)
				{
					list.AddRange(item2.GetAllInstancedNestedGraphs());
				}
			}
		}
		return list;
	}

	public IEnumerable<BBParameter> GetDefinedParameters()
	{
		return allParameters.Where((BBParameter p) => p?.isDefined ?? false);
	}

	public void PromoteMissingParametersToVariables(IBlackboard bb)
	{
		foreach (BBParameter definedParameter in GetDefinedParameters())
		{
			if (definedParameter.varRef == null && !definedParameter.isPresumedDynamic)
			{
				definedParameter.PromoteToVariable(bb);
			}
		}
	}

	public static Graph GetElementGraph(object obj)
	{
		if (obj is GraphOwner)
		{
			return (obj as GraphOwner).graph;
		}
		if (obj is Graph)
		{
			return (Graph)obj;
		}
		if (obj is Node)
		{
			return (obj as Node).graph;
		}
		if (obj is Connection)
		{
			return (obj as Connection).graph;
		}
		if (obj is Task)
		{
			return (obj as Task).ownerSystem as Graph;
		}
		if (obj is BlackboardSource)
		{
			return (obj as BlackboardSource).unityContextObject as Graph;
		}
		return null;
	}

	public HierarchyTree.Element GetFlatMetaGraph()
	{
		if (flatMetaGraph != null)
		{
			return flatMetaGraph;
		}
		HierarchyTree.Element element = new HierarchyTree.Element(this);
		int lastID = 0;
		for (int i = 0; i < allNodes.Count; i++)
		{
			element.AddChild(GetTreeNodeElement(allNodes.get_Item(i), recurse: false, ref lastID));
		}
		return flatMetaGraph = element;
	}

	public HierarchyTree.Element GetFullMetaGraph()
	{
		if (fullMetaGraph != null)
		{
			return fullMetaGraph;
		}
		HierarchyTree.Element element = new HierarchyTree.Element(this);
		int lastID = 0;
		if (primeNode != null)
		{
			element.AddChild(GetTreeNodeElement(primeNode, recurse: true, ref lastID));
		}
		for (int i = 0; i < allNodes.Count; i++)
		{
			Node node = allNodes.get_Item(i);
			if (node.ID > lastID && node.inConnections.Count == 0)
			{
				element.AddChild(GetTreeNodeElement(node, recurse: true, ref lastID));
			}
		}
		return fullMetaGraph = element;
	}

	public HierarchyTree.Element GetNestedMetaGraph()
	{
		if (nestedMetaGraph != null)
		{
			return nestedMetaGraph;
		}
		HierarchyTree.Element element = new HierarchyTree.Element(this);
		DigNestedGraphs(this, element);
		return nestedMetaGraph = element;
	}

	private static void DigNestedGraphs(Graph currentGraph, HierarchyTree.Element currentElement)
	{
		for (int i = 0; i < currentGraph.allNodes.Count; i++)
		{
			if (currentGraph.allNodes.get_Item(i) is IGraphAssignable graphAssignable && graphAssignable.subGraph != null)
			{
				DigNestedGraphs(graphAssignable.subGraph, currentElement.AddChild(new HierarchyTree.Element(graphAssignable)));
			}
		}
	}

	private static HierarchyTree.Element GetTreeNodeElement(Node node, bool recurse, ref int lastID)
	{
		HierarchyTree.Element element = CollectSubElements(node);
		for (int i = 0; i < node.outConnections.Count; i++)
		{
			HierarchyTree.Element element2 = CollectSubElements(node.outConnections.get_Item(i));
			element.AddChild(element2);
			if (recurse)
			{
				Node targetNode = node.outConnections.get_Item(i).targetNode;
				if (targetNode.ID > node.ID)
				{
					element2.AddChild(GetTreeNodeElement(targetNode, recurse, ref lastID));
				}
			}
		}
		lastID = node.ID;
		return element;
	}

	private static HierarchyTree.Element CollectSubElements(IGraphElement obj)
	{
		HierarchyTree.Element parentElement = null;
		Stack<HierarchyTree.Element> stack = new Stack<HierarchyTree.Element>();
		JSONSerializer.SerializeAndExecuteNoCycles(obj.GetType(), obj, (object o) =>
		{
			if (o is ISerializationCollectable)
			{
				HierarchyTree.Element element = new HierarchyTree.Element(o);
				if (stack.Count > 0)
				{
					stack.Peek().AddChild(element);
				}
				stack.Push(element);
			}
		}, (object o, fsData d) =>
		{
			if (o is ISerializationCollectable)
			{
				parentElement = stack.Pop();
			}
		});
		return parentElement;
	}

	public IGraphElement GetTaskParentElement(Task targetTask)
	{
		return GetFlatMetaGraph().FindReferenceElement(targetTask)?.GetFirstParentReferenceOfType<IGraphElement>();
	}

	public IGraphElement GetParameterParentElement(BBParameter targetParameter)
	{
		return GetFlatMetaGraph().FindReferenceElement(targetParameter)?.GetFirstParentReferenceOfType<IGraphElement>();
	}

	public static IEnumerable<Task> GetTasksInElement(IGraphElement target)
	{
		List<Task> result = new List<Task>();
		JSONSerializer.SerializeAndExecuteNoCycles(target.GetType(), target, (object o, fsData d) =>
		{
			if (o is Task)
			{
				result.Add((Task)o);
			}
		});
		return result;
	}

	public static IEnumerable<BBParameter> GetParametersInElement(IGraphElement target)
	{
		List<BBParameter> result = new List<BBParameter>();
		JSONSerializer.SerializeAndExecuteNoCycles(target.GetType(), target, (object o, fsData d) =>
		{
			if (o is BBParameter)
			{
				result.Add((BBParameter)o);
			}
		});
		return result;
	}

	public T AddNode<T>() where T : Node
	{
		return (T)AddNode(typeof(T));
	}

	public T AddNode<T>(Vector2 pos) where T : Node
	{
		return (T)AddNode(typeof(T), pos);
	}

	public Node AddNode(Type nodeType)
	{
		return AddNode(nodeType, new Vector2(0f, 0f));
	}

	public Node AddNode(Type nodeType, Vector2 pos)
	{
		if (!nodeType.RTIsSubclassOf(baseNodeType))
		{
			return null;
		}
		Node node = Node.Create(this, nodeType, pos);
		allNodes.Add(node);
		if (primeNode == null)
		{
			primeNode = node;
		}
		UpdateNodeIDs(alsoReorderList: false);
		return node;
	}

	public void RemoveNode(Node node, bool recordUndo = true, bool force = false)
	{
		if ((!force && node.GetType().RTIsDefined<ProtectedSingletonAttribute>(inherited: true) && allNodes.Where((Node n) => n.GetType() == node.GetType()).Count() == 1) || !allNodes.Contains(node))
		{
			return;
		}
		if (!Application.isPlaying && isTree && node.inConnections.Count == 1 && node.outConnections.Count == 1)
		{
			Node targetNode = node.outConnections.get_Item(0).targetNode;
			if (targetNode != node.inConnections.get_Item(0).sourceNode)
			{
				RemoveConnection(node.outConnections.get_Item(0));
				node.inConnections.get_Item(0).SetTargetNode(targetNode);
			}
		}
		node.OnDestroy();
		int count = node.inConnections.Count;
		while (count-- > 0)
		{
			RemoveConnection(node.inConnections.get_Item(count));
		}
		int count2 = node.outConnections.Count;
		while (count2-- > 0)
		{
			RemoveConnection(node.outConnections.get_Item(count2));
		}
		allNodes.Remove(node);
		if (node == primeNode)
		{
			primeNode = GetNodeWithID(primeNode.ID + 1);
		}
		UpdateNodeIDs(alsoReorderList: false);
	}

	public Connection ConnectNodes(Node sourceNode, Node targetNode, int sourceIndex = -1, int targetIndex = -1)
	{
		if (!Node.IsNewConnectionAllowed(sourceNode, targetNode))
		{
			return null;
		}
		Connection result = Connection.Create(sourceNode, targetNode, sourceIndex, targetIndex);
		UpdateNodeIDs(alsoReorderList: false);
		return result;
	}

	public void RemoveConnection(Connection connection, bool recordUndo = true)
	{
		if (Application.isPlaying)
		{
			connection.Reset();
		}
		connection.OnDestroy();
		connection.sourceNode.OnChildDisconnected(connection.sourceNode.outConnections.IndexOf(connection));
		connection.targetNode.OnParentDisconnected(connection.targetNode.inConnections.IndexOf(connection));
		connection.sourceNode.outConnections.Remove(connection);
		connection.targetNode.inConnections.Remove(connection);
		UpdateNodeIDs(alsoReorderList: false);
	}

	public static List<Node> CloneNodes(List<Node> originalNodes, Graph targetGraph = null, Vector2 originPosition = default(Vector2))
	{
		if (targetGraph != null && originalNodes.Any((Node n) => !n.GetType().IsSubclassOf(targetGraph.baseNodeType)))
		{
			return null;
		}
		List<Node> list = new List<Node>();
		Dictionary<Connection, KeyValuePair<int, int>> dictionary = new Dictionary<Connection, KeyValuePair<int, int>>();
		foreach (Node originalNode in originalNodes)
		{
			Node item = ((targetGraph != null) ? originalNode.Duplicate(targetGraph) : JSONSerializer.Clone(originalNode));
			list.Add(item);
			foreach (Connection outConnection in originalNode.outConnections)
			{
				int key = originalNodes.IndexOf(outConnection.sourceNode);
				int value = originalNodes.IndexOf(outConnection.targetNode);
				dictionary.set_Item(outConnection, new KeyValuePair<int, int>(key, value));
			}
		}
		foreach (KeyValuePair<Connection, KeyValuePair<int, int>> item2 in dictionary)
		{
			if (item2.Value.Value != -1)
			{
				Node newSource = list.get_Item(item2.Value.Key);
				Node newTarget = list.get_Item(item2.Value.Value);
				item2.Key.Duplicate(newSource, newTarget);
			}
		}
		if (originPosition != default(Vector2) && list.Count > 0)
		{
			if (list.Count == 1)
			{
				list.get_Item(0).position = originPosition;
			}
			else
			{
				Vector2 vector = list.get_Item(0).position - originPosition;
				list.get_Item(0).position = originPosition;
				for (int num = 1; num < list.Count; num++)
				{
					list.get_Item(num).position -= vector;
				}
			}
		}
		if (targetGraph != null)
		{
			for (int num2 = 0; num2 < list.Count; num2++)
			{
				list.get_Item(num2).Validate(targetGraph);
			}
		}
		return list;
	}

	public void ClearGraph()
	{
		canvasGroups = null;
		Node[] array = allNodes.ToArray();
		foreach (Node node in array)
		{
			RemoveNode(node);
		}
	}

	public void ClearGraphJson()
	{
	}

	internal void ClearForPool()
	{
		ClearNestedInstances();
		isRunning = false;
		isPaused = false;
		hasInitialized = false;
		_haltSerialization = false;
		haltForUndo = false;
		elapsedTime = 0f;
		Rid = 0;
		agent = null;
		entity = null;
		unitId = 0uL;
		_graphTarget = null;
		m_Component = null;
		onFinish = null;
		ClearGraphAllInternalEvent();
		m_configId = 0;
		deltaTime = 0f;
		lastUpdateFrame = 0;
		flatMetaGraph = null;
		fullMetaGraph = null;
		nestedMetaGraph = null;
		_externalSerializationFile = null;
		parentBlackboard = null;
		parentGraph = null;
		delayedInitCalls = null;
		_graphSource = new GraphSource();
		_objectReferences = null;
		m_JsonKey = string.Empty;
		_serializedGraph = string.Empty;
		_templateFSData = default;
		ClearPendingMaterializeState();
		OnReturnToPool();
	}

	protected virtual void OnReturnToPool()
	{
	}

	internal void ClearNestedInstances()
	{
		foreach (Node allNode in allNodes)
		{
			if (!(allNode is IGraphAssignable graphAssignable) || (allNode is MacroNodeWrapper && graphAssignable.currentInstance == null))
			{
				continue;
			}
			Dictionary<Graph, Graph> instances = graphAssignable.instances;
			if (instances == null)
			{
				continue;
			}
			if (allNode is MacroNodeWrapper)
			{
				graphAssignable.currentInstance = null;
				continue;
			}
			foreach (KeyValuePair<Graph, Graph> item in instances)
			{
				graphAssignable.subGraph = item.Key;
			}
			graphAssignable.currentInstance = null;
			instances.Clear();
		}
	}

	public void SetSendEventComponent(IGraphSendEventComponent component)
	{
		m_Component = component;
	}

	public void RegisterGraphSendEvent(EGraphSendEventType eventEnum, IEventDispatcher<EGraphSendEventType>.Listener listener)
	{
		m_Component?.GraphRegister(eventEnum, listener);
	}

	public void UnRegisterGraphSendEvent(EGraphSendEventType eventEnum, IEventDispatcher<EGraphSendEventType>.Listener listener)
	{
		m_Component?.GraphUnRegister(eventEnum, listener);
	}

	public void GraphDispatch(EGraphSendEventType eventType, VarList varList = null)
	{
		m_Component?.GraphDispatch(eventType, varList);
	}

	public void RegisterGraphInternalEvent(Action<IInternalEvent> callback)
	{
		m_graphInternalEvent.Register(callback);
	}

	public void UnRegisterGraphInternalEvent(Action<IInternalEvent> callback)
	{
		m_graphInternalEvent.UnRegister(callback);
	}

	public void SendGraphInternalEvent(IInternalEvent data)
	{
		m_graphInternalEvent.SendMessage(data);
	}

	private void ClearGraphAllInternalEvent()
	{
		m_graphInternalEvent.Clear();
	}
}
