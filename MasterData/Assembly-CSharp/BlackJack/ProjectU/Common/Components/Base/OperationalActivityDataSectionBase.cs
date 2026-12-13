using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class OperationalActivityDataSectionBase : DataSection
{
	public List<OperationalActivityInfoBase> m_operationalActivityInfos = new List<OperationalActivityInfoBase>();

	public List<int> m_completedDisposableActivitiesConfIds = new List<int>();

	public bool m_isBackFlowClosed;

	public override DataSectionId _0024WpD()
	{
		return DataSectionId.DataSectionId_OperationalActivity;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		m_operationalActivityInfos.Clear();
	}
}
