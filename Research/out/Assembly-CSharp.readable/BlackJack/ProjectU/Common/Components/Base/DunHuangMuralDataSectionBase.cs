namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class DunHuangMuralDataSectionBase : DataSection
{
	public DunHuangMuralInfo m_muralInfo = new DunHuangMuralInfo();

	public override DataSectionId _0024YqD()
	{
		return DataSectionId.DataSectionId_DunHuangMural;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		m_muralInfo.UnlockedColors.Clear();
		m_muralInfo.PaintRegionInfos.Clear();
		m_muralInfo.SharedMuralIds.Clear();
	}
}
