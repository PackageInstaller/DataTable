using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class EightDiagramDataSectionBase : DataSection
{
	public Dictionary<int, EightDiagramFightRecord> m_fightRecords = new Dictionary<int, EightDiagramFightRecord>();

	public Dictionary<int, EightDiagramRewardInfo> m_rewardInfos = new Dictionary<int, EightDiagramRewardInfo>();

	public override void ClearInitedData()
	{
		m_fightRecords.Clear();
		m_rewardInfos.Clear();
	}

	public override DataSectionId _0024YqD()
	{
		return DataSectionId.DataSectionId_EightDiagram;
	}

	public void _0024PVc()
	{
		m_fightRecords.Clear();
		m_rewardInfos.Clear();
		_0024wHd();
	}
}
