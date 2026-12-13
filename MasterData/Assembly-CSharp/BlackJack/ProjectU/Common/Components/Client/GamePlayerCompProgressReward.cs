using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompProgressReward : GamePlayerCompProgressRewardBase, IGamePlayerCompProgressReward, IGamePlayerCompProgressRewardBase, IGamePlayerComp, IGamePlayerProgressRewardBase, IGamePlayerProgressReward
{
	private IProgressRewardDataContainer _0024jeb;

	public GamePlayerCompProgressReward(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024jeb = _0024fQB()._0024FQd() as IProgressRewardDataContainer;
		return true;
	}

	public void _0024gzd(int _1, int _1)
	{
		foreach (int item in ConfigDataLoader.Instance.GetConfigDataProgressRewardInfo(_1).Progress)
		{
			if (!_0024Lce(_1, item))
			{
				_0024Wec(_1, item);
				if (item == _1)
				{
					break;
				}
			}
		}
	}
}
