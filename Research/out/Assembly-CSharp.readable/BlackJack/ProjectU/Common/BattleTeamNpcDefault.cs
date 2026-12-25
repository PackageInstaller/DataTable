using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleTeamNpcDefault : BattleTeamBase
{
	public BattleTeamNpcDefault(int p1, BattleTeamType p2, TeamAIType p3, IBattleTeamEnv p4)
		: base(p1, p2, p4)
	{
		m_teamAIType = p3;
		_0024diA(ControllerId.ControllerId_AI);
	}
}
