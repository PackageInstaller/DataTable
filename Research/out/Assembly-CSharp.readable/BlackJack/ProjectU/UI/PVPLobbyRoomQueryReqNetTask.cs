using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class PVPLobbyRoomQueryReqNetTask : NetWorkTaskBase<PVPLobbyRoomQueryReqNetTask>
{
	private readonly List<int> RoomIds;

	private readonly List<PVPLobbyBattleModeType> ModeTypes;

	public List<PVPLobbyRoomBaseInfo> RoomInfoList;

	public PVPLobbyRoomQueryReqNetTask(List<int> p1, List<PVPLobbyBattleModeType> p2)
	{
		m_autoRetry = false;
		RoomIds = p1;
		ModeTypes = p2;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendPVPLobbyRoomQueryReq(RoomIds, ModeTypes);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnPVPLobbyRoomQueryAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnPVPLobbyRoomQueryAck -= OnAck;
	}

	private void OnAck(int p1, List<PVPLobbyRoomBaseInfo> p2)
	{
		Result = p1;
		RoomInfoList = p2;
		OnTransactionComplete();
	}
}
