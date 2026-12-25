using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class ArenaSetDefensiveTeamReqNetTask : ArenaNetTask
{
	private readonly int m_arenaBattleId;

	private readonly int m_arenaBattleAssistId;

	private readonly List<ArenaPlayerCharActionInfo> m_defensiveHeroes;

	public ArenaSetDefensiveTeamReqNetTask(int p1, List<ArenaPlayerCharActionInfo> p2, int p3)
	{
		m_arenaBattleId = p1;
		m_defensiveHeroes = p2;
		m_arenaBattleAssistId = p3;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendArenaSetDefensiveInfoReq(m_arenaBattleId, m_defensiveHeroes, m_arenaBattleAssistId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnArenaPlayerSetDefensiveTeamAck += OnMessageAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnArenaPlayerSetDefensiveTeamAck -= OnMessageAck;
	}
}
