using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class BattlePassDataSection : BattlePassDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		BattlePassDataSectionNtf battlePassDataSectionNtf = _1 as BattlePassDataSectionNtf;
		_0024jcb((ushort)battlePassDataSectionNtf.Version, (ushort)battlePassDataSectionNtf.Version);
		m_currBattlePassId = battlePassDataSectionNtf.CurrBattlePassId;
		m_battlePassLevel = battlePassDataSectionNtf.BattlePassLevel;
		m_battlePassExp = battlePassDataSectionNtf.BattlePassExp;
		m_battlePassWeeklyExp = battlePassDataSectionNtf.BattlePassWeeklyExp;
		m_levelOfNormalRewardInvalid = battlePassDataSectionNtf.LevelOfNormalRewardInvalid;
		m_levelOfAdvanceRewardInvalid = battlePassDataSectionNtf.LevelOfAdvanceRewardInvalid;
		m_isActivated = battlePassDataSectionNtf.IsBattlePassActivated;
	}
}
