using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common.Components.Base;

public class RaffleDataSectionBase : DataSection
{
	public Raffle RaffleData = new Raffle();

	public RaffleDataSectionBase()
	{
		RaffleData.RegEventOnDataUpdate(() =>
		{
			_0024wHd();
		});
	}

	public override DataSectionId _0024YqD()
	{
		return DataSectionId.DataSectionId_Raffle;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		RaffleData = null;
	}

	private void _0024cWc()
	{
		_0024wHd();
	}
}
