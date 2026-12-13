using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerCompProgressRewardBase : IGamePlayerComp, IGamePlayerProgressRewardBase
{
	void _0024Kee(ProgressRewardType _1, Func<int, int> _1);

	void _0024lee(ProgressRewardType _1);
}
