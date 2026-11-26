using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Condition;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.WorldElapse;
using Azur.Gameplay.WorldPlayable;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.BehaviourTrees;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;
using UnityEngine.Pool;
using YooAsset;

namespace Lens.Gameplay.Modules.Azur;

public class PlayableUnitNode : IClass
{
	public enum EUnitNodeInitState
	{
		Idle,
		LoadingPlayableConfig,
		PlayableConfigLoaded,
		Initializing,
		Finished
	}

	public enum EUnitNodeGraphInitState
	{
		Idle,
		Loading,
		Initializing,
		Finished
	}

	private struct CustomEventData(int toIndex, int eventId, PlayableObjectData objData)
	{
		public int toIndex = toIndex;

		public int eventId = eventId;

		public PlayableObjectData objData = objData;
	}

	internal struct OtherUnitCustomEventData(int eventId, PlayableObjectData objData)
	{
		public int eventId = eventId;

		public PlayableObjectData objData = objData;
	}

	private struct MonsterCreateAction
	{
		public int playableObjIndex;

		public Action createAction;
	}

	internal const string PLAYABLE_STOP_AOI_IGNORE_DELAY = "PLAYABLE_STOP_AOI_IGNORE_DELAY";

	public Dictionary<string, int> m_IntParams;

	public Dictionary<string, float> m_FloatParams;

	public Dictionary<string, bool> m_BoolParams;

	public Dictionary<string, string> m_StringParams;

	private bool m_BlueprintPreparing;

	private FlowScriptController m_Blueprint;

	private bool m_BevTreePreparing;

	private BehaviourTreeOwner m_AIBevTree;

	private bool m_BgmPlaying;

	private AudioSourceWrap m_PlayBgmWrap;

	private Action<int, PlayableObjectData> m_OnObjectComplete;

	private Action<int, int, PlayableObjectData> m_OnCustomEvent;

	private Action<int, PlayableObjectData> m_OnOtherUnitCustomEvent;

	private Queue<CustomEventData> m_CustomEventQueue;

	internal Queue<OtherUnitCustomEventData> m_OtherUnitCustomEventQueue;

	private List<INodeAsyncInitJob> m_ComponentNodeAsyncInitList;

	private Action<INodeAsyncInitJob> m_OnComponentNodeAsyncInitFinished;

	private bool m_NodeInitReadyToFinish;

	private AssetOperation m_PlayableCfgOperation;

	private AssetOperation m_FlowScriptOperation;

	private AssetOperation m_BevTreeOperation;

	private Action<AssetOperation> m_PlayableCfgLoadedCb;

	private Action<AssetOperation> m_FlowScriptLoadedCb;

	private Action<AssetOperation> m_BevTreeLoadedCb;

	private static int s_BattleWaveModePlayId;

	private Dictionary<int, List<ulong>> m_MonsterUUids;

	private HashSet<int> m_MonsterEnemyGroupIds;

	private bool m_IsWaitingMonsterUUids;

	private bool m_AllowRebuildMonsterGroup;

	private Queue<MonsterCreateAction> m_MonsterCreateActionQueue;

	private int m_LastEnterBattleIndex = -1;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public PlayableUnit unit { get; private set; }

	public Transform RootTrans { get; private set; }

	public GameObject RootObj { get; private set; }

	public IReadOnlyDictionary<string, int> intParams => m_IntParams;

	public IReadOnlyDictionary<string, float> floatParams => m_FloatParams;

	public IReadOnlyDictionary<string, bool> boolParams => m_BoolParams;

	public IReadOnlyDictionary<string, string> stringParams => m_StringParams;

	public int bluePrintId { get; private set; }

	public FlowScriptController blueprint => m_Blueprint;

	public int aiBevTreeId { get; private set; }

	public BehaviourTreeOwner aIBevTree => m_AIBevTree;

	public Dictionary<ECondType, IBaseCond> playableCondDic { get; private set; }

	public bool isPause { get; private set; }

	public EUnitNodeInitState initState { get; private set; }

	public EUnitNodeGraphInitState graphInitState { get; private set; }

	public bool isInitialized => initState == EUnitNodeInitState.Finished;

	public bool autoEnterBattleAfterAllEnemyCreated { get; set; }

	public bool allowRebuildMonsterGroup => m_AllowRebuildMonsterGroup;

	public event Action<PlayableUnit> OnPlayableStartEvent;

	public event Action<PlayableUnit> OnPlayableStopEvent;

	public event Action<PlayableUnit, int> OnPlayableSetStepEvent;

	public event Action<PlayableUnit, string> OnBlueprintParamChanged;

	public event Action<PlayableUnit, bool, EEntityHideSource> OnUnitSetVisibleEvent;

	public void OnReset()
	{
		Dispose();
	}

	internal void Dispose()
	{
		if (unit != null)
		{
			version++;
			unit.SetIgnoreAoi(ignore: false);
			EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.EPauseWorld, OnWorldEventPauseWorld);
			EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.EResumeWorld, OnWorldEventResumeWorld);
			UnregisterBattleStateChange();
			if (isPause)
			{
				m_Blueprint?.graph?.Resume();
				m_AIBevTree?.graph?.Resume();
			}
			m_PlayableCfgOperation.Dispose();
			m_PlayableCfgOperation = default;
			DisposeParams();
			DisposeGraph();
			ClearComponentNodeAsyncInit();
			unit.DestroyPlayableObjects();
			RequestDeleteMonsterUuids();
			ClearMonsterUuids();
			ClearBattleWaveData();
			isPause = false;
			graphInitState = EUnitNodeGraphInitState.Idle;
			initState = EUnitNodeInitState.Idle;
			m_OnObjectComplete = null;
			m_OnCustomEvent = null;
			m_CustomEventQueue = null;
			m_PlayableCfgLoadedCb = null;
			m_FlowScriptLoadedCb = null;
			m_BevTreeLoadedCb = null;
			m_OnComponentNodeAsyncInitFinished = null;
			m_NodeInitReadyToFinish = false;
			m_OnOtherUnitCustomEvent = null;
			m_OtherUnitCustomEventQueue = null;
			StopPlayableTypeDefinedBGM();
			m_BgmPlaying = false;
			m_PlayBgmWrap = default;
			OnPlayableStartEvent = null;
			OnPlayableStopEvent = null;
			OnPlayableSetStepEvent = null;
			OnBlueprintParamChanged = null;
			OnUnitSetVisibleEvent = null;
			UnityEngine.Object.Destroy(RootObj);
			RootTrans = null;
			RootObj = null;
			RemoveConditions();
			playableCondDic = null;
			unit.DoPlayableUnitComponentsOnNodeDispose();
			unit = null;
		}
	}

	public void OnCreate(PlayableUnit unit)
	{
		version++;
		initState = EUnitNodeInitState.Idle;
		graphInitState = EUnitNodeGraphInitState.Idle;
		RootObj = new GameObject(StringTool.Format("playable_{0}", unit.id));
		RootTrans = RootObj.transform;
		RootTrans.SetParent(AzurWorld.Instance.GetWorldNode("[Node-Playable]"));
		RootTrans.Reset();
		RootTrans.position = unit.Pos;
		playableCondDic = new Dictionary<ECondType, IBaseCond>();
		m_CustomEventQueue = new Queue<CustomEventData>();
		m_OtherUnitCustomEventQueue = new Queue<OtherUnitCustomEventData>();
		if (m_ComponentNodeAsyncInitList == null)
		{
			m_ComponentNodeAsyncInitList = new List<INodeAsyncInitJob>();
		}
		m_ComponentNodeAsyncInitList.Clear();
		m_OnComponentNodeAsyncInitFinished = OnComponentNodeAsyncInitFinished;
		m_NodeInitReadyToFinish = false;
		this.unit = unit;
		string address = StringTool.Format("Config/World/Playable/Item/playable_{0}.asset", unit.id);
		m_PlayableCfgLoadedCb = OnPlayableConfigLoaded;
		m_FlowScriptLoadedCb = OnFlowScriptLoaded;
		m_BevTreeLoadedCb = OnBevTreeLoaded;
		m_PlayableCfgOperation = AssetManager.Instance.LoadAssetAsync<PlayableConfig>(address, EAssetOperationModule.World, m_PlayableCfgLoadedCb, LoadPriority.High);
		SetInitState(EUnitNodeInitState.LoadingPlayableConfig);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.EPauseWorld, OnWorldEventPauseWorld);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.EResumeWorld, OnWorldEventResumeWorld);
	}

	private void OnPlayableConfigLoaded(AssetOperation operation)
	{
		PlayableConfig playableConfig = null;
		if (operation.Success)
		{
			playableConfig = operation.GetAsset<PlayableConfig>();
		}
		if (null == playableConfig)
		{
			SetInitState(EUnitNodeInitState.Finished);
			MJLog.LogError("玩法{0}加载PlayableConfig失败,无法加载对应玩法配置,跳过后续初始化过程!", unit.id, ELogModule.Playable);
			return;
		}
		SetInitState(EUnitNodeInitState.PlayableConfigLoaded);
		unit.CreatePlayableObjects(playableConfig);
		PrepareComponentNodeAsyncInit();
		unit.DoPlayableUnitComponentNodeStartInit(playableConfig);
		ParseParamsFromConfig(playableConfig);
		CreateGraph(playableConfig);
		SetInitState(EUnitNodeInitState.Initializing);
		m_NodeInitReadyToFinish = true;
		CheckAndSetInitFinished();
	}

	private void ParseParamsFromConfig(PlayableConfig configAsset)
	{
		if (!string.IsNullOrEmpty(configAsset.blueprintBoolParam))
		{
			if (m_BoolParams == null)
			{
				m_BoolParams = AzurCollectionPool<Dictionary<string, bool>, KeyValuePair<string, bool>>.Get();
			}
			m_BoolParams.Clear();
			List<KeyValuePair<string, bool>> listKT = AzurCollectionPool<List<KeyValuePair<string, bool>>, KeyValuePair<string, bool>>.Get();
			listKT.Clear();
			configAsset.blueprintBoolParam.ToKeyValueList(ref listKT);
			foreach (KeyValuePair<string, bool> item in listKT)
			{
				if (!string.IsNullOrEmpty(item.Key))
				{
					m_BoolParams.TryAdd(item.Key, item.Value);
				}
			}
			AzurCollectionPool<List<KeyValuePair<string, bool>>, KeyValuePair<string, bool>>.Release(listKT);
		}
		if (!string.IsNullOrEmpty(configAsset.blueprintStrParam))
		{
			if (m_StringParams == null)
			{
				m_StringParams = AzurCollectionPool<Dictionary<string, string>, KeyValuePair<string, string>>.Get();
			}
			m_StringParams.Clear();
			List<KeyValuePair<string, string>> listKT2 = AzurCollectionPool<List<KeyValuePair<string, string>>, KeyValuePair<string, string>>.Get();
			listKT2.Clear();
			configAsset.blueprintStrParam.ToKeyValueList(ref listKT2);
			foreach (KeyValuePair<string, string> item2 in listKT2)
			{
				if (!string.IsNullOrEmpty(item2.Key))
				{
					m_StringParams.TryAdd(item2.Key, item2.Value);
				}
			}
			AzurCollectionPool<List<KeyValuePair<string, string>>, KeyValuePair<string, string>>.Release(listKT2);
		}
		if (!string.IsNullOrEmpty(configAsset.blueprintIntParam))
		{
			if (m_IntParams == null)
			{
				m_IntParams = AzurCollectionPool<Dictionary<string, int>, KeyValuePair<string, int>>.Get();
			}
			m_IntParams.Clear();
			List<KeyValuePair<string, int>> listKT3 = AzurCollectionPool<List<KeyValuePair<string, int>>, KeyValuePair<string, int>>.Get();
			listKT3.Clear();
			configAsset.blueprintIntParam.ToKeyValueList(ref listKT3);
			foreach (KeyValuePair<string, int> item3 in listKT3)
			{
				if (!string.IsNullOrEmpty(item3.Key))
				{
					m_IntParams.TryAdd(item3.Key, item3.Value);
				}
			}
			AzurCollectionPool<List<KeyValuePair<string, int>>, KeyValuePair<string, int>>.Release(listKT3);
		}
		if (string.IsNullOrEmpty(configAsset.blueprintFloatParam))
		{
			return;
		}
		if (m_FloatParams == null)
		{
			m_FloatParams = AzurCollectionPool<Dictionary<string, float>, KeyValuePair<string, float>>.Get();
		}
		m_FloatParams.Clear();
		List<KeyValuePair<string, float>> listKT4 = AzurCollectionPool<List<KeyValuePair<string, float>>, KeyValuePair<string, float>>.Get();
		listKT4.Clear();
		configAsset.blueprintFloatParam.ToKeyValueList(ref listKT4);
		foreach (KeyValuePair<string, float> item4 in listKT4)
		{
			if (!string.IsNullOrEmpty(item4.Key))
			{
				m_FloatParams.TryAdd(item4.Key, item4.Value);
			}
		}
		AzurCollectionPool<List<KeyValuePair<string, float>>, KeyValuePair<string, float>>.Release(listKT4);
	}

	private void CreateGraph(PlayableConfig configAsset)
	{
		if ((object)configAsset == null)
		{
			return;
		}
		bluePrintId = configAsset.blueprintId;
		if (bluePrintId > 0)
		{
			TDWorldBlueprint data = TDBaseTable<TDWorldBlueprintTable, TDWorldBlueprint, int>.GetData(bluePrintId);
			string[] path = data.path;
			string text = ((path != null && path.Length != 0) ? data.path[0] : null);
			if (!string.IsNullOrEmpty(text))
			{
				m_BlueprintPreparing = true;
				SetGraphInitState(EUnitNodeGraphInitState.Loading);
				m_Blueprint = RootObj.GetOrAddComponent<FlowScriptController>();
				m_FlowScriptOperation = AssetManager.Instance.LoadAssetAsync<FlowScript>(text, EAssetOperationModule.World, m_FlowScriptLoadedCb, LoadPriority.High);
			}
			else
			{
				MJLog.LogError("玩法{0} 主蓝图配置数据 {1} 没有对应蓝图文件", unit.id, bluePrintId, ELogModule.Playable);
				bluePrintId = 0;
			}
		}
		else
		{
			bluePrintId = 0;
		}
		aiBevTreeId = configAsset.aiId;
		if (aiBevTreeId > 0)
		{
			string path2 = TDBaseTable<TDWorldAiTable, TDWorldAi, int>.GetData(aiBevTreeId).GetPath();
			if (!string.IsNullOrEmpty(path2))
			{
				m_BevTreePreparing = true;
				SetGraphInitState(EUnitNodeGraphInitState.Loading);
				m_AIBevTree = RootObj.GetOrAddComponent<BehaviourTreeOwner>();
				m_BevTreeOperation = AssetManager.Instance.LoadAssetAsync<BehaviourTree>(path2, EAssetOperationModule.World, m_BevTreeLoadedCb, LoadPriority.High);
			}
			else
			{
				MJLog.LogError("玩法{0} 行为树配置数据 {1} 没有配置行为树文件", unit.id, aiBevTreeId, ELogModule.Playable);
				aiBevTreeId = 0;
			}
		}
		else
		{
			aiBevTreeId = 0;
		}
		if (bluePrintId <= 0 && aiBevTreeId <= 0)
		{
			SetGraphInitState(EUnitNodeGraphInitState.Finished);
		}
	}

	private void OnFlowScriptLoaded(AssetOperation operation)
	{
		FlowScript asset = m_FlowScriptOperation.GetAsset<FlowScript>();
		if (m_Blueprint == null || asset == null)
		{
			m_BlueprintPreparing = false;
			if (CheckGraphInitFinished())
			{
				SetGraphInitState(EUnitNodeGraphInitState.Finished);
				ClearPendingGraphEvents();
			}
		}
		else if (m_Blueprint.initialized)
		{
			OnFlowScriptInitSuccess(m_Blueprint.azurGraphOwnerData.rid);
		}
		else
		{
			m_Blueprint.firstActivation = GraphOwner.FirstActivation.Async;
			m_Blueprint.disableAction = GraphOwner.DisableAction.PauseBehaviour;
			m_Blueprint.updateMode = Graph.UpdateMode.Manual;
			m_Blueprint.graph = asset;
			m_Blueprint.graphTarget = unit;
			FlowScriptController flowScriptController = m_Blueprint;
			flowScriptController.onInitSuccessCallback = (Action<int>)Delegate.Combine(flowScriptController.onInitSuccessCallback, new Action<int>(OnFlowScriptInitSuccess));
			SetGraphInitState(EUnitNodeGraphInitState.Initializing);
			m_Blueprint.Initialize();
		}
	}

	private void OnBevTreeLoaded(AssetOperation operation)
	{
		BehaviourTree asset = operation.GetAsset<BehaviourTree>();
		if (m_AIBevTree == null || asset == null)
		{
			m_BevTreePreparing = false;
			if (CheckGraphInitFinished())
			{
				SetGraphInitState(EUnitNodeGraphInitState.Finished);
				ClearPendingGraphEvents();
			}
			return;
		}
		if (m_AIBevTree.initialized)
		{
			OnBevTreeInitSuccess(m_AIBevTree.azurGraphOwnerData.rid);
			return;
		}
		asset.AIId = aiBevTreeId;
		m_AIBevTree.updateMode = Graph.UpdateMode.NormalUpdate;
		m_AIBevTree.graph = asset;
		m_AIBevTree.entityHandle = null;
		m_AIBevTree.graphTarget = unit;
		m_AIBevTree.firstActivation = GraphOwner.FirstActivation.Async;
		m_AIBevTree.disableAction = GraphOwner.DisableAction.PauseBehaviour;
		BehaviourTreeOwner behaviourTreeOwner = m_AIBevTree;
		behaviourTreeOwner.onInitSuccessCallback = (Action<int>)Delegate.Combine(behaviourTreeOwner.onInitSuccessCallback, new Action<int>(OnBevTreeInitSuccess));
		SetGraphInitState(EUnitNodeGraphInitState.Initializing);
		m_AIBevTree.Initialize();
	}

	private void SetInitState(EUnitNodeInitState nextState)
	{
		if (initState >= nextState)
		{
			return;
		}
		initState = nextState;
		if (initState == EUnitNodeInitState.Finished)
		{
			unit?.DoPlayableUnitComponentsNodeInitialized();
			if (m_Blueprint != null)
			{
				m_Blueprint.StartGraph();
				m_Blueprint.StartBehaviour();
			}
			if (m_AIBevTree != null)
			{
				m_AIBevTree.StartGraph();
				m_AIBevTree.StartBehaviour();
			}
			DispatchPendingCustomEvents();
			CheckAndDispatchPendingOtherUnitEvents();
			ClearPendingGraphEvents();
			m_PlayableCfgOperation.Dispose();
			m_PlayableCfgOperation = default;
		}
	}

	private void CheckAndSetInitFinished()
	{
		if (m_NodeInitReadyToFinish && CheckGraphInitFinished() && CheckComponentNodeAsyncInitFinished())
		{
			SetInitState(EUnitNodeInitState.Finished);
		}
	}

	private void PrepareComponentNodeAsyncInit()
	{
		ClearComponentNodeAsyncInit();
		if (unit == null)
		{
			return;
		}
		if (m_ComponentNodeAsyncInitList == null)
		{
			m_ComponentNodeAsyncInitList = new List<INodeAsyncInitJob>();
		}
		unit.CollectPlayableUnitComponentNodeAsyncInit(m_ComponentNodeAsyncInitList);
		foreach (INodeAsyncInitJob componentNodeAsyncInit in m_ComponentNodeAsyncInitList)
		{
			componentNodeAsyncInit?.SetInitFinishCallback(m_OnComponentNodeAsyncInitFinished);
		}
	}

	private void ClearComponentNodeAsyncInit()
	{
		if (m_ComponentNodeAsyncInitList == null)
		{
			return;
		}
		foreach (INodeAsyncInitJob componentNodeAsyncInit in m_ComponentNodeAsyncInitList)
		{
			componentNodeAsyncInit?.SetInitFinishCallback(null);
		}
		m_ComponentNodeAsyncInitList.Clear();
	}

	private void OnComponentNodeAsyncInitFinished(INodeAsyncInitJob componentNodeAsyncInitJob)
	{
		if (componentNodeAsyncInitJob != null && m_ComponentNodeAsyncInitList != null && m_ComponentNodeAsyncInitList.Remove(componentNodeAsyncInitJob))
		{
			componentNodeAsyncInitJob.SetInitFinishCallback(null);
			CheckAndSetInitFinished();
		}
	}

	private bool CheckComponentNodeAsyncInitFinished()
	{
		if (m_ComponentNodeAsyncInitList != null)
		{
			return m_ComponentNodeAsyncInitList.Count == 0;
		}
		return true;
	}

	private void SetGraphInitState(EUnitNodeGraphInitState nextState)
	{
		if (graphInitState < nextState)
		{
			graphInitState = nextState;
			if (graphInitState == EUnitNodeGraphInitState.Finished)
			{
				CheckAndSetInitFinished();
			}
		}
	}

	private bool CheckGraphInitFinished()
	{
		if (bluePrintId > 0 && m_BlueprintPreparing)
		{
			return false;
		}
		if (aiBevTreeId > 0 && m_BevTreePreparing)
		{
			return false;
		}
		return true;
	}

	private void OnFlowScriptInitSuccess(int graphOwnerRid)
	{
		FlowScriptController flowScriptController = m_Blueprint;
		flowScriptController.onInitSuccessCallback = (Action<int>)Delegate.Remove(flowScriptController.onInitSuccessCallback, new Action<int>(OnFlowScriptInitSuccess));
		TDWorldBlueprint data = TDBaseTable<TDWorldBlueprintTable, TDWorldBlueprint, int>.GetData(bluePrintId);
		PlayableConfig asset = m_PlayableCfgOperation.GetAsset<PlayableConfig>();
		if (asset != null && data != null)
		{
			GraphHelper.SetPlayableBluePrintParamData(asset, data, m_Blueprint);
		}
		m_BlueprintPreparing = false;
		m_Blueprint.ClearGraphJson();
		if (CheckGraphInitFinished())
		{
			SetGraphInitState(EUnitNodeGraphInitState.Finished);
		}
	}

	private void DispatchPendingCustomEvents()
	{
		if (bluePrintId <= 0 || m_BlueprintPreparing)
		{
			return;
		}
		if (m_OnCustomEvent == null)
		{
			m_CustomEventQueue.Clear();
			return;
		}
		CustomEventData customEventData = default;
		while (m_CustomEventQueue.TryDequeue(ref customEventData))
		{
			m_OnCustomEvent(customEventData.toIndex, customEventData.eventId, customEventData.objData);
		}
	}

	internal void CheckAndDispatchPendingOtherUnitEvents()
	{
		if (m_BlueprintPreparing || unit.hasInitWaitEntity)
		{
			return;
		}
		if (m_OnOtherUnitCustomEvent == null)
		{
			m_OtherUnitCustomEventQueue.Clear();
			return;
		}
		OtherUnitCustomEventData otherUnitCustomEventData = default;
		while (m_OtherUnitCustomEventQueue.TryDequeue(ref otherUnitCustomEventData))
		{
			m_OnOtherUnitCustomEvent(otherUnitCustomEventData.eventId, otherUnitCustomEventData.objData);
		}
	}

	private void ClearPendingGraphEvents(bool includeOtherUnit = false)
	{
		m_CustomEventQueue.Clear();
		if (includeOtherUnit)
		{
			m_OtherUnitCustomEventQueue.Clear();
		}
	}

	private void OnBevTreeInitSuccess(int graphOwnerRid)
	{
		BehaviourTreeOwner behaviourTreeOwner = m_AIBevTree;
		behaviourTreeOwner.onInitSuccessCallback = (Action<int>)Delegate.Remove(behaviourTreeOwner.onInitSuccessCallback, new Action<int>(OnBevTreeInitSuccess));
		TDWorldAi data = TDBaseTable<TDWorldAiTable, TDWorldAi, int>.GetData(aiBevTreeId);
		PlayableConfig asset = m_PlayableCfgOperation.GetAsset<PlayableConfig>();
		if (asset != null && data != null)
		{
			GraphHelper.SetPlayableAIParamData(asset, data, m_AIBevTree);
		}
		m_BevTreePreparing = false;
		m_AIBevTree.ClearGraphJson();
		if (CheckGraphInitFinished())
		{
			SetGraphInitState(EUnitNodeGraphInitState.Finished);
		}
	}

	internal void UpdateGraphs(float deltaTime)
	{
		FlowScriptController flowScriptController = m_Blueprint;
		if ((object)flowScriptController != null && flowScriptController.isRunning && !flowScriptController.isPaused)
		{
			m_Blueprint.UpdateBehaviour(deltaTime);
		}
		BehaviourTreeOwner behaviourTreeOwner = m_AIBevTree;
		if ((object)behaviourTreeOwner != null && behaviourTreeOwner.isRunning && !behaviourTreeOwner.isPaused)
		{
			m_AIBevTree.UpdateBehaviour(deltaTime);
		}
	}

	private void DisposeParams()
	{
		if (m_BoolParams != null)
		{
			m_BoolParams.Clear();
			AzurCollectionPool<Dictionary<string, bool>, KeyValuePair<string, bool>>.Release(m_BoolParams);
			m_BoolParams = null;
		}
		if (m_StringParams != null)
		{
			m_StringParams.Clear();
			AzurCollectionPool<Dictionary<string, string>, KeyValuePair<string, string>>.Release(m_StringParams);
			m_StringParams = null;
		}
		if (m_IntParams != null)
		{
			m_IntParams.Clear();
			AzurCollectionPool<Dictionary<string, int>, KeyValuePair<string, int>>.Release(m_IntParams);
			m_IntParams = null;
		}
		if (m_FloatParams != null)
		{
			m_FloatParams.Clear();
			AzurCollectionPool<Dictionary<string, float>, KeyValuePair<string, float>>.Release(m_FloatParams);
			m_FloatParams = null;
		}
	}

	private void DisposeGraph()
	{
		bluePrintId = 0;
		m_BlueprintPreparing = false;
		ClearPendingGraphEvents(includeOtherUnit: true);
		if (m_Blueprint != null)
		{
			FlowScriptController flowScriptController = m_Blueprint;
			flowScriptController.onInitSuccessCallback = (Action<int>)Delegate.Remove(flowScriptController.onInitSuccessCallback, new Action<int>(OnFlowScriptInitSuccess));
			m_Blueprint.StopGraph();
			m_Blueprint.StopBehaviour();
			m_Blueprint.graph = null;
			m_Blueprint.graphTarget = null;
			m_Blueprint = null;
		}
		m_FlowScriptOperation.Dispose();
		m_FlowScriptOperation = default;
		aiBevTreeId = 0;
		m_BevTreePreparing = false;
		if (m_AIBevTree != null)
		{
			BehaviourTreeOwner behaviourTreeOwner = m_AIBevTree;
			behaviourTreeOwner.onInitSuccessCallback = (Action<int>)Delegate.Remove(behaviourTreeOwner.onInitSuccessCallback, new Action<int>(OnBevTreeInitSuccess));
			m_AIBevTree.StopGraph();
			m_AIBevTree.StopBehaviour();
			m_AIBevTree.graph = null;
			m_AIBevTree.graphTarget = null;
			m_AIBevTree = null;
		}
		m_BevTreeOperation.Dispose();
		m_BevTreeOperation = default;
	}

	private void OnWorldEventPauseWorld(EWorldEvent id, VarList args)
	{
		if (AzurWorld.WorldElapseMgr.IsPaused(ETimePauseFlag.UnitLogic) || AzurWorld.WorldElapseMgr.IsPaused(ETimePauseFlag.AzurWorld))
		{
			isPause = true;
		}
		if (AzurWorld.WorldElapseMgr.IsPaused(ETimePauseFlag.AI))
		{
			m_Blueprint?.graph?.Pause();
			m_AIBevTree?.graph?.Pause();
		}
	}

	private void OnWorldEventResumeWorld(EWorldEvent id, VarList args)
	{
		isPause = false;
		if (!AzurWorld.WorldElapseMgr.IsPaused(ETimePauseFlag.AI))
		{
			m_Blueprint?.graph?.Resume();
			m_AIBevTree?.graph?.Resume();
		}
	}

	private void AddConditions()
	{
		TDPlayableType playableTypeConfig = unit.playableTypeConfig;
		if (!(playableTypeConfig == null))
		{
			List<int> list = AzurCollectionPool<List<int>, int>.Get();
			list.Clear();
			if (playableTypeConfig.isForbidMount > 0)
			{
				list.Add(14000);
				int condId = AzurWorld.ConditionMgr.CreateCond(list, null);
				IWorldCond cond = AzurWorld.ConditionMgr.GetCond(condId);
				playableCondDic.Add(ECondType.PlayableMount, cond);
				list.Clear();
			}
			if (playableTypeConfig.isForbidFly > 0)
			{
				list.Add(14001);
				int condId2 = AzurWorld.ConditionMgr.CreateCond(list, null);
				IWorldCond cond2 = AzurWorld.ConditionMgr.GetCond(condId2);
				playableCondDic.Add(ECondType.PlayableFly, cond2);
				list.Clear();
			}
			AzurCollectionPool<List<int>, int>.Release(list);
		}
	}

	private void RemoveConditions()
	{
		foreach (IBaseCond value in playableCondDic.Values)
		{
			if (value != null)
			{
				AzurWorld.ConditionMgr.Free(value);
			}
		}
		playableCondDic.Clear();
	}

	private void PlayPlayableTypeDefinedBGM()
	{
		TDPlayableType playableTypeConfig = unit.playableTypeConfig;
		if (!(playableTypeConfig == null) && !string.IsNullOrEmpty(playableTypeConfig.bgm))
		{
			m_PlayBgmWrap = AudioManager.Play(playableTypeConfig.bgm);
			m_BgmPlaying = true;
		}
	}

	private void StopPlayableTypeDefinedBGM(bool playEndBgm = false)
	{
		bool flag = false;
		if (playEndBgm)
		{
			TDPlayableType playableTypeConfig = unit.playableTypeConfig;
			if (playableTypeConfig == null)
			{
				return;
			}
			List<string> endBgms = playableTypeConfig.GetEndBgms();
			if (endBgms != null && endBgms.Count > 0)
			{
				string text = endBgms.get_Item(0);
				if (!string.IsNullOrEmpty(text))
				{
					AudioManager.Play(text);
					flag = true;
				}
			}
		}
		if (m_BgmPlaying && !flag && m_PlayBgmWrap.IsValid())
		{
			m_PlayBgmWrap.Stop();
		}
		m_PlayBgmWrap = default;
		m_BgmPlaying = false;
	}

	public void DoCustomEvent(int toIndex, int eventId, PlayableObjectData objData)
	{
		if (initState != EUnitNodeInitState.Finished && toIndex == -1)
		{
			m_CustomEventQueue.Enqueue(new CustomEventData(toIndex, eventId, objData));
		}
		else
		{
			m_OnCustomEvent?.Invoke(toIndex, eventId, objData);
		}
	}

	internal void DoObjectComplete(int index = 0, PlayableObjectData objData = null)
	{
		m_OnObjectComplete?.Invoke(index, objData);
	}

	public void DoOtherUnitCustomEvent(int eventId, PlayableObjectData objData)
	{
		if (initState != EUnitNodeInitState.Finished)
		{
			m_OtherUnitCustomEventQueue.Enqueue(new OtherUnitCustomEventData(eventId, objData));
		}
		else
		{
			m_OnOtherUnitCustomEvent?.Invoke(eventId, objData);
		}
	}

	public void AddOnObjectComplete(Action<int, PlayableObjectData> callback)
	{
		m_OnObjectComplete = (Action<int, PlayableObjectData>)Delegate.Combine(m_OnObjectComplete, callback);
	}

	public void RemoveOnObjectComplete(Action<int, PlayableObjectData> callback)
	{
		m_OnObjectComplete = (Action<int, PlayableObjectData>)Delegate.Remove(m_OnObjectComplete, callback);
	}

	public void AddOnCustomEvent(Action<int, int, PlayableObjectData> callback)
	{
		m_OnCustomEvent = (Action<int, int, PlayableObjectData>)Delegate.Combine(m_OnCustomEvent, callback);
	}

	public void RemoveOnCustomEvent(Action<int, int, PlayableObjectData> callback)
	{
		m_OnCustomEvent = (Action<int, int, PlayableObjectData>)Delegate.Remove(m_OnCustomEvent, callback);
	}

	public void AddOnOtherUnitCustomEvent(Action<int, PlayableObjectData> callback)
	{
		m_OnOtherUnitCustomEvent = (Action<int, PlayableObjectData>)Delegate.Combine(m_OnOtherUnitCustomEvent, callback);
	}

	public void RemoveOnOtherUnitCustomEvent(Action<int, PlayableObjectData> callback)
	{
		m_OnOtherUnitCustomEvent = (Action<int, PlayableObjectData>)Delegate.Remove(m_OnOtherUnitCustomEvent, callback);
	}

	public void OnPlayableStart()
	{
		AddConditions();
		PlayPlayableTypeDefinedBGM();
		RegisterBattleStateChange();
		OnPlayableStartEvent?.Invoke(unit);
	}

	public void OnPlayableStop()
	{
		TrySetBattleWaveMode(waveMode: false);
		UnregisterBattleStateChange();
		RemoveConditions();
		StopPlayableTypeDefinedBGM(playEndBgm: true);
		OnPlayableStopEvent?.Invoke(unit);
	}

	public void OnPlayableSetStep(int step)
	{
		OnPlayableSetStepEvent?.Invoke(unit, step);
	}

	public void UpdateBlueprintParam(string paramName)
	{
		if (!string.IsNullOrEmpty(paramName) && !(blueprint?.graph == null))
		{
			OnBlueprintParamChanged?.Invoke(unit, paramName);
		}
	}

	public void OnUnitSetVisible(bool show, EEntityHideSource reason)
	{
		OnUnitSetVisibleEvent?.Invoke(unit, show, reason);
	}

	public void SetAllowRebuildMonsterGroup(bool v)
	{
		m_AllowRebuildMonsterGroup = v;
	}

	public void CheckReqMonsterUuids(int playableObjIndex, Action callback)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		if (unit == null)
		{
			return;
		}
		if (m_MonsterUUids != null && !m_AllowRebuildMonsterGroup)
		{
			callback?.Invoke();
			return;
		}
		if (m_IsWaitingMonsterUUids)
		{
			Enumerator<MonsterCreateAction> enumerator = m_MonsterCreateActionQueue.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.playableObjIndex == playableObjIndex)
					{
						return;
					}
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
			}
			m_MonsterCreateActionQueue.Enqueue(new MonsterCreateAction
			{
				playableObjIndex = playableObjIndex,
				createAction = callback
			});
			return;
		}
		CSWorldObjEnemyInfo cSWorldObjEnemyInfo = ProtoFactory.Get<CSWorldObjEnemyInfo>();
		uint requestPlayId = (uint)unit.id;
		int nodeVersion = version;
		cSWorldObjEnemyInfo.playId = requestPlayId;
		cSWorldObjEnemyInfo.objId = (uint)unit.worldmapId;
		m_IsWaitingMonsterUUids = true;
		if (m_MonsterCreateActionQueue == null)
		{
			m_MonsterCreateActionQueue = new Queue<MonsterCreateAction>();
		}
		m_MonsterCreateActionQueue.Clear();
		m_MonsterCreateActionQueue.Enqueue(new MonsterCreateAction
		{
			playableObjIndex = playableObjIndex,
			createAction = callback
		});
		AzurWorld.service.net.SendMessage(CSProtoIDType.CSProtoWorldObjEnemyInfo, cSWorldObjEnemyInfo, (int arg1, object arg2) =>
		{
			if (arg2 is SCWorldObjEnemyInfo sCWorldObjEnemyInfo && sCWorldObjEnemyInfo.playId == requestPlayId)
			{
				if (version != nodeVersion || unit == null)
				{
					RequestDeleteMonsterUuids(sCWorldObjEnemyInfo);
				}
				else if (m_IsWaitingMonsterUUids)
				{
					m_IsWaitingMonsterUUids = false;
					if (m_MonsterUUids == null)
					{
						m_MonsterUUids = new Dictionary<int, List<ulong>>();
					}
					else
					{
						foreach (List<ulong> value2 in m_MonsterUUids.Values)
						{
							if (value2 != null)
							{
								value2.Clear();
								CollectionPool<List<ulong>, ulong>.Release(value2);
							}
						}
						m_MonsterUUids.Clear();
					}
					if (m_MonsterEnemyGroupIds == null)
					{
						m_MonsterEnemyGroupIds = new HashSet<int>();
					}
					m_MonsterEnemyGroupIds.Clear();
					if (sCWorldObjEnemyInfo.monsterInfo?.monsters != null)
					{
						foreach (PuzzleMonster monster in sCWorldObjEnemyInfo.monsterInfo.monsters)
						{
							if (monster.enemyGroup != 0)
							{
								m_MonsterEnemyGroupIds.Add((int)monster.enemyGroup);
							}
							int index = (int)monster.index;
							ulong uuid = monster.uuid;
							if (!m_MonsterUUids.TryGetValue(index, out var value))
							{
								value = CollectionPool<List<ulong>, ulong>.Get();
								value.Clear();
								m_MonsterUUids.Add(index, value);
							}
							value.Add(uuid);
						}
					}
					while (version == nodeVersion && !m_IsWaitingMonsterUUids && m_MonsterCreateActionQueue != null && m_MonsterCreateActionQueue.Count > 0)
					{
						m_MonsterCreateActionQueue.Dequeue().createAction?.Invoke();
					}
				}
			}
		}, isMask: false);
	}

	public List<ulong> GetMonsterUUids(int index)
	{
		if (m_MonsterUUids != null && m_MonsterUUids.TryGetValue(index, out var value))
		{
			return value;
		}
		return null;
	}

	internal bool ContainsMonsterEnemyGroupId(int enemyGroupId)
	{
		if (enemyGroupId > 0 && m_MonsterEnemyGroupIds != null)
		{
			return m_MonsterEnemyGroupIds.Contains(enemyGroupId);
		}
		return false;
	}

	internal void RequestDeleteMonsterUuids()
	{
		if (m_MonsterUUids == null)
		{
			return;
		}
		foreach (List<ulong> value in m_MonsterUUids.Values)
		{
			if (value == null)
			{
				continue;
			}
			foreach (ulong item in value)
			{
				WorldAOIMgr.EnqueueDeleteWorldObj(item);
			}
		}
	}

	private static void RequestDeleteMonsterUuids(SCWorldObjEnemyInfo response)
	{
		if (response.monsterInfo?.monsters == null)
		{
			return;
		}
		foreach (PuzzleMonster monster in response.monsterInfo.monsters)
		{
			WorldAOIMgr.EnqueueDeleteWorldObj(monster.uuid);
		}
	}

	internal void ClearMonsterUuids()
	{
		if (m_MonsterUUids != null)
		{
			foreach (List<ulong> value in m_MonsterUUids.Values)
			{
				if (value != null)
				{
					value.Clear();
					CollectionPool<List<ulong>, ulong>.Release(value);
				}
			}
			m_MonsterUUids?.Clear();
			m_MonsterUUids = null;
		}
		m_MonsterEnemyGroupIds?.Clear();
		m_MonsterEnemyGroupIds = null;
		m_MonsterCreateActionQueue?.Clear();
		m_MonsterCreateActionQueue = null;
		m_IsWaitingMonsterUUids = false;
		m_AllowRebuildMonsterGroup = false;
	}

	public void SetBattleWaveMode(bool waveMode)
	{
		if (BattleManager.battleNormalCenter != null)
		{
			s_BattleWaveModePlayId = (waveMode ? unit.id : 0);
			_changeWaveMode(waveMode);
		}
	}

	public void TrySetBattleWaveMode(bool waveMode)
	{
		if (s_BattleWaveModePlayId == unit.id)
		{
			_changeWaveMode(waveMode);
		}
	}

	private void _changeWaveMode(bool waveMode)
	{
		if (waveMode)
		{
			if (BattleManager.battleNormalCenter.dependentMonsterEnd)
			{
				BattleManager.battleNormalCenter.SetDependentMonster(dependentMonsterEnd: false);
			}
		}
		else if (!BattleManager.battleNormalCenter.dependentMonsterEnd)
		{
			BattleManager.battleNormalCenter.SetDependentMonster(dependentMonsterEnd: true);
		}
	}

	private void OnBattleStateChanged(EBattleEvents battleEvent, VarList args)
	{
		if (battleEvent == EBattleEvents.BattleStateChange && args != null && args.GetInt(3) == 0 && args.GetInt(1) == 3)
		{
			TrySetBattleWaveMode(waveMode: false);
		}
	}

	private void RegisterBattleStateChange()
	{
		EventAdapter<EBattleEvents>.instance.Cancel(EBattleEvents.BattleStateChange, OnBattleStateChanged);
		EventAdapter<EBattleEvents>.instance.Listen(EBattleEvents.BattleStateChange, OnBattleStateChanged);
	}

	private void UnregisterBattleStateChange()
	{
		EventAdapter<EBattleEvents>.instance.Cancel(EBattleEvents.BattleStateChange, OnBattleStateChanged);
	}

	public void SetLastEnterBattleIndex(int index)
	{
		m_LastEnterBattleIndex = index;
	}

	public bool EnemyGroupNeedAutoEnterBattle()
	{
		if (unit.id == 0)
		{
			return false;
		}
		if (s_BattleWaveModePlayId != unit.id)
		{
			return false;
		}
		if (BattleManager.battleNormalCenter == null)
		{
			return false;
		}
		if (BattleManager.battleNormalCenter.dependentMonsterEnd)
		{
			return false;
		}
		if (m_LastEnterBattleIndex != -1)
		{
			if (unit.useNewPlayableFramework)
			{
				if (unit.TryGetPlayableObject(m_LastEnterBattleIndex, out var target) && target is PlayableObjectSpawner { sealedUnit: not null } playableObjectSpawner)
				{
					EnemyGroupBattleComponent component = playableObjectSpawner.sealedUnit.GetComponent<EnemyGroupBattleComponent>();
					if (component != null && component.enemyGroupLastDeadMonsterId > 0)
					{
						return true;
					}
				}
			}
			else
			{
				PlayableObject playableObject = unit.FindPlayableObject(m_LastEnterBattleIndex);
				if (playableObject != null && playableObject.enemyGroupLastLeaveBattleReason == ELeaveBattleReason.MonsterAllDie)
				{
					return true;
				}
			}
		}
		return false;
	}

	public void CancelAutoEnterBattle()
	{
		m_LastEnterBattleIndex = -1;
	}

	internal void ClearBattleWaveData()
	{
		if (s_BattleWaveModePlayId > 0 && s_BattleWaveModePlayId == unit.id)
		{
			SetBattleWaveMode(waveMode: false);
		}
		m_LastEnterBattleIndex = -1;
	}
}
