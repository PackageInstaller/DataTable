namespace BlackJack.ProjectU.Common;

public class BattleCompFight4PVP : BattleCompFight4PVE
{
	protected BattleCompController m_compController;

	public BattleCompFight4PVP(IBattleCompOwner _1, uint _1)
		: base(_1, _1)
	{
	}

	public override bool _0024Fzc()
	{
		if (!base._0024Fzc())
		{
			return false;
		}
		m_compController = m_owner._0024NyC() as BattleCompController;
		return true;
	}

	public override bool _0024QTC(ControllerId _1, GiveUpType _1, out int _1)
	{
		bool flag = m_state == BattleFightState.Inited;
		m_battleCompReferee._0024lVC(_1, _1, flag);
		_1 = 0;
		return true;
	}

	protected override void _0024sTC(uint _1)
	{
		ControllerId controllerId = m_currInTurnTeam._0024rHA();
		if (m_compController._0024xzc(controllerId) == 0)
		{
			base._0024sTC(_1);
		}
		else if (m_playerTeamInputDuration > m_playerTeamInputTimeout)
		{
			m_compController._0024Sh(controllerId, _1);
		}
	}
}
