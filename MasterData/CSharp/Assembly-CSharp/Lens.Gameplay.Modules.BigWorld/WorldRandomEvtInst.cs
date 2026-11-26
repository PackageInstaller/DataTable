using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.WorldAbility;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class WorldRandomEvtInst : IClass, IGraphTarget, IWorldInstanceCreatedCallback
{
	public const int DEF_START_STEP = 1;

	private int m_evtId;

	private IWorldRandomEvtBlueprintHandle m_blueprintHandle;

	private bool m_hasInitStep;

	private int m_curStep;

	private int m_evtGroup;

	private FlowScriptController m_blueprint;

	private GameObject m_SelfGo;

	private TDWorldEvent m_tdWorldEvt;

	private List<int> m_entityIdList = new List<int>();

	private Dictionary<int, List<string>> m_abilityIdList = new Dictionary<int, List<string>>();

	private AssetOperation m_BlueprintLoadOp;

	private AssetOperation m_RandomEvtLoadOp;

	private int m_entityId;

	private RandomEvtConfig m_evtEntityCreateCfg;

	private Action<EntityHandle> m_onCreateEntityCb;

	private bool m_createHide;

	private EntityHandle m_entity;

	private List<Vector3> m_posList = new List<Vector3>();

	private List<OverrideParamsData> m_tempDataList = new List<OverrideParamsData>();

	public List<int> EntityIdList => m_entityIdList;

	public int EventId => m_evtId;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public int GetEvtId()
	{
		return m_evtId;
	}

	public bool IsEntityBelong(int entityId)
	{
		return m_entityIdList.Contains(entityId);
	}

	public FlowScriptController GetBlueprint()
	{
		return m_blueprint;
	}

	public void Destroy()
	{
		RemoveListener();
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnRandomEvtDestroy, VarList.Get() < m_evtId);
		if (m_entityId > 0)
		{
			AzurWorld.InteractMgr.TryRemoveWorldInteractComponent(m_entity);
			EntityManager.RemoveEntityWithEntityId(m_entityId);
			m_entityId = 0;
		}
		m_entity = null;
		if (m_blueprint != null)
		{
			m_blueprint.StopBehaviour();
			m_blueprint.StopGraph();
			ClassManager.Free(m_blueprint.entity);
			m_blueprint.OnReset();
			UnityEngine.Object.Destroy(m_blueprint);
			m_blueprint = null;
		}
		m_evtEntityCreateCfg = null;
		if (m_RandomEvtLoadOp.IsValid)
		{
			m_RandomEvtLoadOp.Dispose();
		}
		if (null != m_SelfGo)
		{
			AzurWorld.Instance.SetGameobjectDeattach(m_SelfGo, "[Node-RandomEvt]");
			UnityEngine.Object.Destroy(m_SelfGo);
			m_SelfGo = null;
		}
		ClearTagAbility();
		m_evtId = 0;
	}

	public void Init(int evtId)
	{
		m_evtId = evtId;
		m_tdWorldEvt = TDBaseTable<TDWorldEventTable, TDWorldEvent, int>.GetData(evtId);
		if (null != m_tdWorldEvt)
		{
			m_evtGroup = m_tdWorldEvt.group;
		}
		InitBlueprint(evtId);
		if (m_SelfGo != null)
		{
			AzurWorld.Instance.SetGameObjectAttachToNode(m_SelfGo, "[Node-RandomEvt]");
		}
		AddListener();
	}

	public void Update(float dt)
	{
		if (null != m_blueprint && m_blueprint.isRunning)
		{
			m_blueprint.UpdateBehaviour(dt);
		}
	}

	public void SetBlueprintHandle(IWorldRandomEvtBlueprintHandle handle)
	{
		RandomEventLog.Print($"[{m_evtId}] SetBlueprintHandle [{m_blueprintHandle}] [{handle}] [{m_hasInitStep}]");
		m_blueprintHandle = handle;
	}

	public void InitStep(int step)
	{
		RandomEventLog.Print($"InitStep {m_evtId} lastStep[{m_curStep}] newStep[{step}]");
		m_curStep = step;
	}

	private bool ShoulTrigger()
	{
		if (m_hasInitStep)
		{
			return true;
		}
		if (null == m_tdWorldEvt)
		{
			return false;
		}
		return m_curStep == m_tdWorldEvt.stepCount - 1;
	}

	public void ForceReqSetStep(int step)
	{
		if (m_evtId > 0)
		{
			CSWorldEventStep cSWorldEventStep = ProtoFactory.Get<CSWorldEventStep>();
			cSWorldEventStep.cfgId = (uint)m_evtId;
			cSWorldEventStep.step = (uint)step;
			cSWorldEventStep.eventType = (uint)AzurWorld.RandomEvtMgr.ShouldReport(m_evtId);
			Vector3 evtPos = GetEvtPos();
			cSWorldEventStep.pos = ProtoFactory.Get<Position3f>();
			cSWorldEventStep.pos.x = evtPos.x;
			cSWorldEventStep.pos.y = evtPos.y;
			cSWorldEventStep.pos.z = evtPos.z;
			cSWorldEventStep.resetStart = true;
			RandomEventLog.Print($"KEYP:evtId [{m_evtId}] step [{step}] [{cSWorldEventStep.eventType}] [{evtPos.x}] [{evtPos.y}] [{evtPos.z}] ReStartFromBegin!");
			NetManager.SendMessage(CSProtoIDType.CSProtoWorldEventStep, cSWorldEventStep, null, isMask: false);
		}
	}

	public void StartStep(bool isRangeTrigger = true)
	{
		string text = string.Empty;
		if (m_blueprintHandle is EventNode eventNode && null != eventNode.graphAgent)
		{
			text = eventNode.graphAgent.name;
		}
		RandomEventLog.Print($"StartStep {m_evtId} {m_curStep} {isRangeTrigger} [{text}] {m_hasInitStep}");
		if (m_blueprintHandle != null)
		{
			m_hasInitStep = true;
			m_blueprintHandle.StartStep(m_curStep);
		}
	}

	public void StepEnd()
	{
		m_blueprintHandle.StepEnd(m_curStep);
	}

	public void ClearEntityList()
	{
		m_entityIdList.Clear();
	}

	public void RaiseOvertimeMsg()
	{
		if (SingletonManager<ClassManager>.isInstanced)
		{
			RandomEvtGraphArgs randomEvtGraphArgs = ClassManager.Get<RandomEvtGraphArgs>();
			randomEvtGraphArgs.evtId = m_evtId;
			VarList varList = VarList.Get();
			varList.AddInt(0);
			varList.AddObject(null);
			varList.AddObject(randomEvtGraphArgs);
			EventAdapter<EGraphEvent>.instance.Dispatch(EGraphEvent.OnRandomEvtOvertime, varList);
			ClassManager.Free(randomEvtGraphArgs);
		}
	}

	public bool HasStart()
	{
		return m_hasInitStep;
	}

	public int GetStep()
	{
		return m_curStep;
	}

	public int GetEvtGroup()
	{
		return m_evtGroup;
	}

	public void OnReset()
	{
		RemoveListener();
		m_evtId = 0;
		m_curStep = 0;
		m_hasInitStep = false;
		m_blueprintHandle = null;
		m_entityId = 0;
		m_entityIdList.Clear();
		m_createHide = false;
		m_entity = null;
		if (m_BlueprintLoadOp.IsValid)
		{
			m_BlueprintLoadOp.Dispose();
			m_BlueprintLoadOp = default;
		}
		if (m_blueprint != null)
		{
			m_blueprint.StopBehaviour();
			m_blueprint.StopGraph();
			ClassManager.Free(m_blueprint.entity);
			UnityEngine.Object.Destroy(m_blueprint);
			m_blueprint = null;
		}
		m_evtEntityCreateCfg = null;
		if (null != m_SelfGo)
		{
			UnityEngine.Object.Destroy(m_SelfGo);
			m_SelfGo = null;
		}
	}

	public T GetTarget<T>() where T : class, IGraphTarget
	{
		return this as T;
	}

	public void RegisterEntityIDList(List<int> entityList)
	{
		for (int i = 0; i < entityList.Count; i++)
		{
			if (!m_entityIdList.Contains(entityList.get_Item(i)))
			{
				m_entityIdList.Add(entityList.get_Item(i));
			}
		}
	}

	public void UnregisterEntityIDList(List<int> entityList)
	{
		for (int num = m_entityIdList.Count - 1; num >= 0; num--)
		{
			if (entityList.Contains(m_entityIdList.get_Item(num)))
			{
				m_entityIdList.RemoveAt(num);
			}
		}
	}

	private void AddListener()
	{
		RemoveListener();
		EntityManager.AddEntityOnRemoveHandler(OnEntityRemove);
	}

	private void RemoveListener()
	{
		EntityManager.RemoveEntityOnRemoveHandler(OnEntityRemove);
	}

	private void OnEntityRemove(EntityHandle entity)
	{
		if (entity.IsValid() && m_entityIdList.Contains(entity.entity.data.entityId) && (m_tdWorldEvt.dropID == null || m_tdWorldEvt.dropID.Count <= 0 || m_curStep != m_tdWorldEvt.stepCount - 1))
		{
			AzurWorld.RandomEvtMgr.DestoryEvt(m_evtId);
		}
	}

	public bool AddTagAbility(int entityId, string abilityName)
	{
		EntityHandle entity = EntityManager.GetEntity(entityId);
		if (entity == null)
		{
			return false;
		}
		ModuleToEntityTagAbilityChange moduleToEntityTagAbilityChange = PoolManager.Instance.FastGet<ModuleToEntityTagAbilityChange>();
		moduleToEntityTagAbilityChange.moduleRid = m_evtId;
		moduleToEntityTagAbilityChange.module = ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.WorldRandomEvt;
		moduleToEntityTagAbilityChange.abilityPath = abilityName;
		entity.entity.Transmit(ETransmitType.ModuleToEntityAddTagAbility, moduleToEntityTagAbilityChange);
		moduleToEntityTagAbilityChange.OnReset();
		PoolManager.Instance.FastRecycle(moduleToEntityTagAbilityChange);
		if (!m_abilityIdList.TryGetValue(entityId, out var value))
		{
			value = new List<string>();
			m_abilityIdList.Add(entityId, value);
		}
		value.Add(abilityName);
		return true;
	}

	public bool RemoveTagAbility(int entityId, string abilityName)
	{
		EntityHandle entity = EntityManager.GetEntity(entityId);
		if (entity == null)
		{
			return false;
		}
		ModuleToEntityTagAbilityChange moduleToEntityTagAbilityChange = PoolManager.Instance.FastGet<ModuleToEntityTagAbilityChange>();
		moduleToEntityTagAbilityChange.moduleRid = m_evtId;
		moduleToEntityTagAbilityChange.abilityPath = abilityName;
		moduleToEntityTagAbilityChange.module = ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.WorldRandomEvt;
		entity.entity.Transmit(ETransmitType.ModuleToEntityRemoveTagAbility, moduleToEntityTagAbilityChange);
		moduleToEntityTagAbilityChange.OnReset();
		PoolManager.Instance.FastRecycle(moduleToEntityTagAbilityChange);
		if (m_abilityIdList.TryGetValue(entityId, out var value))
		{
			value.Remove(abilityName);
			if (value.Count == 0)
			{
				m_abilityIdList.Remove(entityId);
			}
		}
		return true;
	}

	public bool ClearTagAbility()
	{
		foreach (KeyValuePair<int, List<string>> abilityId in m_abilityIdList)
		{
			EntityHandle entity = EntityManager.GetEntity(abilityId.Key);
			if (entity != null)
			{
				ModuleToEntityTagAbilityChange moduleToEntityTagAbilityChange = PoolManager.Instance.FastGet<ModuleToEntityTagAbilityChange>();
				moduleToEntityTagAbilityChange.moduleRid = m_evtId;
				moduleToEntityTagAbilityChange.module = ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.WorldRandomEvt;
				entity.entity.Transmit(ETransmitType.ModuleToEntityRemoveTagAbility, moduleToEntityTagAbilityChange);
				moduleToEntityTagAbilityChange.OnReset();
				PoolManager.Instance.FastRecycle(moduleToEntityTagAbilityChange);
			}
		}
		m_abilityIdList.Clear();
		return true;
	}

	public void OverrideBlueprintParams(VarList args)
	{
		if (!(null == m_blueprint) && args != null)
		{
			object obj = args.GetObject(3);
			object obj2 = args.GetObject(4);
			object obj3 = args.GetObject(5);
			object obj4 = args.GetObject(6);
			object obj5 = args.GetObject(7);
			Dictionary<string, int> dictionary = null;
			Dictionary<string, float> dictionary2 = null;
			Dictionary<string, string> dictionary3 = null;
			Dictionary<string, Vector3> dictionary4 = null;
			Dictionary<string, int> dictionary5 = null;
			if (obj != null)
			{
				dictionary = obj as Dictionary<string, int>;
			}
			if (obj2 != null)
			{
				dictionary2 = obj2 as Dictionary<string, float>;
			}
			if (obj3 != null)
			{
				dictionary3 = obj3 as Dictionary<string, string>;
			}
			if (obj4 != null)
			{
				dictionary4 = obj4 as Dictionary<string, Vector3>;
			}
			if (obj5 != null)
			{
				dictionary5 = obj5 as Dictionary<string, int>;
			}
			RandomEventLog.Print("--------------------------------------start---------------------------------------");
			RandomEventLog.Print($"[{m_evtId}] bTree override [{m_blueprint.gameObject.name}] blueprint param");
			RandomEvtHelper.LogDict(dictionary);
			RandomEvtHelper.LogDict(dictionary2);
			RandomEvtHelper.LogDict(dictionary3);
			RandomEvtHelper.LogDict(dictionary4);
			RandomEvtHelper.LogDict(dictionary5);
			GraphHelper.OverrideGraphParams(m_blueprint, dictionary);
			GraphHelper.OverrideGraphParams(m_blueprint, dictionary2);
			GraphHelper.OverrideGraphParams(m_blueprint, dictionary3);
			GraphHelper.OverrideGraphParams(m_blueprint, dictionary4);
			GraphHelper.OverrideGraphParamsList(m_blueprint, dictionary5);
			RandomEventLog.Print("--------------------------------------end-----------------------------------------");
		}
	}

	private void InitBlueprint(int evtId)
	{
		if (null != m_SelfGo || null == m_tdWorldEvt)
		{
			return;
		}
		TDWorldBlueprint tdData = TDBaseTable<TDWorldBlueprintTable, TDWorldBlueprint, int>.GetData(m_tdWorldEvt.blueprintID);
		if (!(tdData == null))
		{
			m_SelfGo = new GameObject($"RandomEvt-{evtId}");
			InitEntityCreateData();
			if (m_BlueprintLoadOp.IsValid)
			{
				m_BlueprintLoadOp.Dispose();
			}
			m_BlueprintLoadOp = AssetManager.Instance.LoadAssetAsync<FlowScript>(tdData.path[0], EAssetOperationModule.World, (AssetOperation b) =>
			{
				OnBlueprintLoaded(evtId, tdData, b.GetAsset<FlowScript>());
			}, AssetLoadPriority.GetPriority("World_RandomEvt"));
		}
	}

	private void InitEntityCreateData()
	{
		if (!(null == m_tdWorldEvt))
		{
			if (m_RandomEvtLoadOp.IsValid)
			{
				m_RandomEvtLoadOp.Dispose();
			}
			string address = StringTool.Format("Config/World/RandomEvt/{0}.asset", m_tdWorldEvt.assetName);
			m_RandomEvtLoadOp = AssetManager.Instance.LoadAssetAsync<RandomEvtConfig>(address, EAssetOperationModule.World, OnEvtConfigLoaded, AssetLoadPriority.GetPriority("World_RandomEvt"));
		}
	}

	private void OnEvtConfigLoaded(AssetOperation operation)
	{
		m_evtEntityCreateCfg = operation.GetAsset<RandomEvtConfig>();
		m_posList.Clear();
		for (int i = 0; i < m_evtEntityCreateCfg.posList.Count; i++)
		{
			m_posList.Add(m_evtEntityCreateCfg.posList.get_Item(i).pos);
		}
		if (m_posList.Count > 0)
		{
			m_SelfGo.transform.position = m_posList.get_Item(0);
		}
		CheckLoaded();
	}

	private void OnBlueprintLoaded(int evtId, TDWorldBlueprint tdData, FlowScript blueprint)
	{
		m_blueprint = m_SelfGo.GetOrAddComponent<FlowScriptController>();
		m_blueprint.updateMode = Graph.UpdateMode.Manual;
		m_blueprint.graph = blueprint;
		m_blueprint.graphTarget = this;
		m_blueprint.firstActivation = GraphOwner.FirstActivation.OnStart;
		m_blueprint.disableAction = GraphOwner.DisableAction.PauseBehaviour;
		m_blueprint.SetExposedParameterValue("eventId", evtId);
		RandomEventLog.Print($"KEYP:[{evtId}] [{m_SelfGo.name}] m_blueprint Create");
		m_blueprint.Initialize();
		m_blueprint.GetCancellationTokenOnDestroy().Register(OnBlueprintDestroy);
		GraphHelper.SetBluePrintParamData(tdData, m_blueprint);
		CheckLoaded();
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnRandomEvtCreate, VarList.Get() < evtId);
	}

	private void CheckLoaded()
	{
		if (!(null == m_blueprint) && !(null == m_evtEntityCreateCfg))
		{
			m_blueprint.StartGraph();
			m_blueprint.StartBehaviour();
		}
	}

	private void OnBlueprintDestroy()
	{
		if (m_evtId > 0)
		{
			AzurWorld.RandomEvtMgr.DestoryEvt(m_evtId);
			m_evtId = 0;
		}
	}

	public EntityHandle GetEntity()
	{
		return m_entity;
	}

	public EntityHandle DetachEntity()
	{
		if (m_entity == null || !m_entity.IsValid())
		{
			return null;
		}
		EntityHandle entity = m_entity;
		entity.entity.transform.SetParent(null);
		m_entityId = 0;
		m_entity = null;
		m_onCreateEntityCb = null;
		m_createHide = false;
		return entity;
	}

	public Vector3 GetEvtPos()
	{
		if (null == m_SelfGo)
		{
			return Vector3.zero;
		}
		return m_SelfGo.transform.position;
	}

	public IReadOnlyList<Vector3> GetPosList()
	{
		if (m_posList == null)
		{
			m_posList = new List<Vector3>();
		}
		return m_posList;
	}

	public int CreateEntity(int index, bool createHide, Action<EntityHandle> cb)
	{
		m_createHide = createHide;
		if (m_entity != null)
		{
			AzurWorld.visbleMgr.SetEntityVisible(!createHide, m_entity.entity.data.entityId, EEntityHideSource.RandomEvt);
			cb?.Invoke(m_entity);
		}
		if (m_entityId != 0)
		{
			return m_entityId;
		}
		m_onCreateEntityCb = cb;
		WorldInstanceCreationData creationData = default;
		RandomEvtObjectConfig randomEvtObjectConfig = m_evtEntityCreateCfg.objects.SafeGetData(index);
		if (randomEvtObjectConfig == null)
		{
			return m_entityId;
		}
		creationData.spawnerId = randomEvtObjectConfig.spawnerId;
		creationData.pos = randomEvtObjectConfig.bornPos;
		creationData.scale = randomEvtObjectConfig.bornScale;
		creationData.rot = randomEvtObjectConfig.bornRot;
		creationData.callback = this;
		if (randomEvtObjectConfig.overrideBlueprintId != 0)
		{
			creationData.blueprintId = randomEvtObjectConfig.overrideBlueprintId;
		}
		if (randomEvtObjectConfig.overrideAIId != 0)
		{
			creationData.aiId = randomEvtObjectConfig.overrideAIId;
		}
		m_entityId = EntityManager.CreateWorldEntity(creationData);
		return m_entityId;
	}

	void IWorldInstanceCreatedCallback.OnWorldInstanceCreated(IWorldInstance worldInstance)
	{
		OnEntityCreated(worldInstance);
	}

	private void OnEntityCreated(IWorldInstance obj)
	{
		if (!(obj is WorldItemEntity worldItemEntity) || !worldItemEntity.IsValid())
		{
			return;
		}
		m_entity = worldItemEntity.BindHandle;
		if (null != m_SelfGo)
		{
			m_entity.entity.transform.SetParent(m_SelfGo.transform);
		}
		if (m_entity != null && m_entity.IsValid())
		{
			AzurWorld.visbleMgr.SetEntityVisible(!m_createHide, m_entity.entity.data.entityId, EEntityHideSource.RandomEvt);
			if (m_entity.entity.data != null)
			{
				m_entityId = m_entity.entity.data.entityId;
			}
			m_entity.entity.SetVisible(visible: true);
		}
		AzurWorld.InteractMgr.TryRemoveWorldInteractComponent(m_entity);
		AzurWorld.InteractMgr.TryAddWorldInteractComponent(m_entity);
		m_onCreateEntityCb?.Invoke(m_entity);
	}

	public void OnHandleBevTreeEvt(VarList args, RandomEvtGraphArgs evtArgs)
	{
		if (args == null || evtArgs == null || evtArgs.entityIdList == null)
		{
			MJLog.LogError("OnHandleBevTreeEvt 参数为null", ELogModule.RandomEvent);
			return;
		}
		RandomEventLog.Print("--------------------------------------start---------------------------------------");
		RandomEventLog.Print($"[{m_evtId}] blueprint override bevTree param");
		for (int i = 0; i < evtArgs.entityIdList.Count; i++)
		{
			EntityHandle entity = EntityManager.GetEntity(evtArgs.entityIdList.get_Item(i));
			if (entity != null)
			{
				RandomEventLog.Print($"[{evtArgs.evtId}] [{entity.entity.transform.gameObject.name}] RecvEvt From blueprint");
				OverrideParamsData overrideParamsData = ClassManager.Get<OverrideParamsData>();
				FillOverrideParamData(overrideParamsData, args);
				entity.entity.Transmit(ETransmitType.OverrideBevTreeParams, overrideParamsData);
				m_tempDataList.Add(overrideParamsData);
			}
		}
		for (int j = 0; j < m_tempDataList.Count; j++)
		{
			ClassManager.Free(m_tempDataList.get_Item(j));
		}
		m_tempDataList.Clear();
		RandomEventLog.Print("--------------------------------------end-----------------------------------------");
	}

	private void FillOverrideParamData(OverrideParamsData data, VarList args)
	{
		int num = 3;
		if (args.GetObject(num++) is Dictionary<string, int> intOverrideParamDict)
		{
			data.intOverrideParamDict = intOverrideParamDict;
		}
		if (args.GetObject(num++) is Dictionary<string, float> floatOverrideParamDict)
		{
			data.floatOverrideParamDict = floatOverrideParamDict;
		}
		if (args.GetObject(num++) is Dictionary<string, string> stringOverrideParamDict)
		{
			data.stringOverrideParamDict = stringOverrideParamDict;
		}
		if (args.GetObject(num++) is Dictionary<string, Vector3> v3OverrideParamDict)
		{
			data.v3OverrideParamDict = v3OverrideParamDict;
		}
		if (args.GetObject(num++) is Dictionary<string, List<int>> listIntOverrideParamDict)
		{
			data.listIntOverrideParamDict = listIntOverrideParamDict;
		}
		if (args.GetObject(num++) is Dictionary<string, List<float>> listFloatOverrideParamDict)
		{
			data.listFloatOverrideParamDict = listFloatOverrideParamDict;
		}
		if (args.GetObject(num++) is Dictionary<string, List<string>> listStringOverrideParamDict)
		{
			data.listStringOverrideParamDict = listStringOverrideParamDict;
		}
		if (args.GetObject(num++) is Dictionary<string, List<Vector3>> listV3OverrideParamDict)
		{
			data.listV3OverrideParamDict = listV3OverrideParamDict;
		}
	}

	public bool RefreshEntities(int entityCount)
	{
		if (null == m_tdWorldEvt)
		{
			return false;
		}
		if (m_entityIdList.Count >= entityCount)
		{
			return RefreshBlueprintId();
		}
		m_entityIdList.Clear();
		List<List<int>> tarEnemyGroupIdList = m_tdWorldEvt.GetTarEnemyGroupIdList();
		if (tarEnemyGroupIdList.Count > 0)
		{
			for (int i = 0; i < tarEnemyGroupIdList.Count; i++)
			{
				List<int> list = tarEnemyGroupIdList.get_Item(i);
				if (list.Count < 2)
				{
					continue;
				}
				int num = list.get_Item(0);
				WorldEnemyGroup worldMapUnit = AzurWorld.WorldMapMgr.GetWorldMapUnit<WorldEnemyGroup>(num);
				if (worldMapUnit == null || worldMapUnit.Group == null)
				{
					RandomEventLog.Print($"[{m_evtId}] RefreshEntities cant find enemyGroup [{num}]");
					continue;
				}
				if (worldMapUnit.Group.CurrentEnemyState != EWorldEnemyState.World)
				{
					RandomEventLog.Print($"[{m_evtId}] RefreshEntities enemyGroup state error [{num}]");
					continue;
				}
				for (int j = 1; j < list.Count; j++)
				{
					int slotIndex = list.get_Item(j);
					int entityIDBySlotIndex = worldMapUnit.Group.GetEntityIDBySlotIndex(slotIndex);
					if (entityIDBySlotIndex > 0)
					{
						m_entityIdList.Add(entityIDBySlotIndex);
					}
				}
			}
		}
		List<int> tarWorldMapIdList = m_tdWorldEvt.GetTarWorldMapIdList();
		if (tarWorldMapIdList.Count > 0)
		{
			for (int k = 0; k < tarWorldMapIdList.Count; k++)
			{
				int residentEntityId = EntityManager.GetResidentEntityId(m_tdWorldEvt.targetWorldMapId.get_Item(k));
				if (residentEntityId > 0)
				{
					m_entityIdList.Add(residentEntityId);
				}
			}
		}
		while (m_entityIdList.Count > entityCount)
		{
			m_entityIdList.RemoveAt(UnityEngine.Random.Range(0, m_entityIdList.Count));
		}
		if (entityCount != m_entityIdList.Count)
		{
			return false;
		}
		return RefreshBlueprintId();
	}

	private bool RefreshBlueprintId()
	{
		for (int i = 0; i < m_entityIdList.Count; i++)
		{
			int num = i + 1;
			int num2 = m_entityIdList.get_Item(i);
			RandomEventLog.Print($"[{m_evtId}] set [{m_blueprint.gameObject.name}] entity index [{num}] Id [{num2}]");
			m_blueprint.SetExposedParameterValue($"entityId{num}", num2);
			EntityHandle entity = EntityManager.GetEntity(num2);
			if (entity == null)
			{
				m_entityIdList.Clear();
				return false;
			}
			OverrideParamsData overrideParamsData = ClassManager.Get<OverrideParamsData>();
			overrideParamsData.intOverrideParamDict.set_Item("entityIndex", num);
			overrideParamsData.intOverrideParamDict.set_Item("blueprintId", m_evtId);
			RandomEventLog.Print($"[{m_evtId}] set [{entity.entity.transform.gameObject.name}] [{entity.entity.transform.gameObject.GetInstanceID()}] blueprint Id");
			entity.entity.Transmit(ETransmitType.OverrideBevTreeParams, overrideParamsData);
			ClassManager.Free(overrideParamsData);
		}
		return true;
	}
}
