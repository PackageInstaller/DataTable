using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Azur.Gameplay.Rogue;

public class RogueRoomFlowController : RogueBaseController
{
	private RoomEntity m_RoomEntity;

	public RoomEntityData roomEntityData => m_RoomEntity?.data;

	public override void OnCreate()
	{
		m_RogueMgr.ListenNetMsg(CSProtoIDType.CSProtoRogueLikeDungeonEndSync, OnSocket_CSProtoRogueLikeDungeonEndSync);
		m_RogueMgr.RegisterEvent(ERogueEvent.ReqRestartCurRoom, OnReqRestartCurRoom);
		GameFlow.flowEvent.Listen(EGameFlowEvent.ScenePrepared, OnScenePrepared);
		GameFlow.flowEvent.Listen(EGameFlowEvent.TransferSceneComplete, OnScenePrepared);
	}

	public override void OnDispose()
	{
		m_RogueMgr.CancelNetMsg(CSProtoIDType.CSProtoRogueLikeDungeonEndSync, OnSocket_CSProtoRogueLikeDungeonEndSync);
		m_RogueMgr.UnregisterEvent(ERogueEvent.ReqRestartCurRoom, OnReqRestartCurRoom);
		GameFlow.flowEvent.Cancel(EGameFlowEvent.ScenePrepared, OnScenePrepared);
		GameFlow.flowEvent.Cancel(EGameFlowEvent.TransferSceneComplete, OnScenePrepared);
		ExitRoom();
	}

	public void Update(float deltaTime)
	{
		m_RoomEntity?.Update(deltaTime);
	}

	public void EnterRoom(RogueRoom roomMapData)
	{
		InitRoomEntity(roomMapData);
	}

	public void ExitRoom()
	{
		m_RoomEntity?.Dispose();
		m_RoomEntity = null;
		AzurWorld.service.map.ResetWorldMapData();
	}

	private void InitRoomEntity(RogueRoom roomMapData)
	{
		m_RoomEntity = new RoomEntity();
		RoomEntityData roomEntityData = new RoomEntityData();
		roomEntityData.roomMapData = roomMapData;
		m_RoomEntity.Create(roomEntityData);
	}

	public void EnsureEnemyGroupBattleWaveComponent(bool waveMode)
	{
		m_RoomEntity?.EnsureEnemyGroupBattleWaveComponent(waveMode);
	}

	private void OnSocket_CSProtoRogueLikeDungeonEndSync(int protoId, object netInfo)
	{
		if (netInfo is SCRogueLikeDungeonEndSync sCRogueLikeDungeonEndSync)
		{
			roomEntityData.settleType = (ERogueSettleType)sCRogueLikeDungeonEndSync.type;
			CampaignStatusType succ = (CampaignStatusType)sCRogueLikeDungeonEndSync.succ;
			ERogueSettleStatus eRogueSettleStatus = ERogueSettleStatus.None;
			switch (succ)
			{
			case CampaignStatusType.CstWin:
				eRogueSettleStatus = ERogueSettleStatus.Victory;
				break;
			case CampaignStatusType.CstLose:
			case CampaignStatusType.CstFinishQuit:
				eRogueSettleStatus = ERogueSettleStatus.Fail;
				break;
			}
			roomEntityData.settleStatus = eRogueSettleStatus;
			switch (eRogueSettleStatus)
			{
			case ERogueSettleStatus.Victory:
				EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.DungeonSettle, VarList.Get() < 3);
				break;
			case ERogueSettleStatus.Fail:
				EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.DungeonSettle, VarList.Get() < 4);
				break;
			}
			m_RogueMgr.Dispatch(ERogueEvent.RogueSettle, VarList.Get() < sCRogueLikeDungeonEndSync.type < (int)eRogueSettleStatus);
		}
	}

	private void OnReqRestartCurRoom(ERogueEvent ev, VarList data)
	{
		roomEntityData.roomVersion++;
	}

	private void OnScenePrepared(EGameFlowEvent eventEnum, VarList args)
	{
		m_RoomEntity?.ScenePrepared();
	}
}
