namespace BlackJack.ProjectU.Common;

public class BattleCompFight4MultiPlayerPVE : BattleCompFight4PVE
{
	public BattleCompFight4MultiPlayerPVE(IBattleCompOwner _1, uint _1)
		: base(_1, _1)
	{
	}

	public override bool _0024QTC(ControllerId _1, GiveUpType _1, out int _1)
	{
		if (m_state == BattleFightState.Inited)
		{
			m_battleCompReferee._0024lVC(_1, _1, _1: true);
			_1 = 0;
			return true;
		}
		if (_1 != ControllerId.ControllerId_AttackPlayer0)
		{
			_1 = 1047;
			return false;
		}
		_0024CQA(_1, _1);
		_1 = 0;
		return true;
	}
}
