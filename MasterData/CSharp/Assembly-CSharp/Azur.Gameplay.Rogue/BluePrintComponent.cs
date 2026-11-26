using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.WorldElapse;
using Azur.Gameplay.WorldGraph;
using Azur.Gameplay.WorldGraph.AzurGraphOwner;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using UnityEngine;

namespace Azur.Gameplay.Rogue;

public class BluePrintComponent : BaseComponent
{
	private GameObject m_GraphObject;

	private GraphOwnerSetParamData m_SetParamData;

	private GameObject graphOwnerObject
	{
		get
		{
			if (m_GraphObject == null)
			{
				m_GraphObject = new GameObject("RogueGraph");
			}
			return m_GraphObject;
		}
	}

	protected override void OnCreate()
	{
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.EPauseWorld, OnPauseWorld);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.EResumeWorld, OnResumeWorld);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.EntityAliveStateChange, OnEntityAliveStateChange);
		m_RogueMgr.RegisterEvent(ERogueEvent.RogueSettle, OnRogueSettle);
		m_RogueMgr.RegisterEvent(ERogueEvent.RogueRefreshBlackboard, OnRogueRefreshBlackboard);
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.CutWorldEnd, OnFlowOver);
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.TransferSceneEnd, OnFlowOver);
		isSelfReadyForPlayLogic = false;
	}

	protected override void OnDispose()
	{
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.EPauseWorld, OnPauseWorld);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.EResumeWorld, OnResumeWorld);
		m_RogueMgr.UnregisterEvent(ERogueEvent.RogueSettle, OnRogueSettle);
		m_RogueMgr.UnregisterEvent(ERogueEvent.RogueRefreshBlackboard, OnRogueRefreshBlackboard);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.EntityAliveStateChange, OnEntityAliveStateChange);
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldEnd, OnFlowOver);
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.TransferSceneEnd, OnFlowOver);
		if (m_Data.graphOwnerRid != 0)
		{
			AzurWorld.GraphOwnerMgr.StopGraphOwner(m_Data.graphOwnerRid);
		}
		if (m_GraphObject != null)
		{
			Object.DestroyImmediate(m_GraphObject);
		}
		m_GraphObject = null;
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (m_Data.graphOwnerRid > 0)
		{
			AzurWorld.GraphOwnerMgr.Update(m_Data.graphOwnerRid, deltaTime);
		}
	}

	protected override void OnReadyForPlayLogic()
	{
		AzurWorld.GraphOwnerMgr.GraphDispatch(m_Data.graphOwnerRid, EGraphSendEventType.RogueReadyForPlay);
	}

	public override void OnEnd()
	{
		base.OnEnd();
		AzurWorld.GraphOwnerMgr.GraphDispatch(m_Data.graphOwnerRid, EGraphSendEventType.RogueEnd);
	}

	public void LoadBluePrint()
	{
		int sceneId = m_Data.sceneId;
		m_Data.dungeonSceneCfg = TDBaseTable<TDDungeonSceneTable, TDDungeonScene, int>.GetData(sceneId);
		if (m_Data.dungeonSceneCfg == null)
		{
			isSelfReadyForPlayLogic = true;
			return;
		}
		if (!RogueGraphParamUtil.InitGraphData(m_Data, ref m_SetParamData, m_Data.dungeonSceneCfg.blueprintId))
		{
			isSelfReadyForPlayLogic = true;
			return;
		}
		if (m_Data.graphOwnerRid != 0)
		{
			MJLog.LogError("[蓝图组件]同场景不应该同时加载多次蓝图！移除已加载的蓝图,已存在的蓝图id:{0}", m_Data.graphOwnerRid, ELogModule.Rogue);
			AzurWorld.GraphOwnerMgr.StopGraphOwner(m_Data.graphOwnerRid);
			m_Data.graphOwnerRid = 0;
		}
		AzurFlowGraphOwnerCreateData azurFlowGraphOwnerCreateData = PoolManager.Instance.FastGet<AzurFlowGraphOwnerCreateData>();
		azurFlowGraphOwnerCreateData.SetConfigId(m_Data.dungeonSceneCfg.blueprintId);
		azurFlowGraphOwnerCreateData.SetDeserializeCallback(OnGraphDeserialize);
		azurFlowGraphOwnerCreateData.SetInitSuccessCallback(OnGraphInitSuccess);
		azurFlowGraphOwnerCreateData.SetAttachObj(graphOwnerObject);
		AzurWorld.GraphOwnerMgr.CreateAzurGraphOwner(azurFlowGraphOwnerCreateData, out m_Data.graphOwnerRid);
		azurFlowGraphOwnerCreateData.OnReset();
		PoolManager.Instance.FastRecycle(azurFlowGraphOwnerCreateData);
		m_RogueMgr.DispatchEvent(ERogueEvent.BluePrintLoadEnd);
	}

	private void OnGraphDeserialize()
	{
		AzurWorld.GraphOwnerMgr.SetGraphOwnerParam(m_Data.graphOwnerRid, m_SetParamData);
	}

	private void OnGraphInitSuccess()
	{
		AzurWorld.GraphOwnerMgr.StartGraphOwner(m_Data.graphOwnerRid);
		AzurWorld.GraphOwnerMgr.GraphDispatch(m_Data.graphOwnerRid, EGraphSendEventType.RogueStart);
		isSelfReadyForPlayLogic = true;
	}

	private void OnPauseWorld(EWorldEvent eventEnum, VarList args)
	{
		if (AzurWorld.WorldElapseMgr.IsPaused(ETimePauseFlag.AI))
		{
			AzurWorld.GraphOwnerMgr.PauseGraphOwner(m_Data.graphOwnerRid);
		}
	}

	private void OnResumeWorld(EWorldEvent eventEnum, VarList args)
	{
		if (!AzurWorld.WorldElapseMgr.IsPaused(ETimePauseFlag.AI))
		{
			AzurWorld.GraphOwnerMgr.ResumeGraphOwner(m_Data.graphOwnerRid);
		}
	}

	private void OnEntityAliveStateChange(EWorldEvent ev, VarList data)
	{
		ulong uUId = data.GetUlong(0);
		AliveStateType aliveStateType = (AliveStateType)data.GetInt(1);
		EntityHandle monsterByUUID = EntityManager.GetMonsterByUUID(uUId);
		if (monsterByUUID != null && monsterByUUID.IsValid())
		{
			AliveEntity entity = monsterByUUID.GetEntity<AliveEntity>();
			if (aliveStateType == AliveStateType.ASTDead)
			{
				AzurWorld.GraphOwnerMgr.GraphDispatch(m_Data.graphOwnerRid, EGraphSendEventType.EntityDie, VarList.Get() < entity.data.entityId);
			}
		}
	}

	private void OnRogueSettle(ERogueEvent ev, VarList data)
	{
		uint num = data.GetUint(0);
		ERogueSettleStatus eRogueSettleStatus = (ERogueSettleStatus)data.GetInt(1);
		if (num == 0)
		{
			if (eRogueSettleStatus == ERogueSettleStatus.Victory)
			{
				AzurWorld.GraphOwnerMgr.GraphDispatch(m_Data.graphOwnerRid, EGraphSendEventType.RogueWin);
			}
			else
			{
				AzurWorld.GraphOwnerMgr.GraphDispatch(m_Data.graphOwnerRid, EGraphSendEventType.RogueLose);
			}
		}
	}

	private void OnRogueRefreshBlackboard(ERogueEvent ev, VarList data)
	{
		if (m_Data.graphOwnerRid != 0)
		{
			AzurWorld.GraphOwnerMgr.GraphDispatch(m_Data.graphOwnerRid, EGraphSendEventType.RefreshBlackboardValue, data);
		}
	}

	private void OnFlowOver(EGameFlowEvent id, VarList args)
	{
		if (m_Data.graphOwnerRid == 0)
		{
			LoadBluePrint();
		}
	}
}
