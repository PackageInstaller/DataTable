using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompFund : GamePlayerCompFundBase, IGamePlayerCompFund, IGamePlayerCompFundBase, IGamePlayerComp, IGamePlayerFundBase, IGamePlayerFund
{
	private IFundDataContainer _0024GBb;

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
		_0024GBb = _0024kPB()._0024TLd() as IFundDataContainer;
		return true;
	}

	public void _0024Lsd(int _1)
	{
		_0024GBb._0024Ate(_1);
		int fundID = ConfigDataLoader.Instance.GetConfigDataFundDailySignRewardInfo(_1).FundID;
		if (_0024MpD(fundID))
		{
			_0024DtB(fundID);
		}
	}
}
