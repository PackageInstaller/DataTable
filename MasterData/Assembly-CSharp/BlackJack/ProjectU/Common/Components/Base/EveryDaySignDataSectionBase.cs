namespace BlackJack.ProjectU.Common.Components.Base;

public class EveryDaySignDataSectionBase : DataSection
{
	public EveryDaySignInfo m_everyDaySignInfo = new EveryDaySignInfo();

	public override DataSectionId _0024GkD()
	{
		return DataSectionId.DataSectionId_EveryDaySign;
	}

	protected void _0024eQc(EveryDaySignInfo _1)
	{
		m_everyDaySignInfo = _1;
	}
}
