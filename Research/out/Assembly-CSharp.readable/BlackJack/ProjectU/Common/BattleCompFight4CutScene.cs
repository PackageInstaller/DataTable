namespace BlackJack.ProjectU.Common;

public class BattleCompFight4CutScene : BattleCompFightBase
{
	public BattleCompFight4CutScene(IBattleCompOwner p1)
		: base(p1, 0u)
	{
	}

	public override void _0024xeC()
	{
		_0024HrA((BattleTeamBase p1) =>
		{
			p1._0024KiA();
		});
	}

	public override void _0024XeC(uint p1)
	{
		m_currTime += p1;
		if (!_0024xQA())
		{
			m_state = BattleFightState.BattleEnd;
		}
	}
}
