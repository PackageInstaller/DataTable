namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class BackFlowDataSectionBase : DataSection
{
	public BackFlowHeadlinesInfo m_headlinesInfo;

	public override DataSectionId _0024WpD()
	{
		return DataSectionId.DataSectionId_BackFlow;
	}
}
