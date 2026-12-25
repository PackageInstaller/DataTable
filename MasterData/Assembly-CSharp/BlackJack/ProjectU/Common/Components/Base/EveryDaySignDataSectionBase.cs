namespace BlackJack.ProjectU.Common.Components.Base;

public class EveryDaySignDataSectionBase : DataSection
{
	public EveryDaySignInfo m_everyDaySignInfo = new EveryDaySignInfo();

	public override DataSectionId _0024YqD()
	{
		return DataSectionId.DataSectionId_EveryDaySign;
	}

	protected void _0024uVc(EveryDaySignInfo p1)
	{
		m_everyDaySignInfo = p1;
	}
}
