namespace BlackJack.ProjectU.Common;

public class BattleCompFight4MultiPlayerPVE : BattleCompFight4PVE
{
	public BattleCompFight4MultiPlayerPVE(IBattleCompOwner p1, uint p2)
		: base(p1, p2)
	{
	}

	public override bool _0024TzC(ControllerId p1, GiveUpType p2, out int p3)
	{
		if (m_state == BattleFightState.Inited)
		{
			m_battleCompReferee._0024obd(p1, p2, p3: true);
			p3 = 0;
			return true;
		}
		if (p1 != ControllerId.ControllerId_AttackPlayer0)
		{
			p3 = 1047;
			return false;
		}
		_0024yQA(p1, p2);
		p3 = 0;
		return true;
	}
}
