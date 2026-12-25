using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class BattleInfoDataSectionBase : DataSection
{
	public BattleInfo m_battleInfo = new BattleInfo();

	public override DataSectionId _0024YqD()
	{
		return DataSectionId.DataSectionId_Battle;
	}

	public override void ClearInitedData()
	{
		m_battleInfo.m_archType2Info.Clear();
		m_battleInfo.m_battleProcessInfo.m_battleType = BattleType.BattleType_None;
		Array.Clear(m_battleInfo.m_battleProcessInfo.m_params, 0, m_battleInfo.m_battleProcessInfo.m_params.Length);
		m_battleInfo.m_completedAchievementIds.Clear();
		m_battleInfo.m_gainedTreasureBoxIds.Clear();
	}
}
