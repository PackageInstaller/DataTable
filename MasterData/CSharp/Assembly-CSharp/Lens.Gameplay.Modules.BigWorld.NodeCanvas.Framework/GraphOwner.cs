using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Serialization;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Serialization.FullSerializer;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Services;
using Lens.Gameplay.Modules.BigWorld.MoveSystem;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework.Internal;
using UnityEngine;
using UnityEngine.Serialization;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

public abstract class GraphOwner : MonoBehaviour, ISerializationCallbackReceiver
{
	public struct AzurGraphOwnerData
	{
		public int rid;

		public int configId;
	}

	public enum EnableAction
	{
		EnableBehaviour,
		DoNothing
	}

	public enum DisableAction
	{
		DisableBehaviour,
		PauseBehaviour,
		DoNothing
	}

	public enum FirstActivation
	{
		OnEnable,
		OnStart,
		Async
	}

	private SerializationPair[] _serializedExposedParameters;

	[SerializeField]
	[FormerlySerializedAs("boundGraphSerialization")]
	private string _boundGraphSerialization;

	[SerializeField]
	[FormerlySerializedAs("boundGraphObjectReferences")]
	private List<UnityEngine.Object> _boundGraphObjectReferences;

	[SerializeField]
	private GraphSource _boundGraphSource = new GraphSource();

	[SerializeField]
	[FormerlySerializedAs("firstActivation")]
	[Tooltip("When the graph will first activate. Async mode will load the graph on a separate thread (thus no spikes), but the graph will activate a few frames later.")]
	private FirstActivation _firstActivation;

	[SerializeField]
	[FormerlySerializedAs("enableAction")]
	[Tooltip("What will happen when the GraphOwner is enabled")]
	private EnableAction _enableAction;

	[SerializeField]
	[FormerlySerializedAs("disableAction")]
	[Tooltip("What will happen when the GraphOwner is disabled")]
	private DisableAction _disableAction;

	[SerializeField]
	[Tooltip("If enabled, bound graph prefab overrides in instances will not be possible")]
	private bool _lockBoundGraphPrefabOverrides = true;

	[SerializeField]
	[Tooltip("If enabled, all subgraphs will be pre-initialized in Awake along with the root graph, but this may have a loading performance cost")]
	private bool _preInitializeSubGraphs;

	[SerializeField]
	[Tooltip("Specify when (if) the behaviour is updated. Changes to this only work when the behaviour starts, or re-starts")]
	private Graph.UpdateMode _updateMode;

	private Dictionary<Graph, Graph> instances = new Dictionary<Graph, Graph>();

	public AzurGraphOwnerData azurGraphOwnerData;

	private bool trigger;

	public List<ExposedParameter> exposedParameters { get; set; }

	public abstract Graph graph { get; set; }

	public abstract IBlackboard blackboard { get; set; }

	public abstract Type graphType { get; }

	public AliveEntity entity
	{
		get
		{
			if (entityHandle == null || entityHandle.entity == null)
			{
				return null;
			}
			return entityHandle.entity as AliveEntity;
		}
	}

	public EntityHandle entityHandle { get; set; }

	public ulong unitId { get; private set; }

	public Action<int> onGraphDeserializeCallback { get; set; }

	public Action<int> onInitSuccessCallback { get; set; }

	public IGraphTarget graphTarget { get; set; }

	public bool initialized { get; private set; }

	public bool enableCalled { get; private set; }

	public bool startCalled { get; private set; }

	public GraphSource boundGraphSource
	{
		get
		{
			return _boundGraphSource;
		}
		private set
		{
			_boundGraphSource = value;
		}
	}

	public string boundGraphSerialization
	{
		get
		{
			return _boundGraphSerialization;
		}
		private set
		{
			_boundGraphSerialization = value;
		}
	}

	public List<UnityEngine.Object> boundGraphObjectReferences
	{
		get
		{
			return _boundGraphObjectReferences;
		}
		private set
		{
			_boundGraphObjectReferences = value;
		}
	}

	public bool lockBoundGraphPrefabOverrides
	{
		get
		{
			if (_lockBoundGraphPrefabOverrides)
			{
				return graphIsBound;
			}
			return false;
		}
		set
		{
			_lockBoundGraphPrefabOverrides = value;
		}
	}

	public bool preInitializeSubGraphs
	{
		get
		{
			return _preInitializeSubGraphs;
		}
		set
		{
			_preInitializeSubGraphs = value;
		}
	}

	public FirstActivation firstActivation
	{
		get
		{
			return _firstActivation;
		}
		set
		{
			_firstActivation = value;
		}
	}

	public EnableAction enableAction
	{
		get
		{
			return _enableAction;
		}
		set
		{
			_enableAction = value;
		}
	}

	public DisableAction disableAction
	{
		get
		{
			return _disableAction;
		}
		set
		{
			_disableAction = value;
		}
	}

	public Graph.UpdateMode updateMode
	{
		get
		{
			return _updateMode;
		}
		set
		{
			_updateMode = value;
		}
	}

	public bool graphIsBound => !string.IsNullOrEmpty(boundGraphSerialization);

	public bool isRunning
	{
		get
		{
			if (!(graph != null))
			{
				return false;
			}
			return graph.isRunning;
		}
	}

	public bool isPaused
	{
		get
		{
			if (!(graph != null))
			{
				return false;
			}
			return graph.isPaused;
		}
	}

	public float elapsedTime
	{
		get
		{
			if (!(graph != null))
			{
				return 0f;
			}
			return graph.elapsedTime;
		}
	}

	public static event Action<GraphOwner> onOwnerBehaviourStateChange;

	public event Action onMonoBehaviourStart;

	void ISerializationCallbackReceiver.OnBeforeSerialize()
	{
	}

	void ISerializationCallbackReceiver.OnAfterDeserialize()
	{
		if (exposedParameters == null)
		{
			exposedParameters = new List<ExposedParameter>();
		}
	}

	public void SetUnitId(ulong id)
	{
		unitId = id;
	}

	public void OnReset()
	{
		graphTarget = null;
		initialized = false;
		azurGraphOwnerData = default;
	}

	protected Graph GetInstance(Graph originalGraph)
	{
		if (originalGraph == null)
		{
			return null;
		}
		if (!Application.isPlaying)
		{
			return originalGraph;
		}
		if (instances.ContainsValue(originalGraph))
		{
			return originalGraph;
		}
		if (!instances.TryGetValue(originalGraph, out var value))
		{
			value = Graph.Clone(originalGraph, null);
			instances.set_Item(originalGraph, value);
			MJLog.LogError("严重泄露，不能走clone ", ELogModule.Graph);
		}
		return value;
	}

	public Graph GetOriginalGraph(Graph graphInstance)
	{
		if (graphInstance == null)
		{
			return null;
		}
		foreach (KeyValuePair<Graph, Graph> instance in instances)
		{
			if (instance.Value == graphInstance)
			{
				return instance.Key;
			}
		}
		return null;
	}

	public Graph MakeRuntimeGraphInstance()
	{
		return graph = GetInstance(graph);
	}

	public void StartBehaviour()
	{
		StartBehaviour(updateMode);
	}

	public void StartBehaviour(Action<bool> callback)
	{
		StartBehaviour(updateMode, callback);
	}

	public void StartBehaviour(Graph.UpdateMode updateMode, Action<bool> callback = null)
	{
		graph = GetInstance(graph);
		if (graph != null)
		{
			graph.StartGraph(this, blackboard, updateMode, callback);
			onOwnerBehaviourStateChange?.Invoke(this);
		}
	}

	public void PauseBehaviour()
	{
		if (graph != null)
		{
			graph.Pause();
			onOwnerBehaviourStateChange?.Invoke(this);
		}
	}

	public void StopBehaviour(bool success = true)
	{
		if (graph != null)
		{
			graph.Stop(success);
			onOwnerBehaviourStateChange?.Invoke(this);
		}
	}

	public void UpdateBehaviour()
	{
		if (trigger)
		{
			graph?.UpdateGraph();
		}
	}

	public void UpdateBehaviour(float deltaTime)
	{
		if (trigger)
		{
			graph?.UpdateGraph(deltaTime);
		}
	}

	public void RestartBehaviour()
	{
		StopBehaviour();
		StartBehaviour();
	}

	public void StopGraph()
	{
		trigger = false;
	}

	public void StartGraph()
	{
		trigger = true;
	}

	public void SendEvent(string eventName)
	{
		graph?.SendEvent(eventName, null, null);
	}

	public void SendEvent(string eventName, object value, object sender)
	{
		graph?.SendEvent(eventName, value, sender);
	}

	public void SendEvent<T>(string eventName, T eventValue, object sender)
	{
		graph?.SendEvent(eventName, eventValue, sender);
	}

	private ExposedParameter FindExposedParameter(string name)
	{
		if (exposedParameters != null)
		{
			for (int i = 0; i < exposedParameters.Count; i++)
			{
				ExposedParameter exposedParameter = exposedParameters.get_Item(i);
				if (exposedParameter.varRefBoxed != null && exposedParameter.varRefBoxed.name == name)
				{
					return exposedParameter;
				}
			}
		}
		return null;
	}

	public T GetExposedParameterValue<T>(string name)
	{
		ExposedParameter exposedParameter = FindExposedParameter(name);
		if (exposedParameter == null)
		{
			return default;
		}
		return (exposedParameter as ExposedParameter<T>).value;
	}

	public void SetExposedParameterValue<T>(string name, T value)
	{
		ExposedParameter exposedParameter = FindExposedParameter(name);
		if (exposedParameter == null)
		{
			if (typeof(T) == typeof(int))
			{
				Variable variable = graph.blackboard.GetVariable(name);
				exposedParameter = ((variable == null || !variable.varType.IsEnum || !(variable.varType == typeof(EWorldMoveSpeedType))) ? MakeNewExposedParameter<T>(name) : MakeNewExposedParameter<EWorldMoveSpeedType>(name));
			}
			else
			{
				exposedParameter = MakeNewExposedParameter<T>(name);
			}
		}
		if (exposedParameter == null)
		{
			return;
		}
		if (typeof(T) != exposedParameter.type)
		{
			if (typeof(T) == typeof(int) && exposedParameter.type.IsEnum && exposedParameter.type == typeof(EWorldMoveSpeedType) && value is EWorldMoveSpeedType value2)
			{
				(exposedParameter as ExposedParameter<EWorldMoveSpeedType>).value = value2;
			}
		}
		else
		{
			(exposedParameter as ExposedParameter<T>).value = value;
		}
	}

	public ExposedParameter MakeNewExposedParameter<T>(string name)
	{
		if (exposedParameters == null)
		{
			exposedParameters = new List<ExposedParameter>();
		}
		Variable<T> variable = graph.blackboard.GetVariable<T>(name);
		if (variable != null && variable.isExposedPublic && !variable.isPropertyBound)
		{
			ExposedParameter exposedParameter = ExposedParameter.CreateInstance(variable);
			exposedParameter.Bind(graph.blackboard);
			exposedParameters.Add(exposedParameter);
			return exposedParameter;
		}
		return null;
	}

	public void Initialize()
	{
		if (initialized || (this.graph == null && !graphIsBound))
		{
			return;
		}
		if (Macro.BATTLEMEMORY_OPT_VALUE)
		{
			ReleaseRuntimeGraphInstances();
		}
		else if (instances.Count > 0)
		{
			HashSet<Graph> hashSet = new HashSet<Graph>();
			foreach (Graph value in instances.Values)
			{
				if (value == null || !hashSet.Add(value))
				{
					continue;
				}
				foreach (Graph allInstancedNestedGraph in value.GetAllInstancedNestedGraphs())
				{
					if (allInstancedNestedGraph != null && hashSet.Add(allInstancedNestedGraph))
					{
						GraphShellPool.Return(allInstancedNestedGraph);
					}
				}
				GraphShellPool.Return(value);
			}
			instances.Clear();
		}
		Graph graph = GraphShellPool.Rent(graphType);
		string jsonKey = string.Empty;
		fsData templateFsData = default;
		GraphSource graphSource;
		string serializedJsonData;
		List<UnityEngine.Object> serializedReferencesData;
		if (graphIsBound)
		{
			graph.name = graphType.Name;
			graphSource = boundGraphSource;
			serializedJsonData = boundGraphSerialization;
			serializedReferencesData = boundGraphObjectReferences;
			instances.set_Item(graph, graph);
		}
		else
		{
			graph.name = this.graph.name;
			graphSource = this.graph.GetGraphSource();
			serializedJsonData = this.graph.GetSerializedJsonData();
			serializedReferencesData = this.graph.GetSerializedReferencesData();
			templateFsData = this.graph.GetTemplateFSData();
			jsonKey = this.graph.GetJsonKey();
			instances.set_Item(this.graph, graph);
		}
		this.graph = graph;
		this.graph.Rid = azurGraphOwnerData.rid;
		GraphLoadData data = new GraphLoadData
		{
			source = graphSource,
			json = serializedJsonData,
			references = serializedReferencesData,
			agent = this,
			parentBlackboard = blackboard,
			preInitializeSubGraphs = preInitializeSubGraphs,
			configId = azurGraphOwnerData.configId,
			jsonKey = jsonKey,
			templateFsData = templateFsData
		};
		if (firstActivation == FirstActivation.Async)
		{
			Graph initializingGraph = this.graph;
			int initializingRid = azurGraphOwnerData.rid;
			int initializingGeneration = initializingGraph.ShellGeneration;
			this.graph.LoadOverwriteAsync(data, () =>
			{
				if (!(this.graph != initializingGraph) && azurGraphOwnerData.rid == initializingRid && initializingGraph.ShellGeneration == initializingGeneration)
				{
					BindExposedParameters();
					if (!isRunning && enableAction == EnableAction.EnableBehaviour && gameObject.activeInHierarchy && onInitSuccessCallback == null)
					{
						StartBehaviour();
						InvokeStartEvent();
						if (this.graph != initializingGraph || azurGraphOwnerData.rid != initializingRid || initializingGraph.ShellGeneration != initializingGeneration)
						{
							return;
						}
					}
					onGraphDeserializeCallback?.Invoke(initializingRid);
					if (!(this.graph != initializingGraph) && azurGraphOwnerData.rid == initializingRid && initializingGraph.ShellGeneration == initializingGeneration)
					{
						initialized = true;
						onInitSuccessCallback?.Invoke(azurGraphOwnerData.rid);
					}
				}
			});
		}
		else
		{
			this.graph.LoadOverwrite(data);
			BindExposedParameters();
			onGraphDeserializeCallback?.Invoke(azurGraphOwnerData.rid);
			initialized = true;
			onInitSuccessCallback?.Invoke(azurGraphOwnerData.rid);
		}
	}

	public void BindExposedParameters()
	{
		if (exposedParameters != null && graph != null)
		{
			for (int i = 0; i < exposedParameters.Count; i++)
			{
				exposedParameters.get_Item(i).Bind(graph.blackboard);
			}
		}
	}

	public void UnBindExposedParameters()
	{
		if (exposedParameters != null)
		{
			for (int i = 0; i < exposedParameters.Count; i++)
			{
				exposedParameters.get_Item(i).UnBind();
			}
		}
	}

	protected void OnEnable()
	{
		if ((firstActivation == FirstActivation.OnEnable || enableCalled) && (!isRunning || isPaused) && enableAction == EnableAction.EnableBehaviour)
		{
			StartBehaviour();
		}
		enableCalled = true;
	}

	protected void Start()
	{
		if (firstActivation == FirstActivation.OnStart && !isRunning && enableAction == EnableAction.EnableBehaviour)
		{
			StartBehaviour();
		}
		InvokeStartEvent();
		startCalled = true;
	}

	public void ManualStart()
	{
		StartBehaviour();
		InvokeStartEvent();
		startCalled = true;
	}

	private void InvokeStartEvent()
	{
		if (onMonoBehaviourStart != null)
		{
			onMonoBehaviourStart();
			onMonoBehaviourStart = null;
		}
	}

	protected void OnDisable()
	{
		if (disableAction == DisableAction.DisableBehaviour)
		{
			StopBehaviour();
		}
		if (disableAction == DisableAction.PauseBehaviour)
		{
			PauseBehaviour();
		}
	}

	protected void OnDestroy()
	{
		InternalDestroy();
	}

	protected virtual void InternalDestroy()
	{
		if (Macro.BATTLEMEMORY_OPT_VALUE)
		{
			ReleaseRuntimeGraphInstances();
			return;
		}
		entityHandle = null;
		onGraphDeserializeCallback = null;
		onInitSuccessCallback = null;
		if (Threader.applicationIsPlaying)
		{
			StopBehaviour();
		}
		foreach (Graph value in instances.Values)
		{
			foreach (Graph allInstancedNestedGraph in value.GetAllInstancedNestedGraphs())
			{
				GraphShellPool.Return(allInstancedNestedGraph);
			}
			GraphShellPool.Return(value);
		}
	}

	public void ReleaseRuntimeGraphInstances()
	{
		if (Threader.applicationIsPlaying)
		{
			StopBehaviour();
		}
		UnBindExposedParameters();
		if (graph != null)
		{
			graph.SetSendEventComponent(null);
		}
		HashSet<Graph> hashSet = new HashSet<Graph>();
		foreach (Graph value in instances.Values)
		{
			if (value == null || !hashSet.Add(value))
			{
				continue;
			}
			foreach (Graph allInstancedNestedGraph in value.GetAllInstancedNestedGraphs())
			{
				if (allInstancedNestedGraph != null && hashSet.Add(allInstancedNestedGraph))
				{
					GraphShellPool.Return(allInstancedNestedGraph);
				}
			}
			GraphShellPool.Return(value);
		}
		instances.Clear();
		graph = null;
		blackboard = null;
		entityHandle = null;
		onGraphDeserializeCallback = null;
		onInitSuccessCallback = null;
	}

	public void ClearGraphJson()
	{
	}
}
public abstract class GraphOwner<T> : GraphOwner where T : Graph
{
	[SerializeField]
	private T _graph;

	[SerializeField]
	private UnityEngine.Object _blackboard;

	public sealed override Graph graph
	{
		get
		{
			return _graph;
		}
		set
		{
			_graph = (T)value;
		}
	}

	public T behaviour
	{
		get
		{
			return (T)graph;
		}
		set
		{
			graph = value;
		}
	}

	public sealed override IBlackboard blackboard
	{
		get
		{
			if (!(_blackboard != null))
			{
				return null;
			}
			return _blackboard as IBlackboard;
		}
		set
		{
			if (_blackboard != value)
			{
				_blackboard = (UnityEngine.Object)value;
				graph?.UpdateReferences(this, value);
			}
		}
	}

	public sealed override Type graphType => typeof(T);

	public void StartBehaviour(T newGraph)
	{
		StartBehaviour(newGraph, updateMode);
	}

	public void StartBehaviour(T newGraph, Action<bool> callback)
	{
		StartBehaviour(newGraph, updateMode, callback);
	}

	public void StartBehaviour(T newGraph, Graph.UpdateMode updateMode, Action<bool> callback = null)
	{
		SwitchBehaviour(newGraph, updateMode, callback);
	}

	public void SwitchBehaviour(T newGraph)
	{
		SwitchBehaviour(newGraph, updateMode);
	}

	public void SwitchBehaviour(T newGraph, Action<bool> callback)
	{
		SwitchBehaviour(newGraph, updateMode, callback);
	}

	public void SwitchBehaviour(T newGraph, Graph.UpdateMode updateMode, Action<bool> callback = null)
	{
		StopBehaviour();
		graph = newGraph;
		StartBehaviour(updateMode, callback);
	}

	protected override void InternalDestroy()
	{
		_graph = null;
		_blackboard = null;
		base.InternalDestroy();
	}
}
