using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompProgressReward : GamePlayerCompProgressRewardBase, IGamePlayerCompProgressReward, IGamePlayerCompProgressRewardBase, IGamePlayerComp, IGamePlayerProgressRewardBase, IGamePlayerProgressReward
{
	private IProgressRewardDataContainer _0024Mcb;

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
		_0024Mcb = _0024kPB()._0024Cmd() as IProgressRewardDataContainer;
		return true;
	}

	public void _0024wud(int _1, int _1)
	{
		foreach (int item in ConfigDataLoader.Instance.GetConfigDataProgressRewardInfo(_1).Progress)
		{
			if (!_0024uWD(_1, item))
			{
				_0024xBc(_1, item);
				if (item == _1)
				{
					break;
				}
			}
		}
	}
}
