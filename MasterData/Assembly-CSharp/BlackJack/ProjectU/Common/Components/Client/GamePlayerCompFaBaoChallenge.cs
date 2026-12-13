using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompFaBaoChallenge : GamePlayerCompFaBaoChallengeBase, IGamePlayerCompFaBaoChallenge, IGamePlayerCompFaBaoChallengeBase, IGamePlayerComp, IGamePlayerFaBaoChallengeBase, IGamePlayerFaBaoChallenge
{
	private IFaBaoChallengeDataContainer _0024Vdb;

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
		_0024Vdb = _0024fQB()._0024LQd() as IFaBaoChallengeDataContainer;
		return true;
	}

	public bool _0024Iwd(int _1, int _1)
	{
		ConfigDataFaBaoChallengeLevelInfo configDataFaBaoChallengeLevelInfo = _0024RSB(_1, _1);
		if (configDataFaBaoChallengeLevelInfo == null)
		{
			return false;
		}
		int num = _0024Vdb._0024uXe(_1);
		if (_1 > num + 1)
		{
			return false;
		}
		if (!_0024uSB(configDataFaBaoChallengeLevelInfo))
		{
			return false;
		}
		return true;
	}
}
