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

	public ArenaOpponentRevengeViewNetTask(ulong p1)
	{
		m_instanceId = p1;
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

	private void ArenaOpponentViewOnMessageAck(int p1, ArenaPlayerSimpleInfo p2, List<CharInstanceInfo> p3, int p4, int p5)
	{
		m_charInsInfos = p3;
		m_arenaPlayerSimpleInfo = p2;
		m_battlePower = p4;
		m_arenaBattleMapId = p5;
		OnMessageAck(p1);
	}
}
