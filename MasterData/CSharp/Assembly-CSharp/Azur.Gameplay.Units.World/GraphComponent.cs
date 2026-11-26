using Azur.Gameplay.Config;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Table;
using Azur.Gameplay.WorldGraph.AzurGraphOwner;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay.Units.World;

public class GraphComponent : AzurUnitComponent, IWorldUnitViewLifeCycle, IUnitComponentWorldUpdate, IUnitBaseUpdate<IUnitComponentWorldUpdate>, IWorldUnitUpdateOwner
{
	public enum EOperateType
	{
		Pause,
		Resume,
		Stop
	}

	public enum EGraphType
	{
		FSM,
		BehaviourTree,
		Blueprint
	}

	private IPropertyVariable m_PropertyVariable;

	private int m_FSMId;

	private int m_AIId;

	private int m_BlueprintId;

	private int m_BehaviourTreeRId;

	private int m_FSMRId;

	private int m_BlueprintRId;

	private WorldNpc m_WorldUnit;

	private ulong m_UnitId;

	private GameObject m_GraphOwner;

	private TDWorldmap m_WorldmapConfig;

	private TDWorldSpawner m_WorldSpawnerConfig;

	private GameObject GetGraphOwner
	{
		get
		{
			if (!m_GraphOwner)
			{
				m_GraphOwner = new GameObject($"Graph_{m_WorldUnit.WorldMapId}-{m_WorldUnit.SpawnerId}");
				AzurWorld.Instance.SetGameObjectAttachToNode(m_GraphOwner, "[Node-NPC]");
			}
			return m_GraphOwner;
		}
	}

	bool IUnitComponentWorldUpdate.FollowOwnerUpdateLod => true;

	protected override void OnCreate()
	{
		m_WorldUnit = m_Target as WorldNpc;
		m_UnitId = m_WorldUnit?.id ?? 0;
	}

	protected override void OnDispose()
	{
		OnClear();
	}

	public void Init()
	{
		m_WorldmapConfig = TDWorldmapTable.GetData(m_WorldUnit.WorldMapId, AzurWorld.Instance.CurWorldId);
		m_WorldSpawnerConfig = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(m_WorldUnit.SpawnerId);
		m_FSMId = GetFSMId();
		m_AIId = GetAIId();
		m_BlueprintId = GetBlueprintId();
		if (m_FSMId == 1002)
		{
			m_FSMId = 9999;
		}
		if (m_AIId == 14)
		{
			m_AIId = 17;
		}
	}

	private int GetFSMId()
	{
		if (m_WorldmapConfig != null)
		{
			return m_WorldmapConfig.fsm;
		}
		return m_WorldSpawnerConfig.fsm;
	}

	private int GetAIId()
	{
		if (m_WorldmapConfig != null && m_WorldmapConfig.aiTree > 0)
		{
			return m_WorldmapConfig.aiTree;
		}
		return m_WorldSpawnerConfig.aiTree;
	}

	private int GetBlueprintId()
	{
		if (!(m_WorldmapConfig != null))
		{
			return m_WorldSpawnerConfig.blueprint;
		}
		return m_WorldmapConfig.blueprint;
	}

	public bool SetExposedParameter<T>(string key, T value)
	{
		SetFsmExposedParameter(key, value);
		SetBehaviourTreeExposedParameter(key, value);
		SetBlueprintExposedParameter(key, value);
		return true;
	}

	public bool SwitchFSM(int fsmId)
	{
		if (!GetGraphOwner || fsmId == 0)
		{
			return false;
		}
		if (m_FSMId == fsmId)
		{
			return true;
		}
		DisposeFSM();
		m_FSMId = fsmId;
		return CreateFSM();
	}

	public bool SwitchAI(int aiId)
	{
		if (!GetGraphOwner || aiId == 0)
		{
			return false;
		}
		if (m_AIId == aiId && m_BehaviourTreeRId != 0)
		{
			return true;
		}
		DisposeAI();
		m_AIId = aiId;
		return CreateAI();
	}

	public bool SwitchBlueprint(int blueprintId)
	{
		if (!GetGraphOwner || blueprintId == 0)
		{
			return false;
		}
		if (m_BlueprintId == blueprintId)
		{
			return true;
		}
		DisposeBlueprint();
		m_BlueprintId = blueprintId;
		return CreateBlueprint();
	}

	public bool OperateFSM(EOperateType type)
	{
		if (m_FSMRId == 0)
		{
			return false;
		}
		return type switch
		{
			EOperateType.Pause => AzurWorld.GraphOwnerMgr.PauseGraphOwner(m_FSMRId), 
			EOperateType.Resume => AzurWorld.GraphOwnerMgr.ResumeGraphOwner(m_FSMRId), 
			EOperateType.Stop => DisposeFSM(), 
			_ => false, 
		};
	}

	public bool OperateBlueprint(EOperateType type)
	{
		if (m_BlueprintRId == 0)
		{
			return false;
		}
		return type switch
		{
			EOperateType.Pause => AzurWorld.GraphOwnerMgr.PauseGraphOwner(m_BlueprintRId), 
			EOperateType.Resume => AzurWorld.GraphOwnerMgr.ResumeGraphOwner(m_BlueprintRId), 
			EOperateType.Stop => DisposeBlueprint(), 
			_ => false, 
		};
	}

	public bool OperateGraph(EGraphType type, EOperateType operateType)
	{
		switch (type)
		{
		case EGraphType.BehaviourTree:
			OperateAI(operateType);
			break;
		case EGraphType.Blueprint:
			OperateBlueprint(operateType);
			break;
		case EGraphType.FSM:
			OperateFSM(operateType);
			break;
		}
		return true;
	}

	public bool OperateAI(EOperateType type)
	{
		if (m_BehaviourTreeRId == 0)
		{
			return false;
		}
		return type switch
		{
			EOperateType.Pause => AzurWorld.GraphOwnerMgr.PauseGraphOwner(m_BehaviourTreeRId), 
			EOperateType.Resume => AzurWorld.GraphOwnerMgr.ResumeGraphOwner(m_BehaviourTreeRId), 
			EOperateType.Stop => DisposeAI(), 
			_ => false, 
		};
	}

	public bool SetFsmExposedParameter<T>(string key, T value)
	{
		if (m_FSMRId == 0)
		{
			return false;
		}
		return AzurWorld.GraphOwnerMgr.SetExposedParameterValue(m_FSMRId, key, value);
	}

	public bool SetBehaviourTreeExposedParameter<T>(string key, T value)
	{
		if (m_BehaviourTreeRId == 0)
		{
			return false;
		}
		return AzurWorld.GraphOwnerMgr.SetExposedParameterValue(m_BehaviourTreeRId, key, value);
	}

	public bool SetBlueprintExposedParameter<T>(string key, T value)
	{
		if (m_BlueprintRId == 0)
		{
			return false;
		}
		return AzurWorld.GraphOwnerMgr.SetExposedParameterValue(m_BlueprintRId, key, value);
	}

	private bool CreateFSM()
	{
		if (m_FSMRId != 0)
		{
			return false;
		}
		if (m_FSMId == 0)
		{
			return false;
		}
		AzurFsmGraphOwnerCreateData azurFsmGraphOwnerCreateData = PoolManager.Instance.FastGet<AzurFsmGraphOwnerCreateData>();
		azurFsmGraphOwnerCreateData.SetConfigId(m_FSMId);
		azurFsmGraphOwnerCreateData.SetUnitId(m_UnitId);
		azurFsmGraphOwnerCreateData.SetAttachObj(GetGraphOwner);
		azurFsmGraphOwnerCreateData.SetDeserializeCallback(OnFSMGraphDeserialize);
		azurFsmGraphOwnerCreateData.SetInitSuccessCallback(OnFSMGraphInitSuccess);
		azurFsmGraphOwnerCreateData.SetPropertyVariable(GetPropertyVariable());
		AzurWorld.GraphOwnerMgr.CreateAzurGraphOwner(azurFsmGraphOwnerCreateData, out m_FSMRId);
		azurFsmGraphOwnerCreateData.OnReset();
		PoolManager.Instance.FastRecycle(azurFsmGraphOwnerCreateData);
		return true;
	}

	private bool DisposeFSM()
	{
		if (m_FSMRId == 0)
		{
			return false;
		}
		bool result = AzurWorld.GraphOwnerMgr.StopGraphOwner(m_FSMRId);
		m_FSMRId = 0;
		return result;
	}

	private void OnFSMGraphDeserialize()
	{
		AzurWorld.GraphOwnerMgr.SetExposedParameterValue(m_FSMRId, "DefaultBevTree", m_AIId);
	}

	private void OnFSMGraphInitSuccess()
	{
		AzurWorld.GraphOwnerMgr.StartGraphOwner(m_FSMRId);
	}

	private bool CreateAI()
	{
		if (m_BehaviourTreeRId != 0)
		{
			return false;
		}
		if (m_AIId == 0)
		{
			return false;
		}
		AzurBehaviourTreeGraphOwnerCreateData azurBehaviourTreeGraphOwnerCreateData = PoolManager.Instance.FastGet<AzurBehaviourTreeGraphOwnerCreateData>();
		azurBehaviourTreeGraphOwnerCreateData.SetAttachObj(GetGraphOwner);
		azurBehaviourTreeGraphOwnerCreateData.SetConfigId(m_AIId);
		azurBehaviourTreeGraphOwnerCreateData.SetUnitId(m_UnitId);
		azurBehaviourTreeGraphOwnerCreateData.SetInitSuccessCallback(OnBehaviourTreeInitSuccess);
		azurBehaviourTreeGraphOwnerCreateData.SetDeserializeCallback(OnBehaviourTreeDeserialize);
		azurBehaviourTreeGraphOwnerCreateData.SetPropertyVariable(GetPropertyVariable());
		AzurWorld.GraphOwnerMgr.CreateAzurGraphOwner(azurBehaviourTreeGraphOwnerCreateData, out m_BehaviourTreeRId);
		azurBehaviourTreeGraphOwnerCreateData.OnReset();
		PoolManager.Instance.FastRecycle(azurBehaviourTreeGraphOwnerCreateData);
		return true;
	}

	private bool DisposeAI()
	{
		if (m_BehaviourTreeRId == 0)
		{
			return false;
		}
		bool result = AzurWorld.GraphOwnerMgr.StopGraphOwner(m_BehaviourTreeRId);
		m_BehaviourTreeRId = 0;
		return result;
	}

	private void OnBehaviourTreeDeserialize()
	{
	}

	private void OnBehaviourTreeInitSuccess()
	{
		AzurWorld.GraphOwnerMgr.StartGraphOwner(m_BehaviourTreeRId);
	}

	private bool CreateBlueprint()
	{
		if (m_BlueprintRId != 0)
		{
			return false;
		}
		if (m_BlueprintId == 0)
		{
			return false;
		}
		AzurFlowGraphOwnerCreateData azurFlowGraphOwnerCreateData = PoolManager.Instance.FastGet<AzurFlowGraphOwnerCreateData>();
		azurFlowGraphOwnerCreateData.SetAttachObj(GetGraphOwner);
		azurFlowGraphOwnerCreateData.SetConfigId(m_BlueprintId);
		azurFlowGraphOwnerCreateData.SetUnitId(m_UnitId);
		azurFlowGraphOwnerCreateData.SetInitSuccessCallback(OnInitFlowGraphSuccess);
		azurFlowGraphOwnerCreateData.SetDeserializeCallback(OnFlowGraphDeserialize);
		azurFlowGraphOwnerCreateData.SetPropertyVariable(GetPropertyVariable());
		AzurWorld.GraphOwnerMgr.CreateAzurGraphOwner(azurFlowGraphOwnerCreateData, out m_BlueprintRId);
		azurFlowGraphOwnerCreateData.OnReset();
		PoolManager.Instance.FastRecycle(azurFlowGraphOwnerCreateData);
		return true;
	}

	private bool DisposeBlueprint()
	{
		if (m_BlueprintRId == 0)
		{
			return false;
		}
		bool result = AzurWorld.GraphOwnerMgr.StopGraphOwner(m_BlueprintRId);
		m_BlueprintRId = 0;
		return result;
	}

	private void OnFlowGraphDeserialize()
	{
	}

	private void OnInitFlowGraphSuccess()
	{
		AzurWorld.GraphOwnerMgr.StartGraphOwner(m_BlueprintRId);
	}

	protected override void OnWorldUpdate(float deltaTime)
	{
		if (m_BehaviourTreeRId != 0)
		{
			AzurWorld.GraphOwnerMgr.Update(m_BehaviourTreeRId, deltaTime);
		}
		if (m_FSMRId != 0)
		{
			AzurWorld.GraphOwnerMgr.Update(m_FSMRId, deltaTime);
		}
		if (m_BlueprintRId != 0)
		{
			AzurWorld.GraphOwnerMgr.Update(m_BlueprintRId, deltaTime);
		}
	}

	private void OnClear()
	{
		DestroyGraphAttachedGameObject();
		m_WorldUnit = null;
		m_UnitId = 0uL;
	}

	private void DestroyGraphAttachedGameObject()
	{
		if ((bool)m_GraphOwner)
		{
			Object.Destroy(m_GraphOwner);
		}
		m_GraphOwner = null;
	}

	private IPropertyVariable GetPropertyVariable()
	{
		if (m_WorldUnit == null)
		{
			return null;
		}
		return m_WorldUnit.PropertyVariable;
	}

	public void OnPreWorldUnitViewCreate()
	{
	}

	public void OnPostWorldUnitViewCreate()
	{
		CreateFSM();
		CreateAI();
		CreateBlueprint();
	}

	public void OnPreWorldUnitViewDestroy()
	{
		DisposeFSM();
		DisposeAI();
		DisposeBlueprint();
		DestroyGraphAttachedGameObject();
	}

	public void OnPostWorldUnitViewDestroy()
	{
	}

	private int GetModuleRId(EGraphType graphType)
	{
		return graphType switch
		{
			EGraphType.FSM => m_FSMRId, 
			EGraphType.BehaviourTree => m_BehaviourTreeRId, 
			EGraphType.Blueprint => m_BlueprintRId, 
			_ => 0, 
		};
	}

	public void AddTagAbility(string name, EGraphType graphType)
	{
		int moduleRId = GetModuleRId(graphType);
		if (moduleRId != 0)
		{
			TagAbilityComponent.ModuleToUnitTagAbilityChange args = new TagAbilityComponent.ModuleToUnitTagAbilityChange
			{
				abilityPath = name,
				module = TagAbilityComponent.ModuleToUnitTagAbilityChange.ETagAbilityChangeModule.Graph,
				moduleRid = moduleRId
			};
			m_WorldUnit?.ModuleAddTagAbility(in args);
		}
	}

	public void RemoveTagAbility(string name, EGraphType graphType)
	{
		int moduleRId = GetModuleRId(graphType);
		if (moduleRId != 0)
		{
			TagAbilityComponent.ModuleToUnitTagAbilityChange args = new TagAbilityComponent.ModuleToUnitTagAbilityChange
			{
				abilityPath = name,
				module = TagAbilityComponent.ModuleToUnitTagAbilityChange.ETagAbilityChangeModule.Graph,
				moduleRid = moduleRId
			};
			m_WorldUnit?.ModuleRemoveTagAbility(in args);
		}
	}

	UnitUpdateBucketConfig IUnitBaseUpdate<IUnitComponentWorldUpdate>.GetUpdateBucketConfig()
	{
		return UnitUpdateBucketConfig.CreateRoundRobin(8, accumulateDeltaTimePerElement: true, shouldCheckDirty: false, accumulateDeltaTimeWhenLodSkipped: true);
	}

	void IUnitBaseUpdate<IUnitComponentWorldUpdate>.Update(in UpdateContext context)
	{
		OnWorldUpdate(context.deltaTime);
	}
}
