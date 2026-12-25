using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompFaBaoChallenge : GamePlayerCompFaBaoChallengeBase, IGamePlayerCompFaBaoChallenge, IGamePlayerCompFaBaoChallengeBase, IGamePlayerComp, IGamePlayerFaBaoChallengeBase, IGamePlayerFaBaoChallenge
{
	private IFaBaoChallengeDataContainer _0024tDb;

	public GamePlayerCompFaBaoChallenge(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024tDb = _0024NrB()._0024NRd() as IFaBaoChallengeDataContainer;
		return true;
	}

	public bool _0024Kxd(int p1, int p2)
	{
		ConfigDataFaBaoChallengeLevelInfo configDataFaBaoChallengeLevelInfo = _0024aTB(p1, p2);
		if (configDataFaBaoChallengeLevelInfo == null)
		{
			return false;
		}
		int num = _0024tDb._0024jze(p1);
		if (p2 > num + 1)
		{
			return false;
		}
		if (!_0024CTB(configDataFaBaoChallengeLevelInfo))
		{
			return false;
		}
		return true;
	}
}
