using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompFaBaoChallenge : GamePlayerCompFaBaoChallengeBase, IGamePlayerCompFaBaoChallenge, IGamePlayerCompFaBaoChallengeBase, IGamePlayerComp, IGamePlayerFaBaoChallengeBase, IGamePlayerFaBaoChallenge
{
	private IFaBaoChallengeDataContainer _0024aBb;

	public GamePlayerCompFaBaoChallenge(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024aBb = _0024kPB()._0024Imd() as IFaBaoChallengeDataContainer;
		return true;
	}

	public bool _0024ERd(int _1, int _1)
	{
		ConfigDataFaBaoChallengeLevelInfo configDataFaBaoChallengeLevelInfo = _0024WRB(_1, _1);
		if (configDataFaBaoChallengeLevelInfo == null)
		{
			return false;
		}
		int num = _0024aBb._0024aRe(_1);
		if (_1 > num + 1)
		{
			return false;
		}
		if (!_0024zRB(configDataFaBaoChallengeLevelInfo))
		{
			return false;
		}
		return true;
	}
}
