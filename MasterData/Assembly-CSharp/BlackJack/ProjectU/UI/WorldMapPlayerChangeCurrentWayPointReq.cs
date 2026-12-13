using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.UI;

public class WorldMapPlayerChangeCurrentWayPointReq : NetWorkTaskBase
{
	private int m_to;

	public WorldMapPlayerWayPointMoveAck Ack { get; set; }

	public int ToWayPoint => m_to;

	public WorldMapPlayerChangeCurrentWayPointReq(int _1)
	{
		m_to = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnWorldMapPlayerWayPointMoveAck += OnWorldMapPlayerWayPointMoveAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnWorldMapPlayerWayPointMoveAck -= OnWorldMapPlayerWayPointMoveAck;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendWorldMapPlayerWayPointMove(m_to);
	}

	private void OnWorldMapPlayerWayPointMoveAck(WorldMapPlayerWayPointMoveAck _1)
	{
		Ack = _1;
		Result = (int)_1.Result;
		m_to = _1.Destination;
		Stop();
	}
}
