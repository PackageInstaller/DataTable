using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Monitor;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Flows;
using Azur.Gameplay.Table;
using Azur.Gameplay.WorldGraph;
using Azur.Gameplay.WorldGraph.AzurGraphOwner;
using Cysharp.Threading.Tasks;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class WorldAISystem : BaseManualUpdateSystem, ITransmit
{
	private int m_UpdateInterval = 3;

	private EntityHandle m_EntityHandle;

	private GameObject m_ownerObjCache;

	private string m_blueprintPath;

	private int m_WorldMapId;

	private int m_recordBlueprintRid;

	private bool m_ShouldSkipAIUpdateOnTransfer;

	private int m_recordBehaviourTreeRid;

	private bool m_OperateStartBlueprint;

	private bool m_OperateStartBevTree;

	private WorldEntity m_worldEntity => m_EntityHandle?.GetEntity<WorldEntity>();

	private int m_blueprintRid
	{
		get
		{
			return m_recordBlueprintRid;
		}
		set
		{
			if (m_recordBlueprintRid > 0 && value == 0)
			{
				GameRuntimeStats.WorldEntityAISystemCount--;
			}
			else if (m_recordBlueprintRid == 0 && value > 0)
			{
				GameRuntimeStats.WorldEntityAISystemCount++;
			}
			m_recordBlueprintRid = value;
		}
	}

	private int m_behaviourTreeRid
	{
		get
		{
			return m_recordBehaviourTreeRid;
		}
		set
		{
			if (m_recordBehaviourTreeRid > 0 && value == 0)
			{
				GameRuntimeStats.WorldEntityAISystemCount--;
			}
			else if (m_recordBehaviourTreeRid == 0 && value > 0)
			{
				GameRuntimeStats.WorldEntityAISystemCount++;
			}
			m_recordBehaviourTreeRid = value;
		}
	}

	public new uint objIndex { get; set; }

	public new int version { get; set; }

	public override string className { get; set; } = "WorldAISystem";

	public override bool isUpdateFrameAble { get; }

	public override int UpdateInterval => m_UpdateInterval;

	public override async UniTask Initialize(EntityHandle entity)
	{
		m_EntityHandle = entity;
		m_ownerObjCache = m_worldEntity.transform.gameObject;
		m_WorldMapId = m_worldEntity.worldData.worldMapId;
		WorldEntityData worldData = m_worldEntity.worldData;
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
			if (worldData.fsmId <= 0)
			{
				InitBevTree();
			}
		}
		catch (Exception exception)
		{
			LogManager.LogError("单位[" + m_worldEntity.worldData.GetWorldName() + "]行为树加载失败，错误原因见下条");
			Debug.LogException(exception);
		}
		try
		{
			InitBlueprint();
		}
		catch (Exception exception2)
		{
			LogManager.LogError("单位[" + m_worldEntity.worldData.GetWorldName() + "]蓝图功能加载失败，错误原因见下条");
			Debug.LogException(exception2);
		}
		if (m_worldEntity != null)
		{
			m_worldEntity.handler.AddOnShowActiveChangeHandler(OnEntityActive);
		}
		try
		{
			if (m_worldEntity is MonsterEntity { data: var data } monsterEntity && data != null && data.BelongGroup?.IsObjectControled == true)
			{
				MonsterData data2 = monsterEntity.data;
				if (data2 != null && data2.BelongGroup?.CurrentEnemyState == EWorldEnemyState.World && (GameFlow.CurRunningFlow == EFlowType.SameSceneTransfer || GameFlow.CurRunningFlow == EFlowType.SameSceneTransfer_Near))
				{
					m_ShouldSkipAIUpdateOnTransfer = true;
					GameFlow.flowEvent.Listen(EGameFlowEvent.TransferSceneComplete, OnTransferSceneComplete);
				}
			}
		}
		catch (Exception exception3)
		{
			Debug.LogException(exception3);
		}
	}

	private void OnEntityActive(bool active, int entityId)
	{
		_ = m_behaviourTreeRid;
		if (m_blueprintRid != 0)
		{
			if (active)
			{
				AzurWorld.GraphOwnerMgr.ResumeGraphOwner(m_blueprintRid);
			}
			else
			{
				AzurWorld.GraphOwnerMgr.PauseGraphOwner(m_blueprintRid);
			}
		}
	}

	private void OnTransferSceneComplete(EGameFlowEvent id, VarList args)
	{
		try
		{
			GameFlow.flowEvent.Cancel(EGameFlowEvent.TransferSceneComplete, OnTransferSceneComplete);
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
		m_ShouldSkipAIUpdateOnTransfer = false;
	}

	public void StartAI()
	{
	}

	public void StopAI()
	{
		AzurWorld.GraphOwnerMgr.StopGraphOwner(m_behaviourTreeRid);
		AzurWorld.GraphOwnerMgr.StopGraphOwner(m_blueprintRid);
	}

	public override void OnReset()
	{
		if (m_worldEntity != null)
		{
			m_worldEntity.handler.RemoveOnShowActiveChangeHandler(OnEntityActive);
		}
		if (m_ShouldSkipAIUpdateOnTransfer)
		{
			try
			{
				GameFlow.flowEvent.Cancel(EGameFlowEvent.TransferSceneComplete, OnTransferSceneComplete);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
			m_ShouldSkipAIUpdateOnTransfer = false;
		}
		if (m_behaviourTreeRid != 0)
		{
			AzurWorld.GraphOwnerMgr.StopGraphOwner(m_behaviourTreeRid);
			m_behaviourTreeRid = 0;
		}
		if (m_blueprintRid != 0)
		{
			AzurWorld.GraphOwnerMgr.StopGraphOwner(m_blueprintRid);
			m_blueprintRid = 0;
		}
		m_worldEntity.worldData.SetCurrentBevTreeID(0);
		m_worldEntity.worldData.SetCurrentBlueprintID(0);
		m_OperateStartBlueprint = false;
		m_OperateStartBevTree = false;
		base.OnReset();
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		switch (type)
		{
		case ETransmitType.BindGraphTarget:
		{
			BindGraphTargetArgs bindGraphTargetArgs = args as BindGraphTargetArgs;
			if (m_behaviourTreeRid != 0 && AzurWorld.GraphOwnerMgr.GetAzurGraphOwner(m_behaviourTreeRid, out var azurGraphOwner3))
			{
				azurGraphOwner3.GetGraphOwner().graphTarget = bindGraphTargetArgs.target;
			}
			if (m_blueprintRid != 0 && AzurWorld.GraphOwnerMgr.GetAzurGraphOwner(m_blueprintRid, out var azurGraphOwner4))
			{
				azurGraphOwner4.GetGraphOwner().graphTarget = bindGraphTargetArgs.target;
			}
			break;
		}
		case ETransmitType.OverrideBevTreeParams:
			if (args is OverrideParamsData overrideParamsData && m_behaviourTreeRid != 0)
			{
				GraphHelper.OverrideGraphParams(m_behaviourTreeRid, overrideParamsData.intOverrideParamDict);
				GraphHelper.OverrideGraphParams(m_behaviourTreeRid, overrideParamsData.floatOverrideParamDict);
				GraphHelper.OverrideGraphParams(m_behaviourTreeRid, overrideParamsData.stringOverrideParamDict);
				GraphHelper.OverrideGraphParams(m_behaviourTreeRid, overrideParamsData.v3OverrideParamDict);
				GraphHelper.OverrideGraphParams(m_behaviourTreeRid, overrideParamsData.boolOverrideParamDict);
				GraphHelper.OverrideGraphParams(m_behaviourTreeRid, overrideParamsData.listIntOverrideParamDict);
				GraphHelper.OverrideGraphParams(m_behaviourTreeRid, overrideParamsData.listFloatOverrideParamDict);
				GraphHelper.OverrideGraphParams(m_behaviourTreeRid, overrideParamsData.listStringOverrideParamDict);
				GraphHelper.OverrideGraphParams(m_behaviourTreeRid, overrideParamsData.listV3OverrideParamDict);
			}
			break;
		case ETransmitType.OverrideBlueprintParam:
		{
			if (args is OverrideParamsData overrideParamsData2 && m_blueprintRid != 0 && AzurWorld.GraphOwnerMgr.GetAzurGraphOwner(m_blueprintRid, out var _))
			{
				GraphHelper.OverrideGraphParams(m_blueprintRid, overrideParamsData2.intOverrideParamDict);
				GraphHelper.OverrideGraphParams(m_blueprintRid, overrideParamsData2.floatOverrideParamDict);
				GraphHelper.OverrideGraphParams(m_blueprintRid, overrideParamsData2.stringOverrideParamDict);
				GraphHelper.OverrideGraphParams(m_blueprintRid, overrideParamsData2.v3OverrideParamDict);
				GraphHelper.OverrideGraphParams(m_blueprintRid, overrideParamsData2.boolOverrideParamDict);
			}
			break;
		}
		case ETransmitType.GraphOwnerOperate:
		{
			GraphOwnerOperateData graphOwnerOperateData = args as GraphOwnerOperateData;
			if (graphOwnerOperateData.graphOwnerType == GraphOwnerOperateData.GraphOwnerType.flow)
			{
				if (graphOwnerOperateData.operateType == GraphOwnerOperateData.OperateType.Pause)
				{
					AzurWorld.GraphOwnerMgr.PauseGraphOwner(m_blueprintRid);
				}
				if (graphOwnerOperateData.operateType == GraphOwnerOperateData.OperateType.Resume)
				{
					AzurWorld.GraphOwnerMgr.ResumeGraphOwner(m_blueprintRid);
				}
				if (graphOwnerOperateData.operateType == GraphOwnerOperateData.OperateType.Stop)
				{
					if (m_blueprintRid == 0)
					{
						break;
					}
					AzurWorld.GraphOwnerMgr.StopGraphOwner(m_blueprintRid);
					m_blueprintRid = 0;
					m_OperateStartBlueprint = false;
					m_worldEntity.worldData.SetCurrentBlueprintID(0);
				}
				if (graphOwnerOperateData.operateType == GraphOwnerOperateData.OperateType.Start)
				{
					if (m_blueprintRid == 0)
					{
						break;
					}
					if (AzurWorld.GraphOwnerMgr.GetAzurGraphOwner(m_blueprintRid, out var azurGraphOwner))
					{
						m_OperateStartBlueprint = true;
						AzurGraphOwnerBase.EAzurGraphOwnerStatus status = azurGraphOwner.GetStatus();
						if (status == AzurGraphOwnerBase.EAzurGraphOwnerStatus.InitEnd || (status == AzurGraphOwnerBase.EAzurGraphOwnerStatus.Pause && azurGraphOwner.CheckInitialized()))
						{
							StartBlueprint();
						}
					}
				}
			}
			if (graphOwnerOperateData.graphOwnerType != GraphOwnerOperateData.GraphOwnerType.behaviourTree)
			{
				break;
			}
			if (graphOwnerOperateData.operateType == GraphOwnerOperateData.OperateType.Pause)
			{
				AzurWorld.GraphOwnerMgr.PauseGraphOwner(m_behaviourTreeRid);
			}
			if (graphOwnerOperateData.operateType == GraphOwnerOperateData.OperateType.Resume)
			{
				AzurWorld.GraphOwnerMgr.ResumeGraphOwner(m_behaviourTreeRid);
			}
			if (graphOwnerOperateData.operateType == GraphOwnerOperateData.OperateType.Stop)
			{
				if (m_behaviourTreeRid == 0)
				{
					break;
				}
				AzurWorld.GraphOwnerMgr.StopGraphOwner(m_behaviourTreeRid);
				m_behaviourTreeRid = 0;
				m_OperateStartBevTree = false;
				m_worldEntity.worldData.SetCurrentBevTreeOwnerRID(0);
				m_worldEntity.worldData.SetCurrentBevTreeID(0);
			}
			if (graphOwnerOperateData.operateType != GraphOwnerOperateData.OperateType.Start || m_behaviourTreeRid == 0 || !AzurWorld.GraphOwnerMgr.GetAzurGraphOwner(m_behaviourTreeRid, out var azurGraphOwner2))
			{
				break;
			}
			m_OperateStartBevTree = true;
			switch (azurGraphOwner2.GetStatus())
			{
			case AzurGraphOwnerBase.EAzurGraphOwnerStatus.Pause:
				if (!azurGraphOwner2.CheckInitialized())
				{
					break;
				}
				goto case AzurGraphOwnerBase.EAzurGraphOwnerStatus.InitEnd;
			case AzurGraphOwnerBase.EAzurGraphOwnerStatus.InitEnd:
				StartBevTree();
				break;
			}
			break;
		}
		case ETransmitType.SetWorldAIBevTree:
		{
			CommonArgs commonArgs = args as CommonArgs;
			if (commonArgs.TryGetValue<int>("BevTreeId", out var value) && TDBaseTable<TDWorldAiTable, TDWorldAi, int>.GetData(value) != null)
			{
				if (m_behaviourTreeRid != 0 && value == m_worldEntity.worldData.CurrentBevTreeID)
				{
					break;
				}
				if (m_behaviourTreeRid != 0)
				{
					AzurWorld.GraphOwnerMgr.StopGraphOwner(m_behaviourTreeRid);
					m_OperateStartBevTree = false;
					m_behaviourTreeRid = 0;
					m_worldEntity.worldData.SetCurrentBevTreeOwnerRID(0);
					m_worldEntity.worldData.SetCurrentBevTreeID(0);
				}
				InitBevTree(value);
			}
			if (commonArgs.TryGetValue<int>("BlueprintId", out var value2) && TDBaseTable<TDWorldBlueprintTable, TDWorldBlueprint, int>.GetData(value2) != null && (m_blueprintRid == 0 || value2 != m_worldEntity.worldData.CurrentBlueprintID))
			{
				if (m_blueprintRid != 0)
				{
					AzurWorld.GraphOwnerMgr.StopGraphOwner(m_blueprintRid);
					m_blueprintRid = 0;
					m_OperateStartBlueprint = false;
					m_worldEntity.worldData.SetCurrentBlueprintID(0);
				}
				InitBlueprint(value2);
			}
			break;
		}
		case ETransmitType.SendAzurGraphEvent:
			if (!(args is AzurGraphOwnerEventData azurGraphOwnerEventData))
			{
				break;
			}
			if (azurGraphOwnerEventData.azurGraphEventType == AzurGraphOwnerEventData.EAzurGraphEventType.CallElevator)
			{
				if (m_blueprintRid == 0)
				{
					break;
				}
				AzurWorld.GraphOwnerMgr.GraphDispatch(m_blueprintRid, EGraphSendEventType.CallElevator, azurGraphOwnerEventData.varList);
			}
			if (azurGraphOwnerEventData.azurGraphEventType == AzurGraphOwnerEventData.EAzurGraphEventType.MoveElevator)
			{
				if (m_blueprintRid == 0)
				{
					break;
				}
				AzurWorld.GraphOwnerMgr.GraphDispatch(m_blueprintRid, EGraphSendEventType.StartElevator, azurGraphOwnerEventData.varList);
			}
			if (azurGraphOwnerEventData.azurGraphEventType == AzurGraphOwnerEventData.EAzurGraphEventType.RepairWorldItem && m_blueprintRid != 0)
			{
				AzurWorld.GraphOwnerMgr.GraphDispatch(m_blueprintRid, EGraphSendEventType.RepairWorldItem, azurGraphOwnerEventData.varList);
			}
			break;
		}
	}

	private void StartBevTree()
	{
		if (m_behaviourTreeRid != 0)
		{
			if (m_worldEntity is MonsterEntity { data: { BelongGroup: var belongGroup } } && belongGroup?.CurrentEnemyState == EWorldEnemyState.ChestEnemy)
			{
				m_OperateStartBevTree = false;
				return;
			}
			AzurWorld.GraphOwnerMgr.StartGraphOwner(m_behaviourTreeRid);
			m_OperateStartBevTree = false;
			ForceManualUpdateNextFrame();
		}
	}

	private void InitBevTree(int aiID = 0)
	{
		WorldEntityData worldData = m_worldEntity.worldData;
		if (aiID == 0)
		{
			aiID = worldData.AIId;
		}
		if (aiID <= 0)
		{
			return;
		}
		TDWorldAi data = TDBaseTable<TDWorldAiTable, TDWorldAi, int>.GetData(aiID);
		if (!(data == null))
		{
			if (string.IsNullOrEmpty(data.GetPath()))
			{
				Debug.LogError(StringTool.Format("行为树配置数据 {0} 没有配置行为树文件", aiID));
				return;
			}
			m_worldEntity.worldData.SetCurrentBevTreeID(aiID);
			AzurBehaviourTreeGraphOwnerCreateData azurBehaviourTreeGraphOwnerCreateData = PoolManager.Instance.FastGet<AzurBehaviourTreeGraphOwnerCreateData>();
			azurBehaviourTreeGraphOwnerCreateData.SetAttachObj(m_ownerObjCache);
			azurBehaviourTreeGraphOwnerCreateData.SetConfigId(aiID);
			azurBehaviourTreeGraphOwnerCreateData.SetEntityEntity(m_EntityHandle);
			azurBehaviourTreeGraphOwnerCreateData.SetInitSuccessCallback(OnBehaviourTreeInitSuccess);
			azurBehaviourTreeGraphOwnerCreateData.SetDeserializeCallback(OnBehaviourTreeDeserialize);
			azurBehaviourTreeGraphOwnerCreateData.SetGraphLoadPriority(m_worldEntity.worldData.LoadPriority);
			AzurWorld.GraphOwnerMgr.CreateAzurGraphOwner(azurBehaviourTreeGraphOwnerCreateData, out var graphOwnerRid);
			m_behaviourTreeRid = graphOwnerRid;
			m_worldEntity.worldData.SetCurrentBevTreeOwnerRID(m_behaviourTreeRid);
			azurBehaviourTreeGraphOwnerCreateData.OnReset();
			PoolManager.Instance.FastRecycle(azurBehaviourTreeGraphOwnerCreateData);
		}
	}

	private void OnBehaviourTreeDeserialize()
	{
	}

	private void OnBehaviourTreeInitSuccess()
	{
		if (m_worldEntity?.worldData?.disableGraphAutoStart != true || m_OperateStartBevTree)
		{
			StartBevTree();
		}
	}

	private void StartBlueprint()
	{
		if (m_blueprintRid != 0)
		{
			AzurWorld.GraphOwnerMgr.StartGraphOwner(m_blueprintRid);
			m_OperateStartBlueprint = false;
			ForceManualUpdateNextFrame();
		}
	}

	private void InitBlueprint(int blueprintId = 0)
	{
		WorldEntityData worldData = m_worldEntity.worldData;
		if (blueprintId == 0)
		{
			blueprintId = worldData.BlueprintId;
		}
		if (blueprintId <= 0)
		{
			return;
		}
		TDWorldBlueprint data = TDBaseTable<TDWorldBlueprintTable, TDWorldBlueprint, int>.GetData(blueprintId);
		if (data == null)
		{
			Debug.LogError(StringTool.Format("大世界对象 {0} 不存在id为 {1} 的蓝图配置", worldData.GetWorldName(), blueprintId));
		}
		else if (data.path.Length != 0)
		{
			m_blueprintPath = data.path[0];
			if (!string.IsNullOrEmpty(m_blueprintPath))
			{
				worldData.SetCurrentBlueprintID(blueprintId);
				AzurFlowGraphOwnerCreateData azurFlowGraphOwnerCreateData = PoolManager.Instance.FastGet<AzurFlowGraphOwnerCreateData>();
				azurFlowGraphOwnerCreateData.SetAttachObj(m_ownerObjCache);
				azurFlowGraphOwnerCreateData.SetConfigId(blueprintId);
				azurFlowGraphOwnerCreateData.SetEntityEntity(m_EntityHandle);
				azurFlowGraphOwnerCreateData.SetInitSuccessCallback(OnInitFlowGraphSuccess);
				azurFlowGraphOwnerCreateData.SetDeserializeCallback(OnFlowGraphDeserialize);
				azurFlowGraphOwnerCreateData.SetGraphLoadPriority(m_worldEntity.worldData.LoadPriority);
				AzurWorld.GraphOwnerMgr.CreateAzurGraphOwner(azurFlowGraphOwnerCreateData, out var graphOwnerRid);
				m_blueprintRid = graphOwnerRid;
				m_worldEntity.worldData.SetCurrentBlueprintRID(graphOwnerRid);
				azurFlowGraphOwnerCreateData.OnReset();
				PoolManager.Instance.FastRecycle(azurFlowGraphOwnerCreateData);
			}
		}
	}

	private void OnInitFlowGraphSuccess()
	{
		if (m_worldEntity?.worldData?.disableGraphAutoStart != true || m_OperateStartBlueprint)
		{
			StartBlueprint();
		}
	}

	private void OnFlowGraphDeserialize()
	{
	}

	public override void OnUpdateDeltaTime(float deltaTime)
	{
		if (!m_ShouldSkipAIUpdateOnTransfer)
		{
			AzurWorld.GraphOwnerMgr.Update(m_blueprintRid, deltaTime * m_worldEntity.timeScale);
			AzurWorld.GraphOwnerMgr.Update(m_behaviourTreeRid, deltaTime * m_worldEntity.timeScale);
		}
	}

	public override bool CheckDirty()
	{
		if (m_blueprintRid == 0)
		{
			return m_behaviourTreeRid != 0;
		}
		return true;
	}

	public override void OnManualUpdate(float deltaTime)
	{
		OnUpdateDeltaTime(deltaTime);
	}

	public void ForceManualUpdateNextFrame()
	{
		IsNeedUpdate = true;
		if (ManagedIndex != -1)
		{
			m_worldEntity?.ManualUpdateHost?.RequestForceUpdate(ManagedIndex);
		}
	}
}
