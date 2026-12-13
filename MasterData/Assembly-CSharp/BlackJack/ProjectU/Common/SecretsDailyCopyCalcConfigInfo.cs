using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public struct SecretsDailyCopyCalcConfigInfo
{
	public int m_energySuccess;

	public int m_energyFail;

	public int m_energyGiveUp;

	public int m_addPlayerExp;

	public int m_addCharExp;

	public int m_addGold;

	public int m_completedDropId;

	public int m_dailyCompletedDropId;

	public int m_firstRewardDropId;

	public int m_teamPlusRewardDropId;

	public int m_sweepPlusRewardDropId;

	public int m_noviceSpeedRewardDropId;

	public int m_tickCost;

	public List<int> m_buffs;

	public BattleFormationArchiveType m_teamArchiveType;

	public BattleFormationArchiveType m_pveArchiveType;
}
