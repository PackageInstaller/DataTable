using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace ProjectU.LogicComp.DS.Client;

public class ClimbTowerDataSection : ClimbTowerDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		ClimbTowerDataSectionNtf climbTowerDataSectionNtf = _1 as ClimbTowerDataSectionNtf;
		foreach (ProClimbTowerSingleGameInfo gameInfo in climbTowerDataSectionNtf.GameInfos)
		{
			m_climbTowerSingleGameInfos.Add(PBTransformer._0024Oyb(gameInfo));
		}
		foreach (ProClimbTowerGlobalGameInfo globalGameInfo in climbTowerDataSectionNtf.GlobalGameInfos)
		{
			m_climbTowerGlobalGameInfo.Add(PBTransformer._0024Wyb(globalGameInfo));
		}
		m_climbTowerActivityId = climbTowerDataSectionNtf.ClimbTowerActivityId;
		m_talentInfo = PBTransformer._0024Xyb(climbTowerDataSectionNtf.TalentInfo);
	}
}
