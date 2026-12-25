using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class ClimbTowerDataSectionBase : DataSection
{
	public int m_climbTowerActivityId;

	public List<ClimbTowerSingleGameInfo> m_climbTowerSingleGameInfos = new List<ClimbTowerSingleGameInfo>();

	public List<ClimbTowerGlobalGameInfo> m_climbTowerGlobalGameInfo = new List<ClimbTowerGlobalGameInfo>();

	public ClimbTowerTalentInfo m_talentInfo = new ClimbTowerTalentInfo();

	public override DataSectionId _0024YqD()
	{
		return DataSectionId.DataSectionId_ClimbTower;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		m_climbTowerSingleGameInfos.Clear();
		m_climbTowerGlobalGameInfo.Clear();
		m_talentInfo._0024qhb();
	}
}
