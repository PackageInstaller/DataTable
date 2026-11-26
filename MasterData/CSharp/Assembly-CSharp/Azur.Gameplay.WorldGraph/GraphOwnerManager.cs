using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.WorldAbility;
using Azur.Gameplay.WorldElapse;
using Azur.Perf;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Serialization;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.WorldGraph;

public class GraphOwnerManager : BasePlay
{
	private struct GraphFramingData
	{
		public int fsmId;

		public int behaviourId;

		public float fsmTime;

		public float behaviourTime;

		public void SetFsm(int id, float time)
		{
			fsmId = id;
			fsmTime += time;
		}

		public void SetBehaviour(int id, float time)
		{
			behaviourId = id;
			behaviourTime += time;
		}
	}

	private GraphManager m_GraphManager;

	private AzurGraphOwnerFactory m_AzurGraphOwnerFactory;

	private Dictionary<int, IAzurGraphOwner> m_AzurGraphOwnerDict;

	private bool m_IsPaused;

	private static int m_rid;

	private bool m_GMIsReturn;

	private int m_MonsterCount = 3;

	private Queue<ulong> m_MonsterKeyList = new Queue<ulong>();

	private Dictionary<ulong, GraphFramingData> m_MonsterFramingDataDict = new Dictionary<ulong, GraphFramingData>();

	private int m_NpcCount = 2;

	private Queue<ulong> m_NpcKeyList = new Queue<ulong>();

	private Dictionary<ulong, GraphFramingData> m_NpcFramingDataDict = new Dictionary<ulong, GraphFramingData>();

	public bool SetGMIsReturn(bool isReturn)
	{
		m_GMIsReturn = isReturn;
		return true;
	}

	private static int GetRid()
	{
		m_rid++;
		return m_rid;
	}

	public new bool Init()
	{
		return true;
	}

	protected override void OnCreate()
	{
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.EPauseWorld, EPauseWorld);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.EResumeWorld, EResumeWorld);
		GraphShellPool.Enabled = RuntimePerf.memoryLevel >= MemoryLevel.ExtremelyHigh;
		GraphShellPool.PrewarmDefault();
		m_GraphManager = new GraphManager();
		m_AzurGraphOwnerFactory = new AzurGraphOwnerFactory();
		m_AzurGraphOwnerDict = AzurCollectionPool<Dictionary<int, IAzurGraphOwner>, KeyValuePair<int, IAzurGraphOwner>>.Get();
		m_AzurGraphOwnerFactory.Init();
		m_GraphManager.Init();
		InitComponents();
	}

	private void InitComponents()
	{
	}

	public bool CreateAzurGraphOwner(AzurGraphOwnerCreateDataBase createData, out int graphOwnerRid)
	{
		graphOwnerRid = 0;
		if (m_GMIsReturn)
		{
			return false;
		}
		graphOwnerRid = GetRid();
		createData.SetAzurGraphManager(m_GraphManager);
		createData.SetId(graphOwnerRid);
		IAzurGraphOwner azurGraphOwner = m_AzurGraphOwnerFactory.GetAzurGraphOwner(createData);
		if (azurGraphOwner == null)
		{
			return false;
		}
		m_AzurGraphOwnerDict.Add(graphOwnerRid, azurGraphOwner);
		return true;
	}

	public bool GetAzurGraphOwner(int graphOwnerRid, out IAzurGraphOwner azurGraphOwner)
	{
		return m_AzurGraphOwnerDict.TryGetValue(graphOwnerRid, out azurGraphOwner);
	}

	public void Update(int graphOwnerId, float deltaTime)
	{
		if (!m_IsPaused && !m_GMIsReturn && m_AzurGraphOwnerDict.TryGetValue(graphOwnerId, out var value))
		{
			value.Update(deltaTime);
		}
	}

	private bool CheckMonsterBehaviourTree(IAzurGraphOwner azurGraphOwner, float deltaTime)
	{
		if (azurGraphOwner.GetOwnerType() != EAzurGraphOwnerType.BehaviourTree)
		{
			return false;
		}
		if (azurGraphOwner.GetAttachEntity() != null && azurGraphOwner.GetAttachEntity().entity != null)
		{
			EntityHandle attachEntity = azurGraphOwner.GetAttachEntity();
			if (attachEntity != null && attachEntity.entity.data.entityType == EEntityType.Monster)
			{
				if (!m_MonsterFramingDataDict.TryGetValue((ulong)azurGraphOwner.GetAttachEntity().entity.data.entityId, out var value))
				{
					value = default;
					m_MonsterKeyList.Enqueue((ulong)azurGraphOwner.GetAttachEntity().entity.data.entityId);
				}
				value.SetBehaviour(azurGraphOwner.GetRid(), deltaTime);
				m_MonsterFramingDataDict.set_Item((ulong)azurGraphOwner.GetAttachEntity().entity.data.entityId, value);
				return true;
			}
		}
		WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(azurGraphOwner.GetUnitId());
		if (worldUnit == null)
		{
			return false;
		}
		if (worldUnit.ObjectType == EWorldObjectType.FixedEnemies || worldUnit.ObjectType == EWorldObjectType.AffixBoss || worldUnit.ObjectType == EWorldObjectType.RandomEnemies)
		{
			if (!m_MonsterFramingDataDict.TryGetValue(azurGraphOwner.GetUnitId(), out var value2))
			{
				value2 = default;
				m_MonsterKeyList.Enqueue(azurGraphOwner.GetUnitId());
			}
			value2.SetBehaviour(azurGraphOwner.GetRid(), deltaTime);
			m_MonsterFramingDataDict.set_Item(azurGraphOwner.GetUnitId(), value2);
			return true;
		}
		return false;
	}

	private bool CheckNpcBehaviourTree(IAzurGraphOwner azurGraphOwner, float deltaTime)
	{
		if (azurGraphOwner.GetOwnerType() != EAzurGraphOwnerType.BehaviourTree)
		{
			return false;
		}
		if (azurGraphOwner.GetAttachEntity() != null && azurGraphOwner.GetAttachEntity().entity != null)
		{
			EntityHandle attachEntity = azurGraphOwner.GetAttachEntity();
			if (attachEntity != null && attachEntity.entity.data.entityType == EEntityType.NPC)
			{
				if (!m_NpcFramingDataDict.TryGetValue((ulong)azurGraphOwner.GetAttachEntity().entity.data.entityId, out var value))
				{
					value = default;
					m_NpcKeyList.Enqueue((ulong)azurGraphOwner.GetAttachEntity().entity.data.entityId);
				}
				value.SetBehaviour(azurGraphOwner.GetRid(), deltaTime);
				m_NpcFramingDataDict.set_Item((ulong)azurGraphOwner.GetAttachEntity().entity.data.entityId, value);
				return true;
			}
		}
		WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(azurGraphOwner.GetUnitId());
		if (worldUnit == null)
		{
			return false;
		}
		if (worldUnit.ObjectType == EWorldObjectType.Npc || worldUnit.ObjectType == EWorldObjectType.NpcKiBo)
		{
			if (!m_NpcFramingDataDict.TryGetValue(azurGraphOwner.GetUnitId(), out var value2))
			{
				value2 = default;
				m_NpcKeyList.Enqueue(azurGraphOwner.GetUnitId());
			}
			value2.SetBehaviour(azurGraphOwner.GetRid(), deltaTime);
			m_NpcFramingDataDict.set_Item(azurGraphOwner.GetUnitId(), value2);
			return true;
		}
		return false;
	}

	private bool CheckMonsterFsm(IAzurGraphOwner azurGraphOwner, float deltaTime)
	{
		if (azurGraphOwner.GetOwnerType() != EAzurGraphOwnerType.Fsm)
		{
			return false;
		}
		if (azurGraphOwner.GetAttachEntity() != null && azurGraphOwner.GetAttachEntity().entity != null)
		{
			EntityHandle attachEntity = azurGraphOwner.GetAttachEntity();
			if (attachEntity != null && attachEntity.entity.data.entityType == EEntityType.Monster)
			{
				if (!m_MonsterFramingDataDict.TryGetValue((ulong)azurGraphOwner.GetAttachEntity().entity.data.entityId, out var value))
				{
					value = default;
					m_MonsterKeyList.Enqueue((ulong)azurGraphOwner.GetAttachEntity().entity.data.entityId);
				}
				value.SetFsm(azurGraphOwner.GetRid(), deltaTime);
				m_MonsterFramingDataDict.set_Item((ulong)azurGraphOwner.GetAttachEntity().entity.data.entityId, value);
				return true;
			}
		}
		WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(azurGraphOwner.GetUnitId());
		if (worldUnit == null)
		{
			return false;
		}
		if (worldUnit.ObjectType == EWorldObjectType.FixedEnemies || worldUnit.ObjectType == EWorldObjectType.AffixBoss || worldUnit.ObjectType == EWorldObjectType.RandomEnemies)
		{
			if (!m_MonsterFramingDataDict.TryGetValue(azurGraphOwner.GetUnitId(), out var value2))
			{
				value2 = default;
				m_MonsterKeyList.Enqueue(azurGraphOwner.GetUnitId());
			}
			value2.SetFsm(azurGraphOwner.GetRid(), deltaTime);
			m_MonsterFramingDataDict.set_Item(azurGraphOwner.GetUnitId(), value2);
			return true;
		}
		return false;
	}

	private bool CheckNpcFsm(IAzurGraphOwner azurGraphOwner, float deltaTime)
	{
		if (azurGraphOwner.GetOwnerType() != EAzurGraphOwnerType.Fsm)
		{
			return false;
		}
		if (azurGraphOwner.GetAttachEntity() != null && azurGraphOwner.GetAttachEntity().entity != null)
		{
			EntityHandle attachEntity = azurGraphOwner.GetAttachEntity();
			if (attachEntity != null && attachEntity.entity.data.entityType == EEntityType.NPC)
			{
				if (!m_NpcFramingDataDict.TryGetValue((ulong)azurGraphOwner.GetAttachEntity().entity.data.entityId, out var value))
				{
					value = default;
					m_NpcKeyList.Enqueue((ulong)azurGraphOwner.GetAttachEntity().entity.data.entityId);
				}
				value.SetFsm(azurGraphOwner.GetRid(), deltaTime);
				m_NpcFramingDataDict.set_Item((ulong)azurGraphOwner.GetAttachEntity().entity.data.entityId, value);
				return true;
			}
		}
		WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(azurGraphOwner.GetUnitId());
		if (worldUnit == null)
		{
			return false;
		}
		if (worldUnit.ObjectType == EWorldObjectType.Npc || worldUnit.ObjectType == EWorldObjectType.NpcKiBo)
		{
			if (!m_NpcFramingDataDict.TryGetValue(azurGraphOwner.GetUnitId(), out var value2))
			{
				value2 = default;
				m_NpcKeyList.Enqueue(azurGraphOwner.GetUnitId());
			}
			value2.SetFsm(azurGraphOwner.GetRid(), deltaTime);
			m_NpcFramingDataDict.set_Item(azurGraphOwner.GetUnitId(), value2);
			return true;
		}
		return false;
	}

	protected override void OnUpdate(float deltaTime)
	{
	}

	private void EResumeWorld(EWorldEvent eWorldEvent, VarList args)
	{
		SetPaused(AzurWorld.WorldElapseMgr.IsPaused(ETimePauseFlag.AI));
	}

	private void EPauseWorld(EWorldEvent eWorldEvent, VarList args)
	{
		SetPaused(AzurWorld.WorldElapseMgr.IsPaused(ETimePauseFlag.AI));
	}

	public void SetPaused(bool paused)
	{
		m_IsPaused = paused;
	}

	public bool StartGraphOwner(int graphOwnerRid)
	{
		if (!m_AzurGraphOwnerDict.TryGetValue(graphOwnerRid, out var value))
		{
			return false;
		}
		value.Start();
		return true;
	}

	public bool StopGraphOwner(int graphOwnerRid)
	{
		if (!m_AzurGraphOwnerDict.TryGetValue(graphOwnerRid, out var value))
		{
			return false;
		}
		value.Stop();
		EntityHandle attachEntity = value.GetAttachEntity();
		if (attachEntity != null)
		{
			RemoveGraphAbilityByEntity(graphOwnerRid, attachEntity);
		}
		m_AzurGraphOwnerDict.Remove(graphOwnerRid);
		m_AzurGraphOwnerFactory.FreeAzurGraphOwner(value);
		return true;
	}

	private void RemoveGraphAbilityByEntity(int graphRid, EntityHandle entity)
	{
		if (entity.entity is WorldEntity worldEntity)
		{
			ModuleToEntityTagAbilityChange moduleToEntityTagAbilityChange = PoolManager.Instance.FastGet<ModuleToEntityTagAbilityChange>();
			moduleToEntityTagAbilityChange.moduleRid = graphRid;
			moduleToEntityTagAbilityChange.module = ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.Graph;
			worldEntity.Transmit(ETransmitType.ModuleToEntityRemoveTagAbility, moduleToEntityTagAbilityChange);
			moduleToEntityTagAbilityChange.OnReset();
			PoolManager.Instance.FastRecycle(moduleToEntityTagAbilityChange);
		}
	}

	public bool PauseGraphOwner(int graphOwnerRid)
	{
		if (!m_AzurGraphOwnerDict.TryGetValue(graphOwnerRid, out var value))
		{
			return false;
		}
		value.Pause();
		return true;
	}

	public bool ResumeGraphOwner(int graphOwnerRid)
	{
		if (!m_AzurGraphOwnerDict.TryGetValue(graphOwnerRid, out var value))
		{
			return false;
		}
		value.Resume();
		return true;
	}

	protected virtual bool OnCreateGraphManager(out GraphManager graphManager)
	{
		graphManager = null;
		return false;
	}

	protected override void OnDispose()
	{
		if (m_AzurGraphOwnerDict != null)
		{
			List<IAzurGraphOwner> list = AzurCollectionPool<List<IAzurGraphOwner>, IAzurGraphOwner>.Get();
			foreach (KeyValuePair<int, IAzurGraphOwner> item in m_AzurGraphOwnerDict)
			{
				list.Add(item.Value);
			}
			for (int num = list.Count - 1; num >= 0; num--)
			{
				list.get_Item(num).Stop();
				m_AzurGraphOwnerFactory.FreeAzurGraphOwner(list.get_Item(num));
			}
			list.Clear();
			AzurCollectionPool<List<IAzurGraphOwner>, IAzurGraphOwner>.Release(list);
			m_AzurGraphOwnerDict.Clear();
		}
		m_NpcFramingDataDict.Clear();
		m_NpcKeyList.Clear();
		m_MonsterFramingDataDict.Clear();
		m_MonsterKeyList.Clear();
		m_AzurGraphOwnerFactory.OnReset();
		m_AzurGraphOwnerFactory = null;
		m_GraphManager.OnReset();
		m_GraphManager = null;
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.EPauseWorld, EPauseWorld);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.EResumeWorld, EResumeWorld);
	}

	public bool SetExposedParameterValueToVariable(int graphOwnerRid, string key, Variable value)
	{
		if (!m_AzurGraphOwnerDict.TryGetValue(graphOwnerRid, out var value2))
		{
			return false;
		}
		GraphOwner graphOwner = value2.GetGraphOwner();
		switch (value.varType.Name)
		{
		case "String":
			if (value is Variable<string> variable2)
			{
				graphOwner.SetExposedParameterValue(key, variable2.value);
			}
			break;
		case "Int32":
			if (value is Variable<int> variable4)
			{
				graphOwner.SetExposedParameterValue(key, variable4.value);
			}
			break;
		case "Single":
			if (value is Variable<float> variable5)
			{
				graphOwner.SetExposedParameterValue(key, variable5.value);
			}
			break;
		case "Boolean":
			if (value is Variable<bool> variable3)
			{
				graphOwner.SetExposedParameterValue(key, variable3.value);
			}
			break;
		case "Vector3":
			if (value is Variable<Vector3> variable)
			{
				graphOwner.SetExposedParameterValue(key, variable.value);
			}
			break;
		}
		return true;
	}

	public bool SetExposedParameterValue<T>(int graphOwnerRid, string key, T value)
	{
		if (!m_AzurGraphOwnerDict.TryGetValue(graphOwnerRid, out var value2))
		{
			return false;
		}
		return value2.SetExposedParameterValue(key, value);
	}

	public bool GetExposedParameterValue<T>(int graphOwnerRid, string key, out T value)
	{
		value = default;
		if (!m_AzurGraphOwnerDict.TryGetValue(graphOwnerRid, out var value2))
		{
			return false;
		}
		return value2.GetExposedParameterValue<T>(key, out value);
	}

	public bool GetBlackBoardValue<T>(int graphOwnerRid, string key, out T value)
	{
		throw new NotImplementedException();
	}

	private bool ReleaseGraph(int graphRid)
	{
		return m_GraphManager.ReleaseGraph(graphRid);
	}

	protected virtual GraphOwner OnAddGraphOwner(GameObject obj)
	{
		return null;
	}

	private bool CreateGraph(string path, out int graphRid)
	{
		graphRid = 0;
		if (m_GraphManager.CreateGraph(path, out graphRid))
		{
			return true;
		}
		return false;
	}

	public bool GraphDispatch(int graphOwnerId, EGraphSendEventType eventType, VarList varList = null)
	{
		if (!GetAzurGraphOwner(graphOwnerId, out var azurGraphOwner))
		{
			return false;
		}
		if (azurGraphOwner.GetComponent(EOperateType.GraphSendEvent) is IGraphSendEventComponent graphSendEventComponent)
		{
			graphSendEventComponent.GraphDispatch(eventType, varList);
			return true;
		}
		return false;
	}

	public bool RegisterGraphEvent(int graphOwnerRid, EGraphSendEventType eventEnum, IEventDispatcher<EGraphSendEventType>.Listener listener)
	{
		if (!GetAzurGraphOwner(graphOwnerRid, out var azurGraphOwner))
		{
			return false;
		}
		if (azurGraphOwner.GetComponent(EOperateType.GraphSendEvent) is IGraphSendEventComponent graphSendEventComponent)
		{
			graphSendEventComponent.GraphRegister(eventEnum, listener);
			return true;
		}
		return false;
	}

	public bool UnRegisterGraphEvent(int graphOwnerRid, EGraphSendEventType eventEnum, IEventDispatcher<EGraphSendEventType>.Listener listener)
	{
		if (!GetAzurGraphOwner(graphOwnerRid, out var azurGraphOwner))
		{
			return false;
		}
		if (azurGraphOwner.GetComponent(EOperateType.GraphSendEvent) is IGraphSendEventComponent graphSendEventComponent)
		{
			graphSendEventComponent.GraphUnRegister(eventEnum, listener);
			return true;
		}
		return false;
	}

	public bool SetGraphOwnerParam(int graphOwnerRid, GraphOwnerSetParamData data)
	{
		if (GetAzurGraphOwner(graphOwnerRid, out var azurGraphOwner))
		{
			foreach (KeyValuePair<string, string> item in data.stringParamDict)
			{
				azurGraphOwner.GetGraphOwner().SetExposedParameterValue(item.Key, item.Value);
			}
			foreach (KeyValuePair<string, int> item2 in data.intParamDict)
			{
				azurGraphOwner.GetGraphOwner().SetExposedParameterValue(item2.Key, item2.Value);
			}
			foreach (KeyValuePair<string, float> item3 in data.floatParamDict)
			{
				azurGraphOwner.GetGraphOwner().SetExposedParameterValue(item3.Key, item3.Value);
			}
			foreach (KeyValuePair<string, bool> item4 in data.boolParamDict)
			{
				azurGraphOwner.GetGraphOwner().SetExposedParameterValue(item4.Key, item4.Value);
			}
		}
		return true;
	}
}
