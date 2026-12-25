namespace BlackJack.ProjectU.Common;

public class BattleCompFight4PVP : BattleCompFight4PVE
{
	protected BattleCompController m_compController;

	public BattleCompFight4PVP(IBattleCompOwner p1, uint p2)
		: base(p1, p2)
	{
	}

	public override bool _0024WeC()
	{
		if (!base._0024WeC())
		{
			return false;
		}
		m_compController = m_owner._0024RDd() as BattleCompController;
		return true;
	}

	public override bool _0024TzC(ControllerId p1, GiveUpType p2, out int p3)
	{
		bool p4 = m_state == BattleFightState.Inited;
		m_battleCompReferee._0024obd(p1, p2, p4);
		p3 = 0;
		return true;
	}

	protected override void _0024vzC(uint p1)
	{
		ControllerId p2 = m_currInTurnTeam._0024CiA();
		if (m_compController._0024oEC(p2) == 0)
		{
			base._0024vzC(p1);
		}
		else if (m_playerTeamInputDuration > m_playerTeamInputTimeout)
		{
			m_compController._0024th(p2, p1);
		}
	}
}
