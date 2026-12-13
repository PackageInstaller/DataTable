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

	public PeakArenaBuildTeamReqNetTask(List<int> _1, List<int> _1, List<int> _1, List<int> _1, BattleType _1 = BattleType.BattleType_PeakArena)
	{
		m_selectSelfHeros = _1;
		m_selectMercenarys = _1;
		m_selectSelfHerosForSpareTeam = _1;
		m_selectReInforceIds = _1;
		m_battleType = _1;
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

	private void OnReqBuildTeamAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
