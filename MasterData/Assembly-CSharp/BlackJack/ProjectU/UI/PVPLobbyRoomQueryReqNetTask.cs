using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class PVPLobbyRoomQueryReqNetTask : NetWorkTaskBase<PVPLobbyRoomQueryReqNetTask>
{
	private readonly List<int> RoomIds;

	private readonly List<PVPLobbyBattleModeType> ModeTypes;

	public List<PVPLobbyRoomBaseInfo> RoomInfoList;

	public PVPLobbyRoomQueryReqNetTask(List<int> _1, List<PVPLobbyBattleModeType> _1)
	{
		m_autoRetry = false;
		RoomIds = _1;
		ModeTypes = _1;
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

	private void OnAck(int _1, List<PVPLobbyRoomBaseInfo> _1)
	{
		Result = _1;
		RoomInfoList = _1;
		OnTransactionComplete();
	}
}
