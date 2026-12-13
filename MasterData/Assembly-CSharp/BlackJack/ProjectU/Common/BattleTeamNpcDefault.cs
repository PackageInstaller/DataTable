using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleTeamNpcDefault : BattleTeamBase
{
	public BattleTeamNpcDefault(int _1, BattleTeamType _1, TeamAIType _1, IBattleTeamEnv _1)
		: base(_1, _1, _1)
	{
		m_teamAIType = _1;
		_0024RHA(ControllerId.ControllerId_AI);
	}
}
