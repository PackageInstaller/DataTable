using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common.Components.Base;

public class RaffleDataSectionBase : DataSection
{
	public Raffle RaffleData = new Raffle();

	public RaffleDataSectionBase()
	{
		RaffleData.RegEventOnDataUpdate(() =>
		{
			_0024scd();
		});
	}

	public override DataSectionId _0024GkD()
	{
		return DataSectionId.DataSectionId_Raffle;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		RaffleData = null;
	}

	private void _0024mrc()
	{
		_0024scd();
	}
}
