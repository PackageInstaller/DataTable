using System;
using System.Collections.Generic;
using Azur.Gameplay.CommonAction;
using Azur.Gameplay.Config;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.WorldGraph.AzurGraph;
using Cysharp.Text;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;
using YooAsset;

namespace Azur.Gameplay.WorldGraph;

public abstract class AzurGraphOwnerBase : IAzurGraphOwner, IClass
{
	public enum EAzurGraphOwnerStatus
	{
		None,
		Init,
		DeserializeEnd,
		InitEnd,
		Start,
		Running,
		Stop,
		Pause,
		Resume,
		Destroy
	}

	protected Dictionary<EOperateType, IGraphOperateComponent> m_ComponentDict = new Dictionary<EOperateType, IGraphOperateComponent>();

	private GraphManager m_GraphManager;

	private int m_ConfigId;

	private Action<bool> m_OnGraphFinishCallback;

	private Action m_OnGraphStopCallback;

	private Action m_OnGraphInitSuccessCallback;

	private Action m_OnGraphDeserializeCallback;

	private EntityHandle m_AttachEntity;

	private int m_AzurGraphId;

	private int m_AzurGraphOwnerId;

	private bool m_IsInit;

	private EAzurGraphOwnerStatus m_Status;

	private ulong m_UnitId;

	private CommonBlackBoard m_ValueCacheBlackBoard;

	private IPropertyVariable m_PropertyVariable;

	private bool m_IsLoading;

	private LoadPriority m_GraphLoadPriority = LoadPriority.High;

	private GraphOwner.FirstActivation m_FirstActivation = GraphOwner.FirstActivation.Async;

	private bool m_AsyncLoad = true;

	private EAzurGraphOwnerType m_GraphType;

	private bool m_Task231002FirstTickPending;

	private string m_UpdateStr;

	public uint objIndex { get; set; }

	public int version { get; set; }

	protected IPropertyVariable GetPropertyVariable
	{
		get
		{
			if (m_AttachEntity != null)
			{
				WorldEntity entity = m_AttachEntity.GetEntity<WorldEntity>();
				if (entity != null && entity.worldData != null && entity.worldData.PropertyVariable != null)
				{
					return entity.worldData.PropertyVariable;
				}
			}
			if (m_PropertyVariable != null)
			{
				return m_PropertyVariable;
			}
			return null;
		}
	}

	protected int GetAzurGraphOwnerId()
	{
		return m_AzurGraphOwnerId;
	}

	protected int GetAzurGraphId()
	{
		return m_AzurGraphId;
	}

	protected GraphManager GetGraphManager()
	{
		return m_GraphManager;
	}

	protected int GetConfigId()
	{
		return m_ConfigId;
	}

	public IGraphOperateComponent GetComponent(EOperateType type)
	{
		if (m_ComponentDict == null)
		{
			return null;
		}
		if (!m_ComponentDict.ContainsKey(type))
		{
			return null;
		}
		return m_ComponentDict.get_Item(type);
	}

	public ulong GetUnitId()
	{
		return m_UnitId;
	}

	public GraphOwner GetGraphOwner()
	{
		return LoadGraphOwner();
	}

	public abstract bool CheckInitialized();

	protected virtual GraphOwner LoadGraphOwner()
	{
		return null;
	}

	private Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework.Graph GetGraph()
	{
		return OnGetGraph();
	}

	protected virtual Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework.Graph OnGetGraph()
	{
		return null;
	}

	public EAzurGraphOwnerType GetOwnerType()
	{
		return OnGetOwnerType();
	}

	protected abstract EAzurGraphOwnerType OnGetOwnerType();

	public EntityHandle GetAttachEntity()
	{
		return m_AttachEntity;
	}

	protected IAzurGraph GetAzurGraph()
	{
		if (m_GraphManager.GetAzurGraph(m_AzurGraphId, out var azurGraph))
		{
			return azurGraph;
		}
		return null;
	}

	public void CreateGraphOwner(AzurGraphOwnerCreateDataBase paramData)
	{
		m_Status = EAzurGraphOwnerStatus.Init;
		m_ValueCacheBlackBoard = PoolManager.Instance.FastGet<CommonBlackBoard>();
		ObtainCreateData(paramData);
		m_GraphType = paramData.GetGraphType();
		InitComponent();
		OnLoadConfig();
		CreateAzurGraph();
		LoadGraphAssets();
	}

	private void CreateAzurGraph()
	{
		AzurGraphCreateDataBase azurGraphCreateData = GetAzurGraphCreateData();
		if (azurGraphCreateData != null)
		{
			azurGraphCreateData.SetGraphLoadPriority(m_GraphLoadPriority);
			azurGraphCreateData.SetAsyncLoad(m_AsyncLoad);
			m_GraphManager.GetAzurGraph(azurGraphCreateData, out m_AzurGraphId);
			RecycleAzurGraphCreateData(azurGraphCreateData);
		}
	}

	private void InitComponent()
	{
		PlayAnimationComponent playAnimationComponent = ClassManager.Get<PlayAnimationComponent>();
		playAnimationComponent.Init(null);
		m_ComponentDict.Add(EOperateType.GraphAnim, playAnimationComponent);
		OperateVariableComponent operateVariableComponent = ClassManager.Get<OperateVariableComponent>();
		GraphOwnerInitVariableData graphOwnerInitVariableData = PoolManager.Instance.FastGet<GraphOwnerInitVariableData>();
		graphOwnerInitVariableData.propertyVariable = GetPropertyVariable;
		operateVariableComponent.Init(graphOwnerInitVariableData);
		m_ComponentDict.Add(EOperateType.GraphVariable, operateVariableComponent);
		graphOwnerInitVariableData.OnReset();
		PoolManager.Instance.FastRecycle(graphOwnerInitVariableData);
		SendEventComponent sendEventComponent = ClassManager.Get<SendEventComponent>();
		SendEventComponentInitData sendEventComponentInitData = PoolManager.Instance.FastGet<SendEventComponentInitData>();
		sendEventComponentInitData.rid = m_AzurGraphOwnerId;
		sendEventComponent.Init(sendEventComponentInitData);
		m_ComponentDict.Add(EOperateType.GraphSendEvent, sendEventComponent);
		sendEventComponentInitData.OnReset();
		PoolManager.Instance.FastRecycle(sendEventComponentInitData);
		OnInitComponent();
	}

	protected virtual void OnInitComponent()
	{
	}

	private void ObtainCreateData(AzurGraphOwnerCreateDataBase data)
	{
		m_AttachEntity = data.entityEntity;
		m_ConfigId = data.GetConfigId;
		m_OnGraphFinishCallback = data.finishCallback;
		m_OnGraphStopCallback = data.stopCallback;
		m_OnGraphInitSuccessCallback = data.initSuccessCallback;
		m_OnGraphDeserializeCallback = data.deserializeCallback;
		m_GraphManager = data.azurGraphManager;
		m_AzurGraphOwnerId = data.Id;
		m_PropertyVariable = data.propertyVariable;
		m_GraphLoadPriority = data.graphLoadPriority;
		m_FirstActivation = data.firstActivation;
		m_AsyncLoad = data.asyncLoad;
		OnObtainCreateData(data);
	}

	protected virtual void OnObtainCreateData(AzurGraphOwnerCreateDataBase data)
	{
	}

	protected virtual void OnLoadConfig()
	{
	}

	protected virtual AzurGraphCreateDataBase GetAzurGraphCreateData()
	{
		return null;
	}

	protected virtual void RecycleAzurGraphCreateData(AzurGraphCreateDataBase graphData)
	{
	}

	private void LoadGraphAssets()
	{
		GetAzurGraph()?.LoadGraphAsync((Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework.Graph graph) =>
		{
			GraphOwner graphOwner = LoadGraphOwner();
			if (graphOwner != null)
			{
				SetGraphOwnerInitParam(graphOwner, graph);
			}
			InitAzurGraphOwner();
		});
	}

	private bool SetGraphOwnerInitParam(GraphOwner graphOwner, Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework.Graph graph)
	{
		graphOwner.updateMode = Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework.Graph.UpdateMode.Manual;
		graphOwner.graph = graph;
		graphOwner.firstActivation = m_FirstActivation;
		graphOwner.enableAction = GraphOwner.EnableAction.DoNothing;
		graphOwner.disableAction = GraphOwner.DisableAction.DoNothing;
		graphOwner.azurGraphOwnerData.rid = m_AzurGraphOwnerId;
		graphOwner.azurGraphOwnerData.configId = m_ConfigId;
		graphOwner.onGraphDeserializeCallback = GraphDeserialize;
		graphOwner.onInitSuccessCallback = GraphInitSuccess;
		return OnSetGraphOwnerInitParam();
	}

	protected virtual bool OnSetGraphOwnerInitParam()
	{
		return true;
	}

	private void GraphDeserialize(int azurGraphOwnerId)
	{
		m_Status = EAzurGraphOwnerStatus.DeserializeEnd;
		BindBBVariable();
		OnGraphDeserialize(azurGraphOwnerId);
		SetCacheExposedParameter();
		m_OnGraphDeserializeCallback?.Invoke();
	}

	protected virtual void OnGraphDeserialize(int azurGraphOwnerId)
	{
	}

	private void GraphInitSuccess(int azurGraphOwnerId)
	{
		m_Status = EAzurGraphOwnerStatus.InitEnd;
		BindGraphSendComponent();
		OnGraphInitSuccess(azurGraphOwnerId);
		m_OnGraphInitSuccessCallback?.Invoke();
		m_IsInit = true;
		if (GetComponent(EOperateType.GraphSendEvent) is IGraphSendEventComponent graphSendEventComponent)
		{
			graphSendEventComponent.GraphDispatch(EGraphSendEventType.OnInit);
		}
		GetGraphOwner()?.ClearGraphJson();
		ReleaseGraph();
	}

	protected void ReleaseGraph()
	{
		m_GraphManager.ReleaseGraph(m_AzurGraphId);
		m_AzurGraphId = 0;
	}

	protected virtual void OnGraphInitSuccess(int azurGraphOwnerId)
	{
	}

	private void InitAzurGraphOwner()
	{
		OnInitAzurGraphOwner();
		if (!(GetGraphOwner() == null))
		{
			GetGraphOwner().Initialize();
		}
	}

	protected virtual void OnInitAzurGraphOwner()
	{
	}

	public void Start()
	{
		m_Task231002FirstTickPending = m_ConfigId == 103027;
		m_Status = EAzurGraphOwnerStatus.Start;
		OnStart();
		if (!(GetGraphOwner() == null))
		{
			GetGraphOwner().StartBehaviour(m_OnGraphFinishCallback);
			GetGraphOwner().StartGraph();
			if (GetComponent(EOperateType.GraphSendEvent) is IGraphSendEventComponent graphSendEventComponent)
			{
				graphSendEventComponent.GraphDispatch(EGraphSendEventType.OnStart);
			}
			m_Status = EAzurGraphOwnerStatus.Running;
			LogTask231002GraphEvent("StartReturned");
		}
	}

	private void LogTask231002GraphEvent(string phase, float deltaTime = -1f)
	{
		if (m_ConfigId == 103027)
		{
			GetGraphOwner();
		}
	}

	protected virtual void OnStart()
	{
	}

	public void Update(float deltaTime)
	{
		GraphOwner graphOwner = GetGraphOwner();
		if (!(graphOwner == null) && graphOwner.isRunning)
		{
			OnUpdate(deltaTime);
			if (string.IsNullOrEmpty(m_UpdateStr))
			{
				m_UpdateStr = ZString.Format("AzurGraphOwner.update name:{0} type:{1} entityId：{2}", m_ConfigId, m_GraphType, m_AttachEntity?.entity?.data?.entityId);
			}
			graphOwner.UpdateBehaviour(deltaTime);
			if (m_Task231002FirstTickPending)
			{
				m_Task231002FirstTickPending = false;
				LogTask231002GraphEvent("FirstTickReturned", deltaTime);
			}
		}
	}

	protected virtual void OnUpdate(float deltaTime)
	{
	}

	public void Stop()
	{
		if (m_Status != EAzurGraphOwnerStatus.None && m_Status != EAzurGraphOwnerStatus.Stop)
		{
			LogTask231002GraphEvent("StopRequested");
		}
		m_Task231002FirstTickPending = false;
		if (m_Status == EAzurGraphOwnerStatus.None)
		{
			return;
		}
		m_Status = EAzurGraphOwnerStatus.Stop;
		if (GetComponent(EOperateType.GraphSendEvent) is IGraphSendEventComponent graphSendEventComponent)
		{
			graphSendEventComponent.GraphDispatch(EGraphSendEventType.OnStop);
		}
		if (m_ValueCacheBlackBoard != null)
		{
			m_ValueCacheBlackBoard.OnReset();
			PoolManager.Instance.FastRecycle(m_ValueCacheBlackBoard);
			m_ValueCacheBlackBoard = null;
		}
		GraphOwner graphOwner = GetGraphOwner();
		if (Macro.BATTLEMEMORY_OPT_VALUE)
		{
			if (graphOwner != null)
			{
				graphOwner.StopBehaviour();
				graphOwner.StopGraph();
				UnBindBBVariable();
				graphOwner.UnBindExposedParameters();
				graphOwner.graph?.SetSendEventComponent(null);
				CloseAnim();
				graphOwner.ReleaseRuntimeGraphInstances();
				graphOwner.graph = null;
				if (graphOwner.exposedParameters != null)
				{
					graphOwner.exposedParameters.Clear();
				}
			}
			CloseComponent();
		}
		else
		{
			CloseComponent();
			if (graphOwner != null)
			{
				graphOwner.StopBehaviour();
				graphOwner.StopGraph();
				graphOwner.ReleaseRuntimeGraphInstances();
				if (graphOwner.exposedParameters != null)
				{
					graphOwner.exposedParameters.Clear();
				}
				UnBindBBVariable();
			}
			m_AzurGraphOwnerId = 0;
			CloseAnim();
		}
		m_GraphManager.ReleaseGraph(m_AzurGraphId);
		m_AzurGraphId = 0;
		m_IsInit = false;
		m_OnGraphStopCallback?.Invoke();
		m_OnGraphDeserializeCallback = null;
		m_OnGraphInitSuccessCallback = null;
		m_OnGraphFinishCallback = null;
		m_OnGraphStopCallback = null;
		if (graphOwner != null)
		{
			graphOwner.OnReset();
		}
		OnStop();
		m_Status = EAzurGraphOwnerStatus.None;
	}

	protected virtual void OnStop()
	{
	}

	public void Pause()
	{
		if (m_Status != EAzurGraphOwnerStatus.Pause)
		{
			LogTask231002GraphEvent("PauseRequested");
		}
		m_Status = EAzurGraphOwnerStatus.Pause;
		if (m_IsInit)
		{
			OnPause();
			GetGraphOwner().PauseBehaviour();
		}
	}

	protected virtual void OnPause()
	{
	}

	private void CloseComponent()
	{
		foreach (IGraphOperateComponent value in m_ComponentDict.Values)
		{
			ClassManager.Free(value);
		}
		m_ComponentDict.Clear();
	}

	protected virtual void OnCloseComponent()
	{
	}

	public void Resume()
	{
		if (m_Status != EAzurGraphOwnerStatus.Resume)
		{
			LogTask231002GraphEvent("ResumeRequested");
		}
		m_Status = EAzurGraphOwnerStatus.Resume;
		if (m_IsInit)
		{
			SetCacheExposedParameter();
			OnResume();
			GetGraphOwner().StartBehaviour();
		}
	}

	public EAzurGraphOwnerStatus GetStatus()
	{
		return m_Status;
	}

	public bool SetExposedParameterValue<T>(string key, T value)
	{
		switch (m_Status)
		{
		case EAzurGraphOwnerStatus.None:
			return false;
		case EAzurGraphOwnerStatus.Init:
		case EAzurGraphOwnerStatus.Pause:
			m_ValueCacheBlackBoard.SetValue(key, value);
			return true;
		case EAzurGraphOwnerStatus.DeserializeEnd:
		case EAzurGraphOwnerStatus.InitEnd:
		case EAzurGraphOwnerStatus.Start:
		case EAzurGraphOwnerStatus.Running:
		case EAzurGraphOwnerStatus.Resume:
			return SetGraphOwnerExposedParameterValue(key, value);
		case EAzurGraphOwnerStatus.Stop:
		case EAzurGraphOwnerStatus.Destroy:
			return false;
		default:
			return false;
		}
	}

	public bool GetExposedParameterValue<T>(string key, out T value)
	{
		value = default;
		switch (m_Status)
		{
		case EAzurGraphOwnerStatus.None:
			return false;
		case EAzurGraphOwnerStatus.Init:
		case EAzurGraphOwnerStatus.Pause:
			return m_ValueCacheBlackBoard.GetValue<T>(key, out value);
		case EAzurGraphOwnerStatus.DeserializeEnd:
		case EAzurGraphOwnerStatus.InitEnd:
		case EAzurGraphOwnerStatus.Start:
		case EAzurGraphOwnerStatus.Running:
		case EAzurGraphOwnerStatus.Resume:
			return GetGraphOwnerExposedParameterValue<T>(key, out value);
		case EAzurGraphOwnerStatus.Stop:
		case EAzurGraphOwnerStatus.Destroy:
			return false;
		default:
			return false;
		}
	}

	public int GetRid()
	{
		return m_AzurGraphOwnerId;
	}

	protected bool GetGraphOwnerExposedParameterValue<T>(string key, out T value)
	{
		value = default;
		if (GetGraphOwner() == null)
		{
			return false;
		}
		value = GetGraphOwner().GetExposedParameterValue<T>(key);
		return true;
	}

	protected bool SetGraphOwnerExposedParameterValue<T>(string key, T value)
	{
		if (GetGraphOwner() == null)
		{
			return false;
		}
		GetGraphOwner().SetExposedParameterValue(key, value);
		return true;
	}

	private void SetCacheExposedParameter()
	{
		if (m_ValueCacheBlackBoard == null || m_ValueCacheBlackBoard.GetKeyDict.Count == 0)
		{
			return;
		}
		List<KeyValuePair<string, string>> list = PoolManager.Instance.FastGet<List<KeyValuePair<string, string>>>();
		list.Clear();
		foreach (KeyValuePair<string, string> item in m_ValueCacheBlackBoard.GetKeyDict)
		{
			list.Add(item);
		}
		foreach (KeyValuePair<string, string> item2 in list)
		{
			if (SetCacheValue(item2.Key, item2.Value))
			{
				RemoveCacheValue(item2.Key, item2.Value);
			}
		}
		list.Clear();
		PoolManager.Instance.FastRecycle(list);
	}

	private bool SetCacheValue(string name, string typeName)
	{
		if (m_ValueCacheBlackBoard == null)
		{
			return false;
		}
		switch (typeName)
		{
		case "int32":
		{
			if (m_ValueCacheBlackBoard.GetIntValue(name, out var value2))
			{
				return SetGraphOwnerExposedParameterValue(name, value2);
			}
			break;
		}
		case "single":
		{
			if (m_ValueCacheBlackBoard.GetFloatValue(name, out var value6))
			{
				return SetGraphOwnerExposedParameterValue(name, value6);
			}
			break;
		}
		case "boolean":
		{
			if (m_ValueCacheBlackBoard.GetBoolValue(name, out var value8))
			{
				return SetGraphOwnerExposedParameterValue(name, value8);
			}
			break;
		}
		case "string":
		{
			if (m_ValueCacheBlackBoard.GetStringValue(name, out var value4))
			{
				return SetGraphOwnerExposedParameterValue(name, value4);
			}
			break;
		}
		case "vector3":
		{
			if (m_ValueCacheBlackBoard.GetVector3Value(name, out var value9))
			{
				return SetGraphOwnerExposedParameterValue(name, value9);
			}
			break;
		}
		case "list<int>":
		{
			if (m_ValueCacheBlackBoard.GetListIntValue(name, out var value7))
			{
				return SetGraphOwnerExposedParameterValue(name, value7);
			}
			break;
		}
		case "list<float>":
		{
			if (m_ValueCacheBlackBoard.GetListFloatValue(name, out var value5))
			{
				return SetGraphOwnerExposedParameterValue(name, value5);
			}
			break;
		}
		case "list<vector3>":
		{
			if (m_ValueCacheBlackBoard.GetListVector3Value(name, out var value3))
			{
				return SetGraphOwnerExposedParameterValue(name, value3);
			}
			break;
		}
		case "list<string>":
		{
			if (m_ValueCacheBlackBoard.GetListStringValue(name, out var value))
			{
				return SetGraphOwnerExposedParameterValue(name, value);
			}
			break;
		}
		}
		return false;
	}

	private void RemoveCacheValue(string name, string typeName)
	{
		if (m_ValueCacheBlackBoard != null)
		{
			switch (typeName)
			{
			case "int32":
				m_ValueCacheBlackBoard.RemoveValue<int>(name);
				break;
			case "single":
				m_ValueCacheBlackBoard.RemoveValue<float>(name);
				break;
			case "boolean":
				m_ValueCacheBlackBoard.RemoveValue<bool>(name);
				break;
			case "string":
				m_ValueCacheBlackBoard.RemoveValue<string>(name);
				break;
			case "vector3":
				m_ValueCacheBlackBoard.RemoveValue<Vector3>(name);
				break;
			case "list<int>":
				m_ValueCacheBlackBoard.RemoveValue<List<int>>(name);
				break;
			case "list<float>":
				m_ValueCacheBlackBoard.RemoveValue<List<float>>(name);
				break;
			case "list<vector3>":
				m_ValueCacheBlackBoard.RemoveValue<List<Vector3>>(name);
				break;
			case "list<string>":
				m_ValueCacheBlackBoard.RemoveValue<List<string>>(name);
				break;
			}
		}
	}

	protected virtual void OnResume()
	{
	}

	private void BindGraphSendComponent()
	{
		IGraphOperateComponent component = GetComponent(EOperateType.GraphSendEvent);
		if (component != null && component is IGraphSendEventComponent sendEventComponent)
		{
			GetGraph().SetSendEventComponent(sendEventComponent);
		}
	}

	private bool BindBBVariable()
	{
		IGraphOperateComponent component = GetComponent(EOperateType.GraphVariable);
		if (component == null)
		{
			return false;
		}
		GraphOwnerSetVariableData graphOwnerSetVariableData = PoolManager.Instance.FastGet<GraphOwnerSetVariableData>();
		graphOwnerSetVariableData.graphOwner = GetGraphOwner();
		graphOwnerSetVariableData.OperateVariableType = EGraphOwnerOperateVariableType.AddVariable;
		component.SetParam(graphOwnerSetVariableData);
		graphOwnerSetVariableData.OnReset();
		PoolManager.Instance.FastRecycle(graphOwnerSetVariableData);
		return true;
	}

	private bool UnBindBBVariable()
	{
		IGraphOperateComponent component = GetComponent(EOperateType.GraphVariable);
		if (component == null)
		{
			return false;
		}
		GraphOwnerSetVariableData graphOwnerSetVariableData = PoolManager.Instance.FastGet<GraphOwnerSetVariableData>();
		graphOwnerSetVariableData.graphOwner = GetGraphOwner();
		graphOwnerSetVariableData.OperateVariableType = EGraphOwnerOperateVariableType.RemoveVariable;
		component.SetParam(graphOwnerSetVariableData);
		graphOwnerSetVariableData.OnReset();
		PoolManager.Instance.FastRecycle(graphOwnerSetVariableData);
		return true;
	}

	private bool CloseAnim()
	{
		if (GetAttachEntity() == null)
		{
			return true;
		}
		IGraphOperateComponent component = GetComponent(EOperateType.GraphVariable);
		if (component == null)
		{
			return false;
		}
		GraphOwnerAnimClearParam graphOwnerAnimClearParam = PoolManager.Instance.FastGet<GraphOwnerAnimClearParam>();
		graphOwnerAnimClearParam.entityId = GetAttachEntity().entity.data.entityId;
		component.SetParam(graphOwnerAnimClearParam);
		graphOwnerAnimClearParam.OnReset();
		PoolManager.Instance.FastRecycle(graphOwnerAnimClearParam);
		return true;
	}

	public void OnReset()
	{
		Stop();
		OnClear();
		m_UpdateStr = string.Empty;
		m_Status = EAzurGraphOwnerStatus.Destroy;
	}

	protected virtual void OnClear()
	{
	}
}
