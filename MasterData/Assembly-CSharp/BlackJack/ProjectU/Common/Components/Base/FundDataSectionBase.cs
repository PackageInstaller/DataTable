namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class FundDataSectionBase : DataSection
{
	public FundInfo FundInfo = new FundInfo();

	public override DataSectionId _0024WpD()
	{
		return DataSectionId.DataSectionId_Fund;
	}
}
