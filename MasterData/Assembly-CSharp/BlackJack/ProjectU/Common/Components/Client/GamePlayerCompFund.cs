using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompFund : GamePlayerCompFundBase, IGamePlayerCompFund, IGamePlayerCompFundBase, IGamePlayerComp, IGamePlayerFundBase, IGamePlayerFund
{
	private IFundDataContainer _0024cDb;

	public GamePlayerCompFund(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024cDb = _0024fQB()._0024Wqd() as IFundDataContainer;
		return true;
	}

	public void _0024PWd(int _1)
	{
		_0024cDb._0024Uze(_1);
		int fundID = ConfigDataLoader.Instance.GetConfigDataFundDailySignRewardInfo(_1).FundID;
		if (_0024CUD(fundID))
		{
			_0024YTB(fundID);
		}
	}
}
