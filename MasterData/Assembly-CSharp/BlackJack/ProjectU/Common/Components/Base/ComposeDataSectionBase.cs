namespace BlackJack.ProjectU.Common.Components.Base;

public class ComposeDataSectionBase : DataSection
{
	public int m_selectTimes;

	public int m_energyConsumeCount4Wakan;

	public override DataSectionId _0024WpD()
	{
		return DataSectionId.DataSectionId_Compose;
	}
}
