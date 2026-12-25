namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class RedPointDataSectionBase : DataSection
{
	public RedPointSystemInfo m_redPointData = new RedPointSystemInfo();

	public override DataSectionId _0024YqD()
	{
		return DataSectionId.DataSectionId_RedPoint;
	}

	public override void ClearInitedData()
	{
		m_redPointData = new RedPointSystemInfo();
	}
}
