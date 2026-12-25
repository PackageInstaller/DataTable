using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class GuildSetDefensiveTeamReqNetTask : ArenaNetTask
{
	private readonly int m_index;

	private readonly GuildBattleSetDefFormationInfo m_formationInfo;

	public GuildSetDefensiveTeamReqNetTask(int p1, GuildBattleSetDefFormationInfo p2)
	{
		m_index = p1;
		m_formationInfo = p2;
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

	protected void OnSetDefendFormationAck(int p1, int p2, GuildBattleDefFormationSimpleInfo p3)
	{
		Result = p1;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
