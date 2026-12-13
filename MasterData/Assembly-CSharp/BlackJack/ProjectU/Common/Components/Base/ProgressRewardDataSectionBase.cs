using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class ProgressRewardDataSectionBase : DataSection
{
	public Dictionary<int, ProgressRewardInfo> m_progressRewardInfos = new Dictionary<int, ProgressRewardInfo>();

	public override DataSectionId _0024WpD()
	{
		return DataSectionId.DataSectionId_ProgressReward;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		m_progressRewardInfos.Clear();
	}
}
