using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompFund : GamePlayerCompFundBase, IGamePlayerCompFund, IGamePlayerCompFundBase, IGamePlayerComp, IGamePlayerFundBase, IGamePlayerFund
{
	private IFundDataContainer _0024ZDb;

	public GamePlayerCompFund(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024ZDb = _0024NrB()._0024Yrd() as IFundDataContainer;
		return true;
	}

	public void _0024RXd(int p1)
	{
		_0024ZDb._0024JAE(p1);
		int fundID = ConfigDataLoader.Instance.GetConfigDataFundDailySignRewardInfo(p1).FundID;
		if (_0024EVD(fundID))
		{
			_0024hUB(fundID);
		}
	}
}
