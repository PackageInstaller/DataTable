using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class ArenaSetDefensiveTeamReqNetTask : ArenaNetTask
{
	private readonly int m_arenaBattleId;

	private readonly int m_arenaBattleAssistId;

	private readonly List<ArenaPlayerCharActionInfo> m_defensiveHeroes;

	public ArenaSetDefensiveTeamReqNetTask(int _1, List<ArenaPlayerCharActionInfo> _1, int _1)
	{
		m_arenaBattleId = _1;
		m_defensiveHeroes = _1;
		m_arenaBattleAssistId = _1;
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
