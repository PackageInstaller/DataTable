using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleStatWithCondBaseInfo : IBattleStatWithCondInfo
{
	public int m_conditionId;

	public BattleStatWithCondBaseInfo(int p1)
	{
		m_conditionId = p1;
	}

	public int _0024Kid()
	{
		return m_conditionId;
	}

	public BattleStatCondType _0024lid()
	{
		return ConfigDataLoader.Instance.GetConfigDataBattleStatCondInfo(m_conditionId).ConditonType;
	}
}
