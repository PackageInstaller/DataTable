using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompProgressReward : GamePlayerCompProgressRewardBase, IGamePlayerCompProgressReward, IGamePlayerCompProgressRewardBase, IGamePlayerComp, IGamePlayerProgressRewardBase, IGamePlayerProgressReward
{
	private IProgressRewardDataContainer _0024GEb;

	public GamePlayerCompProgressReward(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024GEb = _0024NrB()._0024HRd() as IProgressRewardDataContainer;
		return true;
	}

	public void _0024iaD(int p1, int p2)
	{
		foreach (int item in ConfigDataLoader.Instance.GetConfigDataProgressRewardInfo(p1).Progress)
		{
			if (!_0024Nde(p1, item))
			{
				_0024Kfc(p1, item);
				if (item == p2)
				{
					break;
				}
			}
		}
	}
}
