using System;
using Azur.Gameplay.Core.Monitor;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.WorldAbility;
using Azur.Gameplay.WorldGraph.AzurGraphOwner;
using Cysharp.Threading.Tasks;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.StateMachines;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class WorldFSMSystem : BaseManualUpdateSystem, ITransmit
{
	private int m_UpdateInterval = 3;

	private EntityHandle m_EntityHandle;

	private GameObject m_OwnerObjCache;

	private int m_RecordFSMRid;

	public new uint objIndex { get; set; }

	public new int version { get; set; }

	private WorldEntity m_WorldEntity => m_EntityHandle?.GetEntity<WorldEntity>();

	private int m_FSMRid
	{
		get
		{
			return m_RecordFSMRid;
		}
		set
		{
			if (m_RecordFSMRid > 0 && value == 0)
			{
				GameRuntimeStats.WorldEntityAISystemCount--;
			}
			else if (m_RecordFSMRid == 0 && value > 0)
			{
				GameRuntimeStats.WorldEntityAISystemCount++;
			}
			m_RecordFSMRid = value;
			if (m_WorldEntity != null)
			{
				m_WorldEntity.worldData.SetCurrentFSMRid(m_RecordFSMRid);
			}
		}
	}

	public override string className { get; set; } = "WorldFSMSystem";

	public override bool isUpdateFrameAble { get; }

	public override int UpdateInterval => m_UpdateInterval;

	public override void OnReset()
	{
		RecycleFSM();
		base.OnReset();
	}

	public override async UniTask Initialize(EntityHandle entity)
	{
		m_EntityHandle = entity;
		m_OwnerObjCache = m_WorldEntity.transform.gameObject;
		if (entity.entity is WorldItemEntity)
		{
			m_UpdateInterval = 5;
		}
		else
		{
			m_UpdateInterval = 3;
		}
		try
		{
			InitFSM();
		}
		catch (Exception ex)
		{
			LogManager.LogError("单位[" + m_WorldEntity.worldData.GetWorldName() + "]FSM加载失败，错误原因见下条");
			MJLog.LogError(ex.ToString());
		}
	}

	public override void OnUpdateDeltaTime(float deltaTime)
	{
		if (m_FSMRid != 0)
		{
			AzurWorld.GraphOwnerMgr.Update(m_FSMRid, deltaTime * m_WorldEntity.timeScale);
		}
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		switch (type)
		{
		case ETransmitType.OverrideFSMParams:
			if (args is OverrideParamsData overrideParamsData && m_FSMRid != 0)
			{
				GraphHelper.OverrideGraphParams(m_FSMRid, overrideParamsData.intOverrideParamDict);
				GraphHelper.OverrideGraphParams(m_FSMRid, overrideParamsData.floatOverrideParamDict);
				GraphHelper.OverrideGraphParams(m_FSMRid, overrideParamsData.stringOverrideParamDict);
				GraphHelper.OverrideGraphParams(m_FSMRid, overrideParamsData.v3OverrideParamDict);
				GraphHelper.OverrideGraphParams(m_FSMRid, overrideParamsData.boolOverrideParamDict);
			}
			break;
		case ETransmitType.StartDisappear:
		{
			if (m_FSMRid == 0)
			{
				MJLog.LogError("目前只有状态机会改变WorldEntity的离场完成状态，但是这个时候没有状态机，说明出问题辣！{0}", m_WorldEntity.data.configName);
			}
			ModuleToEntityTagAbilityChange moduleToEntityTagAbilityChange2 = PoolManager.Instance.FastGet<ModuleToEntityTagAbilityChange>();
			moduleToEntityTagAbilityChange2.abilityPath = "disappearing";
			moduleToEntityTagAbilityChange2.module = ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.Graph;
			moduleToEntityTagAbilityChange2.moduleRid = m_FSMRid;
			m_WorldEntity.Transmit(ETransmitType.ModuleToEntityAddTagAbility, moduleToEntityTagAbilityChange2);
			moduleToEntityTagAbilityChange2.OnReset();
			PoolManager.Instance.FastRecycle(moduleToEntityTagAbilityChange2);
			break;
		}
		case ETransmitType.EndDisappear:
		{
			if (m_FSMRid == 0)
			{
				MJLog.LogError("目前只有状态机会改变WorldEntity的离场完成状态，但是这个时候没有状态机，说明出问题辣！{0}", m_WorldEntity.data.configName);
			}
			ModuleToEntityTagAbilityChange moduleToEntityTagAbilityChange = PoolManager.Instance.FastGet<ModuleToEntityTagAbilityChange>();
			moduleToEntityTagAbilityChange.abilityPath = "disappearing";
			moduleToEntityTagAbilityChange.module = ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.Graph;
			moduleToEntityTagAbilityChange.moduleRid = m_FSMRid;
			m_WorldEntity.Transmit(ETransmitType.ModuleToEntityRemoveTagAbility, moduleToEntityTagAbilityChange);
			moduleToEntityTagAbilityChange.OnReset();
			PoolManager.Instance.FastRecycle(moduleToEntityTagAbilityChange);
			break;
		}
		}
	}

	private void InitFSM()
	{
		TDWorldFsm tDData = GetTDData();
		if (tDData == null)
		{
			return;
		}
		if (m_WorldEntity != null)
		{
			TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(m_WorldEntity.worldData.spawnerId);
			if (data != null && data.ObjectType == EWorldObjectType.RepairItem)
			{
				return;
			}
		}
		AzurFsmGraphOwnerCreateData azurFsmGraphOwnerCreateData = PoolManager.Instance.FastGet<AzurFsmGraphOwnerCreateData>();
		azurFsmGraphOwnerCreateData.SetConfigId(tDData.id);
		azurFsmGraphOwnerCreateData.SetAttachObj(m_OwnerObjCache);
		azurFsmGraphOwnerCreateData.SetDeserializeCallback(OnFSMGraphDeserialize);
		azurFsmGraphOwnerCreateData.SetInitSuccessCallback(OnFSMGraphInitSuccess);
		azurFsmGraphOwnerCreateData.SetEntityEntity(m_EntityHandle);
		if (m_WorldEntity != null)
		{
			azurFsmGraphOwnerCreateData.SetGraphLoadPriority(m_WorldEntity.worldData.LoadPriority);
		}
		AzurWorld.GraphOwnerMgr.CreateAzurGraphOwner(azurFsmGraphOwnerCreateData, out var graphOwnerRid);
		m_FSMRid = graphOwnerRid;
		azurFsmGraphOwnerCreateData.OnReset();
		PoolManager.Instance.FastRecycle(azurFsmGraphOwnerCreateData);
	}

	private void RecycleFSM()
	{
		if (m_FSMRid != 0)
		{
			AzurWorld.GraphOwnerMgr.StopGraphOwner(m_FSMRid);
			m_FSMRid = 0;
		}
	}

	private void OnFSMGraphInitSuccess()
	{
		AzurWorld.GraphOwnerMgr.StartGraphOwner(m_FSMRid);
	}

	private void OnFSMGraphDeserialize()
	{
		if (!AzurWorld.GraphOwnerMgr.GetAzurGraphOwner(m_FSMRid, out var azurGraphOwner))
		{
			return;
		}
		TDWorldFsm tDData = GetTDData();
		if (!(tDData == null))
		{
			GraphHelper.SetWorldFSMParamData(tDData, azurGraphOwner.GetGraphOwner() as FSMOwner);
			if (m_WorldEntity.worldData.AIId > 0)
			{
				AzurWorld.GraphOwnerMgr.SetExposedParameterValue(m_FSMRid, "DefaultBevTree", m_WorldEntity.worldData.AIId);
			}
		}
	}

	private TDWorldFsm GetTDData()
	{
		WorldEntityData worldData = m_WorldEntity.worldData;
		if (worldData.fsmId <= 0)
		{
			return default;
		}
		return TDBaseTable<TDWorldFsmTable, TDWorldFsm, int>.GetData(worldData.fsmId);
	}

	public override bool CheckDirty()
	{
		return m_FSMRid != 0;
	}

	public override void OnManualUpdate(float deltaTime)
	{
		OnUpdateDeltaTime(deltaTime);
	}
}
