using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class PeakArenaBuildTeamReqNetTask : PeakArenaNetTaskBase<PeakArenaBuildTeamReqNetTask>
{
	private List<int> m_selectSelfHeros;

	private List<int> m_selectMercenarys;

	private List<int> m_selectSelfHerosForSpareTeam;

	private List<int> m_selectReInforceIds;

	private BattleType m_battleType;

	public PeakArenaBuildTeamReqNetTask(List<int> p1, List<int> p2, List<int> p3, List<int> p4, BattleType p5 = BattleType.BattleType_PeakArena)
	{
		m_selectSelfHeros = p1;
		m_selectMercenarys = p2;
		m_selectSelfHerosForSpareTeam = p3;
		m_selectReInforceIds = p4;
		m_battleType = p5;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendPeakArenaBoxSelectReq(m_selectSelfHeros, m_selectMercenarys, m_selectSelfHerosForSpareTeam, m_selectReInforceIds, m_battleType);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnPeakArenaBoxSelectNtf += OnReqBuildTeamAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnPeakArenaBoxSelectNtf -= OnReqBuildTeamAck;
	}

	private void OnReqBuildTeamAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
