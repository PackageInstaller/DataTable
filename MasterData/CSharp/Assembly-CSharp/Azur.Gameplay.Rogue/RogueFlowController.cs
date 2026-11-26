using Azur.Gameplay.Log;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Azur.Gameplay.Rogue;

public class RogueFlowController : RogueBaseController
{
	private RogueRunTimeData m_RogueRunTimeData;

	private RogueRoomFlowController m_RogueRoomFlowController;

	public RogueRunTimeData rogueRunTimeData => m_RogueRunTimeData;

	public RoomEntityData roomEntityData => m_RogueRoomFlowController?.roomEntityData;

	public override void OnCreate()
	{
		m_RogueRoomFlowController = new RogueRoomFlowController();
		m_RogueRoomFlowController.Create();
	}

	public override void OnDispose()
	{
		m_RogueRoomFlowController.Dispose();
		m_RogueRoomFlowController = null;
		m_RogueRunTimeData.OnReset();
		m_RogueRunTimeData = null;
	}

	public void Update(float deltaTime)
	{
		m_RogueRoomFlowController?.Update(deltaTime);
	}

	public void EnterRogue()
	{
		m_RogueMgr.ListenNetMsg(CSProtoIDType.CSProtoRogueLikeGraphInfoSync, OnSocket_CSProtoRogueLikeGraphInfoSync);
		m_RogueMgr.ListenNetMsg(CSProtoIDType.CSProtoRogueLikeGraphInfoUpdate, OnSocket_CSProtoRogueLikeGraphInfoUpdate);
		m_RogueMgr.ListenNetMsg(CSProtoIDType.CSProtoRogueLikeCarpDragonSync, OnSocket_CSProtoRogueLikeCarpDragonSync);
		m_RogueMgr.ListenNetMsg(CSProtoIDType.CSProtoRogueLikeEventSync, OnSocket_CSProtoRogueLikeEventSync);
	}

	public void ExitRogue()
	{
		m_RogueMgr.CancelNetMsg(CSProtoIDType.CSProtoRogueLikeGraphInfoSync, OnSocket_CSProtoRogueLikeGraphInfoSync);
		m_RogueMgr.CancelNetMsg(CSProtoIDType.CSProtoRogueLikeGraphInfoUpdate, OnSocket_CSProtoRogueLikeGraphInfoUpdate);
		m_RogueMgr.CancelNetMsg(CSProtoIDType.CSProtoRogueLikeCarpDragonSync, OnSocket_CSProtoRogueLikeCarpDragonSync);
		m_RogueMgr.CancelNetMsg(CSProtoIDType.CSProtoRogueLikeEventSync, OnSocket_CSProtoRogueLikeEventSync);
	}

	public void SyncRogueGraphServerData(GraphData graphData)
	{
		if (m_RogueRunTimeData == null)
		{
			m_RogueRunTimeData = new RogueRunTimeData();
		}
		m_RogueRunTimeData.PopulateGraphServerData(graphData);
		if (roomEntityData == null)
		{
			m_RogueRoomFlowController.EnterRoom(m_RogueRunTimeData.GetCurRogueRoom());
		}
		else if (roomEntityData.roomGuid != m_RogueRunTimeData.curRoomGuid || roomEntityData.roomVersion != 0)
		{
			m_RogueRoomFlowController.ExitRoom();
			m_RogueRoomFlowController.EnterRoom(m_RogueRunTimeData.GetCurRogueRoom());
		}
	}

	public void UpdateRogueGraphServerData(GraphData graphData)
	{
		if (m_RogueRunTimeData == null)
		{
			MJLog.LogError("[肉鸽流程][首次加载Asset配置不该出现Update协议]", ELogModule.Rogue);
		}
		else
		{
			m_RogueRunTimeData.UpdateGraphServerData(graphData);
		}
		if (roomEntityData == null)
		{
			m_RogueRoomFlowController.EnterRoom(m_RogueRunTimeData.GetCurRogueRoom());
		}
		else if (roomEntityData.roomGuid != m_RogueRunTimeData.curRoomGuid || roomEntityData.roomVersion != 0)
		{
			m_RogueRoomFlowController.ExitRoom();
			m_RogueRoomFlowController.EnterRoom(m_RogueRunTimeData.GetCurRogueRoom());
		}
	}

	public void SyncRogueCarpDragonData(RogueLikeCarpDragonData data)
	{
		m_RogueRunTimeData.InstallCarpDragonData(data);
	}

	public void SyncRogueDialogueEvent(RogueLikeEvent eventData)
	{
		m_RogueRunTimeData.PopulateDialogueEventData(eventData);
	}

	private void OnSocket_CSProtoRogueLikeGraphInfoUpdate(int protoId, object netInfo)
	{
		if (netInfo is SCRogueGraphInfoUpdate sCRogueGraphInfoUpdate)
		{
			UpdateRogueGraphServerData(sCRogueGraphInfoUpdate.graphData);
			m_RogueMgr.DispatchEvent(ERogueEvent.RefreshGraphInfo);
		}
	}

	private void OnSocket_CSProtoRogueLikeGraphInfoSync(int protoId, object netInfo)
	{
		if (netInfo is SCRogueGraphInfoSync sCRogueGraphInfoSync)
		{
			SyncRogueGraphServerData(sCRogueGraphInfoSync.graphData);
			m_RogueMgr.DispatchEvent(ERogueEvent.RefreshGraphInfo);
		}
	}

	private void OnSocket_CSProtoRogueLikeCarpDragonSync(int protoId, object netInfo)
	{
		if (netInfo is SCRogueLikeCarpDragonSync sCRogueLikeCarpDragonSync)
		{
			SyncRogueCarpDragonData(sCRogueLikeCarpDragonSync.carpDragonData);
		}
	}

	public void OnSocket_CSProtoRogueLikeEventSync(int protoId, object netInfo)
	{
		if (netInfo is SCRogueLikeEventSync sCRogueLikeEventSync)
		{
			SyncRogueDialogueEvent(sCRogueLikeEventSync.eventData);
		}
	}

	public void EnsureEnemyGroupBattleWaveComponent(bool waveMode)
	{
		m_RogueRoomFlowController?.EnsureEnemyGroupBattleWaveComponent(waveMode);
	}
}
