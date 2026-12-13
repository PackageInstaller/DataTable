namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class BattlePassDataSectionBase : DataSection
{
	public int m_currBattlePassId;

	public int m_battlePassLevel;

	public int m_battlePassExp;

	public int m_battlePassWeeklyExp;

	public int m_levelOfNormalRewardInvalid;

	public int m_levelOfAdvanceRewardInvalid;

	public bool m_isActivated;

	public override DataSectionId _0024GkD()
	{
		return DataSectionId.DataSectionId_BattlePass;
	}

	public override void ClearInitedData()
	{
		m_currBattlePassId = 0;
		m_battlePassLevel = 0;
		m_battlePassExp = 0;
		m_battlePassWeeklyExp = 0;
		m_levelOfNormalRewardInvalid = 0;
		m_levelOfAdvanceRewardInvalid = 0;
		m_isActivated = false;
	}
}
