using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class ArenaOpponentRevengeViewNetTask : ArenaNetTask
{
	private readonly ulong m_instanceId;

	public ArenaPlayerSimpleInfo m_arenaPlayerSimpleInfo;

	public List<CharInstanceInfo> m_charInsInfos;

	public int m_battlePower;

	public int m_arenaBattleMapId;

	public ArenaOpponentRevengeViewNetTask(ulong _1)
	{
		m_instanceId = _1;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendArenaRevengeOpponentGetReq(m_instanceId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnArenaRevengeOpponentGetAck += ArenaOpponentViewOnMessageAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnArenaRevengeOpponentGetAck -= ArenaOpponentViewOnMessageAck;
	}

	private void ArenaOpponentViewOnMessageAck(int _1, ArenaPlayerSimpleInfo _1, List<CharInstanceInfo> _1, int _1, int _1)
	{
		m_charInsInfos = _1;
		m_arenaPlayerSimpleInfo = _1;
		m_battlePower = _1;
		m_arenaBattleMapId = _1;
		OnMessageAck(_1);
	}
}
