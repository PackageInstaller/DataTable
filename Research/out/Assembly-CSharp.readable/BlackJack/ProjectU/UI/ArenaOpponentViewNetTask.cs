using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class ArenaOpponentViewNetTask : ArenaNetTask
{
	private readonly int m_opponentIndex;

	public List<CharInstanceInfo> m_charInsInfos;

	public int m_battlePower;

	public int m_arenaBattleMapId;

	public ArenaOpponentViewNetTask(int p1)
	{
		m_opponentIndex = p1;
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

	private void ArenaOpponentViewOnMessageAck(int p1, List<CharInstanceInfo> p2, int p3, int p4)
	{
		m_charInsInfos = p2;
		m_battlePower = p3;
		m_arenaBattleMapId = p4;
		OnMessageAck(p1);
	}
}
