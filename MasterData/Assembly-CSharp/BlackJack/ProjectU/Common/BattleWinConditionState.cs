using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleWinConditionState
{
	public readonly ConfigDataBattleWinConditionInfo m_confInfo;

	public int m_param1;

	public int m_param2;

	public int m_param3;

	public bool m_isMatch;

	public BattleWinConditionState(ConfigDataBattleWinConditionInfo _1)
	{
		m_confInfo = _1;
	}
}
