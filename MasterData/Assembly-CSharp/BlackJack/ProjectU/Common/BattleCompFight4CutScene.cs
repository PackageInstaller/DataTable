namespace BlackJack.ProjectU.Common;

public class BattleCompFight4CutScene : BattleCompFightBase
{
	public BattleCompFight4CutScene(IBattleCompOwner _1)
		: base(_1, 0u)
	{
	}

	public override void _0024gzc()
	{
		_0024mQA((BattleTeamBase battleTeamBase) =>
		{
			battleTeamBase._0024zHA();
		});
	}

	public override void _0024Gzc(uint _1)
	{
		m_currTime += _1;
		if (!_0024BQA())
		{
			m_state = BattleFightState.BattleEnd;
		}
	}
}
