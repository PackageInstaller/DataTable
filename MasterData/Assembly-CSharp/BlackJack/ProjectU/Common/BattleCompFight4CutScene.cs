namespace BlackJack.ProjectU.Common;

public class BattleCompFight4CutScene : BattleCompFightBase
{
	public BattleCompFight4CutScene(IBattleCompOwner _1)
		: base(_1, 0u)
	{
	}

	public override void _0024cDC()
	{
		_0024OQA((BattleTeamBase battleTeamBase) =>
		{
			battleTeamBase._0024wHA();
		});
	}

	public override void _0024CDC(uint _1)
	{
		m_currTime += _1;
		if (!_0024eQA())
		{
			m_state = BattleFightState.BattleEnd;
		}
	}
}
