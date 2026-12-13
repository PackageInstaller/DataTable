using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class ArenaOpponentViewNetTask : ArenaNetTask
{
	private readonly int m_opponentIndex;

	public List<CharInstanceInfo> m_charInsInfos;

	public int m_battlePower;

	public int m_arenaBattleMapId;

	public ArenaOpponentViewNetTask(int _1)
	{
		m_opponentIndex = _1;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendArenaOpponentViewReq(m_opponentIndex);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnArenaOpponentViewAck += ArenaOpponentViewOnMessageAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnArenaOpponentViewAck -= ArenaOpponentViewOnMessageAck;
	}

	private void ArenaOpponentViewOnMessageAck(int _1, List<CharInstanceInfo> _1, int _1, int _1)
	{
		m_charInsInfos = _1;
		m_battlePower = _1;
		m_arenaBattleMapId = _1;
		OnMessageAck(_1);
	}
}
