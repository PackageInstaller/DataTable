using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleStatWithCondBaseInfo : IBattleStatWithCondInfo
{
	public int m_conditionId;

	public BattleStatWithCondBaseInfo(int _1)
	{
		m_conditionId = _1;
	}

	public int _0024GCd()
	{
		return m_conditionId;
	}

	public BattleStatCondType _0024hCd()
	{
		return ConfigDataLoader.Instance.GetConfigDataBattleStatCondInfo(m_conditionId).ConditonType;
	}
}
