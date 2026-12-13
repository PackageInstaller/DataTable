using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common.Components.Base;

public class RaffleDataSectionBase : DataSection
{
	public Raffle RaffleData = new Raffle();

	public RaffleDataSectionBase()
	{
		RaffleData.RegEventOnDataUpdate(() =>
		{
			_0024uGd();
		});
	}

	public override DataSectionId _0024WpD()
	{
		return DataSectionId.DataSectionId_Raffle;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		RaffleData = null;
	}

	private void _0024hVc()
	{
		_0024uGd();
	}
}
