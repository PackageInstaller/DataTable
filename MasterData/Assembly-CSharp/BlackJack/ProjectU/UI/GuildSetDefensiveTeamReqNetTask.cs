using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class GuildSetDefensiveTeamReqNetTask : ArenaNetTask
{
	private readonly int m_index;

	private readonly GuildBattleSetDefFormationInfo m_formationInfo;

	public GuildSetDefensiveTeamReqNetTask(int _1, GuildBattleSetDefFormationInfo _1)
	{
		m_index = _1;
		m_formationInfo = _1;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendGuildBattleSetDefFormationInfoReq(m_index, m_formationInfo);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnGuildBattleSetDefFormationInfoAck += OnSetDefendFormationAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnGuildBattleSetDefFormationInfoAck -= OnSetDefendFormationAck;
	}

	protected void OnSetDefendFormationAck(int _1, int _1, GuildBattleDefFormationSimpleInfo _1)
	{
		Result = _1;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
